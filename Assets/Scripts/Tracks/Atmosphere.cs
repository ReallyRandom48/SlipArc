using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public static partial class TrackMeshGenerator
    {
        public static void Machines(Geo g, TrackSpline t, float clock, V eye)
        {
            for (int i = 25; i < t.samples.Length; i += 83)
            {
                var road = t.samples[i];
                var p = road.frame;
                if (V.DistanceSquared(eye, p.p) > 350 * 350)
                    continue;
                float side = i % 2 == 0 ? 1 : -1;
                p.p = p.At(side * (road.width + 18), 20, 0);
                p = new Pose(p.p, Flat(p.f, V.UnitY), V.UnitY);
                g.Box(p, 0, -36, 0, 2.15f, 72, 2.15f, 0x394054);
                g.Box(p, 0, 0, 0, 4, 4, 5, 0x84909d);
                for (int k = 0; k < 3; k++)
                {
                    float a = k * 2.094395f + clock * (.64f + .09f * t.style);
                    var f = new Pose(p.At(0, 0, -3), p.f, Rotate(p.u, p.f, a));
                    g.Box(f, 0, 7, 0, 1, 12, .4f, 0xd7def0);
                    g.Box(f, 0, 12.5f, 0, 1, 1, .42f, 0xff6631);
                }
            }
        }
    }
}
