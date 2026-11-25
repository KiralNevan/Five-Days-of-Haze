using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Investigation;
using UnityEngine;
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

        private static readonly Color PanelColor = new Color(0.055f, 0.072f, 0.095f, 1f);
        private static readonly Color BodyColor = new Color(0.945f, 0.930f, 0.895f, 1f);
        private static readonly Color MutedText = new Color(0.700f, 0.680f, 0.650f, 1f);
        private static readonly Color NameText = new Color(1f, 0.975f, 0.955f, 1f);
        private static readonly Color PaperHover = new Color(1f, 0.930f, 0.900f, 1f);
        private static readonly Color PaperPressed = new Color(0.900f, 0.760f, 0.740f, 1f);
        private static readonly Color ShadeColor = new Color(0.008f, 0.010f, 0.012f, 0.30f);
        private static readonly Color RedOutline = new Color(0.740f, 0.250f, 0.220f, 1f);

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
        }

        public void ShowNarrationLine(string text)
        {
            _body.text = text ?? string.Empty;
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
            _root.SetActive(true);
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
            _sans = OverlayFactory.ResolveFont(_skin.sans);
            _sansBold = OverlayFactory.ResolveFont(_skin.sansBold);
            _mono = OverlayFactory.ResolveFont(_skin.noirMono != null ? _skin.noirMono : _skin.sans);
            _monoBold = OverlayFactory.ResolveFont(_skin.noirMonoBold != null ? _skin.noirMonoBold : _skin.sansBold);
            _panelSprite = _skin.investigationPanel != null
                ? _skin.investigationPanel
                : (_skin.noirPanel != null ? _skin.noirPanel : _skin.panel);
            _nameplateSprite = _skin.investigationNameplate != null
                ? _skin.investigationNameplate
                : (_skin.noirNameplate != null ? _skin.noirNameplate : _skin.button);
            _buttonSprite = _skin.investigationButton != null
                ? _skin.investigationButton
                : (_skin.noirButton != null ? _skin.noirButton : _skin.button);

            _root = new GameObject("InspectorCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 220;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var shade = OverlayFactory.NewImage(_root.transform, "InvestigationShade", ShadeColor, null);
            shade.raycastTarget = false;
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
            var panelBack = OverlayFactory.NewImage(parent, "DialogueBoxBack", new Color(0.012f, 0.014f, 0.018f, 0.985f), null);
            panelBack.raycastTarget = false;
            Place(panelBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(1440f, 230f));

            var panel = OverlayFactory.NewImage(parent, "DialogueBox", _panelSprite != null ? Color.white : PanelColor, _panelSprite);
            panel.pixelsPerUnitMultiplier = _panelSprite != null ? 1.75f : 1f;
            Place(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1480f, 270f));

            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", _nameplateSprite != null ? Color.white : new Color(0.55f, 0.18f, 0.18f, 1f), _nameplateSprite);
            namePlate.pixelsPerUnitMultiplier = _nameplateSprite != null ? 1.4f : 1f;
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(-28f, -12f), new Vector2(320f, 54f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 22, FontStyle.Bold, TextAnchor.MiddleLeft, _sansBold, NameText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-32f, -8f));

            _progress = OverlayFactory.NewText(panel.transform, "Progress", string.Empty, 13, FontStyle.Bold, TextAnchor.MiddleRight, _monoBold, MutedText);
            _progress.raycastTarget = false;
            Place(_progress.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -24f), new Vector2(340f, 20f));

            _role = OverlayFactory.NewText(panel.transform, "Role", string.Empty, 13, FontStyle.Normal, TextAnchor.MiddleRight, _mono, MutedText);
            _role.raycastTarget = false;
            Place(_role.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -44f), new Vector2(340f, 20f));

            _body = OverlayFactory.NewText(panel.transform, "Body", string.Empty, 21, FontStyle.Normal, TextAnchor.UpperLeft, _sans, BodyColor);
            _body.lineSpacing = 1.14f;
            _body.raycastTarget = false;
            Place(_body.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(-88f, 150f));

            var actionHost = OverlayFactory.NewImage(panel.transform, "Action", _buttonSprite != null ? Color.white : new Color(0.55f, 0.18f, 0.18f, 1f), _buttonSprite);
            actionHost.pixelsPerUnitMultiplier = _buttonSprite != null ? 1.4f : 1f;
            Place(actionHost.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-28f, 22f), new Vector2(200f, 48f));

            AddRedOutline(actionHost);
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

            _actionLabel = OverlayFactory.NewText(actionHost.transform, "Label", "LANJUT", 18, FontStyle.Bold, TextAnchor.MiddleCenter, _monoBold, NameText);
            _actionLabel.raycastTarget = false;
            OverlayFactory.Stretch(_actionLabel.rectTransform);
        }

        private void BuildAnswerRoot(Transform parent)
        {
            var host = new GameObject("Answers", typeof(RectTransform));
            host.transform.SetParent(parent, false);
            _answerRoot = host.GetComponent<RectTransform>();
            Place(_answerRoot, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -36f), new Vector2(560f, 300f));
            _answerRoot.gameObject.SetActive(false);
        }

        private void CreateAnswerButton(string answerId, string text, int index)
        {
            _answerRoot.gameObject.SetActive(true);
            var background = OverlayFactory.NewImage(_answerRoot, "Answer_" + index, _buttonSprite != null ? Color.white : new Color(0.96f, 0.94f, 0.90f, 1f), _buttonSprite);
            background.pixelsPerUnitMultiplier = _buttonSprite != null ? 1.4f : 1f;
            Place(
                background.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -index * 66f),
                new Vector2(0f, 56f));

            AddRedOutline(background);
            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.onClick.AddListener(() => AnswerRequested?.Invoke(answerId));

            var label = OverlayFactory.NewText(background.transform, "Label", text, 20, FontStyle.Normal, TextAnchor.MiddleLeft, _sans, NameText);
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-48f, -6f));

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
