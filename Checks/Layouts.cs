using Slip;
public static partial class Checks
{
    static void Layouts()
    {
        int completed = 0;
        float worst = 100;
        for (int t = 0; t < 7; t++)
            for (int l = 0; l < 3; l++)
                for (int d = 0; d < 2; d++)
                {
                    var track = new TrackSpline(t, l, d == 1);
                    var r = new RaceManager(track) { total = 1, auto = true, combat = false };
                    for (int j = 0; j < 9500 && !r.ended; j++)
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
        Assert(completed == 42, "all 42 circuits completed by solo AI");
    }
}
