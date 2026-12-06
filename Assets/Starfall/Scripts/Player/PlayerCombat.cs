using UnityEngine;
using Starfall.Combat;

namespace Starfall.Player
{
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private float range = 60f;
        [SerializeField] private float damage = 34f;
        [SerializeField] private float shotsPerSecond = 4f;
        [SerializeField] private LayerMask hitMask = ~0;

        private float nextShotTime;

        private void Update()
        {
            if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
            {
                nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
                Fire();
            }
        }

        private void Fire()
        {
            Camera playerCamera = Camera.main;
            if (playerCamera == null)
                return;

            Ray shot = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(shot, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                if (enemy != null)
                    enemy.TakeDamage(damage);
            }
        }
    }
}
