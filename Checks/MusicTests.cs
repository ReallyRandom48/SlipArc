using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using Slip;
public static partial class Checks
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate long WriteFrames(IntPtr file, [In] float[] data, long frames);
    static void WaitAudio(Func<bool> ready, string message)
    {
        for (int i = 0; i < 500; i++)
        {
            if (ready())
                return;
            Thread.Sleep(10);
        }
        throw new Exception(message);
    }
    static void Decoded(string path)
    {
        var stream = new MusicStream(new MusicTrack { path = path });
        try
        {
            WaitAudio(() => stream.Ready || stream.ended, "audio reader timeout");
            if (stream.Failed)
                throw new Exception(path + " " + stream.error);
            float peak = 0;
            for (int i = 0; i < 4000; i++)
            {
                stream.Pull(44100, out float a, out float b);
                peak = Math.Max(peak, Math.Max(Math.Abs(a), Math.Abs(b)));
            }
            Assert(peak > .001f, "decoded " + Path.GetExtension(path) + " non-silent samples");
        }
        finally { stream.Cancelled = true; }
    }
    static void MusicLibrary()
    {
        string old = Disk.root;
        string tmp = Path.Combine(Path.GetTempPath(), "slip-" + Guid.NewGuid());
        Directory.CreateDirectory(tmp);
        try
        {
            Disk.root = tmp;
            File.Copy(Path.Combine(Player.folder, "StreamingAssets", "Music", "soundtrack.json"), Path.Combine(tmp, "soundtrack.json"));
            var db = new SoundtrackDatabase(tmp);
            Assert(db.tracks.Count == 23 && db.Match("Track 01.mp3").artist == "The Future Sound of London" &&
                db.Match("15 - Orbital - Funny Break (One Is Enough) (Plump DJs Remix).ogg").id == 15 &&
                db.Match("BLEU_MY_MIND.wav").Title == "Bleu My Mind (Wipe Mix)" &&
                db.Match("01 - Other Song.wav") == null, "catalog, remix and filename matching");
            var data = new float[WeaponSounds.Rate];
            var block = new float[960];
            using (var m = new MusicManager(tmp))
            {
                WaitAudio(() => { m.Update(); m.Mix(block, 2, 48000, 1); return m.playing != null; }, "fallback");
                Assert(m.playing.id < 0 && m.playlist.order.Count == 3, "empty library runs procedural soundtrack");
                var g = new Game { soundtrack = m };
                var k = new bool[512];
                var p = new bool[512];
                g.cursor = 10;
                p[13] = true;
                g.Input(k, p);
                Assert(g.page == Page.Soundtrack && g.Rows() == 32, "soundtrack menu opens and lists catalog");
                g.cursor = 9;
                p[13] = false;
                p[32] = true;
                g.Input(k, p);
                Assert(!MusicSettings.Load().Enabled(db.tracks[0]), "track toggle saved from menu");
                g.Input(k, p);
                foreach (var mode in new[] { Mode.Arcade, Mode.League, Mode.Trial, Mode.Zone })
                {
                    g.mode = mode;
                    g.Go(Page.Race);
                    g.Frame(.016f);
                    m.Mix(block, 2, 48000, 0);
                    g.Go(Page.Main);
                }
                Assert(m.starts == 1, "menu and race modes retain one active stream");
            }
            string a = Path.Combine(tmp, "01.wav"), b = Path.Combine(tmp, "Neuro.wav"), c = Path.Combine(tmp, "DJ - Spectrum.wav");
            for (int i = 0; i < data.Length; i++)
                data[i] = .5f;
            ExportSounds.Wave(a, data);
            for (int i = 0; i < data.Length; i++)
                data[i] = -.5f;
            ExportSounds.Wave(b, data);
            File.Copy(a, c);
            Assert(db.Import(new[] { a, b, c }, false) == 3 && db.Import(new[] { a }, false) == 0, "import originals and custom without overwrite");
            var dir = Directory.CreateDirectory(Path.Combine(tmp, "Custom", "Dusk"));
            File.Copy(c, Path.Combine(dir.FullName, "Track.wav"));
            db.Scan();
            var settings = new MusicSettings { collection = "Original", fade = .25f };
            var list = new PlaylistManager(settings);
            list.Build(db);
            Assert(list.order.Count == 2 && list.Step(db.tracks[0], -1).id == 2 && list.Step(db.tracks[1], 1).id == 1, "skip missing songs and wrap in both directions");
            settings.collection = "Custom / Dusk";
            list.Build(db);
            Assert(list.order.Count == 1, "custom subfolder playlist");
            settings.collection = "All";
            settings.shuffle = true;
            settings.Save();
            list.Build(db);
            Assert(new System.Collections.Generic.HashSet<MusicTrack>(list.order).Count == 4 && MusicSettings.Load().shuffle, "saved shuffle permutation");
            settings.shuffle = false;
            settings.collection = "Original";
            settings.Save();
            using (var m = new MusicManager(tmp))
            {
                WaitAudio(() => { m.Update(); m.Mix(block, 2, 48000, 1); return m.playing?.id == 1; }, "first song");
                m.Update();
                float[] span = new float[48000 * 2];
                // Allow the second reader to finish before simulating one second in a single callback.
                WaitAudio(() => m.FullyDecoded, "preload");
                m.Mix(span, 2, 48000, 1);
                Assert(span[200] > .3f && Math.Abs(span[83040]) < .01f && span[95800] < -.3f && m.playing.id == 2, "automatic crossfade start, midpoint and end");
                m.Step(-1);
                WaitAudio(() => { m.Update(); m.Mix(block, 2, 48000, 1); return m.playing?.id == 1; }, "previous");
                m.Step(1);
                WaitAudio(() => { m.Update(); m.Mix(block, 2, 48000, 1); return m.playing?.id == 2; }, "next");
                Assert(m.starts == 4, "manual previous and next");
                Array.Clear(block, 0, block.Length);
                m.Mix(block, 2, 48000, 0);
                Assert(Array.TrueForAll(block, x => x == 0), "muted music contributes no samples");
            }
            File.WriteAllText(db.tracks[0].path, "bad audio");
            using (var m = new MusicManager(tmp))
            {
                WaitAudio(() => { m.Update(); m.Mix(block, 2, 48000, 1); return m.playing != null; }, "skip broken");
                Assert(m.playing.id == 2 && m.db.tracks[0].failed, "corrupt audio skipped");
            }
        }
        finally
        {
            Disk.root = old;
            for (int i = 0; ; i++)
            {
                try
                {
                    Directory.Delete(tmp, true);
                    break;
                }
                catch (IOException) when (i < 50) { Thread.Sleep(20); }
            }
        }
    }
    static void MusicDecoders()
    {
        Decoded(Path.Combine(Player.folder, "Weapons", "Rocket.wav"));
        var path = Path.Combine(Player.folder, "Fixture.mp3");
        if (File.Exists(path))
            Decoded(path);
        var open = Vorbis.Function<Vorbis.Open>("sf_wchar_open");
        var write = Vorbis.Function<WriteFrames>("sf_writef_float");
        var close = Vorbis.Function<Vorbis.Close>("sf_close");
        if (open == null || write == null || close == null)
            return;
        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".ogg");
        try
        {
            var info = new Vorbis.Info { channels = 1, rate = 44100, format = 0x200060 };
            IntPtr f = open(temp, 0x20, ref info);
            if (f == IntPtr.Zero)
                throw new Exception("OGG encoder unavailable");
            try
            {
                var clip = SoundDesign.Render(Item.Rush);
                if (write(f, clip, clip.Length) != clip.Length)
                    throw new Exception("OGG fixture");
            }
            finally { close(f); }
            Decoded(temp);
        }
        finally { File.Delete(temp); }
    }
}
