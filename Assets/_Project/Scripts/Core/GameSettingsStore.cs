using System;
using UnityEngine;

namespace FiveDaysOfHaze.Core
{
    public static class GameSettingsStore
    {
        private const string VolumeKey = "FDOH_MasterVolume";
        private const string SensitivityKey = "FDOH_MouseSensitivity";
        private const string FullscreenKey = "FDOH_Fullscreen";

        public const float DefaultVolume = 0.85f;
        public const float DefaultSensitivity = 0.12f;

        public static event Action OnSettingsChanged;

        public static float MasterVolume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, DefaultVolume));
            set
            {
                float clamped = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(VolumeKey, clamped);
                PlayerPrefs.Save();
                AudioListener.volume = clamped;
                OnSettingsChanged?.Invoke();
            }
        }

        public static float MouseSensitivity
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, DefaultSensitivity), 0.04f, 0.35f);
            set
            {
                float clamped = Mathf.Clamp(value, 0.04f, 0.35f);
                PlayerPrefs.SetFloat(SensitivityKey, clamped);
                PlayerPrefs.Save();
                OnSettingsChanged?.Invoke();
            }
        }

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
            set
            {
                PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Screen.fullScreen = value;
                OnSettingsChanged?.Invoke();
            }
        }

        public static void ApplyAll()
        {
            AudioListener.volume = MasterVolume;
            Screen.fullScreen = Fullscreen;
            OnSettingsChanged?.Invoke();
        }
    }
}
