using System;
using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public static partial class TrackMeshGenerator
    {
        static int[] rock = { 0xb46949, 0x667b95, 0x347665, 0x47869e, 0x492e39, 0x91b7c9, 0x302750 };
        static int[] cap = { 0xf7ae62, 0xe5f5ff, 0x7db159, 0xdef3f9, 0xff7630, 0xf8ffff, 0xee5498 };
        static int[] water = { 0xd78e61, 0x608aa8, 0x226d67, 0x1585af, 0xf74318, 0xbadce4, 0x291946 };
        static void Spire(Geo g, Pose p, float w, float h, float shoulder, int color, int rim, int sides)
        {
            for (int j = 0; j < sides; j++)
            {
                float a = j * 6.283185f / sides, b = (j + 1) * 6.283185f / sides;
                V x = p.r * Cos(a) + p.f * Sin(a), y = p.r * Cos(b) + p.f * Sin(b);
                V high = p.p + h * p.u, l = high + x * shoulder, r = high + y * shoulder;
                float sun = .72f + .26f * Sin(a + .9f);
                g.Q(p.p + x * w, l, r, p.p + y * w, Geo.Shade(color, sun));
                g.Q(l, l + p.u * 2, r + p.u * 2, r, Geo.Shade(rim, sun + .2f));
                g.Tri(high + p.u * 2, l + p.u * 2, r + p.u * 2, rim);
            }
        }
        public static Geo Landscape(TrackSpline t, bool full)
        {
            Geo g = new Geo();
            var random = new Random(355 + t.style);
            int k = t.style;
            int col = rock[k], light = cap[k];
            var world = new Pose(new V(250, -65, 0), V.UnitZ, V.UnitY);
            float span = t.layout >= 8 ? 3400 : 2100;
            g.Box(world, 0, 0, 0, span, 1, span, water[k]);
            for (int i = 0; i < t.samples.Length; i += full ? 6 : 15)
            {
                var a = t.samples[i].frame;
                int sign = random.Next(2) * 2 - 1;
                var anchor = a.At(sign * (42 + random.Next(100)), 0, 0);
                anchor.Y = -66;
                Pose p = new Pose(anchor, Flat(a.f, V.UnitY), V.UnitY);
                int h = 74 + random.Next(120), w = 9 + random.Next(17);
                bool clear = true;
                foreach (var sample in t.samples)
                {
                    V diff = anchor - sample.frame.p;
                    float radius = sample.outer + 10 + w * 1.6f;
                    if (diff.X * diff.X + diff.Z * diff.Z < radius * radius)
                    {
                        clear = false;
                        break;
                    }
                }
                if (!clear)
                    continue;
                if (k == 0 || k == 1 || k == 4)
                {
                    Spire(g, p, w * 1.55f, h, k == 1 ? 3 : w * .8f, col, light, 7);
                    if (k != 0)
                        Spire(g, new Pose(p.At(0, h * .79f, 0), p.f, p.u), w * .55f, h * .28f, 1, light, light, 7);
                    if (k == 0 && i % 4 == 0)
                    {
                        g.Box(p, 0, h + 8, 0, 1.2f, 16, 1.2f, 0x2a3240);
                        g.Box(p, 0, h + 15, 0, 13, 1, 1, 0xffdb8a);
                    }
                }
                else if (k == 2)
                {
                    Spire(g, p, w, h * .7f, w * .6f, 0x495550, 0x95b562, 4);
                    for (int j = 0; j < 4; j++)
                    {
                        var tree = new Pose(p.At(j * 4, 0, j * 1.5f), p.f, p.u);
                        float height = h * (.62f + .15f * j);
                        g.Box(tree, 0, height * .5f, 0, 2, height, 2, 0x403c38);
                        Spire(g, new Pose(tree.At(0, height - 10, 0), p.f, p.u), 10, 16, 2, col, light, 6);
                    }
                }
                else
                {
                    g.Box(p, 0, h * .5f, 0, w, h, w, col);
                    g.Box(p, 0, h + 1, 0, w + 1, 3, w + 1, light);
                    g.Box(p, 0, h + 6, 0, w * .44f, 12, w * .67f, Geo.Shade(col, .7f));
                    for (int j = 60; j < h; j += k == 6 ? 7 : 14)
                        g.Box(p, 0, j, 0, w + .3f, .92f, w + .3f, j % 3 == 0 ? 0x76faff : light);
                    if (k == 5)
                        Spire(g, new Pose(p.At(0, h + 10, 0), p.f, p.u), w * .55f, 9, 4, 0xdceeff, light, 8);
                }
            }
            for (int i = 0; i < t.samples.Length; i += 13)
            {
                var a = t.samples[i];
                var p = a.frame;
                if (a.apron > 0)
                    continue;
                int s = DotBend(t, i) > 0 ? -1 : 1;
                g.Box(p, s * (a.width + 1), 4, 0, 1, 8, 1, 0x212638);
                g.Box(p, s * (a.width + .8f), 7, 0, .8f, 3, 7, 0x131e31);
                for (int j = -2; j <= 2; j += 2)
                {
                    var u = p.At(s * (a.width + .3f), 7, j);
                    g.Tri(u - p.u * .95f - p.f * .6f, u + p.u * .95f - p.f * .6f, u + p.f * .85f, light);
                }
                if (i % 39 == 0)
                {
                    g.Box(p, -s * (a.width + 3), 5, 0, 1, 14, 1, 0x364054);
                    g.Box(p, -s * (a.width + 3), 10, 0, .7f, 6, 2, light);
                }
            }
            return g;
        }
        static float DotBend(TrackSpline t, int i) => V.Dot(t.At(i * t.step + 40).frame.f, t.samples[i].frame.r);
    }
}
