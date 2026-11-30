using FiveDaysOfHaze.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Scene Tujuan")]
        [SerializeField] private string officeSceneName = "Office";

        [Header("Tombol Utama")]
        [SerializeField] private Button continueButton;

        [Header("Panel Popup")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject creditsPanel;

        [Header("Kontrol Pengaturan")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Text volumeValueText;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Toggle fullscreenToggle;

        private SaveSystem _saveSystem;

        private void Awake()
        {
            _saveSystem = new SaveSystem();
        }

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            GameSettingsStore.ApplyAll();
            RefreshContinueButton();
            SyncSettingsUi();
            ClosePanels();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ClosePanels();
            }
        }

        public void StartNewGame()
        {
            _saveSystem?.Delete();
            Time.timeScale = 1f;
            SceneManager.LoadScene(officeSceneName);
        }

        public void ContinueGame()
        {
            if (_saveSystem == null || !_saveSystem.Exists)
            {
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(officeSceneName);
        }

        public void OpenSettings()
        {
            SyncSettingsUi();
            if (creditsPanel != null)
            {
                creditsPanel.SetActive(false);
            }

            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        public void OpenCredits()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }

            if (creditsPanel != null)
            {
                creditsPanel.SetActive(true);
            }
        }

        public void ClosePanels()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }

            if (creditsPanel != null)
            {
                creditsPanel.SetActive(false);
            }
        }

        public void OnVolumeChanged(float value)
        {
            GameSettingsStore.MasterVolume = value;
            if (volumeValueText != null)
            {
                volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
            }
        }

        public void OnSensitivityChanged(float value)
        {
            GameSettingsStore.MouseSensitivity = value;
            if (sensitivityValueText != null)
            {
                sensitivityValueText.text = value.ToString("0.00");
            }
        }

        public void OnFullscreenChanged(bool isFullscreen)
        {
            GameSettingsStore.Fullscreen = isFullscreen;
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void RefreshContinueButton()
        {
            if (continueButton == null)
            {
                return;
            }

            bool hasSave = _saveSystem != null && _saveSystem.Exists;
            continueButton.interactable = hasSave;
            var hover = continueButton.GetComponent<MainMenuButtonHover>();
            hover?.ApplyVisual();
        }

        private void SyncSettingsUi()
        {
            float vol = GameSettingsStore.MasterVolume;
            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(vol);
            }

            if (volumeValueText != null)
            {
                volumeValueText.text = Mathf.RoundToInt(vol * 100f) + "%";
            }

            float sens = GameSettingsStore.MouseSensitivity;
            if (sensitivitySlider != null)
            {
                sensitivitySlider.SetValueWithoutNotify(sens);
            }

            if (sensitivityValueText != null)
            {
                sensitivityValueText.text = sens.ToString("0.00");
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.SetIsOnWithoutNotify(GameSettingsStore.Fullscreen);
            }
        }
    }
}
