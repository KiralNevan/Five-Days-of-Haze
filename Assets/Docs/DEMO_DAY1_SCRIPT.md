# Skrip Demo Hari 1 — 8 Menit

Dokumen ini untuk presenter. Isi bagian kosong, lalu uji sekali dari awal.
Target: satu hari penuh dari 09:00 sampai ringkasan 17:00 dalam 8 menit nyata.

## Kontrol

| Aksi | Tombol |
|------|--------|
| Melihat sekeliling | Gerakkan mouse |
| Berinteraksi | E |
| Menutup overlay / kembali ke meja | Esc |
| Tab SIPD: Alokasi, Hotspot, Realisasi, Pengajuan | F1, F2, F3, F4 |
| Memilih tombol atau pilihan telepon | Klik mouse |

Catatan: pemain tidak berjalan (tidak ada WASD). Semua interaksi dilakukan dari
meja dengan mengarahkan pandangan. Pilihan telepon saat ini diklik; teks "Tekan
angka 1, 2, atau 3" belum berfungsi dan perlu dicatat di QA.

## Sebelum mulai

- [ ] Scene `Assets/_Project/Scenes/Office.unity` atau build `.exe` sudah siap.
- [ ] Console bersih, tidak ada error merah.
- [ ] Resolusi 1920×1080, layar penuh.
- [ ] Mulai dari hari baru (reload scene), bukan state sebelumnya.
- [ ] Urutan dokumen sudah dicek. Saat ini CV bisa muncul pertama; skrip ini
      tetap bekerja asalkan Tab Hotspot dibuka sebelum CV disetujui.
- [ ] `QA_DAY1.md` tersedia untuk mencatat bug.
- [ ] Kalau `DemoControls` sudah ada: F8 +15 menit, F9 +1 jam, F7 Kecurigaan 95,
      F6 Korupsi 50. Gunakan hanya untuk menyusul waktu.

## Timeline

| Waktu real | Jam game | Aksi | Narasi |
|------------|----------|------|--------|
| 0:00 | 09:00 | Mulai, tunjukkan HUD dan agenda | "Hari pertama. Anda mengelola anggaran darurat kebakaran." |
| 0:30 | 09:30 | Buka monitor, buka SIPD, Tab Alokasi | "Total anggaran 310 juta. Empat pos yang harus dibagi." |
| 0:50 | 09:50 | Geser Damkar ke 50 jt, tunjukkan peringatan | "Kalau Damkar terlalu kecil, sistem memberi peringatan." |
| 1:00 | 10:00 | Naikkan Damkar ke 62 jt, klik SAHKAN ALOKASI | "Minimal 62 juta. Setelah disahkan, alokasi terkunci." |
| 1:20 | 10:20 | Tekan F2, tunjukkan peta hotspot | "Dua belas titik panas. Pulang Pisau paling kritis." |
| 1:35 | 10:35 | Tekan Esc, kembali ke meja | "Bukti hotspot ini akan menentukan keputusan berikutnya." |
| 1:40 | 10:40 | Telepon Dedi berdering; tekan E, pilih "Minta tunggu prosedur" | "Dedi butuh dana cepat. Prosedur tetap harus dilalui." |
| 2:10 | 11:10 | Buka tumpukan dokumen | "Empat berkas masuk hari ini." |
| 2:20 | 11:20 | Setujui CV dengan alasan "Didukung data hotspot" | "CV lolos karena hotspot sudah dicek. Tapi korupsi naik." |
| 2:50 | 11:50 | Setujui memo Damkar | "Damkar disetujui karena mendesak dan sesuai RAB." |
| 3:20 | 12:20 | Setujui Surat RS Darurat | "Oksigen untuk rumah sakit darurat." |
| 3:50 | 12:50 | Setujui Proposal Masker N95 | "Masker untuk warga. Empat dokumen selesai." |
| 4:20 | 13:20 | Tekan Esc, buka monitor lagi | "Sisa waktu untuk memeriksa laporan." |
| 4:40 | 13:40 | Tekan F3 (Realisasi), lalu F4 (Pengajuan) | "Dua tab ini read-only: arsip bawahan dan laporan harian." |
| 5:20 | 14:20 | Tekan Esc; tunjukkan agenda dan meter | "Semua target utama selesai; korupsi dan kecurigaan naik." |
| 6:10 | 15:10 | Telepon Budi berdering; tekan E | "Godaan terbesar hari ini." |
| 6:20 | 15:20 | Pilih "Terima tawaran" | "Korupsi naik 8, kecurigaan naik 4." |
| 7:00 | 16:00 | Tunjukkan HUD, jelaskan konsekuensi | "Hari ini selesai, tapi jejaknya tersimpan." |
| 7:50 | 16:50 | Diam, biarkan jam berjalan | "Tunggu ringkasan harian." |
| 8:00 | 17:00 | Ringkasan muncul; baca dan klik Tutup | "Ringkasan Hari 1. Besok keputusan ini masih terasa." |

## Langkah rinci

### 1. Pembukaan (0:00–0:30)

1. Tekan Play atau jalankan build.
2. Jangan klik apa pun selama 5 detik pertama.
3. Tunjuk HUD: jam 09:00, tanggal, "HARI 1 DARI 5", Korupsi 0%, Kecurigaan 0%.
4. Tunjuk agenda: objective yang terbuka, 12 titik panas, PM2.5 Sedang.

Narasi: "Anda Arya, pejabat anggaran darurat. Hari ini ada empat berkas, dua
telepon, dan satu batas anggaran yang harus dijaga."

### 2. Alokasi anggaran (0:30–1:20)

1. Arahkan pandangan ke monitor, tekan E.
2. Klik ikon "SIPD Kalteng" di desktop.
3. Tekan F1 untuk Tab Alokasi.
4. Tunjuk total Rp 310.000.000 dan empat pos.
5. Geser slider Damkar ke sekitar 50 juta.
6. Tunjuk teks peringatan: porsi Damkar di bawah 20%.
7. Geser slider Damkar ke 62 juta; peringatan hilang.
8. Klik "SAHKAN ALOKASI".
9. Tunjuk status "TERSIMPAN & TERKUNCI" dan slider yang mati.

Narasi: "Batas anggaran 310 juta. Damkar minimal 62 juta. Setelah disahkan,
tidak bisa diubah lagi hari ini."

### 3. Hotspot (1:20–1:40)

1. Tekan F2.
2. Tunjuk peta, 8 wilayah, total 12 titik.
3. Tunjuk Pulang Pisau: 5 titik, PM2.5 152, status kritis gambut.
4. Tekan Esc.

Narasi: "Ini bukti lapangan. Nanti kita lihat apakah klaim CV masuk akal."

### 4. Telepon Dedi (1:40–2:10)

1. Saat telepon berdering, arahkan pandangan ke telepon, tekan E.
2. Baca nama, jam 10:40, dan kutipan.
3. Klik "Minta tunggu prosedur".
4. Panel tertutup; agenda O1-04 selesai.

Narasi: "Dedi butuh selang sekarang. Prosedur menambah kecurigaan sedikit, tapi
menolak percepatan yang tidak resmi."

### 5. Dokumen (2:10–4:30)

1. Arahkan pandangan ke tumpukan dokumen, tekan E.
2. Dokumen pertama muncul. Catat judulnya.
3. Untuk setiap dokumen: klik SETUJUI, lalu pilih alasan yang sesuai:
   - CV: "Didukung data hotspot".
   - Damkar: "Mendesak dan sesuai RAB".
   - RS Darurat: "Mendesak dan sesuai RAB".
   - N95: "Mendesak dan sesuai RAB".
4. Klik "SETUJUI BERKAS".
5. Dokumen berikutnya terbuka otomatis. Ulangi sampai empat dokumen selesai.
6. Setelah layar "arsip lengkap", tekan Esc.

Timeline di atas mengasumsikan CV muncul pertama (urutan scene saat ini).
Kalau urutan dokumen sudah diperbaiki, CV bisa muncul terakhir; sesuaikan
urutan langkah, tetapi tetap setujui CV setelah Tab Hotspot dibuka.

Narasi: "CV lolos karena hotspot sudah dicek. Objective tersembunyi O1-06
terbuka. Tapi korupsi naik 4. Tiga dokumen lain disetujui; oksigen RS selesai."

Catatan: jika urutan dokumen berbeda, tetap setujui CV setelah Tab Hotspot
dibuka. O1-06 hanya selesai kalau CV disetujui, bukan ditolak.

### 6. Tab Realisasi dan Pengajuan (4:30–5:20)

1. Buka monitor lagi, buka SIPD.
2. Tekan F3, tunjukkan arsip laporan bawahan.
3. Tekan F4, tunjukkan laporan harian.
4. Tekan Esc.

Narasi: "Dua tab ini read-only. Fungsinya memberi konteks, bukan mengubah
anggaran."

### 7. Telepon Budi (6:10–7:00)

1. Saat telepon berdering, tekan E.
2. Baca tawaran: tenangkan briefing, dapat kuitansi konsultan Rp 150 juta.
3. Pilih "Terima tawaran" untuk jalur korupsi.
   Alternatif: "Laporkan" untuk jalur bersih.
4. Panel tertutup; HUD Korupsi naik 8, Kecurigaan naik 4.

Narasi: "Ini inti permainan: keputusan cepat yang menguntungkan diri sendiri.
Kalau diterima, korupsi naik. Kalau dilaporkan, kecurigaan turun."

### 8. Penutup (7:00–8:00)

1. Tunjuk HUD: Korupsi dan Kecurigaan.
2. Tunjuk agenda: hitungan objective selesai.
3. Tunggu sampai jam 17:00.
4. Ringkasan muncul. Baca jumlah selesai/terlewat.
5. Klik "Tutup Ringkasan".
6. Berhenti; jangan menekan E lagi.

Narasi: "Hari pertama selesai. Ringkasan ini yang akan dibawa ke hari kedua."

## Jalur OTT (opsional, setelah DemoControls ada)

1. Reload Hari 1.
2. Tekan F7 (Kecurigaan menjadi 95).
3. Tolak Surat RS Darurat (+5) atau picu `budget.imbalance` (+5).
4. Kecurigaan 100; OTT muncul.
5. Tunjukkan layar OTT, lalu klik "Muat Ulang Hari".

Tanpa DemoControls, OTT tidak bisa dipicu dalam demo normal. Jangan janjikan
adegan ini kalau alat uji belum ada.

## Rencana cadangan

| Masalah | Tindakan |
|---------|----------|
| Ikon SIPD tidak merespons | Klik Start, pilih SIPD; atau klik taskbar SIPD |
| Slider tidak bergerak | Klik track slider, bukan hanya drag |
| Tombol SAHKAN ALOKASI mati | Pastikan Damkar 62 juta dan belum pernah commit |
| Dokumen tidak terbuka | Arahkan tepat ke tumpukan, tekan E; Esc lalu coba lagi |
| Telepon tidak berdering | Cek jam game; telepon berbunyi saat 10:40 dan 15:10 |
| Pilihan telepon tidak bisa diklik | Esc, buka telepon lagi; kalau tetap gagal, lewati dan catat |
| Ringkasan tidak muncul | Tunggu 17:00; kalau macet, catat sebagai blocker |
| Waktu tertinggal | Gunakan F8/F9 kalau DemoControls ada; kalau tidak, percepat narasi |
| OTT tidak muncul | Normal tanpa alat uji; lewati |

## Kalimat penutup

"Hari pertama selesai. Setiap keputusan hari ini tersimpan di ringkasan, dan
besok Anda harus menghadapi konsekuensinya."
