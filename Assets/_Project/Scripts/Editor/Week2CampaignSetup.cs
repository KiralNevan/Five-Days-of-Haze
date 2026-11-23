using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Investigation;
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
        private const string InvestigationFolder = "Assets/_Project/Data/Investigations";

        [MenuItem("FiveDaysOfHaze/Setup/Create Week 2 Content")]
        public static void CreateContent()
        {
            CreateDay(2, "Hari kedua: tekanan dari atas dan jejak kuitansi", 18, "Sedang", new[]
            {
                Objective("O2-01", "Baca arsip dan sahkan anggaran hari ini", ObjectiveKind.BriefingReviewed, string.Empty, 0L, 1, "objective.missed.briefing", 540, 1),
                Objective("O2-02", "Periksa berkas baru di meja", ObjectiveKind.DocumentOpened, "doc.memo_d2", 0L, 1, "objective.missed.proposal", 600, 2),
                Objective("O2-03", "Ikuti rapat koordinasi", ObjectiveKind.MeetingResolved, "meeting.rapat_d2", 0L, 1, "objective.missed.meeting", 660, 3),
                Objective("O2-04", "Pantau sebaran titik panas", ObjectiveKind.TabOpened, "hotspot", 0L, 1, "objective.missed.hotspot", 720, 4),
                Objective("O2-05", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 5)
            });

            CreateDay(3, "Hari ketiga: segel dibuka, kabut menebal", 26, "Buruk", new[]
            {
                Objective("O3-01", "Baca arsip dan sahkan anggaran", ObjectiveKind.BriefingReviewed, string.Empty, 0L, 1, "objective.missed.briefing", 540, 1),
                Objective("O3-02", "Selesaikan tiga berkas hari ini", ObjectiveKind.DocumentCount, string.Empty, 0L, 3, "objective.missed.documents", 600, 2),
                Objective("O3-03", "Ikuti rapat koordinasi", ObjectiveKind.MeetingResolved, "meeting.rapat_d3", 0L, 1, "objective.missed.meeting", 660, 3),
                Objective("O3-04", "Putuskan kuitansi yang dipertanyakan", ObjectiveKind.DocumentApproved, "doc.kuitansi_d3", 0L, 1, "objective.missed.new_proposals", 780, 4),
                Objective("O3-05", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 5)
            });

            CreateDay(4, "Hari keempat: telepon yang tidak seharusnya dijawab", 34, "Sangat Buruk", new[]
            {
                Objective("O4-01", "Baca arsip dan sahkan anggaran", ObjectiveKind.BriefingReviewed, string.Empty, 0L, 1, "objective.missed.briefing", 540, 1),
                Objective("O4-02", "Selesaikan tiga berkas hari ini", ObjectiveKind.DocumentCount, string.Empty, 0L, 3, "objective.missed.documents", 600, 2),
                Objective("O4-03", "Ikuti rapat koordinasi", ObjectiveKind.MeetingResolved, "meeting.rapat_d4", 0L, 1, "objective.missed.meeting", 660, 3),
                Objective("O4-04", "Tangani panggilan darurat", ObjectiveKind.CallResolved, "call.dedi_d4", 0L, 1, "objective.missed.dedi_d1", 780, 4),
                Objective("O4-05", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 5)
            });

            CreateDay(5, "Hari kelima: pertanggungjawaban", 41, "Kritis", new[]
            {
                Objective("O5-01", "Baca arsip dan sahkan anggaran terakhir", ObjectiveKind.BriefingReviewed, string.Empty, 0L, 1, "objective.missed.briefing", 540, 1),
                Objective("O5-02", "Selesaikan tiga berkas terakhir", ObjectiveKind.DocumentCount, string.Empty, 0L, 3, "objective.missed.documents", 600, 2),
                Objective("O5-03", "Pastikan alokasi damkar memadai", ObjectiveKind.BudgetMin, string.Empty, 120_000_000L, 1, "objective.missed.damkar", 660, 3),
                Objective("O5-04", "Ikuti rapat penutup", ObjectiveKind.MeetingResolved, "meeting.rapat_d5", 0L, 1, "objective.missed.meeting", 780, 4),
                Objective("O5-05", "Kirim laporan harian terakhir", ObjectiveKind.ReportSubmitted, string.Empty, 0L, 1, "objective.missed.report", 930, 5)
            });

            UpdateDayOneContent();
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
                Debug.LogError("GameRoot not found in the open scene.");
                return;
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
            Debug.Log("Week 2 campaign wiring applied to " + root.gameObject.scene.name + ".");
        }

        private static void CreateDay(int day, string subtitle, int hotspots, string airQuality, ObjectiveDefinition[] objectives)
        {
            var path = DayPath(day);
            if (AssetDatabase.LoadAssetAtPath<DayConfig>(path) != null)
            {
                return;
            }

            var config = ScriptableObject.CreateInstance<DayConfig>();
            config.Configure(day, subtitle, hotspots, airQuality, objectives, 930, null);
            AssetDatabase.CreateAsset(config, path);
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
                AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(CallFolder + "/SO_Call_Dedi_D1.asset"),
                AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(CallFolder + "/SO_Call_Atasan_D1.asset"),
                AssetDatabase.LoadAssetAtPath<PhoneCallDefinition>(CallFolder + "/SO_Call_Budi_D1.asset")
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
            int order)
        {
            var objective = new ObjectiveDefinition();
            objective.Configure(id, title, kind, target, amount, count, false, false, missedRule, minute, order);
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
