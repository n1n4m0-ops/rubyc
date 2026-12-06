using UnityEngine;

namespace Starfall.Mission
{
    public sealed class RelayObjective : MonoBehaviour
    {
        [SerializeField] private float interactRange = 2.5f;
        [SerializeField] private MissionDirector mission;
        private bool activated;
        private Renderer relayRenderer;

        public void Configure(MissionDirector director) => mission = director;
        private void Awake() => relayRenderer = GetComponent<Renderer>();
        private void Update()
        {
            if (activated) return;
            Player.PlayerHealth player = FindFirstObjectByType<Player.PlayerHealth>();
            if (player == null) return;
            if (Vector3.Distance(player.transform.position, transform.position) <= interactRange && Input.GetKeyDown(KeyCode.E))
            {
                activated = true;
                if (mission != null) mission.ActivateRelay();
                if (relayRenderer != null) relayRenderer.material.color = new Color(0.2f, 1f, 0.55f);
            }
        }
    }
}
