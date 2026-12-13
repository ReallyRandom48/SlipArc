using System;
using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public sealed partial class ShipController
    {
        public ShipStats stats;
        public Pose pose;
        public Section section;
        public V velocity, normal;
        public float distance, throttle, boost, bank, yaw, limit, energy, shock;
        public bool grounded, resetPending;
        public float damagePulse, energyBeforeHit;
        public float speed => velocity.Length();
        public ShipController(ShipStats spec, TrackSpline road, float at, float lane = 0)
        {
            stats = spec;
            energy = spec.shield;
            limit = spec.top;
            Reset(road, at, lane);
        }
        public void Reset(TrackSpline road, float at, float lane = 0)
        {
            resetPending = true;
            distance = at;
            section = road.At(at);
            pose = section.frame;
            normal = pose.u;
            pose.p = pose.At(lane, stats.height, 0);
            velocity = V.Zero;
            grounded = true;
            yaw = 0;
        }
        public void Impact(float amount)
        {
            if (amount > 0)
            {
                if (damagePulse <= 0)
                    energyBeforeHit = energy;
                damagePulse = Math.Max(damagePulse, Clamp(.23f + amount * .052f, 0, 1));
            }
            energy = Math.Max(0, energy - amount);
            shock = Math.Max(shock, Clamp(amount * .1f, 0, 1));
        }
        public void Step(TrackSpline road, Drive d, float dt)
        {
            shock = Math.Max(0, shock - dt * 2.8f);
            boost = Math.Max(0, boost - dt);
            HoverController.Apply(this, road, dt);
            ShipSteering.Step(this, d, dt);
            velocity += ShipMotor.Acceleration(this, d, dt) * dt;
            pose.p += velocity * dt;
            distance = road.Project(pose.p, distance);
            section = road.At(distance);
            ShipCollision.Wall(this, dt);
            bank = Mix(bank, -.38f * yaw, dt * 6);
            if (V.Dot(pose.u, section.frame.u) < 0 || V.DistanceSquared(pose.p, section.frame.p) > 1600)
                Reset(road, distance);
        }
        public Pose Visual => new Pose(pose.p, pose.f, Rotate(pose.u, pose.f, bank));
    }
}
