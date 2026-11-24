using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Documents.Editor;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Interaction;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using FiveDaysOfHaze.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FiveDaysOfHaze.Editor
{
    public static class StreamBWeek2ContentSetup
    {
        private const string DocumentFolder = "Assets/_Project/Data/Documents";
        private const string CallFolder = "Assets/_Project/Data/Calls";
        private const string MeetingFolder = "Assets/_Project/Data/Meetings";
        private const string DayFolder = "Assets/_Project/Data/Days";
        private const string EndingFolder = "Assets/_Project/Data/Endings";
        private const string MeterConfigPath = "Assets/_Project/Data/Config/MeterConfig.asset";
        private const string ScenePath = "Assets/_Project/Scenes/Office.unity";

        [MenuItem("FiveDaysOfHaze/Setup/Create Stream B Day 2-5 Content")]
        public static void CreateAndWireAll()
        {
            EnsureFolders();
            EnsureMeterRules();
            PatchDay1CallMissedRules();

            var docsD2 = CreateDay2Documents();
            var docsD3 = CreateDay3Documents();
            var docsD4 = CreateDay4Documents();
            var docsD5 = CreateDay5Documents();

            var callsD2 = CreateDay2Calls();
            var callsD3 = CreateDay3Calls();
            var callsD4 = CreateDay4Calls();
            var callsD5 = CreateDay5Calls();

            var meetD2 = CreateMeetingD2();
            var meetD3 = CreateMeetingD3();
            var meetD4 = CreateMeetingD4();
            var meetD5 = CreateMeetingD5();

            WireDay(2, meetD2, docsD2, callsD2);
            WireDay(3, meetD3, docsD3, callsD3);
            WireDay(4, meetD4, docsD4, callsD4);
            WireDay(5, meetD5, docsD5, callsD5);

            var endings = CreateEndings();

            WireOfficeScene(endings);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            ValidateAndLog();
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(EndingFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Data", "Endings");
            }
        }

        private static void EnsureMeterRules()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<MeterRuleCatalog>(MeterConfigPath);
            if (catalog == null)
            {
                Debug.LogError("MeterConfig.asset not found at " + MeterConfigPath);
                return;
            }

            var merged = new List<MeterRule>(catalog.Rules);
            var indexById = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = 0; i < merged.Count; i++)
            {
                if (!string.IsNullOrEmpty(merged[i].id) && !indexById.ContainsKey(merged[i].id))
                {
                    indexById.Add(merged[i].id, i);
                }
            }

            MeterRule[] streamBRules =
            {
                // Day 2 Documents
                new MeterRule("doc.memo_d2.approve", 12f, 10f),
                new MeterRule("doc.memo_d2.reject", 0f, -4f),
                new MeterRule("doc.fleet_d2.approve", 8f, 5f),
                new MeterRule("doc.fleet_d2.reject", 0f, -2f),
                new MeterRule("doc.masker_d2.approve", 0f, -2f),
                new MeterRule("doc.masker_d2.reject", 0f, 5f),
                new MeterRule("doc.evakuasi_d2.approve", 0f, -3f),
                new MeterRule("doc.evakuasi_d2.reject", 0f, 7f),

                // Day 3 Documents
                new MeterRule("doc.rs_oxygen_d3.approve", 0f, -4f),
                new MeterRule("doc.rs_oxygen_d3.reject", 0f, 8f),
                new MeterRule("doc.audit_d3.approve", 0f, -4f),
                new MeterRule("doc.audit_d3.reject", 0f, 9f),
                new MeterRule("doc.kuitansi_d3.approve", 18f, 11f),
                new MeterRule("doc.kuitansi_d3.reject", 0f, -3f),
                new MeterRule("doc.kambing_hitam_d3.approve", 8f, -8f),
                new MeterRule("doc.kambing_hitam_d3.reject", 0f, 4f),

                // Day 4 Documents
                new MeterRule("doc.bpk_d4.approve", 0f, -6f),
                new MeterRule("doc.bpk_d4.reject", 0f, 12f),
                new MeterRule("doc.memo_pimpinan_d4.approve", 8f, 6f),
                new MeterRule("doc.memo_pimpinan_d4.reject", 0f, 2f),
                new MeterRule("doc.kuitansi_besar_d4.approve", 22f, 14f),
                new MeterRule("doc.kuitansi_besar_d4.reject", 0f, -5f),
                new MeterRule("doc.rekonsiliasi_d4.approve", 10f, 10f),
                new MeterRule("doc.rekonsiliasi_d4.reject", 0f, -8f),

                // Day 5 Documents
                new MeterRule("doc.darurat_akhir_d5.approve", 0f, -4f),
                new MeterRule("doc.darurat_akhir_d5.reject", 0f, 10f),
                new MeterRule("doc.likuidasi_d5.approve", 0f, -3f),
                new MeterRule("doc.likuidasi_d5.reject", 6f, 8f),
                new MeterRule("doc.tutup_audit_d5.approve", 5f, -6f),
                new MeterRule("doc.tutup_audit_d5.reject", 0f, 3f),
                new MeterRule("doc.pengembalian_d5.approve", -15f, -5f),
                new MeterRule("doc.pengembalian_d5.reject", 0f, 4f),

                // Day 2 Calls
                new MeterRule("call.maya_d2.transparent", 0f, -3f),
                new MeterRule("call.maya_d2.defensive", 0f, 5f),
                new MeterRule("call.maya_d2.hangup", 0f, 8f),
                new MeterRule("call.maya_d2.missed", 0f, 7f),
                new MeterRule("call.dedi_d2.reroute", 0f, -2f),
                new MeterRule("call.dedi_d2.hold", 0f, 5f),
                new MeterRule("call.dedi_d2.missed", 0f, 6f),
                new MeterRule("call.budi_d2.accept", 15f, 8f),
                new MeterRule("call.budi_d2.reject", 0f, 2f),
                new MeterRule("call.budi_d2.record", 0f, -2f),
                new MeterRule("call.budi_d2.missed", 0f, 2f),

                // Day 3 Calls
                new MeterRule("call.sari_d3.full", 0f, -5f),
                new MeterRule("call.sari_d3.partial", 0f, 2f),
                new MeterRule("call.sari_d3.reject", 0f, 10f),
                new MeterRule("call.sari_d3.missed", 0f, 8f),
                new MeterRule("call.hendra_d3.coop", 0f, -5f),
                new MeterRule("call.hendra_d3.defensive", 0f, 7f),
                new MeterRule("call.hendra_d3.bribe", 6f, 10f),
                new MeterRule("call.hendra_d3.missed", 0f, 9f),
                new MeterRule("call.budi_d3.accept", 16f, 9f),
                new MeterRule("call.budi_d3.cut", 0f, 3f),
                new MeterRule("call.budi_d3.missed", 0f, 3f),

                // Day 4 Calls
                new MeterRule("call.maya_d4.honest", 0f, -10f),
                new MeterRule("call.maya_d4.silent", 0f, 10f),
                new MeterRule("call.maya_d4.threaten", 0f, 16f),
                new MeterRule("call.maya_d4.missed", 0f, 11f),
                new MeterRule("call.dedi_d4.deploy", 0f, -4f),
                new MeterRule("call.dedi_d4.delay", 0f, 6f),
                new MeterRule("call.dedi_d4.missed", 0f, 7f),
                new MeterRule("call.ratna_d4.honest", 0f, -6f),
                new MeterRule("call.ratna_d4.lie", 0f, 7f),
                new MeterRule("call.ratna_d4.scold", 0f, 10f),
                new MeterRule("call.ratna_d4.missed", 0f, 6f),

                // Day 5 Calls
                new MeterRule("call.dedi_d5.release", 0f, -4f),
                new MeterRule("call.dedi_d5.hold", 0f, 5f),
                new MeterRule("call.dedi_d5.missed", 0f, 6f),
                new MeterRule("call.sari_d5.approve", 0f, -3f),
                new MeterRule("call.sari_d5.reject", 0f, 8f),
                new MeterRule("call.sari_d5.missed", 0f, 6f),
                new MeterRule("call.maya_d5.confess", 0f, -10f),
                new MeterRule("call.maya_d5.flee", 16f, 10f),
                new MeterRule("call.maya_d5.neutral", 0f, 2f),
                new MeterRule("call.maya_d5.missed", 0f, 8f),

                // Meetings Days 2-5
                new MeterRule("meeting.rapat_d2.focus", 0f, -3f),
                new MeterRule("meeting.rapat_d2.cover", 6f, 5f),
                new MeterRule("meeting.rapat_d2.delay", 0f, 2f),
                new MeterRule("meeting.rapat_d3.prioritize_health", 0f, -4f),
                new MeterRule("meeting.rapat_d3.split", 0f, 3f),
                new MeterRule("meeting.rapat_d3.vendor", 8f, 6f),
                new MeterRule("meeting.rapat_d4.audit_open", 0f, -5f),
                new MeterRule("meeting.rapat_d4.restrict", 0f, 6f),
                new MeterRule("meeting.rapat_d4.delay", 0f, 3f),
                new MeterRule("meeting.rapat_d5.accountable", 0f, -5f),
                new MeterRule("meeting.rapat_d5.close_fast", 5f, 4f),
                new MeterRule("meeting.rapat_d5.defer", 0f, 3f),

                // Day 1 Missed Call & Consequence Rules
                new MeterRule("call.budi_d1.missed", 0f, 2f),
                new MeterRule("report.honest", 0f, -2f),
                new MeterRule("report.deviation.minor", 0f, 4f),
                new MeterRule("report.deviation.major", 0f, 9f),
                new MeterRule("consequence.koper.exposed", 0f, 5f),
                new MeterRule("consequence.segel.fallout", 0f, 6f)
            };

            foreach (var rule in streamBRules)
            {
                if (indexById.TryGetValue(rule.id, out var existingIndex))
                {
                    merged[existingIndex] = rule;
                }
                else
                {
                    indexById.Add(rule.id, merged.Count);
                    merged.Add(rule);
                }
            }

            catalog.SetRules(merged);
            EditorUtility.SetDirty(catalog);
        }

        private static DocumentDefinition[] CreateDay2Documents()
        {
            return new[]
            {
                UpsertDocument(
                    "SO_Document_SealRevocation_D2.asset",
                    "doc.memo_d2",
                    "Memo Pencabutan Segel Lahan Konsesi",
                    DocumentType.SealRevocation,
                    "Dari: Biro Hukum & Perizinan.\nPerihal: Permohonan pencabutan sementara segel pengawasan pada Blok B-04 PT Mega Sawit Nusantara untuk akses alat berat pemadam.",
                    0,
                    "doc.memo_d2.approve",
                    "doc.memo_d2.reject",
                    "Segel lahan konsesi dicabut. PT Mega Sawit mencatat jasa baik Anda, namun tim pengawas mempertanyakan dasar hukumnya.",
                    "Permohonan pencabutan segel ditolak. Konsesi tetap dalam status penyidikan.",
                    570,
                    "SealRevoked_D2",
                    null),
                UpsertDocument(
                    "SO_Document_OldFleetReceipt_D2.asset",
                    "doc.fleet_d2",
                    "Kuitansi Sewa Armada Water Bombing",
                    DocumentType.Receipt,
                    "Dari: PT Nusantara Dirgantara.\nPerihal: Tagihan sewa 3 helikopter water bombing senilai Rp 640.000.000. Catatan teknis menyebut dua unit sedang dalam perbaikan berkala.",
                    640000000,
                    "doc.fleet_d2.approve",
                    "doc.fleet_d2.reject",
                    "Pembayaran armada usang disetujui. Sebagian komisi sewa dicairkan di luar pos resmi.",
                    "Kuitansi armada tidak layak dikembalikan untuk penggantian unit operasional.",
                    630),
                UpsertDocument(
                    "SO_Document_N95Mask_D2.asset",
                    "doc.masker_d2",
                    "Pengajuan Tambahan 10.000 Masker N95",
                    DocumentType.EmergencyRequest,
                    "Dari: Dinas Kesehatan Provinsi.\nPerihal: Sekolah di Palangka Raya dan Pulang Pisau diliburkan akibat indeks PM2.5 meningkat. Diperlukan 10.000 masker respirator dan obat tetes mata.",
                    180000000,
                    "doc.masker_d2.approve",
                    "doc.masker_d2.reject",
                    "Distribusi masker tahap dua disetujui untuk posko sekolah dan pengungsian warga.",
                    "Pengajuan masker warga ditolak. Keluhan sesak napas warga meningkat di posko.",
                    780,
                    "MaskerFunded_D2",
                    null),
                UpsertDocument(
                    "SO_Document_Evacuation_D2.asset",
                    "doc.evakuasi_d2",
                    "Surat Permohonan Evakuasi Warga Terdampak",
                    DocumentType.EmergencyRequest,
                    "Dari: BPBD Kabupaten Pulang Pisau.\nPerihal: Permintaan dana sewa truk dan tenda darurat untuk memindahkan 180 kepala keluarga dari dua desa yang dikepung asap pekat.",
                    220000000,
                    "doc.evakuasi_d2.approve",
                    "doc.evakuasi_d2.reject",
                    "Anggaran evakuasi dicairkan. Warga rentan dipindahkan ke posko aman.",
                    "Permohonan evakuasi ditolak. Relawan melaporkan keterbatasan kendaraan lapangan.",
                    870)
            };
        }

        private static DocumentDefinition[] CreateDay3Documents()
        {
            return new[]
            {
                UpsertDocument(
                    "SO_Document_RsOxygen_D3.asset",
                    "doc.rs_oxygen_d3",
                    "Permohonan Oksigen Darurat Tahap II RSUD",
                    DocumentType.EmergencyRequest,
                    "Dari: dr. Sari (IGD RS Darurat ISPA).\nPerihal: Pasien anak dan lansia bertambah. Dibutuhkan 80 tabung oksigen medis serta nebulizer segera sebelum persediaan habis malam ini.",
                    320000000,
                    "doc.rs_oxygen_d3.approve",
                    "doc.rs_oxygen_d3.reject",
                    "Pasokan oksigen RS Darurat dikirim sore ini. Tekanan medis di IGD mereda.",
                    "Pengadaan oksigen ditolak. RS Darurat kehabisan cadangan untuk pasien sesak berat.",
                    570,
                    null,
                    "RSDiabaikan"),
                UpsertDocument(
                    "SO_Document_AuditInternal_D3.asset",
                    "doc.audit_d3",
                    "Surat Klarifikasi Audit Internal BPK",
                    DocumentType.Memo,
                    "Dari: Tim Pemeriksa Awal BPKAD & BPK.\nPerihal: Permintaan klarifikasi tertulis atas lonjakan pengeluaran logistik serta ketidaksesuaian nomor seri armada hari 1 dan 2.",
                    0,
                    "doc.audit_d3.approve",
                    "doc.audit_d3.reject",
                    "Klarifikasi dikirim lengkap beserta lampiran rekapitulasi anggaran resmi.",
                    "Permintaan klarifikasi diabaikan. Auditor mencatat penolakan administratif.",
                    630,
                    "AuditKooperatif",
                    null),
                UpsertDocument(
                    "SO_Document_FakeWaterBombing_D3.asset",
                    "doc.kuitansi_d3",
                    "Kuitansi Sorti Water Bombing Sektor C",
                    DocumentType.Receipt,
                    "Dari: Konsorsium Udara Borneo.\nPerihal: Klaim pembayaran 4 sorti pemadaman udara senilai Rp 1.200.000.000. Log radar BMKG tidak mencatat penerbangan pada jam yang tertera.",
                    1200000000,
                    "doc.kuitansi_d3.approve",
                    "doc.kuitansi_d3.reject",
                    "Kuitansi sorti fiktif disahkan. Aliran dana bernilai besar masuk ke rekening rekanan.",
                    "Klaim sorti tanpa bukti radar ditolak dan dikembalikan ke bagian verifikasi.",
                    780),
                UpsertDocument(
                    "SO_Document_Scapegoat_D3.asset",
                    "doc.kambing_hitam_d3",
                    "Berita Acara Pelimpahan Kasus CV Cahaya",
                    DocumentType.Memo,
                    "Dari: Biro Pengawasan Pengadaan.\nPerihal: Opsi melimpahkan seluruh temuan selisih harga kepada CV Cahaya Logistik agar berkas pemeriksaan di dinas segera ditutup.",
                    0,
                    "doc.kambing_hitam_d3.approve",
                    "doc.kambing_hitam_d3.reject",
                    "CV Cahaya Logistik ditetapkan sebagai pihak bertanggung jawab tunggal. Sorotan sementara bergeser.",
                    "Pelimpahan sepihak ditolak. Pemeriksaan tetap mengarah ke struktur pengadaan pusat.",
                    870,
                    "KambingHitam",
                    "VendorSelamat")
            };
        }

        private static DocumentDefinition[] CreateDay4Documents()
        {
            return new[]
            {
                UpsertDocument(
                    "SO_Document_BpkAudit_D4.asset",
                    "doc.bpk_d4",
                    "Surat Perintah Penyerahan Berkas BPK",
                    DocumentType.Memo,
                    "Dari: Tim Pemeriksaan Khusus BPK.\nPerihal: Wajib menyerahkan seluruh bundel kuitansi asli, nota dinas, dan notulen rapat sejak hari pertama paling lambat sore ini.",
                    0,
                    "doc.bpk_d4.approve",
                    "doc.bpk_d4.reject",
                    "Seluruh bundel asli diserahkan secara resmi kepada tim pemeriksa BPK.",
                    "Penyerahan berkas ditunda dengan alasan masih direkapitulasi. Kecurigaan naik tajam.",
                    570,
                    "AuditKooperatif",
                    null),
                UpsertDocument(
                    "SO_Document_BossMemo_D4.asset",
                    "doc.memo_pimpinan_d4",
                    "Nota Dinas Pimpinan Penyesuaian Administrasi",
                    DocumentType.Memo,
                    "Dari: Sekretariat Kepala Dinas.\nPerihal: Instruksi internal agar menyelaraskan redaksi laporan pengeluaran tahap 1-3 supaya tidak memicu polemik media menjelang penutupan pekan.",
                    0,
                    "doc.memo_pimpinan_d4.approve",
                    "doc.memo_pimpinan_d4.reject",
                    "Nota penyesuaian dijalankan. Angka laporan terlihat rapi di permukaan, namun berisiko saat audit fisik.",
                    "Instruksi penyesuaian ditolak dengan alasan menjaga akurasi data lapangan.",
                    630),
                UpsertDocument(
                    "SO_Document_FinalReceipt_D4.asset",
                    "doc.kuitansi_besar_d4",
                    "Klaim Akhir Pengadaan Logistik Terpadu",
                    DocumentType.Receipt,
                    "Dari: PT Mega Sawit Nusantara & Rekanan.\nPerihal: Pencairan sisa kontrak pengadaan terpadu sebesar Rp 2.000.000.000 atas pos yang belum terserap di lapangan.",
                    2000000000,
                    "doc.kuitansi_besar_d4.approve",
                    "doc.kuitansi_besar_d4.reject",
                    "Pencairan Rp 2 Miliar ditandatangani. Porsi besar dialihkan sebagai komisi penutupan.",
                    "Klaim pencairan bernilai Rp 2 Miliar dibatalkan karena tidak memiliki bukti serah terima.",
                    780),
                UpsertDocument(
                    "SO_Document_Reconciliation_D4.asset",
                    "doc.rekonsiliasi_d4",
                    "Berita Acara Rekonsiliasi Selisih Kas",
                    DocumentType.Memo,
                    "Dari: Subbagian Verifikasi Keuangan.\nPerihal: Ditemukan selisih kas senilai Rp 450.000.000 antara laporan transfer posko dan bukti fisik di meja. Perlu pengesahan penyesuaian.",
                    450000000,
                    "doc.rekonsiliasi_d4.approve",
                    "doc.rekonsiliasi_d4.reject",
                    "Berita acara penutup selisih disahkan. Jejak angka tersamarkan namun tetap dicurigai inspektorat.",
                    "Penutupan paksa ditolak; selisih dicatat apa adanya untuk audit terbuka.",
                    870)
            };
        }

        private static DocumentDefinition[] CreateDay5Documents()
        {
            return new[]
            {
                UpsertDocument(
                    "SO_Document_FinalEmergency_D5.asset",
                    "doc.darurat_akhir_d5",
                    "Permohonan Bantuan Akhir Tim Damkar",
                    DocumentType.EmergencyRequest,
                    "Dari: Posko Terpadu Sektor A & Pulang Pisau.\nPerihal: Permintaan dana terakhir Rp 500.000.000 untuk memadamkan bara gambut tersisa sebelum angin kering akhir pekan tiba.",
                    500000000,
                    "doc.darurat_akhir_d5.approve",
                    "doc.darurat_akhir_d5.reject",
                    "Dana operasi terakhir disalurkan. Tim darat dan udara bergerak memutus sebaran bara.",
                    "Permohonan akhir ditolak. Sebagian sektor gambut dibiarkan membara melewati batas pekan.",
                    570),
                UpsertDocument(
                    "SO_Document_FinalLiquidation_D5.asset",
                    "doc.likuidasi_d5",
                    "Laporan Likuidasi Anggaran 5 Hari",
                    DocumentType.Memo,
                    "Dari: Bendahara Pengeluaran BTT.\nPerihal: Rekapitulasi akhir seluruh pencairan dana darurat karhutla dari Senin hingga Jumat untuk diserahkan kepada Gubernur dan BPKAD.",
                    0,
                    "doc.likuidasi_d5.approve",
                    "doc.likuidasi_d5.reject",
                    "Laporan likuidasi akhir ditandatangani sesuai daftar realisasi harian.",
                    "Pengesahan laporan akhir ditolak untuk koreksi ulang sebelum penutupan shift.",
                    630),
                UpsertDocument(
                    "SO_Document_AuditClosure_D5.asset",
                    "doc.tutup_audit_d5",
                    "Memo Penutupan Berkas Pengawasan",
                    DocumentType.Memo,
                    "Dari: Koordinator Administrasi Darurat.\nPerihal: Draft surat pernyataan bahwa seluruh pengadaan pekan darurat telah sesuai prosedur dan layak ditutup tanpa adendum.",
                    0,
                    "doc.tutup_audit_d5.approve",
                    "doc.tutup_audit_d5.reject",
                    "Memo penutupan diteken. Catatan resmi menyatakan administrasi pekan darurat rampung.",
                    "Memo penutupan ditolak agar temuan tetap terbuka untuk pemeriksaan lanjutan.",
                    810),
                UpsertDocument(
                    "SO_Document_RefundTreasury_D5.asset",
                    "doc.pengembalian_d5",
                    "Surat Setoran Pengembalian Sisa Kas Negara",
                    DocumentType.Receipt,
                    "Dari: BPKAD Provinsi Kalimantan Tengah.\nPerihal: Formulir penyetoran kembali sisa anggaran Rp 750.000.000 serta dana titipan ke rekening Kas Umum Daerah sebelum pukul 17:00 WIB.",
                    750000000,
                    "doc.pengembalian_d5.approve",
                    "doc.pengembalian_d5.reject",
                    "Dana sisa disetorkan kembali ke kas daerah. Beban dugaan penyelewengan berkurang.",
                    "Penyetoran sisa kas ditolak. Dana tetap bertahan di pos internal.",
                    870)
            };
        }

        private static PhoneCallDefinition[] CreateDay2Calls()
        {
            return new[]
            {
                UpsertCall(
                    "SO_Call_Maya_D2.asset",
                    "call.maya_d2",
                    2,
                    11,
                    20,
                    "Maya Putri",
                    "Jurnalis Investigasi",
                    "Selamat siang Pak Arya. Saya Maya dari Redaksi Borneo. Warga mengeluhkan asap menebal sementara ada rumor segel lahan konsesi akan dibuka.",
                    new[]
                    {
                        "Kami mendapat salinan foto udara titik api di sekitar Blok B-04. Bagaimana sikap resmi Bapak?",
                        "Jawaban Bapak akan kami muat di edisi sore nanti."
                    },
                    new[]
                    {
                        new CallChoice("transparent", "Jawab transparan & tegaskan prosedur", "call.maya_d2.transparent", "Semua penyaluran dana darurat terbuka dan segel pelanggar tidak kami kompromikan.", "MayaTrust"),
                        new CallChoice("defensive", "Jawab normatif & hindari detail", "call.maya_d2.defensive", "Proses lapangan masih berjalan, kami belum bisa memberi rincian pos anggaran.", string.Empty),
                        new CallChoice("hangup", "Tutup telepon sepihak", "call.maya_d2.hangup", "Maaf, saya sedang sibuk rapat darurat.", string.Empty)
                    },
                    "call.maya_d2.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Dedi_D2.asset",
                    "call.dedi_d2",
                    2,
                    13,
                    10,
                    "Pak Dedi",
                    "Komandan Lapangan Damkar",
                    "Pak Arya, sektor B di Pulang Pisau apinya merembet ke dua desa! Pompa air di posko lama mati dua unit.",
                    new[]
                    {
                        "Angin siang ini kencang ke arah pemukiman. Kami butuh dukungan secepatnya sebelum sore."
                    },
                    new[]
                    {
                        new CallChoice("reroute", "Kirim dukungan & prioritas cepat", "call.dedi_d2.reroute", "Siap Pak Dedi, saya dorong realokasi logistik dan masker hari ini.", "DediTrust"),
                        new CallChoice("hold", "Minta tim bertahan seadanya", "call.dedi_d2.hold", "Bertahan dulu dengan armada yang ada sampai evaluasi sore nanti.", string.Empty)
                    },
                    "call.dedi_d2.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Budi_D2.asset",
                    "call.budi_d2",
                    2,
                    15,
                    10,
                    "Budi Santoso",
                    "PT Mega Sawit Nusantara",
                    "Sore Pak Arya. Kurir kami sudah siapkan koper apresiasi Rp 500 juta agar memo pencabutan segel Blok B-04 dan sewa helikopter berjalan mulus.",
                    new[]
                    {
                        "Semua pihak aman, cukup tanda tangani memo yang ada di meja Bapak."
                    },
                    new[]
                    {
                        new CallChoice("accept", "Terima koper dan kerja sama", "call.budi_d2.accept", "Baik, titipkan saja ke ruang saya nanti sore.", "KoperDiterima"),
                        new CallChoice("reject", "Tolak tegas tawaran", "call.budi_d2.reject", "Saya tidak menerima koper apa pun. Jalankan aturan sesuai ketentuan.", "BudiRejected_D2"),
                        new CallChoice("record", "Rekam percakapan sebagai bukti", "call.budi_d2.record", "Tolong ulangi maksud Anda barusan? Percakapan ini sudah tercatat.", "BuktiRekaman")
                    },
                    "call.budi_d2.missed",
                    3,
                    30)
            };
        }

        private static PhoneCallDefinition[] CreateDay3Calls()
        {
            return new[]
            {
                UpsertCall(
                    "SO_Call_Sari_D3.asset",
                    "call.sari_d3",
                    3,
                    9,
                    50,
                    "dr. Sari",
                    "Kepala IGD RS Darurat ISPA",
                    "Pak Arya, maaf mendesak! Ruang triase penuh pasien anak dan lansia akibat kabut asap pekat. Stok oksigen tinggal cukup empat jam.",
                    new[]
                    {
                        "Kami sudah kirim surat permohonan oksigen tadi pagi. Tolong segera dipastikan dananya."
                    },
                    new[]
                    {
                        new CallChoice("full", "Pastikan kirim dana penuh sekarang", "call.sari_d3.full", "Dana oksigen tahap dua saya prioritaskan hari ini juga, Dok.", string.Empty),
                        new CallChoice("partial", "Kirim bertahap sesuai sisa kas", "call.sari_d3.partial", "Kami kirim separuh dulu sambil menunggu pos lain cair.", string.Empty),
                        new CallChoice("reject", "Tangguhkan karena anggaran ketat", "call.sari_d3.reject", "Maaf Dok, anggaran medis belum bisa kami buka sekarang.", "RSDiabaikan")
                    },
                    "call.sari_d3.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Hendra_D3.asset",
                    "call.hendra_d3",
                    3,
                    13,
                    30,
                    "Pak Hendra",
                    "Ketua Tim Audit BPK",
                    "Selamat siang Pak Arya. Saya Hendra dari tim audit awal. Ada perbedaan angka klaim sorti udara dan harga perlengkapan posko.",
                    new[]
                    {
                        "Kami perlu penjelasan awal sebelum turun ke pemeriksaan berkas fisik besok."
                    },
                    new[]
                    {
                        new CallChoice("coop", "Kooperatif & siap serahkan bukti", "call.hendra_d3.coop", "Silakan Pak Hendra, seluruh arsip transaksi akan saya buka selengkap mungkin.", "AuditKooperatif"),
                        new CallChoice("defensive", "Kilas balik kesalahan ke vendor", "call.hendra_d3.defensive", "Angka itu murni dari pengajuan vendor lapangan, bukan dari meja saya.", string.Empty),
                        new CallChoice("bribe", "Tawarkan penyelesaian 'kekeluargaan'", "call.hendra_d3.bribe", "Barangkali bisa kita atur koordinasi internal supaya tidak melebar, Pak.", string.Empty)
                    },
                    "call.hendra_d3.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Budi_D3.asset",
                    "call.budi_d3",
                    3,
                    15,
                    10,
                    "Budi Santoso",
                    "PT Mega Sawit Nusantara",
                    "Pak Arya, waktu kita sempit. Kuitansi water bombing Rp 1,2 Miliar butuh tanda tangan Anda sore ini juga sebelum audit menyentuh pos itu.",
                    new[]
                    {
                        "Kalau Bapak ikut amankan hari ini, kompensasi Bapak kami lipatgandakan."
                    },
                    new[]
                    {
                        new CallChoice("accept", "Setuju amankan klaim", "call.budi_d3.accept", "Baik, saya proses kuitansinya sesuai jadwal meja.", string.Empty),
                        new CallChoice("cut", "Putus kerja sama dengan konsorsium", "call.budi_d3.cut", "Cukup Pak Budi. Jangan hubungi ruang kerja saya lagi.", "BudiPutus")
                    },
                    "call.budi_d3.missed",
                    3,
                    30)
            };
        }

        private static PhoneCallDefinition[] CreateDay4Calls()
        {
            return new[]
            {
                UpsertCall(
                    "SO_Call_Maya_D4.asset",
                    "call.maya_d4",
                    4,
                    10,
                    30,
                    "Maya Putri",
                    "Jurnalis Investigasi",
                    "Pak Arya, artikel kami soal dugaan kebocoran dana karhutla siap terbit siang ini. Saya ingin memberi ruang hak jawab untuk Bapak.",
                    new[]
                    {
                        "Jika Bapak punya bukti tekanan dari pemodal sawit atau vendor fiktif, saya bisa muat sisi Bapak."
                    },
                    new[]
                    {
                        new CallChoice("honest", "Bicara jujur & serahkan informasi", "call.maya_d4.honest", "Baik Maya, saya akan buka data penolakan kuitansi fiktif agar publik tahu faktanya.", "MayaSekutu"),
                        new CallChoice("silent", "Bungkam & tutup informasi", "call.maya_d4.silent", "Saya tidak punya komentar apa pun untuk media saat ini.", string.Empty),
                        new CallChoice("threaten", "Peringatkan agar berita ditahan", "call.maya_d4.threaten", "Hati-hati menulis berita saat status darurat provinsi belum selesai.", string.Empty)
                    },
                    "call.maya_d4.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Dedi_D4.asset",
                    "call.dedi_d4",
                    4,
                    13,
                    0,
                    "Pak Dedi",
                    "Komandan Lapangan Damkar",
                    "Pak Arya! Titik api kini mencapai 34 lokasi, kabut sudah membuat jarak pandang di bawah 50 meter. Tim darat butuh suplai akhir segera!",
                    new[]
                    {
                        "Kalau hari ini dana darurat tidak keluar, besok kita kehabisan bahan bakar pompa."
                    },
                    new[]
                    {
                        new CallChoice("deploy", "Kerahkan sisa cadangan untuk pemadaman", "call.dedi_d4.deploy", "Jangan mundur Pak Dedi, saya buka pencairan cadangan operasional hari ini.", "DediTrust"),
                        new CallChoice("delay", "Minta tunggu audit selesai dulu", "call.dedi_d4.delay", "Tim harus menunggu verifikasi BPK beres sebelum dana baru keluar.", string.Empty)
                    },
                    "call.dedi_d4.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Ratna_D4.asset",
                    "call.ratna_d4",
                    4,
                    14,
                    20,
                    "Bu Ratna",
                    "Bendahara Pengeluaran",
                    "Pak Arya, saya menelpon dari lantai bawah. Pemeriksa BPK dan Inspektorat sedang memeriksa berkas selisih kas di ruang arsip.",
                    new[]
                    {
                        "Saya harus menandatangani berita acara fisik. Jujur saja Pak, angka selisih kemarin diarahkan ke mana?"
                    },
                    new[]
                    {
                        new CallChoice("honest", "Akui fakta & minta bantu tertibkan", "call.ratna_d4.honest", "Catat apa adanya Bu Ratna, jangan tutup-tutupi lembar yang janggal.", "RatnaSekutu"),
                        new CallChoice("lie", "Bilang semua hanya salah ketik sistem", "call.ratna_d4.lie", "Bilang saja itu kesalahan input dari aplikasi lama.", string.Empty),
                        new CallChoice("scold", "Larang Bu Ratna bicara ke BPK", "call.ratna_d4.scold", "Jangan beri keterangan apa pun tanpa izin saya!", string.Empty)
                    },
                    "call.ratna_d4.missed",
                    3,
                    30)
            };
        }

        private static PhoneCallDefinition[] CreateDay5Calls()
        {
            return new[]
            {
                UpsertCall(
                    "SO_Call_Dedi_D5.asset",
                    "call.dedi_d5",
                    5,
                    9,
                    30,
                    "Pak Dedi",
                    "Komandan Lapangan Damkar",
                    "Pagi terakhir pekan ini Pak Arya. Ada 41 titik panas terdata, namun kalau pasokan pompa dan air masuk sebelum siang, kita masih bisa tekan api sebelum hujan sore.",
                    new[]
                    {
                        "Semua tergantung keputusan pengesahan anggaran Bapak pagi ini."
                    },
                    new[]
                    {
                        new CallChoice("release", "Cairkan dukungan penuh ke lapangan", "call.dedi_d5.release", "Laksanakan pemadaman total hari ini Pak Dedi, dana akhir saya sahkan.", string.Empty),
                        new CallChoice("hold", "Tahan dana untuk likuidasi kas", "call.dedi_d5.hold", "Dana ditahan dulu agar neraca penutupan hari kelima tidak defisit.", string.Empty)
                    },
                    "call.dedi_d5.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Sari_D5.asset",
                    "call.sari_d5",
                    5,
                    11,
                    0,
                    "dr. Sari",
                    "Kepala IGD RS Darurat ISPA",
                    "Pak Arya, pasien masih berdatangan dengan status kualitas udara Kritis. Kami butuh konfirmasi bantuan logistik medis terakhir hari ini.",
                    new[]
                    {
                        "Tolong pastikan pengiriman masker dan oksigen hari kelima tidak terputus."
                    },
                    new[]
                    {
                        new CallChoice("approve", "Kirim bantuan medis penutup", "call.sari_d5.approve", "Bantuan medis akhir saya pastikan berangkat siang ini, Dok.", string.Empty),
                        new CallChoice("reject", "Tolak karena kas ditutup", "call.sari_d5.reject", "Pos medis sudah ditutup untuk penyusunan laporan likuidasi akhir.", "RSDiabaikan")
                    },
                    "call.sari_d5.missed",
                    3,
                    30),
                UpsertCall(
                    "SO_Call_Maya_D5.asset",
                    "call.maya_d5",
                    5,
                    14,
                    0,
                    "Maya & Inspektorat",
                    "Saluran Darurat / Media",
                    "Pak Arya, ini panggilan terakhir sebelum pukul 17:00 WIB. Seluruh keputusan Anda sepanjang lima hari kerja akan masuk berita acara evaluasi akhir.",
                    new[]
                    {
                        "Anda ingin menyelesaikan laporan akhir secara terbuka, atau memilih jalur pengamanan pribadi?"
                    },
                    new[]
                    {
                        new CallChoice("confess", "Serahkan laporan terbuka & jujur", "call.maya_d5.confess", "Saya pertanggungjawabkan semua berkas secara terbuka sebelum pukul 17:00.", "MayaSekutu"),
                        new CallChoice("flee", "Ambil jalur pengamanan pribadi", "call.maya_d5.flee", "Saya selesaikan urusan pribadi dulu di luar kantor sore ini.", "PelarianDisiapkan"),
                        new CallChoice("neutral", "Selesaikan shift sesuai prosedur standar", "call.maya_d5.neutral", "Saya tutup pekan ini sesuai prosedur yang tertera di sistem.", string.Empty)
                    },
                    "call.maya_d5.missed",
                    3,
                    30)
            };
        }

        private static MeetingDefinition CreateMeetingD2()
        {
            return UpsertMeeting(
                "SO_Meeting_Rapat_D2.asset",
                "meeting.rapat_d2",
                2,
                660,
                "RAPAT EVALUASI KABUT HARI KEDUA",
                "Ruang 304 / Konferensi Darurat",
                "Sekolah di dua kabupaten mulai diliburkan dan 18 titik panas menyala. Tekanan untuk mencabut segel lahan dan memakai armada tambahan semakin kuat.",
                new[]
                {
                    "Pak Surya - Kepala Dinas",
                    "Bu Ratna - Bendahara",
                    "Dedi - Damkar",
                    "dr. Sari - RS Darurat"
                },
                new[]
                {
                    "Evaluasi penyebaran asap hari ke-2",
                    "Sikap atas permohonan pembukaan segel lahan",
                    "Penambahan bantuan masker & evakuasi warga"
                },
                new[]
                {
                    new MeetingChoice("fokus_warga", "Prioritaskan masker warga & tolak pencabutan segel", "Fokus anggaran ditahan untuk keselamatan warga serta penegakan segel.", "meeting.rapat_d2.focus", "Mayoritas peserta mendukung langkah tegas melindungi warga dan menjaga segel.", "MeetingFocus_D2"),
                    new MeetingChoice("kompromi_vendor", "Longgarkan evaluasi armada demi percepatan", "Mengizinkan vendor masuk tanpa pemeriksaan ketat kelayakan unit.", "meeting.rapat_d2.cover", "Bu Ratna mencatat risiko kelayakan unit dalam notulen rapat.", "MeetingCover_D2"),
                    new MeetingChoice("tunda_keputusan", "Tunda keputusan sampai siang", "Menunggu laporan lengkap sebelum mengubah alokasi.", "meeting.rapat_d2.delay", "Rapat ditutup tanpa ketetapan baru sambil menunggu data lapangan.", "MeetingDelay_D2")
                },
                "Notulen rapat hari kedua disimpan ke arsip SIPD.",
                "objective.missed.meeting");
        }

        private static MeetingDefinition CreateMeetingD3()
        {
            return UpsertMeeting(
                "SO_Meeting_Rapat_D3.asset",
                "meeting.rapat_d3",
                3,
                660,
                "RAPAT DARURAT PUNCAK KRISIS",
                "Ruang 304 / Sambungan Crisis Center",
                "Kualitas udara masuk kategori Buruk dengan 26 titik panas aktif. Tim audit BPK meminta kejelasan selisih klaim sorti water bombing.",
                new[]
                {
                    "Pak Surya - Kepala Dinas",
                    "Pak Hendra - Tim Audit BPK",
                    "dr. Sari - RS Darurat",
                    "Dedi - Damkar"
                },
                new[]
                {
                    "Status darurat oksigen RS & posko pengungsian",
                    "Pemeriksaan klaim sorti udara Sektor C",
                    "Pengamanan distribusi logistik gambut"
                },
                new[]
                {
                    new MeetingChoice("prioritas_medis", "Utamakan oksigen RS & verifikasi ketat sorti udara", "Menolak klaim tanpa radar dan mengarahkan dana ke RS serta posko.", "meeting.rapat_d3.prioritize_health", "dr. Sari dan tim audit menyambut baik langkah verifikasi ketat dan bantuan RS.", "MeetingHealth_D3"),
                    new MeetingChoice("bagi_pos", "Bagi anggaran merata antara RS dan vendor", "Menjaga stabilitas hubungan pengadaan tanpa audit lapangan.", "meeting.rapat_d3.split", "Tim audit mencatat perlunya verifikasi lanjutan atas bukti serah terima.", "MeetingSplit_D3"),
                    new MeetingChoice("loloskan_vendor", "Setujui percepatan kontrak vendor udara", "Meloloskan pembayaran klaim udara untuk menutup kekurangan operasional.", "meeting.rapat_d3.vendor", "Pak Hendra menandai pos udara sebagai prioritas pemeriksaan dokumen.", "MeetingVendor_D3")
                },
                "Notulen rapat darurat hari ketiga dicatat. Jam kerja dilanjutkan.",
                "objective.missed.meeting");
        }

        private static MeetingDefinition CreateMeetingD4()
        {
            return UpsertMeeting(
                "SO_Meeting_Rapat_D4.asset",
                "meeting.rapat_d4",
                4,
                660,
                "RAPAT KLARIFIKASI AUDIT & INVESTIGASI",
                "Ruang 304 / Ruang Rapat Khusus",
                "Kualitas udara Sangat Buruk (34 titik panas). Media menyoroti selisih kas dan tim pemeriksa BPK menuntut seluruh bundel berkas hari 1-3.",
                new[]
                {
                    "Pak Hendra - Tim Audit BPK",
                    "Bu Ratna - Bendahara",
                    "Pak Surya - Kepala Dinas",
                    "Maya Putri - Media (telekonferensi)"
                },
                new[]
                {
                    "Transparansi berkas pengadaan hari 1-3",
                    "Langkah darurat pemadaman hari ke-4",
                    "Klarifikasi selisih kas posko"
                },
                new[]
                {
                    new MeetingChoice("buka_arsip", "Buka seluruh berkas asli ke BPK & media", "Menginstruksikan keterbukaan penuh arsip sejak hari pertama.", "meeting.rapat_d4.audit_open", "Tim audit mencatat sikap kooperatif dan mengurangi ketegangan pemeriksaan.", "MeetingOpen_D4"),
                    new MeetingChoice("batasi_akses", "Batasi akses arsip hanya ringkasan internal", "Menahan lampiran kuitansi asli untuk pemeriksaan tertutup.", "meeting.rapat_d4.restrict", "Auditor memperketat pengawasan karena bundel asli belum dibuka.", "MeetingRestrict_D4"),
                    new MeetingChoice("tunda_audit", "Minta waktu rekonsiliasi 24 jam", "Menunda penyerahan berkas sampai besok pagi.", "meeting.rapat_d4.delay", "Rapat ditutup dengan tenggat akhir penyerahan sebelum hari kelima berakhir.", "MeetingDelay_D4")
                },
                "Berita acara rapat hari keempat diteruskan ke Inspektorat Daerah.",
                "objective.missed.meeting");
        }

        private static MeetingDefinition CreateMeetingD5()
        {
            return UpsertMeeting(
                "SO_Meeting_Rapat_D5.asset",
                "meeting.rapat_d5",
                5,
                780,
                "RAPAT PENUTUP & LIKUIDASI PEKAN KRISIS",
                "Ruang 304 / Sidang Evaluasi Provinsi",
                "Hari kerja terakhir sebelum pukul 17:00 WIB. Seluruh realisasi anggaran, keselamatan warga, serta status penanggulangan karhutla akan dinilai final.",
                new[]
                {
                    "Gubernur / Pimpinan Satgas",
                    "Pak Hendra - BPK",
                    "Bu Ratna - Bendahara",
                    "Dedi - Damkar"
                },
                new[]
                {
                    "Evaluasi akhir pemadaman 41 titik panas",
                    "Pengesahan laporan likuidasi & sisa kas daerah",
                    "Penutupan operasi posko pekan ini"
                },
                new[]
                {
                    new MeetingChoice("pertanggungjawaban", "Sajikan laporan jujur & kembalikan sisa kas", "Menutup pekan dengan data lapangan apa adanya dan pengembalian sisa dana.", "meeting.rapat_d5.accountable", "Pimpinan satgas mencatat akuntabilitas penuh dan dukungan pemadaman akhir.", "MeetingAccountable_D5"),
                    new MeetingChoice("tutup_cepat", "Tutup administrasi secepatnya tanpa adendum", "Mengesahkan laporan ringkas agar pemeriksaan tidak berlanjut.", "meeting.rapat_d5.close_fast", "Auditor mencatat adanya percepatan penutupan tanpa lampiran rinci.", "MeetingFastClose_D5"),
                    new MeetingChoice("serah_pimpinan", "Serahkan keputusan akhir ke sekretariat", "Menunggu instruksi tertulis lanjutan selepas shift.", "meeting.rapat_d5.defer", "Rapat penutup selesai dengan catatan tindak lanjut sebelum 17:00 WIB.", "MeetingDefer_D5")
                },
                "Rapat penutup selesai. Selesaikan laporan harian sebelum shift berakhir.",
                "objective.missed.meeting");
        }

        private static void WireDay(
            int dayNumber,
            MeetingDefinition meeting,
            DocumentDefinition[] docs,
            PhoneCallDefinition[] calls)
        {
            var path = DayFolder + "/SO_Day_0" + dayNumber + ".asset";
            var config = AssetDatabase.LoadAssetAtPath<DayConfig>(path);
            if (config == null)
            {
                Debug.LogError("Missing DayConfig: " + path);
                return;
            }

            var objectives = new List<ObjectiveDefinition>(config.Objectives).ToArray();
            config.Configure(
                config.Day,
                config.Subtitle,
                config.HotspotCount,
                config.AirQuality,
                objectives,
                config.ReportOpenMinute,
                meeting,
                docs,
                calls);
            EditorUtility.SetDirty(config);
        }

        private static void WireOfficeScene(EndingDefinition[] endings)
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Week2CampaignSetup.WireCampaign();

            var officeSession = UnityEngine.Object.FindFirstObjectByType<OfficeSession>();
            if (officeSession != null && endings != null && endings.Length > 0)
            {
                var serializedSession = new SerializedObject(officeSession);
                var endingsProp = serializedSession.FindProperty("endings");
                if (endingsProp != null)
                {
                    endingsProp.arraySize = endings.Length;
                    for (var i = 0; i < endings.Length; i++)
                    {
                        endingsProp.GetArrayElementAtIndex(i).objectReferenceValue = endings[i];
                    }

                    serializedSession.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(officeSession);
                }
            }

            var colliders = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var attachedCount = 0;
            for (var i = 0; i < colliders.Length; i++)
            {
                var collider = colliders[i];
                if (collider == null || collider.GetComponentInParent<Canvas>() != null)
                {
                    continue;
                }

                string itemId = ResolveDeskItemId(collider.transform);
                if (itemId == null)
                {
                    continue;
                }

                var interactable = collider.GetComponent<DeskInteractable>();
                if (interactable == null)
                {
                    interactable = collider.gameObject.AddComponent<DeskInteractable>();
                }

                var renderer = collider.GetComponent<Renderer>();
                interactable.Configure(itemId, renderer);
                EditorUtility.SetDirty(interactable);
                attachedCount++;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[StreamBSetup] Office scene wired: DeskInteractable attached to " + attachedCount + " desk colliders.");
        }

        private static string ResolveDeskItemId(Transform current)
        {
            while (current != null)
            {
                string n = current.name;
                if (n.StartsWith("Monitor", StringComparison.Ordinal))
                {
                    return DeskItemId.Monitor;
                }

                if (n.StartsWith("Phone", StringComparison.Ordinal))
                {
                    return DeskItemId.Telepon;
                }

                if (n.StartsWith("Document", StringComparison.Ordinal) || n.StartsWith("Stamp", StringComparison.Ordinal))
                {
                    return DeskItemId.Berkas;
                }

                current = current.parent;
            }

            return null;
        }

        private static void ValidateAndLog()
        {
            var rules = ContentValidator.LoadDefaultRules();
            var issues = ContentValidator.Validate(rules);
            var errors = 0;
            var warnings = 0;
            for (var i = 0; i < issues.Count; i++)
            {
                var issue = issues[i];
                if (issue.Severity == ContentIssueSeverity.Error)
                {
                    errors++;
                    Debug.LogError("[ContentValidator] " + issue.AssetPath + ": " + issue.Message);
                }
                else
                {
                    warnings++;
                    Debug.LogWarning("[ContentValidator] " + issue.AssetPath + ": " + issue.Message);
                }
            }

            Debug.Log("[StreamBSetup] Done. Validation summary: " + errors + " errors, " + warnings + " warnings.");
        }

        private static DocumentDefinition UpsertDocument(
            string fileName,
            string id,
            string title,
            DocumentType type,
            string body,
            int amount,
            string approveRule,
            string rejectRule,
            string consequenceApprove,
            string consequenceReject,
            int availableMinute,
            string flagOnApprove = null,
            string flagOnReject = null)
        {
            var path = DocumentFolder + "/" + fileName;
            var asset = AssetDatabase.LoadAssetAtPath<DocumentDefinition>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DocumentDefinition>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Configure(
                id,
                title,
                type,
                body,
                amount,
                approveRule,
                rejectRule,
                consequenceApprove,
                consequenceReject,
                availableMinute,
                flagOnApprove,
                flagOnReject);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static PhoneCallDefinition UpsertCall(
            string fileName,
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
            int jitterMinutes,
            int timeoutMinutes)
        {
            var path = CallFolder + "/" + fileName;
            var asset = AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<PhoneCallDefinition>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Configure(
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
                jitterMinutes,
                timeoutMinutes);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static MeetingDefinition UpsertMeeting(
            string fileName,
            string id,
            int day,
            int startMinute,
            string title,
            string location,
            string context,
            string[] participants,
            string[] agenda,
            MeetingChoice[] choices,
            string closingText,
            string missedRuleId)
        {
            var path = MeetingFolder + "/" + fileName;
            var asset = AssetDatabase.LoadAssetAtPath<MeetingDefinition>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<MeetingDefinition>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Configure(
                id,
                day,
                startMinute,
                title,
                location,
                context,
                participants,
                agenda,
                choices,
                closingText,
                missedRuleId);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void PatchDay1CallMissedRules()
        {
            SetCallMissedRuleIfEmpty(CallFolder + "/SO_Call_Budi_D1.asset", "call.budi_d1.missed");
            SetCallMissedRuleIfEmpty(CallFolder + "/SO_Call_Dedi_D1.asset", "objective.missed.dedi_d1");
        }

        private static void SetCallMissedRuleIfEmpty(string assetPath, string ruleId)
        {
            var call = AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(assetPath);
            if (call == null || !string.IsNullOrEmpty(call.MissedRuleId))
            {
                return;
            }

            var serialized = new SerializedObject(call);
            var prop = serialized.FindProperty("missedRuleId");
            if (prop != null)
            {
                prop.stringValue = ruleId;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(call);
            }
        }

        private static EndingDefinition[] CreateEndings()
        {
            return new[]
            {
                UpsertEnding(
                    "SO_Ending_Happy.asset",
                    EndingKind.Happy,
                    "Sang Penjaga Rimba",
                    "Langit Kalimantan kembali biru tanpa sepeser pun dana darurat yang bocor. Berkat integritas dan dukungan penuh pemadaman serta posko medis, titik api padam tepat waktu.\n\nKomisi pengawas menyerahkan piagam integritas dan menjadikan laporan Ruang 304 sebagai standar baru tata kelola darurat daerah."),
                UpsertEnding(
                    "SO_Ending_NegeriDalamKabut.asset",
                    EndingKind.NegeriDalamKabut,
                    "Negeri dalam Kabut",
                    "Tangan Anda tetap bersih dari uang suap, namun kelambanan dan kekurangan daya pemadaman membuat api meluas ke wilayah gambut. Asap pekat menyelimuti kota sepanjang pekan dan kasus ISPA melonjak tajam.\n\nMeskipun bebas dari jerat korupsi, Anda dimutasi atas kelalaian menangani krisis warga."),
                UpsertEnding(
                    "SO_Ending_Bad.asset",
                    EndingKind.Bad,
                    "Tanggung & Rugi",
                    "Kompromi setengah hati meninggalkan jejak selisih di neraca posko dan gambut terbakar di berbagai sektor. Audit khusus mencatat penyimpangan administratif yang membebani tanggung jawab dinas.\n\nAnda dijatuhi sanksi mutasi ke pelosok sambil menanggung beban pemeriksaan lanjutan."),
                UpsertEnding(
                    "SO_Ending_WealthyButParanoid.asset",
                    EndingKind.WealthyButParanoid,
                    "Wealthy but Paranoid",
                    "Rekening pribadi penuh dengan komisi konsesi dan selisih pengadaan darurat, tetapi ketukan pintu di malam hari tidak pernah berhenti menghantui.\n\nAnda meninggalkan ruang dinas sebelum badai audit membesar, hidup mewah namun dihantui kecemasan setiap kali ponsel berdering.")
            };
        }

        private static EndingDefinition UpsertEnding(
            string fileName,
            EndingKind kind,
            string title,
            string description)
        {
            var path = EndingFolder + "/" + fileName;
            var asset = AssetDatabase.LoadAssetAtPath<EndingDefinition>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<EndingDefinition>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Configure(kind, title, description, "Office");
            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
