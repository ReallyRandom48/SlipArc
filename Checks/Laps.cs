using Slip;
public static partial class Checks
{
    static void Circuit()
    {
        var t = new TrackSpline();
        var r = new RaceManager(t);
        var l = r.pilot.laps;
        l.Advance(-5, t.length, 1, -5);
        l.Advance(1, t.length, 2, 10);
        Assert(l.laps == 0 && l.passed == 0, "reverse start rejected");
        l.Advance(t.length * .4f, t.length, 3, 100);
        Assert(l.invalid && l.passed == 0, "skip rejected");
        l = new LapTracker(0);
        for (int i = 1; i < t.length + 1; i++)
            l.Advance(i, t.length, i * .01f, 100);
        Assert(l.laps == 1 && l.best > 0, "validated lap");
        var p = r.pads.Find(q => q.type == PadType.Surge);
        r.pilot.Reset(t, p.at, p.lane);
        r.time = 0;
        r.Tick(new Drive(), .01f);
        Assert(r.pilot.boost > 0 && p.cool > 0, "surge and cooldown");
    }
}
