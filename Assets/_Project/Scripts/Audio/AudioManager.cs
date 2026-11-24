using UnityEngine;

namespace FiveDaysOfHaze.Audio
{
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        private AudioProfile _profile;
        private AudioSource _musicSource;
        private AudioSource _officeSource;
        private AudioSource _smokeSource;
        private AudioSource _clockSource;
        private AudioSource _phoneSource;
        private AudioSource _sfxSource;
        private bool _phoneRinging;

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
            _officeSource = CreateSource("OfficeAmbience", true);
            _smokeSource = CreateSource("SmokeAmbience", true);
            _clockSource = CreateSource("ClockTick", true);
            _phoneSource = CreateSource("PhoneRing", true);
            _sfxSource = CreateSource("SFX", false);

            StartLoop(_musicSource, _profile.Music, _profile.MusicVolume);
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

            var intensity = Mathf.Clamp01(severity);
            if (_smokeSource != null)
            {
                _smokeSource.volume = _profile.SmokeVolume * Mathf.Lerp(0.35f, 1f, intensity);
            }

            if (_musicSource != null)
            {
                _musicSource.volume = _profile.MusicVolume * Mathf.Lerp(0.8f, 1f, intensity);
            }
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
