using System;
using System.Collections.Generic;
using System.IO;
namespace Slip
{
    public sealed partial class Game
    {
        public Profile profile = new Profile();
        public int zone, challenge, reward, standing = 1;
        public int key => TrackSpline.Circuit(theme, layout) * 2 + (reverse ? 1 : 0);
        public string ghostName => "echo-" + key + "-" + laps + ".json";
        public Ghost echo;
        public List<Trace> tape = new List<Trace>();
        public bool ghostVisible => mode == Mode.Trial && page == Page.Race && echo?.frames != null && race.time >= 0 && race.time * 20 < echo.frames.Length - 1;
        public Pose ghostPose
        {
            get
            {
                float t = race.time * 20;
                int i = (int)t;
                Pose x = echo.frames[i].Pose, y = echo.frames[i + 1].Pose;
                return new Pose(System.Numerics.Vector3.Lerp(x.p, y.p, t - i), System.Numerics.Vector3.Lerp(x.f, y.f, t - i), System.Numerics.Vector3.Lerp(x.u, y.u, t - i));
            }
        }
        public static readonly string[] categories = { "Engine", "Acceleration", "Handling", "Shield", "Airbrakes", "Item power" };
        public static readonly string[] goals = { "Lap below 36 seconds", "Finish on the podium", "Survive 6 zones", "Win in Aster", "Finish above 70% shield" };
        public void Restore()
        {
            Profile save = Disk.Read<Profile>("profile.json");
            if (save == null || !save.Valid())
                save = Disk.Read<Profile>("profile.json.bak");
            if (save == null || !save.Valid())
                return;
            profile = save;
            padMap = save.pad;
            bind = save.keys;
            sensitivity = save.sensitivity;
            dead = save.dead;
            high = save.high;
            volume = save.volume;
        }
        public void Save()
        {
            profile.pad = padMap;
            profile.keys = bind;
            profile.high = high;
            profile.sensitivity = sensitivity;
            profile.dead = dead;
            profile.volume = volume;
            if (!Disk.Write("profile.json", profile) && Disk.root != null)
                status = "Save unavailable";
        }
        void ReturnToSettings()
        {
            Go(Page.Options);
            cursor = 11;
        }

        void ResetProgress()
        {
            var fresh = new Profile {
                pad = padMap, keys = bind, high = high, sensitivity = sensitivity,
                dead = dead, volume = volume
            };
            if (!Disk.Write("profile.json", fresh))
            {
                cursor = 0;
                status = "Reset failed. Check save folder access.";
                return;
            }
            profile = fresh;
            // A second atomic save replaces the pre-reset recovery copy.
            bool clean = Disk.Write("profile.json", fresh);
            try
            {
                foreach (string file in Directory.GetFiles(Disk.root, "echo-*.json*"))
                    if (System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(file),
                        @"^echo-[0-9]+-[0-9]+\.json(\.(bak|tmp))?\z"))
                        File.Delete(file);
            }
            catch (IOException) { clean = false; }
            catch (UnauthorizedAccessException) { clean = false; }

            echo = null;
            tape.Clear();
            team = theme = layout = challenge = zone = reward = 0;
            standing = 1;
            reverse = false;
            mode = Mode.Arcade;
            Go(Page.Main);
            Setup(true);
            status = clean ? "All progress reset" : "Reset saved. Backup or ghost cleanup failed.";
        }

        public void Tune(ShipStats s, int id)
        {
            int i = id * 6;
            int[] u = profile.levels;
            s.top *= 1 + .019f * u[i];
            s.thrust *= 1 + .033f * u[i + 1];
            s.turn *= 1 + .025f * u[i + 2];
            s.shield += 5 * u[i + 3];
            s.brakes *= 1 + .04f * u[i + 4];
            s.power *= 1 + .033f * u[i + 5];
        }
        public int Price(int i) => 100 + 75 * profile.levels[team * 6 + i];
        public void Purchase(int i)
        {
            int price = Price(i);
            if (profile.levels[team * 6 + i] >= 5)
            {
                status = "Fully tuned";
                return;
            }
            if (profile.credits < price)
            {
                status = "More credits required";
                return;
            }
            profile.credits -= price;
            profile.levels[team * 6 + i]++;
            status = "Upgrade installed";
            Save();
        }
        public bool survival => mode == Mode.Zone || mode == Mode.Challenge && challenge == 2;
        public int openVenues => Math.Min(7, 3 + profile.starts);
        public bool solo => survival || mode == Mode.Practice || mode == Mode.Trial;

        public void ChooseLeague()
        {
            if (profile.stage > 0)
            {
                team = profile.leagueTeam;
                count = profile.leagueCount;
            }
            else
            {
                profile.leagueTeam = team;
                count = profile.leagueCount = 8;
                Array.Clear(profile.points, 0, 16);
            }
            layout = profile.cups % TrackSpline.LayoutCount;
            theme = (profile.stage * 2 + profile.cups) % 7;
            reverse = profile.cups % 2 == 1;
            skill = profile.stage;
            laps = 3;
        }
        public void BeforeRun()
        {
            zone = 1;
            reward = 0;
            status = "";
            tape.Clear();
            echo = mode == Mode.Trial && profile.bestRun[key] > 0 ? Disk.Read<Ghost>(ghostName) : null;
        }
        void SeriesTick()
        {
            if (race.time < 0)
                return;
            if (mode == Mode.Trial && tape.Count < 36000 && tape.Count <= race.time * 20)
                tape.Add(new Trace(ship.Visual));
            if (survival)
            {
                zone = 1 + (int)(race.time / 10);
                ship.limit = 51 + zone * 6;
                ship.stats.thrust = 45 + zone * 4;
                ship.stats.turn = teams[team].turn * (1 + zone * .024f);
                if (mode == Mode.Challenge && zone >= 6)
                    race.ended = true;
            }
        }
        void Complete()
        {
            if (mode == Mode.Practice)
                return;
            if (!ship.outOfRace || survival && zone > 2)
                profile.starts++;
            profile.runs[team]++;
            float best = ship.laps.best;
            if (best > 0 && (profile.bestLap[key] == 0 || best < profile.bestLap[key]))
                profile.bestLap[key] = best;
            if (survival)
                profile.bestZone = Math.Max(zone, profile.bestZone);
            if (mode == Mode.Trial && ship.finish > 0 && (profile.bestRun[key] == 0 || ship.finish < profile.bestRun[key]))
            {
                profile.bestRun[key] = ship.finish;
                Disk.Write(ghostName, new Ghost { team = team, frames = tape.ToArray() });
            }
            reward = ship.outOfRace ? 10 : 80 + 25 * (race.field.Length - ship.rank);
            if (survival)
                reward = zone * 12;
            if (mode == Mode.League)
            {
                foreach (var c in race.field)
                    if (!c.outOfRace)
                        profile.points[c.id] += Math.Max(0, 10 - c.rank) + (c.rank == 1 ? 3 : 0);
                standing = 1;
                for (int i = 1; i < count; i++)
                    if (profile.points[i] > profile.points[0])
                        standing++;
                profile.stage++;
                if (profile.stage == 3)
                {
                    if (standing <= 3)
                    {
                        profile.cups++;
                        reward += 500;
                    }
                    status = "Series complete    /    Overall P" + standing;
                    profile.stage = 0;
                }
                else
                    status = "League P" + standing + "    /    " + profile.points[0] + " points";
            }
            if (mode == Mode.Challenge)
            {
                bool ok = !ship.outOfRace && (challenge == 0 ? best > 0 && best < 36 : challenge == 1 ? ship.rank <= 3 : challenge == 2 ? zone >= 6 : challenge == 3 ? ship.rank == 1 && team == 0 : ship.energy > .7f * ship.stats.shield);
                status = ok ? "Objective complete" : "Objective missed";
                if (ok)
                {
                    profile.medals |= 1 << challenge;
                    reward += 200;
                }
            }
            if (mode == Mode.Arcade && !ship.outOfRace && profile.starts <= 4)
                status = "Opened " + Teams.Places[openVenues - 1];
            profile.credits += reward;
            Save();
        }
    }
}
