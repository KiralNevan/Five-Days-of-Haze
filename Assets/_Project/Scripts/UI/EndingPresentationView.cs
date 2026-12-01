using System.Collections;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class EndingPresentationView : MonoBehaviour
    {
        private const string ArtworkFolder = "Endings/Artwork/";
        private const string MainMenuSceneName = "MainMenu";

        private static readonly Color PaperTab = new Color(0.790f, 0.735f, 0.628f, 0.98f);
        private static readonly Color SecondaryBtnBg = new Color(0.105f, 0.090f, 0.075f, 0.88f);
        private static readonly Color TitleColor = new Color(0.965f, 0.938f, 0.878f, 1f);
        private static readonly Color BodyColor = new Color(0.925f, 0.892f, 0.822f, 0.96f);
        private static readonly Color InkText = new Color(0.095f, 0.080f, 0.062f, 1f);
        private static readonly Color PaperHover = new Color(1.12f, 1.09f, 1.04f, 1f);
        private static readonly Color PaperPressed = new Color(0.86f, 0.82f, 0.76f, 1f);
        private static readonly Color BrassBorder = new Color(0.660f, 0.525f, 0.305f, 0.88f);
        private static readonly Color InkBorder = new Color(0.140f, 0.115f, 0.086f, 0.94f);

        private GameObject _root;
        private CanvasGroup _group;
        private RawImage _artworkImage;
        private AspectRatioFitter _artworkFitter;
        private Texture2D _gradientTexture;
        private Text _metaLabel;
        private Text _title;
        private Text _body;
        private Button _restart;
        private Text _restartLabel;
        private Button _mainMenu;
        private EndingDefinition[] _definitions;
        private GameRoot _gameRoot;
        private FirstPersonController _player;
        private Coroutine _animation;

        public bool IsVisible => _root != null && _root.activeSelf;

        public static EndingPresentationView Attach(
            Transform parent,
            OverlaySkin skin,
            GameRoot gameRoot,
            FirstPersonController player)
        {
            var host = new GameObject("EndingPresentationView").AddComponent<EndingPresentationView>();
            host.transform.SetParent(parent, false);
            host._gameRoot = gameRoot;
            host._player = player;
            host._definitions = Resources.LoadAll<EndingDefinition>("Endings");
            host.Build(skin);
            return host;
        }

        public void Show(EndingResolved result, string additionalDetails = null)
        {
            var definition = FindDefinition(result.Kind);
            if (definition == null)
            {
                Debug.LogError("Missing EndingDefinition for " + result.Kind + " in Resources/Endings.", this);
                return;
            }

            Texture2D art = Resources.Load<Texture2D>(ArtworkFolder + ArtworkNameFor(result.Kind));
            if (_artworkImage != null)
            {
                _artworkImage.texture = art;
                _artworkImage.color = art != null ? Color.white : new Color(0.05f, 0.045f, 0.04f, 1f);
                if (art != null && _artworkFitter != null && art.height > 0)
                {
                    _artworkFitter.aspectRatio = (float)art.width / art.height;
                }
            }

            _metaLabel.color = MetaColorFor(result.Kind);
            _metaLabel.text =
                "AKHIR KAMPANYE   •   KORUPSI AKHIR " + Mathf.RoundToInt(result.Corruption) + "%   •   KARHUTLA " +
                (result.ApiTertangani ? "TERTANGANI" : "BELUM TERTANGANI");
            _title.text = definition.Title.ToUpperInvariant();
            _body.text = definition.Description;
            if (!string.IsNullOrEmpty(additionalDetails))
            {
                _body.text += "\n\n" + additionalDetails;
            }

            _root.SetActive(true);
            _player?.SetModalOverlay(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (_animation != null)
            {
                StopCoroutine(_animation);
            }

            _animation = StartCoroutine(AnimateIn());
        }

        private void OnDestroy()
        {
            if (_gradientTexture != null)
            {
                Destroy(_gradientTexture);
                _gradientTexture = null;
            }
        }

        private void Build(OverlaySkin skin)
        {
            skin ??= new OverlaySkin();
            var serif = skin.noirSerif != null ? skin.noirSerif : OfficeDocumentTheme.GetTimesRegular(transform);
            var serifBold = skin.noirSerifBold != null ? skin.noirSerifBold : OfficeDocumentTheme.GetTimesBold(transform);
            Font bodyFont = OverlayFactory.ResolveFont(serif != null ? serif : skin.sans);
            Font boldFont = OverlayFactory.ResolveFont(serifBold != null ? serifBold : skin.sansBold);
            Sprite paperSprite = OfficeHudPaperTheme.GetOrCreateAgedPaperSprite();

            _root = new GameObject("EndingCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _root.transform.SetParent(transform, false);

            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 300;

            var scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _group = _root.AddComponent<CanvasGroup>();

            var bg = OverlayFactory.NewImage(_root.transform, "Backdrop", new Color(0.03f, 0.026f, 0.022f, 1f), null);
            OverlayFactory.Stretch(bg.rectTransform);

            // Full-screen illustrated ending artwork
            var artGo = new GameObject("Artwork", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter));
            artGo.transform.SetParent(_root.transform, false);
            _artworkImage = artGo.GetComponent<RawImage>();
            _artworkImage.raycastTarget = false;
            OverlayFactory.Stretch(_artworkImage.rectTransform);
            _artworkFitter = artGo.GetComponent<AspectRatioFitter>();
            _artworkFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            _artworkFitter.aspectRatio = 16f / 9f;

            // Frameless cinematic bottom gradient scrim (no box covering the art!)
            _gradientTexture = CreateBottomGradientTexture();
            var scrimGo = new GameObject("BottomGradient", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            scrimGo.transform.SetParent(_root.transform, false);
            var scrim = scrimGo.GetComponent<RawImage>();
            scrim.texture = _gradientTexture;
            scrim.color = Color.white;
            scrim.raycastTarget = false;
            OverlayFactory.Stretch(scrim.rectTransform);

            // Clean open lower area (left: serif text, right: aged-paper buttons, zero overlap)
            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(_root.transform, false);
            var contentRt = (RectTransform)contentGo.transform;
            contentRt.anchorMin = new Vector2(0f, 0f);
            contentRt.anchorMax = new Vector2(1f, 0f);
            contentRt.pivot = new Vector2(0.5f, 0f);
            contentRt.anchoredPosition = new Vector2(0f, 48f);
            contentRt.sizeDelta = new Vector2(-176f, 290f);

            _metaLabel = OverlayFactory.NewText(
                contentRt,
                "Meta",
                "AKHIR KAMPANYE",
                16,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                boldFont,
                MetaColorFor(EndingKind.Happy));
            Place(_metaLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0.68f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(0f, 24f));
            AddSoftShadow(_metaLabel.gameObject);

            _title = OverlayFactory.NewText(
                contentRt,
                "Title",
                "AKHIR KAMPANYE",
                46,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                boldFont,
                TitleColor);
            Place(_title.rectTransform, new Vector2(0f, 1f), new Vector2(0.68f, 1f), new Vector2(0f, 1f), new Vector2(0f, -28f), new Vector2(0f, 58f));
            AddSoftShadow(_title.gameObject);

            _body = OverlayFactory.NewText(
                contentRt,
                "Body",
                string.Empty,
                22,
                FontStyle.Normal,
                TextAnchor.UpperLeft,
                bodyFont,
                BodyColor);
            _body.lineSpacing = 1.24f;
            var bodyRt = _body.rectTransform;
            bodyRt.anchorMin = new Vector2(0f, 0f);
            bodyRt.anchorMax = new Vector2(0.66f, 1f);
            bodyRt.offsetMin = Vector2.zero;
            bodyRt.offsetMax = new Vector2(0f, -98f);
            AddSoftShadow(_body.gameObject);

            // Signature game aged-paper buttons side-by-side at bottom-right
            _restart = CreatePaperButton(contentRt, "Action", "MULAI KAMPANYE BARU", 0f, 260f, paperSprite, boldFont, true, out _restartLabel);
            _restart.onClick.AddListener(RestartCampaign);

            _mainMenu = CreatePaperButton(contentRt, "MainMenuAction", "MAIN MENU", -276f, 180f, null, boldFont, false, out _);
            _mainMenu.onClick.AddListener(ReturnToMainMenu);

            _root.SetActive(false);
        }

        private IEnumerator AnimateIn()
        {
            const float fadeDuration = 0.6f;
            const float panDuration = 12f;
            float elapsed = 0f;
            _group.alpha = 0f;

            while (elapsed < panDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.Clamp01(elapsed / fadeDuration);

                if (_artworkImage != null)
                {
                    float zoom = Mathf.Lerp(1.00f, 1.04f, Mathf.Clamp01(elapsed / panDuration));
                    _artworkImage.rectTransform.localScale = Vector3.one * zoom;
                }

                yield return null;
            }

            _group.alpha = 1f;
            _animation = null;
        }

        private EndingDefinition FindDefinition(EndingKind kind)
        {
            if (_definitions == null)
            {
                return null;
            }

            for (var i = 0; i < _definitions.Length; i++)
            {
                if (_definitions[i] != null && _definitions[i].Kind == kind)
                {
                    return _definitions[i];
                }
            }

            return null;
        }

        private void RestartCampaign()
        {
            if (_gameRoot == null)
            {
                Debug.LogError("Cannot restart the campaign because GameRoot is missing.", this);
                return;
            }

            _root.SetActive(false);
            _player?.SetModalOverlay(false);
            _gameRoot.ResetCampaign();
        }

        private void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Application.CanStreamedLevelBeLoaded(MainMenuSceneName))
            {
                SceneManager.LoadScene(MainMenuSceneName);
            }
            else
            {
                RestartCampaign();
            }
        }

        private static Button CreatePaperButton(
            Transform parent,
            string name,
            string labelText,
            float rightOffset,
            float width,
            Sprite paperSprite,
            Font font,
            bool primaryPaper,
            out Text label)
        {
            var host = OverlayFactory.NewImage(parent, name, primaryPaper ? PaperTab : SecondaryBtnBg, primaryPaper ? paperSprite : null);
            host.type = Image.Type.Simple;
            Place(host.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(rightOffset, 4f), new Vector2(width, 44f));
            AddOutline(host, primaryPaper ? InkBorder : BrassBorder, 1.25f);

            var button = host.gameObject.AddComponent<Button>();
            button.targetGraphic = host;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = primaryPaper ? PaperHover : new Color(1.22f, 1.18f, 1.12f, 1f);
            colors.pressedColor = PaperPressed;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            label = OverlayFactory.NewText(host.transform, "Label", labelText, 16, FontStyle.Bold, TextAnchor.MiddleCenter, font, primaryPaper ? InkText : TitleColor);
            label.raycastTarget = false;
            OverlayFactory.Stretch(label.rectTransform);
            return button;
        }

        private static string ArtworkNameFor(EndingKind kind)
        {
            switch (kind)
            {
                case EndingKind.Happy:
                    return "Ending_Happy";
                case EndingKind.NegeriDalamKabut:
                    return "Ending_NegeriDalamKabut";
                case EndingKind.Bad:
                    return "Ending_Bad";
                default:
                    return "Ending_WealthyButParanoid";
            }
        }

        private static Color MetaColorFor(EndingKind kind)
        {
            switch (kind)
            {
                case EndingKind.Happy:
                    return new Color(0.64f, 0.84f, 0.68f, 0.96f);
                case EndingKind.NegeriDalamKabut:
                    return new Color(0.90f, 0.75f, 0.44f, 0.96f);
                case EndingKind.Bad:
                    return new Color(0.88f, 0.56f, 0.44f, 0.96f);
                default:
                    return new Color(0.88f, 0.74f, 0.46f, 0.96f);
            }
        }

        private static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
        }

        private static void AddOutline(Graphic graphic, Color color, float distance)
        {
            var outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(distance, -distance);
            outline.useGraphicAlpha = true;
        }

        private static void AddSoftShadow(GameObject go)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.90f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private static Texture2D CreateBottomGradientTexture()
        {
            const int height = 128;
            var tex = new Texture2D(1, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int y = 0; y < height; y++)
            {
                float t = (float)y / (height - 1);
                float alpha;
                if (t < 0.26f)
                {
                    alpha = 0.93f;
                }
                else if (t < 0.58f)
                {
                    float k = (t - 0.26f) / 0.32f;
                    alpha = Mathf.Lerp(0.93f, 0.0f, k * k * (3f - 2f * k));
                }
                else
                {
                    float k = (t - 0.58f) / 0.42f;
                    alpha = Mathf.Lerp(0.0f, 0.18f, k * k);
                }

                tex.SetPixel(0, y, new Color(0.04f, 0.032f, 0.025f, alpha));
            }

            tex.Apply();
            return tex;
        }
    }
}
