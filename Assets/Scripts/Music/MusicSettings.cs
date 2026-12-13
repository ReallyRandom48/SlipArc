using System;
using System.Collections.Generic;
namespace Slip
{
    [Serializable]
    public sealed class MusicSettings
    {
        public bool shuffle;
        public volatile float fade = 3;
        public string collection = "All";
        public string[] disabled = Array.Empty<string>();
        public static MusicSettings Load()
        {
            var s = Disk.Read<MusicSettings>("music.json") ?? Disk.Read<MusicSettings>("music.json.bak");
            if (s == null || s.disabled == null || !(s.fade >= 0 && s.fade <= 10))
                return new MusicSettings();
            return s;
        }
        public bool Enabled(MusicTrack t) => Array.IndexOf(disabled, t.key) < 0;
        public void Toggle(MusicTrack t)
        {
            var list = new List<string>(disabled);
            if (!list.Remove(t.key))
                list.Add(t.key);
            disabled = list.ToArray();
        }
        public bool Save() => Disk.Write("music.json", this);
    }
}
