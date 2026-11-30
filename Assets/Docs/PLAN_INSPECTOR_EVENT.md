# PLAN - Event Inspektur Kepolisian (Suspicion ≥ 70%)

> **Catatan build (30 Nov 2026):** implementasi saat ini **tidak** mempause `GameClock`
> selama interogasi; jam kantor tetap berjalan. Referensi pause/resume di bawah adalah
> rencana awal dan tidak lagi menjadi perilaku build.

Status: **diimplementasikan untuk demo**. Sistem inti `InvestigationSystem`, konten
`PoliceInspector.asset`, presentasi 3D, kotak dialog JRPG, dan pemicu demo sudah ada + test.
Untuk kampanye, matikan `immediateTrigger` agar inspektur kembali dijadwalkan besok pagi.
Acuan: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md) (Suspicion &
Instant Busted) dan [`STORY_5_DAYS.md`](STORY_5_DAYS.md) (Hari 4–5).

## Tujuan

Menambah risiko di pertengahan kampanye: jika pemain membiarkan **Suspicion Meter** mencapai
**70%** pada hari 1–4, keesokan paginya seorang **inspektur kepolisian** datang ke Ruang 304
dan menginterogasi Arya. Pemain memilih satu dari beberapa opsi jawaban per pertanyaan:

- Jawaban benar menurunkan Suspicion.
- Jawaban salah menaikkan Suspicion. Opsi fatal menaikkan meter ke 100% sebelum pemain
  ditangkap.

Penangkapan selalu terjadi saat Suspicion mencapai **100%**; opsi fatal dapat menyebabkan
meter mencapai ambang itu seketika.

## Aturan Pemicu

Nilai awal, semuanya dapat diubah lewat ScriptableObject:

| Parameter | Nilai awal | Arti |
| --- | --- | --- |
| `suspicionThreshold` | `70` | Ambang minimum Suspicion. |
| `firstTriggerDay` | `1` | Hari pertama yang boleh menjadwalkan inspektur. |
| `lastTriggerDay` | `4` | Hari terakhir yang boleh menjadwalkan; hari 5 hanya menerima jadwal dari hari 4. |
| `arrivalHour` | `9` | Jam kedatangan inspektur (09:00). |

Alur evaluasi:

1. Saat `DayEnded` (17:00) pada hari `D` dengan `firstTriggerDay ≤ D ≤ lastTriggerDay`:
   - Jika `Meters.IsBusted` → tidak menjadwalkan apa pun.
   - Jika `Suspicion ≥ suspicionThreshold` → jadwalkan inspektur untuk hari `D + 1`.
   - Jika sudah ada satu jadwal aktif → jangan membuat jadwal duplikat.
2. Saat `DayStarted(D + 1)`:
   - Jika hari cocok dengan jadwal → publikasikan `InspectorArrived`, **pause `GameClock`**,
     lalu mulai interogasi.
3. Setelah interogasi selesai tanpa penangkapan:
   - `Clock.Resume()`.
   - Jika pada 17:00 hari itu `Suspicion` masih ≥ ambang dan hari masih 1–4, jadwalkan lagi
     untuk besok.
4. Jika jawaban fatal dipilih, set `Suspicion` ke 100%; `MeterMaxed` lalu:
   - Publikasikan `PlayerArrested`, clock tetap pause, dan presentasi memainkan urutan OTT.
5. Jika `Suspicion` menyentuh 100% saat interogasi:
   - `MeterMaxed` tetap berlaku (`IsBusted = true`); interogasi dibatalkan dan tidak
     melanjutkan pertanyaan.

> Catatan: hari 5 pagi bisa menerima inspektur yang dijadwalkan dari hari 4. Evaluasi 17:00
> hari 5 tetap menjadi evaluasi ending; tidak ada penjadwalan baru setelahnya.

## Alur Interogasi

1. `InspectorArrived` — UI menampilkan nama inspektur dan **dialog pembuka** (narasi
   perkenalan + basa-basi), pemain menekan **LANJUT** per baris.
2. Setelah pembuka selesai, pertanyaan ditampilkan berurutan (4 pertanyaan, masing-masing
   3 opsi jawaban).
3. Pemain memilih jawaban → sistem menerapkan efek **secara senyap** → **langsung** ke
   pertanyaan berikutnya. Tidak ada layar reaksi dan tidak ada teks "Kecurigaan ±N".
4. Pertanyaan terakhir selesai → `InvestigationFinished` → **dialog penutup** (catatan
   inspektur + salam) → pemain menekan **LANJUT** → panel hasil.
5. Jawaban fatal memaksimalkan Suspicion; `MeterMaxed` → `PlayerArrested` → panel
   penangkapan tampil **langsung**, tanpa dialog penutup.
6. Tidak ada pilihan untuk keluar/menutup dialog sebelum interogasi selesai, kecuali
   penangkapan.

### Efek Jawaban

Setiap opsi jawaban menyimpan dua nilai:

- `suspicionDelta` — negatif untuk jawaban benar, positif untuk jawaban salah yang tidak fatal.
- `arrestsPlayer` — `true` berarti Suspicion dinaikkan ke 100% sebelum penangkapan.

Jawaban benar tidak harus selalu "jujur"; penulis konten yang menentukan efeknya. Contoh:

| Pertanyaan | Opsi | Efek |
| --- | --- | --- |
| "Mengapa alokasi damkar dipotong?" | "Saya justru menambah alokasi." | Suspicion −4 (benar) |
| | "Ada efisiensi sesuai instruksi pimpinan." | Suspicion +6 |
| | "Itu bukan wewenang saya." | Suspicion menjadi 100%, lalu OTT |

## Presentasi 3D (diimplementasikan)

Presentasi inspektur berada **di dalam ruangan**, bukan overlay penuh:

- Inspektur memakai **model detektif dari aset pengguna**
  (`D:\Assets_Game\character-type-detective`), bukan primitif. Aset berisi mesh, tekstur,
  dan animasi Talking. Prefab: `DetectiveModel.prefab`; controller:
  `DetectiveTalking.controller`.
- Model diskalakan ke ~1.85 m, diberi layer 31, dan memakai `DetectiveModel.prefab` yang
  di-wire lewat field `inspectorModelPrefab` di `OfficeSession`.
- Lisensi aset detektif belum disertakan di folder sumber; konfirmasi sebelum distribusi.
  Model “Man in Suit” (Quaternius, CC0) tetap tersedia sebagai fallback.
- Saat `InspectorArrived`, kamera menoleh ke kepala inspektur (`Inspector_Focus`, y≈1.62),
  lalu **kotak dialog JRPG** muncul di bagian bawah layar. Pemain tetap melihat ruangan.
- Kotak dialog berisi portrait 3D (RenderTexture kamera khusus), nameplate, role, progres,
  narasi (pembuka/penutup) + **LANJUT**, pertanyaan dengan tiga pilihan jawaban, serta panel
  hasil + **TUTUP**. Tidak ada layar reaksi per jawaban.
- Skin dialog memakai kit noir **Night Desk** dari `Assets/_Project/UI/ThirdParty/NightDesk/`:
  panel ink opak, nameplate merah lipat, dan tombol kertas krem (9-slice). Sprite di-referensikan
  lewat field `noir*` di `OverlaySkin`; panel sepenuhnya opak (bukan transparan) dan baris footer
  lama dihapus. Tipografi: Crimson Text (badan) dan Courier Prime (role/progres), SIL OFL —
  kredit di `CREDITS.md`.
- Portrait memakai kamera `InspectorPortraitCamera` dengan culling mask layer 31 dan lampu
  portrait terpisah; tekstur diekspos lewat `InspectorPresenter.PortraitTexture`.
- Jam kantor berhenti selama interogasi. Setelah pertanyaan terakhir, panel hasil tetap
  terbuka dan jam tetap berhenti sampai pemain menekan **TUTUP**.
- Jawaban fatal menaikkan Suspicion ke 100% dan menampilkan panel penangkapan; setelah
  **TUTUP**, OTT `Operasi Tangkap Tangan` tampil dan jam berhenti.
- Posisi inspektur memakai `Inspector_StandPoint` di `(1.5, 0, 0.2)` agar kepala, panel, dan
  portrait terbaca tanpa menutup seluruh layar.

### Dialog Yarn (diimplementasikan)

Seluruh alur interogasi (pembuka, pertanyaan, penutup) dipresentasikan lewat **Yarn Spinner
3.3.2**, bukan hardcode di `InspectorView`:

- Konten: `Assets/_Project/Data/Dialogue/PoliceInspector.yarn` berisi node `Intro`, satu node
  `Question_<id>` per pertanyaan (`Question_q_damkar`, `Question_q_kuitansi`, `Question_q_koper`,
  `Question_q_segel`), dan `Closing`.
- Proyek: `Assets/_Project/Data/Dialogue/PoliceInspector.yarnproject` (schema v5, `sourceFiles:
  ["**/*.yarn"]`), diimpor oleh `YarnProject` ScriptedImporter.
- Baris `#question` menandai baris pertanyaan; opsi dengan metadata `#answer:<answerId>`
  menghubungkan setiap opsi Yarn ke `InvestigationAnswer`. Efek (`suspicionDelta`,
  `arrestsPlayer`) tetap diputuskan `InvestigationSystem.Answer(answerId)` dan **tidak**
  menampilkan reaksi di UI.
- Baris biasa (Intro/Closing) dirender sebagai **narasi** lewat `InspectorView.BeginNarration`/
  `ShowNarrationLine` dan menunggu pemain menekan **LANJUT** (`InspectorYarnPresenter.TryContinue`).
- `InspectorYarnPresenter` (`DialoguePresenterBase`) mengubah `RunLineAsync`/`RunOptionsAsync`
  menjadi panggilan `InspectorView`, mem-buffer opsi `#question`, dan menunggu pilihan pemain.
- `OfficeSession` membuat `DialogueRunner` + presenter secara runtime dan menjalankan state
  machine: `Intro` → pertanyaan berurutan → `Closing` → panel hasil. Pilihan tombol diteruskan
  ke Yarn sebelum memanggil `Answer`.
- Jawaban fatal memaksimalkan Suspicion. `MeterMaxed` memanggil `Arrest()`, yang menerbitkan
  `PlayerArrested`; state machine langsung menampilkan panel penangkapan tanpa menjalankan `Closing`.
- Jika proyek/node Yarn tidak tersedia, `InspectorView.ShowQuestion` dipakai sebagai fallback.
- Bukti visual (skin noir): `Assets/Screenshots/verify_noir_intro.png` (pembuka),
  `verify_noir_q1.png` (opsi Yarn), `verify_noir_closing.png` (penutup),
  `verify_noir_result.png` (hasil 4/4), dan `verify_noir_arrest.png` (penangkapan langsung).

### Bukti Visual

| Pembuka | Pertanyaan (opsi Yarn) |
| --- | --- |
| <img src="../Screenshots/verify_noir_intro.png" width="520" alt="Dialog pembuka inspektur" /> | <img src="../Screenshots/verify_noir_q1.png" width="520" alt="Pertanyaan pertama dengan tiga opsi" /> |

| Penutup | Hasil |
| --- | --- |
| <img src="../Screenshots/verify_noir_closing.png" width="520" alt="Dialog penutup inspektur" /> | <img src="../Screenshots/verify_noir_result.png" width="520" alt="Panel hasil interogasi 4/4" /> |

| Penangkapan |
| --- |
| <img src="../Screenshots/verify_noir_arrest.png" width="520" alt="Panel hasil DITANGKAP" /> |

## Pemicu Demo (diimplementasikan)

Aturan kampanye tetap memakai jadwal **besok pagi** setelah `DayEnded`. Untuk demo, tersedia
opsi `ImmediateTrigger` pada `InvestigationDefinition`:

- Jika aktif, interogasi dimulai **langsung** saat Suspicion melewati ambang 70% dan jam
  sedang berjalan.
- Jika jam sedang dijeda oleh telepon/rapat, interogasi menunggu sampai jam berjalan lagi.
- Pemicu ini hanya sekali per hari dan tidak mengulang pada hari yang sama.
- `PoliceInspector.asset` saat ini memakai `immediateTrigger: 1` untuk demo. Untuk build
  kampanye, set ke `0` agar inspektur dijadwalkan normal.

## Arsitektur

Domain baru `Scripts/Investigation/` dengan assembly `FiveDaysOfHaze.Investigation`
(referensi: `Core`, `Meters`).

```
InvestigationDefinition (SO)
  ├─ konfigurasi pemicu (threshold, hari, jam, teks pembuka)
  └─ InvestigationQuestion[]
        └─ InvestigationAnswer[] (teks, suspicionDelta, arrestsPlayer, reactionText)

InvestigationSystem (plain C#)
  ├─ berlangganan DayEnded, DayStarted, MeterMaxed
  ├─ menyimpan satu jadwal inspektur
  ├─ mengatur pause/resume GameClock
  ├─ memproses jawaban berurutan
  └─ mempublikasikan event untuk UI/presentasi
```

`InvestigationSystem` tidak menyentuh UI atau scene. Semua presentasi berlangganan event.

### Event Bus

| Event | Payload penting | Kapan |
| --- | --- | --- |
| `InspectorScheduled` | `triggerDay`, `arrivalDay` | Setelah evaluasi 17:00. |
| `InspectorArrived` | `day`, `definitionId` | Pagi hari kedatangan. |
| `InspectorQuestionAsked` | `questionId`, `index`, `total` | Sebelum opsi ditampilkan. |
| `InspectorAnswerEvaluated` | `questionId`, `answerId`, `suspicionDelta`, `arrestsPlayer`, `newSuspicion` | Setelah pemain memilih. |
| `PlayerArrested` | `reason` | Suspicion mencapai 100%, termasuk setelah jawaban fatal. |
| `InvestigationFinished` | `day`, `questionsAnswered` | Semua pertanyaan selesai tanpa penangkapan. |

### Integrasi

- `GameRoot` mendapat field `[SerializeField] private InvestigationDefinition inspectorEvent`
  (opsional; jika kosong, event tidak aktif).
- `GameSession` membuat `InvestigationSystem` dengan `Bus`, `Meters`, `Clock`, dan definisi
  tersebut, lalu meresetnya di `StartNewGame`.
- `GameSession.EndSession` sudah memanggil `Bus.Clear()`, sehingga langganan sistem ikut
  lepas. `InvestigationSystem` tetap menyediakan `Dispose()` untuk pemakaian di luar sesi.

### Data & Konten

- Aset: `Assets/_Project/Data/Investigations/PoliceInspector.asset`.
- Definisi awal: 4 pertanyaan × 3 opsi.
- Tema pertanyaan mengikuti jejak pemain: pemotongan alokasi damkar, kuitansi fiktif,
  koper/suap Budi, dan pembatalan segel lahan.
- Teks final ditulis Stream B; angka dampak adalah placeholder dan di-tuning bersama
  `MeterConfig`.

## Pengujian (EditMode)

1. Menjadwalkan inspektur saat `Suspicion == 70` pada `DayEnded` hari 1–4.
2. Tidak menjadwalkan saat `Suspicion < 70`.
3. Tidak menjadwalkan pada hari 5.
4. Tidak menjadwalkan saat `IsBusted`.
5. Tidak membuat jadwal duplikat.
6. `InspectorArrived` terbit pada `DayStarted` hari kedatangan dan clock ter-pause.
7. Jawaban benar menurunkan Suspicion dan melanjutkan ke pertanyaan berikutnya.
8. Jawaban fatal menaikkan Suspicion ke 100%, lalu menerbitkan `PlayerArrested`.
9. Pertanyaan terakhir menerbitkan `InvestigationFinished` dan clock resume.
10. Jika Suspicion masih ≥ ambang pada 17:00, jadwal berikutnya dibuat.

## Pembagian Stream

| Stream | Pekerjaan |
| --- | --- |
| **A — Systems** | `InvestigationDefinition`, `InvestigationSystem`, event, asmdef, integrasi `GameSession`/`GameRoot`, 10 EditMode test. |
| **B — Interaction & Content** | Isi `PoliceInspector.asset` (4 pertanyaan × 3 opsi), teks reaksi, konsistensi dengan dialog Hari 4–5. |
| **C — Presentation** | Overlay interogasi (nama, pertanyaan, tombol opsi), indikator 70% di HUD, penempatan inspektur di scene, pemakaian ulang urutan OTT untuk `PlayerArrested`. |

## Checklist Implementasi

- [x] `FiveDaysOfHaze.Investigation.asmdef` + referensi ke `Core` dan `Meters`.
- [x] `InvestigationDefinition` (SO) + struktur pertanyaan/jawaban.
- [x] `InvestigationEvents` (6 event di atas).
- [x] `InvestigationSystem` dengan penjadwalan, pause/resume, dan evaluasi jawaban.
- [x] Integrasi `GameSession` dan `GameRoot`.
- [x] Aset `PoliceInspector.asset` berisi 4 pertanyaan.
- [x] EditMode test inti lulus (133/133 seluruh suite); PlayMode 4/4.
- [x] Inspektur 3D model detektif di scene + kamera menoleh saat datang.
- [x] Kotak dialog JRPG bawah + portrait + panel hasil + tombol TUTUP.
- [x] Pemicu demo `ImmediateTrigger` + test pemicu langsung.
- [x] Urutan penangkapan memakai ulang OTT.
- [x] Dialog interogasi memakai Yarn Spinner (`PoliceInspector.yarn` + `.yarnproject`).
- [x] `InspectorYarnPresenter` + `DialogueRunner` di-wire dari `OfficeSession`.
- [x] Alur `Intro` → 4 pertanyaan tanpa reaksi → `Closing` → hasil; penangkapan langsung.
- [x] Test konten Yarn: proyek terkompilasi, node `Intro`/`Closing`, 4 node pertanyaan,
  `#question`, dan semua metadata `#answer:`.
- [x] Verifikasi Play mode: alur normal (4/4) dan jalur penangkapan (`DITANGKAP`).
- [ ] Update `STORY_5_DAYS.md` dengan teks final event.
- [x] Update `ARCHITECTURE.md` (domain Investigation).

## Di Luar Cakupan (v1)

- Opsi jawaban bersyarat berdasarkan flag cerita (mis. `BuktiRekaman`).
- Animasi inspektur lanjutan (duduk, menunjuk, gesture) dan voice-over.
- Negosiasi/hakim/pengacara; satu interogasi = satu kesempatan.
- Save/load jadwal inspektur di tengah hari (mengikuti `SaveSystem` yang belum ada).
