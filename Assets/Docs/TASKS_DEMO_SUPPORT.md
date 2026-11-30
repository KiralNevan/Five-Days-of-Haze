# Tugas Demo Support — Hari 1

Dokumen ini untuk rekan yang membantu menyiapkan demo Hari 1.
Semua tugas bersifat non-coding, kecuali T-D4 yang opsional.
Hanya boleh menyentuh `Assets/Docs/` dan `Assets/Screenshots/QA/`.

## Aturan main

- Jangan mengubah `Assets/_Project/Scripts`, `Scenes`, `Prefabs`, `Data`,
  `ProjectSettings`, atau `Packages`.
- Jangan memperbaiki bug sendiri. Catat di `QA_DAY1.md`.
- Jangan commit ke `main`. Buat branch `docs/demo-support-<nama>`.
- Gunakan istilah "anggaran", "batas anggaran", atau "total anggaran".
  Jangan memakai istilah lama yang dilarang di `AGENTS.md`.
- Fokus Hari 1. Jangan menguji siklus 5 hari.
- Bahasa dokumen: Indonesia. Nama file dan identifier kode tetap bahasa Inggris.

## Daftar tugas

| ID | Tugas | Output | Estimasi | Butuh Unity |
|----|-------|--------|----------|-------------|
| T-D1 | QA Hari 1 | `QA_DAY1.md` + screenshot | ½ hari | Ya |
| T-D2 | Audit istilah & data | `AUDIT_ISTILAH.md` | ½ hari | Tidak |
| T-D3 | Skrip demo 8 menit | `DEMO_DAY1_SCRIPT.md` | ½ hari | Tidak |
| T-D4 | 4 EditMode test (opsional) | file baru di `Tests/EditMode/` | ½–1 hari | Ya |

Urutan yang disarankan: **T-D2 → T-D3 → T-D1**. T-D4 hanya kalau T-D1 sampai
T-D3 sudah selesai dan rekan ingin belajar coding.

## T-D1 — QA Hari 1

**Tujuan:** menemukan semua hal yang membuat demo 8 menit gagal.

**Cara:**

1. Buka `Assets/_Project/Scenes/Office.unity`, tekan Play.
2. Jalankan `DEMO_DAY1_SCRIPT.md` dari awal sampai ringkasan 17:00.
3. Isi tabel di `QA_DAY1.md`. Setiap temuan wajib punya screenshot.
4. Ulangi sekali dari awal (fresh Play) untuk memastikan temuan bisa
   direproduksi.

**Selesai kalau:**

- Semua baris checklist berstatus Lulus / Gagal / Belum ada.
- Ada satu dry run 8 menit yang tercatat durasinya.
- Setiap bug punya langkah reproduksi yang bisa diikuti orang lain.
- Screenshot tersimpan di `Assets/Screenshots/QA/` dengan nama
  `D1_<nomor>_<topik>.png`.

**Catatan:** tutorial 5 langkah, pop-up kebocoran audit, tombol time-skip, dan audio
memang belum ada. Peringatan porsi Damkar di tab Alokasi sudah ada. Tulis "Belum ada",
bukan "Gagal".

## T-D2 — Audit istilah & data

**Tujuan:** memastikan bahasa dan angka konsisten sebelum demo.

**Cara:** buka `AUDIT_ISTILAH.md`, ikuti instruksinya. Singkatnya:

1. Cari semua istilah anggaran selain "anggaran", "batas anggaran", dan
   "total anggaran" di `Assets/_Project` dan `Assets/Docs`.
2. Catat semua nominal 310 juta dan 10 miliar, beserta `file:line`.
3. Bandingkan nama hotspot di `SO_Day_01.asset` dengan `SipdDemoData.cs`.
4. Jangan mengubah kode. Cukup catat temuan dan usulan.

**Selesai kalau:** setiap baris punya `file:line`, kutipan, dan usulan; tidak ada
klaim tanpa bukti.

## T-D3 — Skrip demo 8 menit

**Tujuan:** orang lain bisa menjalankan demo tanpa dipandu langsung.

**Cara:** isi `DEMO_DAY1_SCRIPT.md`:

1. Tulis urutan aksi per menit, termasuk tombol yang ditekan.
2. Tulis kalimat narasi yang diucapkan presenter.
3. Tulis rencana cadangan untuk setiap tahap yang rawan gagal.
4. Uji skrip sekali di Editor, catat bagian yang membingungkan.

**Selesai kalau:** satu orang yang belum pernah melihat game bisa mengikuti
dokumen ini dari awal sampai ringkasan tanpa bertanya.

## T-D4 — 4 EditMode test (opsional)

**Tujuan:** latihan coding yang aman, tanpa menyentuh kode produksi.

**Cara:**

1. Baca `Assets/_Project/Tests/EditMode/BudgetManagerTests.cs` dan
   `ObjectiveSystemTests.cs` sebagai contoh.
2. Buat file baru di `Assets/_Project/Tests/EditMode/` untuk `DocumentSystem`
   dan `PhoneSystem`.
3. Tulis 4 test: buka dokumen berikutnya, stamp approve, stamp reject, dan
   panggilan telepon selesai.
4. Jalankan Unity Test Runner (EditMode).

**Selesai kalau:** 4 test baru lulus, tidak ada test lama yang rusak, dan tidak
ada file produksi yang berubah.

## Serah terima

Setelah selesai, kirim:

- path ketiga dokumen;
- daftar bug blocker (kalau ada);
- satu screenshot ringkasan 17:00;
- catatan bagian skrip yang perlu diperbaiki.

Jangan merge sendiri. Minta review dulu.
