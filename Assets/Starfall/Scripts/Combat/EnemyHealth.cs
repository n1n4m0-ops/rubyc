using UnityEngine;
using Starfall.Mission;

namespace Starfall.Combat
{
    public enum EnemyClass { Melee, Ranger, Heavy }

    public sealed class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private MissionDirector mission;
        [SerializeField] private EnemyClass enemyClass = EnemyClass.Melee;
        [SerializeField] private int xpReward = 40;
        [SerializeField] private float armor;
        private float currentHealth;
        private bool defeated;

        public enum DamageSource { Projectile, Melee }
        public void SetMission(MissionDirector director) => mission = director;
        public void Configure(EnemyClass type, float health, float armorValue, int reward)
        {
            enemyClass = type; maxHealth = health; armor = armorValue; xpReward = reward; currentHealth = maxHealth;
        }
        private void Awake() { if (currentHealth <= 0f) currentHealth = maxHealth; }

        public void TakeDamage(float amount, DamageSource source)
        {
            if (defeated) return;
            float multiplier = Mathf.Clamp01(1f - armor / 100f);
            if (source == DamageSource.Melee && enemyClass == EnemyClass.Heavy) multiplier *= 0.75f;
            currentHealth -= amount * multiplier;
            if (currentHealth <= 0f)
            {
                defeated = true;
                if (mission != null) mission.EnemyDefeated();
                Player.PlayerProgression progression = FindAnyObjectByType<Player.PlayerProgression>();
                if (progression != null) progression.AddXP(xpReward);
                Destroy(gameObject);
            }
        }
    }
}
