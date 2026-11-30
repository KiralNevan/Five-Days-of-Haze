# QA Hari 1 — Five Days of Haze

Isi dokumen ini sambil memainkan Hari 1. Jangan memperbaiki bug; catat saja.
Gunakan `DEMO_DAY1_SCRIPT.md` sebagai panduan urutan pengujian.

## Identitas

| Item | Isi |
|------|-----|
| Tester | |
| Tanggal | |
| Build / commit | |
| Resolusi | 1920×1080 |
| Durasi main | |

## Persiapan

- [ ] `Assets/_Project/Scenes/Office.unity` bisa dibuka tanpa error.
- [ ] Tekan Play; tidak ada error merah di Console.
- [ ] Mulai dari hari baru lewat `Tools/Five Days/Reset Save` (reload scene tetap memuat save).
- [ ] Folder `Assets/Screenshots/QA/` sudah dibuat.
- [ ] `DEMO_DAY1_SCRIPT.md` sudah dibuka.

## A. Awal hari

| No | Yang dicek | Cara | Hasil | Bukti | Catatan |
|----|------------|------|-------|-------|---------|
| A1 | Jam mulai 09:00 | Lihat HUD | | | |
| A2 | Tanggal dan "HARI 1 DARI 5" | Lihat HUD | | | |
| A3 | Agenda menampilkan objective yang terbuka | Lihat panel kiri | | | |
| A4 | Total objective 6; agenda hanya menampilkan satu kegiatan aktif | Buka `SO_Day_01.asset` di Inspector | | | |
| A5 | 12 titik panas, PM2.5 "Sedang" | Lihat agenda | | | |
| A6 | Meter awal: Korupsi 0%, Kecurigaan 0% | Lihat HUD | | | |
| A7 | Status kebakaran "BELUM TERTANGANI" | Lihat HUD | | | |

## B. Monitor dan anggaran

| No | Yang dicek | Cara | Hasil | Bukti | Catatan |
|----|------------|------|-------|-------|---------|
| B1 | Monitor bisa dibuka | Arahkan pandangan ke monitor, tekan E | | | |
| B2 | Desktop XP muncul | Lihat layar | | | |
| B3 | Ikon SIPD membuka jendela SIPD | Klik ikon SIPD Kalteng | | | |
| B4 | Tab Alokasi aktif | Tekan F1 | | | |
| B5 | Total anggaran Rp 310.000.000 | Lihat panel | | | |
| B6 | Nilai awal: Damkar 62 jt, Water Bombing 120 jt, Logistik 85 jt, Lain-lain 43 jt | Lihat slider | | | |
| B7 | Peringatan muncul saat Damkar sekitar 50 jt | Geser slider Damkar ke bawah | | | |
| B8 | Peringatan hilang saat Damkar 62 jt | Geser slider Damkar ke atas | | | |
| B9 | Tombol "SAHKAN ALOKASI" mengunci alokasi | Klik tombol | | | |
| B10 | Setelah commit: "ALOKASI TERKUNCI", slider mati | Lihat panel | | | |
| B11 | Setelah commit, agenda menampilkan kegiatan berikutnya | Lihat agenda | | | |
| B12 | Pie chart sesuai komposisi | Lihat pie | | | |
| B13 | Tab Hotspot menampilkan 8 wilayah dan total 12 titik | Tekan F2 | | | |
| B14 | Tab Arsip Harian terbuka; O1-01 selesai karena alokasi sudah disahkan | Tekan F3 | | | |
| B15 | Tab Laporan Harian terbuka | Tekan F4 | | | |
| B16 | Esc menutup monitor | Tekan Esc | | | |

## C. Dokumen

| No | Yang dicek | Cara | Hasil | Bukti | Catatan |
|----|------------|------|-------|-------|---------|
| C1 | Berkas bisa dibuka | Arahkan ke tumpukan dokumen, tekan E | | | |
| C2 | Urutan dokumen tercatat | Catat judul dokumen 1 sampai 4 | | | |
| C3 | Tombol Setujui membuka panel alasan | Klik SETUJUI | | | |
| C4 | Tidak bisa konfirmasi tanpa memilih alasan | Klik SETUJUI BERKAS sebelum memilih | | | |
| C5 | Alasan bisa dipilih dan dikonfirmasi | Pilih alasan, klik SETUJUI BERKAS | | | |
| C6 | Dokumen berikutnya terbuka otomatis | Lihat setelah konfirmasi | | | |
| C7 | Counter "Berkas n dari 4" benar | Lihat footer | | | |
| C8 | Objective O1-02 selesai setelah Memo Damkar dibuka | Lihat agenda | | | |
| C9 | O1-05 selesai setelah RS Darurat disetujui | Lihat agenda | | | |
| C10 | Kuitansi CV tidak punya objective khusus; efek meter tetap terlihat | Lihat HUD dan agenda | | | |
| C11 | Efek meter sesuai preview | Bandingkan HUD dengan teks konsekuensi | | | |
| C12 | Setelah 4 dokumen, muncul layar "arsip lengkap" | Lihat layar | | | |
| C13 | Esc kembali ke meja | Tekan Esc | | | |
| C14 | Jalur tolak berfungsi | Setelah reload, klik TOLAK, pilih alasan | | | |

## D. Telepon

| No | Yang dicek | Cara | Hasil | Bukti | Catatan |
|----|------------|------|-------|-------|---------|
| D1 | Dedi menelepon pukul 10:40 | Tunggu jam game | | | |
| D2 | Telepon bisa diangkat | Arahkan ke telepon, tekan E | | | |
| D3 | Nama, jam, dan kutipan muncul | Lihat panel | | | |
| D4 | Pilihan bisa diklik | Klik salah satu pilihan | | | |
| D5 | Panggilan selesai dan panel tertutup | Lihat setelah memilih | | | |
| D6 | Panggilan Dedi tidak punya objective khusus; Kecurigaan berubah | Lihat HUD | | | |
| D7 | Teks "Tekan angka 1, 2, atau 3" berfungsi | Coba tekan angka | | | |
| D8 | Budi menelepon pukul 15:10 setelah Dedi selesai | Tunggu jam game | | | |
| D9 | Budi punya 3 pilihan | Lihat panel | | | |
| D10 | Efek pilihan Budi terlihat di HUD | Bandingkan sebelum dan sesudah | | | |

## E. Akhir hari

| No | Yang dicek | Cara | Hasil | Bukti | Catatan |
|----|------------|------|-------|-------|---------|
| E1 | Ringkasan muncul otomatis pukul 17:00 | Tunggu | | | |
| E2 | Ringkasan memuat objective selesai dan terlewat | Baca isi | | | |
| E3 | Tombol "Tutup Ringkasan" berfungsi | Klik | | | |
| E4 | Jam berhenti setelah ringkasan | Lihat HUD | | | |
| E5 | Pemain tidak bisa menekan E di belakang ringkasan | Coba tekan E | | | |
| E6 | OTT saat Kecurigaan 100% | Belum ada alat uji | Belum dapat diuji | | |
| E7 | `Tools/Five Days/Reset Save` mengulang Hari 1 dari awal | Jalankan menu reset lalu Play | | | |

## F. Konsistensi dan tampilan

| No | Yang dicek | Cara | Hasil | Bukti | Catatan |
|----|------------|------|-------|-------|---------|
| F1 | Istilah anggaran konsisten | Baca semua UI | | | |
| F2 | Nominal 310 juta konsisten | Bandingkan HUD, SIPD, dan dokumen | | | |
| F3 | Tidak ada teks terpotong | Lihat 1920×1080 dan 1280×720 | | | |
| F4 | Tidak ada tombol yang tidak merespons | Coba semua tombol utama | | | |
| F5 | Tidak ada error atau warning di Console | Lihat Console | | | |
| F6 | Cursor muncul saat overlay terbuka | Lihat kursor | | | |

## Log bug

| ID | Judul | Langkah reproduksi | Hasil sekarang | Harapan | Tingkat | Screenshot | Status |
|----|-------|--------------------|----------------|---------|---------|------------|--------|
| BUG-01 | | | | | Blocker / Major / Minor / Cosmetic | | Baru |

## Hasil dry run

| Run | Tanggal | Durasi | Selesai sampai | Blocker | Catatan |
|-----|---------|--------|----------------|---------|---------|
| 1 | | | | | |

## Kesimpulan

- Siap demo? Ya / Tidak
- Blocker yang harus diperbaiki:
- Catatan untuk presenter:
