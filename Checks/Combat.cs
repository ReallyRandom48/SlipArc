using Slip;
public static partial class Checks
{
    static void Items()
    {
        var r = new RaceManager(new TrackSpline(), 2) { time = 0 };
        var a = r.pilot;
        var b = r.field[1];
        a.Reset(r.road, 2);
        b.Reset(r.road, 18);
        var item = r.pads.Find(p => p.type == PadType.Item);
        a.Reset(r.road, item.at - 5.9f, item.lane - 5.4f);
        Assert(item.Contains(a, r.road.length), "item collects near widened corner");
        a.Reset(r.road, item.at, item.lane + 5.6f);
        Assert(!item.Contains(a, r.road.length), "item lateral limit");
        a.Reset(r.road, item.at + 6.1f, item.lane);
        Assert(!item.Contains(a, r.road.length), "item longitudinal limit");
        a.Reset(r.road, 2);
        r.Pickup(a, item, .01f);
        Assert(a.item != Item.Empty && item.cool > 0, "item collection");
        a.item = Item.Missile;
        r.Acquire(a,.4f);
        r.Fire(a);
        for (int j = 0; j < 14; j++)
            r.Tick(new Drive(), .01f);
        Assert(b.energy < 100, "missile hit");
        var pit = r.pads.Find(p => p.type == PadType.Service);
        float energy = b.energy;
        r.Pickup(b, pit, .05f);
        Assert(b.energy > energy, "service lane");
        b.barrier = 0;
        b.Damage(500);
        r.Tick(new Drive(), .01f);
        Assert(b.outOfRace, "elimination");
    }
}

