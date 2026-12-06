using UnityEngine;
using Starfall.Mission;

namespace Starfall.Player
{
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private MissionDirector mission;

        private float currentHealth;
        public bool IsDead => currentHealth <= 0f;

        public void SetMission(MissionDirector director) => mission = director;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        private void Start()
        {
            UpdateHud();
        }

        public void TakeDamage(float amount)
        {
            if (IsDead)
                return;

            currentHealth = Mathf.Max(0f, currentHealth - amount);
            UpdateHud();
            if (IsDead && mission != null)
                mission.FailMission();
        }

        private void UpdateHud()
        {
            if (mission != null && mission.Hud != null)
                mission.Hud.SetHealth(currentHealth, maxHealth);
        }
    }
}
