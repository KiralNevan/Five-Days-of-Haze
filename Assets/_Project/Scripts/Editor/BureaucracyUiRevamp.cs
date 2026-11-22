using System;
using System.IO;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.Editor
{
    public static class BureaucracyUiRevamp
    {
        private const string ScenePath = "Assets/_Project/Scenes/Office.unity";
        private const string OfficeUiFolder = "Assets/_Project/UI/Office";
        private const string GeneratedFolder = "Assets/_Project/UI/Generated";
        private const string FontFolder = "Assets/_Project/UI/ThirdParty/Fonts";
        private const string BudgetConfigPath = "Assets/_Project/Data/Config/BudgetConfig.asset";
        private const string PaperTexturePath = "Assets/_Project/Art/ThirdParty/AmbientCG/Paper001/Paper001_2K-JPG_Color.jpg";

        // Palet Naskah Dinas & Kertas HVS
        private static readonly Color Paper = new Color(0.968f, 0.958f, 0.925f, 1f);
        private static readonly Color Ink = new Color(0.075f, 0.095f, 0.130f, 1f);
        private static readonly Color InkSoft = new Color(0.210f, 0.240f, 0.285f, 1f);
        private static readonly Color Muted = new Color(0.360f, 0.400f, 0.460f, 1f);
        private static readonly Color Navy = new Color(0.059f, 0.153f, 0.267f, 1f);
        private static readonly Color NavyButton = new Color(0.086f, 0.227f, 0.388f, 1f);
        private static readonly Color Gold = new Color(0.760f, 0.630f, 0.380f, 1f);
        private static readonly Color StampIdleInk = new Color(0.390f, 0.440f, 0.500f, 0.65f);
        private static readonly Color StampIdleBg = new Color(0.930f, 0.920f, 0.890f, 0.25f);

        // Palet Portal SIPD (High Contrast & Clean)
        private static readonly Color AppBg = new Color(0.945f, 0.957f, 0.970f, 1f);
        private static readonly Color AppPanel = new Color(0.996f, 0.996f, 0.992f, 1f);
        private static readonly Color AppHead = new Color(0.059f, 0.153f, 0.267f, 1f);
        private static readonly Color AppTableHead = new Color(0.886f, 0.910f, 0.941f, 1f);
        private static readonly Color AppRowA = new Color(0.996f, 0.996f, 0.996f, 1f);
        private static readonly Color AppRowB = new Color(0.968f, 0.976f, 0.988f, 1f);
        private static readonly Color AppGrid = new Color(0.796f, 0.835f, 0.882f, 1f);
        private static readonly Color AppText = new Color(0.067f, 0.094f, 0.149f, 1f);
        private static readonly Color AppTextSub = new Color(0.278f, 0.333f, 0.412f, 1f);
        private static readonly Color AppTextMuted = new Color(0.392f, 0.455f, 0.545f, 1f);
        private static readonly Color AppAccent = new Color(0.067f, 0.220f, 0.420f, 1f);
        private static readonly Color AppGreenText = new Color(0.086f, 0.396f, 0.204f, 1f);
        private static readonly Color AppGreenBg = new Color(0.863f, 0.988f, 0.906f, 1f);
        private static readonly Color AppWarnText = new Color(0.573f, 0.251f, 0.055f, 1f);
        private static readonly Color AppWarnBg = new Color(0.996f, 0.953f, 0.780f, 1f);
        private static readonly Color AppWarnBoxBg = new Color(1.000f, 0.984f, 0.922f, 1f);
        private static readonly Color AppWarnBorder = new Color(0.910f, 0.620f, 0.120f, 0.85f);
        private static readonly Color AppSlateBadgeBg = new Color(0.886f, 0.910f, 0.941f, 1f);
        private static readonly Color AppRed = new Color(0.620f, 0.145f, 0.145f, 1f);

        // Palet HUD (Dark Archival Slate Translucent)
        private static readonly Color HudBg = new Color(0.067f, 0.086f, 0.114f, 0.88f);
        private static readonly Color HudBorder = new Color(0.760f, 0.630f, 0.380f, 0.34f);
        private static readonly Color HudText = new Color(0.945f, 0.930f, 0.895f, 1f);
        private static readonly Color HudBrass = new Color(0.840f, 0.700f, 0.420f, 1f);
        private static readonly Color HudMuted = new Color(0.620f, 0.660f, 0.710f, 1f);
        private static readonly Color HudTrack = new Color(0.145f, 0.176f, 0.224f, 1f);
        private static readonly Color HudWarn = new Color(0.850f, 0.600f, 0.140f, 1f);
        private static readonly Color HudAlert = new Color(0.840f, 0.270f, 0.255f, 1f);
        private static readonly Color HudKeyBg = new Color(0.130f, 0.165f, 0.215f, 1f);

        private sealed class UiSkin
        {
            public Font Sans;
            public Font SansBold;
            public Font Mono;
            public Font MonoBold;
            public Font MonoHeavy;
            public Font Typewriter;
            public Font Courier;
            public Font CourierBold;
            public Sprite PanelSmall;
            public Sprite PanelOutline;
            public Sprite Circle;
            public Sprite Seal;
            public Sprite Signature;
            public Texture2D PaperTexture;
            public Texture2D XpWallpaper;
            public Sprite XpIconSipd;
            public Sprite XpIconFolder;
            public Sprite XpIconTrash;
            public Sprite XpStartLogo;
            public Sprite GovSeal;
            public Sprite GovStampCircle;
            public Sprite GovLogoSipd;
            public Sprite IdFlag;
            public Sprite GovIconKpi;
        }

        [MenuItem("Tools/Five Days of Haze/Apply Bureaucracy UI 3.0")]
        public static void ApplyRevamp()
        {
            Scene scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "Office")
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            EnsureGeneratedAssets();
            EnsureBudgetConfig();
            UiSkin skin = LoadSkin();

            RevampDocumentCanvas(skin);
            RevampPhoneCanvas(skin);
            RevampMonitorCanvas(skin);
            RevampWorldMonitor(skin);
            RevampHudCanvas(skin);
            RecolorMonitorScreenMaterial();
            EnsureSceneEventSystem();
            EnsureAllButtonsRaycastable();
            HideOverlayCanvases();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log("[BureaucracyUI] UI 3.0 applied: authentic Naskah Dinas, clean PABX memo, crisp SIPD portal with 4 tabs, and dark archival HUD.");
        }

        private static void RevampDocumentCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("Document_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);

            SetImage(canvas, "Document_Dim", new Color(0.035f, 0.042f, 0.052f, 0.78f));
            SetRect(canvas, "Paper_Shadow", new Vector2(10f, -10f), new Vector2(680f, 960f));
            SetImage(canvas, "Paper_Shadow", new Color(0.010f, 0.012f, 0.016f, 0.48f));
            SetRect(canvas, "Document_Paper", Vector2.zero, new Vector2(680f, 960f));
            SetImage(canvas, "Document_Paper", new Color(0.992f, 0.990f, 0.982f, 1f));

            Transform paper = FindDeep(canvas.transform, "Document_Paper");
            if (paper != null)
            {
                RemoveChild(paper, "Sign_Box_Fill");
                RemoveChild(paper, "Sign_Box");
                RemoveChild(paper, "Doc_SealWatermark");
                RemoveChild(paper, "Doc_GarudaCrest");
                RemoveChild(paper, "Doc_Signature");
                RemoveChild(paper, "Doc_Recipient");
                RemoveChild(paper, "Doc_Tembusan");
                RemoveChild(paper, "Doc_TembusanLine");
                RemoveChild(paper, "Doc_Divider_Thin");

                AddPaperGrain(paper, skin, 0.030f, new Rect(0f, 0f, 1f, 1f));
                AddPaperEdges(paper);

                // Lambang Garuda terpusat di puncak surat (sesuai template Pict 3)
                if (skin.GovSeal != null)
                {
                    GameObject crest = AddImage(paper, "Doc_GarudaCrest", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(60f, 60f), Color.white, skin.GovSeal, Image.Type.Simple);
                    crest.transform.SetAsLastSibling();
                }

                // Watermark halus di tengah kertas portrait
                if (skin.Seal != null)
                {
                    GameObject seal = AddImage(paper, "Doc_SealWatermark", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(210f, 210f), new Color(0.059f, 0.153f, 0.267f, 0.022f), skin.Seal, Image.Type.Simple);
                    seal.transform.SetSiblingIndex(2);
                }

                // Blok Kepada Yth. resmi di kiri atas isi surat
                AddDocLabel(paper, "Doc_Recipient", "Kepada Yth.\nBapak/Ibu Pejabat Pembuat Komitmen (PPK)\nSatgas Penanganan Karhutla Kalimantan Tengah\ndi Palangka Raya", new Vector2(68f, -242f), new Vector2(460f, 72f), skin.Sans, 13, Ink, TextAnchor.UpperLeft, 1.12f);

                // Blok Tembusan di kiri bawah surat (di bawah level blok tanda tangan, sesuai Pict 3)
                AddDocLabel(paper, "Doc_Tembusan", "Tembusan:\n1. Yth. Gubernur Kalimantan Tengah (sebagai laporan)\n2. Yth. Kepala BPKAD Prov. Kalimantan Tengah\n3. Yth. Inspektorat Daerah Prov. Kalimantan Tengah\n4. Yth. Arsip Pertinggal BPBD", new Vector2(68f, -736f), new Vector2(360f, 92f), skin.Sans, 12, Ink, TextAnchor.UpperLeft, 1.15f);
                AddImage(paper, "Doc_TembusanLine", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(68f, -752f), new Vector2(62f, 1.2f), Ink);

                // Tanda tangan basah PPK di kanan bawah
                if (skin.Signature != null)
                {
                    GameObject sig = AddImage(paper, "Doc_Signature", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(362f, -626f), new Vector2(158f, 42f), new Color(0.055f, 0.120f, 0.250f, 0.92f), skin.Signature, Image.Type.Simple);
                    sig.transform.SetSiblingIndex(paper.childCount - 1);
                }
            }

            // Kop Surat Terpusat Tanpa Garis Melintang (persis template Pict 3)
            SetRect(canvas, "Letterhead_Band", new Vector2(0f, 0f), new Vector2(680f, 148f));
            SetImage(canvas, "Letterhead_Band", new Color(0.992f, 0.990f, 0.982f, 1f));
            SetImage(canvas, "Letterhead_Rule", Color.clear);
            Transform band = FindDeep(canvas.transform, "Letterhead_Band");
            if (band != null)
            {
                RemoveChild(band, "Letterhead_GoldRule");
                RemoveChild(band, "Letterhead_InnerRule");
                RemoveChild(band, "Letterhead_Accent");
            }
            if (paper != null)
            {
                RemoveChild(paper, "Letterhead_Rule_Thin");
            }

            SetText(canvas, "Letterhead_Title", "PEMERINTAH PROVINSI KALIMANTAN TENGAH\nBADAN PENANGGULANGAN BENCANA DAERAH", Ink);
            SetTextRect(canvas, "Letterhead_Title", new Vector2(56f, -92f), new Vector2(568f, 38f));
            StyleText(canvas, "Letterhead_Title", skin.SansBold, 14, Ink, TextAnchor.MiddleCenter, 1.12f, true, 12, 15);

            SetText(canvas, "Letterhead_Meta", "PALANGKA RAYA", Ink);
            SetTextRect(canvas, "Letterhead_Meta", new Vector2(56f, -132f), new Vector2(568f, 20f));
            StyleText(canvas, "Letterhead_Meta", skin.SansBold, 13, Ink, TextAnchor.MiddleCenter, 1f, true, 11, 13);

            // Nomor & Perihal (kiri sejajar, Perihal dua baris bergaris bawah sesuai Pict 3)
            SetText(canvas, "Doc_Meta1", "Nomor       :   047 / KUIT-BTT / VII / 2025", Ink);
            SetText(canvas, "Doc_Meta2", string.Empty, Color.clear);
            SetTextRect(canvas, "Doc_Meta1", new Vector2(68f, -168f), new Vector2(544f, 20f));
            SetTextRect(canvas, "Doc_Meta2", new Vector2(68f, -188f), new Vector2(10f, 10f));
            StyleText(canvas, "Doc_Meta1", skin.Sans, 13, Ink, TextAnchor.MiddleLeft, 1f, true, 11, 13);

            SetText(canvas, "Doc_Title", "Perihal      :   Kuitansi CV Cahaya Logistik\n                      Penanganan Darurat Karhutla", Ink);
            SetTextRect(canvas, "Doc_Title", new Vector2(68f, -188f), new Vector2(544f, 38f));
            StyleText(canvas, "Doc_Title", skin.Sans, 13, Ink, TextAnchor.UpperLeft, 1.12f, true, 11, 13);
            SetTextWrap(canvas, "Doc_Title", true);

            // Garis bawah Perihal (persis di bawah baris kedua Perihal)
            SetRect(canvas, "Doc_Divider", new Vector2(150f, -225f), new Vector2(210f, 1.2f));
            SetImage(canvas, "Doc_Divider", Ink);

            // Isi Surat Resmi 3 Bagian (Pembuka, Rincian Menjorok, Penutup — sesuai Pict 3)
            SetTextRect(canvas, "Doc_Body", new Vector2(68f, -326f), new Vector2(544f, 250f));
            StyleText(canvas, "Doc_Body", skin.Sans, 13, Ink, TextAnchor.UpperLeft, 1.22f, true, 11, 13);
            SetTextWrap(canvas, "Doc_Body", true);

            // Blok Tanda Tangan PPK di kanan bawah (sesuai tata letak Pict 3)
            SetText(canvas, "Doc_Sign1", "Palangka Raya, 14 Juli 2025\nA.n. Kepala Pelaksana BPBD", Ink);
            SetText(canvas, "Doc_Sign2", string.Empty, Color.clear);
            SetText(canvas, "Doc_SignName", "H. Sugianto, S.T., M.Si.\nPejabat Pembuat Komitmen (PPK)\nKoordinator Satgas Darurat BTT Karhutla", Ink);
            SetTextRect(canvas, "Doc_Sign1", new Vector2(344f, -590f), new Vector2(280f, 38f));
            SetTextRect(canvas, "Doc_Sign2", new Vector2(344f, -626f), new Vector2(10f, 10f));
            SetTextRect(canvas, "Doc_SignLine", new Vector2(344f, -685f), new Vector2(176f, 1.4f));
            SetTextRect(canvas, "Doc_SignName", new Vector2(344f, -668f), new Vector2(286f, 56f));
            StyleText(canvas, "Doc_Sign1", skin.Sans, 13, Ink, TextAnchor.UpperLeft, 1.15f, true, 10, 13);
            StyleText(canvas, "Doc_SignName", skin.SansBold, 13, Ink, TextAnchor.UpperLeft, 1.15f, true, 10, 13);
            SetImage(canvas, "Doc_SignLine", Ink);
            SetTextWrap(canvas, "Doc_SignName", true);

            // Stempel Basah Bulat Dinas menindih sisi kiri Tanda Tangan (persis Pict 3)
            Transform stamp = FindDeep(canvas.transform, "Stamp_Diterima");
            if (stamp is RectTransform stampRt)
            {
                stampRt.anchoredPosition = new Vector2(304f, -606f);
                stampRt.sizeDelta = new Vector2(128f, 128f);
                stampRt.localRotation = Quaternion.Euler(0f, 0f, -6f);
                stampRt.SetAsLastSibling();
                EditorUtility.SetDirty(stampRt);
            }

            if (stamp != null)
            {
                RemoveChild(stamp, "Stamp_CircleImg");
                if (skin.GovStampCircle != null)
                {
                    GameObject circ = AddImage(stamp, "Stamp_CircleImg", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.32f, 0.38f, 0.48f, 0.42f), skin.GovStampCircle, Image.Type.Simple);
                    circ.transform.SetSiblingIndex(0);
                }
            }

            SetRect(canvas, "Stamp_Bg", Vector2.zero, new Vector2(128f, 128f));
            SetImage(canvas, "Stamp_Bg", Color.clear);
            SetImage(canvas, "Stamp_TopLine", Color.clear);
            SetImage(canvas, "Stamp_BottomLine", Color.clear);
            SetImage(canvas, "Stamp_LeftLine", Color.clear);
            SetImage(canvas, "Stamp_RightLine", Color.clear);
            SetRect(canvas, "Stamp_Text", new Vector2(10f, -34f), new Vector2(108f, 60f));
            SetText(canvas, "Stamp_Text", "BPBD KALTENG\nMENUNGGU\nDISPOSISI", new Color(0.32f, 0.38f, 0.48f, 0.48f));
            StyleText(canvas, "Stamp_Text", skin.SansBold, 10, new Color(0.32f, 0.38f, 0.48f, 0.48f), TextAnchor.MiddleCenter, 1.05f, true, 8, 11);
            AddStampDetail(canvas, skin);

            // Tombol aksi ringkas di bagian paling bawah kertas portrait A4 (680 x 960)
            SetRect(canvas, "Doc_ButtonSep", new Vector2(48f, -844f), new Vector2(584f, 1.2f));
            SetImage(canvas, "Doc_ButtonSep", new Color(0.059f, 0.153f, 0.267f, 0.16f));

            SetRect(canvas, "Btn_Setuju", new Vector2(48f, -856f), new Vector2(194f, 44f));
            SetRect(canvas, "Btn_Tolak", new Vector2(254f, -856f), new Vector2(194f, 44f));
            SetRect(canvas, "Btn_Tutup", new Vector2(488f, -856f), new Vector2(144f, 44f));

            SetText(canvas, "Btn_Setuju_Label", "SETUJUI & CAP", Color.white);
            SetText(canvas, "Btn_Tolak_Label", "TOLAK BERKAS", Color.white);
            SetText(canvas, "Btn_Tutup_Label", "Tutup  (Esc)", new Color(0.96f, 0.97f, 0.98f, 1f));
            StyleText(canvas, "Btn_Setuju_Label", skin.SansBold, 14, Color.white, TextAnchor.MiddleCenter, 1f, true, 11, 14);
            StyleText(canvas, "Btn_Tolak_Label", skin.SansBold, 14, Color.white, TextAnchor.MiddleCenter, 1f, true, 11, 14);
            StyleText(canvas, "Btn_Tutup_Label", skin.SansBold, 13, new Color(0.96f, 0.97f, 0.98f, 1f), TextAnchor.MiddleCenter, 1f, true, 10, 13);
            SetTextWrap(canvas, "Btn_Tutup_Label", false);

            SetPanel(canvas, "Btn_Setuju", NavyButton, skin.PanelSmall, Image.Type.Sliced);
            SetPanel(canvas, "Btn_Tolak", new Color(0.545f, 0.118f, 0.118f, 1f), skin.PanelSmall, Image.Type.Sliced);
            SetPanel(canvas, "Btn_Tutup", new Color(0.200f, 0.255f, 0.333f, 1f), skin.PanelSmall, Image.Type.Sliced);
            AddButtonDepth(canvas, "Btn_Setuju", new Color(0.059f, 0.153f, 0.267f, 0.45f));
            AddButtonDepth(canvas, "Btn_Tolak", new Color(0.450f, 0.080f, 0.080f, 0.45f));
            AddButtonDepth(canvas, "Btn_Tutup", new Color(0.118f, 0.161f, 0.231f, 0.35f));

            SetTextRect(canvas, "Btn_Setuju_Consequence", new Vector2(48f, -903f), new Vector2(194f, 18f));
            SetTextRect(canvas, "Btn_Tolak_Consequence", new Vector2(254f, -903f), new Vector2(194f, 18f));
            StyleText(canvas, "Btn_Setuju_Consequence", skin.SansBold, 11, Muted, TextAnchor.MiddleCenter, 1f, true, 9, 11);
            StyleText(canvas, "Btn_Tolak_Consequence", skin.SansBold, 11, Muted, TextAnchor.MiddleCenter, 1f, true, 9, 11);

            SetTextRect(canvas, "Doc_Foot", new Vector2(48f, -930f), new Vector2(584f, 18f));
            SetText(canvas, "Doc_Foot", "Berkas 1 dari 2  \u2022  Tekan Esc untuk kembali ke meja", Muted);
            StyleText(canvas, "Doc_Foot", skin.Sans, 11, Muted, TextAnchor.MiddleLeft, 1f, true, 9, 11);
            AddDocumentRule(canvas, "Doc_FootRule", 48f, -925f, 584f, 1f, new Color(0.059f, 0.153f, 0.267f, 0.14f));
        }

        private static void AddDocLabel(Transform paper, string name, string content, Vector2 pos, Vector2 size, Font font, int fontSize, Color color, TextAnchor align, float lineSpacing)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(paper, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text t = go.GetComponent<Text>();
            t.text = content;
            t.font = font;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            t.lineSpacing = lineSpacing;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.raycastTarget = false;
        }

        private static void RevampPhoneCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("Phone_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);

            SetImage(canvas, "Phone_Dim", new Color(0.030f, 0.036f, 0.044f, 0.80f));
            SetRect(canvas, "Phone_Shadow", new Vector2(8f, -8f), new Vector2(820f, 650f));
            SetImage(canvas, "Phone_Shadow", new Color(0.010f, 0.012f, 0.016f, 0.50f));
            SetRect(canvas, "Phone_Panel", Vector2.zero, new Vector2(820f, 650f));
            SetImage(canvas, "Phone_Panel", Paper);

            Transform panel = FindDeep(canvas.transform, "Phone_Panel");
            if (panel != null)
            {
                // Hapus artifak notch & siluet bulat
                RemoveChild(panel, "Phone_Clip");
                RemoveChild(panel, "Phone_MarginLine");
                RemoveChild(panel, "Phone_Speaker");
                RemoveChild(panel, "Phone_Ruled");
                RemoveChild(panel, "Caller_Photo_Frame");
                RemoveChild(panel, "Caller_Photo_Bg");
                RemoveChild(panel, "Caller_Silhouette");
                RemoveChild(panel, "Quote_Line");
                RemoveChild(panel, "Phone_PaperGrain");
                RemoveChild(panel, "Phone_HeaderBar");
                RemoveChild(panel, "Phone_TranscriptBg");

                AddPaperGrain(panel, skin, 0.05f, new Rect(0f, 0f, 1f, 1f));

                GameObject headerBar = AddImage(panel, "Phone_HeaderBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 52f), Navy);
                headerBar.transform.SetSiblingIndex(1);

                GameObject transcriptBg = AddImage(panel, "Phone_TranscriptBg", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -154f), new Vector2(764f, 152f), new Color(0.941f, 0.925f, 0.882f, 1f), skin.PanelSmall, Image.Type.Sliced);
                Outline tOutline = transcriptBg.AddComponent<Outline>();
                tOutline.effectColor = new Color(0.800f, 0.770f, 0.700f, 1f);
                tOutline.effectDistance = new Vector2(1f, -1f);
                transcriptBg.transform.SetSiblingIndex(2);
            }

            SetRect(canvas, "Phone_Top", Vector2.zero, new Vector2(820f, 2f));
            SetRect(canvas, "Phone_Bottom", new Vector2(0f, -648f), new Vector2(820f, 2f));
            SetRect(canvas, "Phone_Left", Vector2.zero, new Vector2(2f, 650f));
            SetRect(canvas, "Phone_Right", new Vector2(818f, 0f), new Vector2(2f, 650f));
            SetImage(canvas, "Phone_Top", Navy);
            SetImage(canvas, "Phone_Bottom", Navy);
            SetImage(canvas, "Phone_Left", Navy);
            SetImage(canvas, "Phone_Right", Navy);

            SetText(canvas, "Call_Label", "PESAWAT TELEPON DINAS", new Color(0.90f, 0.93f, 0.96f, 1f));
            SetTextRect(canvas, "Call_Label", new Vector2(28f, -12f), new Vector2(460f, 28f));
            StyleText(canvas, "Call_Label", skin.SansBold, 14, new Color(0.90f, 0.93f, 0.96f, 1f), TextAnchor.MiddleLeft, 1f, true, 11, 14);

            SetTextRect(canvas, "Call_Time", new Vector2(630f, -12f), new Vector2(162f, 28f));
            StyleText(canvas, "Call_Time", skin.MonoBold, 15, new Color(0.950f, 0.790f, 0.490f, 1f), TextAnchor.MiddleRight, 1f, true, 12, 15);

            SetTextRect(canvas, "Call_Name", new Vector2(28f, -68f), new Vector2(764f, 38f));
            StyleText(canvas, "Call_Name", skin.SansBold, 25, Ink, TextAnchor.MiddleLeft, 1f, true, 16, 25);

            SetRect(canvas, "Call_Dot", new Vector2(30f, -118f), new Vector2(10f, 10f));
            SetImage(canvas, "Call_Dot", new Color(0.140f, 0.660f, 0.360f, 1f), skin.Circle, Image.Type.Simple);
            SetTextRect(canvas, "Call_Sub", new Vector2(48f, -111f), new Vector2(560f, 24f));
            SetText(canvas, "Call_Sub", "Pesawat 02  \u2022  Saluran Terhubung", new Color(0.110f, 0.450f, 0.250f, 1f));
            StyleText(canvas, "Call_Sub", skin.SansBold, 13, new Color(0.110f, 0.450f, 0.250f, 1f), TextAnchor.MiddleLeft, 1f, true, 10, 13);

            SetRect(canvas, "Phone_Divider", new Vector2(28f, -142f), new Vector2(764f, 1.5f));
            SetImage(canvas, "Phone_Divider", new Color(0.059f, 0.153f, 0.267f, 0.18f));

            SetTextRect(canvas, "Call_Quote", new Vector2(46f, -168f), new Vector2(728f, 124f));
            StyleText(canvas, "Call_Quote", skin.Courier, 18, Ink, TextAnchor.UpperLeft, 1.24f, true, 13, 18);
            SetTextWrap(canvas, "Call_Quote", true);

            StyleChoice(canvas, skin, "Choice_Terima", "1", "Terima tawaran", "Terima uang koordinasi  \u2022  Korupsi +8, Kecurigaan +4", new Vector2(28f, -324f), new Color(0.086f, 0.396f, 0.204f, 1f));
            StyleChoice(canvas, skin, "Choice_Tolak", "2", "Tolak sesuai prosedur", "Minta ikuti prosedur lelang  \u2022  Kecurigaan +1", new Vector2(28f, -398f), new Color(0.600f, 0.350f, 0.060f, 1f));
            StyleChoice(canvas, skin, "Choice_Laporkan", "3", "Laporkan ke Inspektorat", "Laporkan indikasi gratifikasi  \u2022  Kecurigaan -2", new Vector2(28f, -472f), new Color(0.545f, 0.118f, 0.118f, 1f));

            SetRect(canvas, "Phone_FootDiv", new Vector2(28f, -562f), new Vector2(764f, 1f));
            SetImage(canvas, "Phone_FootDiv", new Color(0.059f, 0.153f, 0.267f, 0.18f));
            SetText(canvas, "Phone_Foot1", "Tekan angka 1, 2, atau 3 untuk merespons", Navy);
            SetText(canvas, "Phone_Foot2", "Setiap keputusan tercatat dalam berita acara posko", Muted);
            SetText(canvas, "Phone_Foot3", "Esc: Tutup pesawat telepon", Muted);
            SetTextRect(canvas, "Phone_Foot1", new Vector2(28f, -574f), new Vector2(380f, 22f));
            SetTextRect(canvas, "Phone_Foot2", new Vector2(410f, -574f), new Vector2(382f, 22f));
            SetTextRect(canvas, "Phone_Foot3", new Vector2(28f, -602f), new Vector2(380f, 22f));
            StyleText(canvas, "Phone_Foot1", skin.SansBold, 12, Navy, TextAnchor.MiddleLeft, 1f, true, 10, 12);
            StyleText(canvas, "Phone_Foot2", skin.Sans, 11, Muted, TextAnchor.MiddleRight, 1f, true, 9, 11);
            StyleText(canvas, "Phone_Foot3", skin.Sans, 11, Muted, TextAnchor.MiddleLeft, 1f, true, 9, 11);
        }

        private static void StyleChoice(GameObject canvas, UiSkin skin, string row, string number, string main, string sub, Vector2 pos, Color accent)
        {
            SetRect(canvas, row, pos, new Vector2(764f, 64f));
            SetPanel(canvas, row, Color.white, skin.PanelSmall, Image.Type.Sliced);

            Transform rowTransform = FindDeep(canvas.transform, row);
            if (rowTransform != null)
            {
                // Hapus strip kiri ala Tailwind & panah chevron
                RemoveChild(rowTransform, row + "_Tab");
                Transform chevron = rowTransform.Find(row + "_Chevron");
                if (chevron != null)
                {
                    chevron.gameObject.SetActive(false);
                }

                Image img = rowTransform.GetComponent<Image>();
                if (img != null)
                {
                    ClearEffects(img.gameObject);
                    Outline outline = img.gameObject.AddComponent<Outline>();
                    outline.effectColor = new Color(0.796f, 0.835f, 0.882f, 1f);
                    outline.effectDistance = new Vector2(1f, -1f);
                    outline.useGraphicAlpha = true;

                    Shadow shadow = img.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0f, 0f, 0f, 0.08f);
                    shadow.effectDistance = new Vector2(0f, -2f);
                    shadow.useGraphicAlpha = true;
                }
            }

            SetRect(canvas, row + "_NumBg", new Vector2(14f, -14f), new Vector2(36f, 36f));
            SetImage(canvas, row + "_NumBg", accent, skin.PanelSmall, Image.Type.Sliced);
            SetTextRect(canvas, row + "_Num", new Vector2(14f, -14f), new Vector2(36f, 36f));
            SetText(canvas, row + "_Num", number, Color.white);
            StyleText(canvas, row + "_Num", skin.MonoBold, 16, Color.white, TextAnchor.MiddleCenter, 1f, true, 12, 16);

            SetTextRect(canvas, row + "_Main", new Vector2(66f, -8f), new Vector2(676f, 26f));
            SetText(canvas, row + "_Main", main, Ink);
            StyleText(canvas, row + "_Main", skin.SansBold, 17, Ink, TextAnchor.MiddleLeft, 1f, true, 13, 17);

            SetTextRect(canvas, row + "_Sub", new Vector2(66f, -35f), new Vector2(676f, 22f));
            SetText(canvas, row + "_Sub", sub, Muted);
            StyleText(canvas, row + "_Sub", skin.Sans, 13, Muted, TextAnchor.MiddleLeft, 1f, true, 10, 13);
        }

        private static void RevampMonitorCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("Monitor_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);

            SetImage(canvas, "Monitor_Dim", new Color(0.030f, 0.036f, 0.044f, 0.88f));

            // Pastikan Monitor_Terminal tidak ikut terhapus saat membangun ulang XP_Sipd_Window
            Transform terminalTf = FindDeep(canvas.transform, "Monitor_Terminal");
            if (terminalTf != null && terminalTf.parent != canvas.transform)
            {
                terminalTf.SetParent(canvas.transform, false);
            }

            BuildXpDesktop(canvas, skin);

            Color govNavy = new Color(0.031f, 0.137f, 0.337f, 1f);
            Color govHero = new Color(0.055f, 0.227f, 0.518f, 1f);
            Color govPageBg = new Color(0.957f, 0.969f, 0.988f, 1f);

            SetImage(canvas, "Monitor_Terminal", govPageBg);
            AddWindowFrame(canvas, skin);

            if (terminalTf != null)
            {
                RemoveChild(terminalTf, "Portal_Hero");
                RemoveChild(terminalTf, "Portal_HeroWave");
                RemoveChild(terminalTf, "Hero_SearchPill");
                RemoveChild(terminalTf, "Gov_Logo");
                RemoveChild(terminalTf, "Gov_Flag");
                RemoveChild(terminalTf, "Header_VertLine");
                RemoveChild(terminalTf, "Header_SubTitle");
                RemoveChild(terminalTf, "Kpi_WideBg");
                for (var k = 0; k < 5; k++)
                {
                    RemoveChild(terminalTf, "Kpi_Card_" + k);
                }
            }

            // 1. Top Deep-Navy Header Bar (#082356) persis Pict 1 / BPS Template
            SetImage(canvas, "Terminal_Top", AppGrid);
            SetImage(canvas, "Terminal_Bottom", AppGrid);
            SetImage(canvas, "Terminal_Left", AppGrid);
            SetImage(canvas, "Terminal_Right", AppGrid);
            SetRect(canvas, "Terminal_Header", Vector2.zero, new Vector2(1500f, 64f));
            SetImage(canvas, "Terminal_Header", govNavy);

            Sprite heroSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/PortalHero_Bg.png");

            if (terminalTf != null)
            {
                GameObject hero = AddImage(terminalTf, "Portal_Hero", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -64f), new Vector2(1500f, 136f), heroSprite != null ? Color.white : govHero, heroSprite, Image.Type.Simple);
                Transform headerTf = FindDeep(terminalTf, "Terminal_Header");
                if (headerTf != null)
                {
                    hero.transform.SetSiblingIndex(headerTf.GetSiblingIndex() + 1);
                }

                // Garis emas tipis di bagian bawah Hero Banner sesuai template Pict 1
                AddImage(hero.transform, "Hero_GoldRule", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 3f), new Color(0.851f, 0.655f, 0.149f, 1f));

                if (skin.GovLogoSipd != null)
                {
                    AddImage(terminalTf, "Gov_Logo", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -10f), new Vector2(44f, 44f), Color.white, skin.GovLogoSipd, Image.Type.Simple);
                }

                // Garis pemisah vertikal putih di samping logo
                AddImage(terminalTf, "Header_VertLine", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(96f, -13f), new Vector2(1.5f, 38f), new Color(1f, 1f, 1f, 0.45f));

                // Subjudul baris kedua pada header kiri
                AddPortalText(terminalTf, "Header_SubTitle", "PORTAL SIPD PENANGANAN KARHUTLA", new Vector2(112f, -34f), new Vector2(480f, 20f), skin.Sans, 12, new Color(0.78f, 0.87f, 0.98f, 1f), TextAnchor.MiddleLeft);
            }

            SetTextRect(canvas, "Terminal_Title", new Vector2(112f, -10f), new Vector2(520f, 24f));
            SetText(canvas, "Terminal_Title", "PEMERINTAH PROVINSI KALIMANTAN TENGAH", Color.white);
            StyleText(canvas, "Terminal_Title", skin.SansBold, 16, Color.white, TextAnchor.MiddleLeft, 1f, true, 13, 16);

            // Sembunyikan indikator lama (Online_Dot & Online_Label) agar kanan atas bersih seperti template Pict 1
            SetRect(canvas, "Online_Dot", new Vector2(1490f, -2f), Vector2.zero);
            SetImage(canvas, "Online_Dot", Color.clear);
            SetRect(canvas, "Online_Label", new Vector2(1490f, -2f), Vector2.zero);
            SetText(canvas, "Online_Label", string.Empty, Color.clear);
            AddHeaderRule(canvas);

            // 2. Link Navigasi Horizontal Uppercase tanpa background kotak + garis bawah kuning-emas (#F5A623)
            string[] tabNames = { "Tab_ALOKASI", "Tab_HOTSPOT", "Tab_REALISASI", "Tab_PENGAJUAN" };
            string[] tabLblNames = { "Tab_Label_ALOKASI", "Tab_Label_HOTSPOT", "Tab_Label_REALISASI", "Tab_Label_PENGAJUAN" };
            string[] tabTexts = { "ALOKASI ANGGARAN", "SEBARAN HOTSPOT", "ARSIP HARIAN", "LAPORAN HARIAN" };
            float[] tabX = { 716f, 916f, 1112f, 1274f };
            float[] tabW = { 184f, 180f, 146f, 174f };

            for (var i = 0; i < tabNames.Length; i++)
            {
                SetRect(canvas, tabNames[i], new Vector2(tabX[i], -10f), new Vector2(tabW[i], 44f));
                SetPanel(canvas, tabNames[i], Color.clear, null, Image.Type.Simple);
                Transform tabTf = FindDeep(canvas.transform, tabNames[i]);
                if (tabTf != null)
                {
                    ClearEffects(tabTf.gameObject);
                }
                SetTextRect(canvas, tabLblNames[i], new Vector2(tabX[i], -10f), new Vector2(tabW[i], 44f));
                SetText(canvas, tabLblNames[i], tabTexts[i], i == 0 ? Color.white : new Color(0.86f, 0.915f, 0.985f, 1f));
                StyleText(canvas, tabLblNames[i], skin.SansBold, 13, i == 0 ? Color.white : new Color(0.86f, 0.915f, 0.985f, 1f), TextAnchor.MiddleCenter, 1f, true, 11, 13);
            }

            AddTabBars(canvas);
            SetRect(canvas, "Tab_Line", new Vector2(0f, -63f), new Vector2(1500f, 1f));
            SetImage(canvas, "Tab_Line", new Color(1f, 1f, 1f, 0.14f));

            // 3. Hero Banner Kiri: Judul Besar Sans-Serif & Subjudul Status Live (tanpa pill putih)
            SetTextRect(canvas, "Content_Title", new Vector2(52f, -80f), new Vector2(960f, 44f));
            SetText(canvas, "Content_Title", "Alokasi Anggaran Penanganan Karhutla", Color.white);
            StyleText(canvas, "Content_Title", skin.SansBold, 31, Color.white, TextAnchor.MiddleLeft, 1f, true, 20, 32);

            SetTextRect(canvas, "Content_Sub", new Vector2(52f, -132f), new Vector2(920f, 40f));
            SetText(canvas, "Content_Sub", "Hari 1  \u2022  09:00 WIB  \u2022  Anggaran Tahap 1: Rp 310.000.000", new Color(0.92f, 0.96f, 1f, 1f));
            StyleText(canvas, "Content_Sub", skin.Sans, 15, new Color(0.92f, 0.96f, 1f, 1f), TextAnchor.MiddleLeft, 1.15f, true, 12, 16);

            // 4. Bar Ringkasan KPI Putih Lebar ala Pict 1 / BPS (diisi live oleh SipdRevampView.RefreshKpi)
            if (terminalTf != null)
            {
                BuildHeroKpiCards(terminalTf, skin);
            }

            // 5. Area Kerja Bawah (Tabel Anggaran + Rekapitulasi Anggaran — diisi live oleh SipdRevampView)
            SetRect(canvas, "Table_Panel", new Vector2(34f, -320f), new Vector2(1056f, 448f));
            SetImage(canvas, "Table_Panel", Color.white);
            AddBoxOutline(canvas, "Table_Panel", new Color(0.80f, 0.85f, 0.91f, 1f));

            SetImage(canvas, "Table_Head", AppTableHead);
            SetText(canvas, "H_KODE", "KODE", AppText);
            SetText(canvas, "H_PROGRAM", "POS ANGGARAN", AppText);
            SetText(canvas, "H_ANGGARAN", "ANGGARAN", AppText);
            SetText(canvas, "H_STATUS", "STATUS", AppText);
            SetTextRect(canvas, "H_KODE", new Vector2(16f, 0f), new Vector2(90f, 40f));
            SetTextRect(canvas, "H_PROGRAM", new Vector2(110f, 0f), new Vector2(390f, 40f));
            SetTextRect(canvas, "H_ANGGARAN", new Vector2(510f, 0f), new Vector2(200f, 40f));
            SetTextRect(canvas, "H_STATUS", new Vector2(830f, 0f), new Vector2(190f, 40f));
            StyleText(canvas, "H_KODE", skin.SansBold, 12, AppText, TextAnchor.MiddleLeft, 1f, true, 10, 12);
            StyleText(canvas, "H_PROGRAM", skin.SansBold, 12, AppText, TextAnchor.MiddleLeft, 1f, true, 10, 12);
            StyleText(canvas, "H_ANGGARAN", skin.SansBold, 12, AppText, TextAnchor.MiddleRight, 1f, true, 10, 12);
            StyleText(canvas, "H_STATUS", skin.SansBold, 12, AppText, TextAnchor.MiddleCenter, 1f, true, 10, 12);

            string[] kodes = { "5.1.02.01", "5.1.02.02", "5.1.02.03", "5.1.02.99" };
            string[] progs =
            {
                "Damkar Lapangan",
                "Water Bombing",
                "Logistik & Masker Warga",
                "Lain-lain / Operasional"
            };
            string[] amounts = { "Rp 60.000.000", "Rp 120.000.000", "Rp 85.000.000", "Rp 45.000.000" };
            string[] statuses = { "AKTIF", "AKTIF", "AKTIF", "AKTIF" };

            Transform tablePanel = FindDeep(canvas.transform, "Table_Panel");
            for (var r = 0; r < 4; r++)
            {
                float y = -44f - r * 50f;
                SetRect(canvas, "Table_Row_" + r, new Vector2(0f, y), new Vector2(1056f, 50f));
                SetImage(canvas, "Table_Row_" + r, r % 2 == 0 ? AppRowA : AppRowB);
                SetRect(canvas, "Table_Row_Line_" + r, new Vector2(0f, y - 49f), new Vector2(1056f, 1f));
                SetImage(canvas, "Table_Row_Line_" + r, AppGrid);

                SetTextRect(canvas, "R_" + r + "_KODE", new Vector2(16f, y - 2f), new Vector2(90f, 24f));
                SetTextRect(canvas, "R_" + r + "_PROG", new Vector2(110f, y - 2f), new Vector2(390f, 24f));
                SetTextRect(canvas, "R_" + r + "_ANGGARAN", new Vector2(510f, y - 2f), new Vector2(200f, 24f));
                SetTextRect(canvas, "R_" + r + "_STATUS", new Vector2(830f, y - 14f), new Vector2(190f, 26f));

                Color rowText = r == 3 ? AppTextMuted : AppText;
                SetText(canvas, "R_" + r + "_KODE", kodes[r], rowText);
                SetText(canvas, "R_" + r + "_PROG", progs[r], rowText);
                SetText(canvas, "R_" + r + "_ANGGARAN", amounts[r], rowText);
                SetText(canvas, "R_" + r + "_STATUS", statuses[r], AppGreenText);

                StyleText(canvas, "R_" + r + "_KODE", skin.Mono, 13, rowText, TextAnchor.MiddleLeft, 1f, true, 10, 13);
                StyleText(canvas, "R_" + r + "_PROG", skin.Sans, 14, rowText, TextAnchor.MiddleLeft, 1f, true, 10, 14);
                StyleText(canvas, "R_" + r + "_ANGGARAN", skin.MonoBold, 14, rowText, TextAnchor.MiddleRight, 1f, true, 10, 14);
                StyleText(canvas, "R_" + r + "_STATUS", skin.SansBold, 10, AppGreenText, TextAnchor.MiddleCenter, 1f, true, 9, 10);

                if (tablePanel != null)
                {
                    RemoveChild(tablePanel, "R_" + r + "_StatusPill");
                    GameObject pill = AddImage(tablePanel, "R_" + r + "_StatusPill", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(830f, y - 14f), new Vector2(190f, 26f), AppGreenBg, skin.PanelSmall, Image.Type.Sliced);
                    Transform statusTxt = FindDeep(tablePanel, "R_" + r + "_STATUS");
                    if (statusTxt != null)
                    {
                        pill.transform.SetSiblingIndex(statusTxt.GetSiblingIndex());
                    }
                }
            }

            // Panel Catatan Audit Sistem (kompak & bersih di bawah 4 baris tabel)
            if (tablePanel != null)
            {
                RemoveChild(tablePanel, "Log_Bg");
                GameObject logBg = AddImage(tablePanel, "Log_Bg", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -258f), new Vector2(1020f, 154f), AppRowB, skin.PanelSmall, Image.Type.Sliced);
                Outline logOutline = logBg.AddComponent<Outline>();
                logOutline.effectColor = AppGrid;
                logOutline.effectDistance = new Vector2(1f, -1f);
                Transform logSep = FindDeep(tablePanel, "Log_Separator");
                if (logSep != null)
                {
                    logBg.transform.SetSiblingIndex(logSep.GetSiblingIndex() + 1);
                }
            }

            SetRect(canvas, "Log_Separator", new Vector2(18f, -250f), new Vector2(1020f, 1f));
            SetImage(canvas, "Log_Separator", AppGrid);
            SetTextRect(canvas, "Log_Title", new Vector2(34f, -268f), new Vector2(400f, 22f));
            SetTextRect(canvas, "Log_1", new Vector2(34f, -296f), new Vector2(960f, 22f));
            SetTextRect(canvas, "Log_2", new Vector2(34f, -320f), new Vector2(960f, 22f));
            SetTextRect(canvas, "Log_3", new Vector2(34f, -344f), new Vector2(960f, 22f));
            SetTextRect(canvas, "Log_Foot", new Vector2(34f, -378f), new Vector2(960f, 20f));

            SetText(canvas, "Log_Title", "CATATAN ALOKASI & AUDIT SISTEM", AppText);
            SetText(canvas, "Log_1", "POS: Damkar Rp 60.000.000  |  Water Bombing Rp 120.000.000", AppTextSub);
            SetText(canvas, "Log_2", "LOGISTIK: Rp 85.000.000  |  LAIN-LAIN: Rp 45.000.000  |  POTONGAN: Rp 0", AppTextSub);
            SetText(canvas, "Log_3", "STATUS: Draf alokasi. Perubahan belum disahkan dan belum mengikat.", AppTextSub);
            SetText(canvas, "Log_Foot", "Seluruh transaksi tercatat otomatis untuk pemeriksaan Inspektorat Daerah & BPK.", AppTextMuted);

            StyleText(canvas, "Log_Title", skin.SansBold, 12, AppText, TextAnchor.MiddleLeft, 1f, true, 10, 12);
            StyleText(canvas, "Log_1", skin.Sans, 13, AppTextSub, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Log_2", skin.Sans, 13, AppTextSub, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Log_3", skin.Sans, 13, AppTextSub, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Log_Foot", skin.SansBold, 11, AppTextMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);

            // Panel Rekapitulasi Kanan
            SetRect(canvas, "Summary_Panel", new Vector2(1108f, -320f), new Vector2(358f, 448f));
            SetImage(canvas, "Summary_Panel", Color.white);
            AddBoxOutline(canvas, "Summary_Panel", new Color(0.80f, 0.85f, 0.91f, 1f));
            SetImage(canvas, "Summary_Line", AppGrid);

            SetText(canvas, "Summary_Title", "ALOKASI ANGGARAN BTT", AppText);
            SetText(canvas, "Summary_TotalLabel", "TOTAL ANGGARAN", AppTextMuted);
            SetText(canvas, "Summary_Total", "Rp 310.000.000", AppText);
            SetText(canvas, "Summary_AbsLabel", "POTONGAN (SKIM)", AppTextMuted);
            SetText(canvas, "Summary_Abs", "Rp 0 (0%)", AppWarnText);
            SetText(canvas, "Summary_SisaLabel", "ANGGARAN EFEKTIF", AppTextMuted);
            SetText(canvas, "Summary_Sisa", "Rp 310.000.000", AppText);
            SetTextRect(canvas, "Summary_Title", new Vector2(18f, -10f), new Vector2(322f, 22f));
            SetTextRect(canvas, "Summary_TotalLabel", new Vector2(160f, -40f), new Vector2(180f, 16f));
            SetTextRect(canvas, "Summary_Total", new Vector2(160f, -56f), new Vector2(180f, 24f));
            SetTextRect(canvas, "Summary_AbsLabel", new Vector2(160f, -84f), new Vector2(180f, 16f));
            SetTextRect(canvas, "Summary_Abs", new Vector2(160f, -100f), new Vector2(180f, 22f));
            SetTextRect(canvas, "Summary_SisaLabel", new Vector2(160f, -126f), new Vector2(180f, 16f));
            SetTextRect(canvas, "Summary_Sisa", new Vector2(160f, -142f), new Vector2(180f, 22f));
            SetRect(canvas, "Summary_Track", new Vector2(22f, -172f), new Vector2(314f, 12f));
            SetRect(canvas, "Summary_Fill", new Vector2(22f, -172f), new Vector2(4f, 12f));
            SetImage(canvas, "Summary_Track", new Color(0.886f, 0.910f, 0.941f, 1f));
            SetImage(canvas, "Summary_Fill", AppAccent);

            Transform summaryPanel = FindDeep(canvas.transform, "Summary_Panel");
            if (summaryPanel != null)
            {
                Transform warnAccent = FindDeep(summaryPanel, "Summary_WarnAccent");
                if (warnAccent != null)
                {
                    warnAccent.gameObject.SetActive(false);
                }
            }

            SetRect(canvas, "Summary_WarnBg", new Vector2(18f, -214f), new Vector2(322f, 82f));
            SetImage(canvas, "Summary_WarnBg", AppWarnBoxBg);
            AddBoxOutline(canvas, "Summary_WarnBg", AppWarnBorder);

            SetTextRect(canvas, "Summary_Warn1", new Vector2(30f, -222f), new Vector2(298f, 18f));
            SetTextRect(canvas, "Summary_Warn2", new Vector2(30f, -242f), new Vector2(298f, 48f));
            SetText(canvas, "Summary_Warn1", "ALOKASI BELUM DISAHKAN", AppWarnText);
            SetText(canvas, "Summary_Warn2", "Geser slider pos, atur potongan, lalu tekan SAHKAN ALOKASI.", AppWarnText);
            SetTextRect(canvas, "Summary_Foot", new Vector2(18f, -378f), new Vector2(322f, 20f));
            SetText(canvas, "Summary_Foot", "Verifikasi: BPKAD Provinsi Kalimantan Tengah", AppTextMuted);

            StyleText(canvas, "Summary_Title", skin.SansBold, 13, AppText, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Summary_TotalLabel", skin.SansBold, 9, AppTextMuted, TextAnchor.MiddleLeft, 1f, true, 8, 9);
            StyleText(canvas, "Summary_Total", skin.MonoBold, 15, AppText, TextAnchor.MiddleLeft, 1f, true, 11, 15);
            StyleText(canvas, "Summary_AbsLabel", skin.SansBold, 9, AppTextMuted, TextAnchor.MiddleLeft, 1f, true, 8, 9);
            StyleText(canvas, "Summary_Abs", skin.MonoBold, 13, AppWarnText, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Summary_SisaLabel", skin.SansBold, 9, AppTextMuted, TextAnchor.MiddleLeft, 1f, true, 8, 9);
            StyleText(canvas, "Summary_Sisa", skin.MonoBold, 13, AppText, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Summary_Warn1", skin.SansBold, 10, AppWarnText, TextAnchor.MiddleLeft, 1f, true, 9, 10);
            StyleText(canvas, "Summary_Warn2", skin.Sans, 11, AppWarnText, TextAnchor.UpperLeft, 1.12f, true, 9, 11);
            StyleText(canvas, "Summary_Foot", skin.Sans, 9, AppTextMuted, TextAnchor.MiddleLeft, 1f, true, 8, 9);

            SetRect(canvas, "Terminal_BottomBar", new Vector2(0f, -778f), new Vector2(1500f, 42f));
            SetImage(canvas, "Terminal_BottomBar", govNavy);
            SetTextRect(canvas, "Terminal_BottomText", new Vector2(150f, -778f), new Vector2(1200f, 42f));
            SetText(canvas, "Terminal_BottomText", "Portal resmi pengelolaan anggaran darurat \u2022 Pemerintah Provinsi Kalimantan Tengah", Color.white);
            StyleText(canvas, "Terminal_BottomText", skin.SansBold, 14, Color.white, TextAnchor.MiddleCenter, 1f, true, 11, 14);
            SetText(canvas, "Terminal_Cursor", string.Empty, Color.clear);

            Transform bottom = FindDeep(canvas.transform, "Terminal_BottomBar");
            if (bottom != null)
            {
                RemoveChild(bottom, "Cursor_Block");
                RemoveChild(bottom, "Simulasi_Badge");
                GameObject simBadge = AddImage(bottom, "Simulasi_Badge", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(118f, 26f), new Color(0.55f, 0.62f, 0.72f, 0.55f), skin.PanelSmall, Image.Type.Sliced);
                AddPortalText(simBadge.transform, "Label", "F1\u2013F4 MENU", Vector2.zero, new Vector2(118f, 26f), skin.SansBold, 11, new Color(0.94f, 0.97f, 1f, 1f), TextAnchor.MiddleCenter);
            }

            BuildBudgetControls(canvas, skin);

            // Bangun isi Tab 2, 3, 4 agar tidak kosong saat diklik
            BuildMonitorSecondaryTabs(canvas, skin);

            // Bungkus Monitor_Terminal ke dalam jendela Internet Explorer Windows XP (awal nonaktif agar desktop tampil lebih dulu)
            WrapSipdInXpBrowser(canvas, skin);
        }

        private static void BuildBudgetControls(GameObject canvas, UiSkin skin)
        {
            Transform tablePanel = FindDeep(canvas.transform, "Table_Panel");
            Transform summaryPanel = FindDeep(canvas.transform, "Summary_Panel");
            if (summaryPanel == null)
            {
                return;
            }

            BudgetSettings defaults = BudgetSettings.Default;
            var positionSliders = new Slider[4];
            for (var r = 0; r < 4; r++)
            {
                if (tablePanel == null)
                {
                    continue;
                }

                RemoveChild(tablePanel, "Budget_Slider_" + r);
                float y = -44f - r * 50f;
                long amount = ((BudgetCategory)r) switch
                {
                    BudgetCategory.Damkar => defaults.damkar,
                    BudgetCategory.WaterBombing => defaults.waterBombing,
                    BudgetCategory.Logistik => defaults.logistik,
                    _ => defaults.lainLain
                };
                positionSliders[r] = AddBudgetSlider(
                    tablePanel,
                    "Budget_Slider_" + r,
                    new Vector2(110f, y - 32f),
                    new Vector2(700f, 14f),
                    skin,
                    (float)amount / defaults.totalBudget);
            }

            Transform oldTrack = FindDeep(summaryPanel, "Summary_Track");
            if (oldTrack != null)
            {
                oldTrack.gameObject.SetActive(false);
            }

            Transform oldFill = FindDeep(summaryPanel, "Summary_Fill");
            if (oldFill != null)
            {
                oldFill.gameObject.SetActive(false);
            }

            Transform oldLine = FindDeep(summaryPanel, "Summary_Line");
            if (oldLine != null)
            {
                oldLine.gameObject.SetActive(false);
            }

            RemoveChild(summaryPanel, "Summary_Pie");
            GameObject pieGo = new GameObject("Summary_Pie", typeof(RectTransform), typeof(CanvasRenderer), typeof(PieChartGraphic));
            pieGo.transform.SetParent(summaryPanel, false);
            RectTransform pieRect = (RectTransform)pieGo.transform;
            pieRect.anchorMin = new Vector2(0f, 1f);
            pieRect.anchorMax = new Vector2(0f, 1f);
            pieRect.pivot = new Vector2(0f, 1f);
            pieRect.anchoredPosition = new Vector2(18f, -38f);
            pieRect.sizeDelta = new Vector2(130f, 130f);
            PieChartGraphic pie = pieGo.GetComponent<PieChartGraphic>();
            pie.raycastTarget = false;

            RemoveChild(summaryPanel, "Summary_SkimLabel");
            AddPortalText(summaryPanel, "Summary_SkimLabel", "POTONGAN ANGGARAN (0-15%)", new Vector2(18f, -170f), new Vector2(322f, 18f), skin.SansBold, 10, AppText, TextAnchor.MiddleLeft);
            StyleText(canvas, "Summary_SkimLabel", skin.SansBold, 10, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 10);

            RemoveChild(summaryPanel, "Summary_SkimSlider");
            Slider skimSlider = AddBudgetSlider(summaryPanel, "Summary_SkimSlider", new Vector2(18f, -190f), new Vector2(322f, 16f), skin, 0f);

            RemoveChild(summaryPanel, "Summary_Commit");
            GameObject commitGo = AddImage(summaryPanel, "Summary_Commit", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -304f), new Vector2(322f, 44f), NavyButton, skin.PanelSmall, Image.Type.Sliced);
            Image commitImage = commitGo.GetComponent<Image>();
            commitImage.raycastTarget = true;
            Button commit = commitGo.AddComponent<Button>();
            commit.targetGraphic = commitImage;
            commit.navigation = new Navigation { mode = Navigation.Mode.None };
            AddPortalText(commitGo.transform, "Label", "SAHKAN ALOKASI", Vector2.zero, new Vector2(322f, 44f), skin.SansBold, 14, Color.white, TextAnchor.MiddleCenter);

            RemoveChild(summaryPanel, "Summary_CommitStatus");
            AddPortalText(summaryPanel, "Summary_CommitStatus", "DRAF BELUM DISAHKAN", new Vector2(18f, -352f), new Vector2(322f, 20f), skin.SansBold, 10, AppWarnText, TextAnchor.MiddleCenter);
            StyleText(canvas, "Summary_CommitStatus", skin.SansBold, 10, AppWarnText, TextAnchor.MiddleCenter, 1f, true, 8, 10);

            var values = new Text[4];
            var statuses = new Text[4];
            for (var r = 0; r < 4; r++)
            {
                values[r] = tablePanel != null ? FindDeep(tablePanel, "R_" + r + "_ANGGARAN")?.GetComponent<Text>() : null;
                statuses[r] = tablePanel != null ? FindDeep(tablePanel, "R_" + r + "_STATUS")?.GetComponent<Text>() : null;
            }

            BudgetPanelView view = summaryPanel.GetComponent<BudgetPanelView>();
            if (view == null)
            {
                view = summaryPanel.gameObject.AddComponent<BudgetPanelView>();
            }

            SerializedObject serialized = new SerializedObject(view);
            SetObjectArray(serialized.FindProperty("positionSliders"), positionSliders);
            SetObjectArray(serialized.FindProperty("positionValues"), values);
            SetObjectArray(serialized.FindProperty("positionStatuses"), statuses);
            SetObjectArray(serialized.FindProperty("logLines"), tablePanel != null
                ? new UnityEngine.Object[]
                {
                    FindDeep(tablePanel, "Log_1")?.GetComponent<Text>(),
                    FindDeep(tablePanel, "Log_2")?.GetComponent<Text>(),
                    FindDeep(tablePanel, "Log_3")?.GetComponent<Text>()
                }
                : Array.Empty<UnityEngine.Object>());
            serialized.FindProperty("skimSlider").objectReferenceValue = skimSlider;
            serialized.FindProperty("skimValue").objectReferenceValue = FindDeep(summaryPanel, "Summary_Abs")?.GetComponent<Text>();
            serialized.FindProperty("totalValue").objectReferenceValue = FindDeep(summaryPanel, "Summary_Total")?.GetComponent<Text>();
            serialized.FindProperty("effectiveValue").objectReferenceValue = FindDeep(summaryPanel, "Summary_Sisa")?.GetComponent<Text>();
            serialized.FindProperty("warningText").objectReferenceValue = FindDeep(summaryPanel, "Summary_Warn2")?.GetComponent<Text>();
            serialized.FindProperty("statusText").objectReferenceValue = FindDeep(summaryPanel, "Summary_CommitStatus")?.GetComponent<Text>();
            serialized.FindProperty("commitButton").objectReferenceValue = commit;
            serialized.FindProperty("commitLabel").objectReferenceValue = FindDeep(commitGo.transform, "Label")?.GetComponent<Text>();
            serialized.FindProperty("pie").objectReferenceValue = pie;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(view);
        }

        private static void SetObjectArray(SerializedProperty property, UnityEngine.Object[] items)
        {
            if (property == null)
            {
                return;
            }

            property.arraySize = items.Length;
            for (var i = 0; i < items.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
        }

        private static Slider AddBudgetSlider(Transform parent, string name, Vector2 position, Vector2 size, UiSkin skin, float value)
        {
            GameObject root = new GameObject(name, typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)root.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            GameObject background = AddImage(root.transform, "Background", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0f, 8f), new Color(0.886f, 0.910f, 0.941f, 1f), skin.PanelSmall, Image.Type.Sliced);
            background.GetComponent<Image>().raycastTarget = true;

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            RectTransform fillAreaRect = (RectTransform)fillArea.transform;
            fillAreaRect.anchorMin = new Vector2(0f, 0.5f);
            fillAreaRect.anchorMax = new Vector2(1f, 0.5f);
            fillAreaRect.pivot = new Vector2(0.5f, 0.5f);
            fillAreaRect.anchoredPosition = Vector2.zero;
            fillAreaRect.sizeDelta = new Vector2(-20f, 8f);

            GameObject fill = AddImage(fillArea.transform, "Fill", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, AppAccent, skin.PanelSmall, Image.Type.Sliced);
            RectTransform fillRect = (RectTransform)fill.transform;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().raycastTarget = false;

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(root.transform, false);
            RectTransform handleAreaRect = (RectTransform)handleArea.transform;
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.pivot = new Vector2(0.5f, 0.5f);
            handleAreaRect.anchoredPosition = Vector2.zero;
            handleAreaRect.sizeDelta = new Vector2(-20f, 0f);

            GameObject handle = AddImage(handleArea.transform, "Handle", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(16f, 16f), Color.white, skin.Circle, Image.Type.Simple);
            Image handleImage = handle.GetComponent<Image>();
            handleImage.raycastTarget = true;
            Outline handleOutline = handle.AddComponent<Outline>();
            handleOutline.effectColor = AppAccent;
            handleOutline.effectDistance = new Vector2(1f, -1f);

            Slider slider = root.GetComponent<Slider>();
            slider.fillRect = fillRect;
            slider.handleRect = (RectTransform)handle.transform;
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.value = Mathf.Clamp01(value);
            slider.transition = Selectable.Transition.None;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            return slider;
        }

        private static void BuildHeroKpiCards(Transform terminalTf, UiSkin skin)
        {
            string[] titles =
            {
                "TOTAL ANGGARAN",
                "ALOKASI DAMKAR",
                "ANGGARAN EFEKTIF",
                "TITIK PANAS",
                "BERKAS HARI INI"
            };
            string[] values = { "Rp 310 Jt", "Rp 60 Jt", "Rp 310 Jt", "12 Titik", "4 Berkas" };
            string[] subs = { "APBD Kalteng", "Fokus Pulang Pisau", "Setelah potongan", "1 kritis", "0 diproses" };

            Sprite coinsSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovIcon_Coins.png");
            Sprite targetSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovIcon_Target.png");
            Sprite docSprite = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovIcon_DocBlue.png");
            Sprite[] icons = { coinsSprite, targetSprite, coinsSprite, targetSprite, docSprite };

            Color borderCol = new Color(0.80f, 0.85f, 0.91f, 1f);
            Color dividerCol = new Color(0.84f, 0.88f, 0.94f, 1f);
            Color valueNavy = new Color(0.043f, 0.165f, 0.388f, 1f);
            Color labelInk = new Color(0.18f, 0.24f, 0.34f, 1f);

            // Satu kartu putih lebar menyatu tepat di bawah Hero Banner (persis gaya Pict 1 / BPS Portal)
            GameObject wideBg = AddImage(terminalTf, "Kpi_WideBg", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34f, -212f), new Vector2(1432f, 96f), Color.white, skin.PanelSmall, Image.Type.Sliced);
            Outline wOut = wideBg.AddComponent<Outline>();
            wOut.effectColor = borderCol;
            wOut.effectDistance = new Vector2(1f, -1f);
            Shadow wShad = wideBg.AddComponent<Shadow>();
            wShad.effectColor = new Color(0.04f, 0.12f, 0.28f, 0.08f);
            wShad.effectDistance = new Vector2(0f, -3f);

            for (var i = 0; i < 5; i++)
            {
                float x = 34f + i * 286.4f;
                GameObject card = AddImage(terminalTf, "Kpi_Card_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -212f), new Vector2(286f, 96f), Color.clear);

                if (i > 0)
                {
                    AddImage(card.transform, "SepLeft", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -14f), new Vector2(1f, 68f), dividerCol);
                }

                Sprite icon = icons[i] != null ? icons[i] : skin.GovIconKpi;
                if (icon != null)
                {
                    AddImage(card.transform, "Icon", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -26f), new Vector2(42f, 42f), Color.white, icon, Image.Type.Simple);
                }

                AddImage(card.transform, "IconDivider", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(72f, -20f), new Vector2(1f, 56f), dividerCol);
                AddPortalText(card.transform, "Title", titles[i], new Vector2(84f, -14f), new Vector2(192f, 18f), skin.SansBold, 11, labelInk, TextAnchor.MiddleLeft);
                AddPortalText(card.transform, "Value", values[i], new Vector2(84f, -34f), new Vector2(192f, 30f), skin.SansBold, 21, valueNavy, TextAnchor.MiddleLeft);
                AddPortalText(card.transform, "Sub", subs[i], new Vector2(84f, -66f), new Vector2(192f, 16f), skin.Sans, 11, AppTextMuted, TextAnchor.MiddleLeft);
            }
        }

        private static void BuildMonitorSecondaryTabs(GameObject canvas, UiSkin skin)
        {
            Transform terminal = FindDeep(canvas.transform, "Monitor_Terminal");
            if (terminal == null)
            {
                return;
            }

            RemoveChild(terminal, "TabPanel_Hotspot");
            RemoveChild(terminal, "TabPanel_Realisasi");
            RemoveChild(terminal, "TabPanel_Pengajuan");

            // Tab 2: HOTSPOT
            GameObject hotspot = CreatePortalPanel(terminal, "TabPanel_Hotspot");
            AddPortalTable(
                hotspot.transform,
                skin,
                new[] { "KABUPATEN / KOTA", "TITIK PANAS", "PM2.5", "STATUS SIAGA" },
                new[]
                {
                    new[] { "Kota Palangka Raya", "3 titik", "Sedang (78)", "WASPADA" },
                    new[] { "Kab. Pulang Pisau", "5 titik", "Tidak Sehat (152)", "KRITIS / GAMBUT" },
                    new[] { "Kab. Kapuas", "2 titik", "Sedang (82)", "WASPADA" },
                    new[] { "Kab. Kotawaringin Timur", "2 titik", "Baik (45)", "PANTAU" }
                },
                new[] { AppWarnText, AppRed, AppWarnText, AppAccent },
                new[] { AppWarnBg, new Color(0.996f, 0.886f, 0.886f, 1f), AppWarnBg, new Color(0.859f, 0.918f, 0.996f, 1f) },
                "Pembaruan satelit BMKG / LAPAN pukul 08:45 WIB: total 12 titik panas. Konsentrasi PM2.5 tertinggi di Kab. Pulang Pisau; lahan gambut memerlukan pasokan pompa air dan selang tambahan."
            );
            hotspot.SetActive(false);

            // Tab 3: REALISASI
            GameObject realisasi = CreatePortalPanel(terminal, "TabPanel_Realisasi");
            AddPortalTable(
                realisasi.transform,
                skin,
                new[] { "SEKTOR", "SERAPAN HARI INI", "EFEKTIVITAS", "STATUS" },
                new[]
                {
                    new[] { "Damkar Lapangan", "Rp 60.000.000", "74%", "TERKENDALI" },
                    new[] { "Water Bombing", "Rp 120.000.000", "68%", "WASPADA" },
                    new[] { "Logistik & Masker", "Rp 85.000.000", "55%", "TERBATAS" },
                    new[] { "Lain-lain", "Rp 45.000.000", "—", "OPERASIONAL" }
                },
                new[] { AppGreenText, AppWarnText, AppWarnText, AppAccent },
                new[] { AppGreenBg, AppWarnBg, AppWarnBg, new Color(0.859f, 0.918f, 0.996f, 1f) },
                "Serapan harian Rp 310.000.000 dari anggaran tahap 1. Efektivitas pemadaman dihitung dari rasio titik panas padam terhadap alokasi Damkar dan Water Bombing."
            );
            realisasi.SetActive(false);

            // Tab 4: PENGAJUAN
            GameObject pengajuan = CreatePortalPanel(terminal, "TabPanel_Pengajuan");
            AddPortalTable(
                pengajuan.transform,
                skin,
                new[] { "NO. BERKAS", "PENGUSUL & PERIHAL", "NILAI AJUAN", "DISPOSISI" },
                new[]
                {
                    new[] { "047/KUIT-BTT", "CV Cahaya Logistik \u2014 Perlengkapan Posko (+8%)", "Rp 480.000.000", "PERIKSA BERKAS" },
                    new[] { "048/ND-BTT", "Damkar Sektor A \u2014 Selang & Pompa Gambut", "Rp 120.000.000", "PERIKSA BERKAS" }
                },
                new[] { AppAccent, AppAccent },
                new[] { new Color(0.859f, 0.918f, 0.996f, 1f), new Color(0.859f, 0.918f, 0.996f, 1f) },
                "Berkas fisik pengajuan berada di atas meja kerja Anda. Tutup monitor (Esc / Tab), periksa map berkas, lalu beri cap Setuju atau Tolak. Disposisi tidak mengubah alokasi BTT sampai disahkan."
            );
            pengajuan.SetActive(false);
        }

        private static GameObject CreatePortalPanel(Transform terminal, string name)
        {
            GameObject panel = AddImage(terminal, name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34f, -320f), new Vector2(1432f, 448f), Color.white);
            Outline outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.80f, 0.85f, 0.91f, 1f);
            outline.effectDistance = new Vector2(1f, -1f);
            return panel;
        }

        private static void AddPortalTable(Transform parent, UiSkin skin, string[] headers, string[][] rows, Color[] badgeText, Color[] badgeBg, string footerNote)
        {
            float[] colX = { 24f, 260f, 790f, 1084f };
            float[] colW = { 220f, 510f, 260f, 320f };

            AddImage(parent, "Head", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 40f), AppTableHead);
            for (var c = 0; c < headers.Length; c++)
            {
                TextAnchor align = c == 2 ? TextAnchor.MiddleRight : c == 3 ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
                AddPortalText(parent, "H_" + c, headers[c], new Vector2(colX[c], 0f), new Vector2(colW[c], 40f), skin.SansBold, 12, AppText, align);
            }

            for (var r = 0; r < rows.Length; r++)
            {
                float y = -40f - r * 52f;
                AddImage(parent, "Row_" + r, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(0f, 52f), r % 2 == 0 ? AppRowA : AppRowB);
                AddImage(parent, "Line_" + r, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y - 51f), new Vector2(0f, 1f), AppGrid);

                for (var c = 0; c < 3; c++)
                {
                    TextAnchor align = c == 2 ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                    Font f = (c == 0 || c == 2) ? skin.SansBold : skin.Sans;
                    int sz = c == 1 ? 15 : 14;
                    AddPortalText(parent, "C_" + r + "_" + c, rows[r][c], new Vector2(colX[c], y), new Vector2(colW[c], 52f), f, sz, AppText, align);
                }

                AddImage(parent, "Pill_" + r, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(colX[3] + 60f, y - 12f), new Vector2(200f, 28f), badgeBg[r], skin.PanelSmall, Image.Type.Sliced);
                AddPortalText(parent, "Status_" + r, rows[r][3], new Vector2(colX[3] + 60f, y - 12f), new Vector2(200f, 28f), skin.SansBold, 11, badgeText[r], TextAnchor.MiddleCenter);
            }

            GameObject noteBg = AddImage(parent, "NoteBox", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -318f), new Vector2(1384f, 84f), AppRowB, skin.PanelSmall, Image.Type.Sliced);
            Outline o = noteBg.AddComponent<Outline>();
            o.effectColor = AppGrid;
            o.effectDistance = new Vector2(1f, -1f);
            AddPortalText(parent, "NoteText", footerNote, new Vector2(44f, -330f), new Vector2(1344f, 60f), skin.Sans, 14, AppTextSub, TextAnchor.UpperLeft);
        }

        private static void AddPortalText(Transform parent, string name, string content, Vector2 pos, Vector2 size, Font font, int fontSize, Color color, TextAnchor align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text t = go.GetComponent<Text>();
            t.text = content;
            t.font = font;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            t.lineSpacing = 1.25f;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.raycastTarget = false;
        }

        private static void RevampHudCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("HUD_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);

            string[] panels = { "Date_Time_Panel", "Objective_Panel", "Corruption_Panel", "Suspicion_Panel", "Budget_Panel", "Controls_Panel", "Interact_Prompt" };
            for (var i = 0; i < panels.Length; i++)
            {
                StyleDarkHudPanel(canvas, panels[i], skin);
            }

            HideChild(canvas, "Calendar_Icon");
            HideChild(canvas, "Clock_Icon");
            HideChild(canvas, "Objective_Diamond");
            HideChild(canvas, "Budget_Icon");
            HideChild(canvas, "Mouse_Icon");
            HideChild(canvas, "Suspicion_Threshold_Label");

            // Kiri Atas: Tanggal & Waktu
            SetRect(canvas, "Date_Time_Panel", new Vector2(24f, -24f), new Vector2(340f, 50f));
            SetTextRect(canvas, "Date_Label", new Vector2(16f, 0f), new Vector2(212f, 28f));
            SetTextRect(canvas, "Date_Divider", new Vector2(232f, 0f), new Vector2(1f, 22f));
            SetTextRect(canvas, "Time_Label", new Vector2(244f, 0f), new Vector2(84f, 28f));
            SetFlat(canvas, "Date_Divider", HudBorder);
            StyleText(canvas, "Date_Label", skin.SansBold, 16, HudText, TextAnchor.MiddleLeft, 1f, true, 12, 16);
            StyleText(canvas, "Time_Label", skin.MonoBold, 16, HudBrass, TextAnchor.MiddleLeft, 1f, true, 12, 16);

            // Kiri Atas: Agenda Kerja
            SetRect(canvas, "Objective_Panel", new Vector2(24f, -84f), new Vector2(390f, 92f));
            SetText(canvas, "Objective_Title", "AGENDA KERJA HARI INI", HudBrass);
            SetTextRect(canvas, "Objective_Title", new Vector2(16f, -12f), new Vector2(340f, 18f));
            StyleText(canvas, "Objective_Title", skin.SansBold, 11, HudBrass, TextAnchor.MiddleLeft, 1f, true, 9, 11);

            SetTextRect(canvas, "Objective_Text", new Vector2(16f, -33f), new Vector2(358f, 34f));
            SetTextWrap(canvas, "Objective_Text", true);
            StyleText(canvas, "Objective_Text", skin.Sans, 16, HudText, TextAnchor.UpperLeft, 1.12f, true, 12, 16);

            SetTextRect(canvas, "Objective_Day", new Vector2(16f, 12f), new Vector2(358f, 16f));
            StyleText(canvas, "Objective_Day", skin.Sans, 12, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 12);

            // Kanan Atas: Audit BPK
            SetRect(canvas, "Corruption_Panel", new Vector2(-24f, -24f), new Vector2(300f, 62f));
            SetTextColor(canvas, "Corruption_Title", HudMuted);
            SetTextRect(canvas, "Corruption_Title", new Vector2(16f, -10f), new Vector2(204f, 18f));
            SetTextRect(canvas, "Corruption_Value", new Vector2(-16f, -8f), new Vector2(72f, 22f));
            SetRect(canvas, "Corruption_Track", new Vector2(16f, -38f), new Vector2(268f, 8f));
            SetRect(canvas, "Corruption_Fill", new Vector2(16f, -38f), new Vector2(4f, 8f));
            SetFlat(canvas, "Corruption_Track", HudTrack);
            SetFlat(canvas, "Corruption_Fill", HudWarn);
            AddMeterTicks(canvas, "Corruption_Panel", "Corruption_Track", 3);
            StyleText(canvas, "Corruption_Title", skin.SansBold, 11, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);
            StyleText(canvas, "Corruption_Value", skin.MonoBold, 17, HudText, TextAnchor.MiddleRight, 1f, true, 12, 17);

            // Kanan Atas: Kecurigaan Inspektorat
            SetRect(canvas, "Suspicion_Panel", new Vector2(-24f, -94f), new Vector2(300f, 82f));
            SetTextColor(canvas, "Suspicion_Title", HudMuted);
            SetTextRect(canvas, "Suspicion_Title", new Vector2(16f, -10f), new Vector2(210f, 18f));
            SetTextRect(canvas, "Suspicion_Value", new Vector2(-16f, -8f), new Vector2(72f, 22f));
            SetRect(canvas, "Suspicion_Track", new Vector2(16f, -38f), new Vector2(268f, 8f));
            SetRect(canvas, "Suspicion_Fill", new Vector2(16f, -38f), new Vector2(4f, 8f));
            SetRect(canvas, "Suspicion_Threshold", new Vector2(16f + 268f * 0.70f, -35f), new Vector2(2f, 14f));
            SetTextRect(canvas, "Suspicion_Foot", new Vector2(16f, -56f), new Vector2(268f, 18f));
            SetText(canvas, "Suspicion_Foot", "Ambang penyelidikan: 70%", HudMuted);
            SetFlat(canvas, "Suspicion_Track", HudTrack);
            SetFlat(canvas, "Suspicion_Fill", HudAlert);
            SetFlat(canvas, "Suspicion_Threshold", new Color(0.94f, 0.30f, 0.28f, 1f));
            AddMeterTicks(canvas, "Suspicion_Panel", "Suspicion_Track", 3);
            StyleText(canvas, "Suspicion_Title", skin.SansBold, 11, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);
            StyleText(canvas, "Suspicion_Value", skin.MonoBold, 17, HudText, TextAnchor.MiddleRight, 1f, true, 12, 17);
            StyleText(canvas, "Suspicion_Foot", skin.Sans, 11, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);

            // Kiri Bawah: Anggaran BTT
            SetRect(canvas, "Budget_Panel", new Vector2(24f, 24f), new Vector2(300f, 64f));
            SetTextRect(canvas, "Budget_Value", new Vector2(16f, 28f), new Vector2(268f, 26f));
            SetTextRect(canvas, "Budget_Label", new Vector2(16f, 10f), new Vector2(268f, 16f));
            SetText(canvas, "Budget_Label", "ANGGARAN TAHAP 1", HudMuted);
            SetText(canvas, "Budget_Value", "Rp 310.000.000", HudText);
            StyleText(canvas, "Budget_Label", skin.SansBold, 11, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);
            StyleText(canvas, "Budget_Value", skin.MonoBold, 20, HudText, TextAnchor.MiddleLeft, 1f, true, 13, 20);

            // Kanan Bawah: Petunjuk Kontrol Meja (Jelas, tidak ambigu)
            SetRect(canvas, "Controls_Panel", new Vector2(-24f, 24f), new Vector2(290f, 64f));
            SetTextRect(canvas, "Interact_Text", new Vector2(16f, 36f), new Vector2(258f, 18f));
            SetText(canvas, "Interact_Text", "MOUSE : LIHAT   \u2022   E : PERIKSA", HudText);
            StyleText(canvas, "Interact_Text", skin.SansBold, 11, HudText, TextAnchor.MiddleLeft, 1f, true, 9, 11);

            SetTextRect(canvas, "Move_Hint", new Vector2(16f, 11f), new Vector2(140f, 18f));
            SetText(canvas, "Move_Hint", "TUTUP PANEL AKTIF", HudMuted);
            StyleText(canvas, "Move_Hint", skin.Sans, 11, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);

            SetRect(canvas, "Tab_Key", new Vector2(164f, 9f), new Vector2(48f, 22f));
            SetTextRect(canvas, "Menu_Text", new Vector2(218f, 11f), new Vector2(56f, 18f));
            SetText(canvas, "Menu_Text", "/ ESC", HudMuted);
            StyleText(canvas, "Menu_Text", skin.SansBold, 11, HudMuted, TextAnchor.MiddleLeft, 1f, true, 9, 11);
            StyleKeycap(canvas, skin);

            // Prompt Tengah Interaksi
            SetRect(canvas, "Interact_Prompt", new Vector2(0f, 112f), new Vector2(280f, 40f));
            StyleText(canvas, "Prompt_Text", skin.SansBold, 15, HudText, TextAnchor.MiddleCenter, 1f, true, 11, 15);

            RebuildCrosshair(canvas, skin);
        }

        private static void RevampWorldMonitor(UiSkin skin)
        {
            GameObject canvas = FindRoot("Monitor_WorldUI");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);
            RemoveChild(canvas.transform, "CRT_Glow");
            RemoveChild(canvas.transform, "CRT_Scanlines");
            RemoveChild(canvas.transform, "CRT_Vignette");

            canvas.transform.position = new Vector3(0f, 1.14f, 0.37f);
            canvas.transform.rotation = Quaternion.identity;
            canvas.transform.localScale = new Vector3(-0.001f, 0.001f, 0.001f);

            Color matteBg = new Color(0.894f, 0.910f, 0.929f, 1f);
            Color matteCard = new Color(0.953f, 0.961f, 0.973f, 1f);

            SetImage(canvas, "Background", matteBg);
            SetImage(canvas, "Header", AppHead);
            AddBottomRule(canvas, "Header", "Header_Rule", new Color(0.320f, 0.480f, 0.650f, 0.60f), 2f);
            SetTextColor(canvas, "Header_Title", Color.white);
            SetTextColor(canvas, "Header_Close", new Color(0.900f, 0.930f, 0.960f, 1f));
            SetTextColor(canvas, "Header_Sub", new Color(0.780f, 0.850f, 0.900f, 1f));
            StyleText(canvas, "Header_Title", skin.SansBold, 16, Color.white, TextAnchor.MiddleLeft, 1f, true, 11, 16);
            StyleText(canvas, "Header_Close", skin.SansBold, 15, new Color(0.900f, 0.930f, 0.960f, 1f), TextAnchor.MiddleCenter, 1f, true, 10, 15);
            StyleText(canvas, "Header_Sub", skin.Sans, 10, new Color(0.780f, 0.850f, 0.900f, 1f), TextAnchor.MiddleLeft, 1f, true, 8, 10);

            SetImage(canvas, "Subheader", matteCard);
            SetText(canvas, "Header_Sub", "Hari 1  \u2022  Anggaran Tahap 1", new Color(0.780f, 0.850f, 0.900f, 1f));
            SetText(canvas, "Anggaran_Label", "ANGGARAN BTT", AppTextMuted);
            SetText(canvas, "Anggaran_Value", "Rp 310.000.000", AppText);
            StyleText(canvas, "Anggaran_Label", skin.SansBold, 10, AppTextMuted, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Anggaran_Value", skin.MonoBold, 21, AppText, TextAnchor.MiddleLeft, 1f, true, 14, 21);

            SetPanel(canvas, "Status_Pill", AppGreenBg, skin.PanelSmall, Image.Type.Sliced);
            StyleText(canvas, "Status_Text", skin.SansBold, 10, AppGreenText, TextAnchor.MiddleCenter, 1f, true, 8, 10);

            SetImage(canvas, "Divider", AppGrid);
            StyleText(canvas, "Section_Label", skin.SansBold, 10, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 10);

            // Ganti 4 bulatan pastel dengan bar penanda vertikal ramping agar tidak terkesan UI SaaS
            Color[] rowColors =
            {
                AppRed,
                new Color(0.780f, 0.470f, 0.100f, 1f),
                AppGreenText,
                AppAccent
            };

            string[] rowTitles = { "Water Bombing", "Tim Damkar Lapangan", "Logistik & Masker", "Lain-lain" };
            string[] rowSubs = { "Sewa helikopter & bahan bakar", "Posko & sarpras lapangan", "Masker N95 & logistik warga", "Operasional sekretariat satgas" };
            string[] rowAmounts = { "Rp 120.000.000", "Rp 60.000.000", "Rp 85.000.000", "Rp 45.000.000" };

            for (var i = 0; i < 4; i++)
            {
                float yBar = -182f - i * 62f;
                SetRect(canvas, "Row_Icon_" + i, new Vector2(24f, yBar), new Vector2(5f, 32f));
                Image barImg = SetImage(canvas, "Row_Icon_" + i, rowColors[i]);
                if (barImg != null)
                {
                    barImg.sprite = null;
                    barImg.type = Image.Type.Simple;
                }

                SetText(canvas, "Row_Title_" + i, rowTitles[i], AppText);
                SetText(canvas, "Row_Sub_" + i, rowSubs[i], AppTextSub);
                SetText(canvas, "Row_Amount_" + i, rowAmounts[i], AppText);
                StyleText(canvas, "Row_Title_" + i, skin.SansBold, 12, AppText, TextAnchor.MiddleLeft, 1f, true, 9, 12);
                StyleText(canvas, "Row_Sub_" + i, skin.Sans, 9, AppTextSub, TextAnchor.MiddleLeft, 1f, true, 7, 9);
                StyleText(canvas, "Row_Amount_" + i, skin.MonoBold, 11, AppText, TextAnchor.MiddleRight, 1f, true, 8, 11);
                SetImage(canvas, "Row_Line_" + i, AppGrid);
            }

            SetPanel(canvas, "Map_Panel", matteCard, skin.PanelSmall, Image.Type.Sliced);
            StyleText(canvas, "Map_Title", skin.SansBold, 10, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            SetImage(canvas, "Map_Land", new Color(0.840f, 0.880f, 0.820f, 1f));
            SetImage(canvas, "Map_Land_2", new Color(0.780f, 0.835f, 0.755f, 1f));
            SetImage(canvas, "Map_Land_3", new Color(0.810f, 0.860f, 0.785f, 1f));
            SetImage(canvas, "Hotspot_Glow_0", new Color(0.880f, 0.250f, 0.220f, 0.22f));
            for (var h = 0; h < 5; h++)
            {
                SetImage(canvas, "Hotspot_" + h, AppRed);
            }

            StyleText(canvas, "Map_Label", skin.SansBold, 9, AppTextSub, TextAnchor.MiddleCenter, 1f, true, 7, 9);
            StyleText(canvas, "Legend_Text", skin.Sans, 9, AppTextSub, TextAnchor.MiddleLeft, 1f, true, 7, 9);
            SetImage(canvas, "Legend_Dot", AppRed);

            SetImage(canvas, "Footer_Line", AppGrid);
            SetText(canvas, "Footer_Text", "BPKAD PROV. KALTENG  \u2022  MODUL BTT 2025", AppTextSub);
            StyleText(canvas, "Footer_Text", skin.SansBold, 9, AppTextSub, TextAnchor.MiddleLeft, 1f, true, 7, 9);

            BuildWorldXpOverlay(canvas, skin);
        }

        private static void RecolorMonitorScreenMaterial()
        {
            Material screen = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Office/Office_Screen.mat");
            if (screen == null)
            {
                return;
            }

            if (screen.HasProperty("_BaseColor"))
            {
                screen.SetColor("_BaseColor", new Color(0.840f, 0.855f, 0.870f, 1f));
            }

            if (screen.HasProperty("_EmissionColor"))
            {
                screen.SetColor("_EmissionColor", new Color(0.018f, 0.022f, 0.028f, 1f));
                screen.DisableKeyword("_EMISSION");
            }

            EditorUtility.SetDirty(screen);
        }

        private static void StyleDarkHudPanel(GameObject canvas, string panelName, UiSkin skin)
        {
            Transform panel = FindDeep(canvas.transform, panelName);
            if (panel == null)
            {
                return;
            }

            Image img = panel.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = skin.PanelSmall;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 1f;
                img.color = HudBg;
                EditorUtility.SetDirty(img);
            }

            ClearEffects(panel.gameObject);
            RemoveChild(panel, "Outline");
            RemoveChild(panel, "Top_Accent");
            RemoveChild(panel, "Prompt_Accent");
            RemoveChild(panel, "Margin_Rule");
            RemoveChild(panel, "Paper_Grain");

            Outline outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = HudBorder;
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;

            Shadow shadow = panel.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -2f);
            shadow.useGraphicAlpha = true;
        }

        private static void RebuildCrosshair(GameObject canvas, UiSkin skin)
        {
            Transform crosshair = FindDeep(canvas.transform, "Crosshair");
            if (crosshair == null)
            {
                return;
            }

            RemoveChild(crosshair, "Crosshair_Shadow");
            RemoveChild(crosshair, "Crosshair_Dot");
            RemoveChild(crosshair, "Crosshair_H");
            RemoveChild(crosshair, "Crosshair_V");

            GameObject dot = AddImage(crosshair, "Crosshair_Dot", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(5f, 5f), new Color(0.960f, 0.950f, 0.920f, 0.90f), skin.Circle, Image.Type.Simple);
            Outline outline = dot.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.65f);
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;
        }

        private static void StyleKeycap(GameObject canvas, UiSkin skin)
        {
            Transform key = FindDeep(canvas.transform, "Tab_Key");
            if (key == null)
            {
                return;
            }

            Image img = key.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = skin.PanelSmall;
                img.type = Image.Type.Sliced;
                img.color = HudKeyBg;
                EditorUtility.SetDirty(img);
            }

            ClearEffects(key.gameObject);
            Outline outline = key.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.450f, 0.500f, 0.580f, 0.85f);
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;

            foreach (Text text in key.GetComponentsInChildren<Text>(true))
            {
                text.font = skin.MonoBold;
                text.fontSize = 11;
                text.color = HudText;
                EditorUtility.SetDirty(text);
            }
        }

        private static void AddBoxOutline(GameObject canvas, string targetName, Color color)
        {
            Transform t = FindDeep(canvas.transform, targetName);
            if (t == null)
            {
                return;
            }

            Outline existing = t.GetComponent<Outline>();
            if (existing == null)
            {
                existing = t.gameObject.AddComponent<Outline>();
            }

            existing.effectColor = color;
            existing.effectDistance = new Vector2(1f, -1f);
            existing.useGraphicAlpha = true;
        }

        private static void AddBottomRule(GameObject canvas, string parentName, string ruleName, Color color, float height)
        {
            Transform parent = FindDeep(canvas.transform, parentName);
            if (parent == null)
            {
                return;
            }

            RemoveChild(parent, ruleName);
            AddImage(parent, ruleName, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, height), color);
        }

        private static void AddPaperGrain(Transform paper, UiSkin skin, float alpha, Rect uv)
        {
            RemoveChild(paper, "Paper_Grain");
            if (skin.PaperTexture == null)
            {
                return;
            }

            RawImage grain = AddRawImage(paper, "Paper_Grain", skin.PaperTexture, new Color(1f, 1f, 1f, alpha), uv);
            grain.transform.SetSiblingIndex(0);
        }

        private static void AddPaperEdges(Transform paper)
        {
            RemoveChild(paper, "Paper_Edge_Left");
            RemoveChild(paper, "Paper_Edge_Right");
            RemoveChild(paper, "Paper_Edge_Bottom");

            AddImage(paper, "Paper_Edge_Left", Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(10f, 0f), new Color(0f, 0f, 0f, 0.045f)).transform.SetSiblingIndex(1);
            AddImage(paper, "Paper_Edge_Right", new Vector2(1f, 0f), Vector2.one, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(10f, 0f), new Color(0f, 0f, 0f, 0.045f)).transform.SetSiblingIndex(2);
            AddImage(paper, "Paper_Edge_Bottom", Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 10f), new Color(0f, 0f, 0f, 0.055f)).transform.SetSiblingIndex(3);
        }

        private static void AddLetterheadRule(GameObject canvas)
        {
            Transform band = FindDeep(canvas.transform, "Letterhead_Band");
            if (band == null)
            {
                return;
            }

            RemoveChild(band, "Letterhead_GoldRule");
            RemoveChild(band, "Letterhead_InnerRule");
            RemoveChild(band, "Letterhead_Accent");

            // Garis ganda resmi Tata Naskah Dinas (tebal + tipis sejajar margin surat)
            AddImage(band, "Letterhead_GoldRule", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 3f), new Vector2(-128f, 3f), Ink);
            AddImage(band, "Letterhead_InnerRule", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(-128f, 1f), Ink);
        }

        private static void AddDocumentRule(GameObject canvas, string name, float x, float y, float width, float height, Color color)
        {
            Transform paper = FindDeep(canvas.transform, "Document_Paper");
            if (paper == null)
            {
                return;
            }

            RemoveChild(paper, name);
            AddImage(paper, name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y), new Vector2(width, height), color);
        }

        private static void AddStampDetail(GameObject canvas, UiSkin skin)
        {
            Transform stamp = FindDeep(canvas.transform, "Stamp_Diterima");
            if (stamp == null)
            {
                return;
            }

            RemoveChild(stamp, "Stamp_InnerTop");
            RemoveChild(stamp, "Stamp_InnerBottom");
            RemoveChild(stamp, "Stamp_InnerLeft");
            RemoveChild(stamp, "Stamp_InnerRight");
            RemoveChild(stamp, "Stamp_Grime");
        }

        private static void AddButtonDepth(GameObject canvas, string name, Color outlineColor)
        {
            Transform t = FindDeep(canvas.transform, name);
            if (t == null)
            {
                return;
            }

            Image img = t.GetComponent<Image>();
            if (img == null)
            {
                return;
            }

            ClearEffects(img.gameObject);

            Shadow shadow = img.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.25f);
            shadow.effectDistance = new Vector2(0f, -2f);
            shadow.useGraphicAlpha = true;

            Outline outline = img.gameObject.AddComponent<Outline>();
            outline.effectColor = outlineColor;
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;
        }

        private static void AddWindowFrame(GameObject canvas, UiSkin skin)
        {
            Transform terminal = FindDeep(canvas.transform, "Monitor_Terminal");
            if (terminal == null)
            {
                return;
            }

            string[] artifacts = { "CRT_Bezel", "CRT_Bezel_Highlight", "CRT_Bezel_Inner", "CRT_PowerLed", "CRT_PowerLed_Glow" };
            for (var i = 0; i < artifacts.Length; i++)
            {
                RemoveChild(canvas.transform, artifacts[i]);
            }

            RemoveChild(terminal, "CRT_Glow");
            RemoveChild(terminal, "CRT_Scanlines");
            RemoveChild(terminal, "CRT_Vignette");
            RemoveChild(canvas.transform, "Window_Shadow");
            RemoveChild(canvas.transform, "Window_Border");

            ClearEffects(terminal.gameObject);
            Outline outline = terminal.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.059f, 0.153f, 0.267f, 0.75f);
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = true;

            Shadow shadow = terminal.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.50f);
            shadow.effectDistance = new Vector2(0f, -8f);
            shadow.useGraphicAlpha = true;
        }

        private static void WrapSipdInXpBrowser(GameObject canvas, UiSkin skin)
        {
            Transform terminal = FindDeep(canvas.transform, "Monitor_Terminal");
            if (terminal == null)
            {
                return;
            }

            terminal.SetParent(canvas.transform, false);
            RemoveChild(canvas.transform, "XP_Sipd_Window");

            // Bingkai jendela Internet Explorer klasik Windows XP
            GameObject win = AddImage(canvas.transform, "XP_Sipd_Window", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 21f), new Vector2(1456f, 756f), new Color(0.925f, 0.914f, 0.847f, 1f));
            Outline border = win.AddComponent<Outline>();
            border.effectColor = new Color(0.000f, 0.329f, 0.890f, 1f);
            border.effectDistance = new Vector2(3f, -3f);
            Shadow shadow = win.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
            shadow.effectDistance = new Vector2(4f, -6f);

            // Title bar Luna biru klasik XP (34px)
            AddImage(win.transform, "TitleBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 34f), new Color(0.035f, 0.353f, 0.886f, 1f));
            AddImage(win.transform, "TitleBar_Sheen", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 4f), new Color(0.240f, 0.585f, 1.000f, 1f));
            if (skin.XpIconSipd != null)
            {
                AddImage(win.transform, "TitleIcon", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(10f, -6f), new Vector2(22f, 22f), Color.white, skin.XpIconSipd, Image.Type.Simple);
            }

            AddPortalText(win.transform, "TitleText", "Portal SIPD Karhutla - Pemerintah Provinsi Kalimantan Tengah - Microsoft Internet Explorer", new Vector2(40f, 0f), new Vector2(1240f, 34f), skin.SansBold, 14, Color.white, TextAnchor.MiddleLeft);

            // Tombol Minimize (_) klasik XP
            GameObject minGo = AddImage(win.transform, "Btn_Sipd_Min", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-42f, -4f), new Vector2(26f, 26f), new Color(0.140f, 0.420f, 0.870f, 1f), skin.PanelSmall, Image.Type.Sliced);
            minGo.GetComponent<Image>().raycastTarget = true;
            Outline minOutline = minGo.AddComponent<Outline>();
            minOutline.effectColor = Color.white;
            minOutline.effectDistance = new Vector2(1f, -1f);
            Button minBtn = minGo.AddComponent<Button>();
            minBtn.targetGraphic = minGo.GetComponent<Image>();
            AddPortalText(minGo.transform, "Label", "_", Vector2.zero, new Vector2(26f, 22f), skin.SansBold, 15, Color.white, TextAnchor.MiddleCenter);

            // Tombol Close (X) merah klasik XP
            GameObject closeGo = AddImage(win.transform, "Btn_Sipd_Close", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-10f, -4f), new Vector2(26f, 26f), new Color(0.843f, 0.247f, 0.165f, 1f), skin.PanelSmall, Image.Type.Sliced);
            closeGo.GetComponent<Image>().raycastTarget = true;
            Outline closeOutline = closeGo.AddComponent<Outline>();
            closeOutline.effectColor = Color.white;
            closeOutline.effectDistance = new Vector2(1f, -1f);
            Button closeBtn = closeGo.AddComponent<Button>();
            closeBtn.targetGraphic = closeGo.GetComponent<Image>();
            AddPortalText(closeGo.transform, "Label", "X", Vector2.zero, new Vector2(26f, 26f), skin.SansBold, 14, Color.white, TextAnchor.MiddleCenter);

            // Address Bar IE klasik XP (#ECE9D8)
            AddImage(win.transform, "AddressStrip", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(0f, 30f), new Color(0.925f, 0.914f, 0.847f, 1f));
            AddPortalText(win.transform, "AddressLabel", "Address", new Vector2(12f, -34f), new Vector2(64f, 30f), skin.Sans, 12, new Color(0.28f, 0.28f, 0.28f, 1f), TextAnchor.MiddleLeft);
            GameObject urlBox = AddImage(win.transform, "UrlBox", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(26f, -38f), new Vector2(-86f, 22f), Color.white);
            Outline urlOutline = urlBox.AddComponent<Outline>();
            urlOutline.effectColor = new Color(0.50f, 0.62f, 0.74f, 1f);
            urlOutline.effectDistance = new Vector2(1f, -1f);
            AddPortalText(urlBox.transform, "UrlText", "https://sipd.kalteng.go.id/karhutla", new Vector2(10f, 0f), new Vector2(1000f, 22f), skin.Sans, 12, Ink, TextAnchor.MiddleLeft);

            // Tempatkan Monitor_Terminal di dalam viewport browser XP
            terminal.SetParent(win.transform, false);
            if (terminal is RectTransform termRt)
            {
                termRt.anchorMin = new Vector2(0.5f, 0f);
                termRt.anchorMax = new Vector2(0.5f, 0f);
                termRt.pivot = new Vector2(0.5f, 0f);
                termRt.anchoredPosition = new Vector2(0f, 3f);
                termRt.localScale = new Vector3(0.964f, 0.838f, 1f);
                EditorUtility.SetDirty(termRt);
            }

            terminal.gameObject.SetActive(true);
            win.SetActive(false);
            EditorUtility.SetDirty(win);
        }

        private static void BuildWorldXpOverlay(GameObject worldCanvas, UiSkin skin)
        {
            RemoveChild(worldCanvas.transform, "World_XP_Overlay");

            GameObject overlay = new GameObject("World_XP_Overlay", typeof(RectTransform));
            overlay.transform.SetParent(worldCanvas.transform, false);
            RectTransform rt = (RectTransform)overlay.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            GameObject wp = new GameObject("Wallpaper", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            wp.transform.SetParent(overlay.transform, false);
            RectTransform wpRt = (RectTransform)wp.transform;
            wpRt.anchorMin = Vector2.zero;
            wpRt.anchorMax = Vector2.one;
            wpRt.offsetMin = new Vector2(0f, 26f);
            wpRt.offsetMax = Vector2.zero;
            RawImage wpImg = wp.GetComponent<RawImage>();
            wpImg.texture = skin.XpWallpaper;
            wpImg.color = new Color(0.92f, 0.94f, 0.96f, 1f);
            wpImg.raycastTarget = false;

            if (skin.XpIconSipd != null)
            {
                AddImage(overlay.transform, "Icon_SIPD", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -22f), new Vector2(38f, 38f), Color.white, skin.XpIconSipd, Image.Type.Simple);
                AddPortalText(overlay.transform, "Icon_SIPD_Label", "SIPD Kalteng", new Vector2(10f, -62f), new Vector2(66f, 16f), skin.SansBold, 9, Color.white, TextAnchor.UpperCenter);
            }

            if (skin.XpIconFolder != null)
            {
                AddImage(overlay.transform, "Icon_Folder", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -92f), new Vector2(36f, 36f), Color.white, skin.XpIconFolder, Image.Type.Simple);
                AddPortalText(overlay.transform, "Icon_Folder_Label", "BPKAD", new Vector2(10f, -130f), new Vector2(66f, 16f), skin.SansBold, 9, Color.white, TextAnchor.UpperCenter);
            }

            // Taskbar XP di layar meja
            GameObject tb = AddImage(overlay.transform, "Taskbar", Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 26f), new Color(0.141f, 0.365f, 0.835f, 1f));
            AddImage(tb.transform, "StartBtn", Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(76f, 0f), new Color(0.215f, 0.575f, 0.220f, 1f));
            AddPortalText(tb.transform, "StartTxt", "start", new Vector2(14f, 0f), new Vector2(56f, 26f), skin.SansBold, 11, Color.white, TextAnchor.MiddleLeft);
            AddImage(tb.transform, "Tray", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(72f, 0f), new Color(0.070f, 0.560f, 0.900f, 1f));
        }

        private static void BuildXpDesktop(GameObject canvas, UiSkin skin)
        {
            RemoveChild(canvas.transform, "XP_Desktop_Root");

            GameObject root = new GameObject("XP_Desktop_Root", typeof(RectTransform));
            root.transform.SetParent(canvas.transform, false);
            RectTransform rootRt = (RectTransform)root.transform;
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.pivot = new Vector2(0.5f, 0.5f);
            rootRt.anchoredPosition = Vector2.zero;
            rootRt.sizeDelta = new Vector2(1500f, 820f);

            Transform terminalTf = FindDeep(canvas.transform, "Monitor_Terminal");
            if (terminalTf != null)
            {
                root.transform.SetSiblingIndex(terminalTf.GetSiblingIndex());
            }

            // Bingkai monitor luar tipis
            Outline outerOutline = root.AddComponent<Outline>();
            outerOutline.effectColor = new Color(0.12f, 0.16f, 0.22f, 1f);
            outerOutline.effectDistance = new Vector2(3f, -3f);

            // Wallpaper bukit hijau & langit biru gaya Windows XP
            GameObject wpGo = new GameObject("XP_Wallpaper", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            wpGo.transform.SetParent(root.transform, false);
            RectTransform wpRt = (RectTransform)wpGo.transform;
            wpRt.anchorMin = Vector2.zero;
            wpRt.anchorMax = Vector2.one;
            wpRt.offsetMin = new Vector2(0f, 42f);
            wpRt.offsetMax = Vector2.zero;
            RawImage wpImg = wpGo.GetComponent<RawImage>();
            wpImg.texture = skin.XpWallpaper;
            wpImg.color = Color.white;
            wpImg.raycastTarget = false;

            // Ikon Desktop: transparan hingga disorot, seperti Windows XP asli
            AddDesktopIcon(root.transform, "Icon_SIPD", new Vector2(34f, -32f), "SIPD Kalteng\n(BTT)", skin.XpIconSipd, skin);
            AddDesktopIcon(root.transform, "Icon_Folder", new Vector2(34f, -158f), "Catatan\nBPKAD", skin.XpIconFolder, skin);
            AddDesktopIcon(root.transform, "Icon_Trash", new Vector2(1372f, -520f), "Recycle Bin", skin.XpIconTrash, skin);

            // Balon notifikasi kuning pucat klasik Windows XP (#FFFFE1) di atas System Tray
            GameObject balloon = AddImage(root.transform, "XP_Tray_Balloon", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 54f), new Vector2(340f, 76f), new Color(1.000f, 1.000f, 0.882f, 1f), skin.PanelSmall, Image.Type.Sliced);
            Outline bOutline = balloon.AddComponent<Outline>();
            bOutline.effectColor = new Color(0.18f, 0.18f, 0.18f, 1f);
            bOutline.effectDistance = new Vector2(1f, -1f);
            Shadow bShadow = balloon.AddComponent<Shadow>();
            bShadow.effectColor = new Color(0f, 0f, 0f, 0.30f);
            bShadow.effectDistance = new Vector2(2f, -2f);
            AddPortalText(balloon.transform, "Title", "Portal SIPD Siap Digunakan", new Vector2(14f, -8f), new Vector2(280f, 20f), skin.SansBold, 13, Ink, TextAnchor.MiddleLeft);
            AddPortalText(balloon.transform, "Msg", "Klik ikon SIPD Kalteng di desktop untuk membuka modul anggaran BTT.", new Vector2(14f, -28f), new Vector2(312f, 38f), skin.Sans, 12, InkSoft, TextAnchor.UpperLeft);
            GameObject bClose = AddImage(balloon.transform, "Btn_Balloon_Close", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-6f, -6f), new Vector2(18f, 18f), new Color(0.92f, 0.90f, 0.78f, 1f));
            bClose.GetComponent<Image>().raycastTarget = true;
            Button bBtn = bClose.AddComponent<Button>();
            bBtn.targetGraphic = bClose.GetComponent<Image>();
            AddPortalText(bClose.transform, "X", "x", Vector2.zero, new Vector2(18f, 18f), skin.SansBold, 11, InkSoft, TextAnchor.MiddleCenter);

            // Jendela Notepad opsional untuk ikon Catatan BPKAD (nonaktif saat awal)
            BuildXpNoteWindow(root.transform, skin);

            // Menu Start klasik Windows XP (nonaktif saat awal)
            BuildXpStartMenu(root.transform, skin);

            // Taskbar Luna biru + tombol Start hijau + System Tray jam WIB
            BuildXpTaskbar(root.transform, skin);
        }

        private static void EnsureSceneEventSystem()
        {
            EventSystem es = UnityEngine.Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include);
            if (es == null)
            {
                GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es = go.GetComponent<EventSystem>();
            }

            StandaloneInputModule legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy != null)
            {
                UnityEngine.Object.DestroyImmediate(legacy);
            }

            InputSystemUIInputModule module = es.GetComponent<InputSystemUIInputModule>();
            if (module == null)
            {
                module = es.gameObject.AddComponent<InputSystemUIInputModule>();
            }

            const string inputPath = "Assets/InputSystem_Actions.inputactions";
            InputActionAsset asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(inputPath);
            if (asset != null)
            {
                module.actionsAsset = asset;
                UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(inputPath);
                module.point = FindActionRef(subAssets, "UI/Point");
                module.leftClick = FindActionRef(subAssets, "UI/Click");
                module.middleClick = FindActionRef(subAssets, "UI/MiddleClick");
                module.rightClick = FindActionRef(subAssets, "UI/RightClick");
                module.scrollWheel = FindActionRef(subAssets, "UI/ScrollWheel");
                module.move = FindActionRef(subAssets, "UI/Navigate");
                module.submit = FindActionRef(subAssets, "UI/Submit");
                module.cancel = FindActionRef(subAssets, "UI/Cancel");
            }
            else
            {
                module.AssignDefaultActions();
            }

            EditorUtility.SetDirty(module);
            EditorUtility.SetDirty(es.gameObject);
        }

        private static InputActionReference FindActionRef(UnityEngine.Object[] assets, string name)
        {
            for (var i = 0; i < assets.Length; i++)
            {
                if (assets[i] is InputActionReference r && r.name == name)
                {
                    return r;
                }
            }

            return null;
        }

        private static void EnsureAllButtonsRaycastable()
        {
            foreach (Button btn in UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Graphic g = btn.targetGraphic != null ? btn.targetGraphic : btn.GetComponent<Graphic>();
                if (g != null && !g.raycastTarget)
                {
                    g.raycastTarget = true;
                    EditorUtility.SetDirty(g);
                }
            }
        }

        private static void HideOverlayCanvases()
        {
            string[] overlays = { "Monitor_Canvas", "Document_Canvas", "Phone_Canvas" };
            for (var i = 0; i < overlays.Length; i++)
            {
                GameObject go = FindRoot(overlays[i]);
                if (go != null && go.activeSelf)
                {
                    go.SetActive(false);
                    EditorUtility.SetDirty(go);
                }
            }
        }

        private static void AddDesktopIcon(Transform parent, string name, Vector2 pos, string label, Sprite iconSprite, UiSkin skin)
        {
            GameObject btnGo = AddImage(parent, name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), pos, new Vector2(104f, 112f), Color.white, skin.PanelSmall, Image.Type.Sliced);
            Image bgImg = btnGo.GetComponent<Image>();
            bgImg.raycastTarget = true;

            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = bgImg;
            ColorBlock cb = btn.colors;
            cb.normalColor = new Color(0.192f, 0.416f, 0.773f, 0.01f);
            cb.highlightedColor = new Color(0.192f, 0.416f, 0.773f, 0.48f);
            cb.pressedColor = new Color(0.120f, 0.300f, 0.650f, 0.70f);
            cb.selectedColor = new Color(0.192f, 0.416f, 0.773f, 0.35f);
            btn.colors = cb;

            if (iconSprite != null)
            {
                AddImage(btnGo.transform, "Icon", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(60f, 60f), Color.white, iconSprite, Image.Type.Simple);
            }

            GameObject lblGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            lblGo.transform.SetParent(btnGo.transform, false);
            RectTransform lblRt = (RectTransform)lblGo.transform;
            lblRt.anchorMin = new Vector2(0f, 1f);
            lblRt.anchorMax = new Vector2(1f, 1f);
            lblRt.pivot = new Vector2(0.5f, 1f);
            lblRt.anchoredPosition = new Vector2(0f, -72f);
            lblRt.sizeDelta = new Vector2(-6f, 36f);
            Text txt = lblGo.GetComponent<Text>();
            txt.text = label;
            txt.font = skin.SansBold;
            txt.fontSize = 13;
            txt.color = Color.white;
            txt.alignment = TextAnchor.UpperCenter;
            txt.lineSpacing = 1.05f;
            txt.raycastTarget = false;

            Shadow txtShadow = lblGo.AddComponent<Shadow>();
            txtShadow.effectColor = new Color(0f, 0f, 0f, 0.92f);
            txtShadow.effectDistance = new Vector2(1f, -1f);
        }

        private static void BuildXpTaskbar(Transform parent, UiSkin skin)
        {
            GameObject taskbar = AddImage(parent, "XP_Taskbar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 42f), new Color(0.141f, 0.365f, 0.835f, 1f));
            AddImage(taskbar.transform, "XP_Taskbar_Highlight", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 4f), new Color(0.280f, 0.570f, 0.960f, 1f));
            AddImage(taskbar.transform, "XP_Taskbar_TopLine", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 1f), new Color(0.080f, 0.240f, 0.620f, 1f));

            // Tombol Start Hijau Klasik XP
            GameObject startGo = AddImage(taskbar.transform, "XP_StartButton", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(138f, 0f), new Color(0.215f, 0.575f, 0.220f, 1f));
            startGo.GetComponent<Image>().raycastTarget = true;
            AddImage(startGo.transform, "Start_TopSheen", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 5f), new Color(0.450f, 0.800f, 0.430f, 1f));
            AddImage(startGo.transform, "Start_RightBorder", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(2f, 0f), new Color(0.110f, 0.340f, 0.120f, 1f));
            Button startBtn = startGo.AddComponent<Button>();
            startBtn.targetGraphic = startGo.GetComponent<Image>();

            if (skin.XpStartLogo != null)
            {
                AddImage(startGo.transform, "Start_Logo", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(24f, 24f), Color.white, skin.XpStartLogo, Image.Type.Simple);
            }

            GameObject startLbl = new GameObject("Start_Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            startLbl.transform.SetParent(startGo.transform, false);
            RectTransform startLblRt = (RectTransform)startLbl.transform;
            startLblRt.anchorMin = Vector2.zero;
            startLblRt.anchorMax = Vector2.one;
            startLblRt.offsetMin = new Vector2(46f, 0f);
            startLblRt.offsetMax = new Vector2(-8f, 0f);
            Text startTxt = startLbl.GetComponent<Text>();
            startTxt.text = "start";
            startTxt.font = skin.SansBold;
            startTxt.fontSize = 20;
            startTxt.fontStyle = FontStyle.BoldAndItalic;
            startTxt.color = Color.white;
            startTxt.alignment = TextAnchor.MiddleLeft;
            startTxt.raycastTarget = false;
            Shadow stShadow = startLbl.AddComponent<Shadow>();
            stShadow.effectColor = new Color(0f, 0.18f, 0f, 0.75f);
            stShadow.effectDistance = new Vector2(1f, -1f);

            // Tab Aplikasi SIPD di Taskbar (aktif saat SIPD terbuka atau diminimize)
            GameObject taskBtnGo = AddImage(taskbar.transform, "Task_SIPD_Btn", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(150f, 0f), new Vector2(260f, 30f), new Color(0.105f, 0.275f, 0.680f, 1f), skin.PanelSmall, Image.Type.Sliced);
            taskBtnGo.GetComponent<Image>().raycastTarget = true;
            Outline tbOutline = taskBtnGo.AddComponent<Outline>();
            tbOutline.effectColor = new Color(0.060f, 0.180f, 0.480f, 1f);
            tbOutline.effectDistance = new Vector2(1f, -1f);
            Button tbBtn = taskBtnGo.AddComponent<Button>();
            tbBtn.targetGraphic = taskBtnGo.GetComponent<Image>();
            if (skin.XpIconSipd != null)
            {
                AddImage(taskBtnGo.transform, "Icon", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(18f, 18f), Color.white, skin.XpIconSipd, Image.Type.Simple);
            }
            AddPortalText(taskBtnGo.transform, "Label", "Portal SIPD - Pemerint...", new Vector2(32f, 0f), new Vector2(220f, 30f), skin.SansBold, 13, Color.white, TextAnchor.MiddleLeft);
            taskBtnGo.SetActive(false);

            // System Tray Biru Terang + Jam Live
            GameObject trayBg = AddImage(taskbar.transform, "XP_Tray_Bg", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(156f, 0f), new Color(0.070f, 0.560f, 0.900f, 1f));
            AddImage(trayBg.transform, "Tray_LeftBorder", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(2f, 0f), new Color(0.045f, 0.350f, 0.650f, 1f));

            GameObject clockGo = new GameObject("XP_Tray_Clock", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            clockGo.transform.SetParent(taskbar.transform, false);
            RectTransform clockRt = (RectTransform)clockGo.transform;
            clockRt.anchorMin = new Vector2(1f, 0f);
            clockRt.anchorMax = new Vector2(1f, 1f);
            clockRt.pivot = new Vector2(1f, 0.5f);
            clockRt.anchoredPosition = new Vector2(-12f, 0f);
            clockRt.sizeDelta = new Vector2(132f, 0f);
            Text clockTxt = clockGo.GetComponent<Text>();
            clockTxt.text = "09:00 WIB";
            clockTxt.font = skin.SansBold;
            clockTxt.fontSize = 14;
            clockTxt.color = Color.white;
            clockTxt.alignment = TextAnchor.MiddleCenter;
            clockTxt.raycastTarget = false;
        }

        private static void BuildXpStartMenu(Transform parent, UiSkin skin)
        {
            GameObject menu = AddImage(parent, "XP_StartMenu", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(2f, 42f), new Vector2(330f, 260f), new Color(0.960f, 0.970f, 0.985f, 1f), skin.PanelSmall, Image.Type.Sliced);
            Outline menuOutline = menu.AddComponent<Outline>();
            menuOutline.effectColor = new Color(0.080f, 0.280f, 0.680f, 1f);
            menuOutline.effectDistance = new Vector2(2f, -2f);

            // Header Pengguna XP
            AddImage(menu.transform, "Header", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 54f), new Color(0.110f, 0.360f, 0.780f, 1f));
            AddPortalText(menu.transform, "UserLabel", "PPK \u2014 BPBD Kalimantan Tengah", new Vector2(16f, -8f), new Vector2(298f, 38f), skin.SansBold, 15, Color.white, TextAnchor.MiddleLeft);

            // Item Menu
            AddStartMenuItem(menu.transform, "StartItem_SIPD", new Vector2(12f, -66f), "SIPD Kalteng (Modul BTT)", new Color(0.067f, 0.220f, 0.420f, 1f), skin, true);
            AddStartMenuItem(menu.transform, "StartItem_Note", new Vector2(12f, -124f), "Catatan BPKAD.txt", AppText, skin, false);

            // Footer Biru Bawah + Keluar
            AddImage(menu.transform, "Footer", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 46f), new Color(0.220f, 0.490f, 0.870f, 1f));
            AddStartMenuItem(menu.transform, "StartItem_Exit", new Vector2(12f, -218f), "Kembali ke Meja Kerja (Esc)", Color.white, skin, false, new Color(0.800f, 0.220f, 0.160f, 1f), 36f);

            menu.SetActive(false);
        }

        private static void AddStartMenuItem(Transform parent, string name, Vector2 pos, string label, Color textColor, UiSkin skin, bool bold, Color? bgOverride = null, float height = 46f)
        {
            Color bg = bgOverride ?? Color.white;
            GameObject item = AddImage(parent, name, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), pos, new Vector2(306f, height), bg, skin.PanelSmall, Image.Type.Sliced);
            item.GetComponent<Image>().raycastTarget = true;
            if (!bgOverride.HasValue)
            {
                Outline o = item.AddComponent<Outline>();
                o.effectColor = new Color(0.840f, 0.875f, 0.920f, 1f);
                o.effectDistance = new Vector2(1f, -1f);
            }

            Button btn = item.AddComponent<Button>();
            btn.targetGraphic = item.GetComponent<Image>();
            AddPortalText(item.transform, "Label", label, new Vector2(14f, 0f), new Vector2(278f, height), bold ? skin.SansBold : skin.Sans, 14, textColor, TextAnchor.MiddleLeft);
        }

        private static void BuildXpNoteWindow(Transform parent, UiSkin skin)
        {
            GameObject win = AddImage(parent, "XP_NoteWindow", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(620f, 340f), Color.white, skin.PanelSmall, Image.Type.Sliced);
            Outline winOutline = win.AddComponent<Outline>();
            winOutline.effectColor = new Color(0.080f, 0.290f, 0.720f, 1f);
            winOutline.effectDistance = new Vector2(2f, -2f);

            AddImage(win.transform, "TitleBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 38f), new Color(0.080f, 0.310f, 0.760f, 1f));
            AddPortalText(win.transform, "TitleText", "Catatan_BPKAD.txt \u2014 Notepad", new Vector2(14f, 0f), new Vector2(520f, 38f), skin.SansBold, 14, Color.white, TextAnchor.MiddleLeft);

            GameObject closeGo = AddImage(win.transform, "Btn_Note_Close", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(582f, -5f), new Vector2(28f, 28f), new Color(0.835f, 0.235f, 0.175f, 1f), skin.PanelSmall, Image.Type.Sliced);
            closeGo.GetComponent<Image>().raycastTarget = true;
            Button closeBtn = closeGo.AddComponent<Button>();
            closeBtn.targetGraphic = closeGo.GetComponent<Image>();
            AddPortalText(closeGo.transform, "Label", "X", Vector2.zero, new Vector2(28f, 28f), skin.SansBold, 14, Color.white, TextAnchor.MiddleCenter);

            AddPortalText(
                win.transform,
                "Body",
                "MEMO INTERNAL BPKAD PROVINSI KALIMANTAN TENGAH\n" +
                "----------------------------------------------------------\n" +
                "1. Anggaran BTT Tahap 1 sebesar Rp 310.000.000 telah disinkronkan ke aplikasi SIPD Kalteng.\n" +
                "2. Buka ikon \"SIPD Kalteng (BTT)\" di desktop untuk melihat alokasi & peta sebaran titik panas.\n" +
                "3. Verifikasi seluruh kuitansi CV Cahaya Logistik dan memo Damkar di atas meja sebelum menempelkan cap disposisi.",
                new Vector2(20f, -56f),
                new Vector2(580f, 260f),
                skin.Mono,
                14,
                Ink,
                TextAnchor.UpperLeft
            );

            win.SetActive(false);
        }

        private static void AddHeaderRule(GameObject canvas)
        {
            Transform header = FindDeep(canvas.transform, "Terminal_Header");
            if (header == null)
            {
                return;
            }

            RemoveChild(header, "Terminal_HeaderRule");
            AddImage(header, "Terminal_HeaderRule", Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 2f), new Color(0.280f, 0.450f, 0.650f, 0.65f));
        }

        private static void AddTabBars(GameObject canvas)
        {
            string[] tabs = { "Tab_ALOKASI", "Tab_HOTSPOT", "Tab_REALISASI", "Tab_PENGAJUAN" };
            Color goldUnderline = new Color(0.96f, 0.65f, 0.14f, 1f);
            for (var i = 0; i < tabs.Length; i++)
            {
                Transform tab = FindDeep(canvas.transform, tabs[i]);
                if (tab == null)
                {
                    continue;
                }

                RemoveChild(tab, "Active_Bar");
                GameObject bar = AddImage(tab, "Active_Bar", Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 3f), goldUnderline);
                bar.SetActive(i == 0);
            }
        }

        private static void AddMeterTicks(GameObject canvas, string panelName, string trackName, int segments)
        {
            Transform panel = FindDeep(canvas.transform, panelName);
            Transform track = FindDeep(canvas.transform, trackName);
            if (panel == null || track == null)
            {
                return;
            }

            RectTransform rect = track as RectTransform;
            if (rect == null || rect.sizeDelta.x <= 0f)
            {
                return;
            }

            for (var i = 1; i <= segments; i++)
            {
                string name = trackName + "_Tick_" + i;
                RemoveChild(panel, name);
                float offset = rect.sizeDelta.x * (i / (float)(segments + 1));
                AddImage(panel, name, rect.anchorMin, rect.anchorMax, rect.pivot, rect.anchoredPosition + new Vector2(offset, 0f), new Vector2(1f, rect.sizeDelta.y), new Color(0.067f, 0.086f, 0.114f, 0.70f));
            }
        }

        private static void ClearEffects(GameObject target)
        {
            Shadow[] shadows = target.GetComponents<Shadow>();
            for (var i = 0; i < shadows.Length; i++)
            {
                if (!(shadows[i] is Outline))
                {
                    UnityEngine.Object.DestroyImmediate(shadows[i]);
                }
            }

            Outline[] outlines = target.GetComponents<Outline>();
            for (var i = 0; i < outlines.Length; i++)
            {
                UnityEngine.Object.DestroyImmediate(outlines[i]);
            }
        }

        private static void HideChild(GameObject root, string name)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null || !t.gameObject.activeSelf)
            {
                return;
            }

            t.gameObject.SetActive(false);
            EditorUtility.SetDirty(t.gameObject);
        }

        private static void SetFlat(GameObject root, string name, Color color)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return;
            }

            Image img = t.GetComponent<Image>();
            if (img == null)
            {
                return;
            }

            img.sprite = null;
            img.type = Image.Type.Simple;
            img.color = color;
            EditorUtility.SetDirty(img);
        }

        private static void SetRect(GameObject root, string name, Vector2 position, Vector2 size)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return;
            }

            RectTransform rect = t.GetComponent<RectTransform>();
            if (rect == null)
            {
                return;
            }

            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            EditorUtility.SetDirty(rect);
        }

        private static void SetTextRect(GameObject root, string name, Vector2 position, Vector2 size)
        {
            SetRect(root, name, position, size);
        }

        private static void SetTextWrap(GameObject root, string name, bool wrap)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return;
            }

            Text text = t.GetComponent<Text>();
            if (text == null)
            {
                return;
            }

            text.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            text.verticalOverflow = wrap ? VerticalWrapMode.Truncate : VerticalWrapMode.Overflow;
            EditorUtility.SetDirty(text);
        }

        private static void SetAllFonts(GameObject root, Font font)
        {
            if (font == null)
            {
                return;
            }

            foreach (Text text in root.GetComponentsInChildren<Text>(true))
            {
                text.font = font;
                EditorUtility.SetDirty(text);
            }
        }

        private static void StyleText(GameObject root, string name, Font font, int size, Color color, TextAnchor? alignment = null, float lineSpacing = 1f, bool bestFit = false, int minSize = 8, int maxSize = 40, bool bold = false)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return;
            }

            Text text = t.GetComponent<Text>();
            if (text == null)
            {
                return;
            }

            if (font != null)
            {
                text.font = font;
            }

            text.fontSize = size;
            text.color = color;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.lineSpacing = lineSpacing;
            if (alignment.HasValue)
            {
                text.alignment = alignment.Value;
            }

            text.resizeTextForBestFit = bestFit;
            if (bestFit)
            {
                text.resizeTextMinSize = minSize;
                text.resizeTextMaxSize = maxSize;
            }

            EditorUtility.SetDirty(text);
        }

        private static void SetPanel(GameObject root, string name, Color color, Sprite sprite, Image.Type type)
        {
            Image img = SetImage(root, name, color);
            if (img == null)
            {
                return;
            }

            img.sprite = sprite;
            img.type = type;
            img.pixelsPerUnitMultiplier = 1f;
            EditorUtility.SetDirty(img);
        }

        private static Image SetImage(GameObject root, string name, Color color, Sprite sprite = null, Image.Type type = Image.Type.Simple)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return null;
            }

            Image img = t.GetComponent<Image>();
            if (img == null)
            {
                return null;
            }

            img.color = color;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = type;
            }

            EditorUtility.SetDirty(img);
            return img;
        }

        private static void SetText(GameObject root, string name, string text, Color color)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return;
            }

            Text uiText = t.GetComponent<Text>();
            if (uiText == null)
            {
                return;
            }

            uiText.text = text;
            uiText.color = color;
            EditorUtility.SetDirty(uiText);
        }

        private static void SetTextColor(GameObject root, string name, Color color)
        {
            Transform t = FindDeep(root.transform, name);
            if (t == null)
            {
                return;
            }

            Text uiText = t.GetComponent<Text>();
            if (uiText == null)
            {
                return;
            }

            uiText.color = color;
            EditorUtility.SetDirty(uiText);
        }

        private static GameObject AddImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size, Color color, Sprite sprite = null, Image.Type type = Image.Type.Simple)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.type = type;
            image.color = color;
            image.raycastTarget = false;
            return go;
        }

        private static RawImage AddRawImage(Transform parent, string name, Texture texture, Color color, Rect uv)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            RawImage raw = go.GetComponent<RawImage>();
            raw.texture = texture;
            raw.color = color;
            raw.uvRect = uv;
            raw.raycastTarget = false;
            return raw;
        }

        private static void RemoveChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
        }

        private static GameObject FindRoot(string name)
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name)
                {
                    return root;
                }
            }

            return null;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name)
            {
                return root;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                Transform found = FindDeep(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static void EnsureBudgetConfig()
        {
            BudgetConfig config = AssetDatabase.LoadAssetAtPath<BudgetConfig>(BudgetConfigPath);
            if (config == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(BudgetConfigPath) ?? "Assets/_Project/Data/Config");
                config = ScriptableObject.CreateInstance<BudgetConfig>();
                config.Configure(BudgetSettings.Default);
                AssetDatabase.CreateAsset(config, BudgetConfigPath);
            }

            GameObject root = FindRoot("GameRoot");
            GameRoot gameRoot = root != null ? root.GetComponent<GameRoot>() : null;
            if (gameRoot == null)
            {
                return;
            }

            SerializedObject serialized = new SerializedObject(gameRoot);
            SerializedProperty property = serialized.FindProperty("budgetConfig");
            if (property != null)
            {
                property.objectReferenceValue = config;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(gameRoot);
            }
        }

        private static void EnsureGeneratedAssets()
        {
            Directory.CreateDirectory(GeneratedFolder);
            RegenerateHandwrittenSignature();
            GenerateXpAssets();
            GenerateGovAssets();
            AssetDatabase.ImportAsset(FontFolder + "/IBMPlexMono-Regular.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FontFolder + "/IBMPlexMono-SemiBold.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FontFolder + "/IBMPlexMono-Bold.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FontFolder + "/SpecialElite-Regular.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset("Assets/_Project/UI/Fonts/CourierPrime-Bold.ttf", ImportAssetOptions.ForceSynchronousImport);
        }

        private static void GenerateGovAssets()
        {
            GenerateGovCrest();
            GenerateGovCircularStamp();
            GenerateGovLogoSipd();
            GenerateIndonesianFlag();
            GenerateGovKpiIcon();
            GeneratePortalHeroBanner();
            GenerateGovCoinsIcon();
            GenerateGovTargetIcon();
            GenerateGovDocBlueIcon();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureXpSprite(GeneratedFolder + "/GovSeal_Garuda.png");
            ConfigureXpSprite(GeneratedFolder + "/GovStamp_Circle.png");
            ConfigureXpSprite(GeneratedFolder + "/GovLogo_Sipd.png");
            ConfigureXpSprite(GeneratedFolder + "/IdFlag.png");
            ConfigureXpSprite(GeneratedFolder + "/GovIcon_Kpi.png");
            ConfigureXpSprite(GeneratedFolder + "/GovIcon_Coins.png");
            ConfigureXpSprite(GeneratedFolder + "/GovIcon_Target.png");
            ConfigureXpSprite(GeneratedFolder + "/GovIcon_DocBlue.png");
            ConfigureXpSprite(GeneratedFolder + "/PortalHero_Bg.png");

            TextureImporter heroImp = AssetImporter.GetAtPath(GeneratedFolder + "/PortalHero_Bg.png") as TextureImporter;
            if (heroImp != null)
            {
                heroImp.maxTextureSize = 2048;
                heroImp.SaveAndReimport();
            }
        }

        private static void GenerateGovCrest()
        {
            const int s = 160;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];
            Color gold = new Color(0.84f, 0.64f, 0.14f, 1f);
            Color goldDark = new Color(0.62f, 0.44f, 0.08f, 1f);
            Color red = new Color(0.78f, 0.14f, 0.14f, 1f);
            Color white = new Color(0.97f, 0.97f, 0.96f, 1f);
            Color ribbon = new Color(0.95f, 0.94f, 0.90f, 1f);

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = (x + 0.5f) / s * 2f - 1f;
                    float ny = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    Color c = Color.clear;

                    // Sayap emas simetris ala lambang negara/daerah
                    float wingWidth = Mathf.Lerp(0.18f, 0.88f, Mathf.Clamp01((ny + 0.35f) / 0.95f));
                    bool inWings = ny > -0.45f && ny < 0.62f && Mathf.Abs(nx) < wingWidth && (Mathf.Abs(nx) > 0.14f || ny < 0.48f);
                    if (inWings)
                    {
                        float feather = Mathf.Sin((ny + 0.5f) * 34f - Mathf.Abs(nx) * 8f);
                        c = feather > -0.25f ? gold : goldDark;
                    }

                    // Pita bawah
                    if (ny > -0.78f && ny < -0.52f && Mathf.Abs(nx) < 0.68f)
                    {
                        c = (ny > -0.56f || ny < -0.74f) ? goldDark : ribbon;
                    }

                    // Perisai tengah Merah-Putih dengan bingkai emas
                    bool inShield = Mathf.Abs(nx) < 0.32f && ny > -0.42f && ny < 0.28f && (ny > -0.18f || Mathf.Abs(nx) < 0.32f * Mathf.Clamp01((ny + 0.46f) / 0.28f));
                    if (inShield)
                    {
                        bool rim = Mathf.Abs(nx) > 0.27f || ny > 0.23f || ny < -0.36f;
                        if (rim) c = goldDark;
                        else if (r < 0.11f) c = gold;
                        else c = ny > -0.05f ? red : white;
                    }

                    // Mahkota / kepala burung di puncak
                    if (ny >= 0.28f && ny < 0.64f && Mathf.Abs(nx) < 0.18f * (1f - (ny - 0.28f) * 1.4f))
                    {
                        c = gold;
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovSeal_Garuda.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateGovCircularStamp()
        {
            const int s = 256;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = (x + 0.5f) / s * 2f - 1f;
                    float ny = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float ang = Mathf.Atan2(ny, nx);

                    // Efek serat stempel basah halus
                    float grit = Mathf.PerlinNoise(x * 0.22f, y * 0.22f);
                    float inkAlpha = 0f;

                    // Lingkaran luar tebal + lingkaran dalam + ring tengah (seperti stempel dinas RI asli)
                    if (Mathf.Abs(r - 0.90f) < 0.022f) inkAlpha = 1f;
                    else if (Mathf.Abs(r - 0.83f) < 0.010f) inkAlpha = 0.85f;
                    else if (Mathf.Abs(r - 0.56f) < 0.014f) inkAlpha = 0.95f;

                    // Dua garis sejajar horizontal di tengah ring untuk teks DISPOSISI / BPBD
                    if (r < 0.56f && (Mathf.Abs(ny - 0.22f) < 0.012f || Mathf.Abs(ny + 0.22f) < 0.012f))
                    {
                        inkAlpha = Mathf.Max(inkAlpha, 0.85f);
                    }

                    // Simulasi huruf melingkar putus-putus pada sabuk stempel atas & bawah (tanpa menutupi teks tengah)
                    if (r > 0.62f && r < 0.78f && Mathf.Abs(ny) > 0.14f)
                    {
                        float charBeat = Mathf.Sin(ang * 26f);
                        if (charBeat > 0.15f)
                        {
                            inkAlpha = Mathf.Max(inkAlpha, 0.78f);
                        }
                    }

                    // Bintang kecil kiri & kanan pemisah teks sabuk
                    if (r > 0.66f && r < 0.74f && Mathf.Abs(ny) < 0.05f)
                    {
                        inkAlpha = Mathf.Max(inkAlpha, 0.92f);
                    }

                    inkAlpha *= Mathf.Lerp(0.74f, 1.0f, grit);
                    px[y * s + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(inkAlpha));
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovStamp_Circle.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateGovLogoSipd()
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];
            Color blueRibbon = new Color(0.12f, 0.48f, 0.88f, 1f);
            Color blueLight = new Color(0.24f, 0.62f, 0.96f, 1f);
            Color goldRibbon = new Color(0.95f, 0.68f, 0.14f, 1f);

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    Color c = Color.clear;

                    // Pita atas emas melengkung + titik aksen biru kanan atas (gaya emblem BPS / portal kalteng)
                    float topDx = (nx - 0.46f) / 0.34f;
                    float topDy = (ny - 0.68f) / 0.22f;
                    float topR = Mathf.Sqrt(topDx * topDx + topDy * topDy);
                    if (topR > 0.48f && topR < 0.95f && ny > 0.56f && nx < 0.74f)
                    {
                        c = goldRibbon;
                    }

                    float dotDist = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.75f, 0.80f));
                    if (dotDist < 0.085f)
                    {
                        c = blueLight;
                    }

                    float botDx = (nx - 0.50f) / 0.36f;
                    float botDy = (ny - 0.40f) / 0.28f;
                    float botR = Mathf.Sqrt(botDx * botDx + botDy * botDy);
                    if (botR > 0.46f && botR < 0.98f && (ny < 0.62f || nx < 0.48f))
                    {
                        c = nx > 0.52f && ny < 0.46f ? goldRibbon : Color.Lerp(blueRibbon, blueLight, ny);
                    }

                    if (ny > 0.45f && ny < 0.61f && nx > 0.20f && nx < 0.78f)
                    {
                        c = Color.Lerp(blueRibbon, blueLight, nx);
                    }

                    if (ny > 0.14f && ny < 0.30f && nx > 0.16f && nx < 0.62f)
                    {
                        c = blueRibbon;
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovLogo_Sipd.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GeneratePortalHeroBanner()
        {
            const int w = 1024;
            const int h = 164;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];

            Color deepLeft = new Color(0.039f, 0.165f, 0.396f, 1f);
            Color midBlue = new Color(0.055f, 0.227f, 0.525f, 1f);
            Color waveBlueA = new Color(0.075f, 0.278f, 0.612f, 1f);
            Color waveBlueB = new Color(0.098f, 0.333f, 0.698f, 1f);
            Color mapSilhouette = new Color(0.20f, 0.48f, 0.86f, 1f);

            Vector2[] kaltengPoly =
            {
                new Vector2(0.742f, 0.24f),
                new Vector2(0.768f, 0.18f),
                new Vector2(0.795f, 0.23f),
                new Vector2(0.835f, 0.15f),
                new Vector2(0.878f, 0.16f),
                new Vector2(0.900f, 0.26f),
                new Vector2(0.918f, 0.38f),
                new Vector2(0.910f, 0.50f),
                new Vector2(0.932f, 0.62f),
                new Vector2(0.908f, 0.75f),
                new Vector2(0.886f, 0.88f),
                new Vector2(0.858f, 0.84f),
                new Vector2(0.840f, 0.72f),
                new Vector2(0.816f, 0.68f),
                new Vector2(0.798f, 0.54f),
                new Vector2(0.772f, 0.46f),
                new Vector2(0.752f, 0.36f)
            };

            for (var y = 0; y < h; y++)
            {
                float ny = y / (float)h;
                for (var x = 0; x < w; x++)
                {
                    float nx = x / (float)w;
                    Color c = Color.Lerp(deepLeft, midBlue, Mathf.Clamp01(nx * 0.85f + ny * 0.25f));

                    float wave1 = 0.18f + 0.55f * Mathf.Pow(Mathf.Clamp01((nx - 0.32f) / 0.55f), 1.4f);
                    if (ny < wave1)
                    {
                        c = Color.Lerp(c, waveBlueA, 0.65f);
                    }

                    float wave2 = -0.05f + 0.72f * Mathf.Pow(Mathf.Clamp01((nx - 0.48f) / 0.50f), 1.6f);
                    if (ny < wave2)
                    {
                        c = Color.Lerp(c, waveBlueB, 0.55f);
                    }

                    if (nx > 0.72f && nx < 0.95f && ny > 0.14f && ny < 0.90f)
                    {
                        if (IsPointInPolygon(new Vector2(nx, ny), kaltengPoly))
                        {
                            c = Color.Lerp(c, mapSilhouette, 0.34f);
                        }
                    }

                    px[y * w + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/PortalHero_Bg.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static bool IsPointInPolygon(Vector2 pt, Vector2[] poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if (((poly[i].y > pt.y) != (poly[j].y > pt.y)) &&
                    (pt.x < (poly[j].x - poly[i].x) * (pt.y - poly[i].y) / (poly[j].y - poly[i].y + 0.00001f) + poly[i].x))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static void GenerateGovCoinsIcon()
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];
            Color circleBlue = new Color(0.067f, 0.267f, 0.576f, 1f);

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = (x + 0.5f) / s * 2f - 1f;
                    float ny = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 0.94f)
                    {
                        px[y * s + x] = Color.clear;
                        continue;
                    }

                    Color c = circleBlue;
                    float cdx = nx / 0.44f;
                    float topDom = Mathf.Sqrt(cdx * cdx + ((ny - 0.28f) / 0.16f) * ((ny - 0.28f) / 0.16f));
                    bool inCoinTop = topDom < 1f;
                    bool inStack = Mathf.Abs(nx) < 0.44f && ny > -0.44f && ny < 0.28f;
                    float bandY = (ny + 0.44f) / 0.24f;
                    bool isGap = inStack && Mathf.Abs(bandY - Mathf.Round(bandY)) < 0.14f;

                    if ((inCoinTop || inStack) && !isGap)
                    {
                        c = Color.white;
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovIcon_Coins.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateGovTargetIcon()
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];
            Color circleBlue = new Color(0.067f, 0.267f, 0.576f, 1f);

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = (x + 0.5f) / s * 2f - 1f;
                    float ny = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 0.94f)
                    {
                        px[y * s + x] = Color.clear;
                        continue;
                    }

                    Color c = circleBlue;
                    bool ringOuter = r > 0.52f && r < 0.64f;
                    bool ringInner = r > 0.25f && r < 0.36f;
                    bool bullseye = r < 0.12f;
                    bool arrowShaft = nx > 0.0f && ny > 0.0f && Mathf.Abs(nx - ny) < 0.075f && r < 0.78f;

                    if (ringOuter || ringInner || bullseye || arrowShaft)
                    {
                        c = Color.white;
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovIcon_Target.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateGovDocBlueIcon()
        {
            const int w = 128;
            const int h = 156;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];
            Color docBlue = new Color(0.118f, 0.510f, 0.910f, 1f);
            Color foldLight = new Color(0.600f, 0.800f, 0.980f, 1f);

            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    float nx = x / (float)w;
                    float ny = y / (float)h;
                    if (nx < 0.10f || nx > 0.90f || ny < 0.06f || ny > 0.94f || nx + ny > 1.56f)
                    {
                        px[y * w + x] = Color.clear;
                        continue;
                    }

                    Color c = docBlue;
                    if (nx > 0.62f && ny > 0.66f)
                    {
                        c = foldLight;
                    }

                    bool line1 = ny > 0.52f && ny < 0.59f && nx > 0.24f && nx < 0.76f;
                    bool line2 = ny > 0.37f && ny < 0.44f && nx > 0.24f && nx < 0.76f;
                    bool line3 = ny > 0.22f && ny < 0.29f && nx > 0.24f && nx < 0.62f;
                    if (line1 || line2 || line3)
                    {
                        c = Color.white;
                    }

                    px[y * w + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovIcon_DocBlue.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateIndonesianFlag()
        {
            const int w = 64;
            const int h = 44;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];

            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    px[y * w + x] = y >= h / 2 ? new Color(0.84f, 0.11f, 0.14f, 1f) : new Color(0.98f, 0.98f, 0.98f, 1f);
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/IdFlag.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateGovKpiIcon()
        {
            const int s = 96;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];
            Color cyan = new Color(0.039f, 0.557f, 0.851f, 1f);
            Color navy = new Color(0.055f, 0.247f, 0.545f, 1f);

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    Color c = Color.clear;

                    // Tiga batang grafik naik + garis dasar (gaya ikon indikator BPS)
                    bool baseLine = ny > 0.18f && ny < 0.25f && nx > 0.16f && nx < 0.84f;
                    bool b1 = nx > 0.22f && nx < 0.36f && ny > 0.25f && ny < 0.50f;
                    bool b2 = nx > 0.43f && nx < 0.57f && ny > 0.25f && ny < 0.66f;
                    bool b3 = nx > 0.64f && nx < 0.78f && ny > 0.25f && ny < 0.82f;

                    if (baseLine) c = navy;
                    else if (b1 || b2 || b3) c = b3 ? navy : cyan;

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/GovIcon_Kpi.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateXpAssets()
        {
            GenerateXpWallpaper();
            GenerateXpSipdIcon();
            GenerateXpFolderIcon();
            GenerateXpTrashIcon();
            GenerateXpStartFlag();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureXpSprite(GeneratedFolder + "/XpIcon_Sipd.png");
            ConfigureXpSprite(GeneratedFolder + "/XpIcon_Folder.png");
            ConfigureXpSprite(GeneratedFolder + "/XpIcon_Trash.png");
            ConfigureXpSprite(GeneratedFolder + "/XpStart_Logo.png");

            string wpPath = GeneratedFolder + "/XpWallpaper.png";
            TextureImporter wpImp = AssetImporter.GetAtPath(wpPath) as TextureImporter;
            if (wpImp != null)
            {
                wpImp.textureType = TextureImporterType.Default;
                wpImp.mipmapEnabled = false;
                wpImp.wrapMode = TextureWrapMode.Clamp;
                wpImp.filterMode = FilterMode.Bilinear;
                wpImp.maxTextureSize = 1024;
                wpImp.textureCompression = TextureImporterCompression.Uncompressed;
                wpImp.SaveAndReimport();
            }
        }

        private static void ConfigureXpSprite(string path)
        {
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null)
            {
                return;
            }

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Bilinear;
            imp.maxTextureSize = 256;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }

        private static void GenerateXpWallpaper()
        {
            const int w = 960;
            const int h = 540;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];

            Color skyTop = new Color(0.11f, 0.42f, 0.88f, 1f);
            Color skyMid = new Color(0.36f, 0.67f, 0.98f, 1f);
            Color skyHor = new Color(0.75f, 0.89f, 1.00f, 1f);

            for (var y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1);
                for (var x = 0; x < w; x++)
                {
                    float nx = x / (float)(w - 1);

                    // Bukit utama khas Bliss (naik lembut di kiri, landai ke kanan)
                    float hillRidge = 0.46f + 0.10f * Mathf.Sin(nx * 3.1f + 0.35f) - 0.14f * nx + 0.018f * Mathf.PerlinNoise(nx * 5f, 1.3f);
                    // Bukit jauh di sisi kanan cakrawala
                    float farHill = 0.36f + 0.04f * Mathf.PerlinNoise(nx * 3.2f + 8f, 2.7f);

                    Color col;
                    if (ny > hillRidge)
                    {
                        float skyT = Mathf.Clamp01((ny - 0.32f) / 0.68f);
                        col = skyT < 0.45f
                            ? Color.Lerp(skyHor, skyMid, skyT / 0.45f)
                            : Color.Lerp(skyMid, skyTop, (skyT - 0.45f) / 0.55f);

                        // Awan cumulus lembut multi-octave
                        float n1 = Mathf.PerlinNoise(nx * 3.8f + 1.1f, ny * 5.2f + 0.7f);
                        float n2 = Mathf.PerlinNoise(nx * 9.5f + 4.3f, ny * 11.0f + 2.1f);
                        float n3 = Mathf.PerlinNoise(nx * 20f + 7.7f, ny * 22f + 5.5f);
                        float cloudNoise = n1 * 0.60f + n2 * 0.28f + n3 * 0.12f;
                        float cloudBand = Mathf.Sin(Mathf.Clamp01((ny - 0.38f) / 0.55f) * Mathf.PI);
                        float cloudMask = Mathf.SmoothStep(0.54f, 0.74f, cloudNoise * (0.68f + 0.48f * cloudBand));
                        float sunRim = Mathf.Clamp01((ny - 0.42f) * 1.6f);
                        Color cloudCol = Color.Lerp(new Color(0.84f, 0.90f, 0.97f, 1f), Color.white, sunRim);
                        col = Color.Lerp(col, cloudCol, cloudMask * 0.88f);

                        if (nx > 0.60f && ny <= farHill)
                        {
                            float ridgeSoft = Mathf.Clamp01((farHill - ny) * 90f);
                            float distFade = Mathf.SmoothStep(0.60f, 0.78f, nx);
                            Color ridgeCol = Color.Lerp(new Color(0.56f, 0.74f, 0.90f, 1f), new Color(0.42f, 0.62f, 0.82f, 1f), (farHill - ny) * 12f);
                            col = Color.Lerp(col, ridgeCol, ridgeSoft * distFade * 0.85f);
                        }
                    }
                    else
                    {
                        float depthBelow = Mathf.Clamp01((hillRidge - ny) / Mathf.Max(0.01f, hillRidge));
                        float grassGrain = Mathf.PerlinNoise(nx * 65f, ny * 95f) * 0.14f + Mathf.PerlinNoise(nx * 18f + 2f, ny * 24f) * 0.12f;

                        // Puncak bukit bermandikan cahaya matahari -> lembah hijau zamrud dalam
                        Color sunGrass = new Color(0.52f, 0.80f, 0.14f, 1f);
                        Color midGrass = new Color(0.32f, 0.64f, 0.11f, 1f);
                        Color valleyShadow = new Color(0.16f, 0.41f, 0.08f, 1f);

                        float slopeShade = Mathf.SmoothStep(0.0f, 0.85f, depthBelow + 0.22f * nx);
                        col = slopeShade < 0.45f
                            ? Color.Lerp(sunGrass, midGrass, slopeShade / 0.45f)
                            : Color.Lerp(midGrass, valleyShadow, (slopeShade - 0.45f) / 0.55f);

                        // Garis kontur lembah lembut
                        float furrow = Mathf.SmoothStep(0.45f, 0.80f, Mathf.PerlinNoise(nx * 4.2f + 0.5f, ny * 7.5f));
                        col = Color.Lerp(col, valleyShadow, furrow * 0.24f * depthBelow);
                        col += new Color(grassGrain * 0.18f, grassGrain * 0.28f, grassGrain * 0.05f, 0f);

                        // Anti-aliasing lembut tepat di tepi cakrawala
                        float edgeBlend = Mathf.Clamp01((hillRidge - ny) * 180f);
                        col = Color.Lerp(new Color(0.65f, 0.84f, 0.92f, 1f), col, edgeBlend);
                    }

                    px[y * w + x] = col;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/XpWallpaper.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateXpSipdIcon()
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    Color c = Color.clear;

                    // Bingkai aplikasi SIPD biru-emas bergaya XP
                    bool inBody = nx > 0.14f && nx < 0.88f && ny > 0.18f && ny < 0.88f;
                    if (inBody)
                    {
                        float bevel = (ny > 0.72f) ? 1f : 0f;
                        Color baseBlue = ny > 0.70f ? new Color(0.08f, 0.24f, 0.56f, 1f) : new Color(0.95f, 0.96f, 0.98f, 1f);
                        if (nx < 0.18f || nx > 0.84f || ny < 0.22f || ny > 0.84f)
                        {
                            baseBlue = new Color(0.10f, 0.30f, 0.66f, 1f);
                        }
                        else if (ny > 0.50f && ny < 0.62f && nx > 0.24f && nx < 0.78f)
                        {
                            baseBlue = new Color(0.84f, 0.66f, 0.22f, 1f);
                        }
                        else if ((ny > 0.38f && ny < 0.44f || ny > 0.28f && ny < 0.34f) && nx > 0.24f && nx < 0.72f)
                        {
                            baseBlue = new Color(0.24f, 0.38f, 0.58f, 1f);
                        }
                        c = baseBlue + new Color(bevel * 0.04f, bevel * 0.04f, bevel * 0.04f, 0f);
                    }

                    // Kotak panah shortcut putih klasik XP di kiri bawah
                    if (nx > 0.10f && nx < 0.38f && ny > 0.12f && ny < 0.40f)
                    {
                        bool border = nx < 0.13f || nx > 0.35f || ny < 0.15f || ny > 0.37f;
                        bool arrow = (nx > 0.18f && nx < 0.31f && ny > 0.19f && ny < 0.32f && Mathf.Abs((nx - 0.18f) - (ny - 0.19f)) < 0.05f) ||
                                     (nx > 0.23f && nx < 0.32f && ny > 0.26f && ny < 0.33f);
                        c = border ? new Color(0.20f, 0.25f, 0.32f, 1f) : arrow ? new Color(0.08f, 0.24f, 0.56f, 1f) : Color.white;
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/XpIcon_Sipd.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateXpFolderIcon()
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    Color c = Color.clear;

                    bool backTab = nx > 0.14f && nx < 0.48f && ny > 0.72f && ny < 0.84f;
                    bool backBody = nx > 0.14f && nx < 0.86f && ny > 0.22f && ny < 0.74f;
                    bool paperSheet = nx > 0.22f && nx < 0.80f && ny > 0.60f && ny < 0.78f;
                    bool frontFlap = nx > 0.14f && nx < 0.88f && ny > 0.20f && ny < 0.64f;

                    if (backTab || backBody)
                    {
                        c = new Color(0.86f, 0.64f, 0.14f, 1f);
                    }
                    if (paperSheet)
                    {
                        c = new Color(0.97f, 0.97f, 0.96f, 1f);
                    }
                    if (frontFlap)
                    {
                        float grad = (ny - 0.20f) / 0.44f;
                        c = Color.Lerp(new Color(0.90f, 0.64f, 0.12f, 1f), new Color(1.00f, 0.84f, 0.34f, 1f), grad);
                        if (ny > 0.61f || ny < 0.23f || nx < 0.17f || nx > 0.85f)
                        {
                            c = new Color(0.68f, 0.45f, 0.08f, 1f);
                        }
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/XpIcon_Folder.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateXpTrashIcon()
        {
            const int s = 128;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    Color c = Color.clear;

                    float halfW = Mathf.Lerp(0.20f, 0.28f, Mathf.Clamp01((ny - 0.18f) / 0.62f));
                    if (ny > 0.18f && ny < 0.80f && Mathf.Abs(nx - 0.5f) < halfW)
                    {
                        bool rim = ny > 0.72f || ny < 0.22f || Mathf.Abs(Mathf.Abs(nx - 0.5f) - halfW) < 0.03f;
                        bool stripe = Mathf.Abs(nx - 0.40f) < 0.02f || Mathf.Abs(nx - 0.50f) < 0.02f || Mathf.Abs(nx - 0.60f) < 0.02f;
                        c = rim ? new Color(0.32f, 0.56f, 0.82f, 1f) : stripe ? new Color(0.55f, 0.75f, 0.94f, 0.90f) : new Color(0.78f, 0.89f, 0.98f, 0.88f);
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/XpIcon_Trash.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void GenerateXpStartFlag()
        {
            const int s = 64;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color[] px = new Color[s * s];

            for (var y = 0; y < s; y++)
            {
                for (var x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    float wave = 0.04f * Mathf.Sin(nx * Mathf.PI * 2f);
                    Color c = Color.clear;

                    bool inBox = nx > 0.12f && nx < 0.88f && ny > (0.14f + wave) && ny < (0.86f + wave);
                    if (inBox)
                    {
                        bool gapX = Mathf.Abs(nx - 0.50f) < 0.04f;
                        bool gapY = Mathf.Abs(ny - (0.50f + wave)) < 0.04f;
                        if (!gapX && !gapY)
                        {
                            bool left = nx < 0.50f;
                            bool top = ny > (0.50f + wave);
                            if (left && top) c = new Color(0.95f, 0.30f, 0.16f, 1f);
                            else if (!left && top) c = new Color(0.48f, 0.76f, 0.22f, 1f);
                            else if (left && !top) c = new Color(0.16f, 0.56f, 0.94f, 1f);
                            else c = new Color(0.98f, 0.76f, 0.14f, 1f);
                        }
                    }

                    px[y * s + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(GeneratedFolder + "/XpStart_Logo.png", tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void RegenerateHandwrittenSignature()
        {
            const int width = 512;
            const int height = 128;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];

            // Kurva tanda tangan alami (loop awal + tarikan miring + garis bawah cepat)
            Vector2[] loopPts =
            {
                new Vector2(36f, 44f), new Vector2(58f, 92f), new Vector2(88f, 108f), new Vector2(102f, 82f),
                new Vector2(84f, 48f), new Vector2(62f, 34f), new Vector2(72f, 22f), new Vector2(106f, 46f),
                new Vector2(142f, 86f), new Vector2(168f, 70f), new Vector2(196f, 48f), new Vector2(220f, 64f),
                new Vector2(248f, 46f), new Vector2(274f, 58f), new Vector2(314f, 44f), new Vector2(358f, 56f),
                new Vector2(398f, 68f)
            };

            Vector2[] flourishPts =
            {
                new Vector2(124f, 32f), new Vector2(210f, 36f), new Vector2(310f, 38f), new Vector2(416f, 44f)
            };

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float d1 = MinPolylineDist(p, loopPts, out float t1);
                    float d2 = MinPolylineDist(p, flourishPts, out float t2);

                    float w1 = 2.6f - 0.8f * Mathf.Sin(t1 * Mathf.PI);
                    float w2 = 1.9f - 0.7f * t2;
                    float a1 = Mathf.Clamp01((w1 + 1.1f - d1) / 1.4f);
                    float a2 = Mathf.Clamp01((w2 + 1.0f - d2) / 1.3f) * (1f - 0.35f * t2);
                    float alpha = Mathf.Max(a1, a2) * 0.88f;

                    pixels[y * width + x] = new Color(0.055f, 0.115f, 0.245f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            string path = GeneratedFolder + "/Signature.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }

        private static float MinPolylineDist(Vector2 p, Vector2[] pts, out float normalizedT)
        {
            float best = float.MaxValue;
            normalizedT = 0f;
            int segs = pts.Length - 1;
            for (var i = 0; i < segs; i++)
            {
                Vector2 ab = pts[i + 1] - pts[i];
                float lenSq = ab.sqrMagnitude;
                float t = lenSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - pts[i], ab) / lenSq) : 0f;
                float d = Vector2.Distance(p, pts[i] + ab * t);
                if (d < best)
                {
                    best = d;
                    normalizedT = (i + t) / segs;
                }
            }
            return best;
        }

        private static UiSkin LoadSkin()
        {
            UiSkin skin = new UiSkin();
            skin.Sans = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/UI/Fonts/Barlow-Regular.ttf");
            skin.SansBold = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/UI/Fonts/Barlow-SemiBold.ttf");
            skin.Courier = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/UI/Fonts/CourierPrime-Regular.ttf");
            skin.CourierBold = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/UI/Fonts/CourierPrime-Bold.ttf");
            skin.Mono = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "/IBMPlexMono-Regular.ttf");
            skin.MonoBold = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "/IBMPlexMono-SemiBold.ttf");
            skin.MonoHeavy = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "/IBMPlexMono-Bold.ttf");
            skin.Typewriter = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "/SpecialElite-Regular.ttf");
            skin.PanelSmall = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Panel_Small.asset");
            skin.PanelOutline = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Panel_Outline.asset");
            skin.Circle = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Circle_Filled.asset");
            skin.Seal = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/SealWatermark.png");
            skin.Signature = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/Signature.png");
            skin.PaperTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(PaperTexturePath);
            skin.XpWallpaper = AssetDatabase.LoadAssetAtPath<Texture2D>(GeneratedFolder + "/XpWallpaper.png");
            skin.XpIconSipd = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/XpIcon_Sipd.png");
            skin.XpIconFolder = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/XpIcon_Folder.png");
            skin.XpIconTrash = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/XpIcon_Trash.png");
            skin.XpStartLogo = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/XpStart_Logo.png");
            skin.GovSeal = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovSeal_Garuda.png");
            skin.GovStampCircle = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovStamp_Circle.png");
            skin.GovLogoSipd = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovLogo_Sipd.png");
            skin.IdFlag = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/IdFlag.png");
            skin.GovIconKpi = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/GovIcon_Kpi.png");
            return skin;
        }
    }
}
