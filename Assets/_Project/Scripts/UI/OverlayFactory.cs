using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    internal static class OverlayFactory
    {
        private static readonly Color WindowColor = new Color(0.067f, 0.086f, 0.114f, 0.985f);
        private static readonly Color BorderColor = new Color(0.760f, 0.630f, 0.380f, 0.34f);
        private static readonly Color TextColor = new Color(0.945f, 0.930f, 0.895f, 1f);
        private static readonly Color BodyColor = new Color(0.820f, 0.840f, 0.875f, 1f);
        private static readonly Color DimColor = new Color(0.015f, 0.020f, 0.030f, 0.90f);
        private static readonly Color DarkInk = new Color(0.060f, 0.080f, 0.110f, 1f);

        private static Font fallbackFont;

        private static Font FallbackFont
        {
            get
            {
                if (fallbackFont == null)
                {
                    fallbackFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }

                return fallbackFont;
            }
        }

        public static GameObject Create(
            Transform parent,
            string name,
            Color accent,
            string heading,
            OverlaySkin skin,
            out Text title,
            out Text body,
            out Button action,
            out Text actionLabel)
        {
            skin ??= new OverlaySkin();

            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(parent, false);

            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var dim = NewImage(root.transform, "Dim", DimColor, null);
            Stretch(dim.rectTransform);

            var window = NewImage(root.transform, "Window", WindowColor, skin.panel);
            Center(window.rectTransform, new Vector2(1000f, 640f));

            if (skin.panelOutline != null)
            {
                var border = NewImage(window.transform, "Border", BorderColor, skin.panelOutline);
                border.raycastTarget = false;
                Stretch(border.rectTransform);
            }

            var bar = NewImage(window.transform, "Accent", accent, skin.bar);
            bar.raycastTarget = false;
            var barRect = bar.rectTransform;
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = new Vector2(1f, 1f);
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.anchoredPosition = Vector2.zero;
            barRect.sizeDelta = new Vector2(0f, 8f);

            title = NewText(window.transform, "Title", heading, 30, FontStyle.Bold, TextAnchor.MiddleLeft, ResolveFont(skin.sansBold), TextColor);
            var titleRect = title.rectTransform;
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -40f);
            titleRect.sizeDelta = new Vector2(900f, 62f);

            body = NewText(window.transform, "Body", string.Empty, 18, FontStyle.Normal, TextAnchor.UpperLeft, ResolveFont(skin.sans), BodyColor);
            var bodyRect = body.rectTransform;
            bodyRect.anchorMin = new Vector2(0.5f, 1f);
            bodyRect.anchorMax = new Vector2(0.5f, 1f);
            bodyRect.pivot = new Vector2(0.5f, 1f);
            bodyRect.anchoredPosition = new Vector2(0f, -118f);
            bodyRect.sizeDelta = new Vector2(900f, 410f);
            body.lineSpacing = 1.15f;

            action = NewButton(window.transform, "Action", accent, ResolveFont(skin.sansBold), skin.button, out actionLabel);
            var buttonRect = action.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0f);
            buttonRect.anchorMax = new Vector2(0.5f, 0f);
            buttonRect.pivot = new Vector2(0.5f, 0f);
            buttonRect.anchoredPosition = new Vector2(0f, 40f);
            buttonRect.sizeDelta = new Vector2(280f, 56f);

            root.SetActive(false);
            return root;
        }

        internal static Font ResolveFont(Font preferred)
        {
            return preferred != null ? preferred : FallbackFont;
        }

        internal static Image NewImage(Transform parent, string name, Color color, Sprite sprite)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            if (sprite != null)
            {
                image.sprite = sprite;
                image.type = Image.Type.Sliced;
            }

            return image;
        }

        internal static Text NewText(
            Transform parent,
            string name,
            string content,
            int fontSize,
            FontStyle style,
            TextAnchor anchor,
            Font font,
            Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        internal static Button NewButton(
            Transform parent,
            string name,
            Color accent,
            Font font,
            Sprite sprite,
            out Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = accent;
            if (sprite != null)
            {
                image.sprite = sprite;
                image.type = Image.Type.Sliced;
            }

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            var labelColor = accent.grayscale > 0.60f ? DarkInk : Color.white;
            label = NewText(go.transform, "Label", "Lanjut", 19, FontStyle.Bold, TextAnchor.MiddleCenter, font, labelColor);
            Stretch(label.rectTransform);
            return button;
        }

        internal static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        internal static void Center(RectTransform rect, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }
    }
}
