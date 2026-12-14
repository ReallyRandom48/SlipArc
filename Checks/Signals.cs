using System;
using System.Collections.Generic;
using Slip;
public static partial class Checks
{
    sealed class Screen : ICanvas
    {
        public List<string> glyph = new List<string>();
        public int markers, needles;
        public string caption = "", ammo = "";
        public void Line(int x, int y, int endX, int endY, int width, int color) { if (width == 4 && color == 0xf3fbff) needles++; }
        public void Rect(int x, int y, int w, int h, int color)
        {
            if (x >= 462 && x < 498 && y >= 23 && y < 60)
                glyph.Add(x + "," + y + "," + w);
        }
        public void Text(int x, int y, int size, int color, string value)
        {
            if (x >= 389 && x < 571 && y == 62)
                caption = value;
            if (value == "BOOST" || value == "PICKUP") markers++;
            if (y == 86)
                ammo = value;
        }
    }
    static void Signals()
    {
        var g = new Game();
        g.Setup();
        g.cam.cockpit = true;
        g.race.time = 1;
        var boost = g.race.pads.Find(p => p.type == PadType.Surge);
        g.ship.Reset(g.track, boost.at - 40);
        g.Frame(.016f);
        var hud = new Screen();
        g.Paint(hud);
        Assert(hud.markers > 0 && hud.needles == 2, "cockpit markers and both analog needles");
        boost.cool = 1;
        var cooled = new Screen();
        g.Paint(cooled);
        Assert(cooled.markers == hud.markers - 1, "cooldown removes boost pointer");
        g.cam.cockpit = false;
        var unique = new HashSet<string>();
        foreach (Item item in Enum.GetValues(typeof(Item)))
        {
            if (item == Item.Empty)
                continue;
            g.ship.item = item;
            var canvas = new Screen();
            g.Paint(canvas);
            if (canvas.glyph.Count == 0 || canvas.caption != ItemNames.Labels[(int)item].ToUpperInvariant())
                throw new Exception("Missing pickup " + item);
            unique.Add(string.Join(";", canvas.glyph));
        }
        Assert(unique.Count == 10, "distinct top centre item symbols and labels");
        g.ship.Impact(12);
        Assert(g.ship.damagePulse > .5f && g.ship.energyBeforeHit > g.ship.energy, "damage feedback");
        g.mode = Mode.Practice;
        g.Setup();
        g.ship.Impact(12);
        g.race.time = 1;
        for (int i = 0; i < 60; i++)
            g.Tick(.01f);
        Assert(g.ship.damagePulse == 0, "damage decays");
        var t = g.track;
        var c = g.ship;
        var pit = g.race.pads.Find(p => p.type == PadType.Service);
        c.Reset(t, pit.at, t.At(pit.at).width - 3);
        Assert(!pit.Contains(c, t.length), "main road cannot collect repairs");
        c.Reset(t, pit.at, pit.lane);
        Assert(pit.Contains(c, t.length), "repair lane detection");
        c.Reset(t, 0);
        c.velocity = c.pose.f * c.limit;
        for (int i = 0; i < 100; i++)
            g.cam.Follow(c, false, .01f);
        Assert(c.limit > 105 && g.cam.fov > 88, "higher cruise speed and wider camera");
    }
}


