# PLAN — Ruang Kantor 3D, Bu Ratna, dan Inspektur

Status: **sebagian diimplementasikan.** Inspektur 3D, kotak dialog JRPG, portrait, pemicu
demo, jalur penangkapan, postur pemain, Bu Ratna 3D, dan pengantaran berkas sudah masuk
scene + test. Agenda diegetik (papan tugas/monitor) dan penghapusan panel agenda HUD masih
rencana. Bagian yang belum ditandai selesai di dokumen ini belum ada di kode.

Acuan desain: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md),
[`STORY_5_DAYS.md`](STORY_5_DAYS.md), dan
[`PLAN_INSPECTOR_EVENT.md`](PLAN_INSPECTOR_EVENT.md).

## Tujuan

Dosen menilai game dari objek 3D yang benar-benar dipakai. Karena itu ruang kantor harus
terasa hidup: pemain bisa berdiri dan berjalan, ada asisten yang bergerak mengantar berkas,
dan inspektur benar-benar masuk ke ruangan saat kecurigaan tinggi. Semua ini harus terlihat
di layar, bukan hanya teks di HUD.

## Kondisi Saat Ini

- Pemain duduk di meja dan langsung memakai monitor, telepon, serta berkas.
- Pemain sudah bisa berdiri, berjalan, dan duduk kembali.
- Panel agenda masih ada di HUD.
- Bu Ratna 3D sudah ada, duduk di meja asisten, dan mengantar berkas.
- Inspektur 3D sudah ada: **model detektif dari aset pengguna** dengan animasi Talking,
  kamera menoleh ke kepala, portrait RenderTexture, dan kotak dialog JRPG di bawah layar.
  Pemicu demo 70% aktif di `PoliceInspector.asset`.

## Rencana Perubahan

### 1. Postur Pemain (selesai)

- Pemain mulai **duduk** di kursi meja kerja agar pembukaan tetap sama.
- Tekan **C** untuk berdiri. Saat berdiri, pemain bisa berjalan dengan **WASD** dan melihat
  sekitar dengan mouse.
- Saat berdiri, monitor, telepon, dan berkas **tidak bisa dipakai**. Pemain harus duduk
  lagi untuk bekerja.
- Arahkan crosshair ke kursi atau meja, lalu tekan **E** untuk duduk.
- Gerakan dibatasi di dalam ruangan agar pemain tidak menembus dinding.
- Perpindahan duduk/berdiri dibuat halus, bukan pindah posisi kamera secara mendadak.

### 2. Bu Ratna, Asisten 3D (selesai)

- Bu Ratna duduk di **meja asisten kecil** dekat lounge, menghadap meja pemain.
- Sofa tetap dipakai untuk tamu dan inspektur.
- Model masih **placeholder dari primitif** (badan, kepala, lengan, kaki, tag nama) karena
  belum ada aset karakter final. Nanti model bisa diganti tanpa mengubah logika.
- Saat diajak bicara dengan **E**, Bu Ratna berdiri, menghadap pemain, dan menjawab:
  - sapaan hari itu;
  - agenda/objective yang sedang aktif;
  - berkas berikutnya yang akan diantar;
  - pertanyaan "apa yang harus saya kerjakan sekarang?".
- Saat jam masuk berkas tiba, Bu Ratna berdiri, berjalan ke meja pemain, dan meletakkan
  berkas. Setelah itu ia kembali ke mejanya.
- Dialog Bu Ratna **tidak** menjeda jam kantor. Pengantaran berkas ditahan selama dialog
  atau viewer berkas terbuka; telepon dan rapat tidak menahan pengantaran, dan jam tetap
  berjalan sesuai aturan masing-masing.

### 3. Berkas Harus Diantar (selesai)

- Berkas baru bisa dibuka setelah fisiknya ada di meja.
- Waktu ketersediaan berkas saja tidak cukup; status "sudah diantar" disimpan terpisah.
- Saat hari berganti, status pengantaran direset.
- Jika pemain sedang membaca berkas lain, Bu Ratna menunggu sampai berkas itu selesai.

### 4. Agenda Tanpa Panel HUD (belum)

- HUD tetap menampilkan jam, hari, Corruption, Suspicion, dan status kebakaran.
- **Panel agenda dihapus dari HUD.**
- Agenda dibaca secara diegetik lewat:
  - dialog Bu Ratna;
  - papan tugas di dinding;
  - monitor → **Arsip Harian → Disposisi Hari Ini**.
- Tujuannya agar pemain berinteraksi dengan ruangan dan asisten, bukan menatap panel.

### 5. Inspektur di Dalam Ruangan (selesai)

Presentasi inspektur dibuat berbeda dari overlay penuh:

- Inspektur memakai **model detektif dari aset pengguna** dengan animasi Talking. Aset ada di
  `Assets/_Project/Art/Characters/Inspector/Detective/`; lisensi sumber belum dikonfirmasi.
- Saat kecurigaan mencapai **70%**, kamera menoleh ke kepala inspektur dan **kotak dialog
  JRPG** muncul di bagian bawah layar.
- Kotak dialog berisi portrait 3D, nameplate, role, progres, pertanyaan, tiga pilihan jawaban,
  reaksi singkat + **LANJUT**, serta panel hasil + **TUTUP**.
- Portrait memakai RenderTexture dari kamera layer 31 dan lampu portrait terpisah.
- Jam kantor tetap berjalan selama interogasi. Panel hasil tetap terbuka sampai pemain
  menekan **TUTUP**; jika pemain ditangkap, OTT menghentikan jam.
- Jawaban fatal memicu penangkapan; setelah **TUTUP**, OTT `Operasi Tangkap Tangan` tampil dan
  jam berhenti.
- Untuk keperluan demo, inspektur dipicu **langsung** saat kecurigaan 70%
  (`immediateTrigger: 1`). Matikan opsi ini untuk aturan kampanye.
- Detail aturan, konten, dan event ada di `PLAN_INSPECTOR_EVENT.md`.

## Urutan Pengerjaan yang Diusulkan

1. **Data:** `AssistantDefinition` dan konten dialog Bu Ratna; konfigurasi pengantaran
   **(selesai)**.
2. **Logika:** status berkas "belum diantar/sudah diantar", jadwal pengantaran, dan laporan
   agenda. Logika tidak boleh bergantung pada UI. **(selesai)**
3. **Postur pemain:** duduk/berdiri, gerak, batas ruangan, dan interaksi meja hanya saat duduk.
   **(selesai; batas ruangan mengandalkan collider dinding/pintu)**
4. **Tampilan Bu Ratna:** model primitif, pose duduk/berdiri, jalan, dan animasi menaruh
   berkas. **(selesai)**
5. **UI:** panel dialog Bu Ratna dan penghapusan panel agenda HUD.
   **(dialog selesai; panel agenda HUD belum dihapus)**
6. **Inspektur:** tampilan 3D, panel interogasi, dan jalur penangkapan **(selesai)**.
   Jam kantor tidak dijeda; lihat catatan di `PLAN_INSPECTOR_EVENT.md`.
7. **Scene:** meja asisten, kursi pemain, waypoint, dan penempatan inspektur
   **(meja asisten dibuat runtime; penempatan inspektur selesai; waypoint belum)**.
8. **Test:** pengantaran berkas, laporan agenda, postur, pemicu inspektur, jawaban benar/fatal,
   dan panel hasil **(test pengantaran, postur, dialog, dan inspektur lulus)**.
9. **Dokumentasi:** perbarui GDD, STORY, ARCHITECTURE, TODO, dan TODO_3_STREAMS setelah
   implementasi benar-benar ada. **(ARCHITECTURE, GDD, PLAN, dan TODO_3_STREAMS diperbarui)**

## Kriteria Selesai

- Pemain bisa berdiri, berjalan, dan duduk kembali; meja hanya aktif saat duduk. **(selesai)**
- Bu Ratna terlihat di ruangan, duduk di mejanya, berdiri, berjalan, dan meletakkan berkas.
  **(selesai)**
- Berkas tidak bisa dibuka sebelum Bu Ratna mengantarnya. **(selesai)**
- Pemain bisa menanyakan agenda ke Bu Ratna; panel agenda HUD tidak ada.
  **(dialog selesai; panel agenda HUD masih ada)**
- Inspektur muncul di dalam ruangan saat kecurigaan 70%, dan interogasi bisa selesai atau
  berakhir dengan penangkapan. **(selesai)**
- Tidak ada error kompilasi atau error runtime saat scene dimainkan. **(terverifikasi)**
- Test EditMode dan PlayMode yang relevan lulus. **(129/129 EditMode, 7/7 PlayMode)**

## Di Luar Cakupan Rencana Ini

- Model dan animasi karakter final.
- Voice-over.
- Animasi tangan pemain.
- Sinematik penangkapan penuh.
- Save/load status pengantaran di tengah hari.
