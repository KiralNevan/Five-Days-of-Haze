using UnityEngine;

namespace FiveDaysOfHaze.Audio
{
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        private AudioProfile _profile;
        private AudioSource _musicSource;
        private AudioSource _highSuspicionMusicSource;
        private AudioSource _officeSource;
        private AudioSource _smokeSource;
        private AudioSource _clockSource;
        private AudioSource _phoneSource;
        private AudioSource _sfxSource;
        private bool _phoneRinging;
        private float _fireIntensity;
        private float _suspicion;

        public static AudioManager Attach(Transform parent, AudioProfile profile)
        {
            if (parent == null)
            {
                Debug.LogError("AudioManager requires a host Transform.");
                return null;
            }

            var manager = parent.GetComponent<AudioManager>();
            if (manager == null)
            {
                manager = parent.gameObject.AddComponent<AudioManager>();
            }

            manager.Initialize(profile);
            return manager;
        }

        public void Initialize(AudioProfile profile)
        {
            if (profile == null)
            {
                Debug.LogError("OfficeAudioProfile is missing; audio playback is unavailable.", this);
                return;
            }

            _profile = profile;
            _musicSource = CreateSource("Music", true);
            _highSuspicionMusicSource = CreateSource("HighSuspicionMusic", true);
            _officeSource = CreateSource("OfficeAmbience", true);
            _smokeSource = CreateSource("SmokeAmbience", true);
            _clockSource = CreateSource("ClockTick", true);
            _phoneSource = CreateSource("PhoneRing", true);
            _sfxSource = CreateSource("SFX", false);

            StartLoop(_musicSource, _profile.Music, 0f);
            StartLoop(_highSuspicionMusicSource, _profile.HighSuspicionMusic, 0f);
            StartLoop(_officeSource, _profile.OfficeAmbience, _profile.OfficeVolume);
            StartLoop(_smokeSource, _profile.SmokeAmbience, _profile.SmokeVolume);
            StartLoop(_clockSource, _profile.ClockTick, _profile.ClockTickVolume);
            _phoneSource.clip = _profile.PhoneRing;
            _phoneSource.volume = _profile.SfxVolume;
        }

        public void SetFireSeverity(float severity)
        {
            if (_profile == null)
            {
                return;
            }

            _fireIntensity = Mathf.Clamp01(severity);
            if (_smokeSource != null)
            {
                _smokeSource.volume = _profile.SmokeVolume * Mathf.Lerp(0.35f, 1f, _fireIntensity);
            }

            ApplyMusicMix();
        }

        public void SetSuspicion(float suspicion)
        {
            if (_profile == null)
            {
                return;
            }

            _suspicion = Mathf.Clamp(suspicion, 0f, 100f);
            ApplyMusicMix();
        }

        public void SetPhoneRinging(bool ringing)
        {
            if (_phoneSource == null || _profile.PhoneRing == null || ringing == _phoneRinging)
            {
                return;
            }

            _phoneRinging = ringing;
            if (ringing)
            {
                _phoneSource.Play();
            }
            else
            {
                _phoneSource.Stop();
            }
        }

        public void PlayStamp()
        {
            Play(_profile != null ? _profile.Stamp : null);
        }

        public void PlayCameraFlash()
        {
            Play(_profile != null ? _profile.CameraFlash : null);
        }

        public void PlayDoorBreach()
        {
            Play(_profile != null ? _profile.DoorBreach : null);
        }

        public void PlayPressCrowd()
        {
            Play(_profile != null ? _profile.PressCrowd : null);
        }

        public void PlaySiren()
        {
            Play(_profile != null ? _profile.Siren : null);
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            var sourceObject = new GameObject(sourceName);
            sourceObject.transform.SetParent(transform, false);
            var source = sourceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.dopplerLevel = 0f;
            return source;
        }

        private static void StartLoop(AudioSource source, AudioClip clip, float volume)
        {
            source.clip = clip;
            source.volume = volume;
            if (clip != null)
            {
                source.Play();
            }
        }

        private void ApplyMusicMix()
        {
            var fireMultiplier = Mathf.Lerp(0.8f, 1f, _fireIntensity);
            var middleIntensity = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(40f, 69f, _suspicion));
            var musicIntensity = _suspicion < 40f ? 0f : Mathf.Lerp(0.25f, 1f, middleIntensity);
            var highIntensity = _suspicion < 70f
                ? 0f
                : Mathf.Lerp(0.2f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(70f, 100f, _suspicion)));

            if (_musicSource != null)
            {
                _musicSource.volume = _profile.MusicVolume * musicIntensity * fireMultiplier;
            }

            if (_highSuspicionMusicSource != null)
            {
                _highSuspicionMusicSource.volume = _profile.HighSuspicionMusicVolume * highIntensity * fireMultiplier;
            }
        }

        private void Play(AudioClip clip)
        {
            if (_sfxSource == null || clip == null)
            {
                return;
            }

            _sfxSource.PlayOneShot(clip, _profile.SfxVolume);
        }
    }
}
