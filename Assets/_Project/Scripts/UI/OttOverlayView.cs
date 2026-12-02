using System.Collections;
using FiveDaysOfHaze.Audio;
using FiveDaysOfHaze.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    public sealed class OttOverlayView : MonoBehaviour
    {
        private const string OttArtworkPath = "Endings/Artwork/Ending_OTT";
        private const string MainMenuSceneName = "MainMenu";

        private static readonly Color PaperTab = new Color(0.790f, 0.735f, 0.628f, 0.98f);
        private static readonly Color SecondaryBtnBg = new Color(0.105f, 0.090f, 0.075f, 0.88f);
        private static readonly Color TitleColor = new Color(0.965f, 0.938f, 0.878f, 1f);
        private static readonly Color BodyColor = new Color(0.925f, 0.892f, 0.822f, 0.96f);
        private static readonly Color MetaAmber = new Color(0.915f, 0.735f, 0.415f, 0.96f);
        private static readonly Color InkText = new Color(0.095f, 0.080f, 0.062f, 1f);
        private static readonly Color PaperHover = new Color(1.12f, 1.09f, 1.04f, 1f);
        private static readonly Color PaperPressed = new Color(0.86f, 0.82f, 0.76f, 1f);
        private static readonly Color BrassBorder = new Color(0.660f, 0.525f, 0.305f, 0.88f);
        private static readonly Color InkBorder = new Color(0.140f, 0.115f, 0.086f, 0.94f);

        private GameObject root;
        private RawImage artworkImage;
        private AspectRatioFitter artworkFitter;
        private Texture2D gradientTexture;
        private Text metaLabel;
        private Text title;
        private Text body;
        private Text actionLabel;
        private Button action;
        private Button mainMenuButton;
        private Image dim;
        private Image flash;
        private CanvasGroup group;
        private AudioManager audioManager;
        private bool sequenceRunning;

        public bool IsVisible => root != null && root.activeSelf;

        public static OttOverlayView Attach(Transform parent, OverlaySkin skin)
        {
            var host = new GameObject("OttOverlayView").AddComponent<OttOverlayView>();
            host.transform.SetParent(parent, false);
            host.Build(skin);
            return host;
        }

        public void Show(string text)
        {
            Show(text, null);
        }

        public void Show(string reason, AudioManager audio)
        {
            if (sequenceRunning)
            {
                return;
            }

            audioManager = audio;
            sequenceRunning = true;
            action.interactable = false;
            actionLabel.text = "MOHON TUNGGU";
            if (mainMenuButton != null)
            {
                mainMenuButton.gameObject.SetActive(false);
            }

            group.alpha = 1f;
            if (artworkImage != null)
            {
                artworkImage.color = new Color(1f, 1f, 1f, 0f);
                artworkImage.rectTransform.localScale = Vector3.one * 1.03f;
            }

            if (root != null)
            {
                root.SetActive(true);
            }

            Object.FindFirstObjectByType<FirstPersonController>()?.SetModalOverlay(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            StartCoroutine(PlaySequence(reason ?? string.Empty));
        }

        private void OnDestroy()
        {
            if (gradientTexture != null)
            {
                Destroy(gradientTexture);
                gradientTexture = null;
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

            root = new GameObject("OttCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);

            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 280;

            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            group = root.AddComponent<CanvasGroup>();

            dim = OverlayFactory.NewImage(root.transform, "Dim", new Color(0.01f, 0.01f, 0.014f, 1f), null);
            OverlayFactory.Stretch(dim.rectTransform);

            // Full-screen OTT Raid illustration (revealed dramatically on camera flash!)
            var artGo = new GameObject("OttArtwork", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter));
            artGo.transform.SetParent(root.transform, false);
            artworkImage = artGo.GetComponent<RawImage>();
            artworkImage.raycastTarget = false;
            OverlayFactory.Stretch(artworkImage.rectTransform);
            artworkFitter = artGo.GetComponent<AspectRatioFitter>();
            artworkFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;

            Texture2D ottTex = Resources.Load<Texture2D>(OttArtworkPath);
            if (ottTex != null)
            {
                artworkImage.texture = ottTex;
                artworkFitter.aspectRatio = ottTex.height > 0 ? (float)ottTex.width / ottTex.height : 16f / 9f;
            }

            artworkImage.color = new Color(1f, 1f, 1f, 0f);

            // Frameless cinematic bottom gradient scrim (no box covering the art!)
            gradientTexture = CreateBottomGradientTexture();
            var scrimGo = new GameObject("BottomGradient", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            scrimGo.transform.SetParent(root.transform, false);
            var scrim = scrimGo.GetComponent<RawImage>();
            scrim.texture = gradientTexture;
            scrim.color = Color.white;
            scrim.raycastTarget = false;
            OverlayFactory.Stretch(scrim.rectTransform);

            // Clean open lower area matching EndingPresentationView 100%
            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(root.transform, false);
            var contentRt = (RectTransform)contentGo.transform;
            contentRt.anchorMin = new Vector2(0f, 0f);
            contentRt.anchorMax = new Vector2(1f, 0f);
            contentRt.pivot = new Vector2(0.5f, 0f);
            contentRt.anchoredPosition = new Vector2(0f, 48f);
            contentRt.sizeDelta = new Vector2(-176f, 290f);

            metaLabel = OverlayFactory.NewText(
                contentRt,
                "Meta",
                "OPERASI TANGKAP TANGAN   •   RUANG 304",
                16,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                boldFont,
                MetaAmber);
            Place(metaLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0.68f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(0f, 24f));
            AddSoftShadow(metaLabel.gameObject);

            title = OverlayFactory.NewText(
                contentRt,
                "Title",
                "OPERASI TANGKAP TANGAN",
                46,
                FontStyle.Bold,
                TextAnchor.MiddleLeft,
                boldFont,
                TitleColor);
            Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0.68f, 1f), new Vector2(0f, 1f), new Vector2(0f, -28f), new Vector2(0f, 58f));
            AddSoftShadow(title.gameObject);

            body = OverlayFactory.NewText(
                contentRt,
                "Body",
                string.Empty,
                22,
                FontStyle.Normal,
                TextAnchor.UpperLeft,
                bodyFont,
                BodyColor);
            body.lineSpacing = 1.24f;
            var bodyRt = body.rectTransform;
            bodyRt.anchorMin = new Vector2(0f, 0f);
            bodyRt.anchorMax = new Vector2(0.66f, 1f);
            bodyRt.offsetMin = Vector2.zero;
            bodyRt.offsetMax = new Vector2(0f, -98f);
            AddSoftShadow(body.gameObject);

            action = CreatePaperButton(contentRt, "Action", "MOHON TUNGGU", 0f, 240f, paperSprite, boldFont, true, out actionLabel);
            action.interactable = false;
            action.onClick.AddListener(ReloadDay);

            mainMenuButton = CreatePaperButton(contentRt, "MainMenuAction", "MAIN MENU", -256f, 180f, null, boldFont, false, out _);
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
            mainMenuButton.gameObject.SetActive(false);

            // Camera flash overlay stays on top
            flash = OverlayFactory.NewImage(root.transform, "CameraFlash", Color.clear, null);
            OverlayFactory.Stretch(flash.rectTransform);
            flash.raycastTarget = false;

            root.SetActive(false);
        }

        private IEnumerator PlaySequence(string reason)
        {
            metaLabel.text = "OPERASI TANGKAP TANGAN   •   TAHAP 1 / 3";
            title.text = "PEMADAMAN LISTRIK";
            body.text = "Ruang 304 mendadak gelap.\n\n" + reason;
            dim.color = new Color(0.005f, 0.008f, 0.015f, 1f);
            yield return new WaitForSecondsRealtime(0.55f);

            metaLabel.text = "OPERASI TANGKAP TANGAN   •   TAHAP 2 / 3";
            title.text = "PINTU DIDOBRAK";
            body.text = "Petugas menerobos masuk. Anda tidak sempat meninggalkan meja.";
            audioManager?.PlayDoorBreach();
            if (artworkImage != null && artworkImage.texture != null)
            {
                artworkImage.color = new Color(1f, 1f, 1f, 0.25f);
            }

            yield return new WaitForSecondsRealtime(0.75f);

            metaLabel.text = "OPERASI TANGKAP TANGAN   •   TAHAP 3 / 3";
            title.text = "BLITZ KAMERA";
            body.text = "Wartawan dan penyidik memenuhi ambang pintu.";
            for (var i = 0; i < 3; i++)
            {
                audioManager?.PlayCameraFlash();
                flash.color = new Color(1f, 1f, 1f, 0.95f);
                if (i == 0 && artworkImage != null && artworkImage.texture != null)
                {
                    artworkImage.color = Color.white;
                    artworkImage.rectTransform.localScale = Vector3.one;
                }

                yield return new WaitForSecondsRealtime(0.07f);
                flash.color = Color.clear;
                yield return new WaitForSecondsRealtime(0.16f);
            }

            metaLabel.text = "OPERASI TANGKAP TANGAN   •   RUANG 304";
            title.text = "PENANGKAPAN OTT";
            body.text =
                reason + "\n\n" +
                "Permainan berakhir. Anda dapat memuat ulang hari ini untuk mencoba jalur lain.";
            audioManager?.PlayPressCrowd();
            audioManager?.PlaySiren();
            dim.color = new Color(0.015f, 0.020f, 0.030f, 0.95f);
            actionLabel.text = "MUAT ULANG HARI";
            action.interactable = true;
            if (mainMenuButton != null)
            {
                mainMenuButton.gameObject.SetActive(true);
            }

            sequenceRunning = false;
        }

        private void ReloadDay()
        {
            Time.timeScale = 1f;
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0)
            {
                SceneManager.LoadScene(scene.buildIndex);
            }
            else
            {
                SceneManager.LoadScene(scene.name);
            }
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
                ReloadDay();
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
