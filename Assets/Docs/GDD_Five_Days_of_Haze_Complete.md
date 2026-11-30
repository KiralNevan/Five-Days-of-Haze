# FIVE DAYS OF HAZE (GAME DESIGN DOCUMENT)

*By Kelompok 3 (Tim Pengembang Indie)*

---

## Key Info

* **Platform:** PC (Windows / Steam, Itch.io)  
* **Genre:** Narrative Bureaucracy Simulator / Resource Management / Tension Survival  
* **Target Audience:**  
  * Usia: 15–30 tahun (Pelajar, Mahasiswa, Pemerhati Isu Sosial & Kebijakan Lingkungan).  
  * Gamer Type: Penggemar game birokrasi naratif (*Papers, Please*, *Beholder*), manajemen sumber daya genting (*Frostpunk*), dan simulasi ambang risiko (*Threshold Risk Management*).  
  * Minat: Isu krisis iklim (SDG 13), kelestarian ekosistem daratan gambut (SDG 15), dan transparansi tata kelola anggaran publik.  
* **Theme/Style:** 3D Stylized Low Poly dengan pencahayaan atmosferik dramatis (*dynamic URP lighting*). Kontras tajam antara dinginnya interior meja kantor birokrasi dan kekacauan kabut asap beracun di luar jendela kota.

### Summary

*Five Days of Haze* menempatkan pemain di balik meja kerja Kepala Bagian Pengalokasian Anggaran Satgas Karhutla selama **5 hari kerja krisis (Senin s.d. Jumat, pukul 09:00 s.d. 17:00)**. Di monitor PC, ribuan hektar gambut Kalimantan membara dan ribuan warga terserang ISPA. Di atas meja kerja, pemain mengendalikan anggaran dana darurat Rp 10 Miliar. Setiap jam kantor berjalan, pemain menghadapi pilihan moral: menyalurkan anggaran penuh untuk armada water bombing dan tim damkar, atau menyunat dana demi rekening pribadi.

Game ini menerapkan dua meteran inti yang bekerja berdampingan:

1. **Corruption Meter (0% \- 100%):** Mengukur keberhasilan pemain dalam menimbun uang suap dan manipulasi anggaran untuk menentukan cabang ending di akhir hari ke-5.  
2. **Suspicion Meter (0% \- 100%):** Mengukur tingkat kecurigaan publik, audit BPK, dan penegak hukum yang berfungsi sebagai pemicu *Instant Game Over* jika mencapai 100% sebelum Jumat pukul 17:00.

> **Status build demo (18 November 2026).** Yang dapat dimainkan baru **Hari 1**: agenda bertahap 09:00–17:00, alokasi anggaran 4 pos, 4 dokumen, 3 panggilan, rapat koordinasi pukul 11:00, laporan harian pukul 15:30, ringkasan 17:00, dan OTT dasar saat Kecurigaan mencapai 100%. Hari 2–5, presentasi empat ending, save/load yang ter-wire, presentasi investigasi inspektur, audio runtime, dan atmosfer jendela belum ada. Build demo memakai batas anggaran **Rp 310.000.000** (tahap 1); angka **Rp 10 Miliar** di dokumen ini adalah target desain kampanye dan masih menunggu keputusan tim (lihat `AUDIT_ISTILAH.md`). Rincian status per stream ada di `TODO_3_STREAMS.md`.

> **Status 24 November 2026.** Gerak pemain (berdiri, berjalan, duduk), **Bu Ratna** sebagai NPC 3D, dan pengantaran berkas **sudah diimplementasikan**. Bu Ratna mengantar berkas sesuai jadwal dan menjawab pertanyaan agenda lewat dialog; dialognya **tidak** menjeda jam kantor. Panel agenda HUD masih ada; pemindahan agenda ke papan tugas dan Arsip Harian masih rencana. Rancangan lengkap ada di [`PLAN_3D_OFFICE_LOOP.md`](PLAN_3D_OFFICE_LOOP.md).

---

## Overview

### Name

**Five Days of Haze**  
Nama yang singkat, padat, dan menegangkan; merefleksikan batas waktu lima hari kerja pemain di bawah kepungan kabut asap krisis.

### Genre

Perpaduan **Narrative Bureaucracy Simulator**, **Resource Management**, dan **Tension Survival**. Pemain mengelola berkas administrasi dan alokasi dana menggunakan antarmuka portal komputer retro, berkas fisik meja, telepon kabel, dan stempel dinas.

### Play Style

*Point-and-Click Single-Room Simulator*. Berlangsung selama **5 hari kerja (Senin s.d. Jumat, 09:00–17:00)**. Pemain membagi fokus melalui 3 stasiun interaksi meja utama:

1. **Interaksi Monitor PC:** Membuka antarmuka portal OS retro multi-tab (*Alokasi Anggaran, Data Hotspot Satelit, Arsip Harian, dan Laporan Harian*).
2. **Interaksi Berkas Meja:** Memeriksa lembar memo dinas dan kuitansi klaim untuk distempel persetujuan atau penolakan.  
3. **Interaksi Gagang Telepon:** Mengangkat panggilan darurat untuk mendengarkan laporan lapangan atau tawaran lobi gelap berbatas waktu.

### Story (Overview)

Pemain berperan sebagai Arya, pejabat perbendaharaan yang baru dimutasi ke pos krisis Karhutla Kalimantan Tengah dengan anggaran Rp 10 Miliar. Di balik bencana kemarau, jejaring pemodal sawit sengaja membakar lahan gambut untuk efisiensi modal tanam. Arya berada di pusaran dua tekanan: desakan logistik damkar dan korban ISPA lapangan, versus tawaran *cashback* fiktif dan koper pelicin dari korporasi. Arya bebas memilih jalur integritas murni atau memperkaya diri, namun akumulasi kecurigaan publik dan aparat yang tidak terkendali akan menghentikan kariernya di tengah jalan.

### Unique Selling Points

* **Three-Pillar Desk Interaction:** Mekanik diegetik intuitif di mana pemain mengarahkan kursor/tangan ke 3 titik interaksi: Monitor PC (alokasi anggaran & intelijen satelit), Tumpukan Berkas (stempel setuju/tolak), dan Gagang Telepon (lobi gelap & panggilan darurat).  
* **Dual Meter Core Mechanics:** Sistem dua meteran terpisah yang saling bertolak belakang—*Corruption Meter* sebagai penentu ending akhir dan *Suspicion Meter* sebagai penentu kelangsungan hidup (game over).  
* **5-Day Shift Pressure System:** Batasan waktu operasional harian yang ketat (09:00 s.d. 17:00) yang membatasi durasi analisis berkas, respon telepon, dan pengesahan anggaran.  
* **Diegetic Feedback Environment:** Informasi kondisi bencana dan level risiko dihadirkan langsung lewat objek dunia 3D: warna langit luar jendela, getaran kaca kantor, dan dering telepon wartawan/massa di luar gedung.

---

## Story

### Main Story Overview & Setting

Berlatar di Ruang 304 Kantor Satgas Penanggulangan Karhutla Daerah. Di hadapan Arya terbentang anggaran darurat Rp 10 Miliar untuk dikelola selama 5 hari (09:00 s.d. 17:00). Seiring hari berganti, kebakaran gambut bawah tanah semakin meluas dan melepaskan partikel beracun PM2.5 ke pemukiman.

Konsorsium perkebunan sawit (*PT Mega Sawit Nusantara*) bersama vendor rekanan menyusupkan tawaran kuitansi fiktif, komisi pengadaan armada usang, dan memo pembatalan segel lahan. Arya harus bermanuver di antara instruksi kompromistis pimpinan dinas, jeritan tim damkar darat, serta ancaman kebocoran audit investigasi media sebelum lonceng jam 17:00 hari Jumat berbunyi.

### Major Themes & Lessons

* **Korupsi sebagai Akselerator Bencana Ekologis (SDG 13):** Bencana kabut asap bukan semata faktor cuaca, melainkan buah dari kompromi birokrasi dan manipulasi anggaran di balik meja kantor.  
* **Perlindungan Ekosistem Gambut (SDG 15):** Menekankan kerentanan lahan gambut tropis yang jika terbakar akan memusnahkan keanekaragaman hayati dan melepaskan cadangan karbon raksasa ke atmosfer.  
* **Harga Mahal Sebuah Integritas:** Menggambarkan ujian moral realistis saat berhadapan dengan sistem birokrasi yang kompromistis dan konsekuensi hukum yang mengintai setiap langkah serakah.

---

## Gameplay

Permainan berlangsung dari sudut pandang orang pertama (*Fixed First-Person View*) menghadap meja kerja kantor Ruang 304\. Jam dinding analog di atas meja berdetik dinamis dari **09:00 hingga 17:00**.

### Feature \#1: Tiga Stasiun Interaksi Inti Meja Kerja (Diegetic Core Interaction)

Pemain berinteraksi melalui 3 stasiun fisik meja:

1. **Arahkan Tangan / Kursor ke Monitor PC (Pusat Data Intelijen & E-Budgeting):**  
     
   * Mengklik layar monitor CRT membuka antarmuka sistem operasi retro yang memuat 4 tab navigasi utama:  
     * **Tab Alokasi Anggaran (E-Budgeting):** Mengelola pembagian anggaran BTT Rp 10 Miliar ke 4 pos (Damkar Lapangan, Water Bombing, Bantuan Logistik/Masker Warga, dan Lain-lain) lengkap dengan grafik diagram lingkaran (*pie chart*) dan slider penyesuaian dana/sunat anggaran.  
     * **Tab Data Hotspot (Intelijen Bencana):** Menampilkan peta satelit Kalimantan dengan sebaran titik api merah interaktif dan indikator konsentrasi asap PM2.5 di setiap kabupaten. Pemain menggunakannya untuk memvalidasi apakah klaim bantuan darurat di lapangan sesuai dengan kondisi riil kebakaran.  
     * **Tab Arsip Harian:** Meninjau arsip laporan bawahan dan rekam jejak serapan anggaran harian yang telah dikonfirmasi, termasuk efektivitas pemadaman di tiap sektor.
     * **Tab Laporan Harian:** Formulir enam isian manual (saldo kas, titik panas terdeteksi, kualitas udara, penyebab, kasus ISPA, dan serapan anggaran) dengan validasi inline. Form boleh diisi lebih awal, tetapi tombol kirim baru aktif pukul **15:30**.
     * **Sistem Peringatan Dini Sistem:** Layar monitor sesekali memunculkan pop-up peringatan merah jika terjadi ketimpangan ekstrem antara titik api satelit vs alokasi belanja, atau notifikasi kebocoran audit yang memicu lonjakan *Suspicion Meter*.

   

2. **Arahkan Tangan / Kursor ke Tumpukan Berkas Fisik (Validasi & Disposisi Dokumen):**  
     
   * Mengklik tumpukan dokumen di sisi kiri meja akan membuka lembar memo dinas fisik, nota intelijen, kuitansi vendor, atau surat permohonan dukungan armada.  
   * Pemain mengevaluasi berkas dan mengambil tindakan konkret menggunakan dua pilihan stempel fisik meja:  
     * **Stempel Hijau (SETUJU / PROSES ANGGARAN):** Menyetujui pencairan dana darurat atau meloloskan kuitansi *mark-up* vendor rekanan.  
     * **Stempel Merah (TOLAK / INVESTIGASI):** Menolak pengajuan janggal untuk menekan laju kecurigaan atau menolak permintaan bantuan damkar darat.  
   * Menyetujui kuitansi fiktif menaikkan *Corruption Meter*, sementara menolak berkas mencurigakan membantu meredam *Suspicion Meter*.

   

3. **Arahkan Tangan / Kursor ke Telepon Meja (Panggilan Darurat & Lobi Gelap):**  
     
   * Telepon kabel analog di sisi kanan meja berdering secara berkala pada jam-jam tak terduga dengan indikator getaran visual dan audio dering.  
   * Mengklik gagang telepon akan memunculkan jendela dialog interaktif beserta foto profil penelepon:  
     * **Panggilan Lapangan:** Laporan darurat personel damkar yang kehabisan pasokan selang atau rumah sakit darurat yang kekurangan tabung oksigen.  
     * **Lobi Gelap Korporasi:** Tawaran uang pelicin dari perwakilan vendor sawit (*Budi Santoso \- PT Mega Sawit Nusantara*) yang meminta penundaan water bombing dengan imbalan setoran tunai.  
   * Pemain memilih opsi dialog: *Terima Tawaran* (menaikkan korupsi & risiko suspisi) atau *Tolak dengan Tegas* (integritas terjaga).

### Feature \#2: Dual Meter System (Corruption Meter vs. Suspicion Meter)

Game memiliki dua indikator meteran utama dengan fungsi yang berbeda:

#### 1\. Corruption Meter (0% \- 100%) — Pengukur Keberhasilan & Penentu Ending

Menunjukkan seberapa banyak dana krisis yang berhasil dialihkan pemain ke rekening pribadi atau keuntungan gelap.

* **Cara Naik:**  
  * Menggeser slider pemotongan/sunat anggaran di portal *E-Budgeting*.  
  * Menyetujui kuitansi pengadaan fiktif dari vendor rekanan melalui stempel berkas.  
  * Menerima tawaran bantuan apresiasi / suap via telepon meja.  
* **Fungsi:** Tidak memicu Game Over di tengah permainan. Nilai akhir meteran ini pada hari Jumat pukul 17:00 menentukan cabang ending cerita.

#### 2\. Suspicion Meter (0% \- 100%) — Pengukur Risiko & Penentu Game Over

Menunjukkan intensitas sorotan publik, kecurigaan media, audit internal BPK, dan intelijen penegak hukum.

* **Faktor Penyebab Naiknya Suspicion Meter:**  
  * **Ketimpangan Alokasi Anggaran:** Memotong dana damkar darat atau armada *water bombing* secara ekstrem saat monitor satelit memperlihatkan lonjakan titik api merah yang masif.  
  * **Persetujuan Kuitansi Janggal:** Menstempel berkas pengadaan perlengkapan atau sewa logistik dengan nilai *mark-up* tidak masuk akal.  
  * **Pelepasan Segel Lahan:** Menyetujui memo pembatalan status penyidikan karhutla di area konsesi sawit tanpa rekomendasi teknis yang sah.  
  * **Pengabaian Panggilan Kritis:** Menolak mengangkat telepon investigasi dari jurnalis atau mengabaikan laporan darurat dari komandan lapangan.  
  * **Kecerobohan Fisik di Meja Kerja:** Membiarkan map dokumen rahasia atau koper suap terbuka di atas meja saat staf dinas masuk mengantarkan surat.  
* **Mekanisme Peredam Suspicion Meter:**  
  * Mengucurkan dana penuh ke posko kesehatan warga dan pengadaan masker standar N95.  
  * Menolak berkas tender bermasalah secara tegas untuk menjaga rekam jejak formal yang bersih di sistem *e-budgeting*.  
  * Mengorbankan vendor rekanan kecil dengan menyerahkan berkas pelanggarannya ke kejaksaan sebagai kambing hitam.  
* **Instant Busted Game Over (Ambang Batas 100%):**  
  * Jika Suspicion Meter mencapai **100%**, permainan langsung berhenti seketika (*Instant Game Over*) tanpa menunggu hari ke-5 berakhir. Terjadi pemadaman listrik ruangan sesaat, pintu kantor didobrak paksa (*audio shock effect*), disusul serbuan kilatan blitz kamera wartawan dan penyidik kejaksaan/KPK yang membekukan layar pemain dalam konferensi pers penangkapan OTT.

### Feature \#3: Siklus Kampanye 5 Hari & Empat Cabang Ending Akhir (Jumat Pukul 17:00)

Jika pemain berhasil bertahan hingga hari Jumat pukul 17:00 dengan menjaga **Suspicion Meter tetap berada di bawah 100%**, maka nilai akhir **Corruption Meter** dan status penanganan karhutla (**ApiTertangani**) akan mengevaluasi ending permainan:

1. **Happy Ending — Sang Penjaga Rimba (Corruption Meter \= 0%):**  
     
   * **Kondisi:** Pemain sama sekali tidak mengambil uang haram dan mengalokasikan anggaran secara tepat sasaran.  
   * **Hasil:** Kebakaran hutan gambut berhasil dipadamkan sepenuhnya. Langit Kalimantan kembali biru, indeks ISPU kembali normal, dan rakyat hidup tenang serta sehat. Pemain menerima piagam penghargaan kehormatan atas dedikasi dan integritasnya.

   

2. **Bad Ending — Negeri dalam Kabut (Corruption Meter \= 0% & ApiTertangani \= false):**  

   * **Kondisi:** Pemain tidak mengambil uang haram, tetapi juga tidak menanggulangi karhutla — anggaran pemadaman dan bantuan warga dibiarkan atau disunat.  
   * **Hasil:** Titik api membesar dan kabut asap menetap sepanjang tahun. Rakyat terus terserang ISPA. Arya tidak kaya dan tidak dipenjara, tetapi dipecat/dimutasi karena kelalaian; langit Kalimantan tetap kelabu.

3. **Bad Ending — Tanggung & Rugi (Corruption Meter 1% \- 70%):**  
     
   * **Kondisi:** Korupsi dilakukan setengah-setengah. Anggaran pemadaman terpotong sehingga operasi lapangan tidak maksimal, namun uang yang dikumpulkan pemain pun tidak seberapa untuk menjamin masa depan.  
   * **Hasil:** Hutan gambut tetap hangus terbakar luas dan kabut asap pekat menyelimuti kota. Rakyat menderita penyakit pernapasan, sementara dompet pemain tidak puas karena hasil korupsi tidak sebanding dengan beban moral dan sanksi mutasi jabatan ke pelosok terpencil.

   

4. **Wealthy but Paranoid Ending — Kaya Raya Berbalut Teror (Corruption Meter 71% \- 100%):**  
     
   * **Kondisi:** Pemain sukses menyedot anggaran dalam jumlah masif dan menerima semua suap korporasi sawit tanpa memicu Suspicion Meter menyentuh 100%.  
   * **Hasil:** Hutan gambut hangus rata menjadi tanah siap tanam sawit, menciptakan malapetaka ekologis berkepanjangan bagi warga. Arya berhasil mengamankan miliaran rupiah dan pensiun mewah. Namun, adegan penutup memperlihatkan Arya duduk di rumah mewahnya dalam kondisi batin yang tersiksa: diliputi rasa tidak nyaman, paranoid, insomnia, dan selalu gemetar ketakutan setiap kali mendengar sirine atau ketukan pintu karena bayang-bayang audit dan aparat penegak hukum yang bisa datang sewaktu-waktu.

---

### Feature \#4: Agenda Harian, Briefing Bertahap, dan Rapat Koordinasi

**Status: sebagian diimplementasikan.** Postur pemain, Bu Ratna 3D, dan pengantaran berkas sudah ada di build. Panel agenda HUD masih ada; papan tugas dan Arsip Harian masih rencana.

Hari kerja Arya berjalan dari **09:00 sampai 17:00** dan dipecah menjadi agenda yang muncul satu per satu. Agenda masih tampil di panel HUD, tetapi Arya juga bisa menanyakannya langsung ke **Bu Ratna** (asisten yang duduk di meja kecil dekat lounge). Bu Ratna mengantar setiap berkas ke meja saat jam masuknya tiba; berkas baru bisa dibuka setelah fisiknya ada di meja, sehingga Arya harus mengikuti ritme kantor, bukan menumpuk semua pekerjaan di awal shift. Papan tugas dinding dan **Arsip Harian → Disposisi Hari Ini** masih rencana.

Arya **dapat berdiri dari kursi (C)**, berjalan dengan **WASD**, dan **duduk kembali dengan E** saat berada dekat kursi. Saat berdiri, meja kerja tidak bisa dipakai; Arya harus duduk untuk membuka monitor, telepon, atau berkas. Perpindahan ini membuat ruang kantor, Bu Ratna, dan perabot 3D benar-benar dipakai dalam gameplay, bukan hanya latar belakang.

**Jadwal contoh Hari 1:**

| Waktu | Agenda | Pemicu | Dampak jika terlewat |
| --- | --- | --- | --- |
| 09:00 | Baca arsip kemarin, tentukan prioritas, dan sahkan anggaran | Membuka tab arsip **dan** mengunci alokasi anggaran | Kecurigaan naik; prioritas hari itu tidak pernah ditetapkan |
| 10:00 | Cek proposal yang masuk ke meja | Membuka memo Damkar yang baru tersedia | Kecurigaan naik; kebutuhan lapangan tidak tercatat |
| 10:40 | Telepon Dedi dari lapangan | Panggilan masuk dengan jitter ±3 menit | Kecurigaan naik; keputusan darurat diambil tanpa Arya |
| 11:00 | Rapat koordinasi darurat | Rapat dimulai otomatis; jam kantor berhenti | Kecurigaan naik; notulen rapat tidak tercatat |
| 12:00 | Istirahat sambil memantau titik panas | Membuka tab hotspot | Kecurigaan naik; Arya kehilangan pembaruan lapangan |
| 13:30 | Cek proposal baru dan laporan lapangan | Membuka surat RS Darurat yang baru tersedia | Kecurigaan naik; bantuan oksigen tidak diproses |
| 14:10 | Telepon Pak Surya meminta laporan | Panggilan masuk dengan jitter ±4 menit | Kecurigaan naik; atasan mencatat Arya tidak responsif |
| 15:00 | Kuitansi CV Cahaya Logistik masuk | Berkas baru tersedia di meja | Peluang audit dan kecurigaan meningkat |
| 15:10 | Telepon Budi dari Mega Sawit | Panggilan masuk dengan jitter ±3 menit | Tawaran lobi tidak terdokumentasi |
| 15:30 | Susun dan kirim laporan harian | Form laporan dibuka untuk dikirim | Kecurigaan naik; laporan harian tidak diterima pimpinan |
| 17:00 | Shift berakhir | Jam kantor mencapai 17:00 | Evaluasi akhir hari dijalankan |

**Rapat koordinasi darurat** memakai jendela rapat khusus yang menutupi meja kerja. Saat rapat dimulai, jam kantor tetap berjalan dan kursor dilepas agar Arya bisa memilih keputusan. Jendela rapat menampilkan peserta, agenda, situasi terkini, tiga pilihan keputusan, dan notulen setelah keputusan diambil. Setiap pilihan menerapkan aturan meter (misalnya memprioritaskan titik panas menurunkan kecurigaan, sedangkan menunda keputusan menaikkannya). Tombol **Tutup Rapat** baru muncul setelah keputusan tercatat; menutup rapat menjalankan jam kantor kembali. Selama rapat, tombol Esc tidak menutup jendela agar keputusan tidak terlewat tanpa sengaja.

**Laporan harian** tetap memakai enam isian manual dengan validasi inline. Form boleh diisi lebih awal, tetapi tombol kirim baru aktif setelah pukul **15:30**. Laporan yang mengandung deviasi mencatat risiko audit lebih tinggi, dan penyelesaian laporan menutup agenda terakhir hari itu.

---

## Aesthetics

### Art

* **Genre:** Stylized 3D Low Poly dengan tata cahaya dinamis Unity URP. Efisien dan terukur untuk tim 3 orang.  
* **Shapes:** Geometri kaku pada perabot kantor (meja kotak, lemari arsip baja, map persegi) merefleksikan birokrasi, kontras dengan kepulan partikel asap organik di luar jendela.  
* **Lines:** Garis tegas pada kusen jendela dan bilik kantor yang semakin suram akibat akumulasi debu jelaga abu-abu.

### Music

* **Genre:** Minimalist Dark Ambient berpadu dawai instrumen petik tradisional Sape' Dayak bernada minor lambat dengan gema rendah.  
* **Mood:** Menekan, klaustrofobik, dan sarat ketegangan moral.  
* **Instruments:** Synth drone frekuensi rendah, dawai Sape' akustik, detak mekanik jarum jam dinding, dan deru hembusan angin berasap.
* **Dinamika Kecurigaan:** Pada 0–39%, musik gelap berhenti dan ambience kantor menjadi dominan. Pada 40–69%, musik dark ambient masuk bertahap. Pada 70–100%, lapisan drone mencekam ditambahkan hingga intensitas penuh.

### User Interface (UI)

**Status: sebagian diimplementasikan.** Antarmuka diegetik di bawah adalah target desain; Bu Ratna 3D dan postur pemain sudah ada, sedangkan penghapusan panel agenda HUD dan papan tugas masih rencana.

Antarmuka diegetik yang menyatu dengan lingkungan ruang kantor 3D:

* Monitor PC CRT menampilkan portal SIPD multi-tab (Alokasi Anggaran, Data Hotspot, Arsip, dan Laporan Harian).  
* **Sudah ada:** **Bu Ratna** (NPC 3D) duduk di meja asisten, berdiri dan berjalan untuk mengantar berkas ke meja Arya, lalu menjawab pertanyaan seperti "apa yang harus saya kerjakan sekarang?" lewat dialog. Dialog tidak menjeda jam. Agenda masih tampil di panel HUD; papan tugas dan Arsip Harian masih rencana.
* Jendela **Rapat Koordinasi Darurat** menampilkan peserta, agenda, situasi, pilihan keputusan, dan notulen; jam kantor tetap berjalan selama rapat.
* Dua indikator terpasang jelas di layar/meja: **Corruption Meter (0% \- 100%)** dan **Suspicion Meter (0% \- 100%)**.  
* Jam dinding analog di atas meja sebagai pemantau progres shift **09:00 s.d. 17:00**.  
* Map berkas fisik, kuitansi vendor, telepon kabel, dan stempel meja yang dapat diklik langsung; berkas baru **diantar Bu Ratna** ke meja sesuai jam masuknya.

---

## Why the World Needs This Game

* Membongkar kenyataan bahwa karhutla bukan sekadar bencana alamiah, melainkan sering kali berakar dari kelalaian terencana dan korupsi anggaran di ruang birokrasi (SDG 13).  
* Mengedukasi arti penting ekosistem lahan gambut Kalimantan sebagai penyimpan cadangan karbon bumi dan benteng keanekaragaman hayati (SDG 15).  
* Menghadirkan simulasi dilema moral yang memikat lewat mekanik ambang risiko ganda (*dual-threshold tension*): memperlihatkan bahwa kekayaan hasil korupsi tidak pernah membawa kedamaian batin.  
* Menumbuhkan kesadaran kritis generasi muda terhadap pentingnya transparansi tata kelola anggaran publik serta penegakan hukum lingkungan yang tegas.