using System;
using System.Collections.Generic;
using V = System.Numerics.Vector3;
namespace Slip
{
    public enum PadType
    {
        Surge, Item, Service, Ramp, Heat
    }
    public sealed class Pad
    {
        public float at, lane, width, size, cool;
        public PadType type; public Pose pose;
        public Pad(TrackSpline road, float distance, float x, PadType kind, float w = 3, float len = 8)
        {
            at = distance;
            lane = x;
            type = kind;
            width = w;
            size = len;
            pose = road.At(distance).frame;
            pose.p = pose.At(x, .105f, 0);
        }
        public bool Contains(ShipController c, float length)
        {
            if (type == PadType.Service && !PitLane.Inside(c.section, c.side))
                return false;
            return Math.Abs(M.Wrap(c.distance - at + length * .5f, length) - length * .5f) < size * .5f && Math.Abs(c.side - lane) < width && c.grounded;
        }
        public int Color => type == PadType.Surge ? 0x39ffcf : type == PadType.Item ? 0xba68ff : type == PadType.Service ? 0xffbe45 : type == PadType.Ramp ? 0x40baff : 0xfe4435;
        public Geo Mesh(bool active = true)
        {
            var g = new Geo();
            int color = active ? Color : 0x515365;
            var p = new Pose(V.Zero, V.UnitZ, V.UnitY);
            int count = Math.Max(2, (int)(size / 3));
            for (int i = 0; i < count; i++)
            {
                float z = -size / 2 + size * i / count;
                foreach (int s in new[] { -1, 1 })
                {
                    g.Q(p.At(0, 0, z + 1.35f), p.At(s * width, 0, z), p.At(s * width, 0, z + 1), p.At(0, 0, z + 2.35f), color);
                }
            }
            return g;
        }
    }
    public static partial class TrackMeshGenerator
    {
        public static Geo Grid(TrackSpline t)
        {
            var g = new Geo();
            PitLane.Signs(g, t);
            for (int i = 0; i < LapTracker.Gates; i++)
            {
                var q = t.At(i * t.length / LapTracker.Gates);
                var p = q.frame;
                for (int s = -1; s <= 1; s += 2)
                {
                    g.Box(p, s * q.width, 4, 0, 1, 8, 1, 0x243247);
                    g.Box(p, s * q.width, 6, -.6f, .6f, 3, .3f, 0x39ffcf);
                    g.Box(p, s * (q.width - 2), 8, 0, 5, .8f, 1, 0xc4dded);
                }
                if (i != 0)
                    continue;
                g.Box(p, 0, 8, 0, q.width * 2, 1.6f, .85f, 0x192536);
                for (int j = -12; j < 12; j++)
                {
                    g.Box(p, j + .5f, .05f, 0, 1, .04f, 1, j % 2 == 0 ? 0xf6ffff : 0x142335);
                    g.Box(p, j + .5f, .05f, 1, 1, .04f, 1, j % 2 != 0 ? 0xf6ffff : 0x142335);
                    g.Box(p, j + .5f, 8, -.5f, .75f, .33f, .1f, j % 3 == 0 ? 0xff7632 : 0x62ffe7);
                }
            }
            return g;
        }
    }
}
