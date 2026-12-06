using UnityEngine;
using Starfall.Mission;

namespace Starfall.Combat
{
    public sealed class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private MissionDirector mission;

        private float currentHealth;
        private bool defeated;

        public void SetMission(MissionDirector director) => mission = director;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (defeated)
                return;

            currentHealth -= amount;
            if (currentHealth <= 0f)
            {
                defeated = true;
                if (mission != null)
                    mission.EnemyDefeated();
                Destroy(gameObject);
            }
        }
    }
}
