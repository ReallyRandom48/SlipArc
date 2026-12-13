using Slip;
public static partial class Checks
{
    static void Menus()
    {
        Game g = new Game();
        bool[] k = new bool[512], p = new bool[512];
        void Hit(int n)
        {
            p[n] = true;
            g.Input(k, p);
            p[n] = false;
        }
        Hit(13);
        Hit(39);
        Hit(40);
        Hit(13);
        Assert(g.page == Page.Course && g.team == 1, "hangar and course");
        Hit(38);
        Hit(13);
        g.Tick(.01f);
        float t = g.race.time;
        Hit(27);
        g.Tick(.01f);
        Assert(g.page == Page.Pause && t == g.race.time, "pause countdown");
        Hit(40);
        Hit(13);
        Assert(g.page == Page.Race && g.race.time == -3, "restart");
        g.Input(k, p, new PadInput { start = true });
        Assert(g.page == Page.Pause, "synthetic gamepad start");
    }
}
