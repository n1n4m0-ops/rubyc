using UnityEngine;
using Starfall.Combat;
using Starfall.Player;

namespace Starfall.Mission
{
    public sealed class MissionDirector : MonoBehaviour
    {
        [SerializeField] private MissionUI hud;
        private int remainingEnemies;
        private bool finished;

        public MissionUI Hud => hud;

        public void Configure(MissionUI missionHud, PlayerHealth player)
        {
            hud = missionHud;
            if (player != null)
                player.SetMission(this);
        }

        private void Start()
        {
            remainingEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Length;
            if (hud != null)
            {
                hud.SetObjective(remainingEnemies);
                hud.SetStatus("Sichere die Arena");
            }
        }

        public void EnemyDefeated()
        {
            if (finished)
                return;

            remainingEnemies = Mathf.Max(0, remainingEnemies - 1);
            if (hud != null)
                hud.SetObjective(remainingEnemies);

            if (remainingEnemies == 0)
            {
                finished = true;
                if (hud != null)
                    hud.SetStatus("MISSION ERFÜLLT");
            }
        }

        public void FailMission()
        {
            if (finished)
                return;

            finished = true;
            if (hud != null)
                hud.SetStatus("MISSION GESCHEITERT");
        }
    }
}
