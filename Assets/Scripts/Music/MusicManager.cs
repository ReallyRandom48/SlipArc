using System;
namespace Slip
{
    // The game thread schedules readers. Only the mixer advances sample positions.
    public sealed class MusicManager : IDisposable
    {
        public readonly SoundtrackDatabase db;
        public readonly MusicSettings settings;
        public readonly PlaylistManager playlist;
        readonly object gate = new object();
        MusicStream current, outgoing, queued;
        bool forced, disposed;
        double lengthLimit;
        int direction = 1, fadeFrames, remaining;
        public volatile MusicTrack playing;
        public volatile int starts;
        internal bool FullyDecoded
        {
            get
            {
                lock (gate)
                    return current?.ended == true && queued?.ended == true;
            }
        }
        public MusicManager(string root)
        {
            db = new SoundtrackDatabase(root);
            settings = MusicSettings.Load();
            playlist = new PlaylistManager(settings);
            Rebuild();
        }
        static void Stop(ref MusicStream s)
        {
            if (s != null)
                s.Cancelled = true;
            s = null;
        }
        void Queue(MusicTrack t, bool immediate)
        {
            Stop(ref queued);
            forced = immediate;
            if (t != null)
                queued = new MusicStream(t);
        }
        public void Rebuild()
        {
            if (!db.collections.Contains(settings.collection))
                settings.collection = "All";
            playlist.Build(db);
            lock (gate)
            {
                if (disposed)
                    return;
                var keep = playing == null ? null : playlist.Find(playing.key);
                if (keep == null || keep.path != playing.path)
                {
                    Stop(ref outgoing);
                    Stop(ref current);
                    playing = null;
                }
                Queue(playlist.Step(playing, 1), playing == null);
                direction = 1;
            }
        }
        public void Step(int delta)
        {
            lock (gate)
            {
                direction = delta < 0 ? -1 : 1;
                if (!disposed)
                    Queue(playlist.Step(forced ? queued?.track : playing, direction), true);
            }
        }
        public void Play(MusicTrack t)
        {
            if (!t.Available)
                return;
            if (!settings.Enabled(t))
            {
                settings.Toggle(t);
                settings.Save();
                Rebuild();
            }
            if (playlist.Find(t.key) == null)
            {
                settings.collection = t.collection;
                settings.Save();
                Rebuild();
            }
            lock (gate)
            {
                direction = 1;
                if (!disposed)
                    Queue(t, true);
            }
        }
        public void Update()
        {
            lock (gate)
            {
                if (disposed)
                    return;
                if (queued != null && queued.Failed)
                {
                    var bad = queued.track;
                    bad.failed = true;
                    var next = playlist.Step(bad, direction);
                    if (next == null)
                    {
                        playlist.Build(db);
                        next = playlist.Step(null, 1);
                    }
                    Queue(next, forced);
                }
                else if (queued == null && current != null)
                {
                    direction = 1;
                    Queue(playlist.Step(playing, 1), false);
                }
            }
        }
        void Begin(int rate)
        {
            Stop(ref outgoing);
            outgoing = current;
            current = queued;
            queued = null;
            forced = false;
            playing = current.track;
            starts++;
            lengthLimit = current.Remaining * .5;
            double seconds = outgoing == null ? 0 : Math.Min(settings.fade, Math.Min(outgoing.Remaining, current.Remaining * .5));
            remaining = fadeFrames = (int)Math.Round(seconds * rate);
            if (remaining == 0)
                Stop(ref outgoing);
        }
        public void Mix(float[] data, int channels, int rate, float gain)
        {
            lock (gate)
            {
                if (disposed)
                    return;
                bool ready = queued != null && queued.Ready;
                for (int i = 0; i < data.Length; i += channels)
                {
                    if (ready && (forced || current == null || outgoing == null && current.Remaining <= Math.Min(lengthLimit, settings.fade)))
                    {
                        Begin(rate);
                        ready = false;
                    }
                    if (current == null)
                        break;
                    current.Pull(rate, out float l, out float r);
                    if (outgoing != null)
                    {
                        outgoing.Pull(rate, out float a, out float b);
                        float w = (float)remaining / fadeFrames;
                        l = M.Mix(l, a, w);
                        r = M.Mix(r, b, w);
                        if (--remaining == 0)
                            Stop(ref outgoing);
                    }
                    data[i] = Math.Max(-1, Math.Min(1, data[i] + (channels == 1 ? (l + r) * .5f : l) * gain * .65f));
                    if (channels > 1)
                        data[i + 1] = Math.Max(-1, Math.Min(1, data[i + 1] + r * gain * .65f));
                }
            }
        }
        public void Dispose()
        {
            lock (gate)
            {
                disposed = true;
                Stop(ref current);
                Stop(ref queued);
                Stop(ref outgoing);
                playing = null;
            }
        }
    }
}
