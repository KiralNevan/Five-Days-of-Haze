# Audit Istilah & Data — Hari 1

Dokumen kerja untuk T-D2. Jangan mengubah kode; catat temuan saja.
Setiap baris wajib punya `file:line` dan kutipan.

## Cara mencari

1. Buka folder proyek di VS Code.
2. Tekan Ctrl+Shift+F (Find in Files), bukan Ctrl+F.
3. Cari satu per satu:
   - istilah anggaran selain "anggaran", "batas anggaran", "total anggaran";
   - `310.000.000`, `310000000`, `Rp 310 juta`, `310 jt`;
   - `10.000.000.000`, `10000000000`, `Rp 10 M`, `10 miliar`;
   - `12 titik`, `hotspotCount`, `Titik panas`.
4. Catat file, baris, dan kutipan di tabel.
5. Jangan mengedit file. Usulan perbaikan ditulis di kolom "Usulan".

Catatan: `Rp 10 M` bisa berarti 10 juta atau 10 miliar. Tulis interpretasinya
di kolom Catatan; jangan menebak.

## Tabel 1 — Istilah anggaran

| No | File:line | Kutipan | Konteks | Usulan | Prioritas |
|----|-----------|---------|---------|--------|-----------|
| 1 | | | | | Tinggi / Sedang / Rendah |

## Tabel 2 — Nominal

| No | File:line | Nilai | Konteks | Konsisten dengan 310 juta? | Catatan |
|----|-----------|-------|---------|----------------------------|---------|
| 1 | | | | Ya / Tidak | |

## Tabel 3 — Data hotspot

| No | Sumber | Nama | Jumlah titik | PM2.5 | Catatan |
|----|--------|------|--------------|-------|---------|
| 1 | `SO_Day_01.asset` | | | | |
| 2 | `SipdDemoData.cs` | | | | |

## Tabel 4 — Teks dan angka lain

| No | File:line | Kutipan | Masalah | Usulan |
|----|-----------|---------|---------|--------|
| 1 | | | | |

## Temuan awal (verifikasi ulang)

Temuan berikut sudah terlihat, tetapi tetap dicek ulang dan dilengkapi:

| File:line | Nilai / isi | Catatan |
|-----------|-------------|---------|
| `Assets/_Project/Data/Config/BudgetConfig.asset:16` | `totalBudget: 310000000` | Dipakai runtime Hari 1 |
| `Assets/_Project/Scripts/Budgeting/BudgetSettings.cs:20` | `totalBudget = 310_000_000L` | Default settings |
| `Assets/_Project/Scripts/UI/SipdDemoData.cs:181` | `Total anggaran : Rp 310.000.000` | Teks arsip H-1 |
| `Assets/_Project/Scripts/UI/SipdDemoData.cs:275` | `Total anggaran : Rp 310.000.000` | Teks arsip H-2 |
| `Assets/Docs/GDD_Five_Days_of_Haze_Complete.md` | "Rp 10 Miliar" | Desain menyebut 10 miliar |
| `Assets/_Project/Scripts/Editor/OfficeTrialBuilder.cs:124` | `Rp 10.000.000.000` | Editor builder, bukan runtime |
| `Assets/_Project/Scripts/Editor/BureaucracyUiRevamp.cs:587` | `Rp 310.000.000` | Editor revamp, bukan runtime |

## Ringkasan

- Istilah lama ditemukan: ... kali
- Nominal 310 juta ditemukan: ... kali
- Nominal 10 miliar ditemukan: ... kali
- Data hotspot cocok? Ya / Tidak
- Rekomendasi: ...

## Catatan keputusan

Untuk demo Hari 1, rekomendasi sementara adalah mempertahankan total anggaran
Rp 310.000.000 karena default pos, objective Rp 62 juta, dan teks SIPD sudah
konsisten. Kalau tim memilih Rp 10 miliar, semua default pos dan target
objective harus diskalakan ulang. Jangan ubah angka sebelum ada keputusan.
