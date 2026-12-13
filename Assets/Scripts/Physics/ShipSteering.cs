using static Slip.M;
namespace Slip
{
    public static class ShipSteering
    {
        public static float Target(ShipController c, Drive d)
        {
            float ratio = Clamp(c.speed / c.stats.top, 0, 1);
            return (d.steer * c.stats.turn * (1.23f - .44f * ratio) + ShipAirbrakes.Yaw(d, c.stats)) *
             (c.grounded ? 1 : .28f) * (1 - .42f * d.left * d.right);
        }
        public static void Step(ShipController c, Drive d, float dt)
        {
            c.yaw += Clamp(9 * dt, 0, 1) * (Target(c, d) - c.yaw);
            var f = c.grounded ? Unit(Flat(c.pose.f, c.normal)) : Unit(System.Numerics.Vector3.Lerp(c.pose.f, Flat(c.pose.f, c.normal), dt * 1.25f));
            f = Rotate(f, c.normal, c.yaw * dt);
            if (!c.grounded)
                f = Rotate(f, c.pose.r, d.pitch * dt);
            c.pose = new Pose(c.pose.p, f, c.normal);
        }
    }
}
