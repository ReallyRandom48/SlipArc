#if UNITY_6000_0_OR_NEWER
using UnityEngine;
using N = System.Numerics.Vector3;
namespace Slip
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class UnitySuspension : MonoBehaviour
    {
        public static Vector3 U(N v) => new Vector3(v.X, v.Y, v.Z);
        public static N Num(Vector3 v) => new N(v.x, v.y, v.z);
        public ShipStats tuning = new ShipStats();
        public float alignment = 62, angularDamping = 10;
        public Rigidbody body;
        public ShipController ship;
        public void Attach(ShipController s)
        {
            ship = s;
            tuning = s.stats;
            body = GetComponent<Rigidbody>();
            body.mass = tuning.mass;
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            Recover();
        }
        public void Recover()
        {
            ship.resetPending = false;
            body.position = U(ship.pose.p);
            body.rotation = Quaternion.LookRotation(U(ship.pose.f), U(ship.pose.u));
            body.linearVelocity = U(ship.velocity);
            body.angularVelocity = Vector3.zero;
        }
        public void Read(TrackSpline track)
        {
            var p = Num(body.position);
            ship.pose = new Pose(p, Num(body.rotation * Vector3.forward), Num(body.rotation * Vector3.up));
            ship.velocity = Num(body.linearVelocity);
            ship.distance = track.Project(p, ship.distance);
            ship.section = track.At(ship.distance);
            if (Vector3.Dot(transform.up, U(ship.section.frame.u)) < -.1f || N.Distance(p, ship.section.frame.p) > 38)
            {
                ship.Reset(track, ship.distance);
                Recover();
            }
        }
        public void Forces(Drive input, float dt)
        {
            Vector3 sum = Vector3.zero;
            body.AddForce(Vector3.down * tuning.gravity, ForceMode.Acceleration);
            foreach (var pt in HoverController.Points)
            {
                Vector3 p = body.position + body.rotation * U(pt);
                if (Physics.Raycast(p, -transform.up, out RaycastHit hit, 3.2f, 1 << 8, QueryTriggerInteraction.Ignore))
                {
                    sum += hit.normal;
                    float lift = HoverController.Lift(tuning, hit.distance, Vector3.Dot(body.GetPointVelocity(p), hit.normal));
                    body.AddForceAtPosition(hit.normal * (lift * body.mass * .25f), p);
                }
            }
            if (!ship.grounded && sum.sqrMagnitude > .01f)
                ship.shock = Mathf.Max(ship.shock, Mathf.Clamp01(-Vector3.Dot(body.linearVelocity, sum.normalized) * .034f));
            ship.grounded = sum.sqrMagnitude > .01f;
            Vector3 normal = Vector3.Slerp(U(ship.normal), ship.grounded ? sum.normalized : Vector3.up, dt * 9);
            ship.normal = Num(normal);
            var w = body.angularVelocity;
            var turn = ShipSteering.Target(ship, input);
            Vector3 torque = Vector3.Cross(transform.up, normal) * (ship.grounded ? alignment : 6)
             - Vector3.ProjectOnPlane(w, normal) * angularDamping + normal * (turn - Vector3.Dot(w, normal)) * 9;
            if (!ship.grounded)
                torque += transform.right * input.pitch * 7;
            body.AddTorque(torque, ForceMode.Acceleration);
            body.AddForce(U(ShipMotor.Acceleration(ship, input, dt)), ForceMode.Acceleration);
            ship.bank = Mathf.Lerp(ship.bank, -.38f * turn, dt * 6);
            ship.boost = Mathf.Max(0, ship.boost - dt);
            ship.shock = Mathf.Max(0, ship.shock - dt * 2.8f);
        }
        void OnCollisionEnter(Collision hit)
        {
            if (ship != null)
                ship.Impact(Mathf.Max(0, hit.impulse.magnitude / body.mass - 2) * .4f);
        }
        void OnCollisionStay(Collision hit)
        {
            if (ship != null && hit.gameObject.layer == 9 && ship.speed > 5)
                ship.Impact(Time.fixedDeltaTime * 3);
        }
    }
}
#endif
