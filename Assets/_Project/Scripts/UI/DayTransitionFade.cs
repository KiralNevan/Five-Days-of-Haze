using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class DayTransitionFade : MonoBehaviour
    {
        private static readonly Color BackdropColor = new Color(0.045f, 0.038f, 0.032f, 1f);
        private static readonly Color DayTitleColor = new Color(0.955f, 0.925f, 0.855f, 1f);
        private static readonly Color SubtitleColor = new Color(0.840f, 0.720f, 0.480f, 0.95f);

        private GameObject _root;
        private CanvasGroup _group;
        private Text _dayTitle;
        private Text _dateSubtitle;
        private Coroutine _routine;

        public bool IsTransitioning => _routine != null;

        public static DayTransitionFade Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("DayTransitionFade").AddComponent<DayTransitionFade>();
            host.transform.SetParent(parent, false);
            host.Build(skin);
            return host;
        }

        public void Play(int nextDay, Action onMidpoint)
        {
            if (_root == null)
            {
                onMidpoint?.Invoke();
                return;
            }

            if (_routine != null)
            {
                StopCoroutine(_routine);
            }

            int safeDay = Mathf.Clamp(nextDay, 1, 5);
            if (_dayTitle != null)
            {
                _dayTitle.text = "HARI " + safeDay;
            }

            if (_dateSubtitle != null)
            {
                _dateSubtitle.text = SipdDemoData.FormatCampaignDate(safeDay) + "   •   09:00 WIB";
            }

            _root.SetActive(true);
            _routine = StartCoroutine(RunTransition(onMidpoint));
        }

        private void Build(OverlaySkin skin)
        {
            skin ??= new OverlaySkin();
            var serif = skin.noirSerif != null ? skin.noirSerif : OfficeDocumentTheme.GetTimesRegular(transform);
            var serifBold = skin.noirSerifBold != null ? skin.noirSerifBold : OfficeDocumentTheme.GetTimesBold(transform);
            Font bodyFont = OverlayFactory.ResolveFont(serif != null ? serif : skin.sans);
            Font boldFont = OverlayFactory.ResolveFont(serifBold != null ? serifBold : skin.sansBold);

            _root = new GameObject("DayTransitionCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 275;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _group = _root.AddComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.blocksRaycasts = true;

            var bg = OverlayFactory.NewImage(_root.transform, "Veil", BackdropColor, null);
            bg.raycastTarget = true;
            OverlayFactory.Stretch(bg.rectTransform);

            _dayTitle = OverlayFactory.NewText(_root.transform, "DayTitle", "HARI 2", 54, FontStyle.Bold, TextAnchor.MiddleCenter, boldFont, DayTitleColor);
            var titleRt = _dayTitle.rectTransform;
            titleRt.anchorMin = new Vector2(0.5f, 0.5f);
            titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.pivot = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0f, 20f);
            titleRt.sizeDelta = new Vector2(760f, 70f);

            _dateSubtitle = OverlayFactory.NewText(_root.transform, "DateSubtitle", string.Empty, 22, FontStyle.Italic, TextAnchor.MiddleCenter, bodyFont, SubtitleColor);
            var subRt = _dateSubtitle.rectTransform;
            subRt.anchorMin = new Vector2(0.5f, 0.5f);
            subRt.anchorMax = new Vector2(0.5f, 0.5f);
            subRt.pivot = new Vector2(0.5f, 0.5f);
            subRt.anchoredPosition = new Vector2(0f, -34f);
            subRt.sizeDelta = new Vector2(760f, 40f);

            _root.SetActive(false);
        }

        private IEnumerator RunTransition(Action onMidpoint)
        {
            const float fadeIn = 0.28f;
            const float hold = 0.62f;
            const float fadeOut = 0.42f;

            float elapsed = 0f;
            _group.blocksRaycasts = true;
            while (elapsed < fadeIn)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.Clamp01(elapsed / fadeIn);
                yield return null;
            }

            _group.alpha = 1f;
            onMidpoint?.Invoke();

            yield return new WaitForSecondsRealtime(hold);

            elapsed = 0f;
            _group.blocksRaycasts = false;
            while (elapsed < fadeOut)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = 1f - Mathf.Clamp01(elapsed / fadeOut);
                yield return null;
            }

            _group.alpha = 0f;
            _root.SetActive(false);
            _routine = null;
        }
    }
}
