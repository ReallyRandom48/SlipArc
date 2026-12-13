using Slip;
public static partial class Checks
{
    static void Safety()
    {
        var g = new Game();
        g.count = 16;
        g.Setup();
        var s = g.ship;
        s.Reset(g.track, 0, g.track.At(0).width - 1.2f);
        s.velocity = s.pose.r * 31;
        s.Step(g.track, default, .01f);
        Assert(s.energy < s.stats.shield && System.Numerics.Vector3.Dot(s.velocity, s.pose.r) < 0, "barrier rebound");
        s.pose.p -= System.Numerics.Vector3.UnitY * 55;
        s.Step(g.track, default, .01f);
        Assert(s.grounded && s.speed < 1, "off-track reset");
        g.Setup();
        g.race.auto = true;
        g.race.total = 3;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        int ticks = 0;
        while (ticks < 21000 && !g.race.ended)
        {
            ticks++;
            g.Tick(.01f);
        }
        Log("16 craft / " + ticks + " ticks in " + sw.ElapsedMilliseconds + " ms. Player laps " + g.ship.laps.laps + " finish " + g.ship.finish + " energy " + g.ship.energy);
        Assert(g.race.ended && g.ship.finish > 0, "full grid three-lap finish");
    }
}
