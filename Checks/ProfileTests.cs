using System;
using System.IO;
using Slip;
public static partial class Checks
{
    static void Progress()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Disk.root = root;
        var g = new Game();
        g.profile.credits = 500;
        g.Save();
        g.Purchase(0);
        var h = new Game();
        h.Restore();
        Assert(h.profile.credits == 400 && h.profile.levels[0] == 1, "JSON and upgrades");
        File.WriteAllText(Path.Combine(root, "profile.json"), "{broken");
        h.Restore();
        Assert(h.profile.credits == 500, "backup recovery");
        h.mode = Mode.Trial;
        h.Setup();
        h.race.auto = true;
        for (int i = 0; i < 25000 && h.page == Page.Race; i++)
            h.Tick(.01f);
        Assert(h.page == Page.Results && h.ship.finish > 0, "trial finish");
        h.Setup();
        h.race.time = 1;
        Assert(h.ghostVisible && h.ghostPose.p.Length() > 1, "trial recording and playback");
        h.mode = Mode.Zone;
        h.Setup();
        h.race.auto = true;
        for (int i = 0; i < 1430; i++)
            h.Tick(.01f);
        Assert(h.zone >= 2 && h.ship.speed > 25, "survival auto throttle");
        h.mode = Mode.League;
        h.Setup();
        h.race.auto = true;
        for (int i = 0; i < 30000 && h.page == Page.Race; i++)
            h.Tick(.01f);
        Assert(h.page == Page.Results && h.profile.stage == 1 && h.profile.points[1] > 0, "league scoring");
        foreach (var f in Directory.GetFiles(root))
            File.Delete(f);
        Directory.Delete(root);
        Disk.root = null;
    }
}
