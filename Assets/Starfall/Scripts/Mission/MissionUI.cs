using UnityEngine;
using UnityEngine.UI;

namespace Starfall.Mission
{
    public sealed class MissionUI : MonoBehaviour
    {
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text healthText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text crosshairText;
        private Color normalCrosshairColor = Color.white;

        public void Configure(Text objective, Text health, Text status, Text crosshair = null)
        {
            objectiveText = objective;
            healthText = health;
            statusText = status;
            crosshairText = crosshair;
        }

        public void SetObjective(int remaining)
        {
            if (objectiveText != null) objectiveText.text = remaining > 0 ? $"Gegner übrig: {remaining}" : "Arena gesichert";
        }
        public void SetWave(int wave, int total)
        {
            if (objectiveText != null) objectiveText.text = $"Welle {wave}/{total} — Gegner übrig: {Mathf.Max(0, total)}";
        }
        public void SetHealth(float current, float maximum)
        {
            if (healthText != null) healthText.text = $"Integrität: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}";
        }
        public void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
        public void SetExtraObjective(bool complete)
        {
            if (statusText != null && !complete) statusText.text = "BONUS: Relais aktivieren (E)";
        }
        public void SetAiming(bool aiming)
        {
            if (crosshairText != null)
            {
                crosshairText.fontSize = aiming ? 22 : 28;
                crosshairText.color = aiming ? new Color(0.45f, 1f, 0.85f) : normalCrosshairColor;
            }
        }
        public void ShowHitMarker()
        {
            if (crosshairText == null) return;
            crosshairText.color = Color.red;
            CancelInvoke(nameof(ResetCrosshair));
            Invoke(nameof(ResetCrosshair), 0.12f);
        }
        private void ResetCrosshair() => normalCrosshairColor = Color.white;
    }
}
