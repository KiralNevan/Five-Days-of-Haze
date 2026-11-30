using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using FiveDaysOfHaze.Player;

namespace FiveDaysOfHaze.UI
{
    public sealed class DaySummaryView : MonoBehaviour
    {
        private GameObject root;
        private Text title;
        private Text body;
        private Text actionLabel;
        private int openedFrame;

        public event Action Closed;

        public bool IsVisible => root != null && root.activeSelf;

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
                out var buttonText);
            host.root.GetComponent<Canvas>().sortingOrder = 260;
            host.actionLabel = buttonText;
            host.actionLabel.text = "Tutup Ringkasan";
            action.onClick.AddListener(host.Hide);
            return host;
        }

        public void Show(string heading, string text, string buttonLabel = "Tutup Ringkasan")
        {
            if (title != null)
            {
                title.text = heading;
            }

            if (body != null)
            {
                body.text = text ?? string.Empty;
            }

            if (actionLabel != null && !string.IsNullOrEmpty(buttonLabel))
            {
                actionLabel.text = buttonLabel.Contains("[E]") ? buttonLabel : buttonLabel + "  [E]";
            }

            openedFrame = Time.frameCount;
            if (root != null)
            {
                root.SetActive(true);
            }

            FindPlayer()?.SetModalOverlay(true);
        }

        private void Update()
        {
            if (root == null || !root.activeSelf || Time.frameCount <= openedFrame)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.eKey.wasPressedThisFrame ||
                keyboard.enterKey.wasPressedThisFrame ||
                keyboard.numpadEnterKey.wasPressedThisFrame ||
                keyboard.spaceKey.wasPressedThisFrame)
            {
                Hide();
            }
        }

        public void Hide()
        {
            if (root != null)
            {
                root.SetActive(false);
            }

            FindPlayer()?.SetModalOverlay(false);
            Closed?.Invoke();
        }

        private static FirstPersonController FindPlayer()
        {
            return UnityEngine.Object.FindFirstObjectByType<FirstPersonController>();
        }
    }
}
