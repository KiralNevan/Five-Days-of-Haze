using UnityEngine;

namespace FiveDaysOfHaze.Interaction
{
    public sealed class ChairSeatInteractable : MonoBehaviour
    {
        [SerializeField] private string seatLabel = "DUDUK";
        [SerializeField] private Vector3 seatPosition;
        [SerializeField] private Quaternion seatRotation = Quaternion.identity;
        [SerializeField] private float seatPitch;
        [SerializeField] private float seatEyeHeight = 1.48f;
        [SerializeField] private Vector3 exitPosition;
        [SerializeField] private bool isDeskSeat;

        private Collider solidCollider;
        private Collider aimCollider;

        public string SeatLabel => seatLabel;

        public Vector3 SeatPosition => seatPosition;

        public Quaternion SeatRotation => seatRotation;

        public float SeatPitch => seatPitch;

        public float SeatEyeHeight => seatEyeHeight;

        public Vector3 ExitPosition => exitPosition;

        public bool IsDeskSeat => isDeskSeat;

        public void Configure(
            string label,
            Vector3 worldSeatPosition,
            Quaternion worldSeatRotation,
            float initialPitch,
            float eyeHeight,
            Vector3 worldExitPosition,
            bool deskSeat,
            Collider solidCollision,
            Collider aimTrigger)
        {
            seatLabel = string.IsNullOrEmpty(label) ? "DUDUK" : label;
            seatPosition = worldSeatPosition;
            seatRotation = worldSeatRotation;
            seatPitch = initialPitch;
            seatEyeHeight = eyeHeight;
            exitPosition = worldExitPosition;
            isDeskSeat = deskSeat;
            solidCollider = solidCollision;
            aimCollider = aimTrigger;
        }

        public void SetOccupied(bool occupied)
        {
            if (solidCollider != null)
            {
                solidCollider.enabled = !occupied;
            }

            if (aimCollider != null)
            {
                aimCollider.enabled = true;
            }
        }
    }
}
