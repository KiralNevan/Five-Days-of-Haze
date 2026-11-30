# ARCHITECTURE — Five Days of Haze

Dokumen ini menjelaskan arsitektur teknis yang **direncanakan**. Proyek sudah memiliki fondasi
W1 (clock, event bus, meter, game state); bagian "Status" menandai apa yang sudah ada.

## Status Saat Ini

| Komponen | Status |
| --- | --- |
| Unity `6000.3.28f1`, URP `17.3.0`, Input System `1.20.0` | Ada |
| Scene `Assets/_Project/Scenes/Office.unity` | Ada; wiring kampanye lima hari |
| Aset URP (`Assets/Settings/`) | Ada (PC & Mobile renderer) |
| GDD | Ada (`Assets/Docs/`) |
| Script gameplay | Ada (`Core`, `Meters`, `Gameplay`, `Investigation`, `Environment`) |
| Assembly Definition | Ada (`Core`, `Meters`, `Gameplay`, `UI`, `Audio`, `Environment`, `Editor`, `Tests`) |
| ScriptableObject data | Ada (`GameConfig`, `MeterConfig`, `DayConfig` 1–5, hotspot, investigasi, audio, ending) |
| Scene kantor | Ada; scene menu dan scene ending terpisah belum dibuat |

## Prinsip Arsitektur

1. **Single-room, event-driven.** Hampir semua gameplay terjadi di satu ruangan. Sistem
   berkomunikasi lewat event, bukan saling referensi langsung, agar mudah dites dan
   ditambah konten.
2. **Data-driven content.** Dokumen, dialog telepon, konfigurasi hari, dan bobot meter
   adalah aset `ScriptableObject`. Menambah konten tidak boleh menuntut perubahan kode.
3. **Satu sumber waktu.** `GameClock` memegang hari dan jam; sistem lain berlangganan.
4. **Deterministik untuk test.** Logika inti (meter, validasi dokumen, resolusi ending)
   harus bisa dijalankan tanpa scene 3D.
5. **Pemisahan presentasi vs logika.** `MonoBehaviour` menangani tampilan/input;
   kelas plain-C# menangani aturan permainan.

## Struktur Folder Target

```
Assets/_Project/
  Art/
    Models/ Materials/ Textures/ VFX/
  Audio/
    Music/ SFX/ Ambience/
  Data/
    Days/            DayConfig per hari
    Documents/       DocumentDefinition
    Calls/           PhoneCallDefinition
    Vendors/         VendorDefinition
    Config/          GameConfig, MeterConfig
  Prefabs/
    Office/          Monitor, Documents, Phone, Stamp
    UI/              MeterWidget, DocumentViewer, PhoneUI
  Scenes/
    Boot.unity
    MainMenu.unity
    Office.unity
    Ending_Happy.unity / Ending_Bad.unity / Ending_Wealthy.unity
  Scripts/
    Core/            GameClock, GameState, EventBus, SaveSystem
    Budgeting/       BudgetManager, BudgetCategory
    Documents/       DocumentSystem, DocumentDefinition, StampAction
    Phone/           PhoneSystem, PhoneCallDefinition, CallChoice
    Meters/          MeterSystem, MeterType, MeterConfig
    Endings/         EndingResolver, EndingDefinition
    UI/              HUDController, MeterView, DocumentView, PhoneView
    Audio/           AudioManager, AmbienceController
    Environment/     WindowAtmosphere, SmokeController
  Settings/
  UI/
```

## Sistem Inti

### Core

- **`GameClock`** — state `day` (1–5) dan `time` (09:00–17:00). Berjalan dengan
  skala waktu yang dapat dikonfigurasi. Menembakkan event `HourChanged`, `DayStarted`,
  `DayEnded`, `ShiftEnded`. Sumber tunggal untuk semua logika waktu.
- **`GameState`** — status sesi: hari aktif, uang pribadi, daftar dokumen diproses,
  flag cerita. Diserialisasi oleh `SaveSystem`.
- **`EventBus`** — event global bertipe (mis. `DocumentApproved`, `CallResolved`,
  `BudgetChanged`). Alternatif ringan: `ScriptableObject` event channel.
- **`SaveSystem`** — simpan/muat `GameState` ke JSON di `Application.persistentDataPath`.
  Checkpoint ditulis saat hari mulai dan saat `DayEnded`; keluar di tengah shift memuat
  ulang hari itu dari pukul 09:00, bukan dari menit terakhir.

### Budgeting

- **`BudgetManager`** — memegang anggaran total Rp 10 Miliar dan alokasi per pos:
  `Damkar Lapangan`, `Water Bombing`, `Bantuan Logistik/Masker`, `Lain-lain`.
  Menyediakan `Allocate(category, amount)` dengan validasi total ≤ anggaran.
  Event `BudgetChanged` dipakai meter dan UI.
- **`BudgetCategory`** — enum + metadata (nama, ikon, dampak dasar ke efektivitas pemadaman).

### Documents

- **`DocumentDefinition` (SO)** — tipe dokumen (memo, kuitansi, surat permohonan), nilai
  klaim, `markup`, `legitimacy`, dampak meter, tenggat.
- **`DocumentSystem`** — antrean dokumen per hari; membuka viewer; menerapkan
  `StampAction` (`Approve` / `Reject`). Hasil stempel memicu perubahan meter dan
  konsekuensi naratif.
- **`StampAction`** — enum `Approve`, `Reject`; validasi apakah aksi sesuai aturan.

### Phone

- **`PhoneCallDefinition` (SO)** — tipe (`FieldEmergency`, `CorporateBribe`, `Journalist`,
  `InternalAudit`), foto penelepon, durasi, opsi dialog.
- **`PhoneSystem`** — menjadwalkan dering berdasarkan `DayConfig`, membuka UI dialog,
  menerapkan `CallChoice` (terima/tolak) ke meter dan cerita.

### Meters

- **`MeterSystem`** — dua nilai `float` 0–100: `Corruption` dan `Suspicion`.
  `Add(MeterType, delta)` dengan clamp. Event `MeterChanged`.
- **Aturan kunci:**
  - `Suspicion >= 100` → trigger `InstantBusted` (game over seketika, terlepas dari hari).
  - `Corruption` hanya dievaluasi di akhir shift Jumat.
  - Perubahan meter berasal dari `MeterConfig` (SO) agar seimbang dan mudah di-tune.

### Endings

- **`EndingResolver`** — dipanggil saat `ShiftEnded` pada hari 5 (dan `Suspicion < 100`).
  Urutan evaluasi:
  - `Corruption == 0 && ApiTertangani` → **Happy: Sang Penjaga Rimba**
  - `Corruption == 0 && !ApiTertangani` → **Bad: Negeri dalam Kabut** (abai)
  - `1 <= Corruption <= 70` → **Bad: Tanggung & Rugi**
  - `71 <= Corruption <= 100` → **Wealthy but Paranoid**
- **`ApiTertangani`** (bool) — kondisi penanganan karhutla, diturunkan dari efektivitas
  pemadaman (alokasi + realisasi lapangan) dan status kebutuhan warga (mis. `RSDiabaikan`).
  Disimpan di `GameState.Flags` dan dihitung sebelum resolusi ending.
- `EndingDefinition` (SO) menyimpan teks dan parameter presentasi. `EndingPresentationView`
  memuat empat definisi dari `Resources/Endings` sebagai overlay; scene ending terpisah belum ada.

### UI

- **`HUDController`** — menyusun tampilan meter, jam, dan indikator hari.
- **`MeterView`** — bind ke `MeterChanged`; animasi bar.
- **`DocumentView` / `PhoneView`** — overlay diegetik yang dipicu dari interaksi 3D.

### Audio & Environment

- **`AudioManager`** — profil `Resources/OfficeAudioProfile` mengatur musik dark ambient,
  ambience kantor/asap, dering telepon, stempel, blitz, dobrakan, kerumunan, dan sirene.
  Mix musik mengikuti Suspicion: ambience kantor pada 0–39%, musik tegang pada 40–69%,
  dan lapisan drone mencekam pada 70–100%.
- **`WindowAtmosphere`** — mengubah warna langit, densitas kabut, dan intensitas cahaya
  berdasarkan jumlah hotspot dan penanganan kebakaran; tint dan getaran kaca memberi
  umpan balik diegetik.

### Investigasi & OTT

- **`InvestigationSystem`** — menjadwalkan kedatangan inspektur saat kecurigaan mencapai
  ambang di hari 1–4, menjeda jam selama dialog, dan menerbitkan event OTT untuk jawaban fatal
  atau kecurigaan 100%.
- **`InvestigationOverlayView`** menampilkan nama, peran, pertanyaan, dan tiga opsi jawaban;
  identitas inspektur ditempatkan di overlay dialog tanpa model 3D.
- **`OttOverlayView`** memainkan blackout, dobrakan pintu, tiga blitz, lalu konferensi pers.
- **`OfficeHud`** menandai ambang investigasi 70% dan jadwal kedatangan inspektur.

## Alur Data (ringkas)

```
Interaksi 3D (raycast) ──► DocumentSystem / PhoneSystem / BudgetManager
                                   │
                                   ▼
                             MeterSystem  ◄── MeterConfig (SO)
                                   │
                     ┌─────────────┴─────────────┐
                     ▼                           ▼
        Suspicion >= 100 ?                Corruption akhir
                     │                           │
              InstantBusted                EndingResolver
```

`GameClock` menembakkan event waktu yang memicu penjadwalan dokumen, telepon, dan
evaluasi akhir hari.

## Assembly Definition

| Assembly | Isi | Referensi |
| --- | --- | --- |
| `FiveDaysOfHaze.Core` | Clock, Config, EventBus, Events | — |
| `FiveDaysOfHaze.Meters` | MeterSystem, MeterRuleCatalog, MeterRuleIds | Core |
| `FiveDaysOfHaze.Interaction` | DeskController, DeskInteractable, DeskItemId | Core, Input System |
| `FiveDaysOfHaze.Documents` | DocumentDefinition, DocumentSystem, DocumentQueue, DocumentDeskController | Core, Meters, Interaction |
| `FiveDaysOfHaze.Phone` | PhoneCallDefinition, PhoneSystem, PhoneDeskController | Core, Meters, Interaction |
| `FiveDaysOfHaze.Gameplay` | GameRoot, GameSession | Core, Meters |
| `FiveDaysOfHaze.Documents.Editor` | ContentValidator (Editor only) | Core, Meters, Documents, Phone |
| `FiveDaysOfHaze.Tests.Content` | EditMode test Stream B (Editor only) | Core, Meters, Interaction, Documents, Phone, Documents.Editor |
| `FiveDaysOfHaze.UI` | View/controller kantor, investigasi, OTT, ending | Core, Gameplay, Investigation, Audio, Environment, Documents, Phone, Player |
| `FiveDaysOfHaze.Audio` | AudioManager, AudioProfile | Core |
| `FiveDaysOfHaze.Environment` | WindowAtmosphere | Gameplay |

Logika inti (`Core`, `Meters`) harus bebas dependensi `UnityEngine.UI` agar bisa
diuji lewat EditMode test.

## Teknis & Batasan

- **Render:** URP; gunakan `PC_RPAsset` untuk build PC. Hindari fitur mobile-only.
- **Input:** Input System; aksi gameplay ditambahkan ke map baru (mis. `Desk`) alih-alih
  menumpuk di map `Player` template.
- **Performa:** target 60 FPS di GPU kelas menengah; low-poly, atlas tekstur, particle
  smoke dioptimalkan (LOD/`ParticleSystem` budget).
- **Build:** Windows x64; resolusi 1920×1080 baseline.

## Pengujian

- **EditMode test** untuk logika murni: `BudgetManager` (batas anggaran), `MeterSystem`
  (clamp & ambang), `EndingResolver` (tiga cabang), validasi dokumen.
- **PlayMode test** untuk alur satu hari: dokumen → stempel → meter → jam.
- Framework: Unity Test Framework `1.6.0` (sudah terpasang).

## Kontrak Wiring Stream C

Stream B tidak mengedit scene. Stream C merakit komponen berikut di scene `Office`:

- Prefab `Assets/_Project/Prefabs/Office/DeskBlockout.prefab` (root + `Monitor`, `Berkas`, `Telepon`).
- `DeskController` pada root prefab atau objek kamera; isi `deskCamera`, lalu panggil `Initialize(GameSession.Bus)`.
- `DocumentDeskController` dengan `DocumentSystem` yang memuat aset `Assets/_Project/Data/Documents/*.asset`.
- `PhoneDeskController` dengan `PhoneSystem` yang memuat aset `Assets/_Project/Data/Calls/*.asset`.
- `Initialize(EventBus, system)` di kedua controller memakai `GameSession.Bus`.
- `PhoneDeskController.Update()` memanggil `PhoneSystem.Tick()`, sehingga jam harus berjalan lewat `GameRoot`.
- Tombol UI memanggil `DocumentDeskController.StampApprove()` / `StampReject()` dan `PhoneDeskController.Answer()` / `Choose(choiceId)`.
