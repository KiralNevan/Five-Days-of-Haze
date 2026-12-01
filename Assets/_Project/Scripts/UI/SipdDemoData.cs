using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Gameplay;
using UnityEngine;

namespace FiveDaysOfHaze.UI
{
    public sealed class HotspotRegionState
    {
        public string Id;
        public string Name;
        public string Province;
        public Vector2 MapPos;
        public int Hotspots;
        public int Intensity;
        public int Pm25;
        public string Wind;
        public string Status;
        public string Trend;
        public long Cost;
    }

    public sealed class ReportSectionData
    {
        public string Title;
        public string Body;

        public ReportSectionData(string title, string body)
        {
            Title = title;
            Body = body;
        }
    }

    public sealed class SubordinateReportData
    {
        public string Role;
        public string Author;
        public string Status;
        public string Summary;
        public ReportSectionData[] Sections;
    }

    public sealed class ArchiveDayData
    {
        public string Label;
        public string Subtitle;
        public List<SubordinateReportData> Reports = new List<SubordinateReportData>();
    }

    public sealed class DailyClaimData
    {
        public string Label;
        public string[] Options;
        public int TruthIndex;
        public int Weight;
        public DailyReportFieldKind Kind;
        public string Placeholder;
    }

    public static class SipdDemoData
    {
        public const string FactsText =
            "Titik panas terdeteksi : 12\n" +
            "Titik tertangani        : 8\n" +
            "Kasus ISPA              : 28\n" +
            "Saldo kas               : Rp 190.000.000\n" +
            "Serapan anggaran        : sesuai realisasi\n" +
            "Penyebab dominan        : pembukaan lahan\n" +
            "Daerah terburuk         : Pulang Pisau";

        public static List<HotspotRegionState> CreateHotspots(IReadOnlyList<HotspotRegionData> data)
        {
            if (data == null || data.Count == 0)
            {
                return CreateDefaultHotspots();
            }

            var regions = new List<HotspotRegionState>(data.Count);
            for (var i = 0; i < data.Count; i++)
            {
                var region = data[i];
                if (region == null)
                {
                    continue;
                }

                regions.Add(new HotspotRegionState
                {
                    Id = region.Id,
                    Name = region.RegionName,
                    Province = region.Province,
                    MapPos = region.MapPosition,
                    Hotspots = region.HotspotCount,
                    Intensity = region.Intensity,
                    Pm25 = region.Pm25,
                    Wind = region.Wind,
                    Status = region.Status,
                    Trend = region.Trend,
                    Cost = region.EstimatedCost
                });
            }

            return regions;
        }

        public static List<HotspotRegionState> CreateHotspots()
        {
            return CreateDefaultHotspots();
        }

        private static List<HotspotRegionState> CreateDefaultHotspots()
        {
            return new List<HotspotRegionState>
            {
                new HotspotRegionState
                {
                    Id = "palangka", Name = "Kota Palangka Raya", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.52f, 0.45f), Hotspots = 3, Intensity = 3, Pm25 = 78,
                    Wind = "Tenggara 10 km/j", Status = "WASPADA", Trend = "+1", Cost = 18_000_000L
                },
                new HotspotRegionState
                {
                    Id = "pulang_pisau", Name = "Kab. Pulang Pisau", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.56f, 0.37f), Hotspots = 5, Intensity = 5, Pm25 = 152,
                    Wind = "Tenggara 18 km/j", Status = "KRITIS / GAMBUT", Trend = "+2", Cost = 62_000_000L
                },
                new HotspotRegionState
                {
                    Id = "kapuas", Name = "Kab. Kapuas", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.49f, 0.30f), Hotspots = 2, Intensity = 4, Pm25 = 82,
                    Wind = "Tenggara 14 km/j", Status = "WASPADA", Trend = "+1", Cost = 28_000_000L
                },
                new HotspotRegionState
                {
                    Id = "kotim", Name = "Kab. Kotawaringin Timur", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.65f, 0.44f), Hotspots = 2, Intensity = 2, Pm25 = 45,
                    Wind = "Timur 8 km/j", Status = "PANTAU", Trend = "0", Cost = 12_000_000L
                },
                new HotspotRegionState
                {
                    Id = "barito_selatan", Name = "Kab. Barito Selatan", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.55f, 0.55f), Hotspots = 0, Intensity = 1, Pm25 = 60,
                    Wind = "Tenggara 12 km/j", Status = "PANTAU", Trend = "-1", Cost = 20_000_000L
                },
                new HotspotRegionState
                {
                    Id = "katingan", Name = "Kab. Katingan", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.44f, 0.50f), Hotspots = 0, Intensity = 2, Pm25 = 55,
                    Wind = "Tenggara 9 km/j", Status = "PANTAU", Trend = "0", Cost = 16_000_000L
                },
                new HotspotRegionState
                {
                    Id = "gunung_mas", Name = "Kab. Gunung Mas", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.58f, 0.62f), Hotspots = 0, Intensity = 1, Pm25 = 50,
                    Wind = "Timur 6 km/j", Status = "PANTAU", Trend = "0", Cost = 14_000_000L
                },
                new HotspotRegionState
                {
                    Id = "barito_timur", Name = "Kab. Barito Timur", Province = "Kalimantan Tengah",
                    MapPos = new Vector2(0.67f, 0.55f), Hotspots = 0, Intensity = 0, Pm25 = 40,
                    Wind = "Timur 5 km/j", Status = "PANTAU", Trend = "0", Cost = 10_000_000L
                }
            };
        }

        private static readonly string[] DayNames = { "Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu" };
        private static readonly string[] MonthNames =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };
        private static readonly DateTime FirstCampaignDay = new DateTime(2025, 7, 14);

        public static string FormatCampaignDate(int campaignDay)
        {
            var date = FirstCampaignDay.AddDays(campaignDay - 1);
            return DayNames[(int)date.DayOfWeek] + ", " + date.Day + " " + MonthNames[date.Month - 1] + " " + date.Year;
        }

        public static List<ArchiveDayData> CreateArchive()
        {
            return CreateArchive(1, null);
        }

        public static List<ArchiveDayData> CreateArchive(int currentDay, Func<int, DayConfig> dayConfigResolver)
        {
            var days = new List<ArchiveDayData>();
            var safeCurrentDay = Math.Max(1, currentDay);

            // Tampilkan hari aktif & hari-hari kampanye yang sudah berjalan dari terbaru ke terlama
            for (var dayNumber = safeCurrentDay; dayNumber >= 1; dayNumber--)
            {
                var config = dayConfigResolver != null ? dayConfigResolver(dayNumber) : null;
                if (config != null)
                {
                    days.Add(CreateCampaignArchive(config, dayNumber == safeCurrentDay));
                }
            }

            // Tetap sertakan arsip pra-tugas (H-1 & H-2 sebelum Hari 1) di akhir untuk referensi cross-check
            days.Add(CreateH1());
            days.Add(CreateH2());

            return days;
        }

        private static ArchiveDayData CreateCampaignArchive(DayConfig config, bool isCurrentDay)
        {
            var dateText = FormatCampaignDate(config.Day);
            var hotspots = new StringBuilder();
            var regions = config.HotspotRegions;
            if (regions != null)
            {
                for (var i = 0; i < regions.Count; i++)
                {
                    var region = regions[i];
                    if (region == null || region.HotspotCount <= 0)
                    {
                        continue;
                    }

                    if (hotspots.Length > 0)
                    {
                        hotspots.Append('\n');
                    }

                    hotspots.Append("• ")
                        .Append(region.RegionName)
                        .Append(" — ")
                        .Append(region.HotspotCount)
                        .Append(" titik, PM2.5 ")
                        .Append(region.Pm25)
                        .Append(" µg/m³");
                }
            }

            if (hotspots.Length == 0)
            {
                hotspots.Append("Tidak ada rincian wilayah pada konfigurasi hari ini.");
            }

            var files = new StringBuilder();
            var dayDocuments = config.Documents;
            if (dayDocuments != null)
            {
                for (var i = 0; i < dayDocuments.Count; i++)
                {
                    var document = dayDocuments[i];
                    if (document == null)
                    {
                        continue;
                    }

                    if (files.Length > 0)
                    {
                        files.Append('\n');
                    }

                    files.Append("• ").Append(document.Title);
                    if (document.AmountRupiah > 0)
                    {
                        files.Append(" — ").Append(Money(document.AmountRupiah));
                    }
                }
            }

            if (files.Length == 0)
            {
                files.Append("Tidak ada berkas pada konfigurasi hari ini.");
            }

            var agenda = new StringBuilder();
            var objectives = config.Objectives;
            if (objectives != null)
            {
                for (var i = 0; i < objectives.Count; i++)
                {
                    var objective = objectives[i];
                    if (objective == null)
                    {
                        continue;
                    }

                    if (agenda.Length > 0)
                    {
                        agenda.Append('\n');
                    }

                    if (objective.ScheduledMinute > 0)
                    {
                        agenda.Append(FormatMinute(objective.ScheduledMinute)).Append("  ");
                    }

                    agenda.Append("• ").Append(objective.Title);
                }
            }

            if (agenda.Length == 0)
            {
                agenda.Append("Tidak ada agenda yang tercatat.");
            }

            var summary =
                "Tanggal         : " + dateText + "\n" +
                "Hari ke         : " + config.Day + " / 5\n" +
                "Kualitas udara  : " + config.AirQuality + "\n" +
                "Titik panas     : " + config.HotspotCount + "\n" +
                "Pagu anggaran   : " + Money(BudgetSettings.Default.totalBudget);

            var risk =
                "Kualitas udara  : " + config.AirQuality + "\n" +
                "Titik panas     : " + config.HotspotCount + "\n" +
                "Catatan         : " + RiskNote(config.AirQuality);

            var day = new ArchiveDayData
            {
                Label = "HARI " + config.Day,
                Subtitle = dateText + (isCurrentDay ? " (Hari Ini)" : string.Empty) + "  •  " + config.Subtitle + "  •  " + config.HotspotCount + " titik panas"
            };

            day.Reports.Add(new SubordinateReportData
            {
                Role = "Ringkasan Harian",
                Author = "Pusat Kendali • " + dateText,
                Status = isCurrentDay ? "Berjalan" : "Tersedia",
                Summary = config.Subtitle,
                Sections = new[]
                {
                    new ReportSectionData("Ringkasan", summary),
                    new ReportSectionData("Titik Panas", hotspots.ToString()),
                    new ReportSectionData("Berkas", files.ToString()),
                    new ReportSectionData("Agenda", agenda.ToString()),
                    new ReportSectionData("Risiko", risk)
                }
            });

            return day;
        }

        public static string CreateFacts(DayConfig config)
        {
            if (config == null)
            {
                return FactsText;
            }

            var detected = config.HotspotCount;
            var handled = Math.Max(0, detected - 4);
            return "Titik panas terdeteksi : " + detected + "\n" +
                   "Titik tertangani        : " + handled + "\n" +
                   "Kasus ISPA              : 28\n" +
                   "Saldo kas               : Rp 190.000.000\n" +
                   "Serapan anggaran        : sesuai realisasi\n" +
                   "Penyebab dominan        : pembukaan lahan\n" +
                   "Kualitas udara          : " + config.AirQuality + "\n" +
                   "Daerah terburuk         : Pulang Pisau";
        }

        public static List<DailyClaimData> CreateClaims()
        {
            return new List<DailyClaimData>
            {
                new DailyClaimData
                {
                    Label = "Saldo kas", Options = new[] { "Rp 190.000.000", "Rp 128.000.000", "Rp 310.000.000" },
                    TruthIndex = 0, Weight = 2, Kind = DailyReportFieldKind.Rupiah, Placeholder = "Rp 190.000.000"
                },
                new DailyClaimData
                {
                    Label = "Titik panas terdeteksi", Options = new[] { "12 titik", "8 titik", "4 titik", "0 titik" },
                    TruthIndex = 0, Weight = 2, Kind = DailyReportFieldKind.Integer, Placeholder = "12"
                },
                new DailyClaimData
                {
                    Label = "Status penanganan", Options = new[] { "Terkendali", "Sebagian", "Masih membara" },
                    TruthIndex = 1, Weight = 2, Kind = DailyReportFieldKind.Choice, Placeholder = "Terkendali / Sebagian / Masih membara"
                },
                new DailyClaimData
                {
                    Label = "Penyebab", Options = new[] { "Pembukaan lahan", "Faktor alam", "Tidak diketahui" },
                    TruthIndex = 0, Weight = 1, Kind = DailyReportFieldKind.Choice, Placeholder = "Pembukaan lahan / Faktor alam / Tidak diketahui"
                },
                new DailyClaimData
                {
                    Label = "Kasus ISPA", Options = new[] { "0 kasus", "< 10 kasus", "10-50 kasus", "> 50 kasus" },
                    TruthIndex = 2, Weight = 1, Kind = DailyReportFieldKind.IspaRange, Placeholder = "28"
                },
                new DailyClaimData
                {
                    Label = "Serapan anggaran", Options = new[] { "Sesuai realisasi", "100%", "< 50%" },
                    TruthIndex = 0, Weight = 1, Kind = DailyReportFieldKind.Choice, Placeholder = "Sesuai realisasi / 100% / < 50%"
                }
            };
        }

        public static List<DailyClaimData> CreateClaims(DayConfig config)
        {
            var claims = CreateClaims();
            if (config == null)
            {
                return claims;
            }

            var count = config.HotspotCount;
            claims[1].Options = new[] { count + " titik", Math.Max(0, count - 4) + " titik", Math.Max(0, count - 8) + " titik", "0 titik" };
            claims[1].TruthIndex = 0;
            claims[1].Placeholder = count.ToString();

            claims[2].Label = "Kualitas udara";
            claims[2].Options = config.AirQuality == "Sedang"
                ? new[] { "Sedang", "Buruk", "Kritis" }
                : config.AirQuality == "Buruk"
                    ? new[] { "Buruk", "Sedang", "Kritis" }
                    : new[] { config.AirQuality, "Buruk", "Sedang" };
            claims[2].TruthIndex = 0;
            claims[2].Placeholder = config.AirQuality;
            return claims;
        }

        private static ArchiveDayData CreateH1()
        {
            var day = new ArchiveDayData
            {
                Label = "H-1",
                Subtitle = FormatCampaignDate(0) + " (Pra-Tugas H-1)  •  angin tenggara, gambut kering"
            };

            day.Reports.Add(MakeReport(
                "Bendahara",
                "Rina / Bendahara Pengeluaran",
                "Lengkap  •  08:10",
                "Kas menipis setelah pencairan Damkar dan Water Bombing.",
                "Total anggaran  : Rp 310.000.000\n" +
                "Dana cair       : Rp 310.000.000\n" +
                "Terpakai H-1    : Rp 120.000.000\n" +
                "Komitmen        : Rp  62.000.000\n" +
                "Saldo kas       : Rp 190.000.000\n" +
                "Sisa efektif    : Rp 128.000.000\n\n" +
                "Rincian pos:\n" +
                "Damkar          : Rp  55.000.000\n" +
                "Water Bombing   : Rp  40.000.000\n" +
                "Logistik        : Rp  25.000.000\n" +
                "Lain-lain       : Rp           0",
                "Damkar Sektor A — Pulang Pisau — Rp 55.000.000\n" +
                "Water Bombing — Kapuas — Rp 40.000.000\n" +
                "Logistik & Masker — Palangka Raya — Rp 25.000.000\n" +
                "Total disahkan: Rp 120.000.000",
                "Tidak ada penolakan dari Bendahara.\n" +
                "Verifikator masih menahan 2 berkas.",
                "CV Cahaya Logistik Rp 480.000.000 — belum setor, 14 hari.\n" +
                "Damkar Rp 55.000.000 — kuitansi lengkap.\n" +
                "Damkar Rp 7.000.000 — belum setor, 3 hari.\n" +
                "Logistik Rp 25.000.000 — jatuh tempo H+2.",
                "Saldo efektif Rp 128.000.000.\n" +
                "Jika RS dan N95 disetujui, kas harian habis."));

            day.Reports.Add(MakeReport(
                "Verifikator",
                "Sari / Verifikator",
                "Sebagian  •  08:00",
                "Dua berkas ditahan; satu berpotensi mark-up.",
                "Rekonsiliasi belum final.\n" +
                "Selisih Rp 12.000.000 dengan catatan Bendahara.\n" +
                "Penyebab: kuitansi logistik belum dibukukan.",
                "Damkar Sektor A — Rp 55.000.000 — sesuai RAB.\n" +
                "Water Bombing — Rp 40.000.000 — sesuai RAB.\n" +
                "Logistik & Masker — Rp 25.000.000 — sesuai RAB.",
                "CV Cahaya Logistik — Rp 480.000.000\n" +
                "Alasan: harga di atas benchmark (+8%) dan titik api tidak terdeteksi satelit.\n\n" +
                "N95 Masker — Rp 75.000.000\n" +
                "Alasan: dokumen spesifikasi dan jumlah belum lengkap.",
                "2 kuitansi belum diterima.\n" +
                "1 kuitansi dalam sengketa nilai.",
                "CV berpotensi penggelembungan harga.\n" +
                "Ada lobi Budi untuk mempercepat pencairan."));

            day.Reports.Add(MakeReport(
                "Koordinator Posko",
                "Yanto / Posko Pulang Pisau",
                "Terlambat  •  08:25",
                "Lima titik panas di gambut; angin ke permukiman.",
                "Tidak ada data keuangan.\n" +
                "Posko hanya mencatat kebutuhan operasional.",
                "Damkar Pulang Pisau — selang dan pompa gambut.\n" +
                "Water Bombing — Kapuas, 2 sorti.",
                "Tidak ada berkas ditolak dari posko.",
                "Logistik Rp 25.000.000 belum terpakai penuh.\n" +
                "Sisa logistik di posko: Rp 9.000.000.",
                "Pulang Pisau: 5 titik, gambut kering, angin tenggara.\n" +
                "Butuh Rp 62.000.000 untuk pompa, selang, dan personel.\n" +
                "Akses ke titik 3 sulit; butuh perahu."));

            day.Reports.Add(MakeReport(
                "Pertanggungjawaban",
                "Dewi / Staf Pertanggungjawaban",
                "Lengkap  •  07:45",
                "Tiga kuitansi masuk; satu penerima menunggak.",
                "Saldo kas: Rp 190.000.000.\n" +
                "Komitmen: Rp 62.000.000.\n" +
                "Kas bebas: Rp 128.000.000.",
                "3 proposal disahkan.\n" +
                "Total Rp 120.000.000.",
                "CV dan N95 ditahan Verifikator.",
                "CV Rp 480.000.000 — 14 hari — MENUNGGAK.\n" +
                "Damkar Rp 7.000.000 — 3 hari — MENUNGGAK.\n" +
                "Logistik Rp 25.000.000 — jatuh tempo H+2.\n" +
                "Water Bombing Rp 40.000.000 — LUNAS.",
                "Tunggakan CV dapat memicu audit.\n" +
                "Surat teguran pertama belum dikirim."));

            return day;
        }

        private static ArchiveDayData CreateH2()
        {
            var day = new ArchiveDayData
            {
                Label = "H-2",
                Subtitle = FormatCampaignDate(-1) + " (Pra-Tugas H-2)  •  hujan lokal sore"
            };

            day.Reports.Add(MakeReport(
                "Bendahara",
                "Rina / Bendahara Pengeluaran",
                "Lengkap  •  08:05",
                "Kas masih relatif longgar, tetapi permintaan naik.",
                "Total anggaran  : Rp 310.000.000\n" +
                "Dana cair       : Rp 310.000.000\n" +
                "Terpakai H-2    : Rp  95.000.000\n" +
                "Komitmen        : Rp  45.000.000\n" +
                "Saldo kas       : Rp 215.000.000\n" +
                "Sisa efektif    : Rp 170.000.000",
                "Damkar 45jt — Pulang Pisau\n" +
                "Water Bombing 30jt — Kapuas\n" +
                "Logistik 20jt — Palangka Raya",
                "Tidak ada.",
                "CV 480jt belum setor, 13 hari.\n" +
                "Damkar 45jt lengkap.",
                "Permintaan tambahan mulai masuk.\n" +
                "Kas masih cukup untuk satu hari."));

            day.Reports.Add(MakeReport(
                "Verifikator",
                "Sari / Verifikator",
                "Lengkap  •  08:00",
                "Dua berkas besar belum lengkap.",
                "Selisih kas Rp 0.",
                "Damkar, Water Bombing, Logistik disahkan.",
                "CV 480jt — harga di atas benchmark.\n" +
                "N95 75jt — dokumen belum lengkap.",
                "Dua kuitansi masuk.",
                "Lobi CV mulai terlihat."));

            day.Reports.Add(MakeReport(
                "Koordinator Posko",
                "Yanto / Posko Pulang Pisau",
                "Lengkap  •  07:50",
                "Titik panas bertambah di dua desa.",
                "Tidak ada data keuangan.",
                "Damkar 45jt, WB 30jt.",
                "Tidak ada.",
                "Logistik 20jt terpakai 15jt.",
                "Pulang Pisau naik dari 4 ke 6 titik.\n" +
                "Angin berubah ke tenggara."));

            return day;
        }

        private static string FormatMinute(int minuteOfDay)
        {
            var hour = Mathf.Clamp(minuteOfDay / 60, 0, 23);
            var minute = Mathf.Clamp(minuteOfDay % 60, 0, 59);
            return hour.ToString("00") + ":" + minute.ToString("00");
        }

        private static string RiskNote(string airQuality)
        {
            switch (airQuality)
            {
                case "Kritis":
                    return "Risiko ISPA tinggi. Prioritaskan oksigen, masker, dan evakuasi kelompok rentan.";
                case "Sangat Buruk":
                    return "Risiko ISPA meningkat. Batasi aktivitas luar ruang dan tambah stok masker.";
                case "Buruk":
                    return "Asap pekat. Warga rentan perlu dipantau dan logistik masker ditambah.";
                default:
                    return "Kualitas udara sedang. Pemantauan hotspot dan logistik rutin tetap berjalan.";
            }
        }

        private static string Money(long value)
        {
            return "Rp " + value.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
        }

        private static SubordinateReportData MakeReport(
            string role,
            string author,
            string status,
            string summary,
            string balance,
            string approved,
            string rejected,
            string accountability,
            string risks)
        {
            return new SubordinateReportData
            {
                Role = role,
                Author = author,
                Status = status,
                Summary = summary,
                Sections = new[]
                {
                    new ReportSectionData("Saldo", balance),
                    new ReportSectionData("Disahkan", approved),
                    new ReportSectionData("Ditolak", rejected),
                    new ReportSectionData("Pertanggungjawaban", accountability),
                    new ReportSectionData("Risiko", risks)
                }
            };
        }
    }
}
