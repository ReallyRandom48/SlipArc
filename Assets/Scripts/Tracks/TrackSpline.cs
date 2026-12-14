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
        public const int LayoutCount = 11, RouteCount = 7 * LayoutCount * 2;
        // Preserve the original 21 circuit assets, record slots and ghost filenames.
        public static int Circuit(int theme, int variant) =>
            variant < 3 ? theme * 3 + variant : variant < 8 ? 21 + theme * 5 + variant - 3 : 56 + (variant - 8) * 7 + theme;
        public static int Venue(int id) => id < 21 ? id / 3 : id < 56 ? (id - 21) / 5 : (id - 56) % 7;
        public static int Variant(int id) => id < 21 ? id % 3 : id < 56 ? 3 + (id - 21) % 5 : 8 + (id - 56) / 7;

        // Hand-drawn racing lines in metres (east, north, elevation).
        // Keep the timing straight clear for pit entry in either direction.
        static readonly (int x, int z, int h)[][] longCircuits = {
            new (int,int,int)[] { // Slipstream, opening chicane and fast final sweep
                (0,0,0),(0,220,0),(5,410,0),(95,515,1),(110,650,2),
                (175,790,4),(320,865,6),(485,850,7),(620,770,8),
                (740,755,9),(825,655,9),(950,570,8),(975,440,6),
                (900,340,5),(775,280,4),(665,155,1),(535,20,-4),
                (465,-105,-6),(365,-180,-4),(345,-305,0),(415,-450,2),
                (480,-620,2),(490,-755,1),(385,-845,0),(220,-840,0),
                (80,-745,0),(10,-580,0),(0,-390,0),(0,-200,0)
            },
            new (int,int,int)[] { // Overpass, linked bends and elevated return
                (0,0,0),(0,200,0),(10,390,-3),(90,530,-6),(230,555,-8),
                (345,450,-7),(350,310,-4),(285,185,0),(360,55,5),
                (390,-75,8),(350,-225,10),(390,-390,12),(510,-485,14),
                (650,-525,12),(700,-645,10),(615,-770,8),(640,-875,9),
                (765,-895,12),(900,-815,20),(1040,-680,30),(1160,-540,40),
                (1190,-390,52),(1110,-265,64),(985,-225,73),(815,-220,80),
                (610,-220,86),(390,-220,88),(210,-260,80),(160,-415,62),
                (185,-560,45),(100,-660,30),(-25,-615,18),(-45,-475,8),
                (0,-340,2),(0,-165,0)
            },
            new (int,int,int)[] { // Ridgeline, uphill bends and final chicane
                (0,0,12),(0,190,12),(5,370,14),(85,470,14),(195,435,10),
                (240,295,0),(235,120,-15),(200,-45,-29),(260,-185,-18),
                (390,-265,8),(455,-405,36),(540,-555,53),(640,-730,62),
                (745,-895,68),(870,-950,70),(975,-865,68),(1110,-830,63),
                (1190,-700,54),(1150,-565,42),(1000,-500,31),(925,-375,23),
                (1000,-240,15),(1080,-85,8),(1050,75,1),(915,155,-5),
                (770,115,-9),(695,-25,-12),(565,-90,-15),(455,0,-18),
                (490,155,-18),(585,315,-15),(610,485,-12),(510,635,-8),
                (320,710,-4),(110,735,0),(-100,670,4),(-245,515,7),
                (-300,300,10),(-310,75,12),(-315,-140,12),(-350,-315,12),
                (-285,-470,12),(-155,-495,12),(-35,-385,12),(0,-205,12)
            }
        };

        Node[] LongCircuit()
        {
            var line = longCircuits[layout - 8];
            var loop = new Node[line.Length];
            for (int i = 0; i < loop.Length; i++)
            {
                int j = reverse ? (line.Length - i) % line.Length : i;
                var p = line[j];
                var a = line[(j + line.Length - 1) % line.Length];
                var b = line[(j + 1) % line.Length];
                float turn = (float)Math.Atan2(b.x - p.x, b.z - p.z)
                           - (float)Math.Atan2(p.x - a.x, p.z - a.z);
                loop[i] = new Node {
                    x = p.x, z = p.z, y = p.h, bank = (reverse ? 18 : -18) * Sin(turn),
                    width = 16 + 3 * Math.Abs(Sin(turn)), wall = 2.8f,
                    surface = j >= 6 && j <= 8 ? 1 : 0
                };
            }
            return loop;
        }

        Node[] Advanced()
        {
            var loop = new Node[64];
            for (int i = 0; i < loop.Length; i++)
            {
                float t = (reverse ? -1 : 1) * i * 2 * (float)Math.PI / loop.Length;
                float u = Sin(t), v = Cos(t), wave = Sin(3 * t + style * .7f);
                float x, z, y = (18 + style * 2) * Sin(2 * t) + 9 * wave;
                float bank = -10;
                switch (layout)
                {
                    case 3: // Switchback
                        x = 390 * (1 - v) + 60 * Sin(4 * t);
                        z = 540 * u;
                        bank -= 18 * Sin(4 * t);
                        break;
                    case 4: // Skybridge. The two passes at the origin are 96 m apart vertically.
                        x = 460 * u;
                        z = 320 * Sin(2 * t);
                        y = 48 * v + 8 * Sin(3 * t);
                        bank = 22 * u;
                        break;
                    case 5: // Caldera
                        float radius = 490 + 82 * Cos(5 * t) + 22 * wave;
                        x = 572 - v * radius;
                        z = u * radius;
                        y += 18 * Sin(5 * t);
                        bank -= 19 * Cos(5 * t);
                        break;
                    case 6: // Narrows
                        x = 360 - v * (360 - 135 * Cos(2 * t)) + 55 * Sin(3 * t);
                        z = 590 * u + 60 * Sin(3 * t);
                        bank += 19 * Cos(2 * t);
                        break;
                    default: // Highline
                        x = 450 * (1 - v) + 48 * Sin(5 * t);
                        z = 540 * u + 32 * Sin(3 * t);
                        y += 42 * Sin(3 * t);
                        bank -= 17 * Sin(5 * t);
                        break;
                }
                loop[i] = new Node {
                    x = x * (1 + style * .012f), y = y + 35, z = z,
                    bank = reverse ? -bank : bank, width = 17 + 2 * wave,
                    wall = 2.8f, surface = i >= 19 && i < 25 ? 1 : 0
                };
            }
            return loop;
        }
        Node[] Generate()
        {
            if (layout >= 8) return LongCircuit();
            if (layout >= 3) return Advanced();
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
