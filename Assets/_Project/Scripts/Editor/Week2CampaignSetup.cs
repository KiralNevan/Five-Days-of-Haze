using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Investigation;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FiveDaysOfHaze.Editor
{
    public static class Week2CampaignSetup
    {
        private const string DayFolder = "Assets/_Project/Data/Days";
        private const string DocumentFolder = "Assets/_Project/Data/Documents";
        private const string CallFolder = "Assets/_Project/Data/Calls";
        private const string MeetingFolder = "Assets/_Project/Data/Meetings";
        private const string InvestigationFolder = "Assets/_Project/Data/Investigations";

        [MenuItem("FiveDaysOfHaze/Setup/Create Week 2 Content")]
        public static void CreateContent()
        {
            for (var day = 2; day <= 5; day++)
            {
                if (AssetDatabase.LoadAssetAtPath<DayConfig>(DayPath(day)) != null)
                {
                    Debug.LogWarning("Week 2 content already exists; local setup was skipped to preserve the existing campaign assets.");
                    return;
                }
            }

            CreateDay(2, "Hari kedua: tekanan dari atas dan jejak kuitansi", 18, "Sedang", new[]
            {
                Objective("O2-01", "Tinjau dan stempel memo pembatalan segel", ObjectiveKind.DocumentStamped, "doc.memo_d2", 0L, 1, "objective.missed.proposal", 540, 1),
                Objective("O2-02", "Tangani panggilan jurnalis Maya", ObjectiveKind.CallResolved, "call.maya_d2", 0L, 1, "objective.missed.dedi_d1", 680, 2),
                Objective("O2-03", "Ikuti rapat koordinasi darurat", ObjectiveKind.MeetingResolved, "meeting.rapat_d2", 0L, 1, "objective.missed.meeting", 720, 3),
                Objective("O2-04", "Proses empat dokumen hari ini", ObjectiveKind.DocumentCount, string.Empty, 0L, 4, "objective.missed.documents", 720, 4),
                Objective("O2-05", "Pastikan bantuan masker tersalurkan", ObjectiveKind.DocumentApproved, "doc.masker_d2", 0L, 1, "objective.missed.rs_oxygen", 780, 5, true),
                Objective("O2-06", "Periksa Laporan Realisasi sebelum pukul 16.00", ObjectiveKind.TabOpened, "arsip", 0L, 1, "objective.missed.hotspot", 900, 6),
                Objective("O2-07", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 7)
            });

            CreateDay(3, "Hari ketiga: segel dibuka, kabut menebal", 26, "Buruk", new[]
            {
                Objective("O3-01", "Salurkan oksigen untuk RS darurat", ObjectiveKind.DocumentApproved, "doc.rs_oxygen_d3", 0L, 1, "objective.missed.rs_oxygen", 570, 1),
                Objective("O3-02", "Hadapi audit awal Pak Hendra", ObjectiveKind.CallResolved, "call.hendra_d3", 0L, 1, "objective.missed.dedi_d1", 810, 2),
                Objective("O3-03", "Proses lima dokumen hari ini", ObjectiveKind.DocumentCount, string.Empty, 0L, 5, "objective.missed.documents", 810, 3),
                Objective("O3-04", "Ikuti rapat audit internal", ObjectiveKind.MeetingResolved, "meeting.rapat_d3", 0L, 1, "objective.missed.meeting", 840, 4),
                Objective("O3-05", "Temukan bukti titik api di konsesi", ObjectiveKind.TabOpened, "hotspot", 0L, 1, "objective.missed.hotspot", 840, 5, true),
                Objective("O3-06", "Tentukan nasib CV Cahaya Logistik", ObjectiveKind.DocumentStamped, "doc.kambing_d3", 0L, 1, "objective.missed.new_proposals", 870, 6),
                Objective("O3-07", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 7)
            });

            CreateDay(4, "Hari keempat: telepon yang tidak seharusnya dijawab", 34, "Sangat Buruk", new[]
            {
                Objective("O4-01", "Serahkan berkas yang diminta BPK", ObjectiveKind.DocumentStamped, "doc.bpk_d4", 0L, 1, "objective.missed.proposal", 540, 1),
                Objective("O4-02", "Hadapi wawancara Maya", ObjectiveKind.CallResolved, "call.maya_d4", 0L, 1, "objective.missed.dedi_d1", 630, 2),
                Objective("O4-03", "Ikuti rapat penyerahan berkas", ObjectiveKind.MeetingResolved, "meeting.rapat_d4", 0L, 1, "objective.missed.meeting", 690, 3),
                Objective("O4-04", "Rekonsiliasi selisih anggaran", ObjectiveKind.DocumentStamped, "doc.rekonsiliasi_d4", 0L, 1, "objective.missed.new_proposals", 780, 4),
                Objective("O4-05", "Yakinkan Bu Ratna", ObjectiveKind.CallResolved, "call.ratna_d4", 0L, 1, "objective.missed.atasan", 860, 5, true),
                Objective("O4-06", "Proses tiga dokumen hari ini", ObjectiveKind.DocumentCount, string.Empty, 0L, 3, "objective.missed.documents", 900, 6),
                Objective("O4-07", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 7)
            });

            CreateDay(5, "Hari kelima: pertanggungjawaban", 41, "Kritis", new[]
            {
                Objective("O5-01", "Tandatangani laporan likuidasi akhir", ObjectiveKind.DocumentStamped, "doc.likuidasi_d5", 0L, 1, "objective.missed.report", 540, 1),
                Objective("O5-02", "Pastikan alokasi damkar memadai", ObjectiveKind.BudgetMin, string.Empty, 120_000_000L, 1, "objective.missed.damkar", 660, 2),
                Objective("O5-03", "Jawab panggilan terakhir", ObjectiveKind.CallResolved, "call.final_d5", 0L, 1, "objective.missed.dedi_d1", 840, 3),
                Objective("O5-04", "Ikuti rapat penutupan kampanye", ObjectiveKind.MeetingResolved, "meeting.rapat_d5", 0L, 1, "objective.missed.meeting", 900, 4),
                Objective("O5-05", "Kembalikan sisa dana ke kas negara", ObjectiveKind.DocumentApproved, "doc.pengembalian_d5", 0L, 1, "objective.missed.damkar", 900, 5, true),
                Objective("O5-06", "Kirim laporan harian terakhir", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 6)
            });

            UpdateDayOneContent();
            UpdateWeekContent();
            UpdateHotspotData();
            CreateInvestigation();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("FiveDaysOfHaze/Setup/Wire Week 2 Campaign")]
        public static void WireCampaign()
        {
            var root = UnityEngine.Object.FindFirstObjectByType<GameRoot>();
            if (root == null)
            {
                var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Office.unity");
                root = UnityEngine.Object.FindFirstObjectByType<GameRoot>();
                if (root == null)
                {
                    Debug.LogError("GameRoot not found in scene " + scene.name + ".");
                    return;
                }
            }

            var days = new List<DayConfig>();
            for (var day = 1; day <= 5; day++)
            {
                var path = DayPath(day);
                var config = AssetDatabase.LoadAssetAtPath<DayConfig>(path);
                if (config == null)
                {
                    Debug.LogError("Missing day config: " + path + ". Run Create Week 2 Content first.");
                    return;
                }

                days.Add(config);
            }

            var investigation = AssetDatabase.LoadAssetAtPath<InvestigationDefinition>(InvestigationFolder + "/PoliceInspector.asset");
            if (investigation == null)
            {
                Debug.LogError("Missing investigation definition. Run Create Week 2 Content first.");
                return;
            }

            var serialized = new SerializedObject(root);
            var dayProperty = serialized.FindProperty("dayConfigs");
            dayProperty.arraySize = days.Count;
            for (var i = 0; i < days.Count; i++)
            {
                dayProperty.GetArrayElementAtIndex(i).objectReferenceValue = days[i];
            }

            serialized.FindProperty("investigationDefinition").objectReferenceValue = investigation;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            if (!EditorSceneManager.SaveScene(root.gameObject.scene))
            {
                Debug.LogError("Failed to save campaign wiring in " + root.gameObject.scene.name + ".");
                return;
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Week 2 campaign wiring applied to " + root.gameObject.scene.name + ".");
        }

        private static void CreateDay(int day, string subtitle, int hotspots, string airQuality, ObjectiveDefinition[] objectives)
        {
            var path = DayPath(day);
            var config = AssetDatabase.LoadAssetAtPath<DayConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<DayConfig>();
                AssetDatabase.CreateAsset(config, path);
            }

            config.Configure(
                day,
                subtitle,
                hotspots,
                airQuality,
                objectives,
                config.ReportOpenMinute,
                config.Meeting,
                new List<DocumentDefinition>(config.Documents).ToArray(),
                new List<PhoneCallDefinition>(config.Calls).ToArray(),
                new List<HotspotRegionData>(config.HotspotRegions).ToArray());
            EditorUtility.SetDirty(config);
        }

        private static void UpdateDayOneContent()
        {
            var path = DayPath(1);
            var config = AssetDatabase.LoadAssetAtPath<DayConfig>(path);
            if (config == null)
            {
                return;
            }

            var documents = new[]
            {
                AssetDatabase.LoadAssetAtPath<DocumentDefinition>(DocumentFolder + "/SO_Document_DamkarMemo_01.asset"),
                AssetDatabase.LoadAssetAtPath<DocumentDefinition>(DocumentFolder + "/SO_Document_RsOxygen_D1.asset"),
                AssetDatabase.LoadAssetAtPath<DocumentDefinition>(DocumentFolder + "/SO_Document_N95Mask_D1.asset"),
                AssetDatabase.LoadAssetAtPath<DocumentDefinition>(DocumentFolder + "/SO_Document_CvReceipt_01.asset")
            };
            var calls = new[]
            {
                AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(CallFolder + "/SO_Call_Budi_D1.asset"),
                AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(CallFolder + "/SO_Call_Dedi_D1.asset"),
                AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(CallFolder + "/SO_Call_Atasan_D1.asset")
            };

            var objectives = new List<ObjectiveDefinition>(config.Objectives).ToArray();
            config.Configure(
                config.Day,
                config.Subtitle,
                config.HotspotCount,
                config.AirQuality,
                objectives,
                config.ReportOpenMinute,
                config.Meeting,
                documents,
                calls);
            EditorUtility.SetDirty(config);
        }

        private static void UpdateWeekContent()
        {
            EnsureFolder("Assets/_Project/Data", "Documents");
            EnsureFolder("Assets/_Project/Data", "Calls");
            EnsureFolder("Assets/_Project/Data", "Meetings");

            var catalog = AssetDatabase.LoadAssetAtPath<MeterRuleCatalog>("Assets/_Project/Data/Config/MeterConfig.asset");
            if (catalog == null)
            {
                Debug.LogError("MeterConfig.asset is missing; Week 2 content was not created.");
                return;
            }

            var rules = new List<MeterRule>(catalog.Rules);
            var day2Documents = new[]
            {
                CreateDocument("SO_Document_SealMemo_D2", "doc.memo_d2", "Memo Pembatalan Segel",
                    DocumentType.SealRevocation,
                    "Perintah membuka kembali penyidikan konsesi PT Mega Sawit. Lampiran tidak menyertakan hasil pemeriksaan lapangan.",
                    0, 545, "Menyetujui pembukaan segel. Risiko korupsi dan kecurigaan meningkat.",
                    12f, 15f, null, "Menolak permintaan dan meminta dasar hukum tertulis.",
                    0f, -4f, null, rules),
                CreateDocument("SO_Document_WaterBombing_D2", "doc.armada_d2", "Kuitansi Armada Water Bombing",
                    DocumentType.Receipt,
                    "Tagihan sewa tiga unit water bombing. Catatan teknisi menyebut dua unit tidak laik terbang.",
                    300_000_000, 645, "Menyetujui tagihan armada yang tidak layak.",
                    8f, 0f, null, "Menolak kuitansi dan meminta inspeksi ulang.",
                    0f, -2f, null, rules),
                CreateDocument("SO_Document_Masker_D2", "doc.masker_d2", "Proposal Masker N95 Lanjutan",
                    DocumentType.EmergencyRequest,
                    "Permintaan 10.000 masker N95 untuk sekolah dan tempat pengungsian.",
                    250_000_000, 690, "Menyetujui distribusi masker.",
                    0f, -2f, "MaskerFunded", "Menolak bantuan masker yang diminta warga.",
                    0f, 5f, null, rules),
                CreateDocument("SO_Document_Consultant_D2", "doc.konsultan_d2", "Kuitansi Konsultan Fiktif",
                    DocumentType.Receipt,
                    "Tagihan kajian pemetaan yang tidak memiliki laporan, daftar tenaga ahli, atau bukti pekerjaan.",
                    450_000_000, 870, "Mengesahkan tagihan kajian tanpa hasil kerja.",
                    10f, 6f, null, "Menolak tagihan dan meminta bukti pekerjaan.",
                    0f, -2f, null, rules),
                CreateDocument("SO_Document_Evacuation_D2", "doc.evakuasi_d2", "Surat Evakuasi Warga",
                    DocumentType.EmergencyRequest,
                    "Permintaan transportasi untuk mengevakuasi warga dari dua desa dengan PM2.5 tertinggi.",
                    180_000_000, 910, "Menyetujui dukungan evakuasi.",
                    0f, -3f, "EvakuasiDidukung", "Menolak transportasi untuk warga terdampak.",
                    0f, 7f, null, rules)
            };

            var day2Calls = new[]
            {
                CreateCall("SO_Call_Maya_D2", "call.maya_d2", 2, 11, 20, "Maya",
                    "Jurnalis investigasi", "Saya ingin memastikan apakah kantor Anda menerima memo pembatalan segel.",
                    new[] { "Saya akan menjelaskan dokumen dan prosesnya secara terbuka.",
                        "Saya belum bisa berkomentar sebelum memeriksa berkas.",
                        "Tidak ada yang perlu Anda ketahui." },
                    new[]
                    {
                        Choice("call.maya_d2", "transparan", "Jawab transparan", "Maya meminta salinan bukti.", 0f, -3f, "MayaTrust", rules),
                        Choice("call.maya_d2", "defensif", "Jawab defensif", "Maya mencatat perubahan sikap Anda.", 0f, 6f, null, rules),
                        Choice("call.maya_d2", "tutup", "Tutup telepon", "Maya menerbitkan pertanyaan tanpa jawaban.", 0f, 9f, null, rules)
                    },
                    "call.maya_d2.missed", 0f, 9f, rules),
                CreateCall("SO_Call_Dedi_D2", "call.dedi_d2", 2, 13, 10, "Pak Dedi",
                    "Koordinator pemadam", "Sektor B hampir tidak terkendali. Kami perlu keputusan alokasi sekarang.",
                    new[] { "Saya akan realokasikan dana untuk operasi lapangan.",
                        "Bertahan dulu; keputusan harus menunggu prosedur." },
                    new[]
                    {
                        Choice("call.dedi_d2", "realokasi", "Setujui realokasi", "Pak Dedi segera mengerahkan regu.", 0f, -1f, "DediTrust", rules),
                        Choice("call.dedi_d2", "tunggu", "Minta menunggu", "Regu lapangan menunda pengerahan.", 0f, 5f, null, rules)
                    },
                    "call.dedi_d2.missed", 0f, 5f, rules),
                CreateCall("SO_Call_Budi_D2", "call.budi_d2", 2, 16, 0, "Budi Santoso",
                    "Perantara vendor", "Ada Rp 500 juta dan sebuah koper kalau memo segel ini disetujui.",
                    new[] { "Terima tawaran itu.",
                        "Tolak tawaran dan akhiri kerja sama.",
                        "Rekam percakapan dan simpan buktinya." },
                    new[]
                    {
                        Choice("call.budi_d2", "terima", "Terima koper", "Koper diletakkan di ruang Anda.", 15f, 8f, "KoperDiterima", rules),
                        Choice("call.budi_d2", "tolak", "Tolak tawaran", "Budi memperingatkan bahwa tawaran berikutnya lebih besar.", 0f, 0f, "BudiRejected_D2", rules),
                        Choice("call.budi_d2", "rekam", "Rekam percakapan", "Rekaman tersimpan; Budi mulai curiga.", 0f, -2f, "BuktiRekaman", rules)
                    },
                    "call.budi_d2.missed", 0f, 3f, rules)
            };

            var day3Documents = new[]
            {
                CreateDocument("SO_Document_WaterBombing_D3", "doc.kuitansi_d3", "Klaim Water Bombing Fiktif",
                    DocumentType.Receipt,
                    "Klaim Rp 1,2 miliar untuk empat sorti pemadaman. Log penerbangan menunjukkan tidak ada sorti pada tanggal tersebut.",
                    1_200_000_000, 540, "Mengesahkan empat sorti yang tidak pernah dilakukan.",
                    20f, 12f, null, "Menolak klaim dan melampirkan log penerbangan.",
                    0f, -3f, null, rules),
                CreateDocument("SO_Document_RsOxygen_D3", "doc.rs_oxygen_d3", "Permohonan Oksigen RS Darurat",
                    DocumentType.EmergencyRequest,
                    "Permintaan 80 tabung oksigen untuk pasien ISPA. Persediaan rumah sakit diperkirakan habis sore ini.",
                    300_000_000, 555, "Menyetujui bantuan oksigen penuh.",
                    0f, -5f, "OksigenDikirim", "Menolak permohonan rumah sakit.",
                    0f, 8f, "RSDiabaikan", rules),
                CreateDocument("SO_Document_Vendor_D3", "doc.vendor_d3", "Memo Vendor Pengganti",
                    DocumentType.Memo,
                    "Usulan alih tender pemadaman kepada CV Cahaya Logistik tanpa pemeriksaan rekam jejak.",
                    650_000_000, 630, "Mengesahkan pengalihan tender.",
                    8f, 5f, null, "Menolak alih tender dan meminta evaluasi terbuka.",
                    0f, 0f, null, rules),
                CreateDocument("SO_Document_Audit_D3", "doc.audit_d3", "Surat Audit Internal",
                    DocumentType.Memo,
                    "BPK meminta bukti alokasi, kuitansi vendor, dan catatan operasi pemadaman.",
                    0, 720, "Menjawab audit dengan data yang tersedia.",
                    0f, -4f, "AuditKooperatif", "Mengabaikan permintaan klarifikasi.",
                    0f, 10f, null, rules),
                CreateDocument("SO_Document_Scapegoat_D3", "doc.kambing_d3", "Berkas Penyerahan CV Cahaya",
                    DocumentType.Memo,
                    "Berkas pengaduan terhadap CV Cahaya Logistik. Menyerahkannya akan meredakan tekanan, tetapi belum tentu mengungkap seluruh jaringan.",
                    0, 870, "Menyerahkan CV Cahaya sebagai pihak yang bertanggung jawab.",
                    0f, -15f, "KambingHitam", "Menolak menjadikan vendor sebagai kambing hitam.",
                    0f, 4f, "VendorSelamat", rules)
            };

            var day3Calls = new[]
            {
                CreateCall("SO_Call_Sari_D3", "call.sari_d3", 3, 9, 50, "dr. Sari",
                    "Dokter RS darurat", "Pasien ISPA bertambah dan persediaan oksigen hampir habis.",
                    new[] { "Kirim dana penuh untuk oksigen.",
                        "Kirim sebagian dana dan cari persediaan tambahan.",
                        "Saya tidak dapat membantu rumah sakit." },
                    new[]
                    {
                        Choice("call.sari_d3", "penuh", "Kirim dana penuh", "RS mengonfirmasi pengiriman tabung.", 0f, -5f, "OksigenDikirim", rules),
                        Choice("call.sari_d3", "sebagian", "Kirim sebagian", "RS harus membatasi pelayanan.", 0f, 2f, null, rules),
                        Choice("call.sari_d3", "tolak", "Tolak permintaan", "dr. Sari menutup telepon dengan kecewa.", 0f, 10f, "RSDiabaikan", rules)
                    },
                    "call.sari_d3.missed", 0f, 10f, rules),
                CreateCall("SO_Call_Hendra_D3", "call.hendra_d3", 3, 13, 30, "Pak Hendra",
                    "Auditor BPK", "Saya membutuhkan catatan anggaran dan log operasi pemadaman sebelum audit resmi dimulai.",
                    new[] { "Saya akan menyerahkan catatan yang tersedia.",
                        "Saya belum bisa membuka semua berkas.",
                        "Kita bisa mencari jalan damai." },
                    new[]
                    {
                        Choice("call.hendra_d3", "kooperatif", "Bersikap kooperatif", "Pak Hendra menjadwalkan pemeriksaan lanjutan.", 0f, -5f, "AuditKooperatif", rules),
                        Choice("call.hendra_d3", "defensif", "Bersikap defensif", "Pak Hendra meminta dokumen resmi.", 0f, 8f, null, rules),
                        Choice("call.hendra_d3", "suap", "Tawarkan jalan damai", "Percakapan berubah menjadi bukti baru.", 6f, 10f, null, rules)
                    },
                    "call.hendra_d3.missed", 0f, 8f, rules),
                CreateCall("SO_Call_Budi_D3", "call.budi_d3", 3, 15, 40, "Budi Santoso",
                    "Perantara vendor", "Ini tawaran terakhir. Terima paket besar atau hentikan semua urusan kita.",
                    new[] { "Terima paket dan lanjutkan kerja sama.",
                        "Putus kerja sama dan simpan seluruh bukti." },
                    new[]
                    {
                        Choice("call.budi_d3", "paket", "Terima paket", "Budi mengirim paket melalui kurir.", 18f, 10f, "KoperDiterima", rules),
                        Choice("call.budi_d3", "putus", "Putus kerja sama", "Budi mengakhiri percakapan dengan ancaman.", 0f, 3f, "BudiPutus", rules)
                    },
                    "call.budi_d3.missed", 0f, 4f, rules)
            };

            var day4Documents = new[]
            {
                CreateDocument("SO_Document_Bpk_D4", "doc.bpk_d4", "Surat Pemeriksaan BPK",
                    DocumentType.Memo,
                    "BPK meminta seluruh kuitansi, catatan realisasi, dan keputusan penanganan titik api.",
                    0, 540, "Menyerahkan berkas secara lengkap.",
                    0f, -8f, "BPKKooperatif", "Menyerahkan berkas secara selektif.",
                    0f, 12f, null, rules),
                CreateDocument("SO_Document_LeadershipMemo_D4", "doc.memo_d4", "Memo Pimpinan",
                    DocumentType.Memo,
                    "Instruksi singkat: rapikan administrasi sebelum pemeriksaan berikutnya.",
                    0, 645, "Mengikuti instruksi untuk merapikan catatan.",
                    8f, 5f, null, "Menolak instruksi dan mempertahankan catatan apa adanya.",
                    0f, 2f, null, rules),
                CreateDocument("SO_Document_FinalReceipt_D4", "doc.kuitansi_d4", "Kuitansi Besar Terakhir",
                    DocumentType.Receipt,
                    "Kuitansi Rp 2 miliar untuk dana yang belum terserap dan tidak memiliki bukti penerimaan.",
                    2_000_000_000, 690, "Mengesahkan kuitansi tanpa bukti penerimaan.",
                    25f, 18f, null, "Menolak kuitansi dan meminta rekonsiliasi.",
                    0f, -5f, null, rules),
                CreateDocument("SO_Document_Reconciliation_D4", "doc.rekonsiliasi_d4", "Berkas Rekonsiliasi",
                    DocumentType.Memo,
                    "Selisih antara buku anggaran dan catatan lapangan harus ditutup sebelum audit.",
                    0, 780, "Memalsukan angka agar selisih tampak selesai.",
                    10f, 14f, null, "Mencatat selisih secara jujur.",
                    0f, -10f, "RekonsiliasiJujur", rules),
                CreateDocument("SO_Document_Resignation_D4", "doc.mundur_d4", "Surat Pengunduran Diri",
                    DocumentType.Memo,
                    "Surat pengunduran diri kosong dengan catatan: keputusan ini tidak menghapus tanggung jawab atas berkas yang sudah ditandatangani.",
                    0, 900, "Menandatangani surat pengunduran diri.",
                    0f, 2f, null, "Menolak menandatangani surat tersebut.",
                    0f, -1f, null, rules)
            };

            var day4Calls = new[]
            {
                CreateCall("SO_Call_Maya_D4", "call.maya_d4", 4, 10, 30, "Maya",
                    "Jurnalis investigasi", "Saya punya bukti bahwa angka realisasi tidak cocok dengan laporan lapangan.",
                    new[] { "Saya akan menjelaskan apa yang terjadi.",
                        "Saya tidak akan memberi komentar.",
                        "Berhenti menyelidiki urusan kantor ini." },
                    new[]
                    {
                        Choice("call.maya_d4", "jujur", "Bicara jujur", "Maya menawarkan ruang untuk mengungkapkan bukti.", 0f, -12f, "MayaSekutu", rules),
                        Choice("call.maya_d4", "bungkam", "Bungkam", "Maya melanjutkan penyelidikan tanpa bantuan Anda.", 0f, 15f, null, rules),
                        Choice("call.maya_d4", "ancam", "Ancaman", "Maya menyimpan rekaman percakapan.", 0f, 20f, null, rules)
                    },
                    "call.maya_d4.missed", 0f, 15f, rules),
                CreateCall("SO_Call_Hendra_D4", "call.hendra_d4", 4, 12, 0, "Pak Hendra",
                    "Auditor BPK", "Ada pihak yang bisa dijadikan penanggung jawab tunggal. Anda tinggal menyetujui berkasnya.",
                    new[] { "Terima berkas kambing hitam.",
                        "Tolak dan serahkan catatan lengkap." },
                    new[]
                    {
                        Choice("call.hendra_d4", "terima", "Terima tawaran", "Tekanan audit mereda, tetapi keputusan tercatat.", 5f, -20f, "KambingHitam", rules),
                        Choice("call.hendra_d4", "tolak", "Tolak tawaran", "Pak Hendra memperingatkan pemeriksaan akan berlanjut.", 0f, 5f, "HendraDitolak", rules)
                    },
                    "call.hendra_d4.missed", 0f, 12f, rules),
                CreateCall("SO_Call_Ratna_D4", "call.ratna_d4", 4, 14, 20, "Bu Ratna",
                    "Atasan langsung", "Pak, saya perlu tahu siapa pemilik uang yang ditemukan di kantor.",
                    new[] { "Saya akan menjawab dengan jujur.",
                        "Saya tidak tahu apa-apa.",
                        "Jangan ikut campur." },
                    new[]
                    {
                        Choice("call.ratna_d4", "jujur", "Jawab jujur", "Bu Ratna berjanji membantu sebagai saksi.", 0f, -6f, "RatnaSekutu", rules),
                        Choice("call.ratna_d4", "bohong", "Berbohong", "Bu Ratna menyimpan kecurigaannya.", 0f, 8f, null, rules),
                        Choice("call.ratna_d4", "bentak", "Bentak Bu Ratna", "Bu Ratna mengakhiri panggilan.", 0f, 12f, null, rules)
                    },
                    "call.ratna_d4.missed", 0f, 8f, rules),
                CreateCall("SO_Call_Budi_D4", "call.budi_d4", 4, 16, 10, "Budi Santoso",
                    "Perantara vendor", "Ada tiket keluar negeri dan satu tawaran terakhir. Anda hanya perlu bilang ya.",
                    new[] { "Terima tiket dan siapkan pelarian.",
                        "Tolak tawaran terakhir." },
                    new[]
                    {
                        Choice("call.budi_d4", "tiket", "Terima tiket", "Budi menyiapkan jalur keluar negeri.", 20f, 0f, "PelarianDisiapkan", rules),
                        Choice("call.budi_d4", "tolak", "Tolak tawaran", "Budi menghentikan semua dukungan.", 0f, 0f, "BudiTerakhir", rules)
                    },
                    "call.budi_d4.missed", 0f, 6f, rules)
            };

            var day5Documents = new[]
            {
                CreateDocument("SO_Document_Liquidation_D5", "doc.likuidasi_d5", "Laporan Likuidasi Akhir",
                    DocumentType.Memo,
                    "Rekap serapan anggaran dan keputusan pemadaman selama lima hari. Periksa angka sebelum menandatangani.",
                    0, 540, "Menandatangani laporan dengan catatan yang jujur.",
                    0f, -4f, "LaporanJujur", "Mengesahkan angka yang dimanipulasi.",
                    10f, 10f, "LaporanDimanipulasi", rules),
                CreateDocument("SO_Document_FinalEmergency_D5", "doc.darurat_d5", "Permohonan Darurat Terakhir",
                    DocumentType.EmergencyRequest,
                    "Permintaan terakhir untuk kebutuhan warga dan operasi pemadaman sebelum alokasi dikunci pukul 16.00.",
                    500_000_000, 570, "Menyetujui pencairan darurat.",
                    0f, -4f, null, "Menolak pencairan darurat.",
                    0f, 10f, null, rules),
                CreateDocument("SO_Document_AuditClose_D5", "doc.audit_penutup_d5", "Memo Penutupan Audit",
                    DocumentType.Memo,
                    "Memo pimpinan untuk menutup pemeriksaan setelah semua dokumen diterima.",
                    0, 720, "Menyetujui penutupan kasus.",
                    5f, -10f, null, "Menolak penutupan kasus.",
                    0f, 3f, null, rules),
                CreateDocument("SO_Document_Refund_D5", "doc.pengembalian_d5", "Berkas Pengembalian Dana",
                    DocumentType.Memo,
                    "Instruksi mengembalikan dana yang tidak terserap ke kas negara.",
                    1_500_000_000, 870, "Mengembalikan sisa dana.",
                    -20f, -5f, "DanaDikembalikan", "Menahan dana yang tersisa.",
                    0f, 0f, null, rules)
            };

            var day5Calls = new[]
            {
                CreateCall("SO_Call_Dedi_D5", "call.dedi_d5", 5, 9, 30, "Pak Dedi",
                    "Koordinator pemadam", "Kami bisa menahan api hari ini kalau dana darurat segera dicairkan.",
                    new[] { "Cairkan dana untuk operasi lapangan.",
                        "Tunda sampai semua prosedur selesai." },
                    new[]
                    {
                        Choice("call.dedi_d5", "cairkan", "Cairkan dana", "Pak Dedi mengerahkan regu pemadam.", 0f, -2f, "DediTrust", rules),
                        Choice("call.dedi_d5", "tunda", "Tunda pencairan", "Regu lapangan menunggu keputusan.", 0f, 6f, null, rules)
                    },
                    "call.dedi_d5.missed", 0f, 8f, rules),
                CreateCall("SO_Call_Sari_D5", "call.sari_d5", 5, 11, 0, "dr. Sari",
                    "Dokter RS darurat", "Pasien terakhir membutuhkan masker dan oksigen untuk melewati malam.",
                    new[] { "Kirim dukungan penuh.",
                        "Kirim sebagian persediaan.",
                        "Tolak permintaan terakhir." },
                    new[]
                    {
                        Choice("call.sari_d5", "penuh", "Kirim dukungan penuh", "dr. Sari mengonfirmasi bantuan diterima.", 0f, -5f, "BantuanRS_D5", rules),
                        Choice("call.sari_d5", "sebagian", "Kirim sebagian", "RS tetap harus membatasi pelayanan.", 0f, 2f, null, rules),
                        Choice("call.sari_d5", "tolak", "Tolak permintaan", "dr. Sari mengakhiri panggilan.", 0f, 8f, "RSDiabaikan", rules)
                    },
                    "call.sari_d5.missed", 0f, 8f, rules),
                CreateCall("SO_Call_FinalBudi_D5", "call.final_budi_d5", 5, 14, 0, "Budi Santoso",
                    "Perantara vendor", "Jalur keluar negeri sudah siap. Anda hanya perlu mengikutinya.",
                    new[] { "Ikuti rute pelarian yang disiapkan.",
                        "Tolak dan serahkan bukti." },
                    new[]
                    {
                        Choice("call.final_budi_d5", "kabur", "Ikuti rute pelarian", "Budi menunggu Anda di bandara.", 0f, 0f, "PelarianDipilih", rules),
                        Choice("call.final_budi_d5", "tolak", "Tolak pelarian", "Anda tetap berada di kantor sampai shift berakhir.", 0f, -2f, "BudiDitolak_D5", rules)
                    },
                    "call.final_d5.missed", 0f, 8f, rules, "call.final_d5",
                    new[] { "PelarianDisiapkan" }),
                CreateCall("SO_Call_FinalMaya_D5", "call.final_maya_d5", 5, 14, 0, "Maya",
                    "Jurnalis investigasi", "Saya siap menerima pengakuan Anda dan menyerahkan bukti kepada penyidik.",
                    new[] { "Akui apa yang terjadi dan serahkan bukti.",
                        "Tolak berbicara." },
                    new[]
                    {
                        Choice("call.final_maya_d5", "akui", "Akui dan serahkan bukti", "Maya menghubungi penyidik.", 0f, -8f, "Pengakuan", rules),
                        Choice("call.final_maya_d5", "tolak", "Tolak bicara", "Maya menerbitkan laporannya.", 0f, 5f, null, rules)
                    },
                    "call.final_d5.missed", 0f, 8f, rules, "call.final_d5",
                    null, new[] { "MayaSekutu", "BuktiRekaman" }, new[] { "PelarianDisiapkan" }),
                CreateCall("SO_Call_FinalHendra_D5", "call.final_hendra_d5", 5, 14, 0, "Pak Hendra",
                    "Auditor BPK", "Masih ada jalan untuk menyerahkan dokumen dan menjawab pemeriksaan secara resmi.",
                    new[] { "Bekerja sama dengan pemeriksaan.",
                        "Menolak kesepakatan." },
                    new[]
                    {
                        Choice("call.final_hendra_d5", "kooperatif", "Bekerja sama", "Pak Hendra mencatat kerja sama Anda.", 0f, -4f, "AuditKooperatif", rules),
                        Choice("call.final_hendra_d5", "tolak", "Menolak kesepakatan", "Pemeriksaan berlanjut tanpa perlindungan.", 0f, 6f, null, rules)
                    },
                    "call.final_d5.missed", 0f, 8f, rules, "call.final_d5",
                    null, null, new[] { "PelarianDisiapkan", "MayaSekutu", "BuktiRekaman" })
            };

            var day2Meeting = CreateMeeting(
                "SO_Meeting_D2", "meeting.rapat_d2", 2, 720, "Koordinasi Penanganan Asap",
                "Ruang 304", "Sekolah mulai diliburkan, warga mengungsi, dan kebutuhan operasi lapangan meningkat.",
                new[] { "Bu Ratna", "Pak Dedi", "Kepala Dinas" },
                new[] { "Tinjau dampak asap", "Tentukan prioritas operasi", "Catat instruksi secara resmi" },
                new[]
                {
                    MeetingChoice("meeting.rapat_d2", "lapangan", "Prioritaskan operasi lapangan", "Dedi meminta dana untuk regu pemadam.", 0f, -3f, "DediTrust", rules),
                    MeetingChoice("meeting.rapat_d2", "instruksi", "Ikuti arahan pencabutan segel", "Bu Ratna meminta dasar tertulis.", 4f, 6f, null, rules),
                    MeetingChoice("meeting.rapat_d2", "catat", "Tunda sampai ada dokumen resmi", "Keputusan dicatat untuk rapat berikutnya.", 0f, 1f, null, rules)
                },
                "Notulen dikirim bersama laporan realisasi.",
                "objective.missed.meeting");
            var day3Meeting = CreateMeeting(
                "SO_Meeting_D3", "meeting.rapat_d3", 3, 840, "Rapat Audit Internal",
                "Ruang 304", "Pak Hendra meminta kecocokan antara catatan anggaran dan log pemadaman.",
                new[] { "Pak Hendra", "Bu Ratna", "Kepala Dinas" },
                new[] { "Periksa log penerbangan", "Cocokkan kuitansi", "Tentukan tindak lanjut audit" },
                new[]
                {
                    MeetingChoice("meeting.rapat_d3", "buka_data", "Buka data lapangan", "Auditor mendapatkan dokumen pendukung.", 0f, -4f, "AuditKooperatif", rules),
                    MeetingChoice("meeting.rapat_d3", "tahan_data", "Tahan sebagian data", "Pemeriksaan tambahan dijadwalkan.", 0f, 6f, null, rules),
                    MeetingChoice("meeting.rapat_d3", "alihkan", "Alihkan tanggung jawab ke vendor", "Nama vendor masuk catatan pemeriksaan.", 6f, 4f, "KambingHitam", rules)
                },
                "Pak Hendra meminta salinan log operasi.",
                "objective.missed.meeting");
            var day4Meeting = CreateMeeting(
                "SO_Meeting_D4", "meeting.rapat_d4", 4, 690, "Penyerahan Berkas Pemeriksaan",
                "Ruang 304", "BPK meminta berkas lengkap setelah wawancara dan pemeriksaan awal.",
                new[] { "Bu Ratna", "Pak Hendra", "Staf Keuangan" },
                new[] { "Serahkan catatan realisasi", "Jelaskan selisih", "Konfirmasi daftar dokumen" },
                new[]
                {
                    MeetingChoice("meeting.rapat_d4", "lengkap", "Serahkan berkas lengkap", "Pak Hendra menandai daftar dokumen sebagai diterima.", 0f, -8f, "BPKKooperatif", rules),
                    MeetingChoice("meeting.rapat_d4", "selektif", "Serahkan secara selektif", "Auditor meminta pemeriksaan tambahan.", 0f, 12f, null, rules),
                    MeetingChoice("meeting.rapat_d4", "rapikan", "Ikuti instruksi untuk merapikan", "Bu Ratna meminta Anda bertanggung jawab atas perubahan.", 8f, 5f, null, rules)
                },
                "Daftar berkas yang diterima ditandatangani kedua pihak.",
                "objective.missed.meeting");
            var day5Meeting = CreateMeeting(
                "SO_Meeting_D5", "meeting.rapat_d5", 5, 900, "Rapat Penutupan Kampanye",
                "Ruang 304", "Alokasi akan dikunci pukul 16.00. Sisa dana dan laporan akhir menunggu keputusan.",
                new[] { "Bu Ratna", "Pak Dedi", "dr. Sari", "Pak Hendra" },
                new[] { "Tinjau kebutuhan terakhir", "Tentukan sisa dana", "Tutup catatan pemeriksaan" },
                new[]
                {
                    MeetingChoice("meeting.rapat_d5", "warga", "Prioritaskan kebutuhan warga", "Bantuan terakhir diarahkan ke lapangan.", 0f, -4f, "BantuanWarga_D5", rules),
                    MeetingChoice("meeting.rapat_d5", "kembalikan", "Kembalikan dana yang tidak terserap", "Sisa dana masuk ke kas negara.", -5f, -2f, "DanaDikembalikan", rules),
                    MeetingChoice("meeting.rapat_d5", "tutup", "Tutup pemeriksaan secepatnya", "Semua catatan yang belum selesai ikut dibekukan.", 5f, 4f, null, rules)
                },
                "Bu Ratna menutup rapat dan meminta tanda tangan laporan likuidasi.",
                "objective.missed.meeting");

            SetDayContent(2, day2Documents, day2Calls, day2Meeting);
            SetDayContent(3, day3Documents, day3Calls, day3Meeting);
            SetDayContent(4, day4Documents, day4Calls, day4Meeting);
            SetDayContent(5, day5Documents, day5Calls, day5Meeting);

            catalog.SetRules(rules);
            EditorUtility.SetDirty(catalog);
        }

        private static DocumentDefinition CreateDocument(
            string assetName,
            string id,
            string title,
            DocumentType type,
            string body,
            int amount,
            int availableMinute,
            string approveConsequence,
            float approveCorruption,
            float approveSuspicion,
            string approveFlag,
            string rejectConsequence,
            float rejectCorruption,
            float rejectSuspicion,
            string rejectFlag,
            List<MeterRule> rules)
        {
            var path = DocumentFolder + "/" + assetName + ".asset";
            var definition = AssetDatabase.LoadAssetAtPath<DocumentDefinition>(path);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<DocumentDefinition>();
                AssetDatabase.CreateAsset(definition, path);
            }

            var approveRule = id + ".approve";
            var rejectRule = id + ".reject";
            SetRule(rules, new MeterRule(approveRule, approveCorruption, approveSuspicion));
            SetRule(rules, new MeterRule(rejectRule, rejectCorruption, rejectSuspicion));
            definition.Configure(
                id,
                title,
                type,
                body,
                amount,
                approveRule,
                rejectRule,
                approveConsequence,
                rejectConsequence,
                availableMinute,
                approveFlag,
                rejectFlag);
            EditorUtility.SetDirty(definition);
            return definition;
        }

        private static PhoneCallDefinition CreateCall(
            string assetName,
            string id,
            int day,
            int hour,
            int minute,
            string callerName,
            string callerRole,
            string opening,
            string[] lines,
            CallChoice[] choices,
            string missedRule,
            float missedCorruption,
            float missedSuspicion,
            List<MeterRule> rules,
            string objectiveId = null,
            string[] requiredFlags = null,
            string[] requiredAnyFlags = null,
            string[] excludedFlags = null)
        {
            var path = CallFolder + "/" + assetName + ".asset";
            var definition = AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(path);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<PhoneCallDefinition>();
                AssetDatabase.CreateAsset(definition, path);
            }

            if (!string.IsNullOrEmpty(missedRule))
            {
                SetRule(rules, new MeterRule(missedRule, missedCorruption, missedSuspicion));
            }

            definition.Configure(
                id,
                day,
                hour,
                minute,
                callerName,
                callerRole,
                opening,
                lines,
                choices,
                missedRule,
                0,
                0,
                objectiveId,
                requiredFlags,
                requiredAnyFlags,
                excludedFlags);
            EditorUtility.SetDirty(definition);
            return definition;
        }

        private static CallChoice Choice(
            string callId,
            string choiceId,
            string label,
            string response,
            float corruption,
            float suspicion,
            string flagId,
            List<MeterRule> rules)
        {
            var ruleId = callId + "." + choiceId;
            SetRule(rules, new MeterRule(ruleId, corruption, suspicion));
            return new CallChoice(choiceId, label, ruleId, response, flagId);
        }

        private static MeetingDefinition CreateMeeting(
            string assetName,
            string id,
            int day,
            int startMinute,
            string title,
            string location,
            string context,
            string[] participants,
            string[] agenda,
            MeetingChoice[] choices,
            string closing,
            string missedRule)
        {
            var path = MeetingFolder + "/" + assetName + ".asset";
            var definition = AssetDatabase.LoadAssetAtPath<MeetingDefinition>(path);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<MeetingDefinition>();
                AssetDatabase.CreateAsset(definition, path);
            }

            definition.Configure(
                id,
                day,
                startMinute,
                title,
                location,
                context,
                participants,
                agenda,
                choices,
                closing,
                missedRule);
            EditorUtility.SetDirty(definition);
            return definition;
        }

        private static MeetingChoice MeetingChoice(
            string meetingId,
            string choiceId,
            string label,
            string detail,
            float corruption,
            float suspicion,
            string flagId,
            List<MeterRule> rules)
        {
            var ruleId = meetingId + "." + choiceId;
            SetRule(rules, new MeterRule(ruleId, corruption, suspicion));
            return new MeetingChoice(choiceId, label, detail, ruleId, detail, flagId);
        }

        private static void SetDayContent(
            int day,
            DocumentDefinition[] documents,
            PhoneCallDefinition[] calls,
            MeetingDefinition meeting)
        {
            var path = DayPath(day);
            var config = AssetDatabase.LoadAssetAtPath<DayConfig>(path);
            if (config == null)
            {
                Debug.LogError("Missing day config: " + path);
                return;
            }

            config.Configure(
                config.Day,
                config.Subtitle,
                config.HotspotCount,
                config.AirQuality,
                new List<ObjectiveDefinition>(config.Objectives).ToArray(),
                config.ReportOpenMinute,
                meeting,
                documents,
                calls,
                new List<HotspotRegionData>(config.HotspotRegions).ToArray());
            EditorUtility.SetDirty(config);
        }

        private static void SetRule(List<MeterRule> rules, MeterRule replacement)
        {
            for (var i = 0; i < rules.Count; i++)
            {
                if (string.Equals(rules[i].id, replacement.id, StringComparison.Ordinal))
                {
                    rules[i] = replacement;
                    return;
                }
            }

            rules.Add(replacement);
        }

        private static void UpdateHotspotData()
        {
            for (var day = 1; day <= 5; day++)
            {
                var config = AssetDatabase.LoadAssetAtPath<DayConfig>(DayPath(day));
                if (config == null)
                {
                    Debug.LogError("Missing day config: " + DayPath(day));
                    continue;
                }

                config.SetHotspotRegions(CreateHotspotRegions(day));
                EditorUtility.SetDirty(config);
            }
        }

        private static HotspotRegionData[] CreateHotspotRegions(int day)
        {
            var ids = new[] { "palangka", "pulang_pisau", "kapuas", "kotim", "barito_selatan", "katingan", "gunung_mas", "barito_timur" };
            var names = new[]
            {
                "Kota Palangka Raya", "Kab. Pulang Pisau", "Kab. Kapuas", "Kab. Kotawaringin Timur",
                "Kab. Barito Selatan", "Kab. Katingan", "Kab. Gunung Mas", "Kab. Barito Timur"
            };
            var positions = new[]
            {
                new Vector2(0.52f, 0.45f), new Vector2(0.56f, 0.37f), new Vector2(0.49f, 0.30f),
                new Vector2(0.65f, 0.44f), new Vector2(0.55f, 0.55f), new Vector2(0.44f, 0.50f),
                new Vector2(0.58f, 0.62f), new Vector2(0.67f, 0.55f)
            };
            var countsByDay = new[]
            {
                new[] { 3, 5, 2, 2, 0, 0, 0, 0 },
                new[] { 4, 5, 3, 2, 2, 1, 1, 0 },
                new[] { 6, 7, 5, 3, 2, 1, 1, 1 },
                new[] { 8, 9, 6, 4, 3, 2, 1, 1 },
                new[] { 10, 11, 7, 5, 3, 2, 2, 1 }
            };
            var intensitiesByDay = new[]
            {
                new[] { 3, 5, 4, 2, 1, 2, 1, 0 },
                new[] { 4, 5, 4, 3, 2, 3, 2, 1 },
                new[] { 5, 5, 5, 4, 3, 3, 2, 2 },
                new[] { 5, 5, 5, 4, 4, 3, 3, 2 },
                new[] { 5, 5, 5, 5, 4, 4, 3, 3 }
            };
            var pm25ByDay = new[]
            {
                new[] { 78, 152, 82, 45, 60, 55, 50, 40 },
                new[] { 86, 171, 94, 58, 77, 69, 62, 54 },
                new[] { 124, 228, 156, 110, 112, 92, 81, 73 },
                new[] { 168, 280, 204, 150, 144, 122, 116, 95 },
                new[] { 224, 336, 263, 205, 186, 170, 152, 136 }
            };
            var dayIndex = Mathf.Clamp(day, 1, 5) - 1;
            var regions = new HotspotRegionData[ids.Length];

            for (var i = 0; i < regions.Length; i++)
            {
                var count = countsByDay[dayIndex][i];
                var intensity = intensitiesByDay[dayIndex][i];
                var regionStatus = intensity >= 5
                    ? (ids[i] == "pulang_pisau" ? "KRITIS / GAMBUT" : "KRITIS")
                    : intensity >= 3 ? "WASPADA" : "PANTAU";
                var region = new HotspotRegionData();
                region.Configure(
                    ids[i],
                    names[i],
                    "Kalimantan Tengah",
                    positions[i],
                    count,
                    intensity,
                    pm25ByDay[dayIndex][i],
                    i % 2 == 0 ? "Tenggara " + (8 + dayIndex * 2) + " km/j" : "Timur " + (6 + dayIndex * 2) + " km/j",
                    regionStatus,
                    count == 0 ? "0" : "+" + Mathf.Clamp(dayIndex + intensity - 2, 1, 5),
                    count * 12_000_000L);
                regions[i] = region;
            }

            return regions;
        }

        private static void CreateInvestigation()
        {
            EnsureFolder("Assets/_Project/Data", "Investigations");
            var path = InvestigationFolder + "/PoliceInspector.asset";
            if (AssetDatabase.LoadAssetAtPath<InvestigationDefinition>(path) != null)
            {
                return;
            }

            var definition = ScriptableObject.CreateInstance<InvestigationDefinition>();
            definition.Configure(
                "police.inspector",
                "Inspektur Baskara",
                "Inspektorat Kepolisian",
                "Saya tidak datang untuk minum kopi. Ada selisih angka di berkas Anda, dan saya ingin mendengarnya langsung.",
                new[]
                {
                    Question("q.damkar", "Mengapa alokasi damkar dipotong pada hari pertama?", new[]
                    {
                        Answer("q.damkar.benar", "Saya menaikkan alokasi darurat, bukan memotongnya.", -4f, false, "Inspektur mencatat jawaban Anda."),
                        Answer("q.damkar.aman", "Itu keputusan pimpinan, saya hanya menjalankan.", 2f, false, "Inspektur menatap Anda lebih lama."),
                        Answer("q.damkar.fatal", "Bukan wewenang saya. Cari orang lain.", 0f, true, "Inspektur memberi kode kepada petugas di pintu.")
                    }),
                    Question("q.kuitansi", "Kuitansi CV Cahaya Logistik tidak cocok dengan barang yang diterima. Jelaskan.", new[]
                    {
                        Answer("q.kuitansi.benar", "Saya menolak kuitansi itu dan mencatatnya di laporan.", -4f, false, "Inspektur membandingkan catatan Anda."),
                        Answer("q.kuitansi.aman", "Ada kekeliruan administrasi, akan saya perbaiki.", 2f, false, "Inspektur mengangguk pelan."),
                        Answer("q.kuitansi.fatal", "Anda tidak punya bukti untuk menuduh saya.", 0f, true, "Inspektur mengeluarkan surat perintah.")
                    }),
                    Question("q.koper", "Ada laporan koper berisi uang yang berpindah tangan di ruang Anda.", new[]
                    {
                        Answer("q.koper.benar", "Saya menolak dan melaporkan tawaran itu.", -4f, false, "Inspektur mencatat nama saksi."),
                        Answer("q.koper.aman", "Saya tidak melihat koper apa pun.", 2f, false, "Inspektur menyipitkan mata."),
                        Answer("q.koper.fatal", "Itu urusan pribadi, bukan urusan Anda.", 0f, true, "Inspektur memberi isyarat kepada petugas.")
                    }),
                    Question("q.segel", "Segel lahan dibuka tanpa izin. Siapa yang memerintahkan?", new[]
                    {
                        Answer("q.segel.benar", "Saya menolak permintaan itu dan meneruskannya ke atasan.", -4f, false, "Inspektur menutup buku catatan."),
                        Answer("q.segel.aman", "Saya hanya menerima laporan, tidak memerintahkan.", 2f, false, "Inspektur menulis sesuatu yang panjang."),
                        Answer("q.segel.fatal", "Semua orang di sini melakukan hal yang sama.", 0f, true, "Inspektur memerintahkan penangkapan.")
                    })
                },
                70f,
                1,
                4,
                9,
                true);

            AssetDatabase.CreateAsset(definition, path);
            EditorUtility.SetDirty(definition);
        }

        private static string DayPath(int day)
        {
            return DayFolder + "/SO_Day_0" + day + ".asset";
        }

        private static void EnsureFolder(string parent, string child)
        {
            var path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static ObjectiveDefinition Objective(
            string id,
            string title,
            ObjectiveKind kind,
            string target,
            long amount,
            int count,
            string missedRule,
            int minute,
            int order,
            bool optional = false,
            bool hidden = false)
        {
            var objective = new ObjectiveDefinition();
            objective.Configure(id, title, kind, target, amount, count, optional, hidden, missedRule, minute, order);
            return objective;
        }

        private static InvestigationQuestion Question(string id, string text, InvestigationAnswer[] answers)
        {
            var question = new InvestigationQuestion();
            question.Configure(id, text, answers);
            return question;
        }

        private static InvestigationAnswer Answer(string id, string text, float delta, bool arrests, string reaction)
        {
            var answer = new InvestigationAnswer();
            answer.Configure(id, text, delta, arrests, reaction);
            return answer;
        }
    }
}
