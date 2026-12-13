#if UNITY_6000_0_OR_NEWER
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Slip.UnitySuspension;
namespace Slip
{
    public static class Geometry
    {
        static readonly List<Vector3> positions = new List<Vector3>();
        static readonly List<Color32> colors = new List<Color32>();
        static readonly List<int> indices = new List<int>();
        public static Color32 Tint(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
        public static Mesh Bake(Geo geo, Mesh output = null)
        {
            if (!output)
                output = new Mesh { name = "Slip Arc geometry" };
            output.Clear();
            positions.Clear();
            colors.Clear();
            indices.Clear();
            foreach (var f in geo.faces)
            {
                positions.Add(U(f.a));
                positions.Add(U(f.b));
                positions.Add(U(f.c));
                var k = Tint(f.color);
                for (int i = 0; i < 3; i++)
                {
                    indices.Add(indices.Count);
                    colors.Add(k);
                }
            }
            if (positions.Count > 65534)
                output.indexFormat = IndexFormat.UInt32;
            output.SetVertices(positions);
            output.SetColors(colors);
            output.SetTriangles(indices, 0);
            output.RecalculateBounds();
            return output;
        }
        public static void Set(Transform t, Pose p)
        {
            t.SetPositionAndRotation(U(p.p), Quaternion.LookRotation(U(p.f), U(p.u)));
        }
    }
}
#endif
