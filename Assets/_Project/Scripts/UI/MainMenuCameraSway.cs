using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class MainMenuCameraSway : MonoBehaviour
    {
        [SerializeField] private float yawAmplitude = 1.6f;
        [SerializeField] private float pitchAmplitude = 0.5f;
        [SerializeField] private float speed = 0.22f;

        private Quaternion _baseRotation;

        private void Start()
        {
            _baseRotation = transform.localRotation;
        }

        private void Update()
        {
            float t = Time.unscaledTime * speed;
            float yaw = Mathf.Sin(t) * yawAmplitude;
            float pitch = Mathf.Cos(t * 0.7f) * pitchAmplitude;
            transform.localRotation = _baseRotation * Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}
