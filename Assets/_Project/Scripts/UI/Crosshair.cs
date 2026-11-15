using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class Crosshair : MonoBehaviour
    {
        [SerializeField] private GameObject documentCanvas;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private GameObject monitorCanvas;
        [SerializeField] private CanvasGroup group;

        private void Awake()
        {
            if (group == null)
            {
                group = GetComponent<CanvasGroup>();
            }
        }

        private void Update()
        {
            var overlayOpen = IsOpen(documentCanvas) || IsOpen(phoneCanvas) || IsOpen(monitorCanvas);
            if (group != null)
            {
                group.alpha = overlayOpen ? 0f : 1f;
            }
        }

        private static bool IsOpen(GameObject canvas)
        {
            return canvas != null && canvas.activeInHierarchy;
        }
    }
}
