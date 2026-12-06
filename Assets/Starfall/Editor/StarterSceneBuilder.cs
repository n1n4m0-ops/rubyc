using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Starfall.Combat;
using Starfall.Mission;
using Starfall.Player;

namespace Starfall.EditorTools
{
    public static class StarterSceneBuilder
    {
        private const string Root = "Assets/Starfall";
        private const string ScenePath = Root + "/Scenes/StarterMission.unity";
        private const string MaterialsPath = Root + "/Materials";

        [MenuItem("Starfall/Create Starter Mission")]
        public static void CreateStarterMission()
        {
            EnsureFolders();
            Material groundMaterial = GetOrCreateMaterial("ArenaFloor", new Color(0.12f, 0.16f, 0.22f));
            Material obstacleMaterial = GetOrCreateMaterial("ArenaSteel", new Color(0.28f, 0.38f, 0.48f));
            Material playerMaterial = GetOrCreateMaterial("Pilot", new Color(0.12f, 0.78f, 0.9f));
            Material enemyMaterial = GetOrCreateMaterial("Sentinel", new Color(0.9f, 0.22f, 0.18f));
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "StarterMission";
            CreatePrimitive("Arena Floor", PrimitiveType.Cube, new Vector3(0f, -0.5f, 4f), new Vector3(36f, 1f, 36f), groundMaterial);
            CreatePrimitive("Cover A", PrimitiveType.Cube, new Vector3(-3f, 0.65f, 3f), new Vector3(2f, 1.3f, 1.2f), obstacleMaterial);
            CreatePrimitive("Cover B", PrimitiveType.Cube, new Vector3(4f, 0.65f, 7f), new Vector3(2.4f, 1.3f, 1.2f), obstacleMaterial);
            CreatePrimitive("Cover C", PrimitiveType.Cube, new Vector3(0f, 1f, 12f), new Vector3(4f, 2f, 1.2f), obstacleMaterial);
            GameObject player = CreatePrimitive("Pilot", PrimitiveType.Capsule, new Vector3(0f, 1f, -3f), Vector3.one, playerMaterial);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController cc = player.AddComponent<CharacterController>(); cc.height = 2f; cc.radius = 0.45f;
            player.AddComponent<PlayerMotor>();
            PlayerCombat combat = player.AddComponent<PlayerCombat>();
            PlayerHealth playerHealth = player.AddComponent<PlayerHealth>();
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag = "MainCamera";
            FollowCamera followCamera = cameraObject.AddComponent<FollowCamera>(); followCamera.Target = player.transform;
            GameObject lightObject = new GameObject("Directional Light", typeof(Light));
            Light directionalLight = lightObject.GetComponent<Light>(); directionalLight.type = LightType.Directional; directionalLight.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            MissionUI hud = CreateHud();
            MissionDirector mission = new GameObject("Mission Director").AddComponent<MissionDirector>();
            mission.Configure(hud, playerHealth);
            SerializedObject combatSerialized = new SerializedObject(combat); combatSerialized.FindProperty("hud").objectReferenceValue = hud; combatSerialized.ApplyModifiedPropertiesWithoutUndo();

            Vector3[] enemyPositions = { new Vector3(-7f, 1f, 7f), new Vector3(6f, 1f, 5f), new Vector3(1f, 1f, 13f) };
            for (int i = 0; i < enemyPositions.Length; i++)
            {
                GameObject enemy = CreatePrimitive($"Sentinel {i + 1}", PrimitiveType.Capsule, enemyPositions[i], Vector3.one, enemyMaterial);
                enemy.AddComponent<EnemyHealth>().SetMission(mission);
                enemy.AddComponent<EnemyAI>().SetTarget(player.transform);
            }
            GameObject relay = CreatePrimitive("Bonus Relay", PrimitiveType.Cylinder, new Vector3(0f, 0.8f, 16f), new Vector3(0.8f, 1.6f, 0.8f), GetOrCreateMaterial("Relay", new Color(0.2f, 0.7f, 1f)));
            relay.AddComponent<RelayObjective>().Configure(mission);
            for (int i = 0; i < 10; i++)
            {
                GameObject stripe = CreatePrimitive($"Floor Marking {i}", PrimitiveType.Cube, new Vector3(-15f + i * 3.3f, 0.012f, 4f), new Vector3(0.04f, 0.02f, 34f), GetOrCreateMaterial("ArenaMarking", new Color(0.12f, 0.45f, 0.58f)));
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Selection.activeGameObject = player; AssetDatabase.SaveAssets();
            Debug.Log($"Starter mission created: {ScenePath}");
        }

        [MenuItem("Starfall/Build Windows Executable")]
        public static void BuildWindowsExecutable()
        {
            if (!File.Exists(ScenePath)) { EditorUtility.DisplayDialog("Starfall build", "Create the Starter Mission first.", "OK"); return; }
            Directory.CreateDirectory("Build/Windows");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Build/Windows/Starfall.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result == BuildResult.Succeeded)
                EditorUtility.DisplayDialog("Starfall build", "Build complete: Build/Windows/Starfall.exe", "OK");
            else
                EditorUtility.DisplayDialog("Starfall build", $"Build failed: {report.summary.result}", "OK");
        }

        private static MissionUI CreateHud()
        {
            GameObject canvasObject = new GameObject("Mission HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920f, 1080f);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text objective = CreateText(canvasObject.transform, "Objective", font, 28, TextAnchor.UpperLeft, new Vector2(24f, -24f), new Vector2(600f, 60f), new Vector2(0f, 1f));
            Text health = CreateText(canvasObject.transform, "Health", font, 24, TextAnchor.LowerLeft, new Vector2(24f, 24f), new Vector2(500f, 50f), new Vector2(0f, 0f));
            Text status = CreateText(canvasObject.transform, "Mission Status", font, 30, TextAnchor.UpperCenter, new Vector2(0f, -28f), new Vector2(1000f, 60f), new Vector2(0.5f, 1f));
            Text crosshair = CreateText(canvasObject.transform, "Crosshair", font, 28, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(50f, 50f), new Vector2(0.5f, 0.5f)); crosshair.text = "+";
            MissionUI hud = canvasObject.AddComponent<MissionUI>(); hud.Configure(objective, health, status, crosshair); return hud;
        }
        private static Text CreateText(Transform parent, string objectName, Font font, int size, TextAnchor alignment, Vector2 position, Vector2 dimensions, Vector2 anchor)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white; text.alignment = alignment; text.horizontalOverflow = HorizontalWrapMode.Overflow; text.verticalOverflow = VerticalWrapMode.Overflow; return text;
        }
        private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type); go.name = name; go.transform.position = position; go.transform.localScale = scale;
            Renderer renderer = go.GetComponent<Renderer>(); if (renderer != null) renderer.sharedMaterial = material; return go;
        }
        private static Material GetOrCreateMaterial(string name, Color color)
        {
            string path = $"{MaterialsPath}/{name}.mat";
            Shader shader = GraphicsSettings.currentRenderPipeline != null ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new System.InvalidOperationException("No compatible arena shader found.");
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(shader); AssetDatabase.CreateAsset(material, path); }
            else if (material.shader != shader) material.shader = shader;
            material.color = color; EditorUtility.SetDirty(material); return material;
        }
        private static void EnsureFolders() { Directory.CreateDirectory(Root + "/Scenes"); Directory.CreateDirectory(MaterialsPath); AssetDatabase.Refresh(); }
    }
}
