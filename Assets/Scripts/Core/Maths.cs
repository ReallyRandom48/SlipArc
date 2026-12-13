using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public static class M
    {
        public const float Rad = (float)Math.PI / 180f;
        public static float Sin(float t) => (float)Math.Sin(t);
        public static float Cos(float t) => (float)Math.Cos(t);
        public static float Clamp(float v, float a = -1, float b = 1) => Math.Max(a, Math.Min(v, b));
        public static float Wrap(float x, float n) => x - n * (float)Math.Floor(x / n);
        public static float Mix(float a, float b, float t) => a + (b - a) * t;
        public static V Unit(V v) => v.LengthSquared() < .000001f ? V.UnitZ : V.Normalize(v);
        public static V Flat(V v, V n) => v - n * V.Dot(v, n);
        public static V Rotate(V v, V n, float a) => v * Cos(a) + V.Cross(n, v) * Sin(a) + n * V.Dot(n, v) * (1 - Cos(a));
    }
    public struct Drive
    {
        public float steer, gas, brake, left, right, pitch;
        public bool fire, rear;
    }
    public struct Pose
    {
        public V p, f, r, u;
        public Pose(V position, V forward, V up)
        {
            p = position;
            f = M.Unit(forward);
            r = M.Unit(V.Cross(up, f));
            u = V.Cross(f, r);
        }
        public V At(float x, float y, float z) => p + r * x + u * y + f * z;
    }
}
