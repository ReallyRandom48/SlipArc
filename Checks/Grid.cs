using Slip;
public static partial class Checks
{
    static void Grid()
    {
        var r = new RaceManager(new TrackSpline(), 8) { total = 1, auto = true };
        for (int i = 0; i < 9000 && !r.ended; i++)
            r.Tick(new Drive(), .01f);
        Log("field at finish " + string.Join(", ", System.Array.ConvertAll(r.field, c => ((int)c.distance).ToString())));
        Assert(r.pilot.finish > 0 && r.field[6].distance > r.road.length * .6f, "AI circuit");
        Assert(System.Array.Exists(r.field, c => c.rank == 1), "leader");
    }
}
