#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Slip.Editor
{
    public static class Verify
    {
        [MenuItem("Tools/AG Racing/Verify Suspension")]
        public static void Suspension()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Run in Edit Mode.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var previous = SceneManager.GetActiveScene().path;
            var mode = Physics.simulationMode;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                Physics.simulationMode = SimulationMode.Script;
                var floor = new GameObject("Probe surface");
                floor.layer = 8;
                floor.transform.position = new Vector3(0, -.5f, 0);
                floor.AddComponent<BoxCollider>().size = new Vector3(500, 1, 500);
                var root = new GameObject("Suspension probe");
                root.AddComponent<BoxCollider>().size = new Vector3(3, .9f, 4);
                var motor = root.AddComponent<UnitySuspension>();
                var ship = new ShipController(new ShipStats(), new TrackSpline(), 0);
                ship.pose = new Pose(System.Numerics.Vector3.UnitY * 2.75f, System.Numerics.Vector3.UnitZ, System.Numerics.Vector3.UnitY);
                ship.normal = ship.pose.u;
                motor.Attach(ship);
                motor.body.interpolation = RigidbodyInterpolation.None;
                Physics.SyncTransforms();
                void Sim(Drive drive, int n)
                {
                    for (int i = 0; i < n; i++)
                    {
                        var rb = motor.body;
                        ship.pose = new Pose(UnitySuspension.Num(rb.position), UnitySuspension.Num(rb.rotation * Vector3.forward), UnitySuspension.Num(rb.rotation * Vector3.up));
                        ship.velocity = UnitySuspension.Num(rb.linearVelocity);
                        motor.Forces(drive, .01f);
                        Physics.Simulate(.01f);
                    }
                }
                Sim(default, 250);
                if (!ship.grounded || Mathf.Abs(root.transform.position.y - ship.stats.height) > .12f)
                    throw new Exception("Hover height failed.");
                Sim(new Drive { gas = 1 }, 115);
                float speed = motor.body.linearVelocity.magnitude;
                if (speed < 23)
                    throw new Exception("Thrust failed.");
                Sim(new Drive { left = 1, right = 1 }, 60);
                if (motor.body.linearVelocity.magnitude > speed * .7f)
                    throw new Exception("Dual braking failed.");
                Sim(new Drive { left = 1 }, 45);
                if (motor.body.angularVelocity.y >= -.15f)
                    throw new Exception("Yaw failed.");
                Debug.Log("PASS Slip Arc Unity suspension, acceleration and airbrakes");
            }
            finally
            {
                Physics.simulationMode = mode;

                if (!string.IsNullOrEmpty(previous))
                    EditorSceneManager.OpenScene(previous);
                else
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }
    }
}
#endif
