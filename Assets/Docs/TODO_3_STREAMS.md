# TODO — Rencana 3 Stream (4 Minggu)

Pembagian kerja untuk **3 orang**, masing-masing memegang satu stream vertikal agar
tidak saling menunggu. Target: **vertical slice playable di akhir Minggu 1**, konten
lengkap akhir Minggu 3, dan build stabil akhir Minggu 4.

Acuan desain: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md).
Arsitektur: [`ARCHITECTURE.md`](ARCHITECTURE.md).

## Peran & Kepemilikan

| Stream | Peran | Fokus | Folder yang dimiliki |
| --- | --- | --- | --- |
| **A — Systems** | Programmer (logika) | Waktu, anggaran, meter, ending, save, test | `Scripts/Core`, `Scripts/Budgeting`, `Scripts/Meters`, `Scripts/Endings`, `Data/Config`, `Data/Days`, `Scripts/Editor` |
| **B — Interaction & Content** | Programmer + penulis konten | Dokumen, telepon, interaksi meja, isi 5 hari | `Scripts/Documents`, `Scripts/Phone`, `Data/Documents`, `Data/Calls`, `Data/Vendors`, `Prefabs/Office` (logic) |
| **C — Presentation** | Programmer/artist | Scene, UI diegetik, audio, atmosfer, ending | `Scripts/UI`, `Scripts/Audio`, `Scripts/Environment`, `Art`, `UI`, `Audio`, `Prefabs/UI`, `Scenes`, `Settings` |

Aturan kepemilikan:

- **Hanya pemilik folder yang mengedit foldernya.** Butuh perubahan di folder stream lain?
  Ajukan lewat PR kecil atau minta pemiliknya.
- **Scene hanya disentuh Stream C.** A dan B bekerja lewat prefab; C yang merakit scene.
- File bersama (`Packages/manifest.json`, `ProjectSettings/`) hanya diubah setelah diskusi.

## Ritme Mingguan

- **Senin:** sinkron 30 menit — target minggu, dependensi, pembagian PR.
- **Rabu:** integration check — merge PR yang siap ke `develop`, mainkan build.
- **Jumat:** demo + retrospektif; tag build `w1`, `w2`, dst.
- Setiap stream bekerja di branch sendiri: `feat/a-*`, `feat/b-*`, `feat/c-*`.
- PR ke `develop`; `develop` → `main` hanya di akhir minggu 4. Selama `develop` belum ada, PR masuk ke `main`.

## Minggu 1 — Fondasi & Vertical Slice

**Tujuan:** satu shift bisa dimainkan end-to-end dengan 1 dokumen + 1 telepon.

### Stream A — Systems
- [x] Assembly Definition: `FiveDaysOfHaze.Core`, `.Gameplay`, `.UI`, `.Audio`, `.Editor`.
- [x] `GameClock` (09:00–17:00, skala waktu, event `HourChanged`/`DayEnded`).
- [x] `GameState` + `EventBus` (event bertipe).
- [x] `MeterSystem` (Corruption & Suspicion, clamp 0–100, event `MeterChanged`).
- [x] `MeterConfig` (SO) + nilai awal untuk balancing.
- [x] EditMode test: clamp meter & event.
- [x] Setup Input System map `Desk` (Point/Click/Interact).

### Stream B — Interaction & Content
- [x] `DocumentDefinition` (SO) + `DocumentSystem` (antrean, buka, stempel).
- [x] `PhoneCallDefinition` (SO) + `PhoneSystem` (jadwal dering, dialog, pilihan).
- [x] `DeskInteractable` (raycast 3D: Monitor, Berkas, Telepon) + highlight hover.
- [x] Konten contoh: 1 kuitansi fiktif, 1 memo darurat, 1 panggilan damkar, 1 tawaran suap.
- [x] Dampak dokumen/telepon → `MeterSystem` (lewat event, bukan referensi langsung).

### Stream C — Presentation
- [x] Blockout scene `Office` (meja, monitor CRT, tumpukan berkas, telepon kabel, jendela).
- [x] URP lighting + Global Volume (kontras interior dingin vs luar hangat/asap).
- [x] HUD: jam, hari, `Corruption Meter`, `Suspicion Meter`.
- [x] Shell UI monitor 4 tab (Alokasi, Hotspot, Realisasi, Pengajuan) + navigasi tab (klik/F1–F4). Konten tab non-Alokasi masih placeholder (W2).
- [x] `DocumentView` dan `PhoneView` (overlay dasar, tombol Setuju/Tolak & opsi dialog).

**Checkpoint W1 (Jumat):** build `w1` — jam berjalan, stempel 1 dokumen mengubah meter,
1 telepon bisa dijawab, HUD ikut berubah.

**Status W1 — selesai (15 Nov 2026):**
- Scene `Office` ter-wire end-to-end: `GameRoot` → `OfficeSession` → `DocumentSystem`/`PhoneSystem`, HUD dinamis, `DocumentView`, `PhoneView`, `MonitorShell`, dan Global Volume (`OfficeVolumeProfile`).
- Verifikasi headless: kompilasi bersih, EditMode **44/44**, PlayMode **3/3** (stempel menaikkan Corruption, tolak memo menaikkan Suspicion, telepon Budi bisa dijawab dan pilihan suap menaikkan Corruption).
- Catatan: build `.exe` `w1` dan playtest shift penuh manual belum dilakukan; isi tab Hotspot/Realisasi/Pengajuan masih placeholder.
- Utang teknis W1: interaksi meja di scene masih memakai raycast `FirstPersonController` (membuka overlay berdasarkan nama), `DeskInteractable`/`DeskController` belum dipasang; efek meter dipanggil langsung oleh `DocumentSystem`/`PhoneSystem` (event meter tetap dipublikasikan).

## Minggu 2 — Sistem Penuh & Konten 5 Hari

**Tujuan:** kelima hari bisa dimainkan; empat ending bisa dipicu lewat debug.

### Stream A — Systems
- [ ] `BudgetManager`: anggaran Rp 10 Miliar, 4 pos, validasi total, event `BudgetChanged`.
- [ ] Integrasi Budget ↔ Meter (ketimpangan alokasi menaikkan Suspicion).
- [ ] `EndingResolver`: Happy (0% + `ApiTertangani`), Bad Negeri dalam Kabut (0% + tidak tertangani), Bad (1–70%), Wealthy (71–100%).
- [ ] `InstantBusted` saat Suspicion 100% (event + hook presentasi).
- [ ] `DayConfig` (SO) hari 1–5 + loader.
- [ ] `SaveSystem` (JSON per hari, auto-save saat `DayEnded`).
- [ ] EditMode test: Budget, EndingResolver, InstantBusted.

### Stream B — Interaction & Content
- [ ] Konten dokumen 5 hari (target 3–5 dokumen/hari, variasi memo/kuitansi/segel).
- [ ] Konten telepon 5 hari (lapangan, korporasi, jurnalis, audit internal).
- [ ] `DayConfig` dipakai untuk menjadwalkan dokumen & telepon.
- [ ] Konsekuensi khusus: pelepasan segel, pengabaian panggilan, koper terbuka.
- [ ] Validasi dampak tiap konten (tidak ada dokumen tanpa efek meter/cerita).

### Stream C — Presentation
- [ ] Tab **Alokasi**: pie chart + slider per pos, terhubung `BudgetManager`.
- [ ] Tab **Hotspot**: peta satelit, titik api, indikator PM2.5 per kabupaten.
- [ ] Tab **Realisasi**: serapan harian + efektivitas pemadaman.
- [ ] Tab **Pengajuan Darurat**: antrean proposal + disposisi.
- [ ] `DocumentView` lengkap (isi, nilai, stempel fisik) dan `PhoneView` (foto, dialog).
- [ ] Pop-up peringatan dini (ketimpangan anggaran / kebocoran audit).

**Checkpoint W2 (Jumat):** build `w2` — 5 hari playable, save/load jalan, empat ending
bisa dipicu lewat cheat/debug menu.

## Minggu 3 — Diegetic Feedback, Audio & Polish

**Tujuan:** content-complete dan feature-complete; yang tersisa hanya QA.

### Stream A — Systems
- [ ] Balancing pass pertama berbasis playtest (MeterConfig, DayConfig).
- [ ] Audit/leak system: pemicu Suspicion dari kombinasi keputusan.
- [ ] `InvestigationSystem`: jadwalkan inspektur polisi saat Suspicion ≥ 70% di 17:00 hari 1–4, datang 09:00 besoknya, pause clock, evaluasi jawaban, dan `PlayerArrested`.
- [ ] `InvestigationDefinition` (SO) + 10 EditMode test sesuai `PLAN_INSPECTOR_EVENT.md`.
- [ ] Save/load per hari + reset sesi; edge case (quit di tengah shift).
- [ ] Debug menu (set hari, set meter, trigger ending) untuk QA.
- [ ] Perbaikan bug hasil checkpoint W2.

### Stream B — Interaction & Content
- [ ] Polish teks naratif (memo, dialog, konsekuensi) + konsistensi istilah.
- [ ] Isi dialog inspektur polisi: 4 pertanyaan × 3 opsi, jawaban benar menurunkan Suspicion, jawaban fatal menangkap pemain.
- [ ] Edge case interaksi: abaikan telepon, tolak semua, stempel cepat beruntun.
- [ ] Aturan validasi konten di Editor (cek ID unik, referensi meter tidak kosong).
- [ ] QA konten: tidak ada dokumen/dialog yang memblokir progres.

### Stream C — Presentation
- [ ] `WindowAtmosphere`: langit, kabut, getaran kaca mengikuti tingkat kebakaran.
- [ ] Animasi stempel, kursor/tangan, feedback klik.
- [ ] Audio: musik dark ambient + Sape', SFX stempel/telepon/jam, ambience asap.
- [ ] Scene/adegan ending: Happy, Bad (Tanggung & Rugi), Bad (Negeri dalam Kabut), Wealthy but Paranoid.
- [ ] Urutan OTT game over instan (blitz kamera, dobrakan pintu, konferensi pers).
- [ ] Overlay interogasi inspektur polisi (nama, pertanyaan, tombol opsi) + indikator peringatan 70% di HUD.
- [ ] Penempatan inspektur di scene dan pemakaian ulang urutan OTT saat `PlayerArrested`.

**Checkpoint W3 (Jumat):** build `w3` — content-complete; tidak ada placeholder besar.

## Minggu 4 — QA, Balancing, Build Rilis

**Tujuan:** build Windows x64 stabil, seimbang, siap dipamerkan.

### Semua stream
- [ ] Bug bash bersama: triage semua issue, perbaiki blocker/critical.
- [ ] Playtest minimal 3 orang di luar tim; catat titik kebingungan.
- [ ] Uji tiga jalur: integritas penuh, korupsi sedang, korupsi maksimal.
- [ ] Uji InstantBusted sebelum Jumat pukul 17:00.
- [ ] Profiling: CPU/GPU/memori; optimasi particle smoke & UI.
- [ ] Build Windows x64, uji di mesin tanpa Unity.
- [ ] Layar kredit, disclaimer fiksi, atribusi aset.
- [ ] Merge `develop` → `main`, tag `v0.1.0`, siapkan halaman itch.io/Steam.

### Stream A
- [ ] Test coverage final (EditMode + PlayMode alur 1 hari).
- [ ] Build settings & scene list; pastikan save path aman.

### Stream B
- [ ] Final pass teks & lokalisasi ID; cek typo dan konsistensi angka rupiah.
- [ ] Pastikan semua konten 5 hari dapat diselesaikan tanpa soft-lock.

### Stream C
- [ ] Polish visual/audio final; subtitle, skala UI, pengingat kontrol.
- [ ] Screenshot/trailer dari build final; cek performa di 1920×1080.

## Dependensi Antar-Stream

```
A: GameClock, MeterSystem ──► B: dokumen/telepon butuh event & meter
A: BudgetManager ───────────► C: tab Alokasi & Hotspot butuh data anggaran
B: DocumentDefinition/Call ─► C: viewer UI butuh struktur data
C: prefab & scene ──────────► A/B: integrasi butuh anchor interaksi
```

Aturan: jika stream lain belum siap, gunakan **interface/event + data dummy** dulu;
jangan menunggu. Ganti dummy dengan implementasi nyata saat checkpoint.

## Risiko & Mitigasi

| Risiko | Dampak | Mitigasi |
| --- | --- | --- |
| Scene sering konflik | Merge lambat | Hanya C edit scene; A/B lewat prefab |
| Konten 5 hari terlalu banyak | Minggu 3 molor | Target minimum 3 dokumen + 2 telepon/hari, tambah jika waktu ada |
| Balancing meter tidak terasa | Ending tidak memuaskan | Playtest tiap Jumat + `MeterConfig` mudah di-tune |
| Aset 3D/audio terlambat | Visual placeholder | Blockout dulu; pakai aset low-poly/AI generation di Minggu 3 |
| Save/load bug | QA terhambat | Test SaveSystem di Minggu 2, bukan Minggu 4 |

## Definisi Selesai (per stream, per minggu)

- [ ] Kompilasi tanpa error, Console bersih.
- [ ] Fitur bisa didemokan di build `wN`.
- [ ] Test relevan lulus (bila ada).
- [ ] PR sudah di-merge ke `develop` dan `TODO.md` diperbarui.
