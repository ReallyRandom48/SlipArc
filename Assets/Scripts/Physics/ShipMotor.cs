using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public static class ShipMotor
    {
        public static V Acceleration(ShipController c, Drive d, float dt)
        {
            ShipStats s = c.stats;
            c.throttle += Clamp(dt * 11, 0, 1) * (d.gas - c.throttle);
            float v = V.Dot(c.velocity, c.pose.f), limit = c.limit * (c.boost > 0 ? 1.28f : 1);
            float thrust = c.throttle * s.thrust * (850 / s.mass) * (1 - .35f * Clamp(v / limit, 0, 1)) + (c.boost > 0 ? 54 : 0);
            float drag = .036f + .00052f * System.Math.Abs(v) + ShipAirbrakes.Drag(d, s);
            float lateral = V.Dot(c.velocity, c.pose.r);
            return c.pose.f * (thrust - v * drag - System.Math.Max(0, v - limit) * 5) -
             c.pose.r * (lateral * s.grip * 1.1f * (c.grounded ? 1 : .1f) * (1 + d.left * d.right));
        }
    }
}
