using Slip;
public static partial class Checks
{
    static void Drivers()
    {
        // Reconstruct discrete keyboard presses, leaving the player's AI off.
        var g = new Game { mode = Mode.Trial };
        g.Setup();
        var k = new bool[512];
        var press = new bool[512];
        for (int j = 0; j < 9000 && g.ship.laps.laps == 0; j++)
        {
            if (j % 7 == 0)
            {
                var s = g.ship;
                var a = g.track.At(s.distance + 42).frame;
                float lane = TrackBoundary.Guide(g.track, s, 0);
                var delta = M.Unit(a.At(lane, 0, 0) - s.pose.p);
                float turn = System.Numerics.Vector3.Dot(s.pose.r, delta) - s.yaw * .078f;
                k[87] = s.speed < 73;
                k[65] = turn < -.025f;
                k[68] = turn > .025f;
                k[81] = turn < -.47f;
                k[69] = turn > .47f;
                g.Input(k, press);
            }
            g.Tick(.01f);
        }
        Assert(!g.race.auto && g.ship.laps.laps == 1, "discrete keyboard lap " + Game.Stamp(g.ship.laps.last));
        var r = new RaceManager(new TrackSpline(), 16);
        foreach (var c in r.field)
            c.finish = 35;
        r.Rank();
        for (int n = 0; n < 16; n++)
            if (r.field[n].rank != n + 1)
                throw new System.Exception("Rank tie");
        Log("PASS deterministic tie ordering");
    }
}
