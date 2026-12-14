using System;
using System.IO;
using System.Text;
using V = System.Numerics.Vector3;
namespace Slip
{
    [Serializable]
    public class Profile
    {
        public int version = 1, credits, starts, bestZone, medals, cups;
        public int[] levels = new int[48], points = new int[16], runs = new int[8];
        public float[] bestLap = new float[TrackSpline.RouteCount], bestRun = new float[TrackSpline.RouteCount];
        public int stage, leagueTeam, leagueCount = 8;
        public float sensitivity = 1, dead = .16f;
        public bool high = true;
        public int[] pad = { 0, 1, 2, 3, 4, 5, 6, 7 };
        public int[] keys = { 87, 83, 65, 68, 81, 69, 32, 82, 67, 27 };
        public float[] volume = { .7f, .45f, .8f, .6f, .4f };
        public bool Valid()
        {
            if ((bestLap?.Length == 42 || bestLap?.Length == 112) && bestRun?.Length == bestLap.Length)
            {
                Array.Resize(ref bestLap, TrackSpline.RouteCount);
                Array.Resize(ref bestRun, TrackSpline.RouteCount);
            }
            if (version != 1 || levels?.Length != 48 || points?.Length != 16 || runs?.Length != 8 || bestLap?.Length != TrackSpline.RouteCount ||
             bestRun?.Length != TrackSpline.RouteCount || keys?.Length != 10 || volume?.Length != 5 || stage < 0 || stage > 2 ||
             leagueTeam < 0 || leagueTeam >= 8 || leagueCount < 2 || leagueCount > 16 || credits < 0 || !(sensitivity >= .5f && sensitivity <= 2) || !(dead >= 0 && dead <= .5f))
                return false;
            if (pad?.Length != 8)
                return false;
            for (int i = 0; i < 8; i++)
                if (Array.IndexOf(pad, i) < 0)
                    return false;
            foreach (int n in keys)
                if (n < 1 || n >= 256)
                    return false;
            foreach (int n in levels)
                if (n < 0 || n > 5)
                    return false;
            foreach (float n in volume)
                if (!(n >= 0 && n <= 1))
                    return false;
            return true;
        }
    }
    [Serializable]
    public struct Trace
    {
        public float x, y, z, a, b, c, l, m, n;
        public Trace(Pose p)
        {
            x = p.p.X;
            y = p.p.Y;
            z = p.p.Z;
            a = p.f.X;
            b = p.f.Y;
            c = p.f.Z;
            l = p.u.X;
            m = p.u.Y;
            n = p.u.Z;
        }
        public Pose Pose => new Pose(new V(x, y, z), new V(a, b, c), new V(l, m, n));
    }
    [Serializable]
    public class Ghost
    {
        public int team; public Trace[] frames;
    }
    public static class Disk
    {
        public static string root;
        public static T Read<T>(string file) where T : class
        {
            if (root == null && !Path.IsPathRooted(file))
                return null;
            try
            {
                string path = Path.Combine(root ?? "", file);
                if (!File.Exists(path) || new FileInfo(path).Length > 16000000)
                    return null;
#if UNITY_6000_0_OR_NEWER
   return UnityEngine.JsonUtility.FromJson<T>(File.ReadAllText(path));
#else
                using (var stream = File.OpenRead(path))
                {
                    if (stream.ReadByte() != 0xef || stream.ReadByte() != 0xbb || stream.ReadByte() != 0xbf)
                        stream.Position = 0;
                    return (T)new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(T)).ReadObject(stream);
                }
#endif
            }
            catch (Exception) { return null; }
        }
        public static bool Write<T>(string file, T data)
        {
            if (root == null)
                return false;
            try
            {
                Directory.CreateDirectory(root);
                string path = Path.Combine(root ?? "", file);
#if UNITY_6000_0_OR_NEWER
   File.WriteAllText(path+".tmp",UnityEngine.JsonUtility.ToJson(data));
#else
                using (var stream = File.Create(path + ".tmp"))
                    new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(T)).WriteObject(stream, data);
#endif
                if (File.Exists(path))
                    File.Replace(path + ".tmp", path, path + ".bak");
                else
                    File.Move(path + ".tmp", path);
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
