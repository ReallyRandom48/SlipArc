using System;
using System.IO;
using Slip;
using V = System.Numerics.Vector3;
public static partial class Checks
{
    public static void Log(string s) => File.AppendAllText(Player.folder + "checks.txt", s + Environment.NewLine);
    static void Assert(bool ok, string s)
    {
        if (!ok)
            throw new Exception(s);
        Log("PASS " + s);
    }
    public static void Run()
    {
        MusicDecoders();
        MusicLibrary();
        WeaponAudio();
        MissileTests();
        Cannon();
        Signals();
        PitTests();
        Drivers();
        Inventory();
        Events();
        Controls();
        Scenery();
        Safety();
        Audio();
        Progress();
        Layouts();
        Menus();
        Items();
        Grid();
        Circuit();
        var road = new TrackSpline();
        var c = new ShipController(new ShipStats(), road, 0);
        c.pose.p += c.pose.u * 1.5f;
        for (int i = 0; i < 250; i++)
            c.Step(road, new Drive(), .01f);
        Assert(Math.Abs(V.Dot(c.pose.p - c.section.frame.p, c.normal) - 1.45f) < .15f, "hover equilibrium");
        var d = new Drive { gas = 1 };
        for (int i = 0; i < 140; i++)
            c.Step(road, d, .01f);
        Assert(c.speed > 26, "thrust " + c.speed);
        float v = c.speed;
        for (int i = 0; i < 60; i++)
            c.Step(road, new Drive { left = 1, right = 1 }, .01f);
        Assert(c.speed < v * .7, "both brakes");
        for (int s = -1; s <= 1; s += 2)
        {
            c.Reset(road, 0);
            for (int i = 0; i < 45; i++)
                c.Step(road, new Drive { left = s < 0 ? 1 : 0, right = s > 0 ? 1 : 0 }, .01f);
            Assert(c.yaw * s > .4, "brake yaw " + s);
        }
        c.Reset(road, 0);
        c.velocity = V.UnitY * 13;
        for (int i = 0; i < 300; i++)
            c.Step(road, new Drive(), .01f);
        Assert(c.grounded && Math.Abs(V.Dot(c.velocity, c.normal)) < 1, "landing");
    }
}
