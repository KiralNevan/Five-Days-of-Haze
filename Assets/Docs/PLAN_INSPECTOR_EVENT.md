# PLAN — Event Inspektur Kepolisian (Suspicion ≥ 70%)

Status: **direncanakan**, belum diimplementasikan.
Acuan: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md) (Suspicion &
Instant Busted) dan [`STORY_5_DAYS.md`](STORY_5_DAYS.md) (Hari 4–5).

## Tujuan

Menambah risiko di pertengahan kampanye: jika pemain membiarkan **Suspicion Meter** mencapai
**70%** pada hari 1–4, keesokan paginya seorang **inspektur kepolisian** datang ke Ruang 304
dan menginterogasi Arya. Pemain memilih satu dari beberapa opsi jawaban per pertanyaan:

- Jawaban benar menurunkan Suspicion.
- Jawaban salah dapat menaikkan Suspicion atau **langsung menangkap pemain** (game over).

Event ini bukan pengganti **Instant Busted 100%**. Keduanya bisa terjadi; 100% tetap memicu
OTT seketika kapan pun.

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
4. Jika pemain ditangkap:
   - Publikasikan `PlayerArrested`, clock tetap pause, dan presentasi memainkan urutan OTT.
5. Jika `Suspicion` menyentuh 100% saat interogasi:
   - `MeterMaxed` tetap berlaku (`IsBusted = true`); interogasi dibatalkan dan tidak
     melanjutkan pertanyaan.

> Catatan: hari 5 pagi bisa menerima inspektur yang dijadwalkan dari hari 4. Evaluasi 17:00
> hari 5 tetap menjadi evaluasi ending; tidak ada penjadwalan baru setelahnya.

## Alur Interogasi

1. `InspectorArrived` — UI menampilkan nama inspektur dan teks pembuka.
2. Pertanyaan ditampilkan berurutan (3–4 pertanyaan, masing-masing 3 opsi jawaban).
3. Pemain memilih jawaban → sistem menerapkan efek → menampilkan reaksi singkat → lanjut ke
   pertanyaan berikutnya.
4. Pertanyaan terakhir selesai → `InvestigationFinished`.
5. Tidak ada pilihan untuk keluar/menutup dialog sebelum interogasi selesai, kecuali
   penangkapan.

### Efek Jawaban

Setiap opsi jawaban menyimpan dua nilai:

- `suspicionDelta` — negatif untuk jawaban benar, positif untuk jawaban salah yang tidak fatal.
- `arrestsPlayer` — `true` berarti pemain langsung ditangkap.

Jawaban benar tidak harus selalu "jujur"; penulis konten yang menentukan efeknya. Contoh:

| Pertanyaan | Opsi | Efek |
| --- | --- | --- |
| "Mengapa alokasi damkar dipotong?" | "Saya justru menambah alokasi." | Suspicion −4 (benar) |
| | "Ada efisiensi sesuai instruksi pimpinan." | Suspicion +6 |
| | "Itu bukan wewenang saya." | Ditangkap |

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
| `PlayerArrested` | `reason` | Jawaban fatal atau 100%. |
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
8. Jawaban fatal menerbitkan `PlayerArrested` dan menghentikan pertanyaan.
9. Pertanyaan terakhir menerbitkan `InvestigationFinished` dan clock resume.
10. Jika Suspicion masih ≥ ambang pada 17:00, jadwal berikutnya dibuat.

## Pembagian Stream

| Stream | Pekerjaan |
| --- | --- |
| **A — Systems** | `InvestigationDefinition`, `InvestigationSystem`, event, asmdef, integrasi `GameSession`/`GameRoot`, 10 EditMode test. |
| **B — Interaction & Content** | Isi `PoliceInspector.asset` (4 pertanyaan × 3 opsi), teks reaksi, konsistensi dengan dialog Hari 4–5. |
| **C — Presentation** | Overlay interogasi (nama, pertanyaan, tombol opsi), indikator 70% di HUD, penempatan inspektur di scene, pemakaian ulang urutan OTT untuk `PlayerArrested`. |

## Checklist Implementasi

- [ ] `FiveDaysOfHaze.Investigation.asmdef` + referensi ke `Core` dan `Meters`.
- [ ] `InvestigationDefinition` (SO) + struktur pertanyaan/jawaban.
- [ ] `InvestigationEvents` (6 event di atas).
- [ ] `InvestigationSystem` dengan penjadwalan, pause/resume, dan evaluasi jawaban.
- [ ] Integrasi `GameSession` dan `GameRoot`.
- [ ] Aset `PoliceInspector.asset` berisi 4 pertanyaan.
- [ ] 10 EditMode test lulus.
- [ ] Overlay UI interogasi + urutan penangkapan (Stream C).
- [ ] Update `STORY_5_DAYS.md` dengan teks final event.
- [ ] Update `ARCHITECTURE.md` (domain Investigation) setelah implementasi.

## Di Luar Cakupan (v1)

- Opsi jawaban bersyarat berdasarkan flag cerita (mis. `BuktiRekaman`).
- Animasi/rig inspektur dan voice-over.
- Negosiasi/hakim/pengacara; satu interogasi = satu kesempatan.
- Save/load jadwal inspektur di tengah hari (mengikuti `SaveSystem` yang belum ada).
