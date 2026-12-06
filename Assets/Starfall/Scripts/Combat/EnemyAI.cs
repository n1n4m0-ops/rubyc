using UnityEngine;
using Starfall.Player;

namespace Starfall.Combat
{
    public sealed class EnemyAI : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private EnemyClass enemyClass = EnemyClass.Melee;
        [SerializeField] private float moveSpeed = 2.8f;
        [SerializeField] private float attackRange = 14f;
        [SerializeField] private float preferredRange = 8f;
        [SerializeField] private float attackDamage = 8f;
        [SerializeField] private float attackCooldown = 1.6f;
        [SerializeField, Range(30f, 180f)] private float fieldOfView = 110f;
        [SerializeField] private LayerMask sightMask = ~0;

        private PlayerHealth playerHealth;
        private float nextAttackTime;

        public void Configure(EnemyClass enemyClass)
        {
            this.enemyClass = enemyClass;
            switch (enemyClass)
            {
                case EnemyClass.Melee:
                    moveSpeed = 4.2f; attackRange = 2.1f; preferredRange = 1.4f; attackDamage = 14f; attackCooldown = 0.9f; break;
                case EnemyClass.Ranger:
                    moveSpeed = 2.5f; attackRange = 18f; preferredRange = 9f; attackDamage = 8f; attackCooldown = 1.5f; break;
                case EnemyClass.Heavy:
                    moveSpeed = 1.7f; attackRange = 12f; preferredRange = 6f; attackDamage = 18f; attackCooldown = 2.2f; transform.localScale *= 1.25f; break;
            }
        }

        public void SetTarget(Transform player)
        {
            target = player;
            playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
        }

        private void Update()
        {
            if (target == null || (playerHealth != null && playerHealth.IsDead)) return;
            Vector3 offset = target.position - transform.position;
            float distance = offset.magnitude;
            Vector3 flat = offset; flat.y = 0f;
            if (flat.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 7f * Time.deltaTime);

            bool visible = HasLineOfSight(offset, distance);
            if (!visible || distance > preferredRange + (enemyClass == EnemyClass.Melee ? 1f : 3f))
            {
                transform.position += flat.normalized * moveSpeed * Time.deltaTime;
                return;
            }
            if (distance < preferredRange - 2f)
            {
                transform.position -= flat.normalized * moveSpeed * 0.65f * Time.deltaTime;
                return;
            }
            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                if (playerHealth != null) playerHealth.TakeDamage(attackDamage);
            }
        }

        private bool HasLineOfSight(Vector3 offset, float distance)
        {
            if (distance > attackRange) return false;
            Vector3 direction = offset.normalized;
            if (Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f) return false;
            Vector3 origin = transform.position + Vector3.up * 1.25f;
            Vector3 targetPoint = target.position + Vector3.up;
            Vector3 ray = targetPoint - origin;
            if (!Physics.Raycast(origin, ray.normalized, out RaycastHit hit, distance, sightMask, QueryTriggerInteraction.Ignore)) return true;
            return hit.transform == target || hit.transform.IsChildOf(target);
        }
    }
}
