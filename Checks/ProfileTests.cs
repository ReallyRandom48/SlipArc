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
        void Press(int key)
        {
            var pressed = new bool[512];
            pressed[key] = true;
            h.Input(new bool[512], pressed);
        }
        h.Go(Page.Options);
        h.cursor = 11;
        Press(13);
        Assert(h.page == Page.Reset && h.cursor == 0 && h.Row(0) == "Cancel", "reset defaults to cancel");
        Press(13);
        Assert(h.page == Page.Options && h.profile.stage == 1, "cancel preserves progress");
        Press(13);
        Press(40);
        Press(27);
        Assert(h.page == Page.Options && h.profile.stage == 1, "escape cancels reset");
        h.high = false;
        h.volume[1] = .23f;
        h.bind[0] = 70;
        h.profile.cups = 3;
        h.profile.medals = 7;
        h.profile.starts = 6;
        h.profile.levels[0] = 4;
        h.Save();
        File.WriteAllText(Path.Combine(root, "echo-2-3.json.bak"), "{}");
        File.WriteAllText(Path.Combine(root, "music.json"), "{}");
        Press(13);
        Press(40);
        Press(13);
        var reset = new Game();
        reset.Restore();
        Assert(h.page == Page.Main && h.status == "All progress reset" &&
            reset.profile.stage == 0 && reset.profile.credits == 0 && reset.profile.cups == 0 &&
            reset.openVenues == 3 && reset.profile.medals == 0 && reset.profile.levels[0] == 0 &&
            Array.TrueForAll(reset.profile.bestRun, v => v == 0) &&
            Array.TrueForAll(reset.profile.bestLap, v => v == 0) &&
            Directory.GetFiles(root, "echo-*").Length == 0, "confirmed reset clears progress and ghosts");
        Assert(!reset.high && reset.volume[1] == .23f && reset.bind[0] == 70 &&
            File.Exists(Path.Combine(root, "music.json")), "reset preserves preferences and music");
        Assert(Disk.Read<Profile>("profile.json.bak").starts == 0, "reset clears recovery copy");
        foreach (var f in Directory.GetFiles(root))
            File.Delete(f);
        Directory.Delete(root);
        Disk.root = null;
    }
}
