using System;
using System.Runtime.InteropServices;
using System.Threading;
using Slip;
public sealed class Sound : IDisposable
{
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    struct Format
    {
        public ushort tag, channels; public int rate, bytes; public ushort align, bits, extra;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Header
    {
        public IntPtr data; public int len, recorded; public IntPtr user; public int flags, loops; public IntPtr next, reserved;
    }
    [DllImport("winmm")] static extern int waveOutOpen(out IntPtr h, int id, ref Format f, IntPtr cb, IntPtr user, int flags);
    [DllImport("winmm")] static extern int waveOutPrepareHeader(IntPtr h, IntPtr b, int size);
    [DllImport("winmm")] static extern int waveOutWrite(IntPtr h, IntPtr b, int size);
    [DllImport("winmm")] static extern int waveOutUnprepareHeader(IntPtr h, IntPtr b, int size);
    [DllImport("winmm")] static extern int waveOutReset(IntPtr h);
    [DllImport("winmm")] static extern int waveOutClose(IntPtr h);
    public Synth synth = new Synth();
    IntPtr device;
    Thread worker;
    volatile bool done;
    public volatile int submitted, error;
    System.Speech.Synthesis.SpeechSynthesizer speech;
    public void Start(Game g)
    {
        g.bank = synth.bank;
        g.bank.Load(System.IO.Path.Combine(Player.folder, "Weapons"));
        var f = new Format { tag = 1, channels = 2, rate = 44100, bytes = 176400, align = 4, bits = 16 };
        error = waveOutOpen(out device, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0);
        if (error != 0)
            return;
        try
        {
            speech = new System.Speech.Synthesis.SpeechSynthesizer();
            speech.Rate = 3;
        }
        catch (Exception) { speech = null; }
        g.audio = id =>
        {
            synth.Cue(id);
            if (speech == null || g.volume[3] <= 0 || g.volume[0] <= 0)
                return;
            string text = id == 6 ? "Incoming" : id == 5 ? "Eliminated" : id == 8 ? "Go" : id == 7 && g.race.time < -1.8f ? "Ready" : null;
            if (text != null)
                try
                {
                    speech.Volume = (int)(g.volume[3] * g.volume[0] * 100);
                    speech.SpeakAsync(text);
                }
                catch (Exception) { speech = null; }
        };
        worker = new Thread(Run) { IsBackground = true };
        worker.Start();
    }
    void Run()
    {
        const int samples = 1536;
        int size = Marshal.SizeOf(typeof(Header));
        float[] data = new float[samples];
        short[] pcm = new short[samples];
        IntPtr[] buffers = new IntPtr[4], headers = new IntPtr[4];
        for (int i = 0; i < 4; i++)
        {
            buffers[i] = Marshal.AllocHGlobal(samples * 2);
            headers[i] = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(new Header { data = buffers[i], len = samples * 2 }, headers[i], false);
            waveOutPrepareHeader(device, headers[i], size);
        }
        int offset = (int)Marshal.OffsetOf(typeof(Header), "flags");
        int n = 0;
        while (!done)
        {
            if ((Marshal.ReadInt32(headers[n], offset) & 16) != 0)
            {
                Thread.Sleep(3);
                continue;
            }
            synth.Mix(data, 2, 44100);
            for (int j = 0; j < pcm.Length; j++)
                pcm[j] = (short)(data[j] * 32760);
            Marshal.Copy(pcm, 0, buffers[n], pcm.Length);
            if ((error = waveOutWrite(device, headers[n], size)) != 0)
                break;
            submitted++;
            n = (n + 1) % 4;
        }
        waveOutReset(device);
        for (int i = 0; i < 4; i++)
        {
            waveOutUnprepareHeader(device, headers[i], size);
            Marshal.FreeHGlobal(headers[i]);
            Marshal.FreeHGlobal(buffers[i]);
        }
        waveOutClose(device);
    }
    public void Dispose()
    {
        done = true;
        worker?.Join();
        synth.musicPlayer?.Dispose();
        speech?.Dispose();
    }
}
