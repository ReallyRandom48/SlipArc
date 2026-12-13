using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
namespace Slip
{
    public sealed class SoundtrackDatabase
    {
        [Serializable]
        public sealed class Catalog
        {
            public MusicTrack[] tracks;
        }
        public readonly List<MusicTrack> tracks = new List<MusicTrack>();
        public readonly List<string> collections = new List<string> { "All", "Original", "Custom" };
        public readonly string root;
        public string warning = "";
        public SoundtrackDatabase(string directory)
        {
            root = Path.GetFullPath(directory);
            Scan();
        }
        public static bool AudioFile(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext == ".mp3" || ext == ".wav" || ext == ".ogg";
        }
        static string Clean(string s)
        {
            var key = new StringBuilder();
            foreach (char c in (s ?? "").ToLowerInvariant().Replace("&", "and").Normalize(NormalizationForm.FormD))
                if (char.IsLetterOrDigit(c))
                    key.Append(c);
            return key.ToString();
        }
        public MusicTrack Match(string filename)
        {
            string stem = Path.GetFileNameWithoutExtension(filename);
            string text = Clean(stem);
            var prefix = Regex.Match(stem, @"^\s*(?:track\s*)?0*(\d{1,2})(?:[ ._\-]+|$)", RegexOptions.IgnoreCase);
            int index = prefix.Success ? int.Parse(prefix.Groups[1].Value) : 0;
            string unnumbered = prefix.Success ? Clean(stem.Substring(prefix.Length)) : text;
            MusicTrack numbered = null;
            foreach (var t in tracks)
            {
                if (t.id <= 0)
                    continue;
                string title = Clean(t.title), full = Clean(t.Title), artist = Clean(t.artist);
                if (index == t.id)
                    numbered = t;
                if (unnumbered == title || unnumbered == full || unnumbered == artist + title || unnumbered == artist + full ||
                    unnumbered == title + artist || unnumbered == full + artist || unnumbered == artist + Clean(t.remix) + title ||
                    (text.Contains(artist) && text.Contains(title)))
                    return t;
            }
            return unnumbered.Length == 0 ? numbered : null;
        }
        void Custom(string file, string group)
        {
            string stem = Path.GetFileNameWithoutExtension(file);
            int split = stem.IndexOf(" - ", StringComparison.Ordinal);
            tracks.Add(new MusicTrack
            {
                artist = split > 0 ? stem.Substring(0, split) : "Local artist",
                title = split > 0 ? stem.Substring(split + 3) : stem,
                remix = "",
                path = file,
                key = "custom:" + file.Substring(root.Length).Replace('\\', '/').ToLowerInvariant(),
                collection = group
            });
            if (!collections.Contains(group))
                collections.Add(group);
        }
        void ReadFolder(string dir, bool original, string group)
        {
            if (!Directory.Exists(dir))
                return;
            try
            {
                string[] files = Directory.GetFiles(dir);
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                foreach (var file in files)
                {
                    if (!AudioFile(file))
                        continue;
                    var match = original ? Match(file) : null;
                    if (match != null && match.path == null)
                        match.path = file;
                    else
                        Custom(file, original ? "Custom" : group);
                }
                var children = Directory.GetDirectories(dir);
                Array.Sort(children, StringComparer.OrdinalIgnoreCase);
                foreach (var child in children)
                    if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0)
                        ReadFolder(child, original, original ? group : "Custom / " + child.Substring(Path.Combine(root, "Custom").Length + 1));
            }
            catch (IOException) { warning = "Some folders unavailable"; }
            catch (UnauthorizedAccessException) { warning = "Some folders unavailable"; }
        }
        public void Scan()
        {
            tracks.Clear();
            collections.RemoveRange(3, collections.Count - 3);
            warning = "";
            var catalog = Disk.Read<Catalog>(Path.Combine(root, "soundtrack.json"));
            if (catalog?.tracks != null)
            {
                foreach (var t in catalog.tracks)
                {
                    if (t == null || t.id <= 0 || string.IsNullOrWhiteSpace(t.title) || string.IsNullOrWhiteSpace(t.artist))
                        continue;
                    t.collection = "Original";
                    t.key = "original:" + t.id;
                    tracks.Add(t);
                }
                tracks.Sort((a, b) => a.id.CompareTo(b.id));
            }
            else
                warning = "Catalog unavailable";
            ReadFolder(Path.Combine(root, "Original"), true, "Original");
            ReadFolder(Path.Combine(root, "Custom"), false, "Custom");
            collections.Add("Slip Arc");
            string[] names = { "Glass Horizon", "Switchyard", "Last Transit" };
            for (int i = 0; i < names.Length; i++)
                tracks.Add(new MusicTrack { id = -1 - i, key = "studio:" + i, collection = "Slip Arc", artist = "Slip Arc", title = names[i] });
        }
        // Import copies only. Existing user files are never replaced.
        public int Import(IEnumerable<string> paths, bool custom)
        {
            int copied = 0;
            foreach (var file in paths)
            {
                if (!AudioFile(file))
                    continue;
                try
                {
                    string group = !custom && Match(file) != null ? "Original" : "Custom";
                    string folder = Path.Combine(root, group);
                    Directory.CreateDirectory(folder);
                    string dest = Path.Combine(folder, Path.GetFileName(file));
                    if (File.Exists(dest))
                        continue;
                    File.Copy(file, dest, false);
                    copied++;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return copied;
        }
        public static bool Includes(MusicTrack t, string collection) => collection == "All" || t.collection == collection ||
            collection == "Custom" && t.collection.StartsWith("Custom / ", StringComparison.Ordinal);
    }
}
