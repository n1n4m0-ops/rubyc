using UnityEngine;
using Starfall.Player;

namespace Starfall.Combat
{
    /// <summary>Attaches the imported Kenney alien model to enemies, including enemies spawned in later waves.</summary>
    public sealed class EnemyVisualFactory : MonoBehaviour
    {
        [SerializeField] private GameObject enemyModelPrefab;

        public void Configure(GameObject modelPrefab) => enemyModelPrefab = modelPrefab;

        public void Attach(GameObject enemy)
        {
            if (enemy == null || enemyModelPrefab == null || enemy.transform.Find("Kenney Alien Visual") != null) return;
            ModelVisualUtility.Attach(enemyModelPrefab, enemy.transform, "Kenney Alien Visual", 1.8f, true);
        }
    }

    /// <summary>Displays the selected Kenney weapon model on the player.</summary>
    public sealed class WeaponModelSwitcher : MonoBehaviour
    {
        private WeaponLoadout loadout;
        private GameObject rifle;
        private GameObject gun;

        public void Configure(WeaponLoadout weaponLoadout, GameObject riflePrefab, GameObject gunPrefab)
        {
            loadout = weaponLoadout;
            if (riflePrefab != null) rifle = ModelVisualUtility.Attach(riflePrefab, transform, "Kenney Rifle Visual", 0.85f, false);
            if (gunPrefab != null) gun = ModelVisualUtility.Attach(gunPrefab, transform, "Kenney Gun Visual", 0.65f, false);
            Refresh();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (loadout == null) return;
            if (rifle != null) rifle.SetActive(loadout.SelectedIndex == 0);
            if (gun != null) gun.SetActive(loadout.SelectedIndex == 1);
        }
    }

    internal static class ModelVisualUtility
    {
        public static GameObject Attach(GameObject prefab, Transform parent, string objectName, float targetSize, bool standingCharacter)
        {
            if (prefab == null || parent == null) return null;
            GameObject visual = Object.Instantiate(prefab, parent);
            visual.name = objectName;
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;

            // Keep the gameplay collider on the original actor, not on the decorative model.
            foreach (Collider collider in visual.GetComponentsInChildren<Collider>()) Object.Destroy(collider);
            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) { Object.Destroy(visual); return null; }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            float sourceSize = standingCharacter ? bounds.size.y : Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            if (sourceSize < 0.001f) { Object.Destroy(visual); return null; }
            visual.transform.localScale = Vector3.one * (targetSize / sourceSize);

            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            Vector3 desiredCenter = parent.position;
            Vector3 correction = standingCharacter
                ? new Vector3(desiredCenter.x - bounds.center.x, parent.position.y - 1f - bounds.min.y, desiredCenter.z - bounds.center.z)
                : parent.TransformVector(-parent.InverseTransformVector(bounds.center - parent.position));
            visual.transform.position += correction;
            return visual;
        }
    }
}
