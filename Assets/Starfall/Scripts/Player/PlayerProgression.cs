using UnityEngine;
using Starfall.Combat;

namespace Starfall.Player
{
    public sealed class PlayerProgression : MonoBehaviour
    {
        [SerializeField] private int level = 1;
        [SerializeField] private int xp;
        [SerializeField] private int skillPoints;
        [SerializeField] private int damageBonus;
        [SerializeField] private int mobilityBonus;
        [SerializeField] private int vitalityBonus;

        public int Level => level;
        public int XP => xp;
        public int SkillPoints => skillPoints;
        public int DamageBonus => damageBonus;
        public int MobilityBonus => mobilityBonus;
        public int VitalityBonus => vitalityBonus;

        public void AddXP(int amount)
        {
            xp += Mathf.Max(0, amount);
            int required = XPRequired(level);
            while (xp >= required)
            {
                xp -= required;
                level++;
                skillPoints++;
                required = XPRequired(level);
                Debug.Log($"Level {level} erreicht. Ein Skillpunkt verfügbar.");
            }
        }

        public static int XPRequired(int currentLevel) => 100 + (currentLevel - 1) * 50;

        public bool Upgrade(string skill)
        {
            if (skillPoints <= 0) return false;
            switch (skill)
            {
                case "damage": damageBonus += 10; break;
                case "mobility": mobilityBonus += 1; break;
                case "vitality": vitalityBonus += 10; break;
                default: return false;
            }
            skillPoints--;
            return true;
        }

        public void ConfigureHUD(Mission.MissionUI hud)
        {
            if (hud != null) hud.SetProgression(level, xp, XPRequired(level), skillPoints);
        }
    }
}
