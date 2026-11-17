# STORY — Five Days of Haze (Alur 5 Hari + Objective)

Dokumen naratif dan desain misi untuk produksi konten. Setiap hari memuat **event saat shift
dimulai**, beat cerita, dokumen, telepon, kondisi hotspot, **daftar objective yang tampil di UI**,
dan konsekuensi meter. Angka dampak bersifat awal dan harus di-tuning lewat `MeterConfig`/`DayConfig`.

Acuan utama: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md).

---

## Premis

Arya, pejabat perbendaharaan yang baru dimutasi, mendapat mandat mengelola anggaran darurat
**Rp 10 Miliar** untuk penanggulangan Karhutla Kalimantan Tengah. Selama lima hari kerja
(09:00–17:00) ia duduk di Ruang 304, menerima berkas, menjawab telepon, dan menggeser
anggaran. Di luar jendela, kabut asap menebal; di dalam ruangan, tawaran gelap datang
semakin berani.

Dua meteran menentukan nasibnya:

- **Corruption** tidak memicu game over, tetapi menentukan ending pada Jumat 17:00.
- **Suspicion** yang menyentuh 100% mengakhiri permainan seketika (OTT).

---

## Alur Saat Memulai Game (New Game)

Urutan ini terjadi sekali di awal permainan dan berfungsi sebagai tutorial diegetik.

### 1. Layar Judul → New Game
- Fade dari hitam. Audio: radio AM samar, deru angin, dan suara hujan abu.
- Kartu tanggal: **"Senin, 09:00 — Ruang 304"**.
- Teks kecil: "Anggaran Darurat: Rp 10.000.000.000".

### 2. Cutscene Pembuka (30–45 detik, bisa di-skip)
- Kamera first-person duduk di meja. Jendela menunjukkan langit kuning keabuan.
- Radio: "Dua belas titik api terdeteksi di Kalimantan Tengah. Kualitas udara tidak sehat."
- Bu Ratna meletakkan map berkas: "Selamat pagi, Pak Arya. Ini anggaran BTT dan berkas hari ini."
- Layar berhenti di meja; kontrol diberikan ke pemain.

### 3. Tutorial Interaktif (hanya Hari 1)
Prompt muncul berurutan, tidak bisa dilewati sampai aksi dilakukan:

| # | Prompt UI | Aksi yang harus dilakukan |
| --- | --- | --- |
| 1 | "Gerakkan mouse untuk melihat sekitar meja." | Kamera digerakkan minimal 30° |
| 2 | "Klik monitor untuk membuka portal e-budgeting." | Klik objek Monitor |
| 3 | "Buka tab Alokasi Anggaran." | Klik tab Alokasi |
| 4 | "Geser dana ke pos Damkar Lapangan minimal Rp 500 juta." | `BudgetManager.Allocate` |
| 5 | "Tutup monitor, lalu klik tumpukan berkas." | Klik Berkas |
| 6 | "Baca berkas dan beri stempel." | Stempel Setuju/Tolak satu dokumen |
| 7 | "Saat telepon berdering, klik gagangnya." | Jawab panggilan Pak Dedi |
| 8 | "Perhatikan jam dinding — waktu terus berjalan." | Tunggu 1 menit game |

Setelah langkah 8, **Objective Panel** muncul di UI dengan daftar tugas hari itu.

### 4. Event Pembuka Hari 1
- **Notifikasi monitor:** email dari Pak Surya — "Rapat koordinasi darurat. Pastikan
  administrasi rapi." (tidak butuh aksi, hanya konteks).
- **Papan tugas** di dinding kini menampilkan objective hari ini.
- **Data hotspot** awal: 12 titik api, PM2.5 sedang.

---

## Sistem Objective di UI

Objective adalah daftar tugas yang tampil di HUD dan menjadi panduan pemain. Tujuannya
memberi arah tanpa memaksa urutan, sekaligus menyimpan konsekuensi cerita.

### Tampilan
- **Objective Panel** di kiri atas layar, judul **"TUGAS HARI INI"**, gaya sticky note/papan dinas.
- Setiap item: ikon status, teks tugas, dan progres (mis. "2/3 dokumen").
- Saat selesai: item tercentang, muncul toast **"Tugas selesai: …"** dan suara stempel.
- Saat gagal/terlewat: item berwarna merah, toast **"Tugas terlewat: …"**.
- Detail lengkap bisa dibuka lewat monitor, tab **Pengajuan Darurat → Disposisi Hari Ini**.

### Kategori
| Kategori | Sifat | Dampak jika gagal |
| --- | --- | --- |
| **Wajib (Primary)** | Tampil sejak awal hari | Konsekuensi meter/cerita, bukan game over |
| **Sekunder** | Tampil sejak awal hari | Kehilangan bonus (kesehatan/flag) |
| **Tersembunyi** | Muncul setelah trigger tertentu | Hilangnya opsi cerita |

### Aturan
- Objective **tidak menghentikan jam**. Waktu tetap berjalan 09:00–17:00.
- Satu-satunya game over tetap **Suspicion 100%**; objective gagal hanya memengaruhi hasil.
- Objective diselesaikan lewat event global, bukan pengecekan UI:
  `DocumentStamped`, `CallResolved`, `BudgetAllocated`, `TabOpened`, `ItemInspected`.
- Saat **17:00**, semua objective aktif yang belum selesai ditandai **Expired** dan
  konsekuensinya diterapkan.
- Ringkasan akhir hari menampilkan: Selesai / Terlewat / Tersembunyi yang terbuka.

### Contoh Teks UI
```
TUGAS HARI INI
[x] Buka portal e-budgeting
[ ] Alokasikan dana Damkar minimal Rp 500 juta   (0 / 500 jt)
[ ] Proses 3 dokumen hari ini                    (1 / 3)
[ ] Jawab panggilan Pak Dedi
[ ] Jaga kaca jendela tetap terlihat (tersembunyi)
```

---

## Tokoh

| Tokoh | Peran | Fungsi naratif |
| --- | --- | --- |
| **Arya** | Pemain, Kepala Bagian Pengalokasian Anggaran | Pusat keputusan moral |
| **Bu Ratna** | Staf sekretariat, membawa berkas | Saksi kecerobohan di meja; bisa memicu Suspicion |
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
- **09:00** — event pembuka hari, objective muncul, briefing.
- **10:00–12:00** — gelombang dokumen pertama.
- **13:00** — panggilan telepon kritis (lapangan/korporasi).
- **14:00–16:00** — dokumen lanjutan + tekanan audit/media.
- **16:30** — peringatan penutupan shift.
- **17:00** — evaluasi hari, ringkasan objective, auto-save, transisi.

---

## HARI 1 — Senin: "Api Pertama"

**Tujuan naratif:** onboarding mekanik, membangun normalitas birokrasi, memperkenalkan
godaan kecil yang terasa masuk akal.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal dan cutscene pembuka (lihat bagian New Game).
2. Bu Ratna menyerahkan map berkas dan menjelaskan anggaran Rp 10 Miliar.
3. Tutorial interaktif berjalan (8 langkah).
4. Setelah tutorial: Objective Panel muncul, radio menyebut 12 titik api.
5. Dokumen pertama masuk ke tumpukan; telepon belum berdering sampai 10:40.

### Objective Hari 1
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O1-01 | Wajib | Buka portal e-budgeting | `TabOpened(Alokasi)` | Suspicion +1 (dianggap tidak siap) |
| O1-02 | Wajib | Alokasikan Damkar minimal Rp 500 juta | `BudgetAllocated(Damkar) >= 500jt` | Dedi kecewa, Suspicion +3 |
| O1-03 | Wajib | Proses 3 dokumen hari ini | 3× `DocumentStamped` | Suspicion +5 |
| O1-04 | Wajib | Jawab panggilan Pak Dedi | `CallResolved(Dedi_D1)` | Suspicion +6, `DediTrust` gagal |
| O1-05 | Sekunder | Setujui bantuan oksigen RS | Setuju dokumen RS | Suspicion +5 |
| O1-06 | Tersembunyi | Periksa hotspot sebelum menyetujui klaim | Buka tab Hotspot sebelum stempel kuitansi vendor | Tidak ada peringatan dini |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Memo Darurat Damkar A | Permintaan 120 juta untuk selang & pompa | +efektivitas, Suspicion −2 | Dedi kecewa, Suspicion +3 |
| Kuitansi CV Cahaya Logistik | Mark-up 8% perlengkapan | Corruption +4, Suspicion +2 | Suspicion −1 |
| Surat RS Darurat | Oksigen untuk 40 pasien ISPA | +kesehatan, Suspicion −3 | Suspicion +5 |
| Proposal Masker N95 | 5.000 masker untuk warga | +kesehatan, Corruption 0 | Suspicion +4 |

### Telepon (2)
- **Pak Dedi (10:40):** minta prioritas anggaran. Pilihan: janjikan percepatan / minta
  tunggu prosedur. Menunda menaikkan Suspicion kecil.
- **Budi Santoso (15:10):** tawaran "uang terima kasih" Rp 150 juta lewat kuitansi konsultan.
  Pilihan: terima (Corruption +8, Suspicion +4) / tolak sopan (Suspicion +1, flag
  `BudiRejected_D1`) / laporkan (Suspicion −2, Budi marah).

### Hotspot
12 titik api, PM2.5 sedang. Jika alokasi Damkar < 20% anggaran, muncul peringatan dini.

### Akhir Hari (17:00)
Ringkasan objective + Bu Ratna menutup shift. Jika koper/uang terlihat di meja,
Suspicion +6. Flag yang dicatat: `DediTrust`, `BudiRejected_D1`, `MaskerFunded`.

---

## HARI 2 — Selasa: "Asap Menebal"

**Tujuan naratif:** eskalasi nyata; pemain mulai merasa keputusan hari 1 punya harga.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Selasa, 09:00". Langit lebih kuning; suara batuk warga di luar.
2. Bu Ratna: "Pak, sekolah diliburkan. Banyak yang mengungsi."
3. Event monitor: laporan PM2.5 naik dan 27 titik api.
4. Objective Panel hari 2 muncul. Tidak ada tutorial lagi.
5. Dokumen pertama sudah menunggu di tumpukan.

### Objective Hari 2
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O2-01 | Wajib | Tinjau memo pembatalan segel | Buka + stempel memo segel | Suspicion +6 (menunda keputusan) |
| O2-02 | Wajib | Tangani panggilan jurnalis Maya | `CallResolved(Maya_D2)` | Suspicion +9 |
| O2-03 | Wajib | Proses 4 dokumen hari ini | 4× `DocumentStamped` | Suspicion +5 |
| O2-04 | Sekunder | Pastikan bantuan masker tersalurkan | Setuju proposal masker | Suspicion +5 |
| O2-05 | Tersembunyi | Jangan tinggalkan koper terbuka saat Bu Ratna masuk | Tutup/ simpan koper sebelum 14:00 (jika `KoperDiterima`) | Suspicion +12 |
| O2-06 | Wajib | Cek Laporan Realisasi sebelum 16:00 | Buka tab Realisasi | Suspicion +3 |

### Dokumen (5)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Memo Pembatalan Segel | Buka penyidikan konsesi PT Mega Sawit | Corruption +12, Suspicion +15 | Suspicion −4, Budi kecewa |
| Kuitansi Armada Usang | Sewa 3 unit water bombing tak layak | Corruption +8, efektivitas − | Suspicion −2, efektivitas + |
| Proposal Masker N95 (lanjutan) | 10.000 masker | +kesehatan | Suspicion +5 |
| Kuitansi Konsultan Fiktif | Jasa kajian yang tak ada | Corruption +10, Suspicion +6 | Suspicion −2 |
| Surat Evakuasi Warga | Transportasi 2 desa | +kesehatan, Suspicion −3 | Suspicion +7 |

### Telepon (3)
- **Maya (11:20):** wawancara. Pilihan: jawab transparan (Suspicion −3, flag `MayaTrust`)
  / kelakuan defensif (Suspicion +6) / tutup telepon (Suspicion +9).
- **Pak Dedi (13:10):** sektor B nyaris tak terkendali. Pilihan: realokasi cepat / minta
  bertahan (Suspicion +5).
- **Budi (16:00):** tawaran Rp 500 juta + koper. Terima (Corruption +15, Suspicion +8,
  flag `KoperDiterima`) / tolak (flag `BudiRejected_D2`) / rekam percakapan
  (flag `BuktiRekaman`, Suspicion −2, Budi curiga).

### Hotspot
27 titik api. Jika alokasi Water Bombing < 25%, muncul laporan unit darat kewalahan.

### Akhir Hari (17:00)
Jika `KoperDiterima` dan koper dibiarkan terbuka saat Bu Ratna masuk, Suspicion +12.
Jika `MayaTrust`, ia mengirim pesan: "Ada yang aneh di dokumen konsultan."

---

## HARI 3 — Rabu: "Titik Balik"

**Tujuan naratif:** puncak krisis lapangan. Keputusan hari ini menentukan apakah hari 4–5
masih bisa dikendalikan.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Rabu, 09:00". Kabut asap menembus gedung; kaca bergetar.
2. Lampu ruangan berkedip satu kali (efek atmosfer).
3. Event monitor: 45 titik api; RS darurat mengirim notifikasi merah.
4. Objective Panel hari 3 muncul; salah satu objective sekunder baru terbuka
   ("Temukan bukti titik api di konsesi") setelah pemain membuka tab Hotspot.
5. dr. Sari sudah menunggu di telepon pada 09:50.

### Objective Hari 3
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O3-01 | Wajib | Kirim bantuan oksigen ke RS darurat | Setuju dokumen oksigen | Suspicion +10, flag `RSDiabaikan` |
| O3-02 | Wajib | Hadapi audit internal BPK | Jawab telepon/ surat audit | Suspicion +8 |
| O3-03 | Wajib | Proses 5 dokumen hari ini | 5× `DocumentStamped` | Suspicion +6 |
| O3-04 | Sekunder | Temukan bukti titik api di konsesi sawit | Buka Hotspot + zoom area konsesi | Bukti tidak masuk catatan |
| O3-05 | Wajib | Tentukan nasib CV Cahaya Logistik | Pilih kambing hitam / selamatkan | Keputusan ditunda, Suspicion +5 |
| O3-06 | Tersembunyi | Simpan rekaman Budi | Jika `BuktiRekaman`, buka berkas bukti | Opsi serah bukti hari 4 hilang |

### Dokumen (5)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Klaim Water Bombing Fiktif | 1,2 M untuk 4 sorti yang tak terjadi | Corruption +20, Suspicion +12 | Suspicion −3 |
| Permohonan Oksigen RS | 80 tabung | +kesehatan besar | Suspicion +8 |
| Memo Vendor Pengganti | Alihtender ke CV Cahaya Logistik | Corruption +8, Suspicion +5 | netral |
| Surat Audit Internal | Permintaan klarifikasi anggaran | jawab jujur (Suspicion −4) / abaikan (+10) | — |
| Berkas Penyerahan Kambing Hitam | Serahkan CV Cahaya ke kejaksaan | Suspicion −15, flag `KambingHitam` | Suspicion +4, flag `VendorSelamat` |

### Telepon (3)
- **dr. Sari (09:50):** oksigen habis. Kirim dana penuh (Suspicion −5) / sebagian
  (Suspicion +2) / tolak (Suspicion +10, flag `RSDiabaikan`).
- **Pak Hendra (13:30):** audit awal. Kooperatif (Suspicion −5, flag `AuditKooperatif`)
  / defensif (Suspicion +8) / tawarkan "jalan damai" (Corruption +6, Suspicion +10).
- **Budi (15:40):** ultimatum. Terima paket besar (Corruption +18, Suspicion +10) /
  putus kerja sama (flag `BudiPutus`, Suspicion +3).

### Hotspot
45 titik api. Titik api di konsesi PT Mega Sawit terlihat jelas di peta — bukti visual
bahwa pembakaran disengaja. Jika pemain membuka tab Hotspot saat telepon Budi, muncul
dialog tambahan: "Anda tahu ini bukan kebakaran alami."

### Akhir Hari (17:00)
Jika `RSDiabaikan`, berita kematian pasien muncul di radio pagi hari 4 (Suspicion +8).
Jika `KambingHitam`, Budi mengirim bonus (Corruption +10) tetapi Maya mencium kejanggalan.

---

## HARI 4 — Kamis: "Investigasi"

**Tujuan naratif:** konsekuensi mengejar pemain. Suspicion mendekati ambang; pilihan
menjadi sempit dan mahal.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Kamis, 09:00". Koran di meja: headline investigasi Maya.
2. Bu Ratna masuk dengan wajah ragu; ia menatap koper/berkas lebih lama.
3. Event monitor: permintaan resmi berkas dari BPK.
4. Objective Panel hari 4 muncul. Jika `BuktiRekaman`, objective tersembunyi
   "Siapkan bukti untuk Maya/Hendra" langsung terlihat.
5. Panggilan Maya masuk 10:30; BPK 12:00.

### Objective Hari 4
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O4-01 | Wajib | Serahkan berkas yang diminta BPK | Pilih serahkan lengkap/ selektif | Suspicion +12 |
| O4-02 | Wajib | Hadapi wawancara Maya | `CallResolved(Maya_D4)` | Suspicion +15 |
| O4-03 | Wajib | Rekonsiliasi selisih anggaran | Selesaikan berkas rekonsiliasi | Suspicion +14 |
| O4-04 | Sekunder | Yakinkan Bu Ratna | Pilih jujur saat ia bertanya | Suspicion +8 |
| O4-05 | Tersembunyi | Siapkan bukti rekaman | Serahkan bukti ke Maya/Hendra | Opsi pengakuan hilang |
| O4-06 | Wajib | Jaga Suspicion di bawah 90% sampai 17:00 | Suspicion < 90 | Peringatan keras, bukan game over |

### Dokumen (5)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Surat Pemeriksaan BPK | Permintaan seluruh berkas | serahkan lengkap (Suspicion −8) / selektif (+12) | — |
| Memo Pimpinan | Instruksi "rapikan administrasi" | ikuti (Corruption +8, Suspicion +5) | Suspicion +2 |
| Kuitansi Besar Terakhir | 2 M dana tak terserap | Corruption +25, Suspicion +18 | Suspicion −5 |
| Berkas Rekonsiliasi | Menutup selisih anggaran | palsukan (Corruption +10, Suspicion +14) / jujur (Suspicion −10) | — |
| Surat Pengunduran Diri | Mundur sebelum diperiksa | ending khusus "Pelarian" jika dipilih | — |

### Telepon (4)
- **Maya (10:30):** menawarkan ruang klarifikasi. Bicara jujur (Suspicion −12, flag
  `MayaSekutu`) / bungkam (Suspicion +15) / ancam (Suspicion +20).
- **Pak Hendra (12:00):** tawaran kambing hitam resmi. Terima (Suspicion −20,
  Corruption +5, flag `KambingHitam`) / tolak (Suspicion +5, flag `HendraDitolak`).
- **Bu Ratna (14:20):** ia bertanya langsung, "Pak, ini uang siapa?" Pilihan: jujur
  (Suspicion −6, flag `RatnaSekutu`) / bohong (Suspicion +8) / bentak (Suspicion +12).
- **Budi (16:10):** tawaran terakhir + tiket keluar negeri. Terima (Corruption +20,
  flag `PelarianDisiapkan`) / tolak (flag `BudiTerakhir`).

### Hotspot
38 titik api (turun jika hari 3 berhasil), atau 55 (jika gagal). Perbedaan ini terlihat
di langit dan memengaruhi dialog warga.

### Akhir Hari (17:00)
Jika Suspicion ≥ 90%, muncul layar gelap dengan suara sirine dan teks "Mereka mulai
bertanya." Jika `RatnaSekutu`, ia memperingatkan satu langkah audit berikutnya.

---

## HARI 5 — Jumat: "Lonceng Terakhir"

**Tujuan naratif:** konvergensi semua keputusan. Tidak ada pilihan baru yang besar;
yang tersisa adalah menanggung akibat.

### Saat Shift Dimulai (09:00)
1. Kartu tanggal "Jumat, 09:00 — Hari Terakhir".
2. Jendela gelap atau mulai cerah, tergantung efektivitas pemadaman.
3. Event monitor: seluruh berkas likuidasi menumpuk; sistem mengunci alokasi pukul 16:00.
4. Objective Panel hari 5 muncul. Objective tersembunyi "Pilih jalan keluar" terbuka
   sesuai flag (`MayaSekutu`, `BuktiRekaman`, `PelarianDisiapkan`).
5. Telepon terakhir mulai 09:30.

### Objective Hari 5
| ID | Kategori | Teks UI | Syarat Selesai | Jika Gagal |
| --- | --- | --- | --- | --- |
| O5-01 | Wajib | Tandatangani laporan likuidasi | Stempel laporan akhir | Suspicion +10 |
| O5-02 | Wajib | Salurkan sisa dana darurat | Alokasi/pencairan terakhir | Suspicion +10 |
| O5-03 | Wajib | Jawab telepon terakhir | Selesaikan panggilan hari 5 | Suspicion +8 |
| O5-04 | Sekunder | Kembalikan sisa dana ke kas negara | Setuju berkas pengembalian | Corruption tetap |
| O5-05 | Wajib | Tutup shift hingga 17:00 | Waktu mencapai 17:00 | — (otomatis) |
| O5-06 | Tersembunyi | Pilih jalan keluar | Pengakuan (Maya/Hendra) atau pelarian (Budi) | Ending default sesuai Corruption |

### Dokumen (4)
| Dokumen | Isi | Setuju | Tolak |
| --- | --- | --- | --- |
| Laporan Likuidasi Akhir | Rekap serapan 5 hari | tanda tangan jujur / manipulasi | — |
| Permohonan Darurat Terakhir | Bantuan warga & pemadaman | +efektivitas, Suspicion −4 | Suspicion +10 |
| Memo Penutupan Audit | Menutup kasus | teken (Suspicion −10, Corruption +5) / tolak (Suspicion +3) | — |
| Berkas Pengembalian Dana | Kembalikan sisa ke kas negara | Corruption −20, Suspicion −5 | Corruption tetap |

### Telepon (3)
- **Pak Dedi (09:30):** "Kami bisa menahan api kalau ada dana hari ini."
- **dr. Sari (11:00):** pasien terakhir; minta masker dan oksigen.
- **Budi/Maya/Hendra (14:00):** salah satu menelepon sesuai flag cerita. Budi menawarkan
  pelarian; Maya menawarkan pengakuan; Hendra menawarkan kesepakatan.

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
Flag boolean turunan yang menandai apakah karhutla ditangani memadai. Dihitung sebelum
evaluasi 17:00 hari 5 dan disimpan di `GameState`:

- **`true`** jika *efektivitas pemadaman* (alokasi anggaran karhutla + realisasi lapangan)
  mencapai ambang **dan** kebutuhan warga tidak diabaikan (mis. `RSDiabaikan == false`).
- **`false`** selain itu — termasuk pemain yang sekadar diam dan tidak menanggulangi karhutla.

Ambang, bobot, dan daftar aksi final disimpan di SO (`MeterConfig`/`DayConfig`), bukan
hardcode. Nilai awal adalah placeholder dan di-tuning saat balancing.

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

**Alur:**
1. 09:00 — inspektur masuk, memperkenalkan diri, dan meminta Arya duduk. Jam game di-pause.
2. Inspektur mengajukan 3–4 pertanyaan berurutan; pemain memilih satu dari 3 opsi.
3. Jawaban benar menurunkan Suspicion. Jawaban salah menaikkan Suspicion atau langsung
   menangkap Arya (OTT).
4. Jika lolos, jam berjalan kembali dan shift berlanjut. Jika ditangkap, layar masuk ke
   urutan OTT dan permainan berakhir.

**Contoh pertanyaan (placeholder, teks final di `InvestigationDefinition`):**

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
| `DediTrust` | Bantu Dedi hari 1–2 | Dedi membela Arya di epilog |
| `BudiRejected_D1/D2` | Tolak Budi | Tawaran naik, ancaman meningkat |
| `KoperDiterima` | Terima koper hari 2 | Risiko Suspicion dari Bu Ratna |
| `BuktiRekaman` | Rekam Budi | Opsi serahkan bukti ke Maya/Hendra |
| `MayaTrust/MayaSekutu` | Transparan ke Maya | Jalur pengakuan & epilog positif |
| `KambingHitam` | Serahkan CV Cahaya | Suspicion turun, moral turun |
| `VendorSelamat` | Tolak kambing hitam | Suspicion naik, integritas terjaga |
| `RSDiabaikan` | Tolak oksigen | Suspicion & konsekuensi naratif |
| `AuditKooperatif` | Kooperatif ke BPK | Suspicion turun |
| `RatnaSekutu` | Jujur ke Bu Ratna | Peringatan dini audit |
| `PelarianDisiapkan` | Terima tiket Budi | Varian epilog Wealthy |
| `ApiTertangani` | Turunan: efektivitas pemadaman ≥ ambang & warga tidak diabaikan | Menentukan cabang ending Corruption 0% |

---

## Catatan Produksi

- Semua angka dampak di atas adalah **placeholder**; simpan di `MeterConfig`/`DayConfig`.
- Setiap dokumen wajib punya minimal satu efek meter atau flag; tidak boleh kosmetik.
- Objective didorong lewat `EventBus` (`DocumentStamped`, `CallResolved`, `BudgetAllocated`,
  `TabOpened`, `ItemInspected`), bukan pengecekan langsung di `Update`.
- Dialog telepon harus bisa dipicu ulang untuk QA lewat debug menu.
- Pastikan keempat ending dapat dicapai dalam pengujian: 0% + `ApiTertangani`, 0% + tidak
  tertangani, 40%, dan 85% Corruption.
- Teks naratif akhir (epilog) ditulis di `EndingDefinition` (SO), bukan hardcode.
