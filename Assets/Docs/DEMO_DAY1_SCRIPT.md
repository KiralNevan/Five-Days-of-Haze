# Skrip Demo Hari 1 — 8 Menit

Dokumen ini untuk presenter. Target: satu hari penuh dari **09:00 sampai ringkasan 17:00**
dalam 8 menit nyata. Agenda muncul satu per satu, rapat koordinasi dimulai otomatis pukul
11:00, dan laporan harian baru bisa dikirim pukul 15:30.

## Kontrol

| Aksi | Tombol |
|------|--------|
| Melihat sekeliling | Gerakkan mouse |
| Berinteraksi | E |
| Menutup overlay / kembali ke meja | Esc |
| Tab SIPD: Alokasi Anggaran, Sebaran Hotspot, Arsip Harian, Laporan Harian | F1, F2, F3, F4 |
| Memilih tombol, pilihan telepon, atau keputusan rapat | Klik mouse |

Catatan: pemain mulai duduk di meja. Tekan **C** untuk berdiri (arahkan pandangan ke kursi),
**WASD** untuk berjalan, dan **E** untuk duduk/interaksi. Esc **tidak** menutup jendela
rapat; rapat hanya bisa ditutup lewat tombol **TUTUP RAPAT** setelah keputusan dipilih.

## Sebelum mulai

- [ ] Scene `Assets/_Project/Scenes/Office.unity` atau build `.exe` sudah siap.
- [ ] Console bersih, tidak ada error merah.
- [ ] Resolusi 1920×1080, layar penuh.
- [ ] Mulai dari hari baru lewat `Tools/Five Days/Reset Save`; reload scene tetap memuat save.
- [ ] `SO_Day_01` sudah terpasang di `GameRoot` agar agenda, rapat, dan laporan muncul.
- [ ] Berkas muncul bertahap: memo Damkar pukul 10:00, surat RS dan N95 pukul 13:30,
      kuitansi CV pukul 15:00.
- [ ] Rapat koordinasi dimulai otomatis pukul 11:00. Jam kantor **tetap berjalan** selama rapat.
- [ ] Laporan harian bisa diisi lebih awal, tetapi tombol kirim aktif setelah 15:30.
- [ ] `QA_DAY1.md` tersedia untuk mencatat bug.
- [ ] Kalau `DemoControls` tersedia (development build): F8 +15 menit, F9 +1 jam,
      F7 Kecurigaan 95, F6 Korupsi 50. Aksi berbahaya memakai Ctrl: Ctrl+F8 ending,
      Ctrl+F6 lanjut hari, Ctrl+F9 reset. Gunakan hanya untuk menyusul waktu.

## Timeline

| Waktu real | Jam game | Aksi | Narasi |
|------------|----------|------|--------|
| 0:00 | 09:00 | Mulai, tunjukkan HUD dan agenda | "Hari pertama. Anda mengelola anggaran darurat kebakaran." |
| 0:20 | 09:20 | Buka monitor, masuk SIPD, tekan F3 (Arsip Harian) | "Baca arsip bawahan sebelum menentukan prioritas." |
| 0:35 | 09:35 | Tekan F1 (Alokasi Anggaran), tunjukkan total 310 juta | "Empat pos yang harus dibagi." |
| 0:50 | 09:50 | Geser Damkar ke 62 juta, klik SAHKAN ALOKASI | "Batas anggaran Damkar 62 juta. Setelah disahkan, terkunci." |
| 1:05 | 10:05 | Tekan Esc, buka tumpukan dokumen, setujui memo Damkar | "Berkas pertama baru masuk pukul 10:00." |
| 1:30 | 10:30 | Tekan Esc, kembali ke meja | "Berkas berikutnya menunggu jam masuknya." |
| 1:40 | 10:40 | Telepon Dedi berdering; tekan E, pilih "Minta tunggu prosedur" | "Dedi butuh dana cepat. Prosedur tetap harus dilalui." |
| 2:00 | 11:00 | Rapat koordinasi terbuka otomatis; tunjukkan peserta dan agenda | "Jam kantor tetap berjalan. Arya harus menetapkan prioritas." |
| 2:15 | 11:15 | Pilih "Fokuskan anggaran ke Pulang Pisau" | "Keputusan rapat menurunkan kecurigaan." |
| 2:30 | 11:30 | Baca notulen, klik TUTUP RAPAT | "Jam kantor kembali berjalan." |
| 2:45 | 12:00 | Buka monitor, tekan F2 (Sebaran Hotspot), pilih Pulang Pisau | "Dua belas titik panas; Pulang Pisau paling kritis." |
| 3:05 | 12:20 | Tekan Esc, kembali ke meja | "Agenda istirahat selesai." |
| 3:20 | 13:30 | Buka dokumen, setujui Surat RS Darurat | "Oksigen untuk rumah sakit darurat." |
| 3:45 | 13:55 | Setujui Proposal Masker N95 | "Masker untuk warga; kecurigaan turun." |
| 4:00 | 14:10 | Telepon Pak Surya berdering; tekan E, pilih "Kirim laporan awal" | "Atasan meminta laporan lebih awal." |
| 4:20 | 14:40 | Tekan Esc, kembali ke meja | "Sisa waktu untuk berkas terakhir." |
| 4:35 | 15:00 | Buka kuitansi CV Cahaya Logistik | "Berkas terakhir baru masuk pukul 15:00." |
| 4:50 | 15:10 | Telepon Budi berdering; tekan E, pilih "Terima tawaran" | "Korupsi naik 8, kecurigaan naik 4." |
| 5:10 | 15:30 | Buka monitor, tekan F4 (Laporan Harian) | "Laporan baru bisa dikirim pukul 15:30." |
| 5:30 | 15:50 | Isi enam kolom, klik KIRIM LAPORAN | "Laporan dibandingkan dengan arsip dan fakta lapangan." |
| 6:30 | 16:30 | Tunjukkan HUD dan agenda 6/6 | "Semua agenda hari ini selesai." |
| 7:50 | 16:50 | Diam, biarkan jam berjalan | "Tunggu ringkasan harian." |
| 8:00 | 17:00 | Ringkasan muncul; baca dan klik Tutup | "Ringkasan Hari 1. Besok keputusan ini masih terasa." |

Jam game bisa bergeser sedikit karena aksi pemain. Gunakan `DemoControls` hanya untuk
menyusul waktu, bukan untuk melompati agenda.

## Langkah rinci

### 1. Pembukaan (0:00–0:30)

1. Tekan Play atau jalankan build.
2. Jangan klik apa pun selama 5 detik pertama.
3. Tunjuk HUD: jam 09:00, tanggal, "HARI 1 DARI 5", Korupsi 0%, Kecurigaan 0%.
4. Tunjuk agenda: hanya kegiatan 09:00 yang terlihat. Kegiatan berikutnya muncul setelah
   kegiatan sebelumnya selesai.

Narasi: "Anda Arya, pejabat anggaran darurat. Hari ini ada empat berkas, tiga telepon,
satu rapat koordinasi, dan satu laporan harian yang harus dikirim sebelum pulang."

### 2. Arsip dan alokasi anggaran (0:30–1:05)

1. Arahkan pandangan ke monitor, tekan E.
2. Klik ikon "SIPD Kalteng" di desktop.
3. Tekan F3 untuk **Arsip Harian**; tunjukkan arsip laporan bawahan.
4. Tekan F1 untuk **Alokasi Anggaran**.
5. Tunjuk total Rp 310.000.000 dan empat pos.
6. Geser slider Damkar ke sekitar 50 juta; tunjukkan peringatan porsi Damkar.
7. Geser slider Damkar ke 62 juta; peringatan hilang.
8. Klik **SAHKAN ALOKASI**.
9. Tunjuk status "TERSIMPAN & TERKUNCI" dan slider yang mati.
10. Agenda 09:00 selesai: arsip sudah dibuka dan anggaran sudah disahkan.
11. Tekan Esc untuk kembali ke meja.

Narasi: "Membaca arsip saja tidak cukup. Arya juga harus mengunci alokasi anggaran.
Setelah disahkan, keputusan hari ini tidak bisa diubah lagi."

### 3. Memo Damkar (10:00–10:30)

1. Arahkan pandangan ke tumpukan dokumen, tekan E.
2. Dokumen pertama adalah **Memo Kebutuhan Damkar**. Berkas ini baru tersedia pukul 10:00.
3. Pilih alasan **"Mendesak dan sesuai RAB"**, lalu klik **SETUJUI BERKAS**.
4. Tunjuk Kecurigaan turun 2 dan agenda 10:00 selesai.
5. Berkas berikutnya belum tersedia; layar akan menampilkan jam masuk berikutnya.
6. Tekan Esc.

Narasi: "Berkas masuk sesuai jam kantor. Arya tidak bisa menumpuk semua pekerjaan di
awal shift."

### 4. Telepon Dedi (10:40–11:00)

1. Saat telepon berdering, arahkan pandangan ke telepon, tekan E.
2. Baca nama, jam 10:40, dan kutipan.
3. Klik **"Minta tunggu prosedur"**.
4. Panel tertutup. Kecurigaan naik 2, tetapi Arya tidak melanggar prosedur.

Narasi: "Dedi butuh selang sekarang. Prosedur menambah kecurigaan sedikit, tetapi
menolak percepatan yang tidak resmi."

### 5. Rapat koordinasi darurat (11:00–11:30)

1. Pukul 11:00 jendela rapat terbuka otomatis. Jam kantor tetap berjalan.
2. Tunjuk peserta: Pak Surya, Dedi, Bu Ratna, dr. Sari, dan perwakilan BPBD.
3. Tunjuk agenda: konfirmasi titik panas, prioritas anggaran, koordinasi bantuan.
4. Baca situasi: dua belas titik panas, angin bergerak ke permukiman.
5. Pilih **"Fokuskan anggaran ke Pulang Pisau"**. Kecurigaan turun 3.
6. Baca notulen rapat.
7. Klik **TUTUP RAPAT**; jam kantor terus berjalan seperti sebelumnya.

Narasi: "Rapat ini bukan sekadar dialog. Keputusan Arya langsung mengubah meter dan
mengunci prioritas anggaran darurat."

Catatan: jangan menekan Esc untuk menutup rapat. Tombol Esc sengaja dimatikan selama
rapat agar keputusan tidak terlewat.

### 6. Hotspot dan istirahat (12:00–12:20)

1. Buka monitor lagi, masuk SIPD.
2. Tekan F2 untuk **Sebaran Hotspot**.
3. Tunjuk peta, 8 wilayah, total 12 titik.
4. Klik Pulang Pisau: 5 titik, PM2.5 152, status kritis gambut.
5. Tekan Esc. Agenda 12:00 selesai.

Narasi: "Ini bukti lapangan yang nanti dipakai untuk menilai klaim kuitansi dan laporan."

### 7. Berkas siang (13:30–14:00)

1. Buka tumpukan dokumen.
2. **Surat RS Darurat** tersedia pukul 13:30. Pilih alasan **"Mendesak dan sesuai RAB"**,
   lalu klik **SETUJUI BERKAS**. Kecurigaan turun 3; agenda 13:30 selesai.
3. **Proposal Masker N95** juga tersedia. Setujui dengan alasan yang sama.
   Kecurigaan turun 2.
4. Kuitansi CV belum tersedia; layar menampilkan jam masuk pukul 15:00.
5. Tekan Esc.

Narasi: "Dua berkas siang ini menurunkan kecurigaan karena memang mendesak dan sesuai
RAB. Tetapi kuitansi CV masih menunggu."

### 8. Telepon Pak Surya (14:10–14:40)

1. Saat telepon berdering, tekan E.
2. Baca permintaan atasan: laporan hari ini diminta lebih awal.
3. Pilih **"Kirim laporan awal"**. Kecurigaan turun 1.
   Alternatif: "Tunda" menaikkan kecurigaan 2.
4. Panel tertutup.

Narasi: "Atasan ingin angka cepat. Arya bisa mengirim laporan awal atau menunda dan
menanggung risikonya."

### 9. Kuitansi CV dan telepon Budi (15:00–15:30)

1. Pukul 15:00, buka tumpukan dokumen. **Kuitansi CV Cahaya Logistik** tersedia.
2. Pilih alasan **"Didukung data hotspot"**, lalu klik **SETUJUI BERKAS**.
   Korupsi naik 4, kecurigaan naik 2.
   Alternatif bersih: tolak kuitansi; kecurigaan turun 1.
3. Pukul 15:10, telepon Budi berdering. Tekan E.
4. Baca tawaran: tenangkan briefing, dapat kuitansi konsultan Rp 150 juta.
5. Pilih **"Terima tawaran"**. Korupsi naik 8, kecurigaan naik 4.
   Alternatif bersih: "Laporkan" menurunkan kecurigaan 2.
6. Panel tertutup.

Narasi: "Ini inti permainan: keputusan cepat yang menguntungkan diri sendiri. Kalau
diterima, korupsi naik. Kalau dilaporkan, kecurigaan turun."

### 10. Laporan harian (15:30–16:30)

1. Buka monitor, masuk SIPD.
2. Tekan F4 untuk **Laporan Harian**.
3. Tunjuk enam isian manual dan panel **FAKTA LAPANGAN** di kanan.
4. Isi sesuai fakta:
   - Saldo kas: `Rp 190.000.000`
   - Titik panas terdeteksi: `12`
   - Kualitas udara: `Sedang`
   - Penyebab: `Pembukaan lahan`
   - Kasus ISPA: `28`
   - Serapan anggaran: `Sesuai realisasi`
5. Sebelum 15:30, tombol **KIRIM LAPORAN** menolak dengan pesan jam pengiriman.
6. Setelah 15:30, klik **KIRIM LAPORAN**.
7. Tunjuk status terkirim dan agenda 15:30 selesai.

Narasi: "Laporan ini dibandingkan dengan arsip, data satelit, dan kas harian. Isian yang
menyimpang mencatat risiko audit lebih tinggi; penyimpangan besar bisa memicu audit."

### 11. Penutup (16:30–17:00)

1. Tekan Esc, kembali ke meja.
2. Tunjuk HUD: Korupsi dan Kecurigaan.
3. Tunjuk agenda: 6 dari 6 kegiatan selesai.
4. Diam dan biarkan jam berjalan sampai 17:00.
5. Ringkasan muncul. Baca jumlah selesai/terlewat.
6. Klik **"Lanjut ke Hari Berikutnya"** jika ingin melanjutkan; untuk berhenti, cukup tutup
   jendela demo tanpa menekan tombol itu.
7. Berhenti; jangan menekan E lagi.

Narasi: "Hari pertama selesai. Ringkasan ini yang akan dibawa ke hari kedua."

## Jalur alternatif

### Jalur bersih

- Tolak kuitansi CV.
- Laporkan tawaran Budi.
- Kirim laporan tepat waktu.
- Hasil: Korupsi tetap 0%; Kecurigaan lebih rendah.

### Jalur OTT (opsional, setelah DemoControls ada)

1. Jalankan `Tools/Five Days/Reset Save`, lalu Play Hari 1.
2. Tekan F7 (Kecurigaan menjadi 95). Inspektur langsung datang.
3. Selesaikan interogasi dengan jawaban fatal, atau naikkan kecurigaan ke 100.
4. OTT muncul setelah hasil interogasi ditutup.
5. Tunjukkan layar OTT, lalu klik "Muat Ulang Hari".

Tanpa DemoControls, OTT tidak bisa dipicu dalam demo normal. Jangan janjikan adegan ini
kalau alat uji belum ada.

## Rencana cadangan

| Masalah | Tindakan |
|---------|----------|
| Ikon SIPD tidak merespons | Klik Start, pilih SIPD; atau klik taskbar SIPD |
| Slider tidak bergerak | Klik track slider, bukan hanya drag |
| Tombol SAHKAN ALOKASI mati | Pastikan Damkar 62 juta dan belum pernah commit |
| Dokumen tidak terbuka | Cek jam game: Damkar 10:00, RS/N95 13:30, CV 15:00 |
| Dokumen berikutnya terkunci | Itu normal; lanjutkan agenda dan kembali saat jamnya tiba |
| Telepon tidak berdering | Tunggu jitter: Dedi 10:40 ±3, atasan 14:10 ±4, Budi 15:10 ±3 |
| Pilihan telepon tidak bisa diklik | Esc, buka telepon lagi; kalau tetap gagal, lewati dan catat |
| Rapat tidak muncul | Pastikan `SO_Day_01` terpasang dan jam mencapai 11:00 |
| Esc tidak menutup rapat | Itu disengaja; pilih keputusan lalu klik TUTUP RAPAT |
| Tombol KIRIM LAPORAN menolak | Tunggu sampai 15:30; isian boleh diisi lebih awal |
| Isian laporan ditolak | Ikuti format: rupiah tanpa titik desimal, titik panas berupa angka, pilihan persis |
| Ringkasan tidak muncul | Tunggu 17:00; kalau macet, catat sebagai blocker |
| Waktu tertinggal | Gunakan F8 (+15 menit) / F9 (+1 jam) di development build; kalau tidak, percepat narasi |
| OTT tidak muncul | Normal tanpa alat uji; lewati |

## Kalimat penutup

"Hari pertama selesai. Setiap keputusan hari ini tersimpan di ringkasan, dan besok Anda
harus menghadapi konsekuensinya."
