using System.Numerics;
namespace Slip
{
    public static class Effects
    {
        static readonly Geo fx = new Geo();
        public static Geo Build(RaceManager race, Chase cam, float clock)
        {
            var g = fx;
            g.faces.Clear();
            TrackMeshGenerator.Machines(g, race.road, clock, cam.view.p);
            foreach (var b in race.pool)
                if (b.live)
                    g.Box(b.pose, 0, 0, 0, b.kind == Item.Ripple ? 24 : .85f, .7f, b.kind == Item.Anchor ? 1 : 3, b.color);
            foreach (var c in race.field)
            {
                if (c.outOfRace)
                {
                    if (c.death > 0)
                        for (int j = 0; j < 15; j++)
                        {
                            float d = 1.3f - c.death;
                            g.Box(c.pose, M.Sin(j * 7) * d * 6, d * (j % 6), M.Cos(j * 7) * d * 6, .5f, .5f, .5f, j % 2 == 0 ? 0xff6721 : 0xffdd54);
                        }
                    continue;
                }
                if (c.id != 0 && !cam.Visible(c, race.pilot))
                    continue;
                Pose p = c.Visual;
                var ground = c.section.frame;
                ground.p = ground.At(c.side, .075f, 0);
                g.Q(ground.At(-1.52f, 0, -1.9f), ground.At(-1.12f, 0, 1), ground.At(0, 0, 2.4f), ground.At(1.52f, 0, -1.9f), 0x273447);
                float len = c.boost > 0 ? 7 : 1 + c.throttle * 2;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (1.05f + .1f * (c.team % 3));
                    g.Tri(p.At(x - .21f, 0, -2.15f), p.At(x + .21f, 0, -2.15f), p.At(x, 0, -2 - len), c.boost > 0 ? 0xf8feaa : 0x49ffff);
                    if (c.barrier > 0)
                        g.Box(p, s * 1.85f, 0, 0, .1f, .25f, 4, 0x41faff);
                    if (c.shock > .1f || c.energy < 23)
                        g.Box(p, s, 1, -2 - M.Sin(race.time * 30), .18f, .18f, .4f, 0xff6437);
                }
            }
            return g;
        }
    }
}
