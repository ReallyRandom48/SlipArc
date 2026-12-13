using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public sealed partial class ShipController
    {
        public ShipController marked;
        public float acquisition;
        public bool locked => marked != null && acquisition >= 1;
    }
    public sealed partial class RaceManager
    {
        bool Eligible(ShipController c, ShipController rival)
        {
            if (rival == null || rival == c || rival.outOfRace || rival.energy <= 0 || rival.finish > 0)
                return false;
            float gap = M.Wrap(rival.distance - c.distance, road.length);
            if (gap < 2 || gap > Math.Min(125, items[(int)Item.Missile].range))
                return false;
            if (V.Dot(rival.pose.p - c.pose.p, c.pose.f) <= 0)
                return false;
            if (c.section.gap > 0 && rival.section.gap > 0 &&
                PitLane.Inside(c.section,c.side) != PitLane.Inside(rival.section,rival.side))
                return false;
            return true;
        }

        public void Acquire(ShipController c, float dt)
        {
            if (c.item != Item.Missile) return;
            if (c.jam > 0 || !Eligible(c, c.marked))
            {
                c.acquisition = 0;
                c.marked = null;
                if (c.jam > 0) return;
                float best = float.MaxValue;
                foreach (var rival in field)
                {
                    if (!Eligible(c, rival)) continue;
                    float gap = M.Wrap(rival.distance - c.distance, road.length);
                    if (gap >= best) continue;
                    best = gap;
                    c.marked = rival;
                }
            }
            if (c.marked == null || c.locked) return;
            c.acquisition = Math.Min(1, c.acquisition + dt / .35f);
            if (c.locked && c == pilot) sound?.Invoke(9);
        }
    }
}
