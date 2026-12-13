using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public static class ShipCollision
    {
        public static void Wall(ShipController c, float dt)
        {
            var road = c.section.frame;
            float side = V.Dot(c.pose.p - road.p, road.r);
            var s = c.section;
            float low = -s.width, high = s.outer;
            if (s.gap > 0)
            {
                if (side > s.width + s.gap * .5f)
                    low = s.width + s.gap;
                else
                    high = s.width;
            }
            float penetration = Math.Max(low - side, side - high) + 1.15f;
            if (c.section.divider > 0 && Math.Abs(side) < c.section.divider + 1.25f)
            {
                int branch = side == 0 ? 1 : Math.Sign(side);
                c.pose.p += road.r * (branch * (c.section.divider + 1.25f) - side);
                float towards = V.Dot(c.velocity, road.r) * branch;
                if (towards < 0)
                {
                    c.velocity -= road.r * branch * towards * 1.15f;
                    c.Impact(-towards * .18f);
                }
                return;
            }
            if (penetration <= 0 || c.section.wall <= 0)
                return;
            V outward = road.r * (side - low < high - side ? -1 : 1);
            float speed = V.Dot(c.velocity, outward);
            c.pose.p -= outward * penetration;
            if (speed > 0)
            {
                c.velocity -= outward * speed * 1.35f;
                c.velocity *= 1 - M.Clamp(speed * .004f, 0, .23f);
                c.Impact(speed * .32f + dt * 3);
            }
            c.pose = new Pose(c.pose.p, M.Unit(c.pose.f - outward * Math.Max(0, V.Dot(c.pose.f, outward)) * .38f), c.normal);
        }
    }
}
