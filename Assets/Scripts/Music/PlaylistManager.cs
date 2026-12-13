using System;
using System.Collections.Generic;
namespace Slip
{
    public sealed class PlaylistManager
    {
        readonly Random random = new Random();
        public readonly List<MusicTrack> order = new List<MusicTrack>();
        public readonly MusicSettings settings;
        public PlaylistManager(MusicSettings s)
        {
            settings = s;
        }
        public void Build(SoundtrackDatabase db)
        {
            order.Clear();
            foreach (var t in db.tracks)
                if (t.Available && settings.Enabled(t) && SoundtrackDatabase.Includes(t, settings.collection))
                    order.Add(t);
            // Local imports take precedence. The studio set is available as a separate playlist.
            if (settings.collection == "All" && order.Exists(t => t.id >= 0))
                order.RemoveAll(t => t.id < 0);
            if (settings.shuffle)
                for (int i = order.Count - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);
                    var swap = order[i];
                    order[i] = order[j];
                    order[j] = swap;
                }
        }
        public int AvailableCount
        {
            get
            {
                int count = 0;
                foreach (var t in order)
                if (t.Available)
                    count++;
                return count;
            }
        }
        public MusicTrack Find(string key) => order.Find(t => t.key == key);
        public MusicTrack Step(MusicTrack from, int direction)
        {
            if (order.Count == 0)
                return null;
            int i = from == null ? -1 : order.FindIndex(t => t.key == from.key);
            if (i < 0)
                i = direction > 0 ? -1 : 0;
            for (int n = 0; n < order.Count; n++)
            {
                i = (i + direction + order.Count) % order.Count;
                if (order[i].Available)
                    return order[i];
            }
            return null;
        }
    }
}
