using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    /// <summary>
    /// Spins a fan blade or rotor mesh around a local mesh-space pivot and axis without positional drift.
    /// </summary>
    public sealed class PropSpinController : MonoBehaviour
    {
        [SerializeField] private Vector3 localPivot = Vector3.zero;
        [SerializeField] private Vector3 localAxis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 360f;

        private Vector3 initialLocalPosition;
        private Quaternion initialLocalRotation;
        private Vector3 initialLocalScale;
        private float currentAngle;

        public void Configure(Vector3 pivot, Vector3 axis, float speedDegreesPerSec)
        {
            localPivot = pivot;
            localAxis = axis.sqrMagnitude > 0.0001f ? axis.normalized : Vector3.up;
            degreesPerSecond = speedDegreesPerSec;
        }

        private void Awake()
        {
            initialLocalPosition = transform.localPosition;
            initialLocalRotation = transform.localRotation;
            initialLocalScale = transform.localScale;
            if (localAxis.sqrMagnitude < 0.0001f)
            {
                localAxis = Vector3.up;
            }
            else
            {
                localAxis.Normalize();
            }
        }

        private void Update()
        {
            currentAngle = Mathf.Repeat(currentAngle + degreesPerSecond * Time.deltaTime, 360f);
            Quaternion spin = Quaternion.AngleAxis(currentAngle, localAxis);
            Vector3 scaledPivot = Vector3.Scale(localPivot, initialLocalScale);
            transform.localRotation = initialLocalRotation * spin;
            transform.localPosition = initialLocalPosition + initialLocalRotation * (scaledPivot - spin * scaledPivot);
        }
    }
}
