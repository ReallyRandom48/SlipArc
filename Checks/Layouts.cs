using Slip;
public static partial class Checks
{
    static void Layouts()
    {
        var legacy = new Profile { bestLap = new float[42], bestRun = new float[42] };
        legacy.bestLap[41] = 32;
        Assert(legacy.Valid() && legacy.bestLap[41] == 32 && legacy.bestRun.Length == TrackSpline.RouteCount, "legacy records expanded");
        var recent = new Profile { bestLap = new float[112], bestRun = new float[112] };
        recent.bestRun[111] = 98;
        Assert(recent.Valid() && recent.bestRun[111] == 98 && TrackSpline.Circuit(6, 7) == 55, "eight-layout records preserved");
        int completed = 0;
        float worst = 100;
        for (int t = 0; t < 7; t++)
            for (int l = 0; l < TrackSpline.LayoutCount; l++)
                for (int d = 0; d < 2; d++)
                {
                    int id = TrackSpline.Circuit(t, l);
                    if (TrackSpline.Venue(id) != t || TrackSpline.Variant(id) != l)
                        throw new System.Exception("Circuit index mismatch");
                    var track = new TrackSpline(t, l, d == 1);
                    var r = new RaceManager(track) { total = 1, auto = true, combat = false };
                    for (int j = 0; j < (l >= 8 ? 16000 : 9500) && !r.ended; j++)
                        r.Tick(default, .01f);
                    if (!r.ended)
                        Log("Stall " + t + " " + l + " " + d + " at " + r.pilot.distance);
                    else if (!r.pilot.outOfRace)
                        completed++;
                    else
                        Log("eliminated " + t + " " + l + " " + d);
                    worst = System.Math.Min(worst, r.pilot.energy);
                }
        Log("Lowest energy remaining " + worst);
        Assert(completed == TrackSpline.RouteCount, "all 154 circuits completed by solo AI");
    }
}
