using System;
namespace Slip
{
    public interface ICanvas
    {
        void Line(int x, int y, int endX, int endY, int width, int color);
        void Rect(int x, int y, int w, int h, int color);
        void Text(int x, int y, int size, int color, string value);
    }
    public sealed partial class Game
    {
        const int Ink = 0x081626, White = 0xf3fbff, Mint = 0x4afad3, Dim = 0x99afc4, Orange = 0xff8353;
        public static string Stamp(float t) => t <= 0 ? "--:--.---" : ((int)t / 60).ToString("00") + ":" + (t % 60).ToString("00.000");
        static readonly string[] layouts = { "01", "02", "03", "04 Switchback", "05 Skybridge", "06 Caldera", "07 Narrows", "08 Highline", "09 Slipstream", "10 Overpass", "11 Ridgeline" };
        static string[] difficulty = { "Rookie", "Pro", "Elite" };
        static string[] volumes = { "Master", "Music", "Effects", "Voice", "Ambient" };
        public string Row(int i)
        {
            switch (page)
            {
                case Page.Main:
                    return new[] { "Arcade", "Flight lab", "League", "Time trial", "Zone", "Challenge", "Custom race", "Upgrade bay", "Records", "Settings", "Soundtrack", "Exit" }[i];
                case Page.Hangar:
                    return i == 0 ? "<   " + teams[team].team + "   >" : i == Rows() - 1 ? "Choose circuit" : goals[challenge];
                case Page.Garage:
                    return i == 0 ? "<   " + teams[team].team + "   >" : i == 7 ? "Back" : categories[i - 1] + "   " + profile.levels[team * 6 + i - 1] + "/5    " + Price(i - 1) + " cr";
                case Page.Records:
                    return i == 0 ? "<   " + Teams.Places[theme] + " " + (layout + 1) + (reverse ? "R" : "F") + "   >" : "Back";
                case Page.Course:
                    if (i == 6 && mode == Mode.Custom)
                        return pickups ? "Items     /     Enabled" : "Items     /     Off";
                    if (i == Rows() - 1)
                        return mode == Mode.League ? "Start round " + (profile.stage + 1) + " / 3" : "Launch";
                    return new[] { "<   " + Teams.Places[theme] + "   >", "Layout  /  " + layouts[layout], "Direction     /     " + (reverse ? "Reverse" : "Forward"), "AI     /     " + difficulty[skill], "Grid     /     " + count, "Laps     /     " + laps, "Launch" }[i];
                case Page.Pause:
                    return new[] { "Resume", "Restart", "Return to menu" }[i];
                case Page.Results:
                    return i == 0 ? (mode == Mode.League && profile.stage > 0 ? "Next round" : "Race again") : "Return to menu";
                case Page.Options:
                    return i == 0 ? "Steering     " + sensitivity.ToString("0.0") : i == 1 ? "Dead zone     " + (int)(dead * 100) + "%" : i == 2 ? "Detail     " + (high ? "Full" : "Low") : i < 8 ? volumes[i - 3] + "     " + (int)(volume[i - 3] * 100) + "%" : i == 8 ? "Key bindings" : i == 9 ? "Gamepad" : i == 10 ? "Weapon sounds" : i == 11 ? "Reset all progress" : "Done";
                case Page.Reset:
                    return i == 0 ? "Cancel" : "Erase all progress";
                case Page.Sounds:
                    return SoundRow(i);
                case Page.Gamepad:
                    return i == 8 ? "Back" : padActions[i] + "    /    " + padLabels[padMap[i]];
                case Page.Bind:
                    return i == 10 ? "Back" : actions[i] + "    " + (waiting && i == cursor ? "Press key" : bind[i] == 27 ? "Esc" : bind[i] == 32 ? "Space" : bind[i] >= 48 && bind[i] <= 90 ? ((char)bind[i]).ToString() : "#" + bind[i]);
                default:
                    return "Back";
            }
        }
        public void Paint(ICanvas h)
        {
            if (page == Page.Soundtrack) { DrawSoundtrack(h); return; }
            if (page == Page.Race) toast.Draw(h, soundtrack, true, cam.cockpit);
            if (page == Page.Race)
            {
                var s = ship;
                var l = s.laps;
                if (cam.cockpit)
                    Cockpit(h);
                FlightData(h);
                ItemHud(h);
                h.Rect(22, 20, 232, 74, Ink);
                h.Rect(22, 20, 5, 74, Mint);
                h.Text(39, 27, 13, Dim, mode + "    /    " + Teams.Places[theme]);
                h.Text(39, 50, 26, White, survival ? "ZONE " + zone : mode == Mode.Practice ? "FLIGHT LAB" : "P " + s.rank + " / " + race.field.Length + "   L " + (l.laps + 1) + "/" + race.total);
                h.Rect(721, 20, 217, 74, Ink);
                h.Text(737, 31, 19, White, "LAP    " + Stamp(race.time - l.start));
                h.Text(737, 61, 15, Mint, survival ? "RECORD  " + profile.bestZone + "    " + (int)(race.time * 100) : "BEST   " + Stamp(l.best));
                if (cam.cockpit)
                    Feedback(h);
                else
                {
                    h.Rect(22, 444, 260, 74, Ink);
                    h.Text(36, 455, 17, White, "ENERGY   " + (int)s.energy + "    /    " + (int)s.stats.shield);
                    h.Rect(36, 490, 228, 9, 0x324660);
                    Feedback(h);
                    h.Rect(36, 490, (int)(228 * s.energy / s.stats.shield), 9, s.energy < 25 ? Orange : Mint);
                    h.Rect(730, 444, 208, 74, Ink);
                    h.Text(748, 454, 40, s.boost > 0 ? Mint : White, ((int)(s.speed * 3.6)).ToString("000"));
                    h.Text(848, 474, 15, Dim, "KM/H");
                }
                if (race.time < .65f)
                    h.Text(443, 155, 59, White, race.time < 0 ? Math.Ceiling(-race.time).ToString() : "GO");
                else if (l.wrong || s.energy < 24 || s.outOfRace)
                    h.Text(381, 110, 24, Orange, s.outOfRace ? "SIGNAL LOST" : l.wrong ? "WRONG WAY" : "LOW ENERGY");
                MissileDisplay(h);
                h.Rect(300, 501, 360, 3, Dim);
                foreach (var c in race.field)
                    if (!c.outOfRace)
                        h.Rect(300 + (int)(360 * M.Wrap(c.distance, track.length) / track.length), 497, 5, 11, c.id == 0 ? Mint : Orange);
                return;
            }
            h.Rect(0, 0, 374, 540, Ink);
            h.Rect(374, 0, 4, 540, Mint);
            h.Rect(30, 31, 27, 6, Mint);
            h.Rect(61, 31, 9, 6, Orange);
            h.Text(81, 25, 14, Mint, "CIRCUIT SERIES     /     " + profile.credits + " CR");
            h.Text(27, 52, 43, White, page == Page.Main ? "SLIP ARC" : page.ToString().ToUpperInvariant());
            if (page == Page.Sounds)
                SoundInfo(h);
            if (page == Page.Reset)
            {
                h.Text(32, 229, 19, Orange, "This cannot be undone.");
                h.Text(32, 269, 16, White, "Erase credits, upgrades, unlocks,");
                h.Text(32, 294, 16, White, "league progress, medals, records");
                h.Text(32, 319, 16, White, "and time trial ghosts.");
                h.Text(32, 365, 15, Mint, "Settings and music will stay.");
            }
            int step = page == Page.Options ? 26 : Rows() == 12 ? 28 : Rows() > 8 ? 31 : 44;
            for (int i = 0; i < Rows(); i++)
            {
                int y = 117 + i * step;
                h.Rect(29, y, 315, step - 4, cursor == i ? Mint : 0x132940);
                h.Text(43, y + (step - 24) / 2, 18, cursor == i ? Ink : White, Row(i));
            }
            if (page == Page.Course || page == Page.Records)
                RouteChart(h);
            if (page == Page.Course && mode == Mode.Arcade)
                h.Text(32, 435, 14, Dim, openVenues + " / 7 venues    |    All open in Custom race");
            if (page == Page.Course && mode == Mode.League)
            {
                h.Text(33, 209, 19, White, "Cup " + (profile.cups + 1) + "     /     " + difficulty[skill]);
                h.Text(33, 240, 16, Dim, "Podium unlocks the next cup");
                h.Text(33, 268, 16, Mint, "Series points     " + profile.points[0]);
            }
            if (page == Page.Hangar || page == Page.Garage)
                h.Text(32, 430, 14, Dim, "Team entries   /   " + profile.runs[team]);
            if (page == Page.Records)
            {
                h.Text(34, 235, 18, White, "Lap     " + Stamp(profile.bestLap[key]));
                h.Text(34, 268, 18, White, "Trial     " + Stamp(profile.bestRun[key]));
                h.Text(34, 301, 18, White, "Highest zone    " + profile.bestZone);
                h.Text(34, 334, 18, White, "League podiums    " + profile.cups);
                h.Text(34, 367, 18, White, "Qualifying runs    " + profile.starts);
            }
            if (page == Page.Results)
            {
                h.Text(32, 218, 16, Mint, "+" + reward + " CR    /    " + status);
                if (race.field.Length > 8)
                    h.Rect(588, 28, 344, 244, Ink);
                for (int j = 1; j <= race.field.Length; j++)
                    foreach (var c in race.field)
                        if (c.rank == j)
                            h.Text(j <= 8 ? 35 : 606, j <= 8 ? 236 + j * 25 : 48 + (j - 9) * 26, 16, c.id == 0 ? Mint : White, j.ToString("00") + "     " + c.stats.team + "    " + (c.outOfRace ? "OUT" : c.finish > 0 ? Stamp(c.finish) : ((int)c.distance) + " m") + (mode == Mode.League ? "    " + profile.points[c.id] + " pt" : ""));
            }
            else
                h.Text(30, 463, 14, Orange, status);
            h.Text(29, 488, 13, Dim, page == Page.Course ? "LEFT / RIGHT   Edit      ENTER   Launch" : "ARROWS   Select      ENTER   Confirm");
            h.Text(29, 509, 13, Mint, "ESC   Back      /      Gamepad supported");
            h.Rect(458, 412, 475, 99, Ink);
            var spec = teams[team];
            if (page == Page.Garage)
            {
                spec = spec.Copy();
                Tune(spec, team);
            }
            Logo(h, 879, 428, spec.paint);
            h.Text(476, 423, 21, spec.paint, spec.team.ToUpperInvariant() + "   /   " + Teams.Places[theme]);
            h.Text(476, 455, 15, White, page == Page.Results && survival ? "Zone " + zone + "    /    Score " + (int)(race.time * 100) : page == Page.Results ? (ship.outOfRace ? "Eliminated" : "Place " + ship.rank + "     " + Stamp(ship.finish)) + "     Best " + Stamp(ship.laps.best) : spec.bio);
            h.Text(476, 480, 14, Dim, "SPEED  " + (int)(spec.top * 3.6) + "     TURN  " + spec.turn.ToString("0.00") + "     SHIELD  " + (int)spec.shield);
            toast.Draw(h, soundtrack, false);
        }
    }
}
