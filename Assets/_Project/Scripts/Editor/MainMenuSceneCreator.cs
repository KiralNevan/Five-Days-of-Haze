using System.Collections.Generic;
using System.IO;
using FiveDaysOfHaze.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.Editor
{
    public static class MainMenuSceneCreator
    {
        private const string OfficeScenePath = "Assets/_Project/Scenes/Office.unity";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string BoldFontPath = "Assets/_Project/UI/Fonts/Barlow-SemiBold.ttf";
        private const string RegularFontPath = "Assets/_Project/UI/Fonts/Barlow-Regular.ttf";
        private const string HumAudioPath = "Assets/_Project/Audio/ThirdParty/Freesound/fluorescent_hum/870708_Fluorescent_Light_Hum.mp3";

        private static readonly HashSet<string> RootsToRemove = new HashSet<string>
        {
            "GameRoot",
            "OfficeSession",
            "Player",
            "EventSystem",
            "MainMenuCamera",
            "MainMenuCanvas"
        };

        [MenuItem("FiveDaysOfHaze/Create MainMenu Scene")]
        public static void CreateMainMenuScene()
        {
            if (!File.Exists(OfficeScenePath))
            {
                Debug.LogError("Office.unity tidak ditemukan di " + OfficeScenePath);
                return;
            }

            // Duplikasi Office.unity secara bersih tanpa menyentuh Office.unity sama sekali
            if (File.Exists(MainMenuScenePath))
            {
                AssetDatabase.DeleteAsset(MainMenuScenePath);
            }

            if (!AssetDatabase.CopyAsset(OfficeScenePath, MainMenuScenePath))
            {
                Debug.LogError("Gagal menduplikasi Office.unity ke " + MainMenuScenePath);
                return;
            }

            AssetDatabase.Refresh();

            Scene menuScene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);

            // Ambil posisi & arah kamera asli player di Ruang 304 sebelum Player dihapus
            Vector3 refCamPos = new Vector3(0f, 1.52f, 1.75f);
            Quaternion refCamRot = Quaternion.Euler(3f, 180f, 0f);
            float refFov = 60f;
            Camera playerCam = Camera.main;
            if (playerCam != null)
            {
                refCamPos = playerCam.transform.position;
                refCamRot = playerCam.transform.rotation;
                refFov = playerCam.fieldOfView;
            }

            // Hapus objek gameplay/player/HUD, pertahankan 3D Ruang 304 (Room, Props, Furniture, Lighting, Global_Volume)
            var rootObjects = menuScene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                GameObject root = rootObjects[i];
                if (RootsToRemove.Contains(root.name))
                {
                    Object.DestroyImmediate(root);
                    continue;
                }

                // Di Assistant_Station, hapus karakter NPC Bu Ratna agar tidak jalan/berdiri kaku di menu, tapi biarkan meja & printer
                if (root.name == "Assistant_Station")
                {
                    RemoveNpcCharacters(root.transform);
                }

                StripGameplayBehaviours(root);
            }

            // Pasang MainMenuCamera: geser sedikit ke kiri agar monitor CRT + lampu meja + stempel ada di kanan bawah
            // (framing mirip Supermarket Together dengan ruangan kantor terbuka di tengah-belakang)
            GameObject camGo = new GameObject("MainMenuCamera");
            camGo.tag = "MainCamera";
            Vector3 camForward = refCamRot * Vector3.forward;
            Vector3 camRight = refCamRot * Vector3.right;
            camGo.transform.position = refCamPos - camRight * 0.44f + Vector3.up * 0.12f - camForward * 0.16f;
            camGo.transform.rotation = refCamRot * Quaternion.Euler(2.5f, -6.5f, 0f);

            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = Mathf.Clamp(refFov + 4f, 54f, 68f);
            cam.nearClipPlane = 0.08f;
            cam.farClipPlane = 120f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.06f, 0.05f, 1f);

            UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            urpCam.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<MainMenuCameraSway>();

            AudioClip humClip = AssetDatabase.LoadAssetAtPath<AudioClip>(HumAudioPath);
            if (humClip != null)
            {
                AudioSource ambient = camGo.AddComponent<AudioSource>();
                ambient.clip = humClip;
                ambient.loop = true;
                ambient.playOnAwake = true;
                ambient.volume = 0.22f;
                ambient.spatialBlend = 0f;
            }

            // EventSystem dengan New Input System
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // Bangun Canvas UI Main Menu (polos di kiri atas seperti Supermarket Together, 100% editable di Inspector)
            BuildMainMenuCanvas();

            EditorSceneManager.MarkSceneDirty(menuScene);
            EditorSceneManager.SaveScene(menuScene, MainMenuScenePath);
            UpdateBuildSettings();
            AssetDatabase.SaveAssets();

            Debug.Log("MainMenu.unity berhasil dibuat di " + MainMenuScenePath);
        }

        private static void RemoveNpcCharacters(Transform assistantStation)
        {
            var toDestroy = new List<GameObject>();
            foreach (Transform child in assistantStation)
            {
                string n = child.name.ToLowerInvariant();
                if (n.Contains("ratna") || n.Contains("assistant") || n.Contains("character") || n.Contains("npc") || n.Contains("label") || n.Contains("canvas"))
                {
                    toDestroy.Add(child.gameObject);
                }
            }

            for (int i = 0; i < toDestroy.Count; i++)
            {
                Object.DestroyImmediate(toDestroy[i]);
            }
        }

        private static void StripGameplayBehaviours(GameObject root)
        {
            var behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour mb = behaviours[i];
                if (mb == null)
                {
                    continue;
                }

                string typeName = mb.GetType().FullName ?? string.Empty;
                // Pertahankan URP Volume, Light data, UI bawaan world monitor, dan PropSpinController (kipas plafon muter!)
                if (typeName.StartsWith("UnityEngine.") ||
                    typeName.Contains("PropSpinController"))
                {
                    continue;
                }

                Object.DestroyImmediate(mb);
            }

            // Matikan Canvas HUD jika ada yang tertinggal di anak Props (kecuali world-space monitor screen)
            var canvases = root.GetComponentsInChildren<Canvas>(true);
            for (int i = 0; i < canvases.Length; i++)
            {
                if (canvases[i].renderMode != RenderMode.WorldSpace)
                {
                    Object.DestroyImmediate(canvases[i].gameObject);
                }
            }
        }

        private static void BuildMainMenuCanvas()
        {
            Font boldFont = AssetDatabase.LoadAssetAtPath<Font>(BoldFontPath) ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Font regularFont = AssetDatabase.LoadAssetAtPath<Font>(RegularFontPath) ?? boldFont;

            GameObject canvasGo = new GameObject("MainMenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            MainMenuController controller = canvasGo.AddComponent<MainMenuController>();

            // Scrim kiri sangat halus hanya di belakang teks agar selalu terbaca tanpa membentuk kotak
            GameObject leftShade = new GameObject("LeftReadabilityScrim", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            leftShade.transform.SetParent(canvasGo.transform, false);
            RectTransform shadeRt = (RectTransform)leftShade.transform;
            shadeRt.anchorMin = new Vector2(0f, 0f);
            shadeRt.anchorMax = new Vector2(0.36f, 1f);
            shadeRt.offsetMin = Vector2.zero;
            shadeRt.offsetMax = Vector2.zero;
            Image shadeImg = leftShade.GetComponent<Image>();
            shadeImg.color = new Color(0.05f, 0.04f, 0.03f, 0.34f);
            shadeImg.raycastTarget = false;

            // 1. Judul di Kiri Atas (tegas, sedikit miring seperti label/stempel resmi & Supermarket Together)
            GameObject titleGroup = new GameObject("TitleGroup", typeof(RectTransform));
            titleGroup.transform.SetParent(canvasGo.transform, false);
            RectTransform titleRt = (RectTransform)titleGroup.transform;
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(0f, 1f);
            titleRt.pivot = new Vector2(0f, 1f);
            titleRt.anchoredPosition = new Vector2(88f, -76f);
            titleRt.sizeDelta = new Vector2(540f, 180f);
            titleRt.localRotation = Quaternion.Euler(0f, 0f, 2.2f);

            CreateTitleStrip(titleGroup.transform, "Strip_Line1", "FIVE DAYS", 0f, 0f, 410f, 76f, new Color(0.74f, 0.21f, 0.15f, 0.96f), boldFont, 58);
            CreateTitleStrip(titleGroup.transform, "Strip_Line2", "OF HAZE", 34f, -84f, 330f, 74f, new Color(0.74f, 0.21f, 0.15f, 0.96f), boldFont, 58);

            // 2. Daftar Tombol Teks Polos di Kiri (tanpa kotak/border!)
            GameObject menuList = new GameObject("MenuButtons", typeof(RectTransform));
            menuList.transform.SetParent(canvasGo.transform, false);
            RectTransform listRt = (RectTransform)menuList.transform;
            listRt.anchorMin = new Vector2(0f, 1f);
            listRt.anchorMax = new Vector2(0f, 1f);
            listRt.pivot = new Vector2(0f, 1f);
            listRt.anchoredPosition = new Vector2(96f, -310f);
            listRt.sizeDelta = new Vector2(420f, 400f);

            Button btnNew = CreateBareMenuButton(menuList.transform, "Btn_MulaiBaru", "Mulai Baru", 0f, boldFont, 40);
            Button btnContinue = CreateBareMenuButton(menuList.transform, "Btn_Lanjutkan", "Lanjutkan", -72f, boldFont, 40);
            Button btnSettings = CreateBareMenuButton(menuList.transform, "Btn_Pengaturan", "Pengaturan", -144f, boldFont, 40);
            Button btnCredits = CreateBareMenuButton(menuList.transform, "Btn_Kredit", "Kredit", -216f, boldFont, 40);
            Button btnQuit = CreateBareMenuButton(menuList.transform, "Btn_Keluar", "Keluar", -288f, boldFont, 40);

            UnityEventTools.AddPersistentListener(btnNew.onClick, controller.StartNewGame);
            UnityEventTools.AddPersistentListener(btnContinue.onClick, controller.ContinueGame);
            UnityEventTools.AddPersistentListener(btnSettings.onClick, controller.OpenSettings);
            UnityEventTools.AddPersistentListener(btnCredits.onClick, controller.OpenCredits);
            UnityEventTools.AddPersistentListener(btnQuit.onClick, controller.QuitGame);

            // Versi kecil di kiri bawah
            Text versionTxt = CreateText(canvasGo.transform, "VersionText", "v0.3  •  Kelompok 14", 18, regularFont, new Color(0.92f, 0.89f, 0.84f, 0.48f), TextAnchor.LowerLeft);
            RectTransform verRt = versionTxt.rectTransform;
            verRt.anchorMin = new Vector2(0f, 0f);
            verRt.anchorMax = new Vector2(0f, 0f);
            verRt.pivot = new Vector2(0f, 0f);
            verRt.anchoredPosition = new Vector2(96f, 44f);
            verRt.sizeDelta = new Vector2(360f, 36f);

            // 3. Panel Popup Pengaturan
            GameObject settingsPanel = BuildSettingsPanel(canvasGo.transform, controller, boldFont, regularFont,
                out Slider volSlider, out Text volTxt, out Slider sensSlider, out Text sensTxt, out Toggle fsToggle);
            settingsPanel.SetActive(false);

            // 4. Panel Popup Kredit
            GameObject creditsPanel = BuildCreditsPanel(canvasGo.transform, controller, boldFont, regularFont);
            creditsPanel.SetActive(false);

            // Wire SerializeField controller lewat SerializedObject agar tersimpan permanen di scene!
            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("officeSceneName").stringValue = "Office";
            so.FindProperty("continueButton").objectReferenceValue = btnContinue;
            so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            so.FindProperty("creditsPanel").objectReferenceValue = creditsPanel;
            so.FindProperty("volumeSlider").objectReferenceValue = volSlider;
            so.FindProperty("volumeValueText").objectReferenceValue = volTxt;
            so.FindProperty("sensitivitySlider").objectReferenceValue = sensSlider;
            so.FindProperty("sensitivityValueText").objectReferenceValue = sensTxt;
            so.FindProperty("fullscreenToggle").objectReferenceValue = fsToggle;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateTitleStrip(Transform parent, string name, string label, float x, float y, float w, float h, Color bgColor, Font font, int fontSize)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);

            Image img = go.GetComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = false;

            Shadow boxShadow = go.AddComponent<Shadow>();
            boxShadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            boxShadow.effectDistance = new Vector2(5f, -5f);

            Text txt = CreateText(go.transform, "Text", label, fontSize, font, new Color(0.98f, 0.96f, 0.92f, 1f), TextAnchor.MiddleCenter);
            txt.fontStyle = FontStyle.Bold;
            RectTransform trt = txt.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
        }

        private static Button CreateBareMenuButton(Transform parent, string name, string label, float y, Font font, int fontSize)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.sizeDelta = new Vector2(360f, 58f);

            Image hitArea = go.GetComponent<Image>();
            hitArea.color = new Color(0f, 0f, 0f, 0f);
            hitArea.raycastTarget = true;

            Button btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;

            Text txt = CreateText(go.transform, "Label", label, fontSize, font, new Color(0.95f, 0.93f, 0.89f, 0.92f), TextAnchor.MiddleLeft);
            txt.fontStyle = FontStyle.Bold;
            RectTransform trt = txt.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            Shadow sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.88f);
            sh.effectDistance = new Vector2(2f, -2f);

            MainMenuButtonHover hover = go.AddComponent<MainMenuButtonHover>();
            SerializedObject hso = new SerializedObject(hover);
            hso.FindProperty("targetText").objectReferenceValue = txt;
            hso.ApplyModifiedPropertiesWithoutUndo();

            return btn;
        }

        private static GameObject BuildSettingsPanel(
            Transform parent,
            MainMenuController controller,
            Font boldFont,
            Font regularFont,
            out Slider volumeSlider,
            out Text volumeValueText,
            out Slider sensitivitySlider,
            out Text sensitivityValueText,
            out Toggle fullscreenToggle)
        {
            GameObject backdrop = CreateModalBackdrop(parent, "SettingsPanel");
            RectTransform card = CreateModalBox(backdrop.transform, "SettingsBox", 620f, 450f);

            Text header = CreateText(card, "Header", "PENGATURAN", 30, boldFont, new Color(0.96f, 0.93f, 0.88f, 1f), TextAnchor.MiddleLeft);
            SetAnchored(header.rectTransform, 36f, -32f, 320f, 44f);

            Button closeBtn = CreateFlatButton(card, "Btn_Tutup", "Kembali", 464f, -36f, 120f, 38f, new Color(0.24f, 0.21f, 0.19f, 1f), regularFont, 20);
            UnityEventTools.AddPersistentListener(closeBtn.onClick, controller.ClosePanels);

            // Volume Slider
            CreateRowLabel(card, "Lbl_Volume", "Volume Utama", 36f, -120f, regularFont);
            volumeValueText = CreateText(card, "Val_Volume", "85%", 22, boldFont, new Color(0.86f, 0.62f, 0.30f, 1f), TextAnchor.MiddleRight);
            SetAnchored(volumeValueText.rectTransform, 440f, -120f, 144f, 34f);
            volumeSlider = CreateSlider(card, "Slider_Volume", 36f, -162f, 548f, 0f, 1f, 0.85f);
            UnityEventTools.AddPersistentListener(volumeSlider.onValueChanged, controller.OnVolumeChanged);

            // Sensitivity Slider
            CreateRowLabel(card, "Lbl_Sens", "Sensitivitas Mouse", 36f, -226f, regularFont);
            sensitivityValueText = CreateText(card, "Val_Sens", "0.12", 22, boldFont, new Color(0.86f, 0.62f, 0.30f, 1f), TextAnchor.MiddleRight);
            SetAnchored(sensitivityValueText.rectTransform, 440f, -226f, 144f, 34f);
            sensitivitySlider = CreateSlider(card, "Slider_Sensitivity", 36f, -268f, 548f, 0.04f, 0.35f, 0.12f);
            UnityEventTools.AddPersistentListener(sensitivitySlider.onValueChanged, controller.OnSensitivityChanged);

            // Fullscreen Toggle
            CreateRowLabel(card, "Lbl_Fullscreen", "Layar Penuh (Fullscreen)", 36f, -334f, regularFont);
            fullscreenToggle = CreateToggle(card, "Toggle_Fullscreen", 548f, -334f);
            UnityEventTools.AddPersistentListener(fullscreenToggle.onValueChanged, controller.OnFullscreenChanged);

            return backdrop;
        }

        private static GameObject BuildCreditsPanel(Transform parent, MainMenuController controller, Font boldFont, Font regularFont)
        {
            GameObject backdrop = CreateModalBackdrop(parent, "CreditsPanel");
            RectTransform card = CreateModalBox(backdrop.transform, "CreditsBox", 680f, 470f);

            Text header = CreateText(card, "Header", "KREDIT & CATATAN", 30, boldFont, new Color(0.96f, 0.93f, 0.88f, 1f), TextAnchor.MiddleLeft);
            SetAnchored(header.rectTransform, 36f, -32f, 380f, 44f);

            Button closeBtn = CreateFlatButton(card, "Btn_Tutup", "Kembali", 524f, -36f, 120f, 38f, new Color(0.24f, 0.21f, 0.19f, 1f), regularFont, 20);
            UnityEventTools.AddPersistentListener(closeBtn.onClick, controller.ClosePanels);

            string bodyText =
                "TIM PENGEMBANG — KELOMPOK 14\n" +
                "• Rashya Farellyndo Revanza\n" +
                "• Kiral Nevan Afriano Hutagalung\n" +
                "• Adel Bin Faris Abdat\n\n" +
                "ATRIBUSI ASET & LIBRARY\n" +
                "• Kenney Assets (CC0 1.0 Universal)\n" +
                "• Poly Pizza 3D Models (CC-BY 3.0)\n" +
                "• Freesound Audio (CC0 / CC-BY)\n" +
                "• Yarn Spinner & Unity Web Browser (MIT)\n\n" +
                "DISCLAIMER\n" +
                "Seluruh tokoh, instansi, dokumen, nominal anggaran, dan kejadian dalam game ini bersifat fiksi.";

            Text body = CreateText(card, "Body", bodyText, 20, regularFont, new Color(0.88f, 0.85f, 0.80f, 0.95f), TextAnchor.UpperLeft);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.verticalOverflow = VerticalWrapMode.Overflow;
            body.lineSpacing = 1.18f;
            SetAnchored(body.rectTransform, 36f, -104f, 608f, 340f);

            return backdrop;
        }

        private static GameObject CreateModalBackdrop(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.GetComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.68f);
            img.raycastTarget = true;
            return go;
        }

        private static RectTransform CreateModalBox(Transform parent, string name, float w, float h)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(w, h);

            Image img = go.GetComponent<Image>();
            img.color = new Color(0.10f, 0.09f, 0.08f, 0.97f);

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.74f, 0.54f, 0.28f, 0.42f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            return rt;
        }

        private static void CreateRowLabel(Transform parent, string name, string text, float x, float y, Font font)
        {
            Text t = CreateText(parent, name, text, 22, font, new Color(0.92f, 0.89f, 0.84f, 1f), TextAnchor.MiddleLeft);
            SetAnchored(t.rectTransform, x, y, 380f, 34f);
        }

        private static Slider CreateSlider(Transform parent, string name, float x, float y, float w, float min, float max, float val)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            SetAnchored(rt, x, y, w, 28f);

            GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            RectTransform bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = new Vector2(0f, 0.35f);
            bgRt.anchorMax = new Vector2(1f, 0.65f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.24f, 0.21f, 0.19f, 1f);

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            RectTransform faRt = (RectTransform)fillArea.transform;
            faRt.anchorMin = new Vector2(0f, 0.35f);
            faRt.anchorMax = new Vector2(1f, 0.65f);
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = (RectTransform)fill.transform;
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = new Color(0.84f, 0.56f, 0.24f, 1f);

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            RectTransform haRt = (RectTransform)handleArea.transform;
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(8f, 0f);
            haRt.offsetMax = new Vector2(-8f, 0f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = (RectTransform)handle.transform;
            hRt.sizeDelta = new Vector2(20f, 26f);
            Image hImg = handle.GetComponent<Image>();
            hImg.color = new Color(0.97f, 0.94f, 0.89f, 1f);

            Slider slider = go.GetComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = hRt;
            slider.targetGraphic = hImg;
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = val;
            return slider;
        }

        private static Toggle CreateToggle(Transform parent, string name, float x, float y)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            SetAnchored(rt, x, y, 36f, 36f);

            GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            RectTransform bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0.24f, 0.21f, 0.19f, 1f);

            GameObject check = new GameObject("Checkmark", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            check.transform.SetParent(bg.transform, false);
            RectTransform cRt = (RectTransform)check.transform;
            cRt.anchorMin = new Vector2(0.18f, 0.18f);
            cRt.anchorMax = new Vector2(0.82f, 0.82f);
            cRt.offsetMin = Vector2.zero;
            cRt.offsetMax = Vector2.zero;
            Image cImg = check.GetComponent<Image>();
            cImg.color = new Color(0.84f, 0.56f, 0.24f, 1f);

            Toggle toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = bgImg;
            toggle.graphic = cImg;
            toggle.isOn = true;
            return toggle;
        }

        private static Button CreateFlatButton(Transform parent, string name, string label, float x, float y, float w, float h, Color bgColor, Font font, int fontSize)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            SetAnchored((RectTransform)go.transform, x, y, w, h);

            Image img = go.GetComponent<Image>();
            img.color = bgColor;

            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            Text txt = CreateText(go.transform, "Text", label, fontSize, font, new Color(0.95f, 0.92f, 0.87f, 1f), TextAnchor.MiddleCenter);
            RectTransform trt = txt.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            return btn;
        }

        private static Text CreateText(Transform parent, string name, string content, int size, Font font, Color color, TextAnchor align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            Text txt = go.GetComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = size;
            txt.color = color;
            txt.alignment = align;
            txt.raycastTarget = false;
            return txt;
        }

        private static void SetAnchored(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void UpdateBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(OfficeScenePath, true)
            };

            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing.path == MainMenuScenePath ||
                    existing.path == OfficeScenePath ||
                    existing.path.EndsWith("SampleScene.unity"))
                {
                    continue;
                }

                scenes.Add(existing);
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
