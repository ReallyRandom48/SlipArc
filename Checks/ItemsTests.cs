using Slip;
public static partial class Checks
{
    static void Inventory()
    {
        for (int i = 1; i <= 10; i++)
        {
            var r = new RaceManager(new TrackSpline(), 2) { time = 0 };
            var a = r.pilot;
            var b = r.field[1];
            a.Reset(r.road, 2);
            b.Reset(r.road, i == 3 ? -2 : 15);
            a.item = (Item)i;
            if(a.item==Item.Missile) r.Acquire(a,.4f);
            r.Fire(a);
            if (i == 8)
            {
                a.Damage(80);
                Assert(a.energy == 100, "barrier");
            }
            else if (i == 9)
                Assert(a.boost > 1, "turbo");
            else
            {
                for (int j = 0; j < 19; j++)
                    r.Tick(default, .01f);
                Assert(b.energy < 100, "item hit " + (Item)i);
            }
        }
        var road = new TrackSpline();
        var r2 = new RaceManager(road, 2) { time = 0 };
        var ship = r2.pilot;
        ship.item = Item.Anchor;
        r2.Fire(ship);
        r2.field[1].outOfRace = true;
        for (int i = 0; i < 2250; i++)
            r2.Tick(default, .01f);
        Assert(!System.Array.Exists(r2.pool, b => b.live), "anchor expiry");
    }
}

