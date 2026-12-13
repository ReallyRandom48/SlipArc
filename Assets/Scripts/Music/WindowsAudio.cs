using System;
using System.IO;
using System.Runtime.InteropServices;
namespace Slip
{
    // Only the Windows SDK methods used by the reader are callable. Reserved
    // slots preserve the inherited IMFAttributes order for COM interop.
    static class WindowsAudio
    {
        [ComImport, Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface Reader
        {
            void GetSelection(); void SetSelection(); void NativeType();
            void CurrentType(int stream, out MediaType type);
            void SetType(int stream, IntPtr reserved, MediaType type);
            void Position();
            void Read(int stream, int control, out int actual, out int flags, out long time, out Sample packet);
        }
        [ComImport, Guid("44ae0fa8-ea31-4109-8d2e-4cae4997c555"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface MediaType
        {
            void Slot0(); void Slot1(); void Slot2(); void Slot3();
            void GetInt([In] ref Guid key, out int value);
            void Slot5(); void Slot6(); void Slot7(); void Slot8(); void Slot9(); void Slot10(); void Slot11(); void Slot12(); void Slot13(); void Slot14(); void Slot15(); void Slot16(); void Slot17();
            void SetInt([In] ref Guid key, int value);
            void Slot19(); void Slot20();
            void SetGuid([In] ref Guid key, [In] ref Guid value);
        }
        [ComImport, Guid("c40a00f2-b93a-4d80-ae8c-5a1c634f58e4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface Sample
        {
            void Slot0(); void Slot1(); void Slot2(); void Slot3(); void Slot4(); void Slot5(); void Slot6(); void Slot7(); void Slot8(); void Slot9(); void Slot10(); void Slot11(); void Slot12(); void Slot13(); void Slot14(); void Slot15(); void Slot16(); void Slot17(); void Slot18(); void Slot19(); void Slot20(); void Slot21(); void Slot22(); void Slot23(); void Slot24(); void Slot25(); void Slot26(); void Slot27(); void Slot28(); void Slot29(); void Slot30(); void Slot31(); void Slot32(); void Slot33(); void Slot34(); void Slot35(); void Slot36(); void Slot37();
            void Contiguous(out Buffer buffer);
        }
        [ComImport, Guid("045FA593-8799-42b8-BC8D-8968C6453507"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface Buffer
        {
            void Lock(out IntPtr data, out int capacity, out int length);
            void Unlock();
        }
        [DllImport("mfplat.dll")] static extern int MFStartup(int version, int flags);
        [DllImport("mfplat.dll")] static extern int MFShutdown();
        [DllImport("mfplat.dll")] static extern int MFCreateMediaType(out MediaType type);
        [DllImport("mfreadwrite.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        static extern int MFCreateSourceReaderFromURL(string file, IntPtr attrs, out Reader reader);
        static Guid major = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f"), audio = new Guid("73647561-0000-0010-8000-00aa00389b71"),
            subtype = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5"), pcm = new Guid("00000001-0000-0010-8000-00aa00389b71"),
            channels = new Guid("37e48bf5-645e-4c5b-89de-ada9e29b696a"), hz = new Guid("5faeeae7-0290-4c31-9e8a-c534f68d9dba"),
            bits = new Guid("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");
        static void Release(object o)
        {
            if (o != null)
                Marshal.ReleaseComObject(o);
        }
        public static void Decode(string file, MusicStream sink)
        {
            if (!File.Exists(file))
                throw new FileNotFoundException();
            if (Path.GetExtension(file).Equals(".ogg", StringComparison.OrdinalIgnoreCase) && Vorbis.TryDecode(file, sink))
                return;
            Marshal.ThrowExceptionForHR(MFStartup(0x20070, 0));
            Reader reader = null;
            MediaType format = null, actual = null;
            try
            {
                Marshal.ThrowExceptionForHR(MFCreateSourceReaderFromURL(file, IntPtr.Zero, out reader));
                Marshal.ThrowExceptionForHR(MFCreateMediaType(out format));
                format.SetGuid(ref major, ref audio);
                format.SetGuid(ref subtype, ref pcm);
                format.SetInt(ref bits, 16);
                reader.SetType(-3, IntPtr.Zero, format);
                reader.CurrentType(-3, out actual);
                actual.GetInt(ref channels, out int count);
                actual.GetInt(ref hz, out int rate);
                actual.GetInt(ref bits, out int depth);
                if (depth != 16 || count < 1 || count > 8)
                    throw new InvalidDataException();
                sink.SetRate(rate);
                short[] words = new short[8192];
                while (!sink.Cancelled)
                {
                    reader.Read(-3, 0, out _, out int flags, out _, out Sample packet);
                    try
                    {
                        if ((flags & 1) != 0)
                            throw new InvalidDataException();
                        if (packet != null)
                        {
                            packet.Contiguous(out Buffer buf);
                            try
                            {
                                buf.Lock(out IntPtr ptr, out _, out int bytes);
                                try
                                {
                                    if (bytes < 0 || bytes > 16777216)
                                        throw new InvalidDataException();
                                    if (bytes / 2 > words.Length)
                                        words = new short[bytes / 2];
                                    Marshal.Copy(ptr, words, 0, bytes / 2);
                                }
                                finally { buf.Unlock(); }
                                for (int i = 0; i + count <= bytes / 2; i += count)
                                    if (!sink.Push(words[i] / 32768f, words[i + (count == 1 ? 0 : 1)] / 32768f))
                                        return;
                            }
                            finally { Release(buf); }
                        }
                        if ((flags & 2) != 0)
                            break;
                    }
                    finally { Release(packet); }
                }
            }
            finally { Release(actual); Release(format); Release(reader); MFShutdown(); }
        }
    }

    // Resolve only the locally installed Audacity copy. No external DLL ships in the game.
    internal static class Vorbis
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct Info
        {
            public long frames; public int rate, channels, format, sections, seekable;
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadLibraryExW(string path, IntPtr reserved, int flags);
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)] static extern IntPtr GetProcAddress(IntPtr library, string name);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        internal delegate IntPtr Open(string file, int mode, ref Info info);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate long Read(IntPtr handle, [Out] float[] data, long frames);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int Close(IntPtr handle);
        static readonly IntPtr lib = Library();
        static IntPtr Library()
        {
            var app = WeaponSounds.Audacity();
            if (app == null)
                return IntPtr.Zero;
            return LoadLibraryExW(Path.Combine(Path.GetDirectoryName(app), "sndfile.dll"), IntPtr.Zero, 0x1100);
        }
        public static T Function<T>(string name) where T : class
        {
            IntPtr p = lib == IntPtr.Zero ? IntPtr.Zero : GetProcAddress(lib, name);
            return p == IntPtr.Zero ? null : (T)(object)Marshal.GetDelegateForFunctionPointer(p, typeof(T));
        }
        public static bool TryDecode(string file, MusicStream sink)
        {
            var open = Function<Open>("sf_wchar_open");
            var read = Function<Read>("sf_readf_float");
            var close = Function<Close>("sf_close");
            if (open == null || read == null || close == null)
                return false;
            Info info = default;
            var handle = open(file, 0x10, ref info);
            if (handle == IntPtr.Zero)
                return false;
            try
            {
                if (info.channels < 1 || info.channels > 8)
                    return false;
                sink.SetRate(info.rate);
                var data = new float[4096 * info.channels];
                while (!sink.Cancelled)
                {
                    long n = read(handle, data, 4096);
                    if (n <= 0)
                        break;
                    for (int i = 0; i < n * info.channels; i += info.channels)
                        if (!sink.Push(data[i], data[i + (info.channels == 1 ? 0 : 1)]))
                            return true;
                }
                return true;
            }
            finally { close(handle); }
        }
    }
}
