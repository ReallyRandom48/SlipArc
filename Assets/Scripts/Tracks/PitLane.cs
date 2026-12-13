using System;
using static Slip.M;
namespace Slip
{
    // Distances on the service deck use the same timing stations as the circuit.
    public static class PitLane
    {
        public const float Half = 6.5f;
        public static float Signed(float d, float length) => Wrap(d + length * .5f, length) - length * .5f;
        static float Ease(float x)
        {
            x = Clamp(x, 0, 1);
            return x * x * (3 - 2 * x);
        }
        public static void Shape(ref Section s, float d)
        {
            s.apron = Half * 2 * Ease((d + 182) / 68) * Ease((144 - d) / 63);
            s.gap = 7 * Ease((d + 100) / 46) * Ease((67 - d) / 42);
        }
        public static bool Inside(Section s, float x) => s.apron > 0 && x > s.width + s.gap;
        public static bool Surface(Section s, float x) => x >= -s.width && (x <= s.width || Inside(s, x) && x <= s.outer);
        public static float Center(Section s) => s.outer - s.apron * .5f;
        public static float Steer(TrackSpline t, ShipController c, float lead, float lane)
        {
            float d = Signed(c.distance, t.length);
            if (d < -230 || d > 144)
                return lane;
            bool pit = d < -100 ? c.energy < c.stats.shield * .56f : Inside(c.section, c.side);
            if (!pit)
                return lane;
            var s = t.At(c.distance + lead);
            float approach = Ease((d + lead + 230) / 98);
            float exit = Ease((153 - d - lead) / 70);
            return Mix(lane, s.width - 3 + s.apron * .73f + s.gap, approach * exit);
        }
        const int Gold = 0xffb32d;
        public static void Deck(Geo g, Section a, Section b, int part, int i)
        {
            if (a.apron + b.apron <= 0)
                return;
            Pose p = a.frame, q = b.frame;
            float x = a.width + a.gap, y = b.width + b.gap;
            if (part != 2)
            {
                g.Q(p.At(x, 0, 0), q.At(y, 0, 0), q.At(b.outer, 0, 0), p.At(a.outer, 0, 0), i % 3 == 0 ? 0x544957 : 0x433e4c);
            }
            if (part == 1)
                return;
            void Rail(float u, float v)
            {
                var l = p.At(u, 0, 0);
                var r = q.At(v, 0, 0);
                var h = p.At(u, 2.1f, 0);
                var k = q.At(v, 2.1f, 0);
                g.Q(l, h, k, r, 0x202d42);
                if (part == 2)
                {
                    g.Q(r, k, h, l, 0);
                    return;
                }
                g.Q(h - p.r * .24f, h + p.r * .24f, k + q.r * .24f, k - q.r * .24f, Gold);
            }
            Rail(a.outer, b.outer);
            if (a.gap + b.gap > 0)
            {
                Rail(a.width, b.width);
                Rail(x, y);
            }
            if (part != 0)
                return;
            g.Q(p.At(x, .055f, 0), q.At(y, .055f, 0), q.At(y + .28f, .055f, 0), p.At(x + .28f, .055f, 0), Gold);
            if (a.apron > 6 && a.gap == 0 && i % 2 == 0)
            {
                float c = Center(a);
                g.Q(p.At(c - 2, .08f, -1), p.At(c, .08f, 1), p.At(c, .08f, 2), p.At(c - 2, .08f, 0), Gold);
                g.Q(p.At(c + 2, .08f, -1), p.At(c, .08f, 1), p.At(c, .08f, 2), p.At(c + 2, .08f, 0), Gold);
            }
            if (a.gap > 4)
            {
                g.Q(p.At(x, 7, 0), p.At(a.outer, 7, 0), q.At(b.outer, 7, 0), q.At(y, 7, 0), 0x253041);
                if (i % 3 == 0)
                {
                    g.Box(p, Center(a), 6.8f, 0, 13, .25f, 1, Gold);
                    g.Box(p, a.outer, 3.5f, 0, .6f, 7, 1, 0x233043);
                    g.Box(p, x, 3.5f, 0, .6f, 7, 1, 0x233043);
                }
                if (i % 6 == 0)
                    g.Box(p, Center(a), -25, 0, 4, 49, 4, 0x394457);
            }
        }
        public static void Signs(Geo g, TrackSpline t)
        {
            foreach (int d in new[] { -148, -94 })
            {
                var s = t.At(d);
                var p = s.frame;
                float x = Center(s);
                g.Box(p, s.outer, 4, 0, .48f, 8, .54f, Gold);
                g.Box(p, x, 7, 0, 12, 3, .55f, 0x111c2b);
                g.Box(p, x, 5.5f, 0, 12, .22f, .65f, Gold);
                string[] glyph = { "11101110111000100", "10100100010000100", "11100100010011111", "10000100010000100", "10001110010000100" };
                for (int row = 0; row < 5; row++)
                for (int col = 0; col < 17; col++)
                    if (glyph[row][col] == '1')
                        g.Box(p, x + (col - 8) * .48f, 7 + (2 - row) * .43f, -.32f, .49f, .44f, .1f, col < 12 ? Gold : 0x69ffcf);
            }
            var line = t.At(0);
            for (int j = -6; j < 6; j++)
                g.Box(line.frame, Center(line) + j + .5f, .07f, 0, 1, .04f, .94f, j % 2 == 0 ? Gold : 0x102331);
        }
    }
}
