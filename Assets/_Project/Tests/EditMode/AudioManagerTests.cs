using FiveDaysOfHaze.Audio;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class AudioManagerTests
    {
        private GameObject _host;
        private AudioProfile _profile;
        private AudioClip _musicClip;
        private AudioClip _highSuspicionClip;
        private AudioManager _manager;
        private AudioSource _musicSource;
        private AudioSource _highSuspicionSource;

        [SetUp]
        public void SetUp()
        {
            _host = new GameObject("AudioManagerTests");
            _profile = ScriptableObject.CreateInstance<AudioProfile>();
            _musicClip = AudioClip.Create("Music", 1, 1, 44100, false);
            _highSuspicionClip = AudioClip.Create("HighSuspicionMusic", 1, 1, 44100, false);
            _profile.Configure(
                _musicClip,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                _highSuspicionClip);

            _manager = _host.AddComponent<AudioManager>();
            _manager.Initialize(_profile);
            _musicSource = _host.transform.Find("Music").GetComponent<AudioSource>();
            _highSuspicionSource = _host.transform.Find("HighSuspicionMusic").GetComponent<AudioSource>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_host);
            Object.DestroyImmediate(_profile);
            Object.DestroyImmediate(_musicClip);
            Object.DestroyImmediate(_highSuspicionClip);
        }

        [Test]
        public void SuspicionCrossfadesFromQuietOfficeToOminousMusic()
        {
            _manager.SetSuspicion(39f);
            Assert.AreEqual(0f, _musicSource.volume, 0.001f);
            Assert.AreEqual(0f, _highSuspicionSource.volume, 0.001f);

            _manager.SetSuspicion(40f);
            Assert.Greater(_musicSource.volume, 0f);
            Assert.AreEqual(0f, _highSuspicionSource.volume, 0.001f);

            _manager.SetSuspicion(69f);
            Assert.AreEqual(0f, _highSuspicionSource.volume, 0.001f);

            _manager.SetSuspicion(70f);
            Assert.Greater(_highSuspicionSource.volume, 0f);

            _manager.SetSuspicion(100f);
            Assert.AreEqual(_profile.HighSuspicionMusicVolume * 0.8f, _highSuspicionSource.volume, 0.001f);
        }
    }
}
