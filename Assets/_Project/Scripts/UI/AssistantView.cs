using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class AssistantView : MonoBehaviour
    {
        private static readonly Color AccentColor = new Color(0.300f, 0.620f, 0.560f, 1f);
        private static readonly Color PanelColor = new Color(0.055f, 0.072f, 0.095f, 1f);
        private static readonly Color TextColor = new Color(0.973f, 0.945f, 0.867f, 1f);
        private static readonly Color BodyColor = new Color(0.945f, 0.918f, 0.836f, 1f);
        private static readonly Color MutedColor = new Color(0.718f, 0.694f, 0.612f, 1f);
        private static readonly Color NameText = new Color(1f, 0.957f, 0.875f, 1f);
        private static readonly Color ShadeColor = new Color(0.008f, 0.012f, 0.010f, 0.55f);
        private static readonly Color DividerColor = new Color(0.945f, 0.929f, 0.867f, 0.16f);
        private static readonly Color PaperHover = new Color(1f, 0.972f, 0.855f, 1f);
        private static readonly Color PaperPressed = new Color(0.824f, 0.733f, 0.518f, 1f);

        private GameObject _root;
        private Text _name;
        private Text _role;
        private Text _body;
        private Button _close;
        private RawImage _portrait;
        private Text _portraitFallback;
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

        public void Show(string assistantName, string role, string body, Texture portrait)
        {
            if (_root == null)
            {
                return;
            }

            _name.text = string.IsNullOrEmpty(assistantName) ? "BU RATNA" : assistantName.ToUpperInvariant();
            _role.text = string.IsNullOrEmpty(role) ? "ASISTEN PIMPINAN" : role.ToUpperInvariant();
            _body.text = body ?? string.Empty;
            SetPortrait(portrait);
            _openedFrame = Time.frameCount;
            _root.SetActive(true);
        }

        public void SetPortrait(Texture portrait)
        {
            if (_portrait != null)
            {
                _portrait.texture = portrait;
                _portrait.enabled = portrait != null;
            }

            if (_portraitFallback != null)
            {
                _portraitFallback.gameObject.SetActive(portrait == null);
            }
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
            var serif = OverlayFactory.ResolveFont(skin.noirSerif != null ? skin.noirSerif : skin.sans);
            var serifBold = OverlayFactory.ResolveFont(skin.noirSerifBold != null ? skin.noirSerifBold : skin.sansBold);
            var mono = OverlayFactory.ResolveFont(skin.noirMono != null ? skin.noirMono : skin.sans);
            var monoBold = OverlayFactory.ResolveFont(skin.noirMonoBold != null ? skin.noirMonoBold : skin.sansBold);
            var panelSprite = skin.noirPanel != null ? skin.noirPanel : skin.panel;
            var nameplateSprite = skin.noirNameplate != null ? skin.noirNameplate : skin.button;
            var buttonSprite = skin.noirButton != null ? skin.noirButton : skin.button;

            _root = new GameObject("AssistantCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 210;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var shade = OverlayFactory.NewImage(_root.transform, "BottomShade", ShadeColor, null);
            shade.raycastTarget = false;
            Place(shade.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 620f));

            var panel = OverlayFactory.NewImage(_root.transform, "Panel", panelSprite != null ? Color.white : PanelColor, panelSprite);
            panel.pixelsPerUnitMultiplier = panelSprite != null ? 1.75f : 1f;
            Place(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(1480f, 440f));

            if (skin.panelOutline != null)
            {
                var border = OverlayFactory.NewImage(panel.transform, "Border", DividerColor, skin.panelOutline);
                border.raycastTarget = false;
                OverlayFactory.Stretch(border.rectTransform);
            }

            var bar = OverlayFactory.NewImage(panel.transform, "Accent", AccentColor, skin.bar);
            bar.raycastTarget = false;
            Place(bar.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 6f));

            BuildPortrait(panel.transform, serifBold);

            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", nameplateSprite != null ? Color.white : new Color(0.110f, 0.145f, 0.195f, 1f), nameplateSprite);
            namePlate.pixelsPerUnitMultiplier = nameplateSprite != null ? 1.4f : 1f;
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(340f, -4f), new Vector2(380f, 51f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 24, FontStyle.Bold, TextAnchor.MiddleLeft, serifBold, NameText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-44f, -10f));

            _role = AddText(panel.transform, "Role", string.Empty, 14, FontStyle.Normal, TextAnchor.MiddleLeft, mono, MutedColor, 364f, -62f, 620f, 20f);
            _role.raycastTarget = false;

            var divider = OverlayFactory.NewImage(panel.transform, "Divider", DividerColor, null);
            divider.raycastTarget = false;
            Place(divider.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(160f, -96f), new Vector2(-408f, 1f));

            _body = AddStretchText(panel.transform, "Body", string.Empty, 19, FontStyle.Normal, TextAnchor.UpperLeft, serif, BodyColor, 364f, 112f, 44f, 286f);
            _body.lineSpacing = 1.12f;
            _body.raycastTarget = false;

            var hint = AddText(panel.transform, "Hint", "E / ESC UNTUK MENUTUP", 12, FontStyle.Bold, TextAnchor.MiddleLeft, monoBold, MutedColor, 364f, -382f, 420f, 18f);
            hint.raycastTarget = false;

            CreateActionButton(panel.transform, "Close", "TUTUP", buttonSprite, monoBold, () => CloseRequested?.Invoke());
            _root.SetActive(false);
        }

        private void BuildPortrait(Transform panel, Font serifBold)
        {
            var portraitHost = new GameObject("Portrait", typeof(RectTransform), typeof(RawImage));
            portraitHost.transform.SetParent(panel, false);
            _portrait = portraitHost.GetComponent<RawImage>();
            _portrait.color = Color.white;
            _portrait.raycastTarget = false;
            _portrait.enabled = false;
            Place(_portrait.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(24f, 24f), new Vector2(300f, 390f));

            _portraitFallback = OverlayFactory.NewText(panel, "Initials", "BR", 64, FontStyle.Bold, TextAnchor.MiddleCenter, serifBold, new Color(0.945f, 0.929f, 0.867f, 0.18f));
            _portraitFallback.raycastTarget = false;
            Place(_portraitFallback.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(24f, 24f), new Vector2(300f, 390f));

            var portraitRule = OverlayFactory.NewImage(panel, "PortraitRule", AccentColor, null);
            portraitRule.raycastTarget = false;
            Place(portraitRule.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(24f, 15f), new Vector2(300f, 3f));
        }

        private void CreateActionButton(Transform parent, string name, string labelText, Sprite sprite, Font font, Action onClick)
        {
            var background = OverlayFactory.NewImage(parent, name, sprite != null ? Color.white : AccentColor, sprite);
            background.pixelsPerUnitMultiplier = sprite != null ? 1.4f : 1f;
            Place(background.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-36f, 28f), new Vector2(196f, 48f));

            _close = background.gameObject.AddComponent<Button>();
            _close.targetGraphic = background;
            var colors = _close.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            _close.colors = colors;
            _close.onClick.AddListener(() => onClick?.Invoke());

            var labelColor = sprite != null ? new Color(0.060f, 0.080f, 0.110f, 1f) : Color.white;
            var label = OverlayFactory.NewText(background.transform, "Label", labelText, 18, FontStyle.Bold, TextAnchor.MiddleCenter, font, labelColor);
            label.raycastTarget = false;
            OverlayFactory.Stretch(label.rectTransform);
        }

        private static Text AddText(
            Transform parent,
            string name,
            string content,
            int fontSize,
            FontStyle style,
            TextAnchor anchor,
            Font font,
            Color color,
            float x,
            float y,
            float width,
            float height)
        {
            var text = OverlayFactory.NewText(parent, name, content, fontSize, style, anchor, font, color);
            Place(text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y), new Vector2(width, height));
            return text;
        }

        private static Text AddStretchText(
            Transform parent,
            string name,
            string content,
            int fontSize,
            FontStyle style,
            TextAnchor anchor,
            Font font,
            Color color,
            float left,
            float top,
            float right,
            float height)
        {
            var text = OverlayFactory.NewText(parent, name, content, fontSize, style, anchor, font, color);
            Place(
                text.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2((left - right) * 0.5f, -top),
                new Vector2(-(left + right), height));
            return text;
        }

        private static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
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
