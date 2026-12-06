using UnityEngine;
using Starfall.Player;

namespace Starfall.Combat
{
    public sealed class EnemyAI : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float moveSpeed = 2.8f;
        [SerializeField] private float attackRange = 1.8f;
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackCooldown = 1.2f;

        private PlayerHealth playerHealth;
        private float nextAttackTime;

        public void SetTarget(Transform player)
        {
            target = player;
            playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
        }

        private void Update()
        {
            if (target == null || (playerHealth != null && playerHealth.IsDead))
                return;

            Vector3 offset = target.position - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;

            if (distance > attackRange)
            {
                Vector3 direction = offset.normalized;
                transform.position += direction * moveSpeed * Time.deltaTime;
                if (direction.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 8f * Time.deltaTime);
            }
            else if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                if (playerHealth != null)
                    playerHealth.TakeDamage(attackDamage);
            }
        }
    }
}
