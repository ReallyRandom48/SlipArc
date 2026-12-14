using System;
using System.Collections.Generic;
namespace Slip
{
    public sealed class NowPlayingUI
    {
        int last;
        DateTime until;
        public static string Fit(string text, int n) => text.Length <= n ? text : text.Substring(0, n - 3) + "...";
        public void Draw(ICanvas h, MusicManager player, bool racing, bool cockpit = false)
        {
            if (player == null)
                return;
            int serial = player.starts;
            var t = player.playing;
            if (t == null)
                return;
            if (serial != last)
            {
                last = serial;
                until = DateTime.UtcNow.AddSeconds(5);
            }
            if (DateTime.UtcNow >= until)
                return;
            if (cockpit)
            {
                h.Rect(22, 184, 200, 28, 0x081626);
                h.Rect(22, 184, 3, 28, 0x4afad3);
                h.Text(31, 189, 12, 0x4afad3, Fit(t.Title, 21));
                return;
            }
            int x = racing ? 291 : 508, y = racing ? 432 : 335;
            h.Rect(x, y, 425, 57, 0x081626);
            h.Rect(x, y, 4, 57, 0x4afad3);
            h.Text(x + 15, y + 6, 13, 0x4afad3, "ON AIR    /    " + Fit(t.artist, 35));
            h.Text(x + 15, y + 26, t.Title.Length > 40 ? 13 : 16, 0xf3fbff, Fit(t.Title, 51));
        }
    }
    public sealed partial class Game
    {
        public MusicManager soundtrack;
        public Func<string[]> pickMusic;
        readonly NowPlayingUI toast = new NowPlayingUI();
        readonly List<MusicTrack> musicRows = new List<MusicTrack>();
        string musicStatus = "";
        void RefreshMusic()
        {
            musicRows.Clear();
            musicStatus = "";
            if (soundtrack == null)
                return;
            foreach (var t in soundtrack.db.tracks)
                if (SoundtrackDatabase.Includes(t, soundtrack.settings.collection))
                    musicRows.Add(t);
        }
        void MusicInput(bool hit, int dx, bool toggle)
        {
            var m = soundtrack;
            if (m == null)
            {
                Go(Page.Main);
                return;
            }
            var s = m.settings;
            var db = m.db;
            if (!hit && dx == 0 && !toggle)
                return;
            int d = dx == 0 ? 1 : dx;
            musicStatus = "";
            if (cursor >= 9)
            {
                var t = musicRows[cursor - 9];
                if (toggle || dx != 0)
                {
                    s.Toggle(t);
                    m.Rebuild();
                }
                else if (!t.Available)
                {
                    musicStatus = "Supply the file and rescan";
                    return;
                }
                else
                {
                    m.Play(t);
                    RefreshMusic();
                    cursor = Math.Max(0, 9 + musicRows.IndexOf(t));
                    return;
                }
            }
            else
                switch (cursor)
                {
                    case 0:
                        int n = db.collections.Count;
                        s.collection = db.collections[(db.collections.IndexOf(s.collection) + d + n) % n];
                        m.Rebuild();
                        RefreshMusic();
                        break;
                    case 1:
                        s.shuffle = !s.shuffle;
                        m.Rebuild();
                        break;
                    case 2:
                        s.fade = M.Clamp(s.fade + d * .5f, 0, 10);
                        break;
                    case 3:
                        volume[1] = M.Clamp(volume[1] + d * .05f, 0, 1);
                        Save();
                        return;
                    case 4:
                    case 5:
                        m.Step(cursor == 4 ? -1 : 1);
                        return;
                    case 6:
                        if (pickMusic == null)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(db.root) { UseShellExecute = true });
                            }
                            catch (Exception) { musicStatus = "Open StreamingAssets/Music"; }
                            return;
                        }
                        var files = pickMusic();
                        if (files.Length == 0)
                            return;
                        int copied = db.Import(files, s.collection == "Custom");
                        if (copied > 0)
                            s.collection = "All";
                        db.Scan();
                        m.Rebuild();
                        RefreshMusic();
                        musicStatus = copied + " copied  /  " + (files.Length - copied) + " skipped";
                        break;
                    case 7:
                        db.Scan();
                        m.Rebuild();
                        RefreshMusic();
                        musicStatus = "Library refreshed";
                        break;
                    case 8:
                        Go(Page.Main);
                        return;
                }
            if (!s.Save())
                musicStatus = "Unable to save preferences";
        }
        void DrawSoundtrack(ICanvas h)
        {
            var m = soundtrack;
            if (m == null)
                return;
            var s = m.settings;
            var t = m.playing;
            h.Rect(0, 0, 960, 540, Ink);
            h.Rect(30, 28, 31, 5, Mint);
            h.Text(70, 21, 14, Mint, "SLIP ARC    /    AUDIO");
            h.Text(27, 44, 36, White, "SOUNDTRACK");
            h.Rect(354, 19, 578, 75, 0x132940);
            h.Rect(354, 19, 4, 75, Mint);
            h.Text(371, 29, 14, Mint, t == null ? "ON AIR    /    STANDBY" : "ON AIR    /    " + NowPlayingUI.Fit(t.artist, 42));
            h.Text(371, 53, 17, White, t != null ? NowPlayingUI.Fit(t.Title, 52) : m.playlist.order.Count > 0 ? "Buffering audio" : "No playable tracks in this selection");
            string[] rows = { "Set     /     " + NowPlayingUI.Fit(s.collection, 20), "Order     /     " + (s.shuffle ? "Shuffle" : "Sequential"), "Crossfade     /     " + s.fade.ToString("0.0") + " s", "Music     /     " + Math.Round(volume[1] * 100) + "%", "Previous track", "Next track", pickMusic == null ? "Open music folder" : "Import audio files", "Rescan library", "Back" };
            for (int i = 0; i < rows.Length; i++)
            {
                int y = 112 + i * 37;
                h.Rect(30, y, 303, 33, i == cursor ? Mint : 0x132940);
                h.Text(43, y + 5, 17, i == cursor ? Ink : White, rows[i]);
            }
            h.Text(30, 455, 14, Orange, musicStatus != "" ? musicStatus : m.db.warning);
            int first = Math.Max(0, Math.Min(cursor - 12, musicRows.Count - 8));
            h.Text(354, 110, 13, Dim, "LIBRARY     /     " + musicRows.Count + " ENTRIES");
            h.Text(806, 110, 13, Mint, m.playlist.AvailableCount + " IN ROTATION");
            for (int i = first; i < Math.Min(first + 8, musicRows.Count); i++)
            {
                var song = musicRows[i];
                int y = 134 + (i - first) * 43;
                bool selected = cursor == 9 + i, on = s.Enabled(song);
                string state = !on ? "OFF" : song.failed ? "ERROR" : !song.Available ? "MISSING" : song.key == t?.key ? "PLAYING" : song.id < 0 && s.collection == "All" && m.playlist.Find(song.key) == null ? "RESERVE" : "READY";
                h.Rect(354, y, 578, 40, selected ? Mint : 0x112639);
                h.Text(365, y + 10, 14, selected ? Ink : Dim, (song.id > 0 ? song.id : i + 1).ToString("00"));
                h.Text(401, y + 2, 12, selected ? Ink : Mint, NowPlayingUI.Fit(song.artist, 48));
                h.Text(401, y + 17, 14, selected ? Ink : White, NowPlayingUI.Fit(song.Title, 51));
                h.Text(851, y + 11, 13, selected ? Ink : song.failed ? Orange : state == "PLAYING" ? Mint : Dim, state);
            }
            if (musicRows.Count == 0)
                h.Text(355, 158, 16, Dim, "Add files to Custom, then rescan the library.");
            h.Rect(30, 487, 902, 1, 0x31506b);
            h.Text(30, 500, 14, Dim, "UP / DOWN    Select       LEFT / RIGHT    Adjust       ENTER    Play       SPACE    Toggle       PGUP / PGDN    Skip       ESC    Back");
        }
    }
}
