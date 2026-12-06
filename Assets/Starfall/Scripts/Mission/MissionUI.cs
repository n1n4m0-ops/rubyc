using UnityEngine;
using UnityEngine.UI;

namespace Starfall.Mission
{
    public sealed class MissionUI : MonoBehaviour
    {
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text healthText;
        [SerializeField] private Text statusText;

        public void Configure(Text objective, Text health, Text status)
        {
            objectiveText = objective;
            healthText = health;
            statusText = status;
        }

        public void SetObjective(int remaining)
        {
            if (objectiveText != null)
                objectiveText.text = remaining > 0 ? $"Gegner übrig: {remaining}" : "Arena gesichert";
        }

        public void SetHealth(float current, float maximum)
        {
            if (healthText != null)
                healthText.text = $"Integrität: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}";
        }

        public void SetStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }
    }
}
