using System;
using V = System.Numerics.Vector3;
using Slip;
public static partial class Checks
{
    static void Scenery()
    {
        for (int k = 0; k < 7; k++)
        {
            var track = new TrackSpline(k, 2);
            var geo = TrackMeshGenerator.Landscape(track, true);
            foreach (var face in geo.faces)
            {
                var v = face.a;
                if (v.Y >= -50)
                    continue;
                foreach (var section in track.samples)
                {
                    V d = v - section.frame.p;
                    if (d.X * d.X + d.Z * d.Z < 18 * 18)
                        throw new Exception("Intruding structure in " + k);
                }
            }
        }
        Assert(true, "scenery base clearance");
    }
}
