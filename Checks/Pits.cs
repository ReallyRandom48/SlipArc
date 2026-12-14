using System;
using Slip;
public static partial class Checks
{
    static void PitTests()
    {
        int repaired = 0;
        for (int k = 0; k < TrackSpline.RouteCount; k++)
        {
            var t = new TrackSpline(TrackSpline.Venue(k / 2), TrackSpline.Variant(k / 2), k % 2 == 1);
            var r = new RaceManager(t) { auto = true, time = 0, combat = false };
            var c = r.pilot;
            c.Reset(t, t.length - 330);
            c.energy = 35;
            c.velocity = c.pose.f * 76;
            c.laps.passed = 11;
            c.laps.previous = c.distance;
            var a = t.At(0);
            if (a.gap < 6 || PitLane.Surface(a, a.width + 3) || !PitLane.Surface(a, PitLane.Center(a)))
                throw new Exception("pit geometry");
            bool entered = false;
            for (int i = 0; i < 1300 && c.distance < t.length + 160; i++)
            {
                r.Tick(default, .01f);
                if (c.section.gap > 4 && PitLane.Inside(c.section, c.side))
                    entered = true;
            }
            if (entered && c.energy > 60 && c.laps.laps == 1 && c.distance >= t.length + 160)
                repaired++;
            else
                Log("pit failure " + k + " entered " + entered + " energy " + c.energy + " d " + (c.distance - t.length));
        }
        Assert(repaired == TrackSpline.RouteCount, "pit entry, repair, gate and exit on all 154 routes");
    }
}
