using System;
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

        [MenuItem("Tools/Five Days of Haze/Apply Authentic Indonesian Bureaucracy UI")]
        public static void ApplyRevamp()
        {
            Scene scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "Office")
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            RevampDocumentCanvas();
            RevampPhoneCanvas();
            RevampMonitorCanvas();
            RevampHudCanvas();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log("[BureaucracyUI] Revamp complete! All canvases updated to Authentic Indonesian Bureaucracy aesthetic.");
        }

        private static void RevampDocumentCanvas()
        {
            GameObject canvas = FindRoot("Document_Canvas");
            if (canvas == null) return;

            // Dim background (dark warm office)
            SetImageColor(canvas, "Document_Dim", new Color(0.08f, 0.10f, 0.12f, 0.72f));

            // Paper shadow (warm drop shadow)
            SetImageColor(canvas, "Paper_Shadow", new Color(0.04f, 0.04f, 0.03f, 0.50f));

            // Main Paper: Authentic warm ivory HVS paper
            SetImageColor(canvas, "Document_Paper", new Color(0.98f, 0.97f, 0.94f, 1.0f));

            // Letterhead: Deep Government Navy blue banner with crisp white text
            SetImageColor(canvas, "Letterhead_Band", new Color(0.08f, 0.22f, 0.42f, 1.0f));
            SetText(canvas, "Letterhead_Title", "PEMERINTAH PROVINSI KALIMANTAN TENGAH\nBADAN PENANGGULANGAN BENCANA DAERAH", Color.white);
            SetText(canvas, "Letterhead_Meta", "Jln. RTA Milono Km. 4,5 Palangka Raya 73111 | Posko Tanggap Darurat BTT", new Color(0.82f, 0.88f, 0.95f, 1.0f));

            // Metadata: Indonesian official letter format
            SetText(canvas, "Doc_Meta1", "Nomor : 047/BPBD-BTT/VII/2025", new Color(0.15f, 0.18f, 0.22f, 1.0f));
            SetText(canvas, "Doc_Meta2", "Lamp. : 1 (satu) Berkas Rencana Anggaran Biaya (RAB)", new Color(0.15f, 0.18f, 0.22f, 1.0f));
            SetText(canvas, "Doc_Title", "SURAT PERMOHONAN PENCAIRAN DANA BTT", new Color(0.05f, 0.08f, 0.12f, 1.0f));

            // Dividers: Subtle grey rules
            SetImageColor(canvas, "Doc_Divider", new Color(0.70f, 0.73f, 0.78f, 0.9f));
            SetImageColor(canvas, "Doc_SignLine", new Color(0.50f, 0.54f, 0.60f, 0.8f));
            SetImageColor(canvas, "Doc_ButtonSep", new Color(0.78f, 0.81f, 0.85f, 0.9f));

            // Body text: crisp formal dark text
            SetTextColor(canvas, "Doc_Body", new Color(0.12f, 0.14f, 0.18f, 1.0f));

            // Signature area
            SetText(canvas, "Doc_Sign1", "Palangka Raya, 14 Juli 2025\nMengetahui / Mengajukan,", new Color(0.15f, 0.18f, 0.22f, 1.0f));
            SetText(canvas, "Doc_Sign2", "Pejabat Pembuat Komitmen (PPK)", new Color(0.08f, 0.12f, 0.18f, 1.0f));
            SetText(canvas, "Doc_SignName", "( H. SUGIANTO, S.T., M.Si. )\nNIP. 19780412 200312 1 002", new Color(0.20f, 0.24f, 0.30f, 1.0f));

            // Official Stamp: Wet Blue Ink
            Color stampBlue = new Color(0.11f, 0.28f, 0.58f, 0.92f);
            SetImageColor(canvas, "Stamp_Bg", new Color(0.11f, 0.28f, 0.58f, 0.08f));
            SetImageColor(canvas, "Stamp_TopLine", stampBlue);
            SetImageColor(canvas, "Stamp_BottomLine", stampBlue);
            SetImageColor(canvas, "Stamp_LeftLine", stampBlue);
            SetImageColor(canvas, "Stamp_RightLine", stampBlue);
            SetText(canvas, "Stamp_Text", "DISPOSISI OK", stampBlue);

            // Decision Buttons: Physical Rubber Stamps
            // Setuju: Formal Navy Blue Stamp
            SetImageColor(canvas, "Btn_Setuju", new Color(0.10f, 0.30f, 0.55f, 1.0f));
            SetText(canvas, "Btn_Setuju_Label", "[+] STEMPEL: SETUJU", Color.white);
            SetTextColor(canvas, "Btn_Setuju_Consequence", new Color(0.25f, 0.30f, 0.36f, 1.0f));

            // Tolak: Official Reject Red Stamp
            SetImageColor(canvas, "Btn_Tolak", new Color(0.70f, 0.15f, 0.15f, 1.0f));
            SetText(canvas, "Btn_Tolak_Label", "[x] STEMPEL: TOLAK", Color.white);
            SetTextColor(canvas, "Btn_Tolak_Consequence", new Color(0.25f, 0.30f, 0.36f, 1.0f));

            // Close button: Bureaucratic Slate
            SetImageColor(canvas, "Btn_Tutup", new Color(0.35f, 0.40f, 0.46f, 1.0f));
            SetText(canvas, "Btn_Tutup_Label", "KEMBALI KE MEJA (ESC)", new Color(0.96f, 0.97f, 0.98f, 1.0f));

            // Footer
            SetText(canvas, "Doc_Foot", "BERKAS DINAS RESMI  \u2022  GUNAKAN STEMPEL UNTUK MEMBERIKAN DISPOSISI", new Color(0.40f, 0.45f, 0.52f, 1.0f));
        }

        private static void RevampPhoneCanvas()
        {
            GameObject canvas = FindRoot("Phone_Canvas");
            if (canvas == null) return;

            // Dim
            SetImageColor(canvas, "Phone_Dim", new Color(0.08f, 0.10f, 0.14f, 0.72f));
            SetImageColor(canvas, "Phone_Shadow", new Color(0.02f, 0.03f, 0.04f, 0.55f));

            // Panel: Elegant Desk Memo Pad / Legal Pad style (Warm Light Ivory/Cream)
            SetImageColor(canvas, "Phone_Panel", new Color(0.98f, 0.97f, 0.93f, 0.99f));

            // Border: Formal Administrative Slate
            Color borderSlate = new Color(0.22f, 0.28f, 0.36f, 1.0f);
            SetImageColor(canvas, "Phone_Top", borderSlate);
            SetImageColor(canvas, "Phone_Bottom", borderSlate);
            SetImageColor(canvas, "Phone_Left", borderSlate);
            SetImageColor(canvas, "Phone_Right", borderSlate);

            // Speaker bar converted to official header strip
            SetImageColor(canvas, "Phone_Speaker", new Color(0.12f, 0.22f, 0.35f, 1.0f));

            // Header labels
            SetText(canvas, "Call_Label", "LEMBAR CATATAN TELEPON DINAS", new Color(0.10f, 0.25f, 0.45f, 1.0f));
            SetTextColor(canvas, "Call_Time", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetTextColor(canvas, "Call_Name", new Color(0.08f, 0.12f, 0.18f, 1.0f));

            // Call sub & indicator
            SetImageColor(canvas, "Call_Dot", new Color(0.12f, 0.65f, 0.35f, 1.0f));
            SetText(canvas, "Call_Sub", "PESAWAT 02  \u2022  SALURAN TERHUBUNG", new Color(0.15f, 0.50f, 0.28f, 1.0f));

            // Divider & Quote area
            SetImageColor(canvas, "Phone_Divider", new Color(0.75f, 0.78f, 0.83f, 1.0f));
            SetImageColor(canvas, "Quote_Line", new Color(0.18f, 0.38f, 0.65f, 1.0f));
            SetTextColor(canvas, "Call_Quote", new Color(0.12f, 0.15f, 0.20f, 1.0f));

            // Choices: Clean, clear white paper cards with crisp borders
            Color cardBg = new Color(0.94f, 0.95f, 0.97f, 1.0f);
            Color textMain = new Color(0.08f, 0.12f, 0.18f, 1.0f);
            Color textSub = new Color(0.32f, 0.38f, 0.46f, 1.0f);

            // Choice 1 (Terima)
            SetImageColor(canvas, "Choice_Terima", cardBg);
            SetImageColor(canvas, "Choice_Terima_NumBg", new Color(0.15f, 0.55f, 0.32f, 1.0f));
            SetTextColor(canvas, "Choice_Terima_Num", Color.white);
            SetText(canvas, "Choice_Terima_Main", "1. TERIMA PERMINTAAN", textMain);
            SetText(canvas, "Choice_Terima_Sub", "Terima uang koordinasi  \u2022  Korupsi +8, Kecurigaan +4", textSub);
            SetText(canvas, "Choice_Terima_Chevron", "\u2192", new Color(0.15f, 0.55f, 0.32f, 1.0f));

            // Choice 2 (Tolak)
            SetImageColor(canvas, "Choice_Tolak", cardBg);
            SetImageColor(canvas, "Choice_Tolak_NumBg", new Color(0.75f, 0.45f, 0.10f, 1.0f));
            SetTextColor(canvas, "Choice_Tolak_Num", Color.white);
            SetText(canvas, "Choice_Tolak_Main", "2. TOLAK SESUAI PROSEDUR", textMain);
            SetText(canvas, "Choice_Tolak_Sub", "Minta ikuti prosedur lelang  \u2022  Kecurigaan +1", textSub);
            SetText(canvas, "Choice_Tolak_Chevron", "\u2192", new Color(0.75f, 0.45f, 0.10f, 1.0f));

            // Choice 3 (Laporkan)
            SetImageColor(canvas, "Choice_Laporkan", cardBg);
            SetImageColor(canvas, "Choice_Laporkan_NumBg", new Color(0.70f, 0.15f, 0.15f, 1.0f));
            SetTextColor(canvas, "Choice_Laporkan_Num", Color.white);
            SetText(canvas, "Choice_Laporkan_Main", "3. LAPORKAN KE INSPEKTORAT", textMain);
            SetText(canvas, "Choice_Laporkan_Sub", "Laporkan indikasi gratifikasi  \u2022  Kecurigaan -2", textSub);
            SetText(canvas, "Choice_Laporkan_Chevron", "\u2192", new Color(0.70f, 0.15f, 0.15f, 1.0f));

            // Footer
            SetImageColor(canvas, "Phone_FootDiv", new Color(0.75f, 0.78f, 0.83f, 1.0f));
            SetText(canvas, "Phone_Foot1", "TEKAN TOMBOL 1, 2, ATAU 3", new Color(0.10f, 0.25f, 0.45f, 1.0f));
            SetText(canvas, "Phone_Foot2", "Setiap keputusan dicatat dalam berita acara harian", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Phone_Foot3", "ESC: TUTUP TELEPON", new Color(0.35f, 0.40f, 0.48f, 1.0f));
        }

        private static void RevampMonitorCanvas()
        {
            GameObject canvas = FindRoot("Monitor_Canvas");
            if (canvas == null) return;

            // Dim
            SetImageColor(canvas, "Monitor_Dim", new Color(0.05f, 0.07f, 0.09f, 0.88f));

            // Monitor window: Authentic Indonesian Civil Service Portal (SIPD/SIMDA)
            // Latar window abu-abu terang formal
            SetImageColor(canvas, "Monitor_Terminal", new Color(0.95f, 0.96f, 0.97f, 0.99f));

            // Window Border: Government Blue
            Color govBlue = new Color(0.11f, 0.24f, 0.42f, 1.0f);
            SetImageColor(canvas, "Terminal_Top", govBlue);
            SetImageColor(canvas, "Terminal_Bottom", govBlue);
            SetImageColor(canvas, "Terminal_Left", govBlue);
            SetImageColor(canvas, "Terminal_Right", govBlue);

            // Portal Header Bar: Deep Government Navy
            SetImageColor(canvas, "Terminal_Header", govBlue);
            SetText(canvas, "Terminal_Title", "SISTEM INFORMASI PEMERINTAH DAERAH (SIPD) \u2014 MODUL BTT KARHUTLA", Color.white);
            SetImageColor(canvas, "Online_Dot", new Color(0.20f, 0.80f, 0.40f, 1.0f));
            SetText(canvas, "Online_Label", "SINKRON OTOMATIS", new Color(0.85f, 0.95f, 0.88f, 1.0f));

            // Tabs: Government Intranet Tab Styling
            Color activeTabBg = new Color(0.95f, 0.96f, 0.97f, 1.0f);
            Color idleTabBg = new Color(0.18f, 0.32f, 0.52f, 1.0f);

            SetImageColor(canvas, "Tab_ALOKASI", activeTabBg);
            SetImageColor(canvas, "Tab_HOTSPOT", idleTabBg);
            SetImageColor(canvas, "Tab_REALISASI", idleTabBg);
            SetImageColor(canvas, "Tab_PENGAJUAN", idleTabBg);

            SetText(canvas, "Tab_Label_ALOKASI", "1. ALOKASI BTT", new Color(0.10f, 0.20f, 0.35f, 1.0f));
            SetText(canvas, "Tab_Label_HOTSPOT", "2. HOTSPOT", new Color(0.78f, 0.84f, 0.92f, 1.0f));
            SetText(canvas, "Tab_Label_REALISASI", "3. REALISASI", new Color(0.78f, 0.84f, 0.92f, 1.0f));
            SetText(canvas, "Tab_Label_PENGAJUAN", "4. PENGAJUAN", new Color(0.78f, 0.84f, 0.92f, 1.0f));
            SetImageColor(canvas, "Tab_Line", govBlue);

            // Content Header
            SetText(canvas, "Content_Title", "RENCANA ALOKASI BELANJA TIDAK TERDUGA (BTT)", new Color(0.08f, 0.12f, 0.18f, 1.0f));
            SetText(canvas, "Content_Sub", "Provinsi Kalimantan Tengah  \u2022  Pagu Induk: Rp 10.000.000.000  \u2022  Tahap 1: Rp 310.000.000", new Color(0.30f, 0.36f, 0.44f, 1.0f));

            // Table Panel: Crisp white data grid
            SetImageColor(canvas, "Table_Panel", Color.white);
            SetImageColor(canvas, "Table_Head", new Color(0.88f, 0.91f, 0.94f, 1.0f));

            Color headText = new Color(0.10f, 0.15f, 0.22f, 1.0f);
            SetText(canvas, "H_KODE", "KODE REK.", headText);
            SetText(canvas, "H_PROGRAM", "URAIAN PROGRAM / KEGIATAN", headText);
            SetText(canvas, "H_PAGU", "PAGU ANGGARAN", headText);
            SetText(canvas, "H_STATUS", "STATUS", headText);

            // Table Rows: alternating zebra striping
            Color rowBgA = Color.white;
            Color rowBgB = new Color(0.96f, 0.97f, 0.98f, 1.0f);
            Color rowLine = new Color(0.85f, 0.88f, 0.91f, 1.0f);
            Color cellText = new Color(0.12f, 0.16f, 0.22f, 1.0f);

            SetImageColor(canvas, "Table_Row_0", rowBgA);
            SetImageColor(canvas, "Table_Row_Line_0", rowLine);
            SetText(canvas, "R_0_KODE", "5.1.02.01", cellText);
            SetText(canvas, "R_0_PROG", "Bantuan Logistik Korban Kabut Asap", cellText);
            SetText(canvas, "R_0_PAGU", "Rp 120.000.000", cellText);
            SetText(canvas, "R_0_STATUS", "DISETUJUI", new Color(0.12f, 0.55f, 0.25f, 1.0f));

            SetImageColor(canvas, "Table_Row_1", rowBgB);
            SetImageColor(canvas, "Table_Row_Line_1", rowLine);
            SetText(canvas, "R_1_KODE", "5.1.02.02", cellText);
            SetText(canvas, "R_1_PROG", "Pengadaan APD & Masker Medis N95", cellText);
            SetText(canvas, "R_1_PAGU", "Rp 85.000.000", cellText);
            SetText(canvas, "R_1_STATUS", "DISETUJUI", new Color(0.12f, 0.55f, 0.25f, 1.0f));

            SetImageColor(canvas, "Table_Row_2", rowBgA);
            SetImageColor(canvas, "Table_Row_Line_2", rowLine);
            SetText(canvas, "R_2_KODE", "5.1.02.03", cellText);
            SetText(canvas, "R_2_PROG", "Perbaikan Sarpras Posko Damkar Distrik", cellText);
            SetText(canvas, "R_2_PAGU", "Rp 60.000.000", cellText);
            SetText(canvas, "R_2_STATUS", "VERIFIKASI", new Color(0.70f, 0.42f, 0.08f, 1.0f));

            SetImageColor(canvas, "Table_Row_3", rowBgB);
            SetImageColor(canvas, "Table_Row_Line_3", rowLine);
            SetText(canvas, "R_3_KODE", "5.1.02.99", cellText);
            SetText(canvas, "R_3_PROG", "Operasional Sekretariat Satgas Darurat", cellText);
            SetText(canvas, "R_3_PAGU", "Rp 45.000.000", cellText);
            SetText(canvas, "R_3_STATUS", "TERKUNCI", new Color(0.45f, 0.50f, 0.58f, 1.0f));

            // Log section
            SetImageColor(canvas, "Log_Separator", rowLine);
            SetText(canvas, "Log_Title", "CATATAN AUDIT SISTEM", new Color(0.10f, 0.20f, 0.35f, 1.0f));
            SetText(canvas, "Log_1", "09:00 WIB \u2014 Sesi bendahara dibuka oleh BPKAD", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Log_2", "09:04 WIB \u2014 Sinkronisasi pagu BTT selesai diverifikasi", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Log_3", "09:12 WIB \u2014 Dokumen masuk No. 047/BPBD-BTT/VII/2025", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Log_Foot", "SELURUH TRANSAKSI DIAWASI OLEH INSPEKTORAT DAERAH", new Color(0.45f, 0.50f, 0.58f, 1.0f));

            // Summary Panel: Clean Dashboard card
            SetImageColor(canvas, "Summary_Panel", Color.white);
            SetImageColor(canvas, "Summary_Line", rowLine);
            SetText(canvas, "Summary_Title", "REKAPITULASI PAGU BTT", new Color(0.10f, 0.20f, 0.35f, 1.0f));
            SetText(canvas, "Summary_TotalLabel", "TOTAL PAGU TAHAP 1", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Summary_Total", "Rp 310.000.000", new Color(0.08f, 0.15f, 0.25f, 1.0f));
            SetText(canvas, "Summary_AbsLabel", "SERAPAN", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Summary_Abs", "0%", new Color(0.10f, 0.40f, 0.70f, 1.0f));
            SetImageColor(canvas, "Summary_Track", new Color(0.90f, 0.92f, 0.95f, 1.0f));
            SetImageColor(canvas, "Summary_Fill", new Color(0.15f, 0.45f, 0.75f, 1.0f));
            SetText(canvas, "Summary_SisaLabel", "SISA ANGGARAN", new Color(0.35f, 0.40f, 0.48f, 1.0f));
            SetText(canvas, "Summary_Sisa", "Rp 310.000.000", new Color(0.12f, 0.55f, 0.25f, 1.0f));

            // Warning note
            SetImageColor(canvas, "Summary_WarnBg", new Color(0.99f, 0.96f, 0.88f, 1.0f));
            SetImageColor(canvas, "Summary_WarnAccent", new Color(0.80f, 0.55f, 0.12f, 1.0f));
            SetText(canvas, "Summary_Warn1", "PERHATIAN PEJABAT", new Color(0.70f, 0.42f, 0.08f, 1.0f));
            SetText(canvas, "Summary_Warn2", "Alokasikan dana prioritas sebelum pukul 12:00 WIB.", new Color(0.30f, 0.35f, 0.42f, 1.0f));
            SetText(canvas, "Summary_Foot", "VERIFIKASI: BPKAD PROVINSI KALTENG", new Color(0.45f, 0.50f, 0.58f, 1.0f));

            // Bottom bar
            SetImageColor(canvas, "Terminal_BottomBar", govBlue);
            SetText(canvas, "Terminal_BottomText", "SIPD ONLINE  \u2022  [F1-F4] GANTI MODUL  \u2022  [ESC] KEMBALI KE MEJA KERJA", Color.white);
            SetText(canvas, "Terminal_Cursor", "", Color.clear);
        }

        private static void RevampHudCanvas()
        {
            GameObject canvas = FindRoot("HUD_Canvas");
            if (canvas == null) return;

            // Palette: Refined administrative dark navy with clean contrast
            Color hudCardBg = new Color(0.08f, 0.12f, 0.18f, 0.92f);
            Color textPrimary = new Color(0.96f, 0.97f, 0.98f, 1.0f);
            Color textMuted = new Color(0.65f, 0.70f, 0.78f, 1.0f);
            Color accentGold = new Color(0.85f, 0.68f, 0.22f, 1.0f);

            SetImageColor(canvas, "Date_Time_Panel", hudCardBg);
            SetTextColor(canvas, "Date_Label", textPrimary);
            SetTextColor(canvas, "Time_Label", accentGold);

            SetImageColor(canvas, "Objective_Panel", hudCardBg);
            SetText(canvas, "Objective_Title", "AGENDA KERJA HARI INI", accentGold);
            SetTextColor(canvas, "Objective_Text", textPrimary);
            SetText(canvas, "Objective_Day", "Posko Tanggap Darurat Kalimantan Tengah", textMuted);

            SetImageColor(canvas, "Corruption_Panel", hudCardBg);
            SetText(canvas, "Corruption_Title", "AUDIT BPK (TEMUAN)", textMuted);
            SetTextColor(canvas, "Corruption_Value", textPrimary);

            SetImageColor(canvas, "Suspicion_Panel", hudCardBg);
            SetText(canvas, "Suspicion_Title", "KECURIGAAN INSPEKTORAT", textMuted);
            SetTextColor(canvas, "Suspicion_Value", textPrimary);

            SetImageColor(canvas, "Budget_Panel", hudCardBg);
            SetText(canvas, "Budget_Label", "PAGU BELANJA TIDAK TERDUGA (BTT)", textMuted);
            SetTextColor(canvas, "Budget_Value", textPrimary);

            SetImageColor(canvas, "Controls_Panel", hudCardBg);
            SetText(canvas, "Interact_Text", "INTERAKSI MEJA", textPrimary);
            SetText(canvas, "Menu_Text", "MENU", textPrimary);
            SetText(canvas, "Move_Hint", "WASD GERAK  \u2022  MOUSE LIHAT", textMuted);

            SetImageColor(canvas, "Interact_Prompt", new Color(0.08f, 0.12f, 0.18f, 0.95f));
            SetTextColor(canvas, "Prompt_Text", accentGold);
        }

        private static GameObject FindRoot(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name) return root;
            }
            return null;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindDeep(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        private static void SetImageColor(GameObject root, string name, Color color)
        {
            var t = FindDeep(root.transform, name);
            if (t == null) return;
            var img = t.GetComponent<Image>();
            if (img != null)
            {
                img.color = color;
                EditorUtility.SetDirty(img);
            }
        }

        private static void SetText(GameObject root, string name, string text, Color color)
        {
            var t = FindDeep(root.transform, name);
            if (t == null) return;
            var uiText = t.GetComponent<Text>();
            if (uiText != null)
            {
                uiText.text = text;
                uiText.color = color;
                EditorUtility.SetDirty(uiText);
            }
        }

        private static void SetTextColor(GameObject root, string name, Color color)
        {
            var t = FindDeep(root.transform, name);
            if (t == null) return;
            var uiText = t.GetComponent<Text>();
            if (uiText != null)
            {
                uiText.color = color;
                EditorUtility.SetDirty(uiText);
            }
        }
    }
}
