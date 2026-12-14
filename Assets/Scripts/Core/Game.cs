using System;
using static Slip.M;
namespace Slip
{
    public enum Page
    {
        Main, Hangar, Course, Race, Pause, Results, Options, Records, Garage, Bind, Gamepad, Sounds, Soundtrack, Reset
    }
    public enum Mode
    {
        Arcade, Practice, League, Trial, Zone, Challenge, Custom
    }
    public struct PadInput
    {
        public float x, y, gas, brake;
        public bool recover, left, right, fire, back, start, cam, rear, up, down, prev, next;
    }
    public sealed partial class Game
    {
        public TrackSpline track;
        public RaceManager race;
        public ShipController ship => race.pilot;
        public Chase cam = new Chase();
        public ShipStats[] teams = Teams.Create();
        public Page page = Page.Main;
        public Mode mode;
        public const int MaxLaps = 30;
        public int cursor, team, theme, layout, skill = 1, count = 8, laps = 3;
        public float clock;
        public bool reverse, exit;
        public Drive drive;
        public Action<int> audio;
        public Action changed;
        public Func<int, int, bool, TrackSpline> factory = (a, b, c) => new TrackSpline(a, b, c);
        public string status = "";
        public int[] bind = { 87, 83, 65, 68, 81, 69, 32, 82, 67, 27 };
        public string[] actions = { "Accelerate", "Brake", "Left", "Right", "Left airbrake", "Right airbrake", "Use item", "Rear view", "Camera", "Pause" };
        public float sensitivity = 1, dead = .16f;
        public bool high = true;
        public float[] volume = { .7f, .45f, .8f, .6f, .4f };
        public bool waiting;
        PadInput old;
        public Game()
        {
            Setup(true);
        }
        public void Setup(bool preview = false)
        {
            if (!preview && mode == Mode.League)
                ChooseLeague();
            if (!preview && mode == Mode.Trial)
                laps = 3;
            track = factory(theme, layout, reverse);
            race = new RaceManager(track, preview || solo ? 1 : count);
            race.total = mode == Mode.Practice || survival ? 999999 : laps;
            race.immortal = mode == Mode.Practice || mode == Mode.Trial;
            race.combat = (mode != Mode.Custom || pickups) && !preview && !race.immortal && !survival;
            race.skill = skill;
            race.sound = n => audio?.Invoke(n);
            race.rivalSound = (kind, gain) => bank?.Play(kind, gain);
            for (int i = 0; i < race.field.Length; i++)
            {
                var c = race.field[i];
                c.team = (team + i) % 8;
                c.stats = teams[c.team].Copy();
                if (!preview && i == 0 && mode != Mode.Trial && !survival)
                    Tune(c.stats, c.team);
                c.energy = c.stats.shield;
                c.limit = c.stats.top;
            }
            cam = new Chase();
            drive = default;
            if (!preview)
            {
                BeforeRun();
                Go(Page.Race);
            }
            changed?.Invoke();
        }
        public void Go(Page to)
        {
            if (to == Page.Soundtrack) RefreshMusic();
            page = to;
            cursor = 0;
            waiting = false;
            status = "";
        }
        public void Tick(float dt)
        {
            if (page != Page.Race)
                return;
            if (survival)
            {
                drive.gas = 1;
                drive.brake = 0;
            }
            float before = race.time;
            race.Tick(drive, dt);
            SeriesTick();
            if (before < 0 && (int)Math.Ceiling(-before) != (int)Math.Ceiling(-race.time))
                audio?.Invoke(race.time >= 0 ? 8 : 7);
            if (race.ended)
            {
                Go(Page.Results);
                Complete();
            }
        }
        public void Frame(float dt)
        {
            soundtrack?.Update();
            if (page != Page.Pause)
                clock += dt;
            if (page == Page.Pause)
                return;
            if (page == Page.Race && (cam.cockpit || race.time > -.85f))
                cam.Follow(ship, drive.rear, dt);
            else
            {
                var p = ship.pose;
                float a = page == Page.Race ? (-race.time - .85f) * 1.22f : clock * .28f + .83f;
                var eye = p.At(Sin(a) * 8, 3.6f, -Cos(a) * 8);
                cam.view = new Pose(eye, p.p - eye - System.Numerics.Vector3.Cross(p.u, M.Unit(p.p - eye)) * (page == Page.Race ? 0 : 2.58f) - p.u * .45f, p.u);
                cam.fov = 51;
            }
        }
        public int Rows()
        {
            switch (page)
            {
                case Page.Main:
                    return 12;
                case Page.Soundtrack:
                    return 9 + musicRows.Count;
                case Page.Garage:
                    return 8;
                case Page.Reset:
                case Page.Records:
                    return 2;
                case Page.Hangar:
                    return mode == Mode.Challenge ? 3 : 2;
                case Page.Course:
                    return mode == Mode.League ? 1 : solo ? 4 : mode == Mode.Custom ? 8 : 7;
                case Page.Pause:
                    return 3;
                case Page.Results:
                    return 2;
                case Page.Options:
                    return 13;
                case Page.Sounds:
                    return 5;
                case Page.Gamepad:
                    return 9;
                case Page.Bind:
                    return 11;
                default:
                    return 1;
            }
        }
        public void Input(bool[] k, bool[] p, PadInput joy = default)
        {
            var prev = old;
            old = joy;
            bool hit = p[13] || joy.fire && !prev.fire;
            bool cancel = p[27] || joy.back && !prev.back;
            bool pause = p[bind[9]] || joy.start && !prev.start;
            if (!waiting && (p[33] || p[34]))
                soundtrack?.Step(p[33] ? -1 : 1);
            if (waiting)
            {
                for (int i = 1; i < 256; i++)
                    if (p[i])
                    {
                        if (i != 27 && i != 13)
                        {
                            int match = Array.IndexOf(bind, i);
                            if (match >= 0)
                                bind[match] = bind[cursor];
                            bind[cursor] = i;
                        }
                        waiting = false;
                        break;
                    }
                return;
            }
            if (page == Page.Race)
            {
                if (pause || cancel)
                {
                    Go(Page.Pause);
                    return;
                }
                if (p[bind[8]] || Button(joy, 6) > .5f && Button(prev, 6) <= .5f)
                    cam.cockpit = !cam.cockpit;
                if (p[8] || Button(joy, 7) > .5f && Button(prev, 7) <= .5f)
                {
                    float at = Math.Min(ship.distance, ship.laps.Next(track.length) - 3);
                    ship.Reset(track, at, track.At(at).divider > 0 ? 8 : 0);
                }
                float x = Math.Abs(joy.x) < dead ? 0 : Math.Sign(joy.x) * (Math.Abs(joy.x) - dead) / (1 - dead);
                drive = new Drive
                {
                    gas = k[bind[0]] || k[38] ? 1 : Button(joy, 0),
                    brake = k[bind[1]] || k[40] ? 1 : Button(joy, 1),
                    steer = Clamp(((k[bind[3]] || k[39] ? 1 : 0) - (k[bind[2]] || k[37] ? 1 : 0) + x) * sensitivity),
                    left = k[bind[4]] ? 1 : Button(joy, 2),
                    right = k[bind[5]] ? 1 : Button(joy, 3),
                    rear = k[bind[7]] || Button(joy, 5) > .5f,
                    fire = k[bind[6]] || Button(joy, 4) > .5f,
                    pitch = (k[88] ? 1 : k[90] ? -1 : joy.y)
                };
                return;
            }
            if (page == Page.Pause && pause)
            {
                Go(Page.Race);
                return;
            }
            if (cancel)
            {
                if (page == Page.Pause)
                    Go(Page.Race);
                else if (page == Page.Course)
                    Go(Page.Hangar);
                else if (page == Page.Reset)
                    ReturnToSettings();
                else if (page == Page.Bind || page == Page.Gamepad || page == Page.Sounds)
                    Go(Page.Options);
                else if (page != Page.Main)
                {
                    Save();
                    Go(Page.Main);
                    Setup(true);
                }
                return;
            }
            int y = p[38] || p[87] || joy.up && !prev.up ? -1 : p[40] || p[83] || joy.down && !prev.down ? 1 : 0;
            int dx = p[37] || p[65] || joy.prev && !prev.prev ? -1 : p[39] || p[68] || joy.next && !prev.next ? 1 : 0;
            if (y != 0)
            {
                cursor = (cursor + y + Rows()) % Rows();
                audio?.Invoke(0);
            }
            if (page == Page.Soundtrack)
            {
                MusicInput(hit, dx, p[32] || joy.cam && !prev.cam);
                return;
            }
            if (!hit && dx == 0)
                return;
            if (page != Page.Sounds)
                audio?.Invoke(0);
            int d = dx == 0 ? 1 : dx;
            switch (page)
            {
                case Page.Main:
                    if (hit)
                    {
                        if (cursor < 7)
                        {
                            mode = (Mode)cursor;
                            if (mode == Mode.League && profile.stage > 0)
                            {
                                ChooseLeague();
                                Setup(true);
                                Go(Page.Course);
                            }
                            else
                            {
                                if (mode == Mode.Arcade && theme >= openVenues)
                                {
                                    theme = 0;
                                    Setup(true);
                                }
                                Go(Page.Hangar);
                            }
                        }
                        else if (cursor == 7)
                            Go(Page.Garage);
                        else if (cursor == 8)
                            Go(Page.Records);
                        else if (cursor == 9)
                            Go(Page.Options);
                        else if (cursor == 10)
                            Go(Page.Soundtrack);
                        else
                        {
                            Save();
                            exit = true;
                        }
                    }
                    break;
                case Page.Hangar:
                    if (hit && (cursor == Rows() - 1 || cursor == 0))
                    {
                        if (mode == Mode.League && team > 4 + profile.starts)
                        {
                            status = "Finish more runs to enter with this team";
                            break;
                        }
                        if (mode == Mode.League)
                        {
                            ChooseLeague();
                            Setup(true);
                        }
                        Go(Page.Course);
                    }
                    else if (cursor == 1 && mode == Mode.Challenge)
                        challenge = (challenge + d + 5) % 5;
                    else if (cursor == 0)
                    {
                        team = (team + 8 + d) % 8;
                        Setup(true);
                    }
                    break;
                case Page.Course:
                    if (hit)
                    {
                        Setup();
                        break;
                    }
                    if (cursor == Rows() - 1)
                        break;
                    if (cursor == 0)
                    {
                        int unlocked = mode == Mode.Arcade ? openVenues : 7;
                        theme = (theme + unlocked + d) % unlocked;
                        Setup(true);
                    }
                    if (cursor == 1)
                    {
                        layout = (layout + TrackSpline.LayoutCount + d) % TrackSpline.LayoutCount;
                        Setup(true);
                    }
                    if (cursor == 2)
                    {
                        reverse = !reverse;
                        Setup(true);
                    }
                    if (cursor == 3)
                        skill = (skill + d + 3) % 3;
                    if (cursor == 4)
                        count = 2 + (count - 2 + 15 + d) % 15;
                    if (cursor == 5)
                        laps = 1 + (laps - 1 + MaxLaps + d) % MaxLaps;
                    if (cursor == 6 && mode == Mode.Custom)
                        pickups = !pickups;

                    break;
                case Page.Pause:
                    if (hit)
                    {
                        if (cursor == 0)
                            Go(Page.Race);
                        else if (cursor == 1)
                            Setup();
                        else
                        {
                            Go(Page.Main);
                            Setup(true);
                        }
                    }
                    break;
                case Page.Results:
                    if (hit)
                    {
                        if (cursor == 0)
                            Setup();
                        else
                        {
                            Go(Page.Main);
                            Setup(true);
                        }
                    }
                    break;
                case Page.Garage:
                    if (cursor == 0)
                    {
                        team = (team + d + 8) % 8;
                        Setup(true);
                    }
                    else if (hit && cursor <= 6)
                        Purchase(cursor - 1);
                    else if (hit)
                        Go(Page.Main);
                    break;
                case Page.Records:
                    if (cursor == 0)
                    {
                        int next = ((theme * TrackSpline.LayoutCount + layout) * 2 + (reverse ? 1 : 0) + TrackSpline.RouteCount + d) % TrackSpline.RouteCount;
                        theme = next / 2 / TrackSpline.LayoutCount;
                        layout = next / 2 % TrackSpline.LayoutCount;
                        reverse = next % 2 == 1;
                        Setup(true);
                    }
                    else if (hit)
                        Go(Page.Main);
                    break;
                case Page.Reset:
                    if (hit && y == 0)
                    {
                        if (cursor == 0) ReturnToSettings();
                        else ResetProgress();
                    }
                    break;
                case Page.Options:
                    if (cursor == 0)
                        sensitivity = Clamp(sensitivity + d * .1f, .5f, 2);
                    else if (cursor == 1)
                        dead = Clamp(dead + d * .02f, 0, .5f);
                    else if (cursor == 2)
                        high = !high;
                    else if (cursor < 8)
                        volume[cursor - 3] = Clamp(volume[cursor - 3] + d * .1f, 0, 1);
                    else if (hit)
                    {
                        if (cursor != 11) Save();
                        Go(cursor == 8 ? Page.Bind : cursor == 9 ? Page.Gamepad : cursor == 10 ? Page.Sounds : cursor == 11 ? Page.Reset : Page.Main);
                    }
                    break;
                case Page.Sounds:
                    ChooseSound(hit, d);
                    break;
                case Page.Gamepad:
                    if (cursor < 8)
                        RemapPad(cursor, d);
                    else if (hit)
                        Go(Page.Options);
                    break;
                case Page.Bind:
                    if (hit)
                    {
                        if (cursor == 10)
                            Go(Page.Options);
                        else
                            waiting = true;
                    }
                    break;
            }
        }
    }
}
