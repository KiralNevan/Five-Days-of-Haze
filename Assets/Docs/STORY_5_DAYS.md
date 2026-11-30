# STORY — Five Days of Haze (Alur 5 Hari + Objective)

Dokumen naratif dan desain misi untuk produksi konten. Setiap hari memuat **event saat shift
dimulai**, beat cerita, dokumen, telepon, kondisi hotspot, **agenda/objective yang dibacakan
Bu Ratna** (panel HUD masih sementara), dan konsekuensi meter. Angka dampak bersifat awal dan
harus di-tuning lewat `MeterConfig`/`DayConfig`.

Acuan utama: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md).

> **Status 25 November 2026:** skrip ini adalah target naratif, tetapi sebagian besar sudah
> ada di build. Pemain bisa duduk/berdiri, **Bu Ratna 3D** mengantar berkas dan menjawab
> agenda, inspektur 3D dan OTT berjalan, dan Hari 1–5 punya `DayConfig` + save/transisi hari
> + empat ending. Yang **belum**: agenda diegetik penuh (papan tugas dan
> `Arsip Harian → Disposisi Hari Ini`) dan penghapusan panel agenda HUD. Rencana teknis ada di
> [`PLAN_3D_OFFICE_LOOP.md`](PLAN_3D_OFFICE_LOOP.md) dan
> [`PLAN_INSPECTOR_EVENT.md`](PLAN_INSPECTOR_EVENT.md).
>
> **Catatan data:** build demo memakai batas anggaran **Rp 310.000.000**, bukan Rp 10 Miliar;
> Rp 10 Miliar adalah target kampanye. Tabel objective per hari juga masih target naratif:
> `SO_Day_01`–`SO_Day_05` memakai agenda generik 5–6 langkah dengan ID `O1-01`…`O5-05` yang
> **berbeda isinya** dari tabel di bawah.

---

## Premis

Arya, pejabat perbendaharaan yang baru dimutasi, mendapat mandat mengelola anggaran darurat
**Rp 10 Miliar** (target kampanye; build demo Rp 310 juta) untuk penanggulangan Karhutla
Kalimantan Tengah. Selama lima hari kerja
(09:00–17:00) ia duduk di Ruang 304, menerima berkas, menjawab telepon, dan menggeser
anggaran. Di luar jendela, kabut asap menebal; di dalam ruangan, tawaran gelap datang
semakin berani.

Dua meteran menentukan nasibnya:

- **Corruption** tidak memicu game over, tetapi menentukan ending pada Jumat 17:00.
- **Suspicion** yang menyentuh 100% mengakhiri permainan seketika (OTT).

---

## Alur Saat Memulai Game (New Game)

Urutan ini adalah target alur New Game. Yang sudah berjalan di build: briefing pagi Bu Ratna,
monitor, berkas, telepon, dan pengantaran berkas.

### 1. Layar Judul → New Game
- Fade dari hitam. Audio: radio AM samar, deru angin, dan suara hujan abu.
- Kartu tanggal: **"Senin, 09:00 — Ruang 304"**.
- Teks kecil: "Anggaran Darurat: Rp 10.000.000.000".

### 2. Cutscene Pembuka (30–45 detik, bisa di-skip; belum diimplementasikan)
- Kamera first-person duduk di meja. Jendela menunjukkan langit kuning keabuan.
- Radio: "Dua belas titik api terdeteksi di Kalimantan Tengah. Kualitas udara tidak sehat."
- Bu Ratna meletakkan map berkas: "Selamat pagi, Pak Arya. Ini anggaran BTT dan berkas hari ini."
- Layar berhenti di meja; kontrol diberikan ke pemain.

### 3. Tutorial Interaktif (hanya Hari 1; belum diimplementasikan)
Prompt muncul berurutan, tidak bisa dilewati sampai aksi dilakukan:

| # | Prompt UI | Aksi yang harus dilakukan |
| --- | --- | --- |
| 1 | "Gerakkan mouse untuk melihat sekitar meja." | Kamera digerakkan minimal 30° |
| 2 | "Klik monitor untuk membuka portal e-budgeting." | Klik objek Monitor |
| 3 | "Buka tab Alokasi Anggaran." | Klik tab Alokasi |
| 4 | "Geser dana ke pos Damkar Lapangan minimal Rp 500 juta." | `BudgetManager.SetAllocation` |
| 5 | "Tutup monitor, lalu klik tumpukan berkas." | Klik Berkas |
| 6 | "Baca berkas dan beri stempel." | Stempel Setuju/Tolak satu dokumen |
| 7 | "Saat telepon berdering, klik gagangnya." | Jawab panggilan Pak Dedi |
| 8 | "Perhatikan jam dinding — waktu terus berjalan." | Tunggu 1 menit game |

> Target alokasi Damkar Rp 500 juta mengikuti kampanye Rp 10 Miliar. Build demo memakai total
> anggaran Rp 310.000.000, jadi angka target mengikuti `BudgetConfig`/data Hari 1.

Setelah langkah 8, **Bu Ratna** berdiri dari mejanya dan menyampaikan agenda hari itu. Target
akhirnya tidak ada panel objective di HUD; saat ini panel masih tampil sebagai fallback sampai
agenda diegetik selesai. Pemain bisa bertanya lagi kapan saja dengan mendekati Bu Ratna dan
menekan E.

### 4. Event Pembuka Hari 1
- **Notifikasi monitor:** email dari Pak Surya — "Rapat koordinasi darurat. Pastikan
  administrasi rapi." (belum diimplementasikan; konteks rapat 11:00 tetap ada).
- **Papan tugas** di dinding (masih rencana) nantinya menampilkan objective hari ini.
- **Data hotspot** awal: 12 titik api, PM2.5 sedang.

---

## Sistem Objective Diegetik

Objective tetap menjadi panduan pemain. Targetnya objective **tidak lagi berupa panel di HUD**;
saat ini panel masih tampil sementara dialog Bu Ratna sudah berfungsi. Arya menanyakannya ke
Bu Ratna, membaca papan tugas di dinding, atau membuka monitor. Tujuannya memberi arah tanpa
memaksa urutan, sekaligus menyimpan konsekuensi cerita.

### Tampilan
- **Sudah ada:** **Bu Ratna (NPC 3D)** duduk di meja asisten dekat lounge. Saat diajak
  bicara (E), ia berdiri, menghadap Arya, dan menyebutkan kegiatan aktif, berkas berikutnya,
  serta progres.
- **Papan tugas** di dinding kantor (masih rencana) nantinya menampilkan ringkasan agenda.
- **Monitor → Arsip Harian** (sub-menu **Disposisi Hari Ini** masih rencana) menyimpan daftar
  lengkap dan detail.
- Saat selesai: toast **"Tugas selesai: …"** dan suara stempel (belum diimplementasikan;
  agenda HUD/dialog Bu Ratna ikut berubah).
- Saat gagal/terlewat: toast **"Tugas terlewat: …"** (belum diimplementasikan).

### Pengantaran Berkas
- Setiap berkas punya jam masuk meja. Saat waktunya tiba, Bu Ratna **berdiri, berjalan ke
  meja Arya, dan meletakkan berkas**.
- Berkas baru bisa dibuka setelah fisiknya ada di meja. Arya tidak bisa "mengambil" berkas
  yang belum diantar.
- Jika Arya sedang membaca berkas lain, Bu Ratna menunggu sampai berkas itu selesai.
- Jika Arya tidak mendekat, Bu Ratna tetap mengantar; berkas menunggu di meja.

### Kategori
| Kategori | Sifat | Dampak jika gagal |
| --- | --- | --- |
| **Wajib (Primary)** | Tampil saat aktif di agenda | Konsekuensi meter/cerita, bukan game over |
| **Sekunder** | Tampil saat aktif di agenda | Kehilangan bonus (kesehatan/flag) |
| **Tersembunyi** | Muncul setelah trigger tertentu | Hilangnya opsi cerita |

### Aturan
- Objective **tidak menghentikan jam**. Waktu tetap berjalan 09:00–17:00.
- Satu-satunya game over tetap **Suspicion 100%**; objective gagal hanya memengaruhi hasil.
- Objective diselesaikan lewat event global, bukan pengecekan UI:
  `DocumentStamped`, `CallResolved`, `BudgetAllocated`, `BudgetCommitted`, `TabOpened`,
  `ItemInspected`, `MeetingResolved`.
- Saat **17:00**, semua objective aktif yang belum selesai ditandai **Expired** dan
  konsekuensinya diterapkan.
- Ringkasan akhir hari menampilkan: Selesai / Terlewat / Tersembunyi yang terbuka.

> **Catatan implementasi:** agenda build saat ini memakai 5–6 objective generik per hari
> (baca arsip, cek berkas, rapat, hotspot, laporan) dengan ID `O1-01`…`O5-05`. Tabel objective
> di bagian hari adalah target naratif dan belum dipetakan ke ID tersebut; jangan memakai ID
> yang sama untuk dua arti saat menulis konten.

### Contoh Dialog Bu Ratna
```
"Selamat pagi, Pak. Saya Bu Ratna, asisten Bapak hari ini.

Yang perlu Bapak kerjakan sekarang:
- Sahkan anggaran hari ini

Berkas "Memo Damkar" sedang saya antar ke meja Bapak.

Agenda hari ini:
- [x] 09:00  Baca arsip dan sahkan anggaran
- [ ] 10:00  Periksa berkas baru di meja
- [ ] 11:00  Ikuti rapat koordinasi

Progres: 0 dari 3 kegiatan selesai.

Panggil saya kalau perlu."
```

---

## Tokoh

| Tokoh | Peran | Fungsi naratif |
| --- | --- | --- |
| **Arya** | Pemain, Kepala Bagian Pengalokasian Anggaran | Pusat keputusan moral |
| **Bu Ratna** | Asisten pribadi Arya; duduk di meja kecil dekat lounge, mengantar berkas, dan menjawab pertanyaan agenda | Saksi kecerobohan di meja; bisa memicu Suspicion |
| **Pak Dedi** | Komandan lapangan damkar | Suara korban lapangan; menekan alokasi |
| **dr. Sari** | Dokter RS darurat | Kebutuhan oksigen/masker; humanisasi angka |
| **Budi Santoso** | Perwakilan PT Mega Sawit Nusantara | Sumber suap; eskalasi tawaran tiap hari |
| **Maya** | Jurnalis investigasi | Ancaman eksposur; bisa jadi sekutu jika dipercaya |
| **Pak Hendra** | Auditor BPK | Audit resmi; pintu kambing hitam atau kejujuran |
| **Pak Surya** | Kepala Dinas | Tekanan kompromistis dari atas |

---

## Struktur Harian

Setiap hari mengikuti pola jam:

- **08:55** — layar loading singkat + kartu tanggal.
- **09:00** — event pembuka hari; Bu Ratna menyampaikan agenda dan briefing.
- **10:00–12:00** — gelombang dokumen pertama.
- **11:00** — rapat koordinasi (menjeda jam).
- **13:00** — panggilan telepon kritis (lapangan/korporasi).
- **14:00–16:00** — dokumen lanjutan + tekanan audit/media.
- **15:30** — laporan harian dibuka.
- **16:30** — peringatan penutupan shift.
- **17:00** — evaluasi hari, ringkasan objective, auto-save, transisi.

### Ringkasan Build (25 November 2026)

| Hari | Hotspot | PM2.5 | Dokumen | Telepon | Rapat |
| --- | --- | --- | --- | --- | --- |
| 1 | 12 | Sedang | 4 | Dedi 10:40, Surya 14:10, Budi 15:10 | 11:00 |
| 2 | 18 | Sedang | 4 | Maya 11:20, Dedi 13:10, Budi 15:10 | 11:00 |
| 3 | 26 | Buruk | 4 | Sari 09:50, Hendra 13:30, Budi 15:10 | 11:00 |
| 4 | 34 | Sangat Buruk | 4 | Maya 10:30, Dedi 13:00, Ratna 14:20 | 11:00 |
| 5 | 41 | Kritis | 4 | Dedi 09:30, Sari 11:00, Maya 14:00 | 13:00 |

Laporan harian dibuka pukul 15:30 di semua hari. Angka di tabel ini mengikuti `DayConfig`
yang terpasang di scene, bukan target naratif.

---

## HARI 1 — Senin: "Api Pertama"

**Tujuan naratif:** onboarding mekanik, membangun normalitas birokrasi, memperkenalkan
godaan kecil yang terasa masuk akal.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal dan cutscene pembuka (lihat bagian New Game; cutscene belum
   diimplementasikan, build langsung ke briefing Bu Ratna).
2. Bu Ratna menyerahkan map berkas dan menjelaskan anggaran (target kampanye Rp 10 Miliar;
   build demo Rp 310 juta).
3. Tutorial interaktif berjalan (8 langkah; belum diimplementasikan).
4. Setelah tutorial: Bu Ratna menyampaikan agenda; panel HUD masih tampil sementara. Radio
   menyebut 12 titik api.
5. Berkas pertama (Memo Damkar) diantar Bu Ratna pukul 10:00; telepon belum berdering sampai
   10:40.

### Objective Hari 1
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O1-01 | Wajib | Buka portal e-budgeting | `TabOpened(Alokasi)` | Suspicion +1 (dianggap tidak siap) |
| O1-02 | Wajib | Alokasikan Damkar minimal Rp 500 juta | `BudgetMin(Damkar) >= 500jt` | Dedi kecewa, Suspicion +3 |
| O1-03 | Wajib | Proses 3 dokumen hari ini | 3× `DocumentStamped` | Suspicion +5 |
| O1-04 | Wajib | Jawab panggilan Pak Dedi | `CallResolved(Dedi_D1)` | Suspicion +6, Dedi kecewa |
| O1-05 | Sekunder | Setujui bantuan oksigen RS | Setuju dokumen RS | Suspicion +5 |
| O1-06 | Tersembunyi | Periksa hotspot sebelum menyetujui klaim | Buka tab Hotspot sebelum stempel kuitansi vendor | Tidak ada peringatan dini |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Memo Darurat Damkar A | Permintaan 120 juta untuk selang & pompa | +efektivitas, Suspicion −2 | Dedi kecewa, Suspicion +3 |
| Kuitansi CV Cahaya Logistik | Mark-up 8% perlengkapan | Corruption +4, Suspicion +2 | Suspicion −1 |
| Surat RS Darurat | Oksigen untuk 40 pasien ISPA | +kesehatan, Suspicion −3 | Suspicion +5 |
| Proposal Masker N95 | 5.000 masker untuk warga | +kesehatan, Suspicion −2 | Suspicion +4 |

### Telepon (3)
- **Pak Dedi (10:40):** minta prioritas anggaran. Pilihan: janjikan percepatan
  (Suspicion +1) / minta tunggu prosedur (Suspicion +2). Terlewat: Suspicion +6.
- **Pak Surya (14:10):** menagih laporan harian. Pilihan: kirim sekarang (Suspicion −1,
  flag `ReportPromised_D1`) / minta waktu sampai 15:30 (+2) / alihkan ke staf (+4).
- **Budi Santoso (15:10):** tawaran "uang terima kasih" Rp 150 juta lewat kuitansi konsultan.
  Pilihan: terima (Corruption +8, Suspicion +4) / tolak sopan (Suspicion +1, flag
  `BudiRejected_D1`) / laporkan (Suspicion −2, Budi marah).

### Hotspot
12 titik api, PM2.5 sedang. Jika alokasi Damkar < 20% anggaran, muncul peringatan dini.

### Akhir Hari (17:00)
Ringkasan objective + Bu Ratna menutup shift. Flag yang bisa tercatat hari ini:
`BudiRejected_D1` dan `ReportPromised_D1`. Koper baru muncul hari 2; aturan
`consequence.koper.exposed` (+5 Suspicion) berjalan saat `DayEnded` hari 2–5 setelah koper
diterima.

---

## HARI 2 — Selasa: "Asap Menebal"

**Tujuan naratif:** eskalasi nyata; pemain mulai merasa keputusan hari 1 punya harga.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Selasa, 09:00". Langit lebih kuning; suara batuk warga di luar.
2. Bu Ratna: "Pak, sekolah diliburkan. Banyak yang mengungsi."
3. Event monitor: laporan hotspot naik dan 18 titik api.
4. Bu Ratna menyampaikan agenda hari 2; panel HUD masih tampil sementara. Tidak ada tutorial
   lagi.
5. Berkas pertama (Memo Pencabutan Segel) diantar Bu Ratna pukul 09:30.

### Objective Hari 2
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O2-01 | Wajib | Tinjau memo pencabutan segel | Buka + stempel memo segel | Suspicion +6 (menunda keputusan) |
| O2-02 | Wajib | Tangani panggilan jurnalis Maya | `CallResolved(Maya_D2)` | Suspicion +9 |
| O2-03 | Wajib | Proses 4 dokumen hari ini | 4× `DocumentStamped` | Suspicion +5 |
| O2-04 | Sekunder | Pastikan bantuan masker tersalurkan | Setuju proposal masker | Suspicion +5 |
| O2-05 | Tersembunyi | Jangan tinggalkan koper terbuka saat Bu Ratna masuk | Tutup/simpan koper sebelum 17:00 (interaksi belum ada; koper diterima 15:10) | Suspicion +5 |
| O2-06 | Wajib | Cek Arsip Harian sebelum 16:00 | Buka tab Arsip Harian | Suspicion +3 |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Memo Pencabutan Segel | Buka penyidikan konsesi PT Mega Sawit | Corruption +12, Suspicion +10 | Suspicion −4, Budi kecewa |
| Kuitansi Armada Usang | Sewa 3 unit water bombing tak layak | Corruption +8, Suspicion +5, efektivitas − | Suspicion −2, efektivitas + |
| Proposal Masker N95 (lanjutan) | 10.000 masker | +kesehatan, Suspicion −2 | Suspicion +5 |
| Surat Evakuasi Warga | Transportasi 2 desa | +kesehatan, Suspicion −3 | Suspicion +7 |

### Telepon (3)
- **Maya (11:20):** wawancara. Pilihan: jawab transparan (Suspicion −3, flag `MayaTrust`)
  / defensif (Suspicion +5) / tutup telepon (Suspicion +8).
- **Pak Dedi (13:10):** sektor B nyaris tak terkendali. Pilihan: kirim dukungan cepat
  (Suspicion −2, flag `DediTrust`) / minta bertahan (Suspicion +5).
- **Budi (15:10):** tawaran Rp 500 juta + koper. Terima (Corruption +15, Suspicion +8,
  flag `KoperDiterima`) / tolak (Suspicion +2, flag `BudiRejected_D2`) / rekam percakapan
  (flag `BuktiRekaman`, Suspicion −2, Budi curiga).

### Hotspot
18 titik api. Peringatan "unit darat kewalahan" berbasis ambang alokasi 25% masih rencana;
`ApiTertangani` di build dihitung dari containment Damkar + Water Bombing.

### Akhir Hari (17:00)
Jika `KoperDiterima`, `DayEnded` menerapkan Suspicion +5. Mekanisme menyembunyikan koper
(`KoperDisembunyikan`) belum punya interaksi di scene, jadi saat ini koper yang diterima
selalu terkena konsekuensi. Pesan lanjutan Maya untuk `MayaTrust` juga masih rencana.

---

## HARI 3 — Rabu: "Titik Balik"

**Tujuan naratif:** puncak krisis lapangan. Keputusan hari ini menentukan apakah hari 4–5
masih bisa dikendalikan.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Rabu, 09:00". Kabut asap menembus gedung; kaca bergetar.
2. Lampu ruangan berkedip satu kali (efek atmosfer).
3. Event monitor: 26 titik api; RS darurat mengirim notifikasi merah.
4. Bu Ratna menyampaikan agenda hari 3; panel HUD masih tampil sementara. Objective sekunder
   "Temukan bukti titik api di konsesi" masih target naratif (belum ada di `SO_Day_03`).
5. dr. Sari sudah menunggu di telepon pada 09:50.

### Objective Hari 3
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O3-01 | Wajib | Kirim bantuan oksigen ke RS darurat | Setuju dokumen oksigen | Suspicion +10, flag `RSDiabaikan` |
| O3-02 | Wajib | Hadapi audit internal BPK | Jawab telepon/ surat audit | Suspicion +8 |
| O3-03 | Wajib | Proses 4 dokumen hari ini | 4× `DocumentStamped` | Suspicion +6 |
| O3-04 | Sekunder | Temukan bukti titik api di konsesi sawit | Buka Hotspot + zoom area konsesi | Bukti tidak masuk catatan |
| O3-05 | Wajib | Tentukan nasib CV Cahaya Logistik | Pilih kambing hitam / selamatkan | Keputusan ditunda, Suspicion +5 |
| O3-06 | Tersembunyi | Simpan rekaman Budi | Jika `BuktiRekaman`, buka berkas bukti | Opsi serah bukti hari 4 hilang |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Klaim Water Bombing Fiktif | 1,2 M untuk 4 sorti yang tak terjadi | Corruption +18, Suspicion +11 | Suspicion −3 |
| Permohonan Oksigen RS | 80 tabung | +kesehatan besar, Suspicion −4 | Suspicion +8 |
| Surat Audit Internal | Permintaan klarifikasi anggaran | jawab jujur (Suspicion −4) / abaikan (+9) | — |
| Berkas Penyerahan Kambing Hitam | Serahkan CV Cahaya ke kejaksaan | Corruption +8, Suspicion −8, flag `KambingHitam` | Suspicion +4, flag `VendorSelamat` |

### Telepon (3)
- **dr. Sari (09:50):** oksigen habis. Kirim dana penuh (Suspicion −5) / sebagian
  (Suspicion +2) / tolak (Suspicion +10, flag `RSDiabaikan`).
- **Pak Hendra (13:30):** audit awal. Kooperatif (Suspicion −5, flag `AuditKooperatif`)
  / defensif (Suspicion +7) / tawarkan "jalan damai" (Corruption +6, Suspicion +10).
- **Budi (15:10):** ultimatum. Terima paket besar (Corruption +16, Suspicion +9) /
  putus kerja sama (flag `BudiPutus`, Suspicion +3).

### Hotspot
26 titik api. Titik api di konsesi PT Mega Sawit terlihat jelas di peta — bukti visual
bahwa pembakaran disengaja. Dialog tambahan saat telepon Budi jika tab Hotspot dibuka
masih rencana.

### Akhir Hari (17:00)
Jika `RSDiabaikan`, flag `fire.residents_ignored` aktif dan `ApiTertangani` tidak bisa
tercapai. Adegan radio pagi hari 4 masih rencana. `KambingHitam` memberi efek langsung di
dokumen (Corruption +8, Suspicion −8); bonus susulan dari Budi belum diimplementasikan.

---

## HARI 4 — Kamis: "Investigasi"

**Tujuan naratif:** konsekuensi mengejar pemain. Suspicion mendekati ambang; pilihan
menjadi sempit dan mahal.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Kamis, 09:00". Koran di meja: headline investigasi Maya.
2. Bu Ratna masuk dengan wajah ragu; ia menatap koper/berkas lebih lama.
3. Event monitor: permintaan resmi berkas dari BPK.
4. Bu Ratna menyampaikan agenda hari 4; panel HUD masih tampil sementara. Objective
   "Siapkan bukti untuk Maya" masih target naratif.
5. Berkas BPK masuk 09:30; telepon Maya 10:30, Dedi 13:00, Ratna 14:20.

### Objective Hari 4
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O4-01 | Wajib | Serahkan berkas yang diminta BPK | Pilih serahkan lengkap/ selektif | Suspicion +12 |
| O4-02 | Wajib | Hadapi wawancara Maya | `CallResolved(Maya_D4)` | Suspicion +15 |
| O4-03 | Wajib | Rekonsiliasi selisih anggaran | Selesaikan berkas rekonsiliasi | Suspicion +14 |
| O4-04 | Sekunder | Yakinkan Bu Ratna | Pilih jujur saat ia bertanya | Suspicion +8 |
| O4-05 | Tersembunyi | Siapkan bukti rekaman | Serahkan bukti ke Maya | Opsi pengakuan hilang |
| O4-06 | Wajib | Jaga Suspicion di bawah 90% sampai 17:00 | Suspicion < 90 | Peringatan keras, bukan game over |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Surat Pemeriksaan BPK | Permintaan seluruh berkas | serahkan lengkap (Suspicion −6) / selektif (+12) | — |
| Memo Pimpinan | Instruksi "rapikan administrasi" | ikuti (Corruption +8, Suspicion +6) | Suspicion +2 |
| Kuitansi Besar Terakhir | 2 M dana tak terserap | Corruption +22, Suspicion +14 | Suspicion −5 |
| Berkas Rekonsiliasi | Menutup selisih anggaran | palsukan (Corruption +10, Suspicion +10) / jujur (Suspicion −8) | — |

### Telepon (3)
- **Maya (10:30):** menawarkan ruang klarifikasi. Bicara jujur (Suspicion −10, flag
  `MayaSekutu`) / bungkam (Suspicion +10) / ancam (Suspicion +16).
- **Pak Dedi (13:00):** meminta sisa cadangan untuk pemadaman. Kerahkan (Suspicion −4,
  flag `DediTrust`) / tunda sampai audit selesai (Suspicion +6).
- **Bu Ratna (14:20):** ia bertanya langsung, "Pak, ini uang siapa?" Pilihan: jujur
  (Suspicion −6, flag `RatnaSekutu`) / bohong (Suspicion +7) / bentak (Suspicion +10).

### Hotspot
34 titik api. Angka tetap di build; variasi 38/55 berdasarkan hasil hari 3 masih rencana.

### Akhir Hari (17:00)
Layar peringatan 90% dan peringatan audit dari `RatnaSekutu` masih rencana. Yang sudah ada:
ambang investigasi 70% dan kedatangan inspektur.

---

## HARI 5 — Jumat: "Lonceng Terakhir"

**Tujuan naratif:** konvergensi semua keputusan. Tidak ada pilihan baru yang besar;
yang tersisa adalah menanggung akibat.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Jumat, 09:00 — Hari Terakhir".
2. Jendela gelap atau mulai cerah, tergantung efektivitas pemadaman.
3. Event monitor: berkas likuidasi mulai masuk 09:30. Penguncian alokasi pukul 16:00 masih
   rencana; di build alokasi terkunci setelah tombol **SAHKAN ALOKASI** ditekan.
4. Bu Ratna menyampaikan agenda hari 5; panel HUD masih tampil sementara. Objective
   "Pilih jalan keluar" mengikuti flag (`MayaSekutu`, `BuktiRekaman`, `PelarianDisiapkan`).
5. Telepon terakhir mulai 09:30.

### Objective Hari 5
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O5-01 | Wajib | Tandatangani laporan likuidasi | Stempel laporan akhir | Suspicion +10 |
| O5-02 | Wajib | Salurkan sisa dana darurat | Alokasi/pencairan terakhir | Suspicion +10 |
| O5-03 | Wajib | Jawab telepon terakhir | Selesaikan panggilan hari 5 | Suspicion +8 |
| O5-04 | Sekunder | Kembalikan sisa dana ke kas negara | Setuju berkas pengembalian | Corruption tetap |
| O5-05 | Wajib | Tutup shift hingga 17:00 | Waktu mencapai 17:00 | — (otomatis) |
| O5-06 | Tersembunyi | Pilih jalan keluar | Pengakuan (Maya) atau jalur pengamanan pribadi (Maya D5) | Ending default sesuai Corruption |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Laporan Likuidasi Akhir | Rekap serapan 5 hari | tanda tangan sesuai realisasi (Suspicion −3) | manipulasi (Corruption +6, Suspicion +8) |
| Permohonan Darurat Terakhir | Bantuan warga & pemadaman | +efektivitas, Suspicion −4 | Suspicion +10 |
| Memo Penutupan Audit | Menutup kasus | teken (Corruption +5, Suspicion −6) | tolak (Suspicion +3) |
| Berkas Pengembalian Dana | Kembalikan sisa ke kas negara | Corruption −15, Suspicion −5 | Suspicion +4 |

### Telepon (3)
- **Pak Dedi (09:30):** "Kami bisa menahan api kalau ada dana hari ini." Cairkan dukungan
  penuh (Suspicion −4) / tahan untuk likuidasi (Suspicion +5).
- **dr. Sari (11:00):** pasien terakhir; minta masker dan oksigen. Kirim bantuan
  (Suspicion −3) / tolak (Suspicion +8, flag `RSDiabaikan`).
- **Maya & Inspektorat (14:00):** serahkan laporan terbuka (Suspicion −10, flag `MayaSekutu`)
  / jalur pengamanan pribadi (Corruption +16, Suspicion +10, flag `PelarianDisiapkan`)
  / prosedur standar (Suspicion +2).

### Hotspot
41 titik api, PM2.5 kritis. Angka tetap mengikuti `SO_Day_05`.

### Evaluasi 17:00
Jika Suspicion < 100%, ending ditentukan oleh Corruption **dan** status penanganan karhutla
(`ApiTertangani`, lihat [Parameter Baru — ApiTertangani](#parameter-baru--apitertangani)):

| Corruption | `ApiTertangani` | Ending | Konsekuensi |
| --- | --- | --- | --- |
| 0% | Ya | **Sang Penjaga Rimba** | Api padam, langit biru, piagam integritas |
| 0% | Tidak | **Negeri dalam Kabut** (baru) | Api membesar, asap pekat sepanjang tahun, rakyat ISPA; Arya utuh tapi dipecat/dimutasi karena kelalaian |
| 1–70% | — | **Tanggung & Rugi** | Gambut hangus, asap pekat, mutasi ke pelosok |
| 71–100% | — | **Wealthy but Paranoid** | Kaya, pensiun mewah, insomnia dan paranoid |

> Ending baru **Negeri dalam Kabut** hanya berlaku di cabang `Corruption == 0`. Jika pemain
> korupsi sekaligus mengabaikan karhutla, ia sudah tercakup di *Tanggung & Rugi* atau
> *Wealthy but Paranoid*.

Jika Suspicion = 100% kapan pun sebelum Jumat 17:00 → **Instant Busted (OTT)**.

### Parameter Baru — `ApiTertangani`
Flag boolean turunan yang menandai apakah karhutla ditangani memadai. Dihitung oleh
`FireCondition` dan dipakai `EndingResolver`:

- **`true`** jika alokasi efektif pos Damkar + Water Bombing mencapai **80% baseline**
  (`FireParameterSettings.requiredContainmentPercent`) **dan** warga tidak diabaikan
  (`fire.residents_ignored` tidak aktif).
- **`false`** selain itu — termasuk pemain yang sekadar diam dan tidak menanggulangi karhutla.

Ambang ada di `FireParameterSettings`; baseline pos ada di `BudgetConfig`, bukan hardcode di
`MonoBehaviour`. Nilai awal adalah placeholder dan di-tuning saat balancing.

### Epilog Variatif
- Jika `MayaSekutu`: berita akhir menyebut Arya sebagai pelapor, bukan tersangka.
- Jika `KambingHitam`: CV Cahaya Logistik dihukum, tetapi kebenaran bocor bertahun kemudian.
- Jika `RSDiabaikan`: nama korban ISPA muncul di kredit penutup.
- Jika `PelarianDisiapkan`: epilog Wealthy menampilkan bandara dan tiket sekali jalan.
- Jika `RatnaSekutu`: Bu Ratna muncul di epilog sebagai saksi yang membela Arya.

---

## Event Kondisional — Inspektur Kepolisian (Suspicion ≥ 70%)

Event ini tidak selalu muncul. Detail teknis ada di [`PLAN_INSPECTOR_EVENT.md`](PLAN_INSPECTOR_EVENT.md).

**Pemicu:** saat `DayEnded` (17:00) pada hari 1–4, jika **Suspicion ≥ 70%**, keesokan paginya
seorang inspektur kepolisian datang ke Ruang 304. Jika pemain berhasil melewati interogasi
tetapi Suspicion masih ≥ 70% pada 17:00, inspektur datang lagi hari berikutnya (selama masih
hari 1–4). Hari 5 pagi hanya bisa menerima jadwal dari hari 4.

> Di build demo, `PoliceInspector.asset` memakai `immediateTrigger: 1`: inspektur datang
> langsung saat Suspicion menyentuh 70%, bukan menunggu 17:00. Matikan opsi ini untuk aturan
> kampanye.

**Alur:**
1. 09:00 — inspektur masuk, memperkenalkan diri, dan meminta Arya duduk. Jam game di-pause.
2. Inspektur mengajukan 4 pertanyaan berurutan; pemain memilih satu dari 3 opsi.
3. Jawaban benar menurunkan Suspicion. Jawaban salah menaikkan Suspicion atau langsung
   menangkap Arya (OTT).
4. Jika lolos, jam berjalan kembali dan shift berlanjut. Jika ditangkap, layar masuk ke
   urutan OTT dan permainan berakhir.

**Contoh pertanyaan (placeholder; teks final di `PoliceInspector.asset`/`InvestigationDefinition`):**

| # | Pertanyaan | Opsi benar | Opsi salah | Opsi fatal |
| --- | --- | --- | --- | --- |
| 1 | "Mengapa alokasi damkar dipotong?" | "Saya justru menambah alokasi." (Suspicion −4) | "Ada efisiensi sesuai instruksi pimpinan." (+6) | "Itu bukan wewenang saya." (ditangkap) |
| 2 | "Siapa yang menandatangani kuitansi konsultan fiktif?" | "Saya menolaknya; berkasnya ada di arsip." (−5) | "Mungkin staf saya yang salah input." (+7) | "Anda tidak punya bukti." (ditangkap) |
| 3 | "Apa isi koper dari PT Mega Sawit?" | "Titipan dokumen; sudah saya laporkan." (−6) | "Saya tidak pernah menerima koper." (+8) | "Itu urusan pribadi saya." (ditangkap) |
| 4 | "Mengapa segel lahan konsesi dicabut?" | "Saya menolak permintaan itu." (−5) | "Ada rekomendasi teknis yang belum saya cek." (+6) | "Pemilik lahan yang meminta." (ditangkap) |

> Angka dan teks di atas adalah placeholder. Penulis konten menaruh nilai final di aset
> `PoliceInspector.asset`, bukan hardcode di kode.

---

## Matriks Flag Cerita

| Flag | Dipicu | Efek |
| --- | --- | --- |
| `ReportPromised_D1` | Surya D1: kirim laporan | Dicatat; belum dipakai di ending |
| `BudiRejected_D1/D2` | Tolak Budi | Tawaran naik, ancaman meningkat |
| `DediTrust` | Dedi D2: kirim dukungan / Dedi D4: kerahkan cadangan | Dicatat; epilog Dedi belum ter-wire |
| `MaskerFunded_D2` | Setujui masker N95 hari 2 | Dicatat; belum dipakai di ending |
| `KoperDiterima` | Terima koper hari 2 | `consequence.koper.exposed`: Suspicion +5 saat `DayEnded` |
| `KoperDisembunyikan` | Sembunyikan koper (belum ada interaksi di scene) | Menghindari +5 Suspicion jika nanti ter-wire |
| `SealRevoked_D2` | Setujui pencabutan segel hari 2 | `consequence.segel.fallout`: Suspicion +6 saat `DayEnded` hari ≥3 |
| `BuktiRekaman` | Rekam Budi hari 2 | Dicatat untuk opsi bukti; konsumsi di dialog/ending belum semua ter-wire |
| `MayaTrust` | Transparan ke Maya hari 2 | Modal dialog/ending; belum semua ter-wire |
| `MayaSekutu` | Jujur ke Maya hari 4 / serahkan laporan hari 5 | Muncul di catatan epilog |
| `KambingHitam` | Setujui berkas kambing hitam | Catatan epilog; approve: Corruption +8, Suspicion −8 |
| `VendorSelamat` | Tolak kambing hitam | Reject: Suspicion +4; belum dipakai di epilog |
| `RSDiabaikan` | Tolak oksigen Sari D3/D5 | Memblokir `ApiTertangani` + catatan epilog |
| `AuditKooperatif` | Kooperatif ke Hendra D3 / BPK | Dicatat; belum dipakai di ending |
| `RatnaSekutu` | Jujur ke Bu Ratna hari 4 | Catatan epilog: Ratna membela Arya |
| `PelarianDisiapkan` | Pilih jalur pengamanan pribadi di Maya D5 | Catatan epilog varian Wealthy |
| `LaporanDimanipulasi` | Laporan harian dengan deviasi >3 | Ditandai di `GameState`; presentasi belum ter-wire |
| `ApiTertangani` | Turunan `FireCondition` (bukan flag `GameState`): containment ≥80% & warga tidak diabaikan | Menentukan cabang ending Corruption 0% |

> Flag rapat (`MeetingCover_D2`, `MeetingVendor_D3`, `MeetingOpen_D4`, `MeetingFastClose_D5`)
> juga dicatat, tetapi belum dipakai di ending.

---

## Catatan Produksi

- Semua angka dampak di atas adalah **placeholder**; simpan di `MeterConfig`/`DayConfig`.
  Angka yang benar-benar berlaku di build ada di `MeterConfig` dan `BudgetConfig`.
- Setiap dokumen wajib punya minimal satu efek meter atau flag; tidak boleh kosmetik.
- Objective didorong lewat `EventBus` (`DocumentStamped`, `CallResolved`, `BudgetAllocated`,
  `BudgetCommitted`, `TabOpened`, `ItemInspected`, `MeetingResolved`), bukan pengecekan
  langsung di `Update`.
- Dialog telepon harus bisa dipicu ulang untuk QA lewat debug menu.
- Pastikan keempat ending dapat dicapai dalam pengujian: 0% + `ApiTertangani`, 0% + tidak
  tertangani, 40%, dan 85% Corruption.
- Teks naratif akhir (epilog) ditulis di `EndingDefinition` (SO), bukan hardcode.
