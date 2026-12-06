using System.Collections;
using UnityEngine;
using Starfall.Combat;
using Starfall.Player;

namespace Starfall.Mission
{
    public sealed class MissionDirector : MonoBehaviour
    {
        [SerializeField] private MissionUI hud;
        [SerializeField] private PlayerHealth player;
        [SerializeField] private int totalWaves = 3;
        [SerializeField] private int enemiesPerWave = 3;
        private int remainingEnemies;
        private int currentWave = 1;
        private bool relayActivated;
        private bool finished;
        private Material enemyMaterial;

        public MissionUI Hud => hud;
        public void Configure(MissionUI missionHud, PlayerHealth playerHealth)
        {
            hud = missionHud;
            player = playerHealth;
            if (player != null) player.SetMission(this);
        }

        private void Start()
        {
            if (player == null) player = FindAnyObjectByType<PlayerHealth>();
            if (player != null) player.SetMission(this);
            remainingEnemies = FindObjectsByType<EnemyHealth>().Length;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader != null) enemyMaterial = new Material(shader) { color = new Color(0.9f, 0.22f, 0.18f) };
            UpdateObjective();
            if (hud != null) { hud.SetStatus("Sichere die Arena"); hud.SetExtraObjective(false); }
        }

        public void EnemyDefeated()
        {
            if (finished) return;
            remainingEnemies = Mathf.Max(0, remainingEnemies - 1);
            UpdateObjective();
            if (remainingEnemies == 0)
            {
                if (currentWave < totalWaves) StartCoroutine(SpawnNextWave());
                else TryComplete();
            }
        }

        private IEnumerator SpawnNextWave()
        {
            currentWave++;
            if (hud != null) hud.SetStatus($"WELLE {currentWave} — VERSTÄRKUNGEN");
            yield return new WaitForSeconds(2f);
            if (finished) yield break;
            remainingEnemies = enemiesPerWave + currentWave - 1;
            for (int i = 0; i < remainingEnemies; i++)
            {
                float angle = (360f / remainingEnemies) * i * Mathf.Deg2Rad;
                Vector3 position = new Vector3(Mathf.Cos(angle) * 11f, 1f, Mathf.Sin(angle) * 11f + 4f);
                GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                enemy.name = $"Sentinel W{currentWave}-{i + 1}";
                enemy.transform.position = position;
                if (enemyMaterial != null) enemy.GetComponent<Renderer>().sharedMaterial = enemyMaterial;
                enemy.AddComponent<EnemyHealth>().SetMission(this);
                EnemyVisualFactory visualFactory = GetComponent<EnemyVisualFactory>();
                if (visualFactory != null) visualFactory.Attach(enemy);
                enemy.AddComponent<EnemyAI>().SetTarget(player != null ? player.transform : null);
            }
            UpdateObjective();
            if (hud != null) hud.SetStatus("Sichere die Arena");
        }

        public void ActivateRelay()
        {
            if (relayActivated || finished) return;
            relayActivated = true;
            if (hud != null) hud.SetStatus("BONUSZIEL GESCHAFFT");
            TryComplete();
        }

        private void TryComplete()
        {
            if (currentWave >= totalWaves && remainingEnemies == 0 && relayActivated)
            {
                finished = true;
                if (hud != null) hud.SetStatus("MISSION ERFÜLLT");
            }
            else if (currentWave >= totalWaves && remainingEnemies == 0 && hud != null)
                hud.SetStatus("WELLEN ERLEDIGT — Relais aktivieren (E)");
        }

        private void UpdateObjective() { if (hud != null) hud.SetWave(currentWave, remainingEnemies); }
        public void FailMission() { if (finished) return; finished = true; if (hud != null) hud.SetStatus("MISSION GESCHEITERT"); }
        private void OnDestroy() { if (enemyMaterial != null) Destroy(enemyMaterial); }
    }
}
