using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class AssistantView : MonoBehaviour
    {
        private enum Mode
        {
            Hidden,
            Line,
            Topics
        }

        private static readonly Color AccentColor = new Color(0.300f, 0.620f, 0.560f, 1f);
        private static readonly Color PanelColor = new Color(0.055f, 0.072f, 0.095f, 1f);
        private static readonly Color TextColor = new Color(0.973f, 0.945f, 0.867f, 1f);
        private static readonly Color BodyColor = new Color(0.945f, 0.918f, 0.836f, 1f);
        private static readonly Color MutedColor = new Color(0.718f, 0.694f, 0.612f, 1f);
        private static readonly Color NameText = new Color(1f, 0.957f, 0.875f, 1f);
        private static readonly Color ShadeColor = new Color(0.008f, 0.012f, 0.010f, 0.55f);
        private static readonly Color DividerColor = new Color(0.945f, 0.929f, 0.867f, 0.16f);
        private static readonly Color ChoiceText = new Color(0.125f, 0.157f, 0.125f, 1f);
        private static readonly Color PaperHover = new Color(1f, 0.972f, 0.855f, 1f);
        private static readonly Color PaperPressed = new Color(0.824f, 0.733f, 0.518f, 1f);

        private const float BodyHeight = 286f;
        private const float TopicPromptHeight = 42f;
        private const float CharactersPerSecond = 48f;

        private GameObject _root;
        private Text _name;
        private Text _role;
        private Text _body;
        private Text _hint;
        private Button _action;
        private Text _actionLabel;
        private RawImage _portrait;
        private Text _portraitFallback;
        private RectTransform _topicRoot;
        private readonly List<GameObject> _topicButtons = new List<GameObject>();

        private Font _serif;
        private Font _serifBold;
        private Font _mono;
        private Font _monoBold;
        private Sprite _buttonSprite;
        private Mode _mode = Mode.Hidden;
        private string _fullText;
        private float _visibleCharacters;
        private bool _typing;
        private int _openedFrame;

        public event Action ContinueRequested;

        public event Action<int> TopicSelected;

        public event Action CloseRequested;

        public bool IsVisible => _root != null && _root.activeSelf;

        public static AssistantView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("AssistantView").AddComponent<AssistantView>();
            host.transform.SetParent(parent, false);
            host.Build(skin ?? new OverlaySkin());
            return host;
        }

        public void ShowLine(string speaker, string role, string text, Texture portrait, string initials)
        {
            if (_root == null)
            {
                return;
            }

            _mode = Mode.Line;
            _name.text = string.IsNullOrEmpty(speaker) ? "BU RATNA" : speaker.ToUpperInvariant();
            _role.text = string.IsNullOrEmpty(role) ? string.Empty : role.ToUpperInvariant();
            SetPortrait(portrait, initials);
            ClearTopicButtons();
            _topicRoot.gameObject.SetActive(false);
            _action.gameObject.SetActive(true);
            _actionLabel.text = "LANJUT";
            _hint.text = "E / KLIK UNTUK LANJUT   \u2022   ESC UNTUK KELUAR";
            SetBodyHeight(BodyHeight);
            _fullText = text ?? string.Empty;
            _visibleCharacters = 0f;
            _typing = _fullText.Length > 0;
            _body.text = _typing ? string.Empty : _fullText;
            _openedFrame = Time.frameCount;
            _root.SetActive(true);

            if (!_typing)
            {
                CompleteTyping();
            }
        }

        public void ShowTopics(string speaker, string role, string prompt, IReadOnlyList<string> topics, string initials)
        {
            if (_root == null)
            {
                return;
            }

            _mode = Mode.Topics;
            _name.text = string.IsNullOrEmpty(speaker) ? "ARYA" : speaker.ToUpperInvariant();
            _role.text = string.IsNullOrEmpty(role) ? string.Empty : role.ToUpperInvariant();
            SetPortrait(null, initials);
            _action.gameObject.SetActive(false);
            _typing = false;
            _fullText = string.Empty;
            SetBodyHeight(TopicPromptHeight);
            _body.text = prompt ?? string.Empty;
            _hint.text = "PILIH PERTANYAAN   \u2022   ESC UNTUK KELUAR";
            BuildTopicButtons(topics);
            _topicRoot.gameObject.SetActive(true);
            _openedFrame = Time.frameCount;
            _root.SetActive(true);
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }

            _mode = Mode.Hidden;
            _typing = false;
        }

        private void Update()
        {
            if (!IsVisible || Time.frameCount <= _openedFrame)
            {
                return;
            }

            var keyboard = Keyboard.current;
            var advance = keyboard != null &&
                          (keyboard.eKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame);
            var cancel = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;

            if (_mode == Mode.Line)
            {
                if (_typing)
                {
                    _visibleCharacters += Time.unscaledDeltaTime * CharactersPerSecond;
                    if (_visibleCharacters >= _fullText.Length)
                    {
                        CompleteTyping();
                    }
                    else
                    {
                        _body.text = _fullText.Substring(0, Mathf.FloorToInt(_visibleCharacters));
                    }

                    if (advance)
                    {
                        CompleteTyping();
                    }

                    return;
                }

                if (advance)
                {
                    ContinueRequested?.Invoke();
                    return;
                }

                if (cancel)
                {
                    CloseRequested?.Invoke();
                }

                return;
            }

            if (_mode == Mode.Topics && cancel)
            {
                CloseRequested?.Invoke();
            }
        }

        private void Advance()
        {
            if (_mode != Mode.Line)
            {
                return;
            }

            if (_typing)
            {
                CompleteTyping();
                return;
            }

            ContinueRequested?.Invoke();
        }

        private void CompleteTyping()
        {
            _typing = false;
            _visibleCharacters = _fullText.Length;
            _body.text = _fullText;
        }

        private void SetPortrait(Texture portrait, string initials)
        {
            if (_portrait != null)
            {
                _portrait.texture = portrait;
                _portrait.enabled = portrait != null;
            }

            if (_portraitFallback != null)
            {
                _portraitFallback.text = string.IsNullOrEmpty(initials) ? "BR" : initials;
                _portraitFallback.gameObject.SetActive(portrait == null);
            }
        }

        private void SetBodyHeight(float height)
        {
            if (_body == null)
            {
                return;
            }

            var rect = _body.rectTransform;
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
        }

        private void Build(OverlaySkin skin)
        {
            _serif = OverlayFactory.ResolveFont(skin.noirSerif != null ? skin.noirSerif : skin.sans);
            _serifBold = OverlayFactory.ResolveFont(skin.noirSerifBold != null ? skin.noirSerifBold : skin.sansBold);
            _mono = OverlayFactory.ResolveFont(skin.noirMono != null ? skin.noirMono : skin.sans);
            _monoBold = OverlayFactory.ResolveFont(skin.noirMonoBold != null ? skin.noirMonoBold : skin.sansBold);
            _buttonSprite = skin.noirButton != null ? skin.noirButton : skin.button;
            var panelSprite = skin.noirPanel != null ? skin.noirPanel : skin.panel;
            var nameplateSprite = skin.noirNameplate != null ? skin.noirNameplate : skin.button;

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

            BuildPortrait(panel.transform, _serifBold);

            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", nameplateSprite != null ? Color.white : new Color(0.110f, 0.145f, 0.195f, 1f), nameplateSprite);
            namePlate.pixelsPerUnitMultiplier = nameplateSprite != null ? 1.4f : 1f;
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(340f, -4f), new Vector2(380f, 51f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 24, FontStyle.Bold, TextAnchor.MiddleLeft, _serifBold, NameText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-44f, -10f));

            _role = AddText(panel.transform, "Role", string.Empty, 14, FontStyle.Normal, TextAnchor.MiddleLeft, _mono, MutedColor, 364f, -62f, 620f, 20f);
            _role.raycastTarget = false;

            var divider = OverlayFactory.NewImage(panel.transform, "Divider", DividerColor, null);
            divider.raycastTarget = false;
            Place(divider.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(160f, -96f), new Vector2(-408f, 1f));

            _body = AddStretchText(panel.transform, "Body", string.Empty, 19, FontStyle.Normal, TextAnchor.UpperLeft, _serif, BodyColor, 364f, 112f, 44f, BodyHeight);
            _body.lineSpacing = 1.12f;
            _body.raycastTarget = false;

            _hint = AddText(panel.transform, "Hint", string.Empty, 12, FontStyle.Bold, TextAnchor.MiddleLeft, _monoBold, MutedColor, 364f, -382f, 620f, 18f);
            _hint.raycastTarget = false;

            var topicHost = new GameObject("Topics", typeof(RectTransform));
            topicHost.transform.SetParent(panel.transform, false);
            _topicRoot = topicHost.GetComponent<RectTransform>();
            Place(_topicRoot, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2((364f - 44f) * 0.5f, -158f), new Vector2(-408f, 220f));
            _topicRoot.gameObject.SetActive(false);

            CreateActionButton(panel.transform);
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

        private void CreateActionButton(Transform parent)
        {
            var background = OverlayFactory.NewImage(parent, "Continue", _buttonSprite != null ? Color.white : AccentColor, _buttonSprite);
            background.pixelsPerUnitMultiplier = _buttonSprite != null ? 1.4f : 1f;
            Place(background.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-36f, 28f), new Vector2(196f, 48f));

            _action = background.gameObject.AddComponent<Button>();
            _action.targetGraphic = background;
            var colors = _action.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            _action.colors = colors;
            _action.onClick.AddListener(Advance);

            var labelColor = _buttonSprite != null ? new Color(0.060f, 0.080f, 0.110f, 1f) : Color.white;
            _actionLabel = OverlayFactory.NewText(background.transform, "Label", "LANJUT", 18, FontStyle.Bold, TextAnchor.MiddleCenter, _monoBold, labelColor);
            _actionLabel.raycastTarget = false;
            OverlayFactory.Stretch(_actionLabel.rectTransform);
        }

        private void BuildTopicButtons(IReadOnlyList<string> topics)
        {
            ClearTopicButtons();
            if (topics == null)
            {
                return;
            }

            for (var i = 0; i < topics.Count; i++)
            {
                var index = i;
                var background = OverlayFactory.NewImage(
                    _topicRoot,
                    "Topic_" + i,
                    _buttonSprite != null ? Color.white : new Color(0.105f, 0.145f, 0.195f, 1f),
                    _buttonSprite);
                background.pixelsPerUnitMultiplier = _buttonSprite != null ? 1.4f : 1f;
                Place(
                    background.rectTransform,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(0.5f, 1f),
                    new Vector2(0f, -i * 54f),
                    new Vector2(0f, 48f));

                var button = background.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                var colors = button.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = PaperHover;
                colors.pressedColor = PaperPressed;
                colors.colorMultiplier = 1f;
                colors.fadeDuration = 0.08f;
                button.colors = colors;
                button.onClick.AddListener(() => TopicSelected?.Invoke(index));

                var labelColor = _buttonSprite != null ? ChoiceText : TextColor;
                var label = OverlayFactory.NewText(
                    background.transform,
                    "Label",
                    topics[i],
                    18,
                    FontStyle.Normal,
                    TextAnchor.MiddleLeft,
                    _serif,
                    labelColor);
                label.raycastTarget = false;
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.verticalOverflow = VerticalWrapMode.Truncate;
                Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-44f, -6f));

                _topicButtons.Add(background.gameObject);
            }
        }

        private void ClearTopicButtons()
        {
            for (var i = 0; i < _topicButtons.Count; i++)
            {
                if (_topicButtons[i] != null)
                {
                    Destroy(_topicButtons[i]);
                }
            }

            _topicButtons.Clear();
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
            if (_action != null)
            {
                _action.onClick.RemoveAllListeners();
            }

            ClearTopicButtons();
        }
    }
}
