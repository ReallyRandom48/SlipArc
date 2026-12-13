using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public static class TrackBoundary
    {
        // A divided viaduct shares distance gates on its two sides.
        public static float Divider(float progress)
        {
            float u = M.Clamp((.051f - Math.Abs(progress - .266f)) * 100, 0, 1);
            return u * u * (3 - 2 * u) * 3.4f;
        }
        public static float Guide(TrackSpline road, ShipController c, float lane)
        {
            float t = M.Wrap(c.distance, road.length) / road.length;
            if (t < .17f || t > .322f)
                return lane;
            if (c.section.divider > 0 && Math.Abs(c.side) > 1)
                c.branch = Math.Sign(c.side);
            if (c.branch == 0)
                c.branch = Math.Abs(c.side) > 2 ? Math.Sign(c.side) : c.id % 2 == 0 ? -1 : 1;
            return c.branch * (7.9f + .45f * M.Sin(c.id));
        }
        public static void Draw(Geo g, Pose a, Pose b, float x, float y, bool collision)
        {
            if (x + y <= 0)
                return;
            float h = 2.65f;
            foreach (int s in new[] { -1, 1 })
            {
                V p = a.At(s * x, 0, 0), q = b.At(s * y, 0, 0);
                V r = a.At(s * x, h, 0), u = b.At(s * y, h, 0);
                g.Q(p, q, u, r, 0x222c47);
                if (collision)
                    g.Q(r, u, q, p, 0);
                else
                    g.Q(a.At(s * (x + .05f), .82f, 0), a.At(s * (x + .05f), 1.34f, 0),
                 b.At(s * (y + .05f), 1.34f, 0), b.At(s * (y + .05f), .82f, 0), 0xff7447);
            }
            g.Q(a.At(-x, h, 0), b.At(-y, h, 0), b.At(y, h, 0), a.At(x, h, 0), 0xf0a03a);
        }
    }
}
