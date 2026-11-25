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
            Topics,
            Response
        }

        private const float CharactersPerSecond = 48f;
        private static readonly Color DossierDark = new Color(0.095f, 0.082f, 0.068f, 0.965f);
        private static readonly Color PaperTab = new Color(0.790f, 0.735f, 0.628f, 0.98f);
        private static readonly Color TextColor = new Color(0.100f, 0.084f, 0.066f, 1f);
        private static readonly Color BodyColor = new Color(0.945f, 0.910f, 0.835f, 1f);
        private static readonly Color MutedColor = new Color(0.765f, 0.710f, 0.605f, 0.94f);
        private static readonly Color NameText = new Color(0.095f, 0.080f, 0.062f, 1f);
        private static readonly Color PaperHover = new Color(1.12f, 1.09f, 1.04f, 1f);
        private static readonly Color PaperPressed = new Color(0.86f, 0.82f, 0.76f, 1f);
        private static readonly Color ShadeColor = new Color(0.015f, 0.012f, 0.009f, 0.36f);
        private static readonly Color BrassBorder = new Color(0.660f, 0.525f, 0.305f, 0.92f);
        private static readonly Color SpineNavy = new Color(0.110f, 0.220f, 0.355f, 1f);
        private static readonly Color InkBorder = new Color(0.140f, 0.115f, 0.086f, 0.94f);
        private static readonly Color BadgeInk = new Color(0.115f, 0.100f, 0.082f, 1f);
        private static readonly Color BadgeAmber = new Color(0.920f, 0.745f, 0.380f, 1f);

        private GameObject _root;
        private Text _name;
        private Text _body;
        private Text _hint;
        private Button _action;
        private Image _actionImage;
        private RawImage _portrait;
        private Text _portraitFallback;
        private RectTransform _topicRoot;
        private readonly List<GameObject> _topicButtons = new List<GameObject>();

        private Font _sans;
        private Font _sansBold;
        private Font _mono;
        private Font _monoBold;
        private Sprite _panelSprite;
        private Sprite _nameplateSprite;
        private Sprite _choiceSprite;
        private Sprite _continueSprite;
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
            ApplySpeaker(speaker, portrait, initials);
            SetTopics(null);
            _action.gameObject.SetActive(true);
            _hint.text = "Tekan E atau klik untuk lanjut   \u2022   Esc untuk keluar";
            BeginText(text);
            _root.SetActive(true);
        }

        public void ShowTopics(string speaker, string role, string prompt, IReadOnlyList<string> topics, Texture portrait, string initials)
        {
            if (_root == null)
            {
                return;
            }

            _mode = Mode.Topics;
            ApplySpeaker(speaker, portrait, initials);
            _action.gameObject.SetActive(false);
            _typing = false;
            _fullText = prompt ?? string.Empty;
            _body.text = _fullText;
            _hint.text = "Pilih topik di atas   \u2022   Tekan Esc untuk keluar";
            SetTopics(topics);
            _openedFrame = Time.frameCount;
            _root.SetActive(true);
        }

        public void ShowResponse(string speaker, string role, string text, Texture portrait, string initials)
        {
            if (_root == null)
            {
                return;
            }

            _mode = Mode.Response;
            ApplySpeaker(speaker, portrait, initials);
            SetTopics(null);
            _action.gameObject.SetActive(true);
            _hint.text = "Tekan E atau klik untuk lanjut   \u2022   Esc untuk keluar";
            _typing = false;
            _fullText = text ?? string.Empty;
            _body.text = _fullText;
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

        private void ApplySpeaker(string speaker, Texture portrait, string initials)
        {
            _name.text = string.IsNullOrEmpty(speaker) ? "BU RATNA" : speaker.ToUpperInvariant();
            SetPortrait(portrait, initials);
        }

        private void BeginText(string text)
        {
            _fullText = text ?? string.Empty;
            _visibleCharacters = 0f;
            _typing = _fullText.Length > 0;
            _body.text = _typing ? string.Empty : _fullText;
            _openedFrame = Time.frameCount;

            if (!_typing)
            {
                CompleteTyping();
            }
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

            if (_mode == Mode.Response)
            {
                if (advance)
                {
                    ContinueRequested?.Invoke();
                }
                else if (cancel)
                {
                    CloseRequested?.Invoke();
                }

                return;
            }

            if (cancel)
            {
                CloseRequested?.Invoke();
            }
        }

        private void Advance()
        {
            if (_mode != Mode.Line && _mode != Mode.Response)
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

        private void Build(OverlaySkin skin)
        {
            var serif = skin.noirSerif != null ? skin.noirSerif : OfficeDocumentTheme.GetTimesRegular(transform);
            var serifBold = skin.noirSerifBold != null ? skin.noirSerifBold : OfficeDocumentTheme.GetTimesBold(transform);
            _sans = OverlayFactory.ResolveFont(serif != null ? serif : skin.sans);
            _sansBold = OverlayFactory.ResolveFont(serifBold != null ? serifBold : skin.sansBold);
            _mono = OverlayFactory.ResolveFont(skin.noirMono != null ? skin.noirMono : skin.sans);
            _monoBold = OverlayFactory.ResolveFont(skin.noirMonoBold != null ? skin.noirMonoBold : skin.sansBold);
            _panelSprite = OfficeHudPaperTheme.GetOrCreateAgedPaperSprite();
            _nameplateSprite = _panelSprite;
            _choiceSprite = _panelSprite;
            _continueSprite = null;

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

            var shade = OverlayFactory.NewImage(_root.transform, "DialogueShade", ShadeColor, null);
            shade.raycastTarget = false;
            OverlayFactory.Stretch(shade.rectTransform);

            BuildPortrait(_root.transform);
            BuildDialogueBox(_root.transform);
            BuildTopics(_root.transform);
            _root.SetActive(false);
        }

        private void BuildPortrait(Transform parent)
        {
            var portraitHost = new GameObject("Portrait", typeof(RectTransform), typeof(RawImage));
            portraitHost.transform.SetParent(parent, false);
            _portrait = portraitHost.GetComponent<RawImage>();
            _portrait.color = Color.white;
            _portrait.raycastTarget = false;
            _portrait.enabled = false;
            Place(_portrait.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 0f), new Vector2(560f, 840f));

            _portraitFallback = OverlayFactory.NewText(parent, "Initials", "BR", 110, FontStyle.Bold, TextAnchor.LowerCenter, _sansBold, new Color(0.90f, 0.88f, 0.82f, 0.20f));
            _portraitFallback.raycastTarget = false;
            Place(_portraitFallback.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 0f), new Vector2(560f, 840f));
        }

        private void BuildDialogueBox(Transform parent)
        {
            // Sharp dark espresso dossier dialogue console (zero rounded neon pills)
            var panel = OverlayFactory.NewImage(parent, "DialogueBox", DossierDark, null);
            Place(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(1440f, 240f));
            AddOutline(panel, BrassBorder, 1.5f);
            var panelShadow = panel.gameObject.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0.01f, 0.008f, 0.005f, 0.65f);
            panelShadow.effectDistance = new Vector2(5f, -6f);
            panelShadow.useGraphicAlpha = false;

            // Top thin official navy accent rule along console top edge
            var topAccent = OverlayFactory.NewImage(panel.transform, "TopAccent", SpineNavy, null);
            topAccent.raycastTarget = false;
            Place(topAccent.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 4f));

            // Sharp aged-manila folder index tab for speaker nameplate
            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", PaperTab, _nameplateSprite);
            namePlate.type = Image.Type.Simple;
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(310f, 48f));
            AddOutline(namePlate, InkBorder, 1.5f);

            var nameSpine = OverlayFactory.NewImage(namePlate.transform, "NameSpine", SpineNavy, null);
            nameSpine.raycastTarget = false;
            Place(nameSpine.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(7f, 0f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 22, FontStyle.Bold, TextAnchor.MiddleLeft, _sansBold, NameText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(10f, 0f), new Vector2(-34f, -6f));

            _body = OverlayFactory.NewText(panel.transform, "Body", string.Empty, 24, FontStyle.Normal, TextAnchor.UpperLeft, _sans, BodyColor);
            _body.lineSpacing = 1.22f;
            _body.raycastTarget = false;
            Place(_body.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(-92f, 148f));

            // Thin brass bottom rule above hint bar
            var footRule = OverlayFactory.NewImage(panel.transform, "FootRule", new Color(BrassBorder.r, BrassBorder.g, BrassBorder.b, 0.35f), null);
            footRule.raycastTarget = false;
            Place(footRule.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 56f), new Vector2(-84f, 1f));

            _hint = OverlayFactory.NewText(panel.transform, "Hint", string.Empty, 16, FontStyle.Italic, TextAnchor.MiddleLeft, _sans, MutedColor);
            _hint.raycastTarget = false;
            Place(_hint.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(44f, 16f), new Vector2(680f, 26f));

            // Sharp aged-paper Continue button
            var actionHost = new GameObject("Continue", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            actionHost.transform.SetParent(panel.transform, false);
            _actionImage = actionHost.GetComponent<Image>();
            _actionImage.sprite = _panelSprite;
            _actionImage.type = Image.Type.Simple;
            _actionImage.color = PaperTab;
            _actionImage.raycastTarget = true;
            AddOutline(_actionImage, InkBorder, 1.25f);
            Place(actionHost.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-38f, 10f), new Vector2(174f, 38f));

            var actionLabel = OverlayFactory.NewText(actionHost.transform, "Label", "Lanjut  [E]", 16, FontStyle.Bold, TextAnchor.MiddleCenter, _sansBold, NameText);
            actionLabel.raycastTarget = false;
            OverlayFactory.Stretch(actionLabel.rectTransform);

            _action = actionHost.GetComponent<Button>();
            _action.targetGraphic = _actionImage;
            var colors = _action.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.fadeDuration = 0.08f;
            _action.colors = colors;
            _action.onClick.AddListener(Advance);
        }

        private void BuildTopics(Transform parent)
        {
            var host = new GameObject("Topics", typeof(RectTransform));
            host.transform.SetParent(parent, false);
            _topicRoot = host.GetComponent<RectTransform>();
            // Sit cleanly right above the right edge of the dialogue box (1440px centered => 240px right inset, 276px top edge)
            Place(_topicRoot, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-240f, 294f), new Vector2(580f, 320f));
            _topicRoot.gameObject.SetActive(false);
        }

        private void SetTopics(IReadOnlyList<string> topics)
        {
            ClearTopicButtons();
            if (topics == null || topics.Count == 0)
            {
                _topicRoot.gameObject.SetActive(false);
                return;
            }

            _topicRoot.gameObject.SetActive(true);
            var count = topics.Count;
            for (var i = 0; i < count; i++)
            {
                var index = i;
                var yFromBottom = (count - 1 - i) * 66f;
                var background = OverlayFactory.NewImage(
                    _topicRoot,
                    "Topic_" + i,
                    PaperTab,
                    _choiceSprite);
                background.type = Image.Type.Simple;
                AddOutline(background, InkBorder, 1.5f);
                var shadow = background.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0.01f, 0.008f, 0.005f, 0.52f);
                shadow.effectDistance = new Vector2(3f, -4f);
                shadow.useGraphicAlpha = false;
                Place(
                    background.rectTransform,
                    new Vector2(0f, 0f),
                    new Vector2(1f, 0f),
                    new Vector2(0.5f, 0f),
                    new Vector2(0f, yFromBottom),
                    new Vector2(0f, 56f));

                var spine = OverlayFactory.NewImage(background.transform, "Spine", SpineNavy, null);
                spine.raycastTarget = false;
                Place(spine.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(6f, 0f));

                var numBg = OverlayFactory.NewImage(background.transform, "NumBadge", BadgeInk, null);
                numBg.raycastTarget = false;
                Place(numBg.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(34f, 28f));

                var numText = OverlayFactory.NewText(numBg.transform, "Num", (i + 1).ToString("00"), 13, FontStyle.Bold, TextAnchor.MiddleCenter, _monoBold, BadgeAmber);
                numText.raycastTarget = false;
                OverlayFactory.Stretch(numText.rectTransform);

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

                var label = OverlayFactory.NewText(
                    background.transform,
                    "Label",
                    topics[i],
                    20,
                    FontStyle.Bold,
                    TextAnchor.MiddleLeft,
                    _sansBold,
                    TextColor);
                label.raycastTarget = false;
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.verticalOverflow = VerticalWrapMode.Truncate;
                Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(24f, 0f), new Vector2(-84f, -6f));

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

        private static void AddOutline(Graphic graphic, Color color, float thickness)
        {
            var outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(thickness, -thickness);
            outline.useGraphicAlpha = true;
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


