using System;
using System.Collections.Generic;
using System.Text;
using FiveDaysOfHaze.Investigation;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class InspectorView : MonoBehaviour
    {
        private static readonly Color PanelColor = new Color(0.055f, 0.072f, 0.095f, 1f);
        private static readonly Color GoldColor = new Color(0.820f, 0.678f, 0.439f, 1f);
        private static readonly Color AccentColor = new Color(0.792f, 0.325f, 0.243f, 1f);
        private static readonly Color TextColor = new Color(0.973f, 0.945f, 0.867f, 1f);
        private static readonly Color BodyColor = new Color(0.945f, 0.918f, 0.836f, 1f);
        private static readonly Color MutedColor = new Color(0.718f, 0.694f, 0.612f, 1f);
        private static readonly Color NameText = new Color(1f, 0.957f, 0.875f, 1f);
        private static readonly Color ChoiceText = new Color(0.125f, 0.157f, 0.125f, 1f);
        private static readonly Color PaperHover = new Color(1f, 0.972f, 0.855f, 1f);
        private static readonly Color PaperPressed = new Color(0.824f, 0.733f, 0.518f, 1f);
        private static readonly Color ShadeColor = new Color(0.008f, 0.012f, 0.010f, 0.55f);
        private static readonly Color DividerColor = new Color(0.945f, 0.929f, 0.867f, 0.16f);
        private static readonly Color LegacyChoiceColor = new Color(0.105f, 0.145f, 0.195f, 1f);

        private readonly List<GameObject> _answerButtons = new List<GameObject>();

        private OverlaySkin _skin;
        private GameObject _root;
        private GameObject _questionState;
        private GameObject _narrationState;
        private GameObject _resultState;
        private RectTransform _answerRoot;
        private RawImage _portrait;
        private Text _portraitFallback;
        private Text _name;
        private Text _role;
        private Text _progress;
        private Text _opening;
        private Text _question;
        private Text _narration;
        private Text _resultTitle;
        private Text _resultBody;
        private Font _serif;
        private Font _serifBold;
        private Font _serifItalic;
        private Font _mono;
        private Font _monoBold;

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

        public void ShowQuestion(
            InvestigationDefinition definition,
            InvestigationQuestion question,
            int index,
            int total)
        {
            if (definition == null || question == null)
            {
                Hide();
                return;
            }

            _name.text = definition.InspectorName;
            _role.text = definition.InspectorRole;
            _progress.text = "PERTANYAAN " + (index + 1) + " / " + total;
            _opening.text = index == 0 ? definition.OpeningText : string.Empty;
            _opening.gameObject.SetActive(index == 0 && !string.IsNullOrEmpty(definition.OpeningText));
            _question.text = question.Text;
            SetQuestionOffset(_opening.gameObject.activeSelf);

            BuildAnswers(question);
            _questionState.SetActive(true);
            _narrationState.SetActive(false);
            _resultState.SetActive(false);
            _root.SetActive(true);
        }

        public void BeginDialogue(InvestigationDefinition definition, int index, int total)
        {
            if (definition == null)
            {
                Hide();
                return;
            }

            _name.text = definition.InspectorName;
            _role.text = definition.InspectorRole;
            _progress.text = "PERTANYAAN " + (index + 1) + " / " + total;
            _opening.text = string.Empty;
            _opening.gameObject.SetActive(false);
            _question.text = string.Empty;
            SetQuestionOffset(false);

            ClearAnswers();
            _questionState.SetActive(true);
            _narrationState.SetActive(false);
            _resultState.SetActive(false);
            _root.SetActive(true);
        }

        public void ShowDialogueLine(string text)
        {
            _question.text = text ?? string.Empty;
        }

        public void ShowOptions(IReadOnlyList<InspectorOption> options)
        {
            ClearAnswers();

            if (options == null)
            {
                return;
            }

            for (var i = 0; i < options.Count; i++)
            {
                CreateAnswerButton(options[i].AnswerId, options[i].Text, i);
            }
        }

        public void BeginNarration(InvestigationDefinition definition, string phase)
        {
            if (definition == null)
            {
                Hide();
                return;
            }

            _name.text = definition.InspectorName;
            _role.text = definition.InspectorRole;
            _progress.text = string.IsNullOrEmpty(phase) ? string.Empty : phase;
            _opening.text = string.Empty;
            _opening.gameObject.SetActive(false);
            _question.text = string.Empty;
            _narration.text = string.Empty;

            ClearAnswers();
            _questionState.SetActive(false);
            _narrationState.SetActive(true);
            _resultState.SetActive(false);
            _root.SetActive(true);
        }

        public void ShowNarrationLine(string text)
        {
            _narration.text = text ?? string.Empty;
        }

        public void ShowResult(bool arrested, string reason, int questionsAnswered, int total)
        {
            _progress.text = "SELESAI";
            _questionState.SetActive(false);
            _narrationState.SetActive(false);
            _resultState.SetActive(true);
            _resultTitle.color = arrested ? AccentColor : GoldColor;
            _resultTitle.text = arrested ? "DITANGKAP" : "INTEROGASI SELESAI";
            _resultBody.text = BuildResultBody(arrested, reason, questionsAnswered, total);
            _root.SetActive(true);
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }

            ClearAnswers();
        }

        private void Build()
        {
            _serif = OverlayFactory.ResolveFont(_skin.noirSerif != null ? _skin.noirSerif : _skin.sans);
            _serifBold = OverlayFactory.ResolveFont(_skin.noirSerifBold != null ? _skin.noirSerifBold : _skin.sansBold);
            _serifItalic = OverlayFactory.ResolveFont(_skin.noirSerifItalic != null ? _skin.noirSerifItalic : _serif);
            _mono = OverlayFactory.ResolveFont(_skin.noirMono != null ? _skin.noirMono : _skin.sans);
            _monoBold = OverlayFactory.ResolveFont(_skin.noirMonoBold != null ? _skin.noirMonoBold : _skin.sansBold);

            var panelSprite = _skin.investigationPanel != null
                ? _skin.investigationPanel
                : (_skin.noirPanel != null ? _skin.noirPanel : _skin.panel);
            var nameplateSprite = _skin.investigationNameplate != null
                ? _skin.investigationNameplate
                : (_skin.noirNameplate != null ? _skin.noirNameplate : _skin.button);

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

            var shade = OverlayFactory.NewImage(_root.transform, "BottomShade", ShadeColor, null);
            shade.raycastTarget = false;
            Place(shade.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 620f));

            var panelBack = OverlayFactory.NewImage(_root.transform, "PanelBack", new Color(0.008f, 0.010f, 0.012f, 0.98f), null);
            panelBack.raycastTarget = false;
            Place(panelBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(1480f, 420f));

            var panel = OverlayFactory.NewImage(_root.transform, "Panel", panelSprite != null ? Color.white : PanelColor, panelSprite);
            panel.pixelsPerUnitMultiplier = panelSprite != null ? 1.75f : 1f;
            Place(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(1480f, 420f));

            BuildPortrait(panel.transform);

            var namePlate = OverlayFactory.NewImage(panel.transform, "NamePlate", Color.white, nameplateSprite);
            Place(namePlate.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(340f, -4f), new Vector2(360f, 51f));

            _name = OverlayFactory.NewText(namePlate.transform, "Name", string.Empty, 24, FontStyle.Bold, TextAnchor.MiddleLeft, _serifBold, NameText);
            _name.raycastTarget = false;
            Place(_name.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-44f, -10f));

            _role = AddText(panel.transform, "Role", string.Empty, 14, FontStyle.Normal, TextAnchor.MiddleLeft, _mono, MutedColor, 364f, -62f, 520f, 20f);
            _role.raycastTarget = false;

            _progress = OverlayFactory.NewText(panel.transform, "Progress", string.Empty, 15, FontStyle.Bold, TextAnchor.MiddleRight, _monoBold, GoldColor);
            _progress.raycastTarget = false;
            Place(_progress.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-32f, -26f), new Vector2(380f, 24f));

            var divider = OverlayFactory.NewImage(panel.transform, "Divider", DividerColor, null);
            divider.raycastTarget = false;
            Place(divider.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(160f, -96f), new Vector2(-408f, 1f));

            _questionState = CreateState(panel.transform, "QuestionState");
            _opening = AddStretchText(_questionState.transform, "Opening", string.Empty, 15, FontStyle.Italic, TextAnchor.UpperLeft, _serifItalic, MutedColor, 364f, 106f, 44f, 28f);
            _opening.raycastTarget = false;
            _question = AddStretchText(_questionState.transform, "Question", string.Empty, 27, FontStyle.Normal, TextAnchor.UpperLeft, _serif, TextColor, 364f, 112f, 44f, 104f);
            _question.lineSpacing = 1.20f;
            _question.raycastTarget = false;

            var answerHost = new GameObject("Answers", typeof(RectTransform));
            answerHost.transform.SetParent(_questionState.transform, false);
            _answerRoot = answerHost.GetComponent<RectTransform>();
            Place(_answerRoot, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(160f, -226f), new Vector2(-408f, 178f));

            _narrationState = CreateState(panel.transform, "NarrationState");
            _narration = AddStretchText(_narrationState.transform, "Narration", string.Empty, 25, FontStyle.Normal, TextAnchor.UpperLeft, _serif, BodyColor, 364f, 118f, 44f, 200f);
            _narration.lineSpacing = 1.22f;
            _narration.raycastTarget = false;
            CreateActionButton(_narrationState.transform, "Continue", "LANJUT", () => ContinueRequested?.Invoke());

            _resultState = CreateState(panel.transform, "ResultState");
            _resultTitle = AddStretchText(_resultState.transform, "ResultTitle", string.Empty, 30, FontStyle.Bold, TextAnchor.MiddleLeft, _serifBold, GoldColor, 364f, 118f, 44f, 44f);
            _resultTitle.raycastTarget = false;
            _resultBody = AddStretchText(_resultState.transform, "ResultBody", string.Empty, 20, FontStyle.Normal, TextAnchor.UpperLeft, _serif, BodyColor, 364f, 172f, 44f, 150f);
            _resultBody.lineSpacing = 1.20f;
            _resultBody.raycastTarget = false;
            CreateActionButton(_resultState.transform, "Close", "TUTUP", () => CloseRequested?.Invoke());

            _root.SetActive(false);
        }

        private void BuildPortrait(Transform panel)
        {
            var portraitRect = new Vector2(300f, 375f);
            var portraitPosition = new Vector2(24f, 24f);

            var portraitHost = new GameObject("Portrait", typeof(RectTransform), typeof(RawImage));
            portraitHost.transform.SetParent(panel, false);
            _portrait = portraitHost.GetComponent<RawImage>();
            _portrait.color = Color.white;
            _portrait.raycastTarget = false;
            _portrait.enabled = false;
            Place(_portrait.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, portraitPosition, portraitRect);

            _portraitFallback = OverlayFactory.NewText(panel, "Initials", "IB", 64, FontStyle.Bold, TextAnchor.MiddleCenter, _serifBold, new Color(0.945f, 0.929f, 0.867f, 0.18f));
            _portraitFallback.raycastTarget = false;
            Place(_portraitFallback.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, portraitPosition, portraitRect);

            var portraitRule = OverlayFactory.NewImage(panel, "PortraitRule", GoldColor, null);
            portraitRule.raycastTarget = false;
            Place(portraitRule.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(24f, 15f), new Vector2(300f, 3f));
        }

        private static GameObject CreateState(Transform parent, string name)
        {
            var state = new GameObject(name, typeof(RectTransform));
            state.transform.SetParent(parent, false);
            OverlayFactory.Stretch(state.GetComponent<RectTransform>());
            return state;
        }

        private void SetQuestionOffset(bool withOpening)
        {
            var rect = _question.rectTransform;
            rect.anchoredPosition = new Vector2(160f, withOpening ? -146f : -112f);
            rect.sizeDelta = new Vector2(-408f, withOpening ? 72f : 104f);
        }

        private void BuildAnswers(InvestigationQuestion question)
        {
            ClearAnswers();

            var answers = question != null ? question.Answers : null;
            if (answers == null)
            {
                return;
            }

            for (var i = 0; i < answers.Length; i++)
            {
                var answer = answers[i];
                if (answer == null)
                {
                    continue;
                }

                CreateAnswerButton(answer.Id, answer.Text, i);
            }
        }

        private void CreateAnswerButton(string answerId, string text, int index)
        {
            var sprite = _skin.investigationButton != null
                ? _skin.investigationButton
                : (_skin.noirButton != null ? _skin.noirButton : _skin.button);
            var background = OverlayFactory.NewImage(_answerRoot, "Answer_" + index, sprite != null ? Color.white : LegacyChoiceColor, sprite);
            Place(
                background.rectTransform,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -index * 62f),
                new Vector2(0f, 54f));
            background.pixelsPerUnitMultiplier = sprite != null ? 1.4f : 1f;

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.selectedColor = PaperHover;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            var label = OverlayFactory.NewText(
                background.transform,
                "Label",
                text,
                20,
                FontStyle.Normal,
                TextAnchor.MiddleLeft,
                _serif,
                sprite != null ? TextColor : ChoiceText);
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            Place(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-44f, -8f));

            button.onClick.AddListener(() => AnswerRequested?.Invoke(answerId));
            _answerButtons.Add(background.gameObject);
        }

        private void CreateActionButton(Transform parent, string name, string labelText, Action onClick)
        {
            var sprite = _skin.investigationButton != null
                ? _skin.investigationButton
                : (_skin.noirButton != null ? _skin.noirButton : _skin.button);
            var background = OverlayFactory.NewImage(parent, name, sprite != null ? Color.white : GoldColor, sprite);
            background.pixelsPerUnitMultiplier = sprite != null ? 1.4f : 1f;
            Place(background.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-36f, 28f), new Vector2(196f, 48f));

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = PaperHover;
            colors.pressedColor = PaperPressed;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.onClick.AddListener(() => onClick?.Invoke());

            var label = OverlayFactory.NewText(background.transform, "Label", labelText, 18, FontStyle.Bold, TextAnchor.MiddleCenter, _monoBold, sprite != null ? TextColor : ChoiceText);
            label.raycastTarget = false;
            OverlayFactory.Stretch(label.rectTransform);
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
        }

        private static string BuildResultBody(bool arrested, string reason, int questionsAnswered, int total)
        {
            var builder = new StringBuilder();
            if (arrested)
            {
                builder.AppendLine("Inspektur menghentikan interogasi dan memerintahkan penangkapan.");
                if (!string.IsNullOrEmpty(reason))
                {
                    builder.AppendLine(reason);
                }
            }
            else
            {
                builder.AppendLine("Semua pertanyaan selesai. Inspektur menutup buku catatannya.");
                builder.AppendLine("Pertanyaan terjawab: " + Mathf.Clamp(questionsAnswered, 0, total) + " / " + total);
            }

            return builder.ToString();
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
