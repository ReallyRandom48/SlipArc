using System;
using System.IO;
using System.Threading;
namespace Slip
{
    // Single-producer stereo ring. Decode and file access stay off the render and mix threads.
    internal sealed class MusicStream
    {
        public readonly MusicTrack track;
        public volatile bool Cancelled, ended;
        float[] data;
        int rate, capacity;
        long produced, consumed;
        double position;
        public string error;
        public bool Failed => ended && Volatile.Read(ref produced) == 0;
        public bool Ready => Volatile.Read(ref produced) >= (ended ? 1 : 4096);
        public double Remaining => ended && rate > 0 ? Math.Max(0, (Volatile.Read(ref produced) - position) / rate) : double.PositiveInfinity;
        public MusicStream(MusicTrack t)
        {
            track = t;
            new Thread(Decode) { IsBackground = true, Name = "Slip Arc music reader" }.Start();
        }
        void Decode()
        {
            try
            {
                if (track.id < 0)
                    Studio();
                else
                    WindowsAudio.Decode(track.path, this);
            }
            catch (Exception e) { error = e.Message; }
            finally { ended = true; }
        }
        public void SetRate(int hz)
        {
            if (hz < 8000 || hz > 192000)
                throw new InvalidDataException();
            rate = hz;
            capacity = hz * 12;
            data = new float[capacity * 2];
        }
        public bool Push(float l, float r)
        {
            long n = produced;
            while (n - Volatile.Read(ref consumed) >= capacity)
            {
                if (Cancelled)
                    return false;
                Thread.Sleep(12);
            }
            if (Cancelled)
                return false;
            int i = (int)(n % capacity) * 2;
            data[i] = l;
            data[i + 1] = r;
            Volatile.Write(ref produced, n + 1);
            return true;
        }
        public void Pull(int outputRate, out float l, out float r)
        {
            long i = (long)position, n = Volatile.Read(ref produced);
            if (i >= n || (i + 1 >= n && !ended))
            {
                l = r = 0;
                return;
            }
            int p = (int)(i % capacity) * 2, q = i + 1 < n ? (p + 2) % data.Length : p;
            float k = (float)(position - i);
            l = M.Mix(data[p], data[q], k);
            r = M.Mix(data[p + 1], data[q + 1], k);
            position += (double)rate / outputRate;
            Volatile.Write(ref consumed, (long)position);
        }
        // A small, original three-piece electronic set. No recorded input.
        void Studio()
        {
            int variant = -track.id - 1;
            int[][] patterns = { new[] { 0, 7, 0, 12, 3, 10, 5, 7 }, new[] { 0, 3, 12, 7, 15, 10, 3, 5 }, new[] { 0, 5, 9, 12, 7, 4, 2, 7 } };
            int[] seq = patterns[variant];
            SetRate(24000);
            double bpm = 124 + variant * 9, phase = 0, sub = 0;
            uint seed = 871;
            for (int i = 0; i < rate * 60 * 192 / bpm; i++)
            {
                double beat = i * bpm / (rate * 60), t = beat - Math.Floor(beat);
                int step = (int)(beat * 2);
                float f = (float)(beat * 2 - step);
                seed = unchecked(seed * 1664525 + 1013904223);
                float noise = ((seed >> 16) / 32768f - 1);
                double hz = (55 + variant * 5) * Math.Pow(2, seq[(step + step / 32) % 8] / 12.0);
                phase += hz * (variant == 1 ? 6 : 4) / rate;
                sub += hz / rate;
                phase -= Math.Floor(phase);
                sub -= Math.Floor(sub);
                float kick = (float)(Math.Sin(19 * Math.Sin(t * 1.85) + 62 * t) * Math.Exp(-7 * t));
                float bass = (float)Math.Sin(6.283185 * sub) * .16f;
                float hat = noise * (1 - f) * (1 - f) * ((step & 1) == 1 ? .08f : .024f);
                float lead = (float)Math.Sin(phase * 6.283185 + .5 * Math.Sin(phase * 12.56)) * (1 - f) * .12f;
                float v = bass + kick * .28f + hat;
                if (!Push(v + lead, v + lead * (.73f + .22f * M.Sin(step * .21f))))
                    return;
            }
        }
    }
}
