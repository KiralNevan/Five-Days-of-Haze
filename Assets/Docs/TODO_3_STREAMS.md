# TODO — Rencana 3 Stream (3 Minggu)

Pembagian kerja untuk **3 orang**, masing-masing memegang satu stream vertikal agar
tidak saling menunggu. Target: **vertical slice playable di akhir Minggu 1**, konten dan
fitur lengkap di akhir Minggu 2, serta build stabil akhir Minggu 3.

Acuan desain: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md).
Rencana 3D: [`PLAN_3D_OFFICE_LOOP.md`](PLAN_3D_OFFICE_LOOP.md). Arsitektur:
[`ARCHITECTURE.md`](ARCHITECTURE.md). Skrip demo:
[`DEMO_DAY1_SCRIPT.md`](DEMO_DAY1_SCRIPT.md).

> **Status dokumen:** diperbarui 21 November 2026. Checklist memakai penanda
> `[x]` selesai, `[~]` sebagian, `[ ]` belum. Bagian mingguan tetap dipertahankan
> sebagai rencana; status nyata ada di dalam tiap bagian dan di Snapshot di bawah.

## Snapshot Progres (21 November 2026)

**Dapat dimainkan sekarang:** `Assets/_Project/Scenes/Office.unity`, **Hari 1 penuh**
dari 09:00 sampai ringkasan 17:00.

- **Waktu & sesi:** `GameClock` 09:00–17:00, `GameRoot`/`GameSession`, `EventBus`,
  `MeterSystem`, `BudgetManager`, `ObjectiveSystem`, `MeetingSystem`, `FireCondition`.
- **Agenda Hari 1:** 6 objective bertahap. Panel agenda masih ada di HUD. **Sudah ada:**
  dialog Bu Ratna membacakan agenda aktif dan berkas berikutnya; berkas baru bisa dibuka
  setelah Bu Ratna mengantarnya ke meja. Papan tugas/monitor disposisi masih rencana.
- **Monitor SIPD:** 4 tab — **Alokasi Anggaran**, **Sebaran Hotspot**, **Arsip Harian**,
  **Laporan Harian**. Alokasi 4 pos dengan pie chart, slider, potongan (skim), validasi
  total, dan tombol **SAHKAN ALOKASI** yang mengunci keputusan.
- **Dokumen:** 4 berkas Hari 1 (Memo Damkar, Surat RS Darurat, Proposal Masker N95,
  Kuitansi CV Cahaya Logistik) dengan panel alasan wajib dan preview dampak meter.
- **Telepon:** 3 panggilan Hari 1 (Dedi 10:40, Pak Surya 14:10, Budi 15:10) dengan
  pilihan dialog dan konsekuensi meter.
- **Rapat koordinasi:** otomatis pukul 11:00, menjeda jam, pilihan keputusan, notulen,
  dan tombol tutup.
- **Laporan harian:** 6 isian manual dengan validasi inline; tombol kirim aktif 15:30.
- **Penutup Hari 1:** ringkasan 17:00, serta overlay OTT dasar saat Kecurigaan 100%.
- **Presentasi:** scene kantor 3D dengan aset Kenney/Poly Haven/Poly Pizza, desktop XP,
  kursor kustom, HUD meter/jam/hari, `DocumentView`, `PhoneView`, `MeetingView`,
  `DaySummaryView`, `OttOverlayView`. **Sudah ada:** pemain bisa berdiri/berjalan (C/WASD)
  dan duduk kembali (E); Bu Ratna adalah NPC 3D placeholder yang duduk di meja asisten,
  mengantar berkas, dan menjawab pertanyaan agenda lewat dialog.
- **Data:** `SO_Day_01`, 4 `DocumentDefinition`, 3 `PhoneCallDefinition`,
  1 `MeetingDefinition`, `BudgetConfig` (Rp 310.000.000), `MeterConfig`, `GameConfig`.
- **Investigasi:** `InvestigationSystem`, `PoliceInspector.asset`, inspektur 3D model detektif
  (aset pengguna), kotak dialog JRPG, portrait RenderTexture, pemicu demo 70%, dan OTT
  penangkapan.
- **Test terdaftar:** 21 berkas EditMode (129 test) + 1 berkas PlayMode (7 test).
  Run penuh terakhir: **129/129 EditMode** dan **7/7 PlayMode** pada 24 November 2026
  (setelah postur pemain, Bu Ratna 3D, dan pengantaran berkas).

**Belum ada (gap utama):**

- Hari 2–5: belum ada `DayConfig`, dokumen, telepon, atau rapat.
- `EndingResolver` dan empat adegan ending.
- `SaveSystem` dan perpindahan hari.
- `WindowAtmosphere` dan audio runtime (SFX Kenney sudah ada di folder, belum di-wire).
- `DemoControls` (F6–F9) yang disebut di skrip demo.
- Urutan OTT sinematik penuh; saat ini baru overlay teks.
- Build `.exe` dan dry run 8 menit yang tercatat.

**Keputusan terbuka:** GDD memakai **Rp 10 Miliar**, build demo memakai
**Rp 310.000.000**. Sesuai `AUDIT_ISTILAH.md`, angka tidak diubah sebelum tim memutuskan;
semua konten Hari 1 saat ini mengikuti Rp 310 juta.

## Peran & Kepemilikan

| Stream | Peran | Fokus | Folder yang dimiliki |
| --- | --- | --- | --- |
| **A — Systems** | Programmer (logika) | Waktu, anggaran, meter, objective, rapat, kebakaran, ending, save, test | `Scripts/Core`, `Scripts/Budgeting`, `Scripts/Meters`, `Scripts/Gameplay`, `Data/Config`, `Data/Days`, `Scripts/Editor` |
| **B — Interaction & Content** | Programmer + penulis konten | Dokumen, telepon, interaksi meja, isi 5 hari | `Scripts/Documents`, `Scripts/Phone`, `Scripts/Interaction`, `Data/Documents`, `Data/Calls`, `Data/Meetings`, `Prefabs/Office` (logic) |
| **C — Presentation** | Programmer/artist | Scene, UI diegetik, audio, atmosfer, ending | `Scripts/UI`, `Scripts/Audio`, `Scripts/Player`, `Scripts/Environment`, `Art`, `UI`, `Audio`, `Prefabs/UI`, `Scenes`, `Settings` |

Aturan kepemilikan:

- **Hanya pemilik folder yang mengedit foldernya.** Butuh perubahan di folder stream lain?
  Ajukan lewat PR kecil atau minta pemiliknya.
- **Scene hanya disentuh Stream C.** A dan B bekerja lewat prefab; C yang merakit scene.
- `ObjectiveSystem`, `MeetingSystem`, dan `FireCondition` berada di `Scripts/Gameplay`
  (Stream A), tetapi dipakai bersama. Perubahan kontrak event harus disepakati A/B/C.
- File bersama (`Packages/manifest.json`, `ProjectSettings/`) hanya diubah setelah diskusi.

## Ritme Mingguan

- **Senin:** sinkron 30 menit — target minggu, dependensi, pembagian PR.
- **Rabu:** integration check — merge PR yang siap ke `develop`, mainkan build.
- **Jumat:** demo + retrospektif; tag build `w1`, `w2`, dst.
- Setiap stream bekerja di branch sendiri: `feat/a-*`, `feat/b-*`, `feat/c-*`.
- PR ke `develop`; `develop` → `main` hanya di akhir minggu 3. Selama `develop` belum ada, PR masuk ke `main`.
- **Minggu 2 tanpa buffer:** fitur yang belum selesai Jumat pindah ke daftar potong, bukan ke Minggu 3.

## Minggu 1 — Fondasi & Vertical Slice

**Tujuan:** satu shift bisa dimainkan end-to-end dengan 1 dokumen + 1 telepon.

**Status: selesai 15 November 2026; diperluas 17–18 November 2026.**

### Stream A — Systems

- [x] Assembly Definition: `FiveDaysOfHaze.Core`, `.Gameplay`, `.UI`, `.Audio`, `.Editor`.
- [x] `GameClock` (09:00–17:00, skala waktu, event `HourChanged`/`DayEnded`).
- [x] `GameState` + `EventBus` (event bertipe).
- [x] `MeterSystem` (Corruption & Suspicion, clamp 0–100, event `MeterChanged`).
- [x] `MeterConfig` (SO) + nilai awal untuk balancing.
- [x] EditMode test: clamp meter & event.
- [x] Setup Input System map `Desk` (Point/Click/Interact).
- [x] **Tambahan:** `BudgetManager` + `BudgetConfig` (4 pos, validasi total, skim, commit).
- [x] **Tambahan:** `ObjectiveSystem` + `DayConfig` Hari 1 (6 objective, jadwal, status gagal).
- [x] **Tambahan:** `MeetingSystem` (rapat otomatis, pause clock, notulen, dampak meter).
- [x] **Tambahan:** `FireCondition` (`ApiTertangani` dari alokasi efektif + flag warga).

### Stream B — Interaction & Content

- [x] `DocumentDefinition` (SO) + `DocumentSystem` (antrean, buka, stempel).
- [x] `PhoneCallDefinition` (SO) + `PhoneSystem` (jadwal dering, dialog, pilihan).
- [x] `DeskInteractable` (raycast 3D: Monitor, Berkas, Telepon) + highlight hover.
- [x] Konten contoh: 1 kuitansi fiktif, 1 memo darurat, 1 panggilan damkar, 1 tawaran suap.
- [x] Dampak dokumen/telepon → `MeterSystem` (lewat rule katalog, bukan angka hardcode).
- [x] **Tambahan:** jam masuk berkas (`AvailableMinute`) dan jadwal panggilan (`ScheduledMinute`).
- [x] **Tambahan:** konten Hari 1 lengkap: 4 dokumen, 3 panggilan, 1 rapat.
- [x] **Tambahan:** panel alasan keputusan wajib sebelum stempel.

### Stream C — Presentation

- [x] Blockout scene `Office` (meja, monitor CRT, tumpukan berkas, telepon kabel, jendela).
- [x] URP lighting + Global Volume (kontras interior dingin vs luar hangat/asap).
- [x] HUD: jam, hari, `Corruption Meter`, `Suspicion Meter`.
- [ ] **Rencana:** panel agenda dihapus; agenda pindah ke Bu Ratna/papan tugas/monitor.
  **Sebagian:** dialog Bu Ratna sudah tersedia; panel HUD masih ada.
- [x] Shell UI monitor 4 tab: **Alokasi**, **Hotspot**, **Arsip Harian**, **Laporan Harian**
  + navigasi tab (klik/F1–F4).
- [x] `DocumentView` dan `PhoneView` (overlay dasar, tombol Setuju/Tolak & opsi dialog).
- [x] **Tambahan:** desktop ala Windows XP dan ikon SIPD sebelum portal terbuka.
- [x] **Tambahan:** `MeetingView`, `DaySummaryView`, `OttOverlayView`, kursor kustom.
- [x] **Tambahan:** perbaikan environment (PBR Poly Haven, prop Kenney/Poly Pizza, plakat).
- [x] **24 Nov:** Bu Ratna (NPC 3D placeholder) di meja asisten, animasi
  berdiri/berjalan/menaruh berkas, dialog agenda, dan tag nama.
- [x] **24 Nov:** postur pemain duduk/berdiri; C untuk berdiri, WASD berjalan,
  dekat kursi + E untuk duduk. Interaksi meja hanya aktif saat duduk.

**Checkpoint W1 (Jumat):** build `w1` — jam berjalan, stempel 1 dokumen mengubah meter,
1 telepon bisa dijawab, HUD ikut berubah.

**Status W1 — selesai (15 Nov 2026):**

- Scene `Office` ter-wire end-to-end: `GameRoot` → `OfficeSession` → `DocumentSystem`/`PhoneSystem`,
  HUD dinamis, `DocumentView`, `PhoneView`, `MonitorShell`, dan Global Volume (`OfficeVolumeProfile`).
- Verifikasi headless saat itu: kompilasi bersih, EditMode **44/44**, PlayMode **3/3**.
- Catatan: build `.exe` `w1` dan playtest shift penuh manual belum dilakukan.
- Utang teknis: interaksi meja di scene masih memakai raycast `FirstPersonController`
  (membuka overlay berdasarkan nama objek); `DeskInteractable`/`DeskController` belum dipasang.

## Minggu 2 — Kampanye 5 Hari & Fitur Penuh

**Tujuan:** Hari 1–5 bisa dimainkan berurutan, progres tersimpan, empat ending dan
investigasi berfungsi, serta presentasi tidak lagi placeholder.

**Status: sebagian.** Hari 1 selesai dan presentasi investigasi sudah ada; Hari 2–5, save,
ending, audio, dan atmosfer belum ada.

**Urutan kerja (Senin–Jumat):**

- **Sen–Sel:** kerangka Hari 2–5 (A) + konten minimum (B) + UI/atmosfer per hari (C).
- **Rab:** `SaveSystem`, `EndingResolver`, teks dan presentasi ending.
- **Kam:** `InvestigationSystem`, overlay inspektur, urutan OTT penuh, audio.
- **Jum:** integrasi, `DemoControls`, content freeze, build `w2`, bugfix.

**Garis keras:** dokumen minimum **3/hari**, telepon minimum **2/hari**, satu rapat/hari.
Jika Rabu belum ada dua hari yang bisa dimainkan, potong variasi dialog/animasi—bukan
save, ending, atau investigasi.

### Stream A — Systems

- [ ] `DayConfig` Hari 2–5 (SO) — objective, dokumen, telepon, rapat, jam laporan per hari.
- [ ] Perpindahan hari: `EndDay` menyimpan progres, memuat `DayConfig` berikutnya, dan
  memulai shift 09:00; reset state harian tanpa memuat ulang scene secara manual.
- [ ] `EndingResolver` 4 cabang: Happy (0% + `ApiTertangani`), Negeri dalam Kabut
  (0% + tidak tertangani), Bad (1–70%), Wealthy but Paranoid (71–100%) + 8 test.
- [ ] `SaveSystem` JSON per hari: auto-save saat `DayEnded`, resume saat boot, reset sesi,
  dan edge case keluar di tengah shift + 6 test.
- [x] `InvestigationSystem` + `InvestigationDefinition`: picu saat Suspicion ≥ 70% pada
  17:00 Hari 1–4, inspektur datang 09:00 besoknya, pause clock, evaluasi jawaban,
  `PlayerArrested` + test sesuai `PLAN_INSPECTOR_EVENT.md` (termasuk pemicu demo langsung).
- [ ] Kontrak event presentasi untuk C: `InstantBusted`, `PlayerArrested`, `EndingResolved`,
  `DayStarted`, agar urutan OTT/ending tidak bergantung pada nama objek scene.
- [ ] `DemoControls` (F6 ganti hari, F7 set meter, F8 picu ending, F9 reset/percepat jam).
- [ ] Balancing sementara per hari (`MeterConfig`, `BudgetConfig`); final di Minggu 3.
- [ ] Perluas `ContentValidator` untuk Hari 2–5 (ID unik, referensi meter, jadwal valid).
- [ ] Perbaiki bug integrasi harian; jaga Console bersih.

### Stream B — Interaction & Content

- [ ] Dokumen Hari 2–5: minimum 3/hari (target 4), ID unik, `AvailableMinute`,
  aturan meter, dan panel alasan keputusan.
- [ ] Telepon Hari 2–5: minimum 2/hari, jadwal, pilihan dialog, dan penalti terlewat.
- [ ] Rapat koordinasi Hari 2–5: satu per hari, agenda, pilihan, notulen, dampak meter.
- [ ] Rantai konsekuensi: panggilan terlewat, pelepasan segel, koper terbuka, dan
  laporan menyimpang per hari; pastikan terlihat di ringkasan/ending.
- [x] Isi interogasi inspektur: 4 pertanyaan × 3 opsi (benar/aman/fatal) + teks penangkapan.
- [ ] Teks 4 ending + ringkasan per hari; serahkan copy final ke C untuk presentasi.
- [ ] Validasi konten: tidak ada soft-lock, semua referensi meter valid, konsisten
  **Rp 310.000.000** (angka desain Rp 10 Miliar tetap keputusan terbuka).
- [ ] **Content freeze Jumat** — setelah itu hanya perbaikan typo/blocker.

### Stream C — Presentation

- [ ] UI Hari 2–5: header hari, arsip per hari, data hotspot/PM2.5 per hari, subtitle.
- [ ] `WindowAtmosphere`: langit, kabut, dan getaran kaca mengikuti `FireCondition` + hari.
- [ ] Audio runtime: `AudioManager`, musik dark ambient + Sape', ambience asap, SFX
  stempel/telepon/pintu; pakai aset Kenney yang sudah ada.
- [ ] Urutan OTT penuh: blitz kamera, dobrakan pintu, konferensi pers; pakai ulang untuk
  `PlayerArrested`.
- [x] Kotak dialog investigasi + penempatan inspektur 3D di scene + portrait.
- [ ] Peringatan ambang 70% di HUD.
- [ ] Presentasi 4 ending (overlay/scene sederhana) memakai teks final dari B.
- [ ] Polish: animasi stempel, feedback klik/kursor, fade perpindahan hari.
- [ ] Rakit scene/prefab semua hari; jaga hanya C yang mengedit scene.

**Checkpoint W2 (Jumat):** build `w2` — Hari 1–5 playable dari awal sampai ending,
save/load jalan, 4 ending bisa dipicu lewat `DemoControls`, investigasi berfungsi,
audio/atmosfer aktif, tanpa placeholder besar.

**Status checkpoint W2: belum dijalankan.** Hari 1 sudah kaya fitur dan investigasi sudah
tampil, tetapi Hari 2–5, save/load, ending, audio, dan `DemoControls` masih kosong.

## Minggu 3 — QA, Balancing, Build Rilis

**Tujuan:** build Windows x64 stabil, seimbang, dan siap dipamerkan.

**Status: belum dimulai.** Semua item Minggu 2 harus masuk sebelum QA penuh dimulai.

### Semua stream

- [ ] Bug bash: triage seluruh issue, perbaiki blocker/critical lebih dulu.
- [ ] Playtest minimal 3 orang di luar tim; catat titik kebingungan.
- [ ] Uji tiga jalur: integritas penuh, korupsi sedang, korupsi maksimal.
- [ ] Uji `InstantBusted` sebelum 17:00 dan `PlayerArrested` setelah investigasi.
- [ ] Uji save/load di setiap pergantian hari dan saat keluar tengah shift.
- [ ] Profiling CPU/GPU/memori; optimasi particle asap dan UI.
- [ ] Build Windows x64 dan uji di mesin tanpa Unity.
- [ ] Layar kredit, disclaimer fiksi, atribusi aset.
- [ ] Merge `develop` → `main`, tag `v0.1.0`, siapkan halaman itch.io/Steam.
- [ ] Perbarui `README.md`, `ARCHITECTURE.md`, `TODO.md`, dan dokumen ini.

### Stream A

- [ ] Test coverage final (EditMode + PlayMode satu hari penuh).
- [ ] Build settings & scene list; pastikan save path aman.

### Stream B

- [ ] Final pass teks & lokalisasi ID; cek typo dan konsistensi angka rupiah.
- [ ] Pastikan semua konten 5 hari dapat diselesaikan tanpa soft-lock.

### Stream C

- [ ] Polish visual/audio final; subtitle, skala UI, pengingat kontrol.
- [ ] Screenshot/trailer dari build final; cek performa 1920×1080.

**Checkpoint W3 (Jumat):** build `w3`/`v0.1.0` — siap demo.

## Prioritas Minggu 2 (urutan eksekusi)

1. **Senin–Selasa — kerangka kampanye:** `DayConfig` Hari 2–5 + perpindahan hari (A),
   dokumen/telepon/rapat minimum per hari (B), UI dan atmosfer per hari (C).
   Ini blocker terbesar; tanpa ini save dan ending tidak bisa diuji.
2. **Rabu — progres & akhir:** `SaveSystem` dan `EndingResolver` (A), teks 4 ending (B),
   presentasi ending (C). Target: dua hari pertama bisa dimainkan berurutan.
3. **Kamis — investigasi & presentasi:** `InvestigationSystem` + konten interogasi
   (A + B), overlay inspektur, urutan OTT penuh, audio, `WindowAtmosphere` (C).
4. **Jumat — integrasi & build `w2`:** `DemoControls` (A), content freeze (B),
   wiring scene/prefab (C), bugfix bersama, lalu jalankan dry run.
5. **Jika waktu habis:** potong variasi dialog dan polish animasi; jangan potong
   save/load, ending, atau investigasi karena itu inti demo.

## Dependensi Antar-Stream

```
A: GameClock, MeterSystem, Objectives, Meetings ──► B: konten butuh event & jadwal
A: BudgetManager, FireCondition ─────────────────► C: tab Alokasi/Hotspot & HUD
B: DocumentDefinition/Call/Meeting ─────────────► C: viewer butuh struktur data
C: prefab & scene ──────────────────────────────► A/B: integrasi butuh anchor interaksi
A: EndingResolver, SaveSystem ──────────────────► C: adegan ending & menu
```

Aturan: jika stream lain belum siap, gunakan **interface/event + data dummy** dulu;
jangan menunggu. Ganti dummy dengan implementasi nyata saat checkpoint.

## Risiko & Mitigasi

| Risiko | Dampak | Mitigasi |
| --- | --- | --- |
| Scene sering konflik | Merge lambat | Hanya C edit scene; A/B lewat prefab |
| Minggu 2 terlalu padat | Tidak ada buffer sebelum rilis | Garis keras Sen–Rab, content freeze Jumat, daftar potong disiapkan |
| Konten 5 hari terlalu banyak | Minggu 2 molor | Minimum 3 dokumen + 2 telepon/hari; Hari 1 jadi acuan |
| Hari 2–5 belum ada | Kampanye tidak bisa dimainkan | Kerjakan `DayConfig` + konten sebagai prioritas pertama |
| Dua angka anggaran (Rp 310 juta vs Rp 10 Miliar) | Konten dan UI tidak konsisten | Putuskan sebelum menulis konten Hari 2; lihat `AUDIT_ISTILAH.md` |
| Balancing meter tidak terasa | Ending tidak memuaskan | Playtest tiap Jumat + `MeterConfig` mudah di-tune |
| Save/load bug | QA terhambat | Test `SaveSystem` begitu dibuat, bukan di Minggu 3 |
| Tanpa `DemoControls` | QA OTT dan lompat waktu lambat | Tambahkan F6–F9 di Minggu 2, sebelum build `w2` |

## Definisi Selesai

**Minggu 2 — build `w2`:**

- [ ] Hari 1–5 bisa dimainkan berurutan tanpa soft-lock.
- [ ] Save/load bertahan melewati satu pergantian hari dan keluar tengah shift.
- [ ] Empat ending bisa dipicu lewat `DemoControls` dan tampil tanpa placeholder besar.
- [x] Investigasi memicu `PlayerArrested` pada jalur yang benar.
- [ ] Audio dan `WindowAtmosphere` aktif di build.
- [ ] Kompilasi bersih dan test baru (`EndingResolver`, `SaveSystem`, `InvestigationSystem`) lulus.

**Minggu 3 — build `w3`/`v0.1.0`:**

- [ ] Build Windows x64 diuji di mesin tanpa Unity.
- [ ] Tiga jalur meter dan dua jalur game over lolos QA.
- [ ] Playtest eksternal minimal 3 orang selesai.
- [ ] PR sudah di-merge ke `develop` lalu `main`, tag dibuat, dan dokumen status diperbarui
  (`TODO.md`, `TODO_3_STREAMS.md`, `README.md`, `ARCHITECTURE.md`).
