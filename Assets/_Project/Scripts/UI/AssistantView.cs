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
        private static readonly Color PanelColor = new Color(0.055f, 0.072f, 0.095f, 1f);
        private static readonly Color TextColor = new Color(0.973f, 0.945f, 0.867f, 1f);
        private static readonly Color BodyColor = new Color(0.945f, 0.918f, 0.836f, 1f);
        private static readonly Color DarkText = new Color(0.105f, 0.105f, 0.115f, 1f);
        private static readonly Color MutedColor = new Color(0.700f, 0.680f, 0.650f, 1f);
        private static readonly Color NameText = new Color(1f, 0.975f, 0.955f, 1f);
        private static readonly Color PaperHover = new Color(1f, 0.930f, 0.900f, 1f);
        private static readonly Color PaperPressed = new Color(0.900f, 0.760f, 0.740f, 1f);
        private static readonly Color ShadeColor = new Color(0.008f, 0.010f, 0.012f, 0.35f);
        private static readonly Color RedOutline = new Color(0.740f, 0.250f, 0.220f, 1f);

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
            _hint.text = "E / KLIK UNTUK LANJUT   \u2022   ESC UNTUK KELUAR";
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
            _hint.text = "PILIH JAWABAN   \u2022   ESC UNTUK KELUAR";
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
            _hint.text = "E / KLIK UNTUK LANJUT   \u2022   ESC UNTUK KELUAR";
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
            _sans = OverlayFactory.ResolveFont(skin.sans);
            _sansBold = OverlayFactory.ResolveFont(skin.sansBold);
            _mono = OverlayFactory.ResolveFont(skin.noirMono != null ? skin.noirMono : skin.sans);
            _monoBold = OverlayFactory.ResolveFont(skin.noirMonoBold != null ? skin.noirMonoBold : skin.sansBold);
            _panelSprite = skin.dialoguePanel != null
                ? skin.dialoguePanel
                : (skin.noirPanel != null ? skin.noirPanel : skin.panel);
            _nameplateSprite = skin.dialogueNameplate != null
                ? skin.dialogueNameplate
                : (skin.noirNameplate != null ? skin.noirNameplate : skin.button);
            _choiceSprite = skin.dialogueButton != null
                ? skin.dialogueButton
                : (skin.noirButton != null ? skin.noirButton : skin.button);
            _continueSprite = skin.dialogueContinue != null ? skin.dialogueContinue : _choiceSprite;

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
            var panelBack = OverlayFactory.NewImage(parent, "DialogueBoxBack", new Color(0.012f, 0.014f, 0.018f, 0.985f), null);
            panelBack.raycastTarget = false;
            Place(panelBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(1440f, 230f));

            var panel = OverlayFactory.NewImage(parent, "DialogueBox", _panelSprite != null ? Color.white : PanelColor, _panelSprite);
            panel.pixelsPerUnitMultiplier = _panelSprite != null ? 1.75f : 1f;
            Place(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1480f, 270f));

            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", _nameplateSprite != null ? Color.white : new Color(0.55f, 0.18f, 0.18f, 1f), _nameplateSprite);
            namePlate.pixelsPerUnitMultiplier = _nameplateSprite != null ? 1.4f : 1f;
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(-28f, -12f), new Vector2(300f, 54f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 22, FontStyle.Bold, TextAnchor.MiddleLeft, _sansBold, NameText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-32f, -8f));

            _body = OverlayFactory.NewText(panel.transform, "Body", string.Empty, 21, FontStyle.Normal, TextAnchor.UpperLeft, _sans, BodyColor);
            _body.lineSpacing = 1.14f;
            _body.raycastTarget = false;
            Place(_body.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(-88f, 150f));

            _hint = OverlayFactory.NewText(panel.transform, "Hint", string.Empty, 12, FontStyle.Bold, TextAnchor.MiddleLeft, _monoBold, MutedColor);
            _hint.raycastTarget = false;
            Place(_hint.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(44f, 24f), new Vector2(560f, 18f));

            var actionHost = new GameObject("Continue", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            actionHost.transform.SetParent(panel.transform, false);
            _actionImage = actionHost.GetComponent<Image>();
            _actionImage.sprite = _continueSprite;
            _actionImage.color = Color.white;
            _actionImage.preserveAspect = true;
            _actionImage.raycastTarget = true;
            AddRedOutline(_actionImage);
            Place(actionHost.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-28f, 18f), new Vector2(52f, 52f));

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
            Place(_topicRoot, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -36f), new Vector2(560f, 300f));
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
            for (var i = 0; i < topics.Count; i++)
            {
                var index = i;
                var background = OverlayFactory.NewImage(
                    _topicRoot,
                    "Topic_" + i,
                    _choiceSprite != null ? Color.white : new Color(0.96f, 0.94f, 0.90f, 1f),
                    _choiceSprite);
                background.pixelsPerUnitMultiplier = _choiceSprite != null ? 1.4f : 1f;
                AddRedOutline(background);
                Place(
                    background.rectTransform,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(0.5f, 1f),
                    new Vector2(0f, -i * 66f),
                    new Vector2(0f, 56f));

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
                    FontStyle.Normal,
                    TextAnchor.MiddleLeft,
                    _sans,
                    TextColor);
                label.raycastTarget = false;
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.verticalOverflow = VerticalWrapMode.Truncate;
                Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-48f, -6f));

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

        private static void AddRedOutline(Graphic graphic)
        {
            var outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = RedOutline;
            outline.effectDistance = new Vector2(2f, -2f);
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
