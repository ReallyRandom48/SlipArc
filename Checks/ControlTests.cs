using Slip;
using V = System.Numerics.Vector3;
public static partial class Checks
{
    static void Controls()
    {
        Game g = new Game();
        bool[] keys = new bool[512], p = new bool[512];
        void Press(int i)
        {
            p[i] = true;
            g.Input(keys, p);
            p[i] = false;
        }
        Press(13);
        Press(13);
        Press(13);
        Assert(g.page == Page.Race, "quick launch through three screens");
        g.race.time = 0;
        keys[87] = true;
        g.Input(keys, p);
        for (int i = 0; i < 100; i++)
            g.Tick(.01f);
        Assert(g.ship.speed > 22, "keyboard acceleration");
        keys[87] = false;
        keys[81] = true;
        g.Input(keys, p);
        for (int i = 0; i < 20; i++)
            g.Tick(.01f);
        Assert(g.ship.yaw < -.4f, "keyboard left brake");
        g.RemapPad(0, 1);
        g.Input(new bool[512], p, new PadInput { brake = .8f });
        Assert(g.drive.gas > .75f, "swapped trigger");
        g.ship.pose.u = -g.ship.pose.u;
        g.ship.normal = g.ship.pose.u;
        g.Tick(.01f);
        Assert(V.Dot(g.ship.pose.u, g.ship.section.frame.u) > .9f, "inverted recovery");
        var c = g.race.field[1];
        c.stuck = 4;
        c.progressMark = c.distance;
        c.ai.Think(g.race, c, .01f);
        Assert(c.stuck == 0 && c.speed < 1, "AI stuck recovery");
        g.Go(Page.Bind);
        Press(13);
        Press(70);
        Assert(g.bind[0] == 70, "key rebind");
        g.mode = Mode.Custom;
        g.Go(Page.Course);
        g.cursor = 5;
        g.laps = 1;
        Press(37);
        Assert(g.laps == 30, "lap selector wraps to 30");
        g.Setup();
        Assert(g.race.total == 30, "30 lap custom race");
        g.Go(Page.Course);
        g.cursor = 6;
        Assert(g.Rows() == 8 && g.Row(6).StartsWith("Items") && g.Row(7) == "Launch", "custom race menu");
        Press(39);
        Press(13);
        Assert(!g.race.combat && g.ship.limit == g.teams[0].top, "custom items toggle and team speed");
    }
}
