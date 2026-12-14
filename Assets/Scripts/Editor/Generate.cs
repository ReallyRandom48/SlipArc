#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
namespace Slip.Editor
{
    public static class Generate
    {
        const string Data = "Assets/ScriptableObjects/";
        static readonly string[] Names = { "Bootstrap", "MainMenu", "ShipSelection", "TrackSelection", "Race", "ZoneMode", "Results", "PhysicsTest" };
        static T Asset<T>(string path) where T : ScriptableObject
        {
            T value = AssetDatabase.LoadAssetAtPath<T>(path);
            if (!value)
            {
                value = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(value, path);
            }
            return value;
        }
        [InitializeOnLoadMethod]
        static void OnImport()
        {
            if (Application.isBatchMode || File.Exists("Assets/Scenes/Bootstrap.unity"))
                return;
            EditorApplication.delayCall += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode && !File.Exists("Assets/Scenes/Bootstrap.unity") && !SceneManager.GetActiveScene().isDirty)
                    All();
            };
        }
        static void Pipeline()
        {
            const string path = Data + "RacePipeline.asset";
            var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (!rp)
            {
                var data = Asset<UniversalRendererData>(Data + "Forward.asset");
                rp = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                var serialized = new SerializedObject(rp);
                var list = serialized.FindProperty("m_RendererDataList");
                list.arraySize = 1;
                list.GetArrayElementAtIndex(0).objectReferenceValue = data;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                rp.supportsHDR = true;
                rp.msaaSampleCount = 4;
                AssetDatabase.CreateAsset(rp, path);
            }
            GraphicsSettings.defaultRenderPipeline = rp;
            QualitySettings.renderPipeline = rp;
        }
        static AudioMixerGroup Mixer()
        {
            const string path = "Assets/Audio/SlipArc.mixer";
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
            if (!mixer)
            {
                // Unity exposes mixer authoring through its editor assembly.
                foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    var cls = assembly.GetType("UnityEditor.Audio.AudioMixerController");
                    if (cls == null)
                        continue;
                    var method = cls.GetMethod("CreateMixerControllerAtPath", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(string) }, null);
                    if (method == null)
                        continue;
                    method.Invoke(null, new object[] { path });
                    mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
                    break;
                }
            }
            if (!mixer)
            {
                Debug.LogWarning("Mixer creation unavailable. Audio will use direct output.");
                return null;
            }
            var groups = mixer.FindMatchingGroups("Master");
            return groups.Length > 0 ? groups[0] : null;
        }
        static GameObject Vehicle(int i, ShipDefinition team, Material paint)
        {
            string path = "Assets/Models/Frame" + i + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                mesh = new Mesh();
                AssetDatabase.CreateAsset(mesh, path);
            }
            Geometry.Bake(TrackMeshGenerator.Craft(team.stats.paint, i), mesh);
            EditorUtility.SetDirty(mesh);
            var root = new GameObject("Frame " + i);
            root.layer = 10;
            var b = root.AddComponent<Rigidbody>();
            b.mass = team.stats.mass;
            b.useGravity = false;
            root.AddComponent<BoxCollider>().size = new Vector3(3, .9f, 4);
            root.AddComponent<UnitySuspension>().tuning = team.stats;
            var shell = new GameObject("Shell");
            shell.transform.SetParent(root.transform, false);
            shell.AddComponent<MeshFilter>().sharedMesh = mesh;
            shell.AddComponent<MeshRenderer>().sharedMaterial = paint;
            var result = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Frame" + i + ".prefab");
            Object.DestroyImmediate(root);
            return result;
        }
        [MenuItem("Tools/AG Racing/Generate Complete Game")]
        public static void All()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            foreach (var dir in new[] { "Scenes", "Materials", "Models", "ScriptableObjects", "Prefabs", "Audio", "Textures", "Tests" })
                if (!AssetDatabase.IsValidFolder("Assets/" + dir))
                    AssetDatabase.CreateFolder("Assets", dir);
            if (!File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
            {
                var pkg = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui/package.json");
                if (pkg != null)
                {
                    string path = Path.Combine(pkg.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
                    if (File.Exists(path))
                        AssetDatabase.ImportPackage(path, false);
                }
            }
            Pipeline();
            var settingsObjects = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            var settings = settingsObjects.Length > 0 ? new SerializedObject(settingsObjects[0]) : null;
            var input = settings?.FindProperty("activeInputHandler");
            if (input != null && input.intValue == 0)
            {
                input.intValue = 1;
                settings.ApplyModifiedPropertiesWithoutUndo();
                Debug.LogWarning("Restart the Editor to enable the Input System.");
            }
            var rules = Asset<RaceRules>(Data + "Series.asset");
            var paint = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Ribbon.mat");
            if (!paint)
            {
                var shader = Shader.Find("SlipArc/Ribbon");
                if (!shader)
                    throw new InvalidOperationException("Wait for the Ribbon shader to import.");
                paint = new Material(shader) { enableInstancing = true };
                AssetDatabase.CreateAsset(paint, "Assets/Materials/Ribbon.mat");
            }
            rules.paint = paint;
            rules.output = Mixer();
            rules.teams = new ShipDefinition[8];
            rules.prefabs = new GameObject[8];
            var ships = Teams.Create();
            for (int i = 0; i < 8; i++)
            {
                string path = Data + "Team" + i + ".asset";
                bool fresh = !File.Exists(path);
                var team = Asset<ShipDefinition>(path);
                if (fresh)
                {
                    team.stats = ships[i];
                    EditorUtility.SetDirty(team);
                }
                rules.teams[i] = team;
                rules.prefabs[i] = Vehicle(i, team, paint);
            }
            rules.items = Asset<ItemDefinition>(Data + "Pickups.asset");
            rules.circuits = new TrackDefinition[TrackSpline.RouteCount / 2];
            for (int i = 0; i < rules.circuits.Length; i++)
            {
                var t = Asset<TrackDefinition>(Data + "Circuit" + i + ".asset");
                if (t.points == null || t.points.Length < 4)
                {
                    t.environment = TrackSpline.Venue(i);
                    t.layout = TrackSpline.Variant(i);
                    t.points = new TrackSpline(t.environment, t.layout).nodes;
                    EditorUtility.SetDirty(t);
                }
                rules.circuits[i] = t;
            }
            EditorUtility.SetDirty(rules);
            var scenes = new List<EditorBuildSettingsScene>();
            foreach (string name in Names)
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var runtime = new GameObject("Slip Arc").AddComponent<SlipRuntime>();
                runtime.rules = rules;
                string path = "Assets/Scenes/" + name + ".unity";
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new IOException(path);
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(scenes[0].path);
            Debug.Log("Slip Arc generated. Open PhysicsTest for a solo suspension session.");
        }
        [MenuItem("Tools/AG Racing/Regenerate Selected Circuit")]
        static void ResetCircuit()
        {
            if (!(Selection.activeObject is TrackDefinition t))
                throw new InvalidOperationException("Select a Circuit asset.");
            Undo.RecordObject(t, "Regenerate circuit");
            t.points = new TrackSpline(t.environment, t.layout).nodes;
            EditorUtility.SetDirty(t);
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Tools/AG Racing/Build Windows")]
        public static void Windows()
        {
            All();
            Directory.CreateDirectory("Build/Unity");
            var report = BuildPipeline.BuildPlayer(Array.ConvertAll(EditorBuildSettings.scenes, s => s.path), "Build/Unity/SlipArc.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception(report.summary.result.ToString());
        }
    }
}
#endif
