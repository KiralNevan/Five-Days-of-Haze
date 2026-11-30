using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class MeetingView : MonoBehaviour
    {
        private static readonly Color WindowColor = new Color(0.055f, 0.072f, 0.095f, 0.995f);
        private static readonly Color PanelColor = new Color(0.075f, 0.098f, 0.128f, 0.98f);
        private static readonly Color BorderColor = new Color(0.760f, 0.630f, 0.380f, 0.34f);
        private static readonly Color AccentColor = new Color(0.840f, 0.360f, 0.260f, 1f);
        private static readonly Color TextColor = new Color(0.945f, 0.930f, 0.895f, 1f);
        private static readonly Color BodyColor = new Color(0.820f, 0.840f, 0.875f, 1f);
        private static readonly Color MutedColor = new Color(0.560f, 0.610f, 0.670f, 1f);
        private static readonly Color ChoiceColor = new Color(0.105f, 0.145f, 0.195f, 1f);
        private static readonly Color ChoiceHighlight = new Color(0.150f, 0.205f, 0.275f, 1f);
        private static readonly Color ChoicePressed = new Color(0.085f, 0.120f, 0.165f, 1f);

        private readonly List<GameObject> _choiceButtons = new List<GameObject>();

        private OverlaySkin _skin;
        private GameObject _root;
        private RectTransform _choiceRoot;
        private GameObject _resultRoot;
        private Text _title;
        private Text _subtitle;
        private Text _participants;
        private Text _agenda;
        private Text _context;
        private Text _minutes;
        private Text _footer;
        private Font _font;
        private Font _bold;
        private int _resultShownFrame;

        public event Action<int> ChoiceRequested;

        public event Action CloseRequested;

        public bool IsVisible => _root != null && _root.activeSelf;

        public static MeetingView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("MeetingView").AddComponent<MeetingView>();
            host.transform.SetParent(parent, false);
            host._skin = skin ?? new OverlaySkin();
            host.Build();
            return host;
        }

        public void Show(MeetingDefinition meeting)
        {
            if (meeting == null || _root == null)
            {
                Hide();
                return;
            }

            _title.text = meeting.Title;
            _subtitle.text = FormatMinute(meeting.StartMinute) + " WIB  \u2022  " + meeting.Location;
            _participants.text = BulletList(meeting.Participants);
            _agenda.text = NumberedList(meeting.Agenda);
            _context.text = meeting.ContextText;
            _footer.text = "Jam kantor tetap berjalan selama rapat  \u2022  Pilih satu keputusan untuk melanjutkan.";

            ClearChoices();
            var choices = meeting.Choices;
            if (choices != null)
            {
                for (var i = 0; i < choices.Length; i++)
                {
                    if (choices[i] != null)
                    {
                        CreateChoiceButton(choices[i], i);
                    }
                }
            }

            _choiceRoot.gameObject.SetActive(true);
            _resultRoot.SetActive(false);
            _root.SetActive(true);
        }

        public void ShowResult(string responseText)
        {
            if (_root == null)
            {
                return;
            }

            _choiceRoot.gameObject.SetActive(false);
            _resultRoot.SetActive(true);
            _resultShownFrame = Time.frameCount;
            _minutes.text = responseText;
            _footer.text = "Keputusan tercatat  \u2022  Klik Tutup Rapat atau tekan E untuk melanjutkan.";
        }

        public void Resume()
        {
            if (_root != null)
            {
                _root.SetActive(true);
                _resultShownFrame = Time.frameCount;
            }
        }

        private void Update()
        {
            if (!IsVisible || _resultRoot == null || !_resultRoot.activeSelf || Time.frameCount <= _resultShownFrame)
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
                CloseRequested?.Invoke();
            }
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void Build()
        {
            _font = OverlayFactory.ResolveFont(_skin.sans);
            _bold = OverlayFactory.ResolveFont(_skin.sansBold);

            _root = new GameObject("MeetingCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 215;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var dim = OverlayFactory.NewImage(_root.transform, "Dim", new Color(0.008f, 0.012f, 0.020f, 0.94f), null);
            OverlayFactory.Stretch(dim.rectTransform);

            var window = OverlayFactory.NewImage(_root.transform, "Window", WindowColor, _skin.panel);
            OverlayFactory.Center(window.rectTransform, new Vector2(1260f, 760f));

            if (_skin.panelOutline != null)
            {
                var border = OverlayFactory.NewImage(window.transform, "Border", BorderColor, _skin.panelOutline);
                border.raycastTarget = false;
                OverlayFactory.Stretch(border.rectTransform);
            }

            var accent = OverlayFactory.NewImage(window.transform, "Accent", AccentColor, _skin.bar);
            accent.raycastTarget = false;
            var accentRect = accent.rectTransform;
            accentRect.anchorMin = new Vector2(0f, 1f);
            accentRect.anchorMax = new Vector2(1f, 1f);
            accentRect.pivot = new Vector2(0.5f, 1f);
            accentRect.anchoredPosition = Vector2.zero;
            accentRect.sizeDelta = new Vector2(0f, 8f);

            _title = AddText(window.transform, "Title", string.Empty, 30, FontStyle.Bold, TextAnchor.MiddleLeft, _bold, TextColor, 44f, -32f, 760f, 52f);
            _subtitle = AddText(window.transform, "Subtitle", string.Empty, 14, FontStyle.Normal, TextAnchor.MiddleLeft, _font, MutedColor, 44f, -86f, 900f, 26f);

            var divider = OverlayFactory.NewImage(window.transform, "Divider", new Color(0.760f, 0.630f, 0.380f, 0.22f), null);
            divider.raycastTarget = false;
            Place(divider.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(44f, -122f), new Vector2(-88f, 1f));

            AddText(window.transform, "ParticipantsLabel", "PESERTA", 13, FontStyle.Bold, TextAnchor.MiddleLeft, _bold, AccentColor, 44f, -144f, 700f, 20f);
            _participants = AddText(window.transform, "Participants", string.Empty, 14, FontStyle.Normal, TextAnchor.UpperLeft, _font, BodyColor, 44f, -170f, 700f, 86f);

            AddText(window.transform, "AgendaLabel", "AGENDA RAPAT", 13, FontStyle.Bold, TextAnchor.MiddleLeft, _bold, AccentColor, 44f, -266f, 700f, 20f);
            _agenda = AddText(window.transform, "Agenda", string.Empty, 14, FontStyle.Normal, TextAnchor.UpperLeft, _font, BodyColor, 44f, -292f, 700f, 122f);

            AddText(window.transform, "ContextLabel", "SITUASI", 13, FontStyle.Bold, TextAnchor.MiddleLeft, _bold, AccentColor, 44f, -426f, 700f, 20f);
            _context = AddText(window.transform, "Context", string.Empty, 14, FontStyle.Normal, TextAnchor.UpperLeft, _font, BodyColor, 44f, -452f, 700f, 180f);

            var panel = OverlayFactory.NewImage(window.transform, "DecisionPanel", PanelColor, _skin.panel);
            Place(panel.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-44f, -140f), new Vector2(400f, 540f));

            AddText(panel.transform, "DecisionLabel", "KEPUTUSAN ARYA", 13, FontStyle.Bold, TextAnchor.MiddleLeft, _bold, AccentColor, 20f, -18f, 360f, 20f);

            var choiceRoot = new GameObject("Choices", typeof(RectTransform));
            choiceRoot.transform.SetParent(panel.transform, false);
            _choiceRoot = choiceRoot.GetComponent<RectTransform>();
            Place(_choiceRoot, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(-32f, 460f));

            var resultRoot = new GameObject("Result", typeof(RectTransform));
            resultRoot.transform.SetParent(panel.transform, false);
            _resultRoot = resultRoot;
            var resultRect = resultRoot.GetComponent<RectTransform>();
            Place(resultRect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(-32f, 460f));

            AddText(resultRoot.transform, "MinutesLabel", "NOTULEN RAPAT", 12, FontStyle.Bold, TextAnchor.MiddleLeft, _bold, AccentColor, 4f, -4f, 360f, 18f);
            _minutes = AddText(resultRoot.transform, "Minutes", string.Empty, 14, FontStyle.Normal, TextAnchor.UpperLeft, _font, BodyColor, 4f, -30f, 360f, 330f);
            _minutes.lineSpacing = 1.12f;
            CreateCloseButton(resultRoot.transform);

            _footer = AddText(window.transform, "Footer", string.Empty, 12, FontStyle.Normal, TextAnchor.MiddleLeft, _font, MutedColor, 44f, 34f, 1172f, 22f);
            var footerRect = _footer.rectTransform;
            footerRect.anchorMin = new Vector2(0f, 0f);
            footerRect.anchorMax = new Vector2(0f, 0f);
            footerRect.pivot = new Vector2(0f, 0f);
            footerRect.anchoredPosition = new Vector2(44f, 30f);
            footerRect.sizeDelta = new Vector2(1172f, 22f);

            _root.SetActive(false);
        }

        private void CreateChoiceButton(MeetingChoice choice, int index)
        {
            var background = OverlayFactory.NewImage(_choiceRoot, "Choice_" + index, ChoiceColor, _skin.button);
            var rect = background.rectTransform;
            Place(rect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -index * 122f), new Vector2(0f, 110f));

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = ChoiceHighlight;
            colors.pressedColor = ChoicePressed;
            colors.selectedColor = ChoiceHighlight;
            colors.colorMultiplier = 1f;
            button.colors = colors;

            var label = AddText(background.transform, "Label", choice.Label, 16, FontStyle.Bold, TextAnchor.UpperLeft, _bold, TextColor, 16f, -12f, 336f, 26f);
            label.raycastTarget = false;
            var detail = AddText(background.transform, "Detail", choice.Detail, 12, FontStyle.Normal, TextAnchor.UpperLeft, _font, BodyColor, 16f, -40f, 336f, 62f);
            detail.raycastTarget = false;

            var choiceIndex = index;
            button.onClick.AddListener(() => ChoiceRequested?.Invoke(choiceIndex));
            _choiceButtons.Add(background.gameObject);
        }

        private void CreateCloseButton(Transform parent)
        {
            var background = OverlayFactory.NewImage(parent, "Close", AccentColor, _skin.button);
            Place(background.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(0f, 48f));

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.960f, 0.500f, 0.380f, 1f);
            colors.pressedColor = new Color(0.700f, 0.270f, 0.200f, 1f);
            colors.colorMultiplier = 1f;
            button.colors = colors;
            button.onClick.AddListener(() => CloseRequested?.Invoke());

            var label = AddText(background.transform, "Label", "TUTUP RAPAT  [E]", 15, FontStyle.Bold, TextAnchor.MiddleCenter, _bold, Color.white, 0f, 0f, 0f, 0f);
            OverlayFactory.Stretch(label.rectTransform);
            label.raycastTarget = false;
        }

        private void ClearChoices()
        {
            for (var i = 0; i < _choiceButtons.Count; i++)
            {
                if (_choiceButtons[i] != null)
                {
                    Destroy(_choiceButtons[i]);
                }
            }

            _choiceButtons.Clear();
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

        private static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static string BulletList(string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return "-";
            }

            var lines = new string[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                lines[i] = "\u2022 " + values[i];
            }

            return string.Join("\n", lines);
        }

        private static string NumberedList(string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return "-";
            }

            var lines = new string[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                lines[i] = (i + 1) + ". " + values[i];
            }

            return string.Join("\n", lines);
        }

        private static string FormatMinute(int minuteOfDay)
        {
            var hour = Mathf.Clamp(minuteOfDay / 60, 0, 23);
            var minute = Mathf.Clamp(minuteOfDay % 60, 0, 59);
            return hour.ToString("00") + ":" + minute.ToString("00");
        }
    }
}
