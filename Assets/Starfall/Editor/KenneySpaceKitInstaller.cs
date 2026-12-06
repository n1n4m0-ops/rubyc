using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Starfall.Combat;
using Starfall.Player;

namespace Starfall.EditorTools
{
    /// <summary>Applies Kenney Space Kit OBJ imports to the currently open mission scene.</summary>
    public static class KenneySpaceKitInstaller
    {
        private const string ModelRoot = "Assets/Starfall/Models/kenney_space/Models/OBJ/";

        [MenuItem("Starfall/Apply Kenney Space Kit Models")]
        public static void ApplyModels()
        {
            GameObject alien = LoadModel("alien.obj");
            GameObject astronaut = LoadModel("astronautA.obj");
            GameObject rifle = LoadModel("weapon_rifle.obj");
            GameObject gun = LoadModel("weapon_gun.obj");
            GameObject rock = LoadModel("rock_largeA.obj");
            GameObject crystals = LoadModel("rock_crystalsLargeB.obj");
            if (alien == null || astronaut == null || rifle == null || gun == null || rock == null || crystals == null)
            {
                EditorUtility.DisplayDialog("Kenney Space Kit", "Mindestens ein Modell wurde nicht gefunden. Prüfe, ob die OBJ-Dateien unter Assets/Starfall/Models/kenney_space/Models/OBJ liegen und Unity sie importiert hat.", "OK");
                return;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                EditorUtility.DisplayDialog("Kenney Space Kit", "Öffne zuerst die Starter-Mission in Unity.", "OK");
                return;
            }

            PlayerHealth playerHealth = Object.FindAnyObjectByType<PlayerHealth>();
            if (playerHealth == null)
            {
                EditorUtility.DisplayDialog("Kenney Space Kit", "In der geöffneten Szene wurde kein Spieler gefunden. Erstelle zuerst die Starter Mission.", "OK");
                return;
            }

            GameObject player = playerHealth.gameObject;
            ReplaceActorVisual(player, astronaut, "Kenney Astronaut Visual", 1.8f);
            WeaponLoadout loadout = player.GetComponent<WeaponLoadout>() ?? player.AddComponent<WeaponLoadout>();
            Transform mount = player.transform.Find("Kenney Weapon Mount");
            if (mount == null)
            {
                GameObject mountObject = new GameObject("Kenney Weapon Mount");
                Undo.RegisterCreatedObjectUndo(mountObject, "Create Kenney weapon mount");
                mount = mountObject.transform;
                mount.SetParent(player.transform, false);
                mount.localPosition = new Vector3(0.35f, 1.15f, 0.35f);
            }
            WeaponModelSwitcher switcher = mount.GetComponent<WeaponModelSwitcher>() ?? Undo.AddComponent<WeaponModelSwitcher>(mount.gameObject);
            switcher.Configure(loadout, rifle, gun);

            EnemyVisualFactory factory = Object.FindAnyObjectByType<EnemyVisualFactory>();
            MissionDirector mission = Object.FindAnyObjectByType<MissionDirector>();
            if (mission != null && factory == null)
            {
                factory = Undo.AddComponent<EnemyVisualFactory>(mission.gameObject);
            }
            if (factory != null) factory.Configure(alien);
            foreach (EnemyHealth enemyHealth in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            {
                ReplaceActorVisual(enemyHealth.gameObject, alien, "Kenney Alien Visual", 1.8f);
                if (factory != null) factory.Attach(enemyHealth.gameObject);
            }

            AddRockDecoration(rock, "Kenney Rock Decoration A", new Vector3(-9f, 0f, 2f), 1.8f);
            AddRockDecoration(crystals, "Kenney Crystal Decoration", new Vector3(8f, 0f, 12f), 1.6f);
            AddRockDecoration(rock, "Kenney Rock Decoration B", new Vector3(9f, 0f, -4f), 1.4f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Kenney Space Kit", "Modelle wurden in der geöffneten Szene angewendet. Spieler: Astronaut, Gegner: Alien, Waffen: Rifle/Gun, dazu Felsen-Deko. Die vorhandenen Collider und Deckungen bleiben erhalten.", "OK");
        }

        private static GameObject LoadModel(string fileName)
        {
            string path = ModelRoot + fileName;
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null) Debug.LogWarning($"Kenney model not found or not imported: {path}");
            return model;
        }

        private static void ReplaceActorVisual(GameObject actor, GameObject model, string visualName, float height)
        {
            Transform oldVisual = actor.transform.Find(visualName);
            if (oldVisual != null) Object.DestroyImmediate(oldVisual.gameObject);
            foreach (Renderer renderer in actor.GetComponents<Renderer>()) renderer.enabled = false;
            GameObject visual = ModelVisualUtility.Attach(model, actor.transform, visualName, height, true);
            if (visual != null) Undo.RegisterCreatedObjectUndo(visual, "Add Kenney actor model");
        }

        private static void AddRockDecoration(GameObject model, string objectName, Vector3 position, float size)
        {
            if (Object.FindAnyObjectByType<Transform>() == null) return;
            GameObject existing = GameObject.Find(objectName);
            if (existing != null) return;
            GameObject visual = ModelVisualUtility.Attach(model, null, objectName, size, false);
            // Attach() requires a parent for its normalized offset; create the scene object at the desired location.
            if (visual == null)
            {
                visual = Object.Instantiate(model);
                visual.name = objectName;
                visual.transform.position = position;
                visual.transform.localScale = Vector3.one * size;
            }
            else visual.transform.position = position;
            Undo.RegisterCreatedObjectUndo(visual, "Add Kenney rock decoration");
        }
    }
}
