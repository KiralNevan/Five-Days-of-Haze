using UnityEngine;

namespace FiveDaysOfHaze.Audio
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Audio Profile", fileName = "OfficeAudioProfile")]
    public sealed class AudioProfile : ScriptableObject
    {
        [SerializeField] private AudioClip music;
        [SerializeField] private AudioClip officeAmbience;
        [SerializeField] private AudioClip smokeAmbience;
        [SerializeField] private AudioClip clockTick;
        [SerializeField] private AudioClip phoneRing;
        [SerializeField] private AudioClip stamp;
        [SerializeField] private AudioClip cameraFlash;
        [SerializeField] private AudioClip doorBreach;
        [SerializeField] private AudioClip pressCrowd;
        [SerializeField] private AudioClip siren;
        [SerializeField] private AudioClip highSuspicionMusic;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.24f;
        [SerializeField, Range(0f, 1f)] private float highSuspicionMusicVolume = 0.16f;
        [SerializeField, Range(0f, 1f)] private float officeVolume = 0.18f;
        [SerializeField, Range(0f, 1f)] private float smokeVolume = 0.25f;
        [SerializeField, Range(0f, 1f)] private float clockTickVolume = 0.06f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;

        public AudioClip Music => music;
        public AudioClip OfficeAmbience => officeAmbience;
        public AudioClip SmokeAmbience => smokeAmbience;
        public AudioClip ClockTick => clockTick;
        public AudioClip PhoneRing => phoneRing;
        public AudioClip Stamp => stamp;
        public AudioClip CameraFlash => cameraFlash;
        public AudioClip DoorBreach => doorBreach;
        public AudioClip PressCrowd => pressCrowd;
        public AudioClip Siren => siren;
        public AudioClip HighSuspicionMusic => highSuspicionMusic;
        public float MusicVolume => musicVolume;
        public float HighSuspicionMusicVolume => highSuspicionMusicVolume;
        public float OfficeVolume => officeVolume;
        public float SmokeVolume => smokeVolume;
        public float ClockTickVolume => clockTickVolume;
        public float SfxVolume => sfxVolume;

        public void Configure(
            AudioClip musicTrack,
            AudioClip officeTrack,
            AudioClip smokeTrack,
            AudioClip phoneClip,
            AudioClip stampClip,
            AudioClip cameraClip,
            AudioClip doorClip,
            AudioClip crowdClip,
            AudioClip sirenClip,
            AudioClip clockTickClip = null,
            AudioClip highSuspicionMusicClip = null,
            float highSuspicionMusicLevel = 0.16f)
        {
            music = musicTrack;
            officeAmbience = officeTrack;
            smokeAmbience = smokeTrack;
            if (clockTickClip != null)
            {
                clockTick = clockTickClip;
            }
            phoneRing = phoneClip;
            stamp = stampClip;
            cameraFlash = cameraClip;
            doorBreach = doorClip;
            pressCrowd = crowdClip;
            siren = sirenClip;
            if (highSuspicionMusicClip != null)
            {
                highSuspicionMusic = highSuspicionMusicClip;
            }
            highSuspicionMusicVolume = Mathf.Clamp01(highSuspicionMusicLevel);
        }
    }
}
