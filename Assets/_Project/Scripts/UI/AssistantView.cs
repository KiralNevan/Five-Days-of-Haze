using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class AssistantView : MonoBehaviour
    {
        private static readonly Color AccentColor = new Color(0.300f, 0.620f, 0.560f, 1f);

        private GameObject _root;
        private Text _title;
        private Text _body;
        private Button _close;
        private int _openedFrame;

        public event Action CloseRequested;

        public bool IsVisible => _root != null && _root.activeSelf;

        public static AssistantView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("AssistantView").AddComponent<AssistantView>();
            host.transform.SetParent(parent, false);
            host.Build(skin ?? new OverlaySkin());
            return host;
        }

        public void Show(string title, string body)
        {
            if (_root == null)
            {
                return;
            }

            _title.text = title;
            _body.text = body ?? string.Empty;
            _openedFrame = Time.frameCount;
            _root.SetActive(true);
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsVisible || Time.frameCount <= _openedFrame)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame))
            {
                CloseRequested?.Invoke();
            }
        }

        private void Build(OverlaySkin skin)
        {
            _root = OverlayFactory.Create(
                transform,
                "AssistantCanvas",
                AccentColor,
                "BU RATNA \u2022 ASISTEN",
                skin,
                out _title,
                out _body,
                out _close,
                out var actionLabel);

            _body.fontSize = 16;
            _body.lineSpacing = 1.06f;
            actionLabel.text = "TUTUP";
            _close.onClick.AddListener(() => CloseRequested?.Invoke());
            _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_close != null)
            {
                _close.onClick.RemoveAllListeners();
            }
        }
    }
}
