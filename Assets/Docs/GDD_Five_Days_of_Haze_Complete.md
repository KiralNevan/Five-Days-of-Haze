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

---

## Overview

### Name

**Five Days of Haze**  
Nama yang singkat, padat, dan menegangkan; merefleksikan batas waktu lima hari kerja pemain di bawah kepungan kabut asap krisis.

### Genre

Perpaduan **Narrative Bureaucracy Simulator**, **Resource Management**, dan **Tension Survival**. Pemain mengelola berkas administrasi dan alokasi dana menggunakan antarmuka portal komputer retro, berkas fisik meja, telepon kabel, dan stempel dinas.

### Play Style

*Point-and-Click Single-Room Simulator*. Berlangsung selama **5 hari kerja (Senin s.d. Jumat, 09:00–17:00)**. Pemain membagi fokus melalui 3 stasiun interaksi meja utama:

1. **Interaksi Monitor PC:** Membuka antarmuka portal OS retro multi-tab (*Alokasi Anggaran, Data Hotspot Satelit, Laporan Realisasi, dan Pengajuan Darurat*).  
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
     * **Tab Laporan Realisasi:** Meninjau rekam jejak serapan anggaran harian yang telah dikonfirmasi dan melihat persentase efektivitas pemadaman di tiap sektor.  
     * **Tab Pengajuan Darurat:** Berisi daftar antrean proposal elektronik dari instansi terkait, rumah sakit daerah, dan posko bencana yang menunggu disposisi pencairan dana.  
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

## Aesthetics

### Art

* **Genre:** Stylized 3D Low Poly dengan tata cahaya dinamis Unity URP. Efisien dan terukur untuk tim 3 orang.  
* **Shapes:** Geometri kaku pada perabot kantor (meja kotak, lemari arsip baja, map persegi) merefleksikan birokrasi, kontras dengan kepulan partikel asap organik di luar jendela.  
* **Lines:** Garis tegas pada kusen jendela dan bilik kantor yang semakin suram akibat akumulasi debu jelaga abu-abu.

### Music

* **Genre:** Minimalist Dark Ambient berpadu dawai instrumen petik tradisional Sape' Dayak bernada minor lambat dengan gema rendah.  
* **Mood:** Menekan, klaustrofobik, dan sarat ketegangan moral.  
* **Instruments:** Synth drone frekuensi rendah, dawai Sape' akustik, detak mekanik jarum jam dinding, dan deru hembusan angin berasap.

### User Interface (UI)

Antarmuka diegetik yang menyatu dengan lingkungan ruang kantor 3D:

* Monitor PC CRT menampilkan portal E-Budgeting multi-tab (Alokasi, Data Hotspot, Realisasi, Pengajuan Darurat).  
* Dua indikator terpasang jelas di layar/meja: **Corruption Meter (0% \- 100%)** dan **Suspicion Meter (0% \- 100%)**.  
* Jam dinding analog di atas meja sebagai pemantau progres shift **09:00 s.d. 17:00**.  
* Map berkas fisik, kuitansi vendor, telepon kabel, dan stempel meja yang dapat diklik langsung.

---

## Why the World Needs This Game

* Membongkar kenyataan bahwa karhutla bukan sekadar bencana alamiah, melainkan sering kali berakar dari kelalaian terencana dan korupsi anggaran di ruang birokrasi (SDG 13).  
* Mengedukasi arti penting ekosistem lahan gambut Kalimantan sebagai penyimpan cadangan karbon bumi dan benteng keanekaragaman hayati (SDG 15).  
* Menghadirkan simulasi dilema moral yang memikat lewat mekanik ambang risiko ganda (*dual-threshold tension*): memperlihatkan bahwa kekayaan hasil korupsi tidak pernah membawa kedamaian batin.  
* Menumbuhkan kesadaran kritis generasi muda terhadap pentingnya transparansi tata kelola anggaran publik serta penegakan hukum lingkungan yang tegas.