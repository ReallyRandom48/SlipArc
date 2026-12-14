#if UNITY_6000_0_OR_NEWER
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Slip.UnitySuspension;
namespace Slip
{
    public sealed class SlipRuntime : MonoBehaviour
    {
        static SlipRuntime instance;
        public RaceRules rules;
        Game game;
        Camera eye; SoundBus bus;
#if ENABLE_INPUT_SYSTEM
        AtmosphereFX optics;
#endif
        UnityPanel panel;
#if ENABLE_INPUT_SYSTEM
        UnityControls input = new UnityControls();
#endif
        GameObject arena;
        readonly List<Mesh> dynamicMeshes = new List<Mesh>();
        readonly List<MeshRenderer> pads = new List<MeshRenderer>();
        readonly List<Mesh> bright = new List<Mesh>(), dark = new List<Mesh>();
        UnitySuspension[] bodies;
        Mesh flashes;
        Transform ghost;
        bool live;
        string current;
        GameObject Child(string title, Transform parent)
        {
            var go = new GameObject(title);
            go.transform.SetParent(parent, false);
            return go;
        }
        void Awake()
        {
            if (instance)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            Disk.root = Application.persistentDataPath;
            Time.fixedDeltaTime = .01f;
            Application.targetFrameRate = 120;
            game = new Game { laps = rules.laps, count = rules.grid, skill = rules.difficulty };
            game.Restore();
            game.factory = (k, l, b) => TrackSpline.Circuit(k, l) < rules.circuits.Length
                ? rules.circuits[TrackSpline.Circuit(k, l)].Build(b)
                : new TrackSpline(k, l, b);
            for (int i = 0; i < 8; i++)
                game.teams[i] = rules.teams[i].stats;
            game.changed = Build;
            eye = Child("Pursuit", transform).AddComponent<Camera>();
            eye.nearClipPlane = .14f;
            eye.farClipPlane = 920;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.gameObject.AddComponent<AudioListener>();
#if ENABLE_INPUT_SYSTEM
            optics = gameObject.AddComponent<AtmosphereFX>();
            optics.Prepare(eye);
#endif
            panel = new UnityPanel(transform);
            bus = gameObject.AddComponent<SoundBus>();
            bus.StartBus(game, rules);
            current = SceneManager.GetActiveScene().name;
            if (current == "PhysicsTest" || current == "Race" || current == "ZoneMode")
            {
                game.mode = current == "PhysicsTest" ? Mode.Practice : current == "ZoneMode" ? Mode.Zone : Mode.Arcade;
                game.Setup();
            }
            else
            {
                game.Setup(true);
                if (current == "ShipSelection")
                    game.Go(Page.Hangar);
                if (current == "TrackSelection")
                    game.Go(Page.Course);
            }
            SceneManager.sceneLoaded += Loaded;
            Atmosphere();
        }
        void Loaded(Scene s, LoadSceneMode mode) => Atmosphere();
        void Atmosphere()
        {
            eye.backgroundColor = Geometry.Tint(Teams.Skies[game.theme]);
            RenderSettings.fog = true;
            RenderSettings.fogColor = eye.backgroundColor;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 105;
            RenderSettings.fogEndDistance = 540;
        }
        Mesh Bake(Geo g)
        {
            Mesh m = Geometry.Bake(g);
            dynamicMeshes.Add(m);
            return m;
        }
        MeshRenderer Show(string name, Geo g)
        {
            var node = Child(name, arena.transform);
            node.AddComponent<MeshFilter>().sharedMesh = Bake(g);
            var r = node.AddComponent<MeshRenderer>();
            r.sharedMaterial = rules.paint;
            return r;
        }
        void Surface(int layer, int part)
        {
            var node = Child(layer == 8 ? "Ribbon collider" : "Retaining walls", arena.transform);
            node.layer = layer;
            node.AddComponent<MeshCollider>().sharedMesh = Bake(TrackMeshGenerator.Road(game.track, part));
        }
        void Build()
        {
            if (arena)
            {
                arena.SetActive(false);
                Destroy(arena);
            }
            foreach (var mesh in dynamicMeshes)
                Destroy(mesh);
            dynamicMeshes.Clear();
            live = false;
            arena = Child("Circuit", transform);
            pads.Clear();
            bright.Clear();
            dark.Clear();
            var race = game.race;
            race.items = rules.items.entries;
            Show("Road", TrackMeshGenerator.Road(game.track));
            Show("Grid", TrackMeshGenerator.Grid(game.track));
            Show("Horizon", TrackMeshGenerator.Landscape(game.track, game.high));
            Surface(8, 1);
            Surface(9, 2);
            foreach (var p in race.pads)
            {
                var r = Show(p.type.ToString(), p.Mesh());
                Geometry.Set(r.transform, p.pose);
                pads.Add(r);
                bright.Add(r.GetComponent<MeshFilter>().sharedMesh);
                dark.Add(Bake(p.Mesh(false)));
            }
            flashes = Show("Ion trails", new Geo()).GetComponent<MeshFilter>().sharedMesh;
            flashes.MarkDynamic();
            ghost = Show("Echo", TrackMeshGenerator.Craft(0xbceffa)).transform;
            ghost.gameObject.SetActive(false);
            bodies = new UnitySuspension[race.field.Length];
            foreach (var c in race.field)
            {
                var root = Instantiate(rules.prefabs[c.team], arena.transform);
                var motor = root.GetComponent<UnitySuspension>();
                bodies[c.id] = motor;
                motor.Attach(c);
                motor.body.collisionDetectionMode = CollisionDetectionMode.Discrete;
                motor.body.isKinematic = true;
            }
            race.physics = (c, d, dt) => bodies[c.id].Forces(d, dt);
            Atmosphere();
        }
        string Destination()
        {
            switch (game.page)
            {
                case Page.Hangar:
                    return "ShipSelection";
                case Page.Course:
                    return "TrackSelection";
                case Page.Results:
                    return "Results";
                case Page.Pause:
                case Page.Race:
                    return game.survival ? "ZoneMode" : game.mode == Mode.Practice ? "PhysicsTest" : "Race";
                default:
                    return "MainMenu";
            }
        }
        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            input.Read(game);
#else
            Debug.LogError("Enable Input System in Player Settings and restart the editor.");
            enabled = false;
#endif
            if (game.exit)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
   Application.Quit();
#endif
            }
            string target = Destination();
            if (current != target)
            {
                current = target;
                SceneManager.LoadScene(target);
            }
            Time.timeScale = game.page == Page.Pause ? 0 : 1;
        }
        void FixedUpdate()
        {
            if (game.page != Page.Race)
                return;
            var race = game.race;
            if (live)
            {
                foreach (var m in bodies)
                if (!m.body.isKinematic)
                {
                    if (m.ship.resetPending || System.Numerics.Vector3.DistanceSquared(Num(m.body.position), m.ship.pose.p) > 36)
                        m.Recover();
                    m.Read(game.track);
                }
            }
            else if (race.time + Time.fixedDeltaTime >= 0)
            {
                foreach (var m in bodies)
                {
                    m.body.isKinematic = false;
                    m.body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                    m.Recover();
                }
                live = true;
            }
            game.Tick(Time.fixedDeltaTime);
            if (!live)
                return;
            foreach (var m in bodies)
            {
                var c = m.ship;
                if (c.outOfRace || c.finish > 0 || race.ended)
                {
                    m.body.collisionDetectionMode = CollisionDetectionMode.Discrete;
                    m.body.isKinematic = true;
                    m.gameObject.SetActive(!c.outOfRace && c.id == 0);
                    continue;
                }
                if (c.resetPending || System.Numerics.Vector3.DistanceSquared(Num(m.body.position), c.pose.p) > 1)
                    m.Recover();
                m.body.linearVelocity = U(c.velocity);
            }
        }
        void LateUpdate()
        {
            game.Frame(Time.unscaledDeltaTime);
            foreach (var m in bodies)
            {
                var visual = m.transform.GetChild(0);
                visual.localRotation = Quaternion.AngleAxis(m.ship.bank * Mathf.Rad2Deg, Vector3.forward);
                visual.gameObject.SetActive(m.ship.id != 0 ? game.cam.Visible(m.ship, game.ship) : !game.cam.cockpit || game.page != Page.Race);
            }
            ghost.gameObject.SetActive(game.ghostVisible);
            if (game.ghostVisible)
                Geometry.Set(ghost, game.ghostPose);
            Geometry.Bake(Effects.Build(game.race, game.cam, game.clock), flashes);
            for (int i = 0; i < pads.Count; i++)
            {
                var mesh = game.race.pads[i].cool > 0 ? dark[i] : bright[i];
                var mf = pads[i].GetComponent<MeshFilter>();
                if (mf.sharedMesh != mesh)
                    mf.sharedMesh = mesh;
            }
            Pose view = game.cam.view;
            Vector3 from = U(game.ship.pose.p), delta = U(view.p) - from;
            if (Physics.SphereCast(from, .18f, delta.normalized, out var hit, delta.magnitude, (1 << 8) | (1 << 9)))
                view.p = Num(from + delta.normalized * Mathf.Max(.3f, hit.distance - .2f));
            Geometry.Set(eye.transform, view);
            eye.fieldOfView = game.cam.fov;
#if ENABLE_INPUT_SYSTEM
            optics.Apply(game);
#endif
            bus.synth.Sync(game);
            panel.Paint(game);
        }
        void OnDestroy()
        {
            if (instance != this)
                return;
            SceneManager.sceneLoaded -= Loaded;
            Time.timeScale = 1;
            foreach (var mesh in dynamicMeshes)
                Destroy(mesh);
        }
        void OnApplicationQuit()
        {
            if (instance == this)
                game.Save();
        }
    }
}
#endif
