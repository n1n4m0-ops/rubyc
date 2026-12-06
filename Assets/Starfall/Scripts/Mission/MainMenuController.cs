using UnityEngine;

namespace Starfall.Mission
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject settingsPanel;

        private bool paused;

        public void ShowStartMenu(GameObject panel) { menuPanel = panel; Time.timeScale = 0f; }
        public void StartGame() { if (menuPanel != null) menuPanel.SetActive(false); Time.timeScale = 1f; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        public void TogglePause()
        {
            paused = !paused;
            if (pausePanel != null) pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = paused;
        }
        public void ShowSettings(bool show) { if (settingsPanel != null) settingsPanel.SetActive(show); }
        public void SetMasterVolume(float volume) { AudioListener.volume = Mathf.Clamp01(volume); }
        public void SetQuality(int qualityIndex) { QualitySettings.SetQualityLevel(Mathf.Clamp(qualityIndex, 0, QualitySettings.names.Length - 1), true); }
        public void QuitGame() { Application.Quit(); }
        private void Update() { if (Input.GetKeyDown(KeyCode.Escape) && pausePanel != null) TogglePause(); }
    }
}
