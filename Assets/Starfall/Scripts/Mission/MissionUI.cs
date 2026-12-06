using UnityEngine;

namespace Starfall.Mission
{
    public sealed class MissionUI : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Text objectiveText;
        [SerializeField] private UnityEngine.UI.Text healthText;
        [SerializeField] private UnityEngine.UI.Text statusText;
        [SerializeField] private UnityEngine.UI.Text crosshairText;
        [SerializeField] private UnityEngine.UI.Text weaponText;
        [SerializeField] private UnityEngine.UI.Text progressionText;

        public void Configure(UnityEngine.UI.Text objective, UnityEngine.UI.Text health, UnityEngine.UI.Text status, UnityEngine.UI.Text crosshair = null)
        {
            objectiveText = objective; healthText = health; statusText = status; crosshairText = crosshair;
        }
        public void SetWeaponText(UnityEngine.UI.Text weapon) => weaponText = weapon;
        public void SetProgressionText(UnityEngine.UI.Text progression) => progressionText = progression;
        public void SetObjective(int remaining) { if (objectiveText != null) objectiveText.text = remaining > 0 ? $"Gegner übrig: {remaining}" : "Arena gesichert"; }
        public void SetWave(int wave, int remaining) { if (objectiveText != null) objectiveText.text = $"Welle {wave} — Gegner übrig: {remaining}"; }
        public void SetHealth(float current, float maximum) { if (healthText != null) healthText.text = $"Integrität: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}"; }
        public void SetStatus(string message) { if (statusText != null) statusText.text = message; }
        public void SetExtraObjective(bool complete) { }
        public void SetAiming(bool aiming)
        {
            if (crosshairText != null) { crosshairText.fontSize = aiming ? 22 : 28; crosshairText.color = aiming ? new Color(0.45f, 1f, 0.85f) : Color.white; }
        }
        public void ShowHitMarker()
        {
            if (crosshairText == null) return;
            crosshairText.color = Color.red;
            CancelInvoke(nameof(ResetCrosshair)); Invoke(nameof(ResetCrosshair), 0.12f);
        }
        public void SetWeapon(string name, int magazine, int magazineSize, int reserve)
        {
            if (weaponText != null) weaponText.text = $"{name}\n{magazine}/{magazineSize}  |  Reserve: {reserve}";
        }
        public void SetProgression(int level, int xp, int required, int skillPoints)
        {
            if (progressionText != null) progressionText.text = $"Stufe {level}  |  XP {xp}/{required}  |  Skills {skillPoints}";
        }
        private void ResetCrosshair() { if (crosshairText != null) crosshairText.color = Color.white; }
    }
}
