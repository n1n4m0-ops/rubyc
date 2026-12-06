using UnityEngine;

namespace Starfall.Mission
{
    public sealed class SkillMenuController : MonoBehaviour
    {
        [SerializeField] private Player.PlayerProgression progression;

        public void SetProgression(Player.PlayerProgression playerProgression) => progression = playerProgression;
        public void UpgradeDamage() { if (progression != null) progression.Upgrade("damage"); }
        public void UpgradeMobility() { if (progression != null) progression.Upgrade("mobility"); }
        public void UpgradeVitality() { if (progression != null) progression.Upgrade("vitality"); }
    }
}
