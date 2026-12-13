using Slip;
public static partial class Checks
{
    static void Cannon()
    {
        var r = new RaceManager(new TrackSpline()) { time = 0 };
        var c = r.pilot;
        foreach (var spec in r.items)
            spec.weight = spec.kind == Item.Cannon ? 1 : 0;
        var pad = r.pads.Find(p => p.type == PadType.Item);
        r.Pickup(c, pad, .01f);
        Assert(c.item == Item.Cannon && c.rounds == 30, "cannon pickup starts full");
        int count = 0;
        r.sound = id => { if (id == ItemNames.Cue(Item.Cannon)) count++; };
        var held = new Drive { fire = true };
        r.Tick(held, .01f);
        r.Tick(held, .01f);
        r.Pickup(c, pad, .01f);
        for (int i = 0; i < 35; i++)
            r.Tick(default, .01f);
        Assert(count == 1 && c.rounds == 29, "tap, cooldown and release preserve ammo");
        for (int i = 0; i < 400; i++)
            r.Tick(held, .01f);
        Assert(count == 30 && c.rounds == 0 && c.item == Item.Empty, "held fire exhausts exactly 30 rounds");
        r.Pickup(c, pad, .01f);
        Assert(c.rounds == 30, "new pickup replenishes magazine");
        var g = new Game();
        g.Setup();
        g.ship.item = Item.Cannon;
        g.race.Fire(g.ship);
        var screen = new Screen();
        g.Paint(screen);
        Assert(screen.ammo == "29 / 30", "live cannon HUD count");
    }
}

