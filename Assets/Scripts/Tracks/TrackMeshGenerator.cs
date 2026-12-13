using System;
using System.Collections.Generic;
using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public struct Face
    {
        public V a, b, c; public int color;
        public Face(V x, V y, V z, int col)
        {
            a = x;
            b = y;
            c = z;
            color = col;
        }
    }
    public sealed class Geo
    {
        public List<Face> faces = new List<Face>();
        public void Tri(V a, V b, V c, int k) => faces.Add(new Face(a, b, c, k));
        public void Q(V a, V b, V c, V d, int k)
        {
            Tri(a, b, c, k);
            Tri(a, c, d, k);
        }
        public static int Shade(int k, float f)
        {
            return ((int)Clamp((k >> 16) * f, 0, 255) << 16) | ((int)Clamp(((k >> 8) & 255) * f, 0, 255) << 8) | (int)Clamp((k & 255) * f, 0, 255);
        }
        public void Box(Pose t, float x, float y, float z, float w, float h, float d, int k)
        {
            var a = t.At(x - w / 2, y - h / 2, z - d / 2);
            V b = t.r * w, c = t.u * h, e = t.f * d;
            Q(a + c, a + c + e, a + b + c + e, a + b + c, k);
            Q(a, a + b, a + b + e, a + e, Shade(k, .46f));
            Q(a, a + c, a + b + c, a + b, Shade(k, .72f));
            Q(a + e, a + b + e, a + b + c + e, a + c + e, Shade(k, .89f));
            Q(a, a + e, a + c + e, a + c, Shade(k, .82f));
            Q(a + b, a + b + c, a + b + c + e, a + b + e, Shade(k, .58f));
        }
    }
    public static partial class TrackMeshGenerator
    {
        public static Geo Road(TrackSpline t, int part = 0)
        {
            var g = new Geo();
            for (int i = 0; i < t.samples.Length; i++)
            {
                Section a = t.samples[i], b = t.samples[(i + 1) % t.samples.Length];
                Pose p = a.frame, q = b.frame;
                float x = a.width, y = b.width;
                if (part != 2)
                    g.Q(p.At(-x, 0, 0), q.At(-y, 0, 0), q.At(y, 0, 0), p.At(x, 0, 0), i % 5 == 0 ? 0x344056 : 0x3b485d);
                PitLane.Deck(g, a, b, part, i);
                if (part == 1)
                    continue;
                TrackBoundary.Draw(g, p, q, a.divider, b.divider, part == 2);
                for (int s = -1; s <= 1; s += 2)
                {
                    if (s == 1 && a.apron + b.apron > 0)
                        continue;
                    float l = x * s, r = y * s;
                    if (a.wall > 0)
                    {
                        g.Q(p.At(l, 0, 0), p.At(l, a.wall, 0), q.At(r, b.wall, 0), q.At(r, 0, 0), part == 2 ? 0 : i % 4 == 0 ? 0x24334a : 0x192639);
                        if (part == 2)
                        {
                            g.Q(q.At(r, 0, 0), q.At(r, b.wall, 0), p.At(l, a.wall, 0), p.At(l, 0, 0), 0);
                            continue;
                        }
                        g.Q(p.At(l - s * .05f, 1, 0), p.At(l - s * .05f, 1.28f, 0), q.At(r - s * .05f, 1.28f, 0), q.At(r - s * .05f, 1, 0), 0xff693e);
                        g.Q(p.At(l, a.wall, 0), p.At(l + s * .55f, a.wall, 0), q.At(r + s * .55f, b.wall, 0), q.At(r, b.wall, 0), 0x86eafa);
                    }
                    if (part == 2)
                        continue;
                    g.Q(p.At(l - s * .7f, .04f, 0), p.At(l - s * 1.15f, .04f, 0), q.At(r - s * 1.15f, .04f, 0), q.At(r - s * .7f, .04f, 0), i % 4 == 0 ? 0xf18a41 : 0xdbe5ef);
                    if (i % 3 == 0)
                        g.Box(p, s * (x - 2), .06f, 0, .25f, .04f, 2.8f, 0x92d7e4);
                    if (i % 5 == 0)
                        g.Box(p, s * 4, .035f, 0, .13f, .02f, 2, 0x92a6bd);
                    if (i % 13 == 0)
                        g.Box(new Pose(p.At(l + s * 12, 0, 0) - V.UnitY * 36, V.UnitZ, V.UnitY), 0, 0, 0, 6, 80, 7, 0x50637c);
                }
                if (part != 0)
                    continue;
                if (i % 9 == 0)
                    g.Box(p, 0, -30, 0, 5, 58, 6, 0x586178);
                if (a.surface == 1)
                {
                    g.Q(p.At(-x - 1, 10, 0), p.At(x + 1, 10, 0), q.At(y + 1, 10, 0), q.At(-y - 1, 10, 0), 0x263045);
                    for (int si = -1; si <= 1; si += 2)
                        g.Q(p.At(si * (x + 1), 0, 0), p.At(si * (x + 1), 10, 0), q.At(si * (y + 1), 10, 0), q.At(si * (y + 1), 0, 0), 0x273a56);
                }
                if (a.surface == 1 && i % 3 == 0)
                {
                    g.Box(p, 0, 10, 0, x * 2 + 3, 1, 1, 0x243145);
                    g.Box(p, 0, 9.4f, 0, x * 1.5f, .1f, .3f, 0x9ef6ff);
                    foreach (int side in new[] { -1, 1 })
                        g.Box(p, side * (x + 1), 5, 0, 1, 11, 1, 0x445470);
                }
            }
            return g;
        }
        public static Geo Craft(int k, int index = 0)
        {
            Geo g = new Geo();
            Pose t = new Pose(V.Zero, V.UnitZ, V.UnitY);
            void Hull(float x, float z, float w, float len, float h, int col)
            {
                V nose = new V(x, 0, z + len), l = new V(x - w, 0, z), r = new V(x + w, 0, z);
                V top = new V(x, h, z + .18f * len), basePt = new V(x, -h * .65f, z);
                g.Tri(l, top, nose, col);
                g.Tri(top, r, nose, Geo.Shade(col, .73f));
                g.Tri(l, nose, basePt, 0x263446);
                g.Tri(basePt, nose, r, 0x132139);
                g.Q(l, basePt, r, top, 0x243148);
            }
            Trim(g, t, index, k);
            Hull(0, -1.95f, index % 2 == 0 ? .85f : .68f, 4.5f + .16f * index, .7f, k);
            g.Box(t, 0, 0, -1.94f, .95f, .53f, .26f, 0x33435a);
            g.Box(t, 0, .02f, -2.08f, .73f, .31f, .08f, 0x060c17);
            for (int j = -2; j <= 2; j++)
                g.Box(t, j * .135f, 0, -2.14f, .05f, .24f, .06f, 0xff9651);
            g.Box(t, 0, .43f, -1.47f, .28f, .12f, 1, 0xffffff);
            g.Box(t, 0, .56f, -1.39f, .68f, .11f, .4f, 0x394866);
            g.Box(t, 0, .62f, -1.41f, .4f, .04f, .22f, k);
            for (int n = 0; n < 3; n++)
                if (((index + 1) & (1 << n)) != 0)
                    g.Box(t, (n - 1) * .14f, .66f, -1.4f, .075f, .03f, .18f, 0xffffff);
            Hull(0, -.66f, .5f, 2, .91f, 0x17304c);
            for (int i = -1; i <= 1; i += 2)
            {
                float x = i * (1.05f + .1f * (index % 3));
                if (index % 3 == 1)
                    Hull(x * 1.38f, -2.12f, .34f, 3, .37f, 0xeef5f8);
                if (index % 3 == 2)
                    Hull(x * .78f, -1.8f, .46f, 4.95f, .62f, 0x344157);
                g.Box(t, x * .67f, -.11f, -1.38f, .78f, .24f, .32f, 0x273246);
                Hull(x, -1.88f, .53f, 2.65f + index % 4 * .73f, .47f, k);
                g.Box(t, x, 0, -1.86f, .68f, .45f, .4f, 0x101727);
                g.Box(t, x, .26f, -1.88f, .74f, .08f, .56f, k);
                g.Box(t, x, .06f, -2.09f, .6f, .33f, .05f, 0x0e3142);
                g.Box(t, x, 0, -2.15f, .52f, .23f, .1f, 0x63faff);
                g.Box(t, x, .3f, -1.35f, .14f, .06f, 1, 0xf2f6ff);
                g.Tri(new V(x, 0, -1.8f), new V(x * 1.32f, .9f + index * .06f, -2), new V(x, .2f, -.5f), k);
                g.Tri(new V(0, 0, .6f), new V(x * 1.65f, 0, -1.52f), new V(0, 0, -1.23f), 0xe8eef3);
            }
            return g;
        }
    }
}
