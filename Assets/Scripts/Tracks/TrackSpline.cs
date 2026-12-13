using System;
using System.Collections.Generic;
using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    [Serializable]
    public struct Node
    {
        public float x, y, z, width, bank, wall;
        public int surface;
        public V Point => new V(x, y, z);
    }
    public struct Section
    {
        public Pose frame;
        public float width, wall, divider, apron, gap;
        public float outer => width + apron + gap;
        public int surface;
    }
    public sealed class TrackSpline
    {
        public readonly Section[] samples;
        public readonly float length, step;
        public readonly int style, layout;
        public readonly bool reverse;
        public readonly Node[] nodes;
        public TrackSpline(int theme = 0, int variant = 0, bool backwards = false, Node[] custom = null)
        {
            style = theme;
            layout = variant;
            reverse = backwards;
            nodes = custom != null && custom.Length >= 4 ? custom : Generate();
            int n = nodes.Length * 48;
            var raw = new Section[n + 1];
            var arc = new float[n + 1];
            for (int i = 0; i <= n; i++)
            {
                raw[i] = Evaluate(i / 48f);
                if (i > 0)
                    arc[i] = arc[i - 1] + V.Distance(raw[i].frame.p, raw[i - 1].frame.p);
            }
            length = arc[n];
            int count = (int)Math.Ceiling(length / 4);
            step = length / count;
            samples = new Section[count];
            int j = 1;
            for (int i = 0; i < count; i++)
            {
                while (j < n && arc[j] < i * step)
                    j++;
                samples[i] = Blend(raw[j - 1], raw[j], (step * i - arc[j - 1]) / Math.Max(.001f, arc[j] - arc[j - 1]));
                float u = i / (float)count;
                PitLane.Shape(ref samples[i], PitLane.Signed(step * i, length));
                samples[i].divider = TrackBoundary.Divider(u);
                samples[i].width += Clamp((.091f - Math.Abs(u - .266f)) * 160, 0, 6);
            }
        }
        Node[] Generate()
        {
            Node[] a = new Node[20];
            for (int i = 0; i < a.Length; i++)
            {
                float t = i * 2 * (float)Math.PI / a.Length * (reverse ? -1 : 1);
                float wave = Sin(t * 3 + style * .91f), s = 1 + layout * .12f;
                float radius = (1 + .085f * wave + .045f * layout * Cos(t * 4)) * s;
                a[i] = new Node
                {
                    x = (1 - Cos(t) * radius) * 265,
                    z = Sin(t) * radius * 375,
                    y = (12 + style * 2) * Sin(2 * t) + 6 * Sin(4 * t + layout),
                    bank = (reverse ? 1 : -1) * (12 + 11 * wave),
                    width = 14 + 2 * Cos(3 * t) + layout,
                    wall = 2.8f,
                    surface = i >= 6 && i <= 7 ? 1 : 0
                };
                if (layout == 1)
                {
                    a[i].x += 92 * Sin(t * 2);
                    a[i].z += 48 * Sin(3 * t);
                    a[i].bank += 15 * Sin(t * 3);
                }
                if (layout == 2)
                {
                    a[i].x += 124 * Sin(2 * t + style * .29f);
                    a[i].z += 64 * Sin(2 * t);
                    a[i].bank += 16 * Sin(2 * t);
                    a[i].y += 10 * Cos(3 * t);
                }
            }
            return a;
        }
        Node Get(int i) => nodes[(i + nodes.Length) % nodes.Length];
        Section Evaluate(float t)
        {
            int k = (int)t;
            float h = t - k;
            Node b = Get(k), c = Get(k + 1);
            V p = Get(k - 1).Point, q = b.Point, r = c.Point, s = Get(k + 2).Point;
            V a = r - p, d = 2 * p - 5 * q + 4 * r - s, e = -p + 3 * q - 3 * r + s;
            V pos = q + .5f * h * (a + h * (d + h * e)), f = Unit(a + h * (2 * d + 3 * h * e));
            return new Section
            {
                frame = new Pose(pos, f, Rotate(V.UnitY, f, Mix(b.bank, c.bank, h) * Rad)),
                width = Mix(b.width, c.width, h),
                wall = Mix(b.wall, c.wall, h),
                surface = b.surface
            };
        }
        static Section Blend(Section a, Section b, float h)
        {
            return new Section
            {
                frame = new Pose(V.Lerp(a.frame.p, b.frame.p, h), V.Lerp(a.frame.f, b.frame.f, h), V.Lerp(a.frame.u, b.frame.u, h)),
                apron = Mix(a.apron, b.apron, h),
                gap = Mix(a.gap, b.gap, h),
                divider = Mix(a.divider, b.divider, h),
                width = Mix(a.width, b.width, h),
                wall = Mix(a.wall, b.wall, h),
                surface = a.surface
            };
        }
        public Section At(float distance)
        {
            float i = Wrap(distance, length) / step;
            int j = Math.Min(samples.Length - 1, (int)i);
            return Blend(samples[j], samples[(j + 1) % samples.Length], i - j);
        }
        public float Project(V p, float hint)
        {
            float best = float.MaxValue, result = hint;
            int start = (int)Math.Floor(hint / step);
            for (int i = start - 5; i <= start + 5; i++)
            {
                int j = (i % samples.Length + samples.Length) % samples.Length;
                V a = samples[j].frame.p, v = samples[(j + 1) % samples.Length].frame.p - a;
                float t = Clamp(V.Dot(p - a, v) / v.LengthSquared(), 0, 1), d = (p - a - v * t).LengthSquared();
                if (d < best)
                {
                    best = d;
                    result = (i + t) * step;
                }
            }
            return result;
        }
    }
}
