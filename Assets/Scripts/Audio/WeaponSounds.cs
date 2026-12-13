using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
namespace Slip
{
    public static class ItemNames
    {
        // Keep the numeric item IDs stable for existing Unity assets.
        public static readonly string[] Labels = { "Empty", "Rocket", "Homing Missile", "Mine", "Cannon", "Plasma Bolt", "Shockwave", "EMP Disruptor", "Shield", "Turbo Boost", "Homing Burst" };
        public static readonly string[] Help = {
            "", "Fires straight ahead", "Locks onto a rival ahead", "Drops a hazard behind you",
            "Hold fire for up to 30 rounds", "Heavy energy shot", "Sweeps across the track",
            "Disrupts a rival's controls", "Blocks incoming items", "Gives temporary extra thrust",
            "Fires your team's signature attack"
        };
        public static string FileName(Item item) => Labels[(int)item].Replace(" ", "-") + ".wav";
        public const int FirstCue = 10;
        public static int Cue(Item item) => FirstCue + (int)item - 1;
    }

    // The game thread does file I/O. The audio thread only reads immutable sample arrays.
    public sealed class WeaponSounds
    {
        public const int Rate = 44100;
        readonly float[][] samples = new float[11][];
        readonly float[][] queue = new float[32][];
        readonly float[][] voices = new float[12][];
        readonly float[] queuedGain = new float[32], gains = new float[12];
        readonly double[] cursor = new double[12];
        int read, write, next;
        public string directory;
        public string PathFor(Item item) => Path.Combine(directory, ItemNames.FileName(item));
        public void Load(string folder)
        {
            directory = folder;
            for (int i = 1; i <= 10; i++)
                if (!Reload((Item)i))
                    samples[i] = SoundDesign.Render((Item)i);
        }
        public bool Reload(Item item)
        {
            try
            {
                var data = ReadPcm(PathFor(item));
                Interlocked.Exchange(ref samples[(int)item], data);
                return true;
            }
            catch (IOException) { return false; }
            catch (InvalidDataException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
        public static float[] ReadPcm(string path)
        {
            using (var f = new BinaryReader(File.OpenRead(path)))
            {
                var stream = f.BaseStream;
                if (stream.Length > 12000000 || f.ReadUInt32() != 0x46464952)
                    throw new InvalidDataException();
                f.ReadUInt32();
                if (f.ReadUInt32() != 0x45564157)
                    throw new InvalidDataException();
                int channels = 0, hz = 0;
                while (stream.Position + 8 <= stream.Length)
                {
                    uint id = f.ReadUInt32(), size = f.ReadUInt32();
                    long end = stream.Position + size;
                    if (end > stream.Length)
                        throw new InvalidDataException();
                    if (id == 0x20746d66)
                    {
                        if (size < 16 || f.ReadUInt16() != 1)
                            throw new InvalidDataException();
                        channels = f.ReadUInt16();
                        hz = f.ReadInt32();
                        f.ReadUInt32();
                        f.ReadUInt16();
                        if (f.ReadUInt16() != 16 || channels < 1 || channels > 2 || hz < 8000 || hz > 192000)
                            throw new InvalidDataException();
                    }
                    if (id == 0x61746164 && channels > 0)
                    {
                        int n = (int)size / (2 * channels);
                        if (n < 2 || n > hz * 5 || size != n * channels * 2)
                            throw new InvalidDataException();
                        var source = new float[n];
                        for (int i = 0; i < n; i++)
                        {
                            int v = f.ReadInt16();
                            if (channels == 2)
                                v = (v + f.ReadInt16()) / 2;
                            source[i] = v / 32768f;
                        }
                        if (hz == Rate)
                            return source;
                        var result = new float[(int)((long)n * Rate / hz)];
                        for (int i = 0; i < result.Length; i++)
                            result[i] = Sample(source, (double)i * hz / Rate);
                        return result;
                    }
                    stream.Position = end + (size & 1);
                }
                throw new InvalidDataException();
            }
        }
        static float Sample(float[] data, double t)
        {
            int k = (int)t;
            return M.Mix(data[k], data[Math.Min(data.Length - 1, k + 1)], (float)(t - k));
        }
        public void Play(Item item, float gain = 1)
        {
            var clip = Volatile.Read(ref samples[(int)item]);
            if (clip == null)
                return;
            int n = (write + 1) % queue.Length;
            if (n == Volatile.Read(ref read))
                return;
            queuedGain[write] = gain;
            queue[write] = clip;
            Volatile.Write(ref write, n);
        }
        public void BeginBlock()
        {
            while (read != Volatile.Read(ref write))
            {
                gains[next] = queuedGain[read];
                voices[next] = queue[read];
                cursor[next] = 0;
                next = (next + 1) % voices.Length;
                Volatile.Write(ref read, (read + 1) % queue.Length);
            }
        }
        public float Mix(int rate)
        {
            float sum = 0;
            for (int i = 0; i < voices.Length; i++)
            {
                var data = voices[i];
                if (data == null)
                    continue;
                sum += gains[i] * Sample(data, cursor[i]);
                cursor[i] += (double)Rate / rate;
                if (cursor[i] >= data.Length)
                    voices[i] = null;
            }
            return .57f * sum;
        }

        public static string Audacity()
        {
            foreach (string root in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs") })
                foreach (string file in new[] { @"Audacity 4\bin\Audacity4.exe", @"Audacity\Audacity.exe" })
                {
                    if (string.IsNullOrEmpty(root))
                        continue;
                    string full = Path.Combine(root, file);
                    if (File.Exists(full))
                        return full;
                }
            return null;
        }
        public ProcessStartInfo Editor(Item item)
        {
            var app = Audacity();
            if (app == null || !File.Exists(PathFor(item)))
                return null;
            return new ProcessStartInfo(app, "\"" + Path.GetFullPath(PathFor(item)) + "\"") { UseShellExecute = false };
        }
        public string Edit(Item item)
        {
            var info = Editor(item);
            if (info == null)
                return "Audacity or WAV missing";
            try
            {
                using (var p = Process.Start(info))
                    return "Export WAV, then select Reload";
            }
            catch (System.ComponentModel.Win32Exception) { return "Could not start Audacity"; }
        }
    }
}


