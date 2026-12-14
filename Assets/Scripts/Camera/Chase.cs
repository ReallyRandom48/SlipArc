using System.Numerics;
using static Slip.M;
namespace Slip
{
    public sealed class Chase
    {
        public Pose view; public float fov = 65;
        public bool cockpit;
        public bool Visible(ShipController other, ShipController pilot)
        {
            if (other.outOfRace || other.finish > 0)
                return false;
            var v = other.pose.p - view.p;
            float z = Vector3.Dot(v, view.f);
            if (z < .1f)
                return false;
            return z > Vector3.Dot(pilot.pose.p - view.p, view.f) - 1.7f || System.Math.Abs(Vector3.Dot(v, view.r)) > 3.3f;
        }
        public void Follow(ShipController ship, bool rear, float dt)
        {
            Pose p = ship.pose;
            Vector3 f = rear ? -p.f : p.f;
            float ratio = Clamp(ship.speed / ship.stats.top, 0, 1);
            var up = Unit(Vector3.Lerp(Vector3.UnitY, p.u, .72f));
            Vector3 eye = p.p + p.u * (cockpit ? .82f : 3.15f - .82f * ratio) - f * (cockpit ? -.5f : 8.1f - ratio * 1.1f);
            if (cockpit || view.f == Vector3.Zero || Vector3.Dot(view.f, f) < 0)
                view.p = eye;
            var target = p.p + f * 17 + ship.velocity * .065f;
            view = new Pose(Vector3.Lerp(view.p, eye, Clamp(dt * 27, 0, 1)), target - eye, Rotate(up, f, ship.bank * .22f));
            var road = ship.section.frame;
            float side = Vector3.Dot(view.p - road.p, road.r);
            var sec = ship.section;
            bool pit = sec.gap > 0 && PitLane.Inside(sec, ship.side);
            float low = pit ? sec.width + sec.gap : -sec.width;
            float high = pit || sec.gap == 0 ? sec.outer : sec.width;
            view.p += road.r * (Clamp(side, low + 1, high - 1) - side);
            float height = Vector3.Dot(view.p - road.p, road.u);
            if (height < 1)
                view.p += road.u * (1 - height);
            view.p += p.r * Sin(ship.distance * 3) * ship.shock * .22f;
            fov = Mix(fov, 66 + 23 * ratio + (ship.boost > 0 ? 11 : 0), Clamp(dt * 6, 0, 1));
        }
    }
}
