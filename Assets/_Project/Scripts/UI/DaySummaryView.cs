using UnityEngine;
using UnityEngine.UI;
using FiveDaysOfHaze.Player;

namespace FiveDaysOfHaze.UI
{
    public sealed class DaySummaryView : MonoBehaviour
    {
        private GameObject root;
        private Text title;
        private Text body;

        public static DaySummaryView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("DaySummaryView").AddComponent<DaySummaryView>();
            host.transform.SetParent(parent, false);
            host.root = OverlayFactory.Create(
                host.transform,
                "DaySummaryCanvas",
                new Color(0.840f, 0.700f, 0.420f, 1f),
                "RINGKASAN HARI 1",
                skin,
                out host.title,
                out host.body,
                out var action,
                out var actionLabel);
            actionLabel.text = "Tutup Ringkasan";
            action.onClick.AddListener(host.Hide);
            return host;
        }

        public void Show(string heading, string text)
        {
            if (title != null)
            {
                title.text = heading;
            }

            if (body != null)
            {
                body.text = text ?? string.Empty;
            }

            if (root != null)
            {
                root.SetActive(true);
            }

            FindPlayer()?.SetModalOverlay(true);
        }

        public void Hide()
        {
            if (root != null)
            {
                root.SetActive(false);
            }

            FindPlayer()?.SetModalOverlay(false);
        }

        private static FirstPersonController FindPlayer()
        {
            return Object.FindFirstObjectByType<FirstPersonController>();
        }
    }
}
