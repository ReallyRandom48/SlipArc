using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
using Slip;
using static GL;
class Player : Form
{
    Overlay hud = new Overlay();
    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ClassStyle |= 32;
            return p;
        }
    }
    IntPtr dc; Game game; TrackSpline track;
    readonly bool[] keys = new bool[512], press = new bool[512];
    public static string folder = AppDomain.CurrentDomain.BaseDirectory;
    static bool test;
#if !SHIPPING
    string capture;
#endif
    Rectangle windowBounds;
    FormWindowState windowState;
    bool fullscreen, switching;

    void ToggleFullscreen()
    {
        switching = true;
        if (!fullscreen)
        {
            windowState = WindowState;
            windowBounds = windowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            var display = Screen.FromControl(this).Bounds;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = display;
        }
        else
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            Bounds = windowBounds;
            WindowState = windowState;
        }
        fullscreen = !fullscreen;
        switching = false;
    }

    [STAThread]
    static int Main(string[] args)
    {
#if !SHIPPING
        if (Array.IndexOf(args, "--export-sounds") >= 0)
        {
            ExportSounds.Generate(Path.Combine(folder, "Weapons"));
            return 0;
        }
        test = Array.IndexOf(args, "--test") >= 0;
#else
        test = false;
#endif
        try
        {
#if !SHIPPING
            if (test)
            {
                File.WriteAllText(folder + "checks.txt", "");
                Checks.Run();
                using (var audio = new Sound())
                {
                    var probe = new Game();
                    probe.volume[0] = 0;
                    audio.synth.Sync(probe);
                    audio.Start(probe);
                    for (int attempt = 0; attempt < 20 && audio.submitted < 6 && audio.error == 0; attempt++)
                        System.Threading.Thread.Sleep(25);
                    Checks.Log(audio.submitted > 4 ? "PASS silent waveOut stream" : "Audio device not verified. WaveOut status " + audio.error + ", submitted " + audio.submitted);
                }
            }
#endif
            using (var sound = new Sound())
            using (Player p = new Player())
            {
                p.Text = "Slip Arc";
#if SHIPPING
                p.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
#endif
                var area = Screen.PrimaryScreen.WorkingArea;
                int unit = Math.Max(32, Math.Min(72, Math.Min((area.Width - 40) / 16, (area.Height - 70) / 9)));
                p.ClientSize = new Size(16 * unit, 9 * unit);
                p.MinimumSize = new Size(640, 360);
                p.StartPosition = FormStartPosition.CenterScreen;
                p.SetStyle(ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
                if (!test)
                    p.Show();
                p.dc = Init(p.Handle);
                if (!test)
                    Disk.root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SlipArc");
#if SHIPPING
                folder = Disk.root;
                ReleaseFiles.Install(folder);
#endif
                p.game = new Game();
                p.game.Restore();
                p.game.soundtrack = sound.synth.musicPlayer = new MusicManager(Path.Combine(folder, "StreamingAssets", "Music"));
                p.game.pickMusic = () => {
                    using (var dialog = new OpenFileDialog { Filter = "Music|*.mp3;*.wav;*.ogg", Multiselect = true, RestoreDirectory = true })
                        return dialog.ShowDialog(p) == DialogResult.OK ? dialog.FileNames : Array.Empty<string>();
                };
                if (!test)
                    sound.Start(p.game);
                Stopwatch sw = Stopwatch.StartNew();
                double last = 0, acc = 0;
#if !SHIPPING
                int frames = 0;
#endif
                while (!p.IsDisposed)
                {
                    Application.DoEvents();
                    if (p.IsDisposed)
                        break;
                    double elapsed = sw.Elapsed.TotalSeconds;
                    float dt = test ? .0167f : (float)Math.Min(.1, elapsed - last);
                    last = elapsed;
                    acc += dt;
                    p.Input();
                    while (acc >= 1.0 / 100)
                    {
                        p.game.Tick(.01f);
                        acc -= .01;
                    }
                    sound.synth.Sync(p.game);
                    p.game.Frame(dt);
                    p.Render();
#if !SHIPPING
                    if (test && ++frames == 3)
                    {
                        Checks.Log(System.Runtime.InteropServices.Marshal.PtrToStringAnsi(glGetString(7937)));
                        sound.synth.Mix(new float[2048], 2, 44100);
                        p.game.Go(Page.Reset);
                        p.capture = "reset";
                        p.Render();
                        p.game.Go(Page.Soundtrack);
                        p.capture = "music";
                        p.Render();
                        p.game.Go(Page.Sounds);
                        p.capture = "sounds";
                        p.Render();
                        p.game.Go(Page.Main);
                        p.capture = "preview";
                        p.Render();
                        p.game.Go(Page.Course);
                        p.capture = "course";
                        p.Render();
                        p.game.count = 16;
                        p.game.Setup();
                        p.game.race.auto = true;
                        for (int i = 0; i < 650; i++)
                        {
                            p.game.Tick(.01f);
                            p.game.Frame(.01f);
                        }
                        p.game.cam.cockpit = true;
                        p.game.Frame(.016f);
                        p.capture = "cockpit";
                        p.Render();
                        p.game.cam = new Chase();
                        p.game.Frame(.016f);
                        p.capture = "race";
                        p.Render();
                        glFinish();
                        p.game.ship.item = Item.Cannon;
                        p.capture = "cannon";
                        p.Render();
                        p.game.ship.item = Item.Missile;
                        p.game.race.Acquire(p.game.ship, .4f);
                        p.capture = "missile";
                        p.Render();
                        p.game.ship.Impact(15);
                        p.capture = "impact";
                        p.Render();
                        p.game.ship.damagePulse = 0;
                        var timer = Stopwatch.StartNew();
                        for (int i = 0; i < 80; i++)
                        {
                            p.game.Tick(.01f);
                            p.game.Tick(.01f);
                            p.game.Frame(.02f);
                            p.Render();
                        }
                        glFinish();
                        Checks.Log("16 craft / 80 hidden frames: " + timer.ElapsedMilliseconds + " ms, " + (80 / timer.Elapsed.TotalSeconds).ToString("F1") + " fps");
                        int error = glGetError();
                        if (error != 0)
                            throw new Exception("GL " + error);
                        p.game.mode = Mode.Practice;
                        p.game.Setup();
                        p.game.race.time = 10;
                        p.game.ship.Reset(p.game.track, -167, 10);
                        for (int j = 0; j < 60; j++)
                            p.game.Frame(.016f);
                        p.capture = "pit";
                        p.Render();
                        Checks.Log("OpenGL render check");
                        break;
                    }
#endif
                    if (p.game.exit)
                        break;
                    if (!test)
                    {
                        int ms = (int)(1000 * (last + 1.0 / 120 - sw.Elapsed.TotalSeconds));
                        if (ms > 0)
                            System.Threading.Thread.Sleep(ms);
                    }
                }
            }
            return 0;
        }
        catch (Exception ex)
        {
#if !SHIPPING
            if (test)
                Checks.Log(ex.ToString());
            else
                MessageBox.Show(ex.ToString());
#else
            string details = ex.Message;
            try
            {
                Directory.CreateDirectory(Disk.root);
                File.WriteAllText(Path.Combine(Disk.root, "last-error.txt"), ex.ToString());
                details += "\n\nDetails saved in %LOCALAPPDATA%\\SlipArc\\last-error.txt";
            }
            catch (Exception) { }
            MessageBox.Show(details, "Slip Arc", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
            return 1;
        }
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!test && game != null)
            game.Save();
        base.OnFormClosing(e);
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        int k = (int)e.KeyCode;
        if (e.Alt && e.KeyCode == Keys.Enter)
        {
            if (!keys[k]) ToggleFullscreen();
            keys[k] = true;
            e.SuppressKeyPress = true;
            return;
        }
        press[k] |= !keys[k];
        keys[k] = true;
        e.SuppressKeyPress = true;
    }
    protected override void OnKeyUp(KeyEventArgs e)
    {
        keys[(int)e.KeyCode] = false;
    }
    protected override void OnDeactivate(EventArgs e)
    {
        if (switching) { base.OnDeactivate(e); return; }
        Array.Clear(keys, 0, keys.Length);
        Array.Clear(press, 0, press.Length);
        if (game != null && game.page == Page.Race)
            game.Go(Page.Pause);
        base.OnDeactivate(e);
    }
    void Input()
    {
        game.Input(keys, press, Controller.Poll());
        Array.Clear(press, 0, press.Length);
    }
    void Render()
    {
        if (ClientSize.Height <= 0 || ClientSize.Width <= 0)
            return;
        if (track != game.track)
        {
            track = game.track;
            List(1, TrackMeshGenerator.Road(track));
            List(6, TrackMeshGenerator.Landscape(track, game.high));
            List(7, TrackMeshGenerator.Craft(0xc0edef));
            for (int i = 0; i < 8; i++)
                List(150 + i, TrackMeshGenerator.Craft(game.teams[i].paint, i));
            List(3, TrackMeshGenerator.Grid(track));
            for (int i = 0; i < game.race.pads.Count; i++)
            {
                List(20 + i, game.race.pads[i].Mesh());
                List(80 + i, game.race.pads[i].Mesh(false));
            }
        }
        Camera(game.cam.view, game.cam.fov, ClientSize.Width, ClientSize.Height, Teams.Skies[track.style]);
        glCallList(6);
        glCallList(1);
        glCallList(3);
        for (int i = 0; i < game.race.pads.Count; i++)
        {
            var pad = game.race.pads[i];
            Object((pad.cool <= 0 ? 20 : 80) + i, pad.pose);
        }
        if (game.ghostVisible)
            Object(7, game.ghostPose);
        Draw(Effects.Build(game.race, game.cam, game.clock));
        if (!game.cam.cockpit)
            if (!game.ship.outOfRace)
                Object(150 + game.team, game.ship.Visual);
        foreach (var c in game.race.field)
            if (c.id != 0 && game.cam.Visible(c, game.ship))
                Object(150 + c.team, c.Visual);
        game.projectionX = 480f * ClientSize.Height / ClientSize.Width;
        hud.Paint(game, ClientSize.Width, ClientSize.Height);
#if !SHIPPING
        if (capture != null)
        {
            Overlay.Capture(ClientSize.Width, ClientSize.Height, folder + capture + ".png");
            capture = null;
        }
#endif
        SwapBuffers(dc);
    }
}
