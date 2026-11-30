using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Investigation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class InspectorView : MonoBehaviour
    {
        private enum Mode
        {
            Hidden,
            Question,
            Narration,
            Result
        }

        private static readonly Color DossierDark = new Color(0.095f, 0.080f, 0.068f, 0.97f);
        private static readonly Color PaperTab = new Color(0.790f, 0.735f, 0.628f, 0.98f);
        private static readonly Color BodyColor = new Color(0.945f, 0.910f, 0.835f, 1f);
        private static readonly Color MutedText = new Color(0.765f, 0.710f, 0.605f, 0.94f);
        private static readonly Color InkText = new Color(0.095f, 0.080f, 0.062f, 1f);
        private static readonly Color PaperHover = new Color(1.12f, 1.09f, 1.04f, 1f);
        private static readonly Color PaperPressed = new Color(0.86f, 0.82f, 0.76f, 1f);
        private static readonly Color ShadeColor = new Color(0.015f, 0.012f, 0.009f, 0.36f);
        private static readonly Color BrassBorder = new Color(0.660f, 0.525f, 0.305f, 0.92f);
        private static readonly Color SpineCrimson = new Color(0.560f, 0.115f, 0.105f, 1f);
        private static readonly Color InkBorder = new Color(0.140f, 0.115f, 0.086f, 0.94f);
        private static readonly Color BadgeInk = new Color(0.115f, 0.100f, 0.082f, 1f);
        private static readonly Color BadgeAmber = new Color(0.920f, 0.745f, 0.380f, 1f);

        private readonly List<GameObject> _answerButtons = new List<GameObject>();

        private OverlaySkin _skin;
        private GameObject _root;
        private Text _name;
        private Text _role;
        private Text _progress;
        private Text _body;
        private Button _action;
        private Text _actionLabel;
        private RawImage _portrait;
        private Text _portraitFallback;
        private RectTransform _answerRoot;
        private Font _sans;
        private Font _sansBold;
        private Font _mono;
        private Font _monoBold;
        private Sprite _panelSprite;
        private Sprite _nameplateSprite;
        private Sprite _buttonSprite;
        private InvestigationDefinition _definition;
        private Mode _mode = Mode.Hidden;
        private int _index;
        private int _total;
        private int _actionOpenedFrame;

        public event Action<string> AnswerRequested;
        public event Action ContinueRequested;
        public event Action CloseRequested;

        public bool IsVisible => _root != null && _root.activeSelf;

        public static InspectorView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("InspectorView").AddComponent<InspectorView>();
            host.transform.SetParent(parent, false);
            host._skin = skin ?? new OverlaySkin();
            host.Build();
            return host;
        }

        public void SetPortrait(Texture texture)
        {
            if (_portrait != null)
            {
                _portrait.texture = texture;
                _portrait.enabled = texture != null;
            }

            if (_portraitFallback != null)
            {
                _portraitFallback.gameObject.SetActive(texture == null);
            }
        }

        public void ShowQuestion(InvestigationDefinition definition, InvestigationQuestion question, int index, int total)
        {
            if (definition == null || question == null)
            {
                Hide();
                return;
            }

            BeginDialogue(definition, index, total);
            _body.text = question.Text;

            var options = new List<InspectorOption>();
            var answers = question.Answers;
            if (answers != null)
            {
                for (var i = 0; i < answers.Length; i++)
                {
                    if (answers[i] != null)
                    {
                        options.Add(new InspectorOption(answers[i].Id, answers[i].Text));
                    }
                }
            }

            ShowOptions(options);
        }

        public void BeginDialogue(InvestigationDefinition definition, int index, int total)
        {
            if (definition == null)
            {
                Hide();
                return;
            }

            _definition = definition;
            _index = index;
            _total = total;
            _mode = Mode.Question;
            ShowFrame(definition, "PERTANYAAN " + (index + 1) + " / " + total);
            _body.text = string.Empty;
            _action.gameObject.SetActive(false);
            ClearAnswers();
        }

        public void ShowDialogueLine(string text)
        {
            _body.text = text ?? string.Empty;
        }

        public void ShowOptions(IReadOnlyList<InspectorOption> options)
        {
            ClearAnswers();
            if (options != null)
            {
                for (var i = 0; i < options.Count; i++)
                {
                    CreateAnswerButton(options[i].AnswerId, options[i].Text, i);
                }
            }

            _action.gameObject.SetActive(false);
            _root.SetActive(true);
        }

        public void BeginNarration(InvestigationDefinition definition, string phase)
        {
            if (definition == null)
            {
                Hide();
                return;
            }

            _definition = definition;
            _mode = Mode.Narration;
            ShowFrame(definition, string.IsNullOrEmpty(phase) ? "PEMERIKSAAN" : phase);
            _body.text = string.Empty;
            ClearAnswers();
            _action.gameObject.SetActive(true);
            _actionLabel.text = "LANJUT";
            _actionOpenedFrame = Time.frameCount;
        }

        public void ShowNarrationLine(string text)
        {
            _body.text = text ?? string.Empty;
            _actionOpenedFrame = Time.frameCount;
        }

        public void ShowResult(bool arrested, string reason, int questionsAnswered, int total)
        {
            _mode = Mode.Result;
            var definitionName = _definition != null ? _definition.InspectorName : "Inspektur Baskara";
            var role = _definition != null ? _definition.InspectorRole : "Inspektorat Kepolisian";
            _name.text = definitionName.ToUpperInvariant();
            _role.text = role;
            _progress.text = "SELESAI";
            ClearAnswers();
            _body.text = (arrested ? "DITANGKAP" : "INTEROGASI SELESAI") + "\n\n" +
                         (string.IsNullOrEmpty(reason)
                             ? (arrested ? "Inspektur memberi isyarat kepada petugas." : "Semua pertanyaan selesai.")
                             : reason) +
                         "\n\nPertanyaan terjawab: " + Mathf.Clamp(questionsAnswered, 0, total) + " / " + total;
            _action.gameObject.SetActive(true);
            _actionLabel.text = "TUTUP";
            _actionOpenedFrame = Time.frameCount;
            _root.SetActive(true);
        }

        private void Update()
        {
            if (!IsVisible || _action == null || !_action.gameObject.activeSelf || Time.frameCount <= _actionOpenedFrame)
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
                _actionOpenedFrame = Time.frameCount;
                if (_mode == Mode.Result)
                {
                    CloseRequested?.Invoke();
                }
                else
                {
                    ContinueRequested?.Invoke();
                }
            }
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }

            _mode = Mode.Hidden;
            ClearAnswers();
        }

        private void ShowFrame(InvestigationDefinition definition, string progress)
        {
            _name.text = string.IsNullOrEmpty(definition.InspectorName)
                ? "INSPEKTUR"
                : definition.InspectorName.ToUpperInvariant();
            _role.text = definition.InspectorRole;
            _progress.text = progress;
            _root.SetActive(true);
        }

        private void Build()
        {
            var serif = _skin.noirSerif != null ? _skin.noirSerif : OfficeDocumentTheme.GetTimesRegular(transform);
            var serifBold = _skin.noirSerifBold != null ? _skin.noirSerifBold : OfficeDocumentTheme.GetTimesBold(transform);
            _sans = OverlayFactory.ResolveFont(serif != null ? serif : _skin.sans);
            _sansBold = OverlayFactory.ResolveFont(serifBold != null ? serifBold : _skin.sansBold);
            _mono = OverlayFactory.ResolveFont(_skin.noirMono != null ? _skin.noirMono : _skin.sans);
            _monoBold = OverlayFactory.ResolveFont(_skin.noirMonoBold != null ? _skin.noirMonoBold : _skin.sansBold);
            _panelSprite = OfficeHudPaperTheme.GetOrCreateAgedPaperSprite();
            _nameplateSprite = _panelSprite;
            _buttonSprite = _panelSprite;

            _root = new GameObject("InspectorCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 230;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var shade = OverlayFactory.NewImage(_root.transform, "InvestigationShade", ShadeColor, null);
            shade.raycastTarget = true;
            OverlayFactory.Stretch(shade.rectTransform);

            BuildPortrait(_root.transform);
            BuildDialogueBox(_root.transform);
            BuildAnswerRoot(_root.transform);
            _root.SetActive(false);
        }

        private void BuildPortrait(Transform parent)
        {
            var host = new GameObject("Portrait", typeof(RectTransform), typeof(RawImage));
            host.transform.SetParent(parent, false);
            _portrait = host.GetComponent<RawImage>();
            _portrait.color = Color.white;
            _portrait.raycastTarget = false;
            _portrait.enabled = false;
            Place(_portrait.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 0f), new Vector2(560f, 840f));

            _portraitFallback = OverlayFactory.NewText(parent, "Initials", "IB", 110, FontStyle.Bold, TextAnchor.LowerCenter, _sansBold, new Color(0.90f, 0.88f, 0.82f, 0.20f));
            _portraitFallback.raycastTarget = false;
            Place(_portraitFallback.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 0f), new Vector2(560f, 840f));
        }

        private void BuildDialogueBox(Transform parent)
        {
            var panel = OverlayFactory.NewImage(parent, "DialogueBox", DossierDark, null);
            Place(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(1440f, 244f));
            AddOutline(panel, BrassBorder, 1.5f);
            var panelShadow = panel.gameObject.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0.01f, 0.008f, 0.005f, 0.65f);
            panelShadow.effectDistance = new Vector2(5f, -6f);
            panelShadow.useGraphicAlpha = false;

            var topAccent = OverlayFactory.NewImage(panel.transform, "TopAccent", SpineCrimson, null);
            topAccent.raycastTarget = false;
            Place(topAccent.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 4f));

            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", PaperTab, _nameplateSprite);
            namePlate.type = Image.Type.Simple;
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), Vector2.zero, new Vector2(340f, 48f));
            AddOutline(namePlate, InkBorder, 1.5f);

            var nameSpine = OverlayFactory.NewImage(namePlate.transform, "NameSpine", SpineCrimson, null);
            nameSpine.raycastTarget = false;
            Place(nameSpine.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(7f, 0f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 22, FontStyle.Bold, TextAnchor.MiddleLeft, _sansBold, InkText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(10f, 0f), new Vector2(-34f, -6f));

            _progress = OverlayFactory.NewText(panel.transform, "Progress", string.Empty, 15, FontStyle.Bold, TextAnchor.MiddleRight, _sansBold, BadgeAmber);
            _progress.raycastTarget = false;
            Place(_progress.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -18f), new Vector2(340f, 22f));

            _role = OverlayFactory.NewText(panel.transform, "Role", string.Empty, 14, FontStyle.Italic, TextAnchor.MiddleRight, _sans, MutedText);
            _role.raycastTarget = false;
            Place(_role.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -40f), new Vector2(340f, 20f));

            _body = OverlayFactory.NewText(panel.transform, "Body", string.Empty, 24, FontStyle.Normal, TextAnchor.UpperLeft, _sans, BodyColor);
            _body.lineSpacing = 1.22f;
            _body.raycastTarget = false;
            Place(_body.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(-92f, 132f));

            var footRule = OverlayFactory.NewImage(panel.transform, "FootRule", new Color(BrassBorder.r, BrassBorder.g, BrassBorder.b, 0.35f), null);
            footRule.raycastTarget = false;
            Place(footRule.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 56f), new Vector2(-84f, 1f));

            var actionHost = OverlayFactory.NewImage(panel.transform, "Action", PaperTab, _buttonSprite);
            actionHost.type = Image.Type.Simple;
            Place(actionHost.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-36f, 10f), new Vector2(190f, 38f));

            AddOutline(actionHost, InkBorder, 1.25f);
            _action = actionHost.gameObject.AddComponent<Button>();
            _action.targetGraphic = actionHost;
            var colors = _action.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.fadeDuration = 0.08f;
            _action.colors = colors;
            _action.onClick.AddListener(() =>
            {
                if (_mode == Mode.Result)
                {
                    CloseRequested?.Invoke();
                }
                else
                {
                    ContinueRequested?.Invoke();
                }
            });

            _actionLabel = OverlayFactory.NewText(actionHost.transform, "Label", "Lanjut", 16, FontStyle.Bold, TextAnchor.MiddleCenter, _sansBold, InkText);
            _actionLabel.raycastTarget = false;
            OverlayFactory.Stretch(_actionLabel.rectTransform);
        }

        private void BuildAnswerRoot(Transform parent)
        {
            var host = new GameObject("Answers", typeof(RectTransform));
            host.transform.SetParent(parent, false);
            _answerRoot = host.GetComponent<RectTransform>();
            // Sit cleanly right above the right edge of the dialogue box
            Place(_answerRoot, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-240f, 298f), new Vector2(580f, 260f));
            _answerRoot.gameObject.SetActive(false);
        }

        private void CreateAnswerButton(string answerId, string text, int index)
        {
            _answerRoot.gameObject.SetActive(true);
            var background = OverlayFactory.NewImage(_answerRoot, "Answer_" + index, PaperTab, _buttonSprite);
            background.type = Image.Type.Simple;
            Place(
                background.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -index * 68f),
                new Vector2(0f, 58f));

            AddOutline(background, InkBorder, 1.5f);
            var shadow = background.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.01f, 0.008f, 0.005f, 0.52f);
            shadow.effectDistance = new Vector2(3f, -4f);
            shadow.useGraphicAlpha = false;

            var spine = OverlayFactory.NewImage(background.transform, "Spine", SpineCrimson, null);
            spine.raycastTarget = false;
            Place(spine.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(6f, 0f));

            var numBg = OverlayFactory.NewImage(background.transform, "NumBadge", BadgeInk, null);
            numBg.raycastTarget = false;
            Place(numBg.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(34f, 28f));

            var numText = OverlayFactory.NewText(numBg.transform, "Num", (index + 1).ToString("00"), 13, FontStyle.Bold, TextAnchor.MiddleCenter, _monoBold, BadgeAmber);
            numText.raycastTarget = false;
            OverlayFactory.Stretch(numText.rectTransform);

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.onClick.AddListener(() => AnswerRequested?.Invoke(answerId));

            var label = OverlayFactory.NewText(background.transform, "Label", text, 20, FontStyle.Bold, TextAnchor.MiddleLeft, _sansBold, InkText);
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(24f, 0f), new Vector2(-84f, -6f));

            _answerButtons.Add(background.gameObject);
        }

        private void ClearAnswers()
        {
            for (var i = 0; i < _answerButtons.Count; i++)
            {
                if (_answerButtons[i] != null)
                {
                    Destroy(_answerButtons[i]);
                }
            }

            _answerButtons.Clear();
            if (_answerRoot != null)
            {
                _answerRoot.gameObject.SetActive(false);
            }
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

            ClearAnswers();
        }
    }

    public readonly struct InspectorOption
    {
        public InspectorOption(string answerId, string text)
        {
            AnswerId = answerId;
            Text = text;
        }

        public string AnswerId { get; }

        public string Text { get; }
    }
}


