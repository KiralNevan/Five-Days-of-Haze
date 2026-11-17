using System;
using System.IO;
using FiveDaysOfHaze.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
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
        private const string PaperTexturePath = "Assets/_Project/Art/ThirdParty/AmbientCG/Paper001/Paper001_2K-JPG_Color.jpg";

        private static readonly Color Paper = new Color(0.974f, 0.962f, 0.928f, 1f);
        private static readonly Color PaperDeep = new Color(0.898f, 0.867f, 0.792f, 1f);
        private static readonly Color Ink = new Color(0.085f, 0.090f, 0.105f, 1f);
        private static readonly Color InkSoft = new Color(0.255f, 0.255f, 0.255f, 1f);
        private static readonly Color Muted = new Color(0.430f, 0.430f, 0.430f, 1f);
        private static readonly Color Navy = new Color(0.045f, 0.125f, 0.225f, 1f);
        private static readonly Color NavyLight = new Color(0.115f, 0.250f, 0.410f, 1f);
        private static readonly Color Gold = new Color(0.780f, 0.620f, 0.300f, 1f);
        private static readonly Color GoldDim = new Color(0.780f, 0.620f, 0.300f, 0.35f);
        private static readonly Color StampBlue = new Color(0.095f, 0.290f, 0.545f, 0.95f);
        private static readonly Color StampRed = new Color(0.620f, 0.120f, 0.120f, 1f);
        private static readonly Color Card = new Color(0.055f, 0.082f, 0.110f, 0.95f);
        private static readonly Color CardLine = new Color(0.780f, 0.620f, 0.300f, 0.22f);
        private static readonly Color AppBg = new Color(0.895f, 0.898f, 0.884f, 1f);
        private static readonly Color AppPanel = new Color(0.982f, 0.982f, 0.972f, 1f);
        private static readonly Color AppHead = new Color(0.105f, 0.205f, 0.330f, 1f);
        private static readonly Color AppRowA = new Color(0.992f, 0.992f, 0.985f, 1f);
        private static readonly Color AppRowB = new Color(0.950f, 0.953f, 0.942f, 1f);
        private static readonly Color AppGrid = new Color(0.700f, 0.712f, 0.700f, 0.55f);
        private static readonly Color AppText = new Color(0.105f, 0.135f, 0.165f, 1f);
        private static readonly Color AppTextDim = new Color(0.400f, 0.420f, 0.430f, 1f);
        private static readonly Color AppAccent = new Color(0.145f, 0.360f, 0.570f, 1f);
        private static readonly Color AppAccentSoft = new Color(0.855f, 0.895f, 0.925f, 1f);
        private static readonly Color AppGreen = new Color(0.115f, 0.420f, 0.225f, 1f);
        private static readonly Color AppRed = new Color(0.620f, 0.170f, 0.155f, 1f);
        private static readonly Color AppWarn = new Color(0.520f, 0.350f, 0.045f, 1f);
        private static readonly Color AppWarnBg = new Color(0.985f, 0.945f, 0.850f, 1f);
        private static readonly Color Amber = new Color(1.000f, 0.680f, 0.300f, 1f);

        private static readonly Color FormPaper = new Color(0.968f, 0.956f, 0.922f, 0.95f);
        private static readonly Color FormInk = new Color(0.118f, 0.118f, 0.110f, 1f);
        private static readonly Color FormMuted = new Color(0.455f, 0.450f, 0.420f, 1f);
        private static readonly Color FormRule = new Color(0.240f, 0.255f, 0.290f, 0.55f);
        private static readonly Color FormTrack = new Color(0.800f, 0.780f, 0.720f, 1f);
        private static readonly Color FormWarn = new Color(0.720f, 0.500f, 0.090f, 1f);
        private static readonly Color FormAlert = new Color(0.640f, 0.160f, 0.140f, 1f);
        private static readonly Color FormMargin = new Color(0.620f, 0.150f, 0.140f, 0.55f);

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
            public Sprite PanelRounded;
            public Sprite PanelSmall;
            public Sprite PanelOutline;
            public Sprite FormPanel;
            public Sprite FormKey;
            public Sprite Circle;
            public Sprite Diamond;
            public Sprite Seal;
            public Sprite Signature;
            public Sprite Silhouette;
            public Texture2D PaperTexture;
            public Texture2D Scanlines;
            public Texture2D Vignette;
            public Texture2D Glow;
            public Texture2D Ruled;
        }

        [MenuItem("Tools/Five Days of Haze/Apply Bureaucracy UI 2.0")]
        public static void ApplyRevamp()
        {
            Scene scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "Office")
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            EnsureGeneratedAssets();
            UiSkin skin = LoadSkin();

            RevampDocumentCanvas(skin);
            RevampPhoneCanvas(skin);
            RevampMonitorCanvas(skin);
            RevampWorldMonitor(skin);
            RevampHudCanvas(skin);
            RecolorMonitorScreenMaterial();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log("[BureaucracyUI] UI 2.0 applied: paper dossier, memo pad, light office app, and paper-form HUD.");
        }

        private static void RevampDocumentCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("Document_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Courier);

            SetImage(canvas, "Document_Dim", new Color(0.050f, 0.048f, 0.042f, 0.74f));
            SetImage(canvas, "Paper_Shadow", new Color(0.015f, 0.012f, 0.008f, 0.42f));
            SetImage(canvas, "Document_Paper", Paper);

            Transform paper = FindDeep(canvas.transform, "Document_Paper");
            if (paper != null)
            {
                RemoveChild(paper, "Doc_SealWatermark");
                RemoveChild(paper, "Doc_Signature");
                AddPaperGrain(paper, skin, 0.16f, new Rect(0f, 0f, 1f, 1f));
                AddPaperEdges(paper);
                AddSignBox(paper, skin);
            }

            SetText(canvas, "Letterhead_Title", "PEMERINTAH PROVINSI KALIMANTAN TENGAH\nBADAN PENANGGULANGAN BENCANA DAERAH", Navy);
            SetText(canvas, "Letterhead_Meta", "Jln. RTA Milono Km. 4,5 Palangka Raya 73111 | Posko Tanggap Darurat BTT", Muted);
            SetImage(canvas, "Letterhead_Band", Paper);
            AddLetterheadRule(canvas);

            StyleText(canvas, "Letterhead_Title", skin.SansBold, 20, Navy, TextAnchor.MiddleLeft, 1.05f, true, 14, 20);
            StyleText(canvas, "Letterhead_Meta", skin.Mono, 10, Muted, TextAnchor.MiddleRight, 1f, true, 8, 10);

            SetText(canvas, "Doc_Meta1", "Nomor : 047/BPBD-BTT/VII/2025", InkSoft);
            SetText(canvas, "Doc_Meta2", "Lamp. : 1 (satu) Berkas Rencana Anggaran Biaya (RAB)", InkSoft);
            SetTextRect(canvas, "Doc_Meta2", new Vector2(470f, -72f), new Vector2(420f, 24f));
            StyleText(canvas, "Doc_Meta1", skin.Mono, 13, InkSoft, TextAnchor.MiddleLeft, 1f, true, 10, 13);
            StyleText(canvas, "Doc_Meta2", skin.Mono, 11, InkSoft, TextAnchor.MiddleRight, 1f, true, 8, 11);

            SetText(canvas, "Doc_Title", "SURAT PERMOHONAN PENCAIRAN DANA BTT", Ink);
            StyleText(canvas, "Doc_Title", skin.SansBold, 28, Ink, TextAnchor.MiddleCenter, 1f, true, 18, 28);

            SetImage(canvas, "Doc_Divider", new Color(0.045f, 0.125f, 0.225f, 0.55f));
            AddDocumentRule(canvas, "Doc_Divider_Thin", 30f, -157f, 860f, 1f, new Color(0.780f, 0.620f, 0.300f, 0.45f));

            SetTextColor(canvas, "Doc_Body", Ink);
            StyleText(canvas, "Doc_Body", skin.Courier, 18, Ink, TextAnchor.UpperLeft, 1.18f, true, 12, 18);
            SetTextWrap(canvas, "Doc_Body", true);

            SetText(canvas, "Doc_Sign1", "Palangka Raya, 14 Juli 2025\nMengetahui / Mengajukan,", InkSoft);
            SetText(canvas, "Doc_Sign2", "Pejabat Pembuat Komitmen (PPK)", Ink);
            SetText(canvas, "Doc_SignName", "( H. SUGIANTO, S.T., M.Si. )\nNIP. 19780412 200312 1 002", InkSoft);
            SetTextRect(canvas, "Doc_Sign1", new Vector2(30f, -492f), new Vector2(380f, 40f));
            SetTextRect(canvas, "Doc_Sign2", new Vector2(30f, -536f), new Vector2(380f, 22f));
            SetTextRect(canvas, "Doc_SignLine", new Vector2(30f, -604f), new Vector2(300f, 2f));
            SetTextRect(canvas, "Doc_SignName", new Vector2(30f, -610f), new Vector2(330f, 32f));
            StyleText(canvas, "Doc_Sign1", skin.Courier, 14, InkSoft, TextAnchor.UpperLeft, 1.05f, true, 10, 14);
            StyleText(canvas, "Doc_Sign2", skin.Courier, 14, Ink, TextAnchor.UpperLeft, 1.05f, true, 10, 14);
            StyleText(canvas, "Doc_SignName", skin.Mono, 11, InkSoft, TextAnchor.UpperLeft, 1.05f, true, 8, 11);
            SetImage(canvas, "Doc_SignLine", new Color(0.180f, 0.200f, 0.220f, 0.75f));
            SetTextWrap(canvas, "Doc_SignName", true);

            StyleText(canvas, "Stamp_Text", skin.Typewriter, 25, StampBlue, TextAnchor.MiddleCenter, 1f, true, 14, 25);
            SetImage(canvas, "Stamp_Bg", new Color(0.095f, 0.290f, 0.545f, 0.055f));
            SetImage(canvas, "Stamp_TopLine", StampBlue);
            SetImage(canvas, "Stamp_BottomLine", StampBlue);
            SetImage(canvas, "Stamp_LeftLine", StampBlue);
            SetImage(canvas, "Stamp_RightLine", StampBlue);
            AddStampDetail(canvas, skin);

            SetImage(canvas, "Doc_ButtonSep", new Color(0.780f, 0.620f, 0.300f, 0.30f));
            SetText(canvas, "Btn_Setuju_Label", "[+] STEMPEL: SETUJU", Color.white);
            SetText(canvas, "Btn_Tolak_Label", "[x] STEMPEL: TOLAK", Color.white);
            SetText(canvas, "Btn_Tutup_Label", "KEMBALI KE MEJA (ESC)", new Color(0.96f, 0.97f, 0.98f, 1f));
            StyleText(canvas, "Btn_Setuju_Label", skin.SansBold, 18, Color.white, TextAnchor.MiddleCenter, 1f, true, 12, 18);
            StyleText(canvas, "Btn_Tolak_Label", skin.SansBold, 18, Color.white, TextAnchor.MiddleCenter, 1f, true, 12, 18);
            StyleText(canvas, "Btn_Tutup_Label", skin.SansBold, 12, new Color(0.96f, 0.97f, 0.98f, 1f), TextAnchor.MiddleCenter, 1f, true, 9, 12);
            SetTextWrap(canvas, "Btn_Tutup_Label", false);

            SetImage(canvas, "Btn_Setuju", NavyLight);
            SetPanel(canvas, "Btn_Setuju", NavyLight, skin.PanelSmall, Image.Type.Sliced);
            SetImage(canvas, "Btn_Tolak", new Color(0.470f, 0.075f, 0.075f, 1f));
            SetPanel(canvas, "Btn_Tolak", new Color(0.470f, 0.075f, 0.075f, 1f), skin.PanelSmall, Image.Type.Sliced);
            SetImage(canvas, "Btn_Tutup", new Color(0.185f, 0.205f, 0.225f, 1f));
            SetPanel(canvas, "Btn_Tutup", new Color(0.185f, 0.205f, 0.225f, 1f), skin.PanelSmall, Image.Type.Sliced);
            AddButtonDepth(canvas, "Btn_Setuju", new Color(0.780f, 0.620f, 0.300f, 0.35f));
            AddButtonDepth(canvas, "Btn_Tolak", new Color(0.980f, 0.760f, 0.680f, 0.28f));
            AddButtonDepth(canvas, "Btn_Tutup", new Color(0.900f, 0.930f, 0.960f, 0.14f));

            SetTextColor(canvas, "Btn_Setuju_Consequence", Muted);
            SetTextColor(canvas, "Btn_Tolak_Consequence", Muted);
            StyleText(canvas, "Btn_Setuju_Consequence", skin.Mono, 10, Muted, TextAnchor.MiddleCenter, 1f, true, 8, 10);
            StyleText(canvas, "Btn_Tolak_Consequence", skin.Mono, 10, Muted, TextAnchor.MiddleCenter, 1f, true, 8, 10);

            SetText(canvas, "Doc_Foot", "BERKAS DINAS RESMI  \u2022  GUNAKAN STEMPEL UNTUK MEMBERIKAN DISPOSISI", new Color(0.380f, 0.390f, 0.400f, 1f));
            StyleText(canvas, "Doc_Foot", skin.Mono, 10, new Color(0.380f, 0.390f, 0.400f, 1f), TextAnchor.MiddleLeft, 1f, true, 8, 10);
            AddDocumentRule(canvas, "Doc_FootRule", 30f, -736f, 860f, 1f, new Color(0.780f, 0.620f, 0.300f, 0.20f));
        }

        private static void RevampPhoneCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("Phone_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);

            SetImage(canvas, "Phone_Dim", new Color(0.025f, 0.030f, 0.032f, 0.80f));
            SetImage(canvas, "Phone_Shadow", new Color(0.010f, 0.010f, 0.010f, 0.55f));
            SetImage(canvas, "Phone_Panel", Paper);

            Transform panel = FindDeep(canvas.transform, "Phone_Panel");
            if (panel != null)
            {
                AddMemoPad(panel, skin);
            }

            SetImage(canvas, "Phone_Top", Navy);
            SetImage(canvas, "Phone_Bottom", Navy);
            SetImage(canvas, "Phone_Left", Navy);
            SetImage(canvas, "Phone_Right", Navy);
            SetImage(canvas, "Phone_Speaker", new Color(0.780f, 0.620f, 0.300f, 0.85f));

            SetText(canvas, "Call_Label", "LEMBAR CATATAN TELEPON DINAS", Navy);
            StyleText(canvas, "Call_Label", skin.MonoBold, 12, Navy, TextAnchor.MiddleLeft, 1f, true, 10, 12);
            SetTextColor(canvas, "Call_Time", Amber);
            StyleText(canvas, "Call_Time", skin.MonoBold, 14, Amber, TextAnchor.MiddleRight, 1f, true, 10, 14);

            SetTextColor(canvas, "Call_Name", Ink);
            SetTextRect(canvas, "Call_Name", new Vector2(88f, -70f), new Vector2(646f, 42f));
            StyleText(canvas, "Call_Name", skin.SansBold, 25, Ink, TextAnchor.MiddleLeft, 1f, true, 16, 25);

            SetImage(canvas, "Call_Dot", new Color(0.160f, 0.760f, 0.380f, 1f));
            SetText(canvas, "Call_Sub", "PESAWAT 02  \u2022  SALURAN TERHUBUNG", new Color(0.160f, 0.520f, 0.290f, 1f));
            StyleText(canvas, "Call_Sub", skin.Mono, 12, new Color(0.160f, 0.520f, 0.290f, 1f), TextAnchor.MiddleLeft, 1f, true, 9, 12);

            SetImage(canvas, "Phone_Divider", new Color(0.780f, 0.620f, 0.300f, 0.55f));
            SetImage(canvas, "Quote_Line", new Color(0.115f, 0.300f, 0.520f, 1f));
            SetTextColor(canvas, "Call_Quote", Ink);
            StyleText(canvas, "Call_Quote", skin.Courier, 18, Ink, TextAnchor.UpperLeft, 1.16f, true, 12, 18);
            SetTextWrap(canvas, "Call_Quote", true);
            AddCallerPortrait(canvas, skin);

            StyleChoice(canvas, skin, "Choice_Terima", "1", "1. TERIMA PERMINTAAN", "Terima uang koordinasi  \u2022  Korupsi +8, Kecurigaan +4", new Color(0.160f, 0.620f, 0.350f, 1f));
            StyleChoice(canvas, skin, "Choice_Tolak", "2", "2. TOLAK SESUAI PROSEDUR", "Minta ikuti prosedur lelang  \u2022  Kecurigaan +1", new Color(0.780f, 0.470f, 0.100f, 1f));
            StyleChoice(canvas, skin, "Choice_Laporkan", "3", "3. LAPORKAN KE INSPEKTORAT", "Laporkan indikasi gratifikasi  \u2022  Kecurigaan -2", new Color(0.680f, 0.130f, 0.130f, 1f));

            SetImage(canvas, "Phone_FootDiv", new Color(0.780f, 0.620f, 0.300f, 0.45f));
            SetText(canvas, "Phone_Foot1", "TEKAN TOMBOL 1, 2, ATAU 3", new Color(0.115f, 0.250f, 0.410f, 1f));
            SetText(canvas, "Phone_Foot2", "Setiap keputusan dicatat dalam berita acara harian", Muted);
            SetText(canvas, "Phone_Foot3", "ESC: TUTUP TELEPON", Muted);
            StyleText(canvas, "Phone_Foot1", skin.MonoBold, 11, new Color(0.115f, 0.250f, 0.410f, 1f), TextAnchor.MiddleLeft, 1f, true, 8, 11);
            StyleText(canvas, "Phone_Foot2", skin.Mono, 9, Muted, TextAnchor.MiddleRight, 1f, true, 7, 9);
            StyleText(canvas, "Phone_Foot3", skin.Mono, 9, Muted, TextAnchor.MiddleLeft, 1f, true, 7, 9);
        }

        private static void RevampMonitorCanvas(UiSkin skin)
        {
            GameObject canvas = FindRoot("Monitor_Canvas");
            if (canvas == null)
            {
                return;
            }

            SetAllFonts(canvas, skin.Sans);

            SetImage(canvas, "Monitor_Dim", new Color(0.035f, 0.038f, 0.042f, 0.88f));
            SetImage(canvas, "Monitor_Terminal", AppBg);
            AddWindowFrame(canvas, skin);

            SetImage(canvas, "Terminal_Top", new Color(0.220f, 0.245f, 0.270f, 0.55f));
            SetImage(canvas, "Terminal_Bottom", new Color(0.220f, 0.245f, 0.270f, 0.55f));
            SetImage(canvas, "Terminal_Left", new Color(0.220f, 0.245f, 0.270f, 0.55f));
            SetImage(canvas, "Terminal_Right", new Color(0.220f, 0.245f, 0.270f, 0.55f));
            SetImage(canvas, "Terminal_Header", AppHead);
            SetText(canvas, "Terminal_Title", "SISTEM INFORMASI PEMERINTAH DAERAH (SIPD) \u2014 MODUL BTT KARHUTLA", Color.white);
            StyleText(canvas, "Terminal_Title", skin.SansBold, 16, Color.white, TextAnchor.MiddleLeft, 1f, true, 11, 16);
            SetImage(canvas, "Online_Dot", new Color(0.480f, 0.850f, 0.520f, 1f));
            SetText(canvas, "Online_Label", "SINKRON OTOMATIS", new Color(0.800f, 0.900f, 0.830f, 1f));
            StyleText(canvas, "Online_Label", skin.Sans, 11, new Color(0.800f, 0.900f, 0.830f, 1f), TextAnchor.MiddleLeft, 1f, true, 8, 11);
            AddHeaderRule(canvas);

            SetPanel(canvas, "Tab_ALOKASI", AppPanel, skin.PanelSmall, Image.Type.Sliced);
            SetPanel(canvas, "Tab_HOTSPOT", new Color(0.835f, 0.845f, 0.830f, 1f), skin.PanelSmall, Image.Type.Sliced);
            SetPanel(canvas, "Tab_REALISASI", new Color(0.835f, 0.845f, 0.830f, 1f), skin.PanelSmall, Image.Type.Sliced);
            SetPanel(canvas, "Tab_PENGAJUAN", new Color(0.835f, 0.845f, 0.830f, 1f), skin.PanelSmall, Image.Type.Sliced);

            StyleText(canvas, "Tab_Label_ALOKASI", skin.SansBold, 13, AppAccent, TextAnchor.MiddleCenter, 1f, true, 10, 13);
            StyleText(canvas, "Tab_Label_HOTSPOT", skin.SansBold, 13, AppTextDim, TextAnchor.MiddleCenter, 1f, true, 10, 13);
            StyleText(canvas, "Tab_Label_REALISASI", skin.SansBold, 13, AppTextDim, TextAnchor.MiddleCenter, 1f, true, 10, 13);
            StyleText(canvas, "Tab_Label_PENGAJUAN", skin.SansBold, 13, AppTextDim, TextAnchor.MiddleCenter, 1f, true, 10, 13);
            AddTabBars(canvas);
            SetImage(canvas, "Tab_Line", AppGrid);

            SetText(canvas, "Content_Title", "RENCANA ALOKASI BELANJA TIDAK TERDUGA (BTT)", AppText);
            SetText(canvas, "Content_Sub", "Provinsi Kalimantan Tengah  \u2022  Pagu Induk: Rp 10.000.000.000  \u2022  Tahap 1: Rp 310.000.000", AppTextDim);
            StyleText(canvas, "Content_Title", skin.SansBold, 19, AppText, TextAnchor.MiddleLeft, 1f, true, 12, 19);
            StyleText(canvas, "Content_Sub", skin.Sans, 11, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 11);

            SetImage(canvas, "Table_Panel", AppPanel);
            SetImage(canvas, "Table_Head", AppAccentSoft);
            SetText(canvas, "H_KODE", "KODE REK.", AppText);
            SetText(canvas, "H_PROGRAM", "URAIAN PROGRAM / KEGIATAN", AppText);
            SetText(canvas, "H_PAGU", "PAGU ANGGARAN", AppText);
            SetText(canvas, "H_STATUS", "STATUS", AppText);
            StyleText(canvas, "H_KODE", skin.SansBold, 11, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 11);
            StyleText(canvas, "H_PROGRAM", skin.SansBold, 11, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 11);
            StyleText(canvas, "H_PAGU", skin.SansBold, 11, AppText, TextAnchor.MiddleRight, 1f, true, 8, 11);
            StyleText(canvas, "H_STATUS", skin.SansBold, 11, AppText, TextAnchor.MiddleCenter, 1f, true, 8, 11);

            SetImage(canvas, "Table_Row_0", AppRowA);
            SetImage(canvas, "Table_Row_1", AppRowB);
            SetImage(canvas, "Table_Row_2", AppRowA);
            SetImage(canvas, "Table_Row_3", AppRowB);
            SetImage(canvas, "Table_Row_Line_0", AppGrid);
            SetImage(canvas, "Table_Row_Line_1", AppGrid);
            SetImage(canvas, "Table_Row_Line_2", AppGrid);
            SetImage(canvas, "Table_Row_Line_3", AppGrid);

            SetText(canvas, "R_0_KODE", "5.1.02.01", AppText);
            SetText(canvas, "R_0_PROG", "Bantuan Logistik Korban Kabut Asap", AppText);
            SetText(canvas, "R_0_PAGU", "Rp 120.000.000", AppText);
            SetText(canvas, "R_0_STATUS", "DISETUJUI", AppGreen);
            SetText(canvas, "R_1_KODE", "5.1.02.02", AppText);
            SetText(canvas, "R_1_PROG", "Pengadaan APD & Masker Medis N95", AppText);
            SetText(canvas, "R_1_PAGU", "Rp 85.000.000", AppText);
            SetText(canvas, "R_1_STATUS", "DISETUJUI", AppGreen);
            SetText(canvas, "R_2_KODE", "5.1.02.03", AppText);
            SetText(canvas, "R_2_PROG", "Perbaikan Sarpras Posko Damkar Distrik", AppText);
            SetText(canvas, "R_2_PAGU", "Rp 60.000.000", AppText);
            SetText(canvas, "R_2_STATUS", "VERIFIKASI", AppWarn);
            SetText(canvas, "R_3_KODE", "5.1.02.99", AppTextDim);
            SetText(canvas, "R_3_PROG", "Operasional Sekretariat Satgas Darurat", AppTextDim);
            SetText(canvas, "R_3_PAGU", "Rp 45.000.000", AppTextDim);
            SetText(canvas, "R_3_STATUS", "TERKUNCI", AppTextDim);
            StyleTableText(canvas, skin);

            SetImage(canvas, "Log_Separator", AppGrid);
            SetText(canvas, "Log_Title", "CATATAN AUDIT SISTEM", AppText);
            SetText(canvas, "Log_1", "09:00 WIB \u2014 Sesi bendahara dibuka oleh BPKAD", AppTextDim);
            SetText(canvas, "Log_2", "09:04 WIB \u2014 Sinkronisasi pagu BTT selesai diverifikasi", AppTextDim);
            SetText(canvas, "Log_3", "09:12 WIB \u2014 Dokumen masuk No. 047/BPBD-BTT/VII/2025", AppTextDim);
            SetText(canvas, "Log_Foot", "SELURUH TRANSAKSI DIAWASI OLEH INSPEKTORAT DAERAH", AppTextDim);
            StyleText(canvas, "Log_Title", skin.SansBold, 11, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 11);
            StyleText(canvas, "Log_1", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Log_2", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Log_3", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Log_Foot", skin.Sans, 9, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 7, 9);

            SetImage(canvas, "Summary_Panel", AppPanel);
            SetImage(canvas, "Summary_Line", AppGrid);
            SetText(canvas, "Summary_Title", "REKAPITULASI PAGU BTT", AppText);
            SetText(canvas, "Summary_TotalLabel", "TOTAL PAGU TAHAP 1", AppTextDim);
            SetText(canvas, "Summary_Total", "Rp 310.000.000", AppText);
            SetText(canvas, "Summary_AbsLabel", "SERAPAN", AppTextDim);
            SetText(canvas, "Summary_Abs", "0%", AppWarn);
            SetImage(canvas, "Summary_Track", new Color(0.855f, 0.860f, 0.845f, 1f));
            SetImage(canvas, "Summary_Fill", AppAccent);
            SetText(canvas, "Summary_SisaLabel", "SISA ANGGARAN", AppTextDim);
            SetText(canvas, "Summary_Sisa", "Rp 310.000.000", AppText);
            SetImage(canvas, "Summary_WarnBg", AppWarnBg);
            SetImage(canvas, "Summary_WarnAccent", AppWarn);
            SetText(canvas, "Summary_Warn1", "PERHATIAN PEJABAT", AppWarn);
            SetText(canvas, "Summary_Warn2", "Alokasikan dana prioritas sebelum pukul 12:00 WIB.", new Color(0.400f, 0.320f, 0.180f, 1f));
            SetText(canvas, "Summary_Foot", "VERIFIKASI: BPKAD PROVINSI KALTENG", AppTextDim);
            StyleText(canvas, "Summary_Title", skin.SansBold, 13, AppText, TextAnchor.MiddleLeft, 1f, true, 9, 13);
            StyleText(canvas, "Summary_TotalLabel", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Summary_Total", skin.SansBold, 20, AppText, TextAnchor.MiddleLeft, 1f, true, 13, 20);
            StyleText(canvas, "Summary_AbsLabel", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Summary_Abs", skin.SansBold, 16, AppWarn, TextAnchor.MiddleRight, 1f, true, 10, 16);
            StyleText(canvas, "Summary_SisaLabel", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Summary_Sisa", skin.SansBold, 15, AppText, TextAnchor.MiddleRight, 1f, true, 10, 15);
            StyleText(canvas, "Summary_Warn1", skin.SansBold, 10, AppWarn, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, "Summary_Warn2", skin.Sans, 9, new Color(0.400f, 0.320f, 0.180f, 1f), TextAnchor.UpperLeft, 1.1f, true, 8, 9);
            StyleText(canvas, "Summary_Foot", skin.Sans, 9, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 7, 9);

            SetImage(canvas, "Terminal_BottomBar", new Color(0.845f, 0.850f, 0.835f, 1f));
            SetText(canvas, "Terminal_BottomText", "SIPD ONLINE  \u2022  [F1-F4] GANTI MODUL  \u2022  [ESC] KEMBALI KE MEJA KERJA", AppTextDim);
            StyleText(canvas, "Terminal_BottomText", skin.Sans, 10, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            SetText(canvas, "Terminal_Cursor", "", Color.clear);

            Transform bottom = FindDeep(canvas.transform, "Terminal_BottomBar");
            if (bottom != null)
            {
                RemoveChild(bottom, "Cursor_Block");
            }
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
                StyleFormSlip(canvas, panels[i], skin);
            }

            HideChild(canvas, "Calendar_Icon");
            HideChild(canvas, "Clock_Icon");
            HideChild(canvas, "Objective_Diamond");
            HideChild(canvas, "Budget_Icon");
            HideChild(canvas, "Mouse_Icon");

            AddMarginRule(canvas, "Objective_Panel", FormMargin);
            AddMarginRule(canvas, "Corruption_Panel", FormWarn);
            AddMarginRule(canvas, "Suspicion_Panel", FormAlert);
            AddMarginRule(canvas, "Interact_Prompt", FormMargin);

            SetTextRect(canvas, "Date_Label", new Vector2(20f, 0f), new Vector2(226f, 30f));
            SetTextRect(canvas, "Date_Divider", new Vector2(254f, 0f), new Vector2(1f, 26f));
            SetTextRect(canvas, "Time_Label", new Vector2(272f, 0f), new Vector2(94f, 30f));
            SetFlat(canvas, "Date_Divider", FormRule);
            StyleText(canvas, "Date_Label", skin.CourierBold, 18, FormInk, TextAnchor.MiddleLeft, 1f, true, 12, 18);
            StyleText(canvas, "Time_Label", skin.MonoHeavy, 19, FormInk, TextAnchor.MiddleLeft, 1f, true, 12, 19);

            SetText(canvas, "Objective_Title", "AGENDA KERJA HARI INI", FormMuted);
            StyleText(canvas, "Objective_Title", skin.MonoBold, 10, FormMuted, TextAnchor.MiddleLeft, 1f, true, 7, 10);

            SetTextRect(canvas, "Objective_Text", new Vector2(34f, -30f), new Vector2(368f, 46f));
            SetTextWrap(canvas, "Objective_Text", true);
            StyleText(canvas, "Objective_Text", skin.CourierBold, 17, FormInk, TextAnchor.UpperLeft, 1.1f, true, 11, 17);

            SetTextRect(canvas, "Objective_Day", new Vector2(34f, 13f), new Vector2(330f, 14f));
            StyleText(canvas, "Objective_Day", skin.MonoBold, 9, FormMuted, TextAnchor.MiddleLeft, 1f, true, 7, 9);

            SetTextColor(canvas, "Corruption_Title", FormMuted);
            SetFlat(canvas, "Corruption_Track", FormTrack);
            SetFlat(canvas, "Corruption_Fill", FormWarn);
            AddMeterTicks(canvas, "Corruption_Panel", "Corruption_Track", 3);
            StyleText(canvas, "Corruption_Title", skin.MonoBold, 10, FormMuted, TextAnchor.MiddleLeft, 1f, true, 7, 10);
            StyleText(canvas, "Corruption_Value", skin.MonoHeavy, 19, FormInk, TextAnchor.MiddleRight, 1f, true, 11, 19);

            SetTextColor(canvas, "Suspicion_Title", FormMuted);
            SetFlat(canvas, "Suspicion_Track", FormTrack);
            SetFlat(canvas, "Suspicion_Fill", FormAlert);
            SetFlat(canvas, "Suspicion_Threshold", FormAlert);
            AddMeterTicks(canvas, "Suspicion_Panel", "Suspicion_Track", 3);
            StyleText(canvas, "Suspicion_Title", skin.MonoBold, 10, FormMuted, TextAnchor.MiddleLeft, 1f, true, 7, 10);
            StyleText(canvas, "Suspicion_Value", skin.MonoHeavy, 19, FormInk, TextAnchor.MiddleRight, 1f, true, 11, 19);
            StyleText(canvas, "Suspicion_Threshold_Label", skin.MonoBold, 8, FormAlert, TextAnchor.MiddleCenter, 1f, false);
            StyleText(canvas, "Suspicion_Foot", skin.MonoBold, 9, FormMuted, TextAnchor.MiddleLeft, 1f, true, 6, 9);

            SetTextRect(canvas, "Budget_Value", new Vector2(18f, 34f), new Vector2(288f, 26f));
            SetTextRect(canvas, "Budget_Label", new Vector2(18f, 15f), new Vector2(288f, 15f));
            SetTextColor(canvas, "Budget_Value", FormInk);
            SetTextColor(canvas, "Budget_Label", FormMuted);
            StyleText(canvas, "Budget_Label", skin.MonoBold, 9, FormMuted, TextAnchor.MiddleLeft, 1f, true, 6, 9);
            StyleText(canvas, "Budget_Value", skin.MonoHeavy, 20, FormInk, TextAnchor.MiddleLeft, 1f, true, 11, 20);

            SetTextRect(canvas, "Interact_Text", new Vector2(18f, 44f), new Vector2(112f, 22f));
            SetTextRect(canvas, "Tab_Key", new Vector2(140f, 38f), new Vector2(52f, 28f));
            SetTextRect(canvas, "Menu_Text", new Vector2(202f, 44f), new Vector2(84f, 22f));
            SetTextRect(canvas, "Move_Hint", new Vector2(18f, 14f), new Vector2(284f, 14f));
            StyleText(canvas, "Interact_Text", skin.MonoHeavy, 11, FormInk, TextAnchor.MiddleLeft, 1f, true, 8, 11);
            StyleText(canvas, "Menu_Text", skin.MonoHeavy, 11, FormInk, TextAnchor.MiddleLeft, 1f, true, 8, 11);
            StyleText(canvas, "Move_Hint", skin.MonoBold, 9, FormMuted, TextAnchor.MiddleLeft, 1f, true, 6, 9);
            StyleKeycap(canvas, skin);

            StyleText(canvas, "Prompt_Text", skin.MonoHeavy, 14, FormInk, TextAnchor.MiddleCenter, 1f, true, 9, 14);

            RebuildCrosshair(canvas);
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

            SetImage(canvas, "Background", AppBg);
            SetImage(canvas, "Header", AppHead);
            AddBottomRule(canvas, "Header", "Header_Rule", new Color(0.400f, 0.560f, 0.720f, 0.55f), 2f);
            SetTextColor(canvas, "Header_Title", Color.white);
            SetTextColor(canvas, "Header_Close", new Color(0.900f, 0.930f, 0.960f, 1f));
            SetTextColor(canvas, "Header_Sub", new Color(0.780f, 0.850f, 0.900f, 1f));
            StyleText(canvas, "Header_Title", skin.SansBold, 15, Color.white, TextAnchor.MiddleLeft, 1f, true, 10, 15);
            StyleText(canvas, "Header_Close", skin.SansBold, 15, new Color(0.900f, 0.930f, 0.960f, 1f), TextAnchor.MiddleCenter, 1f, true, 10, 15);
            StyleText(canvas, "Header_Sub", skin.Sans, 8, new Color(0.780f, 0.850f, 0.900f, 1f), TextAnchor.MiddleLeft, 1f, true, 6, 8);

            SetImage(canvas, "Subheader", AppPanel);
            SetTextColor(canvas, "Pagu_Label", AppTextDim);
            SetTextColor(canvas, "Pagu_Value", AppText);
            StyleText(canvas, "Pagu_Label", skin.Sans, 9, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 7, 9);
            StyleText(canvas, "Pagu_Value", skin.SansBold, 20, AppText, TextAnchor.MiddleLeft, 1f, true, 13, 20);

            SetPanel(canvas, "Status_Pill", new Color(0.850f, 0.930f, 0.865f, 1f), skin.PanelSmall, Image.Type.Sliced);
            SetTextColor(canvas, "Status_Text", AppGreen);
            StyleText(canvas, "Status_Text", skin.SansBold, 9, AppGreen, TextAnchor.MiddleCenter, 1f, true, 7, 9);

            SetImage(canvas, "Divider", AppGrid);
            SetTextColor(canvas, "Section_Label", AppText);
            StyleText(canvas, "Section_Label", skin.SansBold, 9, AppText, TextAnchor.MiddleLeft, 1f, true, 7, 9);

            for (var i = 0; i < 4; i++)
            {
                SetTextColor(canvas, "Row_Title_" + i, AppText);
                SetTextColor(canvas, "Row_Sub_" + i, AppTextDim);
                SetTextColor(canvas, "Row_Amount_" + i, AppText);
                StyleText(canvas, "Row_Title_" + i, skin.Sans, 11, AppText, TextAnchor.MiddleLeft, 1f, true, 8, 11);
                StyleText(canvas, "Row_Sub_" + i, skin.Sans, 8, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 6, 8);
                StyleText(canvas, "Row_Amount_" + i, skin.SansBold, 10, AppText, TextAnchor.MiddleRight, 1f, true, 7, 10);
                SetImage(canvas, "Row_Line_" + i, AppGrid);
            }

            SetImage(canvas, "Row_Icon_0", AppRed);
            SetImage(canvas, "Row_Icon_1", new Color(0.780f, 0.470f, 0.100f, 1f));
            SetImage(canvas, "Row_Icon_2", AppGreen);
            SetImage(canvas, "Row_Icon_3", AppAccent);

            SetPanel(canvas, "Map_Panel", AppPanel, skin.PanelSmall, Image.Type.Sliced);
            SetTextColor(canvas, "Map_Title", AppText);
            StyleText(canvas, "Map_Title", skin.SansBold, 9, AppText, TextAnchor.MiddleLeft, 1f, true, 7, 9);
            SetImage(canvas, "Map_Land", new Color(0.880f, 0.910f, 0.855f, 1f));
            SetImage(canvas, "Map_Land_2", new Color(0.820f, 0.865f, 0.790f, 1f));
            SetImage(canvas, "Map_Land_3", new Color(0.850f, 0.890f, 0.820f, 1f));
            SetImage(canvas, "Hotspot_Glow_0", new Color(0.950f, 0.280f, 0.250f, 0.20f));
            SetImage(canvas, "Hotspot_0", AppRed);
            SetImage(canvas, "Hotspot_1", AppRed);
            SetImage(canvas, "Hotspot_2", AppRed);
            SetImage(canvas, "Hotspot_3", AppRed);
            SetImage(canvas, "Hotspot_4", AppRed);
            SetTextColor(canvas, "Map_Label", AppTextDim);
            SetTextColor(canvas, "Legend_Text", AppTextDim);
            StyleText(canvas, "Map_Label", skin.Sans, 8, AppTextDim, TextAnchor.MiddleCenter, 1f, true, 6, 8);
            StyleText(canvas, "Legend_Text", skin.Sans, 8, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 6, 8);
            SetImage(canvas, "Legend_Dot", AppRed);

            SetImage(canvas, "Footer_Line", AppGrid);
            SetTextColor(canvas, "Footer_Text", AppTextDim);
            StyleText(canvas, "Footer_Text", skin.Sans, 8, AppTextDim, TextAnchor.MiddleLeft, 1f, true, 6, 8);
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
                screen.SetColor("_BaseColor", new Color(0.860f, 0.865f, 0.850f, 1f));
            }

            if (screen.HasProperty("_EmissionColor"))
            {
                screen.SetColor("_EmissionColor", new Color(0.020f, 0.025f, 0.030f, 1f));
                screen.DisableKeyword("_EMISSION");
            }

            EditorUtility.SetDirty(screen);
        }

        private static void AddBottomRule(GameObject canvas, string parentName, string ruleName, Color color, float height)
        {
            Transform parent = FindDeep(canvas.transform, parentName);
            if (parent == null)
            {
                return;
            }

            RemoveChild(parent, ruleName);
            AddImage(parent, ruleName, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, height), color);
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

        private static void AddSignBox(Transform paper, UiSkin skin)
        {
            RemoveChild(paper, "Sign_Box_Fill");
            RemoveChild(paper, "Sign_Box");

            GameObject fill = AddImage(paper, "Sign_Box_Fill", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -560f), new Vector2(366f, 88f), new Color(0.940f, 0.910f, 0.845f, 0.28f), skin.PanelSmall, Image.Type.Sliced);
            fill.transform.SetSiblingIndex(5);

            if (skin.PanelOutline == null)
            {
                return;
            }

            GameObject box = AddImage(paper, "Sign_Box", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -560f), new Vector2(366f, 88f), new Color(0.420f, 0.380f, 0.300f, 0.32f), skin.PanelOutline, Image.Type.Sliced);
            box.transform.SetSiblingIndex(6);
        }

        private static void AddPaperEdges(Transform paper)
        {
            RemoveChild(paper, "Paper_Edge_Left");
            RemoveChild(paper, "Paper_Edge_Right");
            RemoveChild(paper, "Paper_Edge_Bottom");

            AddImage(paper, "Paper_Edge_Left", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(14f, 0f), new Color(0f, 0f, 0f, 0.07f)).transform.SetSiblingIndex(2);
            AddImage(paper, "Paper_Edge_Right", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(14f, 0f), new Color(0f, 0f, 0f, 0.07f)).transform.SetSiblingIndex(3);
            AddImage(paper, "Paper_Edge_Bottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 12f), new Color(0f, 0f, 0f, 0.08f)).transform.SetSiblingIndex(4);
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

            AddImage(band, "Letterhead_GoldRule", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 2f), Navy);
            AddImage(band, "Letterhead_InnerRule", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 5f), new Vector2(0f, 1f), Gold);
            AddImage(band, "Letterhead_Accent", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(3f, 36f), Gold);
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
            AddImage(stamp, "Stamp_InnerTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -7f), new Vector2(-14f, 1f), new Color(0.095f, 0.290f, 0.545f, 0.55f));
            AddImage(stamp, "Stamp_InnerBottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 7f), new Vector2(-14f, 1f), new Color(0.095f, 0.290f, 0.545f, 0.55f));
            AddImage(stamp, "Stamp_InnerLeft", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(7f, 0f), new Vector2(1f, -14f), new Color(0.095f, 0.290f, 0.545f, 0.55f));
            AddImage(stamp, "Stamp_InnerRight", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-7f, 0f), new Vector2(1f, -14f), new Color(0.095f, 0.290f, 0.545f, 0.55f));
            RemoveChild(stamp, "Stamp_Grime");
            if (skin.PaperTexture != null)
            {
                RawImage grime = AddRawImage(stamp, "Stamp_Grime", skin.PaperTexture, new Color(1f, 1f, 1f, 0.10f), new Rect(0f, 0f, 1f, 1f));
                grime.transform.SetAsLastSibling();
            }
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

            Shadow shadow = img.GetComponent<Shadow>();
            if (shadow == null)
            {
                shadow = img.gameObject.AddComponent<Shadow>();
            }

            shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
            shadow.effectDistance = new Vector2(0f, -3f);
            shadow.useGraphicAlpha = true;

            Outline outline = img.GetComponent<Outline>();
            if (outline == null)
            {
                outline = img.gameObject.AddComponent<Outline>();
            }

            outline.effectColor = outlineColor;
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;
        }

        private static void AddMemoPad(Transform panel, UiSkin skin)
        {
            RemoveChild(panel, "Phone_Ruled");
            RemoveChild(panel, "Phone_PaperGrain");
            RemoveChild(panel, "Phone_MarginLine");
            RemoveChild(panel, "Phone_Clip");
            RemoveChild(panel, "Phone_Clip_Highlight");

            if (skin.Ruled != null)
            {
                RawImage ruled = AddRawImage(panel, "Phone_Ruled", skin.Ruled, new Color(1f, 1f, 1f, 0.32f), new Rect(0f, 0f, 1f, 23f));
                ruled.transform.SetSiblingIndex(0);
            }

            if (skin.PaperTexture != null)
            {
                RawImage grain = AddRawImage(panel, "Phone_PaperGrain", skin.PaperTexture, new Color(1f, 1f, 1f, 0.16f), new Rect(0f, 0f, 1.3f, 1.1f));
                grain.transform.SetSiblingIndex(1);
            }

            AddImage(panel, "Phone_MarginLine", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -148f), new Vector2(2f, 470f), new Color(0.620f, 0.150f, 0.150f, 0.22f)).transform.SetSiblingIndex(2);

            GameObject clip = AddImage(panel, "Phone_Clip", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(92f, 16f), new Color(0.120f, 0.140f, 0.155f, 1f), skin.PanelSmall, Image.Type.Sliced);
            clip.transform.SetAsLastSibling();
            AddImage(clip.transform, "Phone_Clip_Highlight", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -3f), new Vector2(-16f, 3f), new Color(1f, 1f, 1f, 0.16f));
        }

        private static void AddCallerPortrait(GameObject canvas, UiSkin skin)
        {
            Transform panel = FindDeep(canvas.transform, "Phone_Panel");
            if (panel == null || skin.Silhouette == null)
            {
                return;
            }

            RemoveChild(panel, "Caller_Photo_Frame");
            RemoveChild(panel, "Caller_Photo_Ring");
            RemoveChild(panel, "Caller_Photo_Bg");
            RemoveChild(panel, "Caller_Silhouette");

            GameObject frame = AddImage(panel, "Caller_Photo_Frame", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -62f), new Vector2(48f, 48f), Navy, skin.PanelSmall, Image.Type.Sliced);
            frame.transform.SetSiblingIndex(3);
            AddImage(panel, "Caller_Photo_Bg", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(35f, -65f), new Vector2(42f, 42f), new Color(0.900f, 0.870f, 0.790f, 1f), skin.Circle, Image.Type.Simple).transform.SetSiblingIndex(4);
            AddImage(panel, "Caller_Silhouette", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(37f, -67f), new Vector2(38f, 38f), Color.white, skin.Silhouette, Image.Type.Simple).transform.SetSiblingIndex(5);
        }

        private static void StyleChoice(GameObject canvas, UiSkin skin, string row, string number, string main, string sub, Color accent)
        {
            SetText(canvas, row + "_Main", main, Ink);
            SetText(canvas, row + "_Sub", sub, Muted);
            SetText(canvas, row + "_Num", number, Color.white);
            SetPanel(canvas, row, new Color(0.965f, 0.950f, 0.910f, 1f), skin.PanelSmall, Image.Type.Sliced);
            SetImage(canvas, row + "_NumBg", accent, skin.Circle, Image.Type.Simple);
            SetTextColor(canvas, row + "_Num", Color.white);
            SetTextColor(canvas, row + "_Main", Ink);
            SetTextColor(canvas, row + "_Sub", Muted);
            SetTextColor(canvas, row + "_Chevron", accent);

            StyleText(canvas, row + "_Main", skin.SansBold, 17, Ink, TextAnchor.MiddleLeft, 1f, true, 11, 17);
            StyleText(canvas, row + "_Sub", skin.Mono, 10, Muted, TextAnchor.MiddleLeft, 1f, true, 8, 10);
            StyleText(canvas, row + "_Num", skin.MonoBold, 17, Color.white, TextAnchor.MiddleCenter, 1f, true, 11, 17);
            StyleText(canvas, row + "_Chevron", skin.SansBold, 20, accent, TextAnchor.MiddleRight, 1f, true, 12, 20);

            Transform rowTransform = FindDeep(canvas.transform, row);
            if (rowTransform != null)
            {
                RemoveChild(rowTransform, row + "_Tab");
                AddImage(rowTransform, row + "_Tab", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(6f, 0f), accent).transform.SetSiblingIndex(0);

                Image img = rowTransform.GetComponent<Image>();
                if (img != null)
                {
                    Shadow shadow = img.GetComponent<Shadow>();
                    if (shadow == null)
                    {
                        shadow = img.gameObject.AddComponent<Shadow>();
                    }

                    shadow.effectColor = new Color(0f, 0f, 0f, 0.25f);
                    shadow.effectDistance = new Vector2(0f, -2f);
                    shadow.useGraphicAlpha = true;

                    Outline outline = img.GetComponent<Outline>();
                    if (outline == null)
                    {
                        outline = img.gameObject.AddComponent<Outline>();
                    }

                    outline.effectColor = new Color(0.045f, 0.125f, 0.225f, 0.18f);
                    outline.effectDistance = new Vector2(1f, -1f);
                    outline.useGraphicAlpha = true;
                }
            }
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

            RectTransform termRect = terminal.GetComponent<RectTransform>();
            Vector2 position = termRect.anchoredPosition;
            Vector2 size = termRect.sizeDelta;

            GameObject shadow = AddImage(canvas.transform, "Window_Shadow", termRect.anchorMin, termRect.anchorMax, termRect.pivot, position + new Vector2(0f, -10f), size + new Vector2(20f, 20f), new Color(0f, 0f, 0f, 0.42f), skin.PanelRounded, Image.Type.Sliced);
            shadow.transform.SetSiblingIndex(terminal.GetSiblingIndex());

            if (skin.PanelOutline != null)
            {
                GameObject border = AddImage(canvas.transform, "Window_Border", termRect.anchorMin, termRect.anchorMax, termRect.pivot, position, size + new Vector2(2f, 2f), new Color(0.220f, 0.245f, 0.270f, 0.55f), skin.PanelOutline, Image.Type.Sliced);
                border.transform.SetSiblingIndex(terminal.GetSiblingIndex());
            }
        }

        private static void AddHeaderRule(GameObject canvas)
        {
            Transform header = FindDeep(canvas.transform, "Terminal_Header");
            if (header == null)
            {
                return;
            }

            RemoveChild(header, "Terminal_HeaderRule");
            AddImage(header, "Terminal_HeaderRule", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 2f), new Color(0.400f, 0.560f, 0.720f, 0.55f));
        }

        private static void AddTabBars(GameObject canvas)
        {
            string[] tabs = { "Tab_ALOKASI", "Tab_HOTSPOT", "Tab_REALISASI", "Tab_PENGAJUAN" };
            for (var i = 0; i < tabs.Length; i++)
            {
                Transform tab = FindDeep(canvas.transform, tabs[i]);
                if (tab == null)
                {
                    continue;
                }

                RemoveChild(tab, "Active_Bar");
                GameObject bar = AddImage(tab, "Active_Bar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 3f), AppAccent);
                bar.SetActive(i == 0);
            }
        }

        private static void StyleTableText(GameObject canvas, UiSkin skin)
        {
            for (var row = 0; row < 4; row++)
            {
                Color codeColor = row == 3 ? AppTextDim : AppText;
                Color textColor = row == 3 ? AppTextDim : AppText;
                StyleText(canvas, "R_" + row + "_KODE", skin.Sans, 13, codeColor, TextAnchor.MiddleLeft, 1f, true, 9, 13);
                StyleText(canvas, "R_" + row + "_PROG", skin.Sans, 12, textColor, TextAnchor.MiddleLeft, 1f, true, 9, 12);
                StyleText(canvas, "R_" + row + "_PAGU", skin.Sans, 13, textColor, TextAnchor.MiddleRight, 1f, true, 9, 13);
                Color statusColor = row == 2 ? AppWarn : row == 3 ? AppTextDim : AppGreen;
                StyleText(canvas, "R_" + row + "_STATUS", skin.SansBold, 10, statusColor, TextAnchor.MiddleCenter, 1f, true, 8, 10);
            }
        }

        private static void StyleFormSlip(GameObject canvas, string panelName, UiSkin skin)
        {
            Transform panel = FindDeep(canvas.transform, panelName);
            if (panel == null)
            {
                return;
            }

            Image img = panel.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = skin.FormPanel;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 1f;
                img.color = FormPaper;
                EditorUtility.SetDirty(img);
            }

            ClearEffects(panel.gameObject);
            RemoveChild(panel, "Outline");
            RemoveChild(panel, "Top_Accent");
            RemoveChild(panel, "Prompt_Accent");
            AddPaperGrain(panel, skin, 0.10f, new Rect(0f, 0f, 1.6f, 1.2f));
        }

        private static void ClearEffects(GameObject target)
        {
            Shadow shadow = target.GetComponent<Shadow>();
            if (shadow != null)
            {
                UnityEngine.Object.DestroyImmediate(shadow);
            }

            Outline outline = target.GetComponent<Outline>();
            if (outline != null)
            {
                UnityEngine.Object.DestroyImmediate(outline);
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

        private static void AddMarginRule(GameObject canvas, string panelName, Color color)
        {
            Transform panel = FindDeep(canvas.transform, panelName);
            if (panel == null)
            {
                return;
            }

            RemoveChild(panel, "Margin_Rule");
            AddImage(panel, "Margin_Rule", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(3f, -22f), color);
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
                AddImage(panel, name, rect.anchorMin, rect.anchorMax, rect.pivot, rect.anchoredPosition + new Vector2(offset, 0f), new Vector2(1f, rect.sizeDelta.y), new Color(0.160f, 0.160f, 0.150f, 0.45f));
            }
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

        private static void RebuildCrosshair(GameObject canvas)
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

            AddCrosshairBar(crosshair, "Crosshair_H", new Vector2(14f, 1f), new Color(0.980f, 0.980f, 0.960f, 0.85f));
            AddCrosshairBar(crosshair, "Crosshair_V", new Vector2(1f, 14f), new Color(0.980f, 0.980f, 0.960f, 0.85f));
            AddCrosshairBar(crosshair, "Crosshair_Dot", new Vector2(2f, 2f), new Color(0.980f, 0.980f, 0.960f, 1f));
        }

        private static void AddCrosshairBar(Transform parent, string name, Vector2 size, Color color)
        {
            GameObject bar = AddImage(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size, color);
            Shadow shadow = bar.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(1f, -1f);
            shadow.useGraphicAlpha = true;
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
                img.sprite = skin.FormKey;
                img.type = Image.Type.Sliced;
                img.color = new Color(0.900f, 0.884f, 0.842f, 1f);
                EditorUtility.SetDirty(img);
            }

            foreach (Text text in key.GetComponentsInChildren<Text>(true))
            {
                text.font = skin.MonoHeavy;
                text.fontSize = 10;
                text.color = FormInk;
                EditorUtility.SetDirty(text);
            }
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

        private static void SetTextRect(GameObject root, string name, Vector2 position, Vector2 size)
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

        private static void EnsureGeneratedAssets()
        {
            Directory.CreateDirectory(GeneratedFolder);
            EnsureFormSprites();

            WritePng("Scanlines", 8, 8, delegate(int x, int y)
            {
                if (y % 4 == 0)
                {
                    return new Color(0f, 0f, 0f, 0.55f);
                }

                if (y % 4 == 1)
                {
                    return new Color(0f, 0f, 0f, 0.18f);
                }

                return new Color(0f, 0f, 0f, 0f);
            });

            WritePng("Vignette", 256, 256, delegate(int x, int y)
            {
                float nx = ((x + 0.5f) / 256f) * 2f - 1f;
                float ny = ((y + 0.5f) / 256f) * 2f - 1f;
                float d = Mathf.Sqrt(nx * nx + ny * ny) / 1.41421356f;
                float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((d - 0.38f) / 0.62f));
                return new Color(0f, 0f, 0f, a * 0.92f);
            });

            WritePng("PhosphorGlow", 256, 256, delegate(int x, int y)
            {
                float nx = ((x + 0.5f) / 256f) * 2f - 1f;
                float ny = ((y + 0.5f) / 256f) * 2f - 1f;
                float d = Mathf.Clamp01(Mathf.Sqrt(nx * nx + ny * ny));
                float a = Mathf.Pow(1f - d, 2.4f) * 0.55f;
                return new Color(0.250f, 1.000f, 0.380f, a);
            });

            WritePng("RuledPaper", 8, 32, delegate(int x, int y)
            {
                if (y == 31)
                {
                    return new Color(0.180f, 0.330f, 0.520f, 0.55f);
                }

                return new Color(0f, 0f, 0f, 0f);
            });

            WritePng("SealWatermark", 512, 512, delegate(int x, int y)
            {
                float dx = ((x + 0.5f) / 512f) * 2f - 1f;
                float dy = ((y + 0.5f) / 512f) * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = 0f;
                a = Mathf.Max(a, Ring(r, 0.94f, 0.010f));
                a = Mathf.Max(a, Ring(r, 0.88f, 0.006f));
                a = Mathf.Max(a, Ring(r, 0.56f, 0.006f));
                float angle = Mathf.Atan2(dy, dx);
                if (r > 0.88f && r < 0.94f && Mathf.Abs(Mathf.Sin(angle * 24f)) > 0.94f)
                {
                    a = Mathf.Max(a, 0.85f);
                }

                if (PointInStar(dx, dy, 0.40f, 0.16f, 5))
                {
                    a = Mathf.Max(a, 0.88f);
                }

                if (r < 0.055f)
                {
                    a = 1f;
                }

                return new Color(0.080f, 0.160f, 0.280f, a * 0.90f);
            });

            WritePng("Silhouette", 128, 128, delegate(int x, int y)
            {
                float head = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(64f, 46f));
                float sx = (x + 0.5f - 64f) / 42f;
                float sy = (y + 0.5f - 108f) / 34f;
                bool body = sx * sx + sy * sy < 1f;
                bool headIn = head < 23f;
                return new Color(0.150f, 0.135f, 0.120f, (body || headIn) ? 1f : 0f);
            });

            WritePng("Signature", 512, 128, delegate(int x, int y)
            {
                float d1 = PolylineDistance(x, y, SignatureStrokeA);
                float d2 = PolylineDistance(x, y, SignatureStrokeB);
                float a = Mathf.Clamp01((4.2f - Mathf.Min(d1, d2)) / 1.8f);
                return new Color(0.060f, 0.120f, 0.230f, a * 0.85f);
            });

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureGeneratedTexture("Scanlines", TextureWrapMode.Repeat, FilterMode.Point);
            ConfigureGeneratedTexture("Vignette", TextureWrapMode.Clamp, FilterMode.Bilinear);
            ConfigureGeneratedTexture("PhosphorGlow", TextureWrapMode.Clamp, FilterMode.Bilinear);
            ConfigureGeneratedTexture("RuledPaper", TextureWrapMode.Repeat, FilterMode.Bilinear);
            ConfigureGeneratedTexture("SealWatermark", TextureWrapMode.Clamp, FilterMode.Bilinear);
            ConfigureGeneratedTexture("Silhouette", TextureWrapMode.Clamp, FilterMode.Bilinear);
            ConfigureGeneratedTexture("Signature", TextureWrapMode.Clamp, FilterMode.Bilinear);

            AssetDatabase.ImportAsset(FontFolder + "/IBMPlexMono-Regular.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FontFolder + "/IBMPlexMono-SemiBold.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FontFolder + "/IBMPlexMono-Bold.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(FontFolder + "/SpecialElite-Regular.ttf", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset("Assets/_Project/UI/Fonts/CourierPrime-Bold.ttf", ImportAssetOptions.ForceSynchronousImport);
        }

        private static void EnsureFormSprites()
        {
            string sourceFolder = "Assets/_Project/UI/ThirdParty/KenneyUI/PNG/Extra/Default";
            string[] sources = { "input_outline_square", "input_outline_square" };
            string[] targets = { "Form_Panel", "Form_Key" };

            for (var i = 0; i < sources.Length; i++)
            {
                string source = sourceFolder + "/" + sources[i] + ".png";
                string target = OfficeUiFolder + "/" + targets[i] + ".png";
                if (!File.Exists(source))
                {
                    continue;
                }

                if (!File.Exists(target) || new FileInfo(target).Length != new FileInfo(source).Length)
                {
                    File.Copy(source, target, true);
                }
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureFormSprite(OfficeUiFolder + "/Form_Panel.png", new Vector4(6f, 6f, 6f, 6f));
            ConfigureFormSprite(OfficeUiFolder + "/Form_Key.png", new Vector4(6f, 6f, 6f, 6f));
        }

        private static void ConfigureFormSprite(string path, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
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
            skin.PanelRounded = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Panel_Rounded.asset");
            skin.PanelSmall = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Panel_Small.asset");
            skin.PanelOutline = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Panel_Outline.asset");
            skin.FormPanel = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Form_Panel.png");
            skin.FormKey = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Form_Key.png");
            skin.Circle = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Circle_Filled.asset");
            skin.Diamond = AssetDatabase.LoadAssetAtPath<Sprite>(OfficeUiFolder + "/Diamond_Filled.asset");
            skin.Seal = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/SealWatermark.png");
            skin.Signature = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/Signature.png");
            skin.Silhouette = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedFolder + "/Silhouette.png");
            skin.PaperTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(PaperTexturePath);
            skin.Scanlines = AssetDatabase.LoadAssetAtPath<Texture2D>(GeneratedFolder + "/Scanlines.png");
            skin.Vignette = AssetDatabase.LoadAssetAtPath<Texture2D>(GeneratedFolder + "/Vignette.png");
            skin.Glow = AssetDatabase.LoadAssetAtPath<Texture2D>(GeneratedFolder + "/PhosphorGlow.png");
            skin.Ruled = AssetDatabase.LoadAssetAtPath<Texture2D>(GeneratedFolder + "/RuledPaper.png");
            return skin;
        }

        private static void WritePng(string name, int width, int height, Func<int, int, Color> pixel)
        {
            string path = GeneratedFolder + "/" + name + ".png";
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    pixels[y * width + x] = pixel(x, y);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
        }

        private static void ConfigureGeneratedTexture(string name, TextureWrapMode wrapMode, FilterMode filterMode)
        {
            string path = GeneratedFolder + "/" + name + ".png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = wrapMode;
            importer.filterMode = filterMode;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static float Ring(float radius, float target, float thickness)
        {
            return Mathf.Abs(radius - target) < thickness ? 1f : 0f;
        }

        private static bool PointInStar(float x, float y, float outer, float inner, int points)
        {
            int count = points * 2;
            Vector2[] vertices = new Vector2[count];
            for (var i = 0; i < count; i++)
            {
                float angle = Mathf.PI * 0.5f + i * Mathf.PI / points;
                float radius = i % 2 == 0 ? outer : inner;
                vertices[i] = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
            }

            bool inside = false;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                if (((vertices[i].y > y) != (vertices[j].y > y)) && (x < (vertices[j].x - vertices[i].x) * (y - vertices[i].y) / (vertices[j].y - vertices[i].y) + vertices[i].x))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static float PolylineDistance(float x, float y, Vector2[] points)
        {
            Vector2 p = new Vector2(x, y);
            float best = float.MaxValue;
            for (var i = 0; i < points.Length - 1; i++)
            {
                best = Mathf.Min(best, SegmentDistance(p, points[i], points[i + 1]));
            }

            return best;
        }

        private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lengthSq = ab.sqrMagnitude;
            if (lengthSq <= 0.0001f)
            {
                return Vector2.Distance(p, a);
            }

            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSq);
            return Vector2.Distance(p, a + ab * t);
        }

        private static readonly Vector2[] SignatureStrokeA =
        {
            new Vector2(24f, 92f), new Vector2(48f, 58f), new Vector2(72f, 82f), new Vector2(98f, 38f),
            new Vector2(124f, 74f), new Vector2(150f, 30f), new Vector2(178f, 68f), new Vector2(204f, 42f),
            new Vector2(232f, 76f), new Vector2(260f, 34f), new Vector2(290f, 70f), new Vector2(320f, 44f),
            new Vector2(350f, 78f), new Vector2(382f, 38f), new Vector2(414f, 66f), new Vector2(448f, 46f),
            new Vector2(482f, 64f)
        };

        private static readonly Vector2[] SignatureStrokeB =
        {
            new Vector2(56f, 102f), new Vector2(112f, 92f), new Vector2(168f, 100f), new Vector2(226f, 88f),
            new Vector2(284f, 98f), new Vector2(342f, 86f), new Vector2(400f, 96f), new Vector2(458f, 88f)
        };
    }
}
