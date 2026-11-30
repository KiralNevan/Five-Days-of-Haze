# Five Days of Haze

Narrative Bureaucracy Simulator / Resource Management / Tension Survival.

Pemain berperan sebagai **Arya**, Kepala Bagian Pengalokasian Anggaran Satgas Karhutla,
yang harus mengelola anggaran darurat **Rp 10 Miliar** selama **5 hari kerja (Senin–Jumat,
09:00–17:00)** sambil menyeimbangkan integritas, tekanan lapangan, dan sorotan publik.

- **Engine:** Unity `6000.3.28f1` (Unity 6.3 LTS)
- **Render Pipeline:** Universal Render Pipeline (URP) `17.3.0`
- **Input:** Unity Input System `1.20.0`
- **Platform target:** PC (Windows, Steam / Itch.io)
- **Genre:** Narrative Bureaucracy Simulator, Resource Management, Tension Survival

Dokumen desain lengkap: [`Assets/Docs/GDD_Five_Days_of_Haze_Complete.md`](Assets/Docs/GDD_Five_Days_of_Haze_Complete.md)

## Core Pillars

1. **Three-Pillar Desk Interaction** — Monitor PC (e-budgeting & intelijen satelit),
   Tumpukan Berkas (stempel setuju/tolak), Gagang Telepon (panggilan darurat & lobi gelap).
2. **Dual Meter** — `Corruption Meter` menentukan ending, `Suspicion Meter` menentukan
   game over instan pada 100%.
3. **5-Day Shift Pressure** — jam dinding 09:00–17:00 membatasi setiap keputusan.
4. **Diegetic Feedback** — kondisi bencana tercermin lewat langit, getaran kaca, dan dering telepon.

## Status Proyek

> **Per 18 November 2026:** Hari 1 sudah playable di `Assets/_Project/Scenes/Office.unity` —
> agenda bertahap 09:00–17:00, alokasi anggaran 4 pos, 4 dokumen, 3 telepon, rapat
> koordinasi, laporan harian, ringkasan 17:00, dan OTT dasar. Hari 2–5, empat ending,
> save/load, investigasi inspektur, audio runtime, dan atmosfer jendela belum ada.
> Build demo memakai batas anggaran **Rp 310.000.000**; target desain kampanye
> **Rp 10 Miliar** masih menunggu keputusan tim (lihat `Assets/Docs/AUDIT_ISTILAH.md`).

Status rinci per stream: [`Assets/Docs/TODO_3_STREAMS.md`](Assets/Docs/TODO_3_STREAMS.md).
Roadmap milestone: [`Assets/Docs/TODO.md`](Assets/Docs/TODO.md).

## Struktur Repositori

```
Assets/
  _Project/
    Art/             Model, material, texture, VFX (Kenney, Poly Haven, Poly Pizza)
    Audio/           SFX (Kenney); AudioManager belum ada
    Data/            ScriptableObject: Days, Documents, Calls, Meetings, Config
    Prefabs/         Prefab Office (DeskBlockout) dan folder UI
    Scenes/          Office.unity
    Scripts/         Core, Budgeting, Meters, Gameplay, Documents, Phone,
                     Interaction, UI, Player, Audio, Editor
    Settings/        Volume profile
    Tests/           EditMode dan PlayMode
    UI/              Aset UI dan kursor
  Docs/              GDD, arsitektur, cerita, TODO, QA, audit
  Scenes/            SampleScene bawaan template (tidak dipakai)
  Settings/          Aset URP (pipeline, renderer, volume profile)
  TutorialInfo/      Bawaan template Unity (boleh dihapus saat produksi)
Packages/            Manifest & lockfile paket Unity
ProjectSettings/     Konfigurasi proyek Unity
```

## Menjalankan Proyek

1. Buka folder ini dengan **Unity Hub** menggunakan versi `6000.3.28f1`.
2. Tunggu import paket dan kompilasi skrip selesai.
3. Buka `Assets/_Project/Scenes/Office.unity` dan tekan **Play**.
4. Ikuti [`Assets/Docs/DEMO_DAY1_SCRIPT.md`](Assets/Docs/DEMO_DAY1_SCRIPT.md) untuk
   alur demo Hari 1 dan [`Assets/Docs/QA_DAY1.md`](Assets/Docs/QA_DAY1.md) untuk checklist.

## Dokumentasi

| File | Isi |
| --- | --- |
| [`AGENTS.md`](AGENTS.md) | Aturan kerja untuk kontributor dan agen AI |
| [`Assets/Docs/GDD_Five_Days_of_Haze_Complete.md`](Assets/Docs/GDD_Five_Days_of_Haze_Complete.md) | Game Design Document lengkap |
| [`Assets/Docs/STORY_5_DAYS.md`](Assets/Docs/STORY_5_DAYS.md) | Alur cerita dan beat per hari (Day 1–5) |
| [`Assets/Docs/ARCHITECTURE.md`](Assets/Docs/ARCHITECTURE.md) | Arsitektur teknis, struktur folder, dan sistem inti |
| [`Assets/Docs/TODO.md`](Assets/Docs/TODO.md) | Roadmap dan daftar tugas per milestone |
| [`Assets/Docs/TODO_3_STREAMS.md`](Assets/Docs/TODO_3_STREAMS.md) | Pembagian tugas 3 orang untuk 3 minggu |
| [`Assets/Docs/PLAN_3D_OFFICE_LOOP.md`](Assets/Docs/PLAN_3D_OFFICE_LOOP.md) | Rencana ruang kantor 3D, Bu Ratna, dan postur pemain (belum diimplementasikan) |
| [`Assets/Docs/PLAN_INSPECTOR_EVENT.md`](Assets/Docs/PLAN_INSPECTOR_EVENT.md) | Rencana event inspektur dan presentasi interogasi 3D |
| [`Assets/Docs/DEMO_DAY1_SCRIPT.md`](Assets/Docs/DEMO_DAY1_SCRIPT.md) | Skrip demo Hari 1 (8 menit) |
| [`Assets/Docs/QA_DAY1.md`](Assets/Docs/QA_DAY1.md) | Checklist QA Hari 1 |
| [`Assets/Docs/CONTRIBUTING.md`](Assets/Docs/CONTRIBUTING.md) | Alur kontribusi, branch, commit, dan review |
