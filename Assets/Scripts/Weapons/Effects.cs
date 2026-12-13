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
                float rush = M.Clamp((c.speed - 52) / 60, 0, 1);
                float len = c.boost > 0 ? 8 : 1 + c.throttle * 2.7f + rush * 1.6f;
                if (c == race.pilot && rush > 0)
                {
                    for (int j = 0; j < 22; j++)
                    {
                        float z = M.Wrap(j * 7.27f - c.distance, 39) - 3;
                        int sign = j % 2 == 0 ? 1 : -1;
                        float x = sign * (5 + (j % 4) * 1.2f), y = (j % 7) * .72f - 1;
                        g.Tri(p.At(x, y, z), p.At(x, y + .064f * rush, z), p.At(x, y, z + 4 * rush), c.boost > 0 ? 0x9afffb : 0xb2cbda);
                    }
                }
                if (c.damagePulse > 0)
                {
                    for (int j = 0; j < 24; j++)
                    {
                        float age = M.Wrap(clock * 3 + j * .383f, 1);
                        float x = M.Sin(j * 14) * (.8f + age * 2), y = .15f + M.Cos(j * 4) * age * 1.45f;
                        float z = -1.3f - age * 4;
                        g.Tri(p.At(x, y, z), p.At(x + .07f * c.damagePulse, y + .04f, z), p.At(x * 1.25f, y * 1.2f, z - .9f * c.damagePulse), j % 3 == 0 ? 0xff5727 : 0xffd95c);
                    }
                }
                if (c.energy < c.stats.shield * .28f)
                {
                    for (int j = 0; j < 6; j++)
                    {
                        float age = M.Wrap(clock * 1.7f + j / 6f, 1);
                        float size = .19f + age * .27f;
                        g.Box(p, 1 + .25f * M.Sin(j * 42), .32f + age * 1.3f, -1.9f - age * 3.8f, size, size, size, j % 2 == 0 ? 0x484553 : 0x736574);
                    }
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (1.05f + .1f * (c.team % 3));
                    g.Tri(p.At(x - .21f, 0, -2.15f), p.At(x + .21f, 0, -2.15f), p.At(x, 0, -2 - len), c.boost > 0 ? 0xf8feaa : 0x49ffff);
                    if (c.barrier > 0)
                        g.Box(p, s * 1.85f, 0, 0, .1f, .25f, 4, 0x41faff);

                }
            }
            return g;
        }
    }
}
