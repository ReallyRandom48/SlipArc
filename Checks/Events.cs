using Slip;
public static partial class Checks
{
    static void Events()
    {
        var g = new Game();
        g.mode = Mode.League;
        for (int n = 0; n < 3; n++)
        {
            g.Setup();
            g.race.auto = true;
            for (int i = 0; i < 36000 && g.page == Page.Race; i++)
                g.Tick(.01f);
            if (g.page != Page.Results || g.profile.stage != (n + 1) % 3)
                throw new System.Exception("League round " + n);
        }
        Assert(g.profile.credits > 0 && g.profile.points[1] > 0, "three-event season");
        g.mode = Mode.Challenge;
        g.challenge = 2;
        g.Setup();
        g.race.auto = true;
        for (int i = 0; i < 5900 && g.page == Page.Race; i++)
            g.Tick(.01f);
        Assert(g.page == Page.Results && g.zone == 6 && (g.profile.medals & 4) > 0, "survival objective");
        g.mode = Mode.Arcade;
        g.Setup();
        g.ship.energy = 0;
        g.race.time = 0;
        for (int i = 0; i < 160; i++)
            g.Tick(.01f);
        Assert(g.page == Page.Results && g.ship.outOfRace, "elimination results");
        for (int i = 0; i < 8; i++)
        {
            var r = new RaceManager(new TrackSpline(), 2) { time = 0 };
            var c = r.pilot;
            c.team = i;
            c.item = Item.Signature;
            r.Fire(c);
            Assert(System.Array.Exists(r.pool, b => b.live) && c.item == Item.Empty, "team pickup " + i);
        }
    }
}
