using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class PauseMenuView : MonoBehaviour
    {
        private static readonly Color DimColor = new Color(0.020f, 0.016f, 0.012f, 0.82f);

        private GameObject _root;
        private OverlaySkin _skin;
        private FirstPersonController _player;
        private GameSession _session;
        private Text _meta;

        public bool IsOpen { get; private set; }

        public static PauseMenuView Attach(
            Transform parent,
            OverlaySkin skin,
            FirstPersonController player,
            GameSession session)
        {
            var host = new GameObject("PauseMenuView").AddComponent<PauseMenuView>();
            host.transform.SetParent(parent, false);
            host._skin = skin ?? new OverlaySkin();
            host._player = player;
            host._session = session;
            host.Build();
            return host;
        }

        public void Toggle()
        {
            if (IsOpen)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        public void Show()
        {
            if (IsOpen || _root == null)
            {
                return;
            }

            IsOpen = true;
            RefreshMeta();
            _root.SetActive(true);
            Time.timeScale = 0f;
            AudioListener.pause = true;
            _session?.Clock.Pause();
            _player?.SetPaused(true);

            if (_player == null)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void Hide()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            if (_root != null)
            {
                _root.SetActive(false);
            }

            Time.timeScale = 1f;
            AudioListener.pause = false;
            _session?.Clock.Resume();
            _player?.SetPaused(false);
        }

        private void OnDestroy()
        {
            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }

            AudioListener.pause = false;
        }

        private void Build()
        {
            OfficeHudPaperTheme.ResolveFonts(transform, out var mono, out var monoBold, out var serifBold);
            mono = mono != null ? mono : _skin.noirMono;
            monoBold = monoBold != null ? monoBold : _skin.noirMonoBold;
            serifBold = serifBold != null ? serifBold : _skin.noirSerifBold;
            var monoFont = OverlayFactory.ResolveFont(mono);
            var monoBoldFont = OverlayFactory.ResolveFont(monoBold != null ? monoBold : mono);
            var serifFont = OverlayFactory.ResolveFont(serifBold != null ? serifBold : mono);

            _root = new GameObject(
                "PauseCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 270;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var dim = OverlayFactory.NewImage(_root.transform, "Dim", DimColor, null);
            OverlayFactory.Stretch(dim.rectTransform);

            var paper = OverlayFactory.NewImage(
                _root.transform,
                "PausePaper",
                OfficeHudPaperTheme.PaperAgedMemo,
                OfficeHudPaperTheme.GetOrCreateAgedPaperSprite());
            paper.type = Image.Type.Simple;
            OverlayFactory.Center(paper.rectTransform, new Vector2(860f, 500f));

            var outline = paper.gameObject.AddComponent<Outline>();
            outline.effectColor = OfficeHudPaperTheme.InkBorder;
            outline.effectDistance = new Vector2(1.25f, -1.25f);
            outline.useGraphicAlpha = true;

            var shadow = paper.gameObject.AddComponent<Shadow>();
            shadow.effectColor = OfficeHudPaperTheme.PaperShadow;
            shadow.effectDistance = new Vector2(5f, -6f);
            shadow.useGraphicAlpha = false;

            var header = OverlayFactory.NewText(
                paper.transform,
                "Header",
                "POSKO BTT  \u2022  LEMBAR JEDA",
                11,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                monoBoldFont,
                OfficeHudPaperTheme.InkMuted);
            PlaceTopLeft(header.rectTransform, new Vector2(36f, -20f), new Vector2(520f, 18f));

            var title = OverlayFactory.NewText(
                paper.transform,
                "Title",
                "JEDA",
                34,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                monoBoldFont,
                OfficeHudPaperTheme.InkDark);
            PlaceTopLeft(title.rectTransform, new Vector2(36f, -42f), new Vector2(520f, 42f));

            AddStampBadge(paper.transform, "DITAHAN", monoBoldFont);

            AddDashedRule(paper.transform, -104f, 788f, 30);

            _meta = OverlayFactory.NewText(
                paper.transform,
                "Meta",
                string.Empty,
                12,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                monoBoldFont,
                OfficeHudPaperTheme.StampNavy);
            PlaceTopLeft(_meta.rectTransform, new Vector2(36f, -124f), new Vector2(788f, 18f));

            var body = OverlayFactory.NewText(
                paper.transform,
                "Body",
                "Permainan dihentikan sementara. Tekan ESC untuk melanjutkan.",
                14,
                FontStyle.Normal,
                TextAnchor.UpperLeft,
                serifFont,
                OfficeHudPaperTheme.InkMuted);
            PlaceTopLeft(body.rectTransform, new Vector2(36f, -154f), new Vector2(788f, 44f));

            var actionLabel = OverlayFactory.NewText(
                paper.transform,
                "ActionLabel",
                "TINDAKAN",
                11,
                FontStyle.Bold,
                TextAnchor.UpperLeft,
                monoBoldFont,
                OfficeHudPaperTheme.InkMuted);
            PlaceTopLeft(actionLabel.rectTransform, new Vector2(36f, -218f), new Vector2(300f, 18f));

            var resume = NewStampButton(
                paper.transform,
                "Resume",
                "LANJUTKAN",
                OfficeHudPaperTheme.StampGreen,
                monoBoldFont,
                160f);
            var mainMenu = NewStampButton(
                paper.transform,
                "MainMenu",
                "MENU UTAMA",
                OfficeHudPaperTheme.StampOchre,
                monoBoldFont,
                96f);
            var quit = NewStampButton(
                paper.transform,
                "Quit",
                "KELUAR",
                OfficeHudPaperTheme.StampRed,
                monoBoldFont,
                32f);

            resume.onClick.AddListener(Hide);
            mainMenu.onClick.AddListener(GoToMainMenu);
            quit.onClick.AddListener(QuitGame);

            RefreshMeta();
            _root.SetActive(false);
        }

        private void RefreshMeta()
        {
            if (_meta == null || _session == null)
            {
                return;
            }

            var clock = _session.Clock;
            _meta.text = "HARI " + clock.Day + " / 5   \u2022   " +
                         clock.Hour.ToString("00") + ":" + clock.Minute.ToString("00") + " WIB   \u2022   RUANG 304";
        }

        private static void AddStampBadge(Transform parent, string text, Font font)
        {
            var image = OverlayFactory.NewImage(
                parent,
                "Stamp_Jeda",
                new Color(
                    OfficeHudPaperTheme.StampRed.r,
                    OfficeHudPaperTheme.StampRed.g,
                    OfficeHudPaperTheme.StampRed.b,
                    0.14f),
                null);
            PlaceTopRight(image.rectTransform, new Vector2(-36f, -28f), new Vector2(116f, 28f));
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -4f);
            image.raycastTarget = false;

            var outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = OfficeHudPaperTheme.StampRed;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;

            var label = OverlayFactory.NewText(
                image.transform,
                "Label",
                text,
                11,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                font,
                OfficeHudPaperTheme.StampRed);
            OverlayFactory.Stretch(label.rectTransform);
        }

        private static void AddDashedRule(Transform parent, float y, float width, int dashes)
        {
            var stride = width / dashes;
            for (var i = 0; i < dashes; i++)
            {
                var dash = OverlayFactory.NewImage(parent, "Rule_" + i, OfficeHudPaperTheme.InkRule, null);
                dash.raycastTarget = false;
                var rect = dash.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(-width * 0.5f + stride * i, y);
                rect.sizeDelta = new Vector2(Mathf.Max(4f, stride * 0.55f), 1f);
            }
        }

        private static Button NewStampButton(
            Transform parent,
            string name,
            string label,
            Color stamp,
            Font font,
            float y)
        {
            var image = OverlayFactory.NewImage(parent, name, new Color(stamp.r, stamp.g, stamp.b, 0.16f), null);
            var rect = image.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(420f, 50f);

            var outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = stamp;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;

            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.94f, 0.84f, 1f);
            colors.pressedColor = new Color(0.82f, 0.76f, 0.68f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;

            var text = OverlayFactory.NewText(
                image.transform,
                "Label",
                label,
                16,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                font,
                stamp);
            OverlayFactory.Stretch(text.rectTransform);
            return button;
        }

        private static void PlaceTopLeft(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void PlaceTopRight(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private void GoToMainMenu()
        {
            IsOpen = false;
            if (_root != null)
            {
                _root.SetActive(false);
            }

            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene("MainMenu");
        }

        private void QuitGame()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
