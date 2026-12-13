using System.Numerics;
using static Slip.M;
namespace Slip
{
    public static class HoverController
    {
        public static readonly Vector3[] Points = { new Vector3(-.94f, 0, 1.55f), new Vector3(.94f, 0, 1.55f), new Vector3(-.94f, 0, -1.55f), new Vector3(.94f, 0, -1.55f) };
        public static float Lift(ShipStats s, float distance, float normalSpeed)
        {
            return Clamp(s.gravity + s.spring * s.stability * (s.height - distance) - s.damping * normalSpeed, -16, 210);
        }
        // Standalone suspension uses four short rays against the local road planes.
        public static void Apply(ShipController c, TrackSpline road, float dt)
        {
            Vector3 normal = Vector3.Zero, acc = -c.stats.gravity * Vector3.UnitY;
            int hits = 0;
            foreach (var pt in Points)
            {
                Vector3 x = c.pose.At(pt.X, 0, pt.Z);
                Section sec = road.At(c.distance + Vector3.Dot(x - c.section.frame.p, c.section.frame.f));
                var m = sec.frame;
                float dot = Vector3.Dot(c.pose.u, m.u);
                if (dot < .25f || System.Math.Abs(Vector3.Dot(x - m.p, m.r)) > sec.width)
                    continue;
                float gap = Vector3.Dot(x - m.p, m.u) / dot;
                if (gap > 3.2f)
                    continue;
                acc += .25f * Lift(c.stats, gap, Vector3.Dot(c.velocity, m.u)) * m.u;
                hits++;
                normal += m.u;
            }
            if (!c.grounded && hits > 0)
                c.shock = System.Math.Max(c.shock, Clamp(-Vector3.Dot(c.velocity, Unit(normal)) * .034f, 0, 1));
            c.grounded = hits > 0;
            c.velocity += acc * dt;
            var up = c.grounded ? Unit(normal) : Vector3.UnitY;
            c.normal = Unit(Vector3.Lerp(c.normal, up, Clamp((c.grounded ? 10 : 1.7f) * dt, 0, 1)));
        }
    }
}
