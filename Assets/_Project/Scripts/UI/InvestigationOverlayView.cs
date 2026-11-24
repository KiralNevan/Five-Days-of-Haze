using System;
using System.Collections;
using FiveDaysOfHaze.Investigation;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class InvestigationOverlayView : MonoBehaviour
    {
        private GameObject _root;
        private CanvasGroup _group;
        private Text _title;
        private Text _progress;
        private Text _body;
        private Button[] _answers;
        private Text[] _answerLabels;
        private Action<string> _answerRequested;
        private Coroutine _fade;

        public static InvestigationOverlayView Attach(
            Transform parent,
            OverlaySkin skin,
            Action<string> answerRequested)
        {
            var host = new GameObject("InvestigationOverlayView").AddComponent<InvestigationOverlayView>();
            host.transform.SetParent(parent, false);
            host._answerRequested = answerRequested;
            host.Build(skin);
            return host;
        }

        public void Show(InvestigationSystem system)
        {
            var question = system != null ? system.CurrentQuestion : null;
            var definition = system != null ? system.Definition : null;
            if (question == null || definition == null)
            {
                Debug.LogError("Cannot show the investigation overlay without an active question.", this);
                return;
            }

            if (!_root.activeSelf)
            {
                _root.SetActive(true);
                _group.alpha = 0f;
                _fade = StartCoroutine(FadeIn());
            }

            _title.text = definition.InspectorName + "  •  " + definition.InspectorRole;
            _progress.text = "INTEROGASI  " + (system.CurrentIndex + 1) + "/" + definition.Questions.Length;
            _body.text = (system.CurrentIndex == 0 ? definition.OpeningText + "\n\n" : string.Empty) + question.Text;

            var answers = question.Answers;
            for (var i = 0; i < _answers.Length; i++)
            {
                var answer = answers != null && i < answers.Length ? answers[i] : null;
                _answers[i].gameObject.SetActive(answer != null);
                _answers[i].interactable = answer != null;
                if (answer != null)
                {
                    _answerLabels[i].text = answer.Text;
                    var answerId = answer.Id;
                    _answers[i].onClick.RemoveAllListeners();
                    _answers[i].onClick.AddListener(() => _answerRequested?.Invoke(answerId));
                }
            }
        }

        public void Hide()
        {
            if (_fade != null)
            {
                StopCoroutine(_fade);
                _fade = null;
            }

            if (_root != null)
            {
                _root.SetActive(false);
                _group.alpha = 0f;
            }
        }

        private void Build(OverlaySkin skin)
        {
            var canvasObject = new GameObject("InvestigationCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            _root = canvasObject;
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 240;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _group = canvasObject.AddComponent<CanvasGroup>();

            var dim = OverlayFactory.NewImage(canvasObject.transform, "Dim", new Color(0.01f, 0.02f, 0.04f, 0.72f), null);
            OverlayFactory.Stretch(dim.rectTransform);
            dim.raycastTarget = true;

            var panel = OverlayFactory.NewImage(canvasObject.transform, "InspectorPanel", new Color(0.94f, 0.93f, 0.89f, 1f), skin != null ? skin.panel : null);
            OverlayFactory.Center(panel.rectTransform, new Vector2(920f, 620f));

            var font = OverlayFactory.ResolveFont(skin != null ? skin.sans : null);
            var bold = OverlayFactory.ResolveFont(skin != null ? skin.sansBold : null);
            _progress = OverlayFactory.NewText(panel.transform, "Progress", string.Empty, 15, FontStyle.Bold, TextAnchor.MiddleLeft, bold, new Color(0.66f, 0.16f, 0.12f, 1f));
            Place(_progress.rectTransform, 42f, -32f, 820f, 30f);

            _title = OverlayFactory.NewText(panel.transform, "InspectorName", string.Empty, 24, FontStyle.Bold, TextAnchor.MiddleLeft, bold, new Color(0.08f, 0.12f, 0.19f, 1f));
            Place(_title.rectTransform, 42f, -70f, 820f, 42f);

            _body = OverlayFactory.NewText(panel.transform, "Question", string.Empty, 19, FontStyle.Normal, TextAnchor.UpperLeft, font, new Color(0.12f, 0.15f, 0.2f, 1f));
            Place(_body.rectTransform, 42f, -126f, 820f, 150f);
            _body.lineSpacing = 1.15f;

            _answers = new Button[3];
            _answerLabels = new Text[3];
            for (var i = 0; i < _answers.Length; i++)
            {
                var index = i;
                var button = OverlayFactory.NewButton(
                    panel.transform,
                    "Answer_" + (i + 1),
                    new Color(0.08f, 0.22f, 0.38f, 1f),
                    bold,
                    skin != null ? skin.button : null,
                    out var label);
                var rect = (RectTransform)button.transform;
                Place(rect, 42f, -300f - i * 86f, 820f, 68f);
                label.fontSize = 17;
                label.alignment = TextAnchor.MiddleLeft;
                label.color = Color.white;
                label.rectTransform.offsetMin = new Vector2(20f, 8f);
                label.rectTransform.offsetMax = new Vector2(-20f, -8f);
                button.onClick.AddListener(() => _answerRequested?.Invoke(string.Empty));
                button.gameObject.SetActive(false);
                _answers[index] = button;
                _answerLabels[index] = label;
            }

            _root.SetActive(false);
        }

        private IEnumerator FadeIn()
        {
            const float duration = 0.18f;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }

            _group.alpha = 1f;
            _fade = null;
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
