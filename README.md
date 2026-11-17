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

Dokumen desain lengkap: [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md)

## Core Pillars

1. **Three-Pillar Desk Interaction** — Monitor PC (e-budgeting & intelijen satelit),
   Tumpukan Berkas (stempel setuju/tolak), Gagang Telepon (panggilan darurat & lobi gelap).
2. **Dual Meter** — `Corruption Meter` menentukan ending, `Suspicion Meter` menentukan
   game over instan pada 100%.
3. **5-Day Shift Pressure** — jam dinding 09:00–17:00 membatasi setiap keputusan.
4. **Diegetic Feedback** — kondisi bencana tercermin lewat langit, getaran kaca, dan dering telepon.

## Status Proyek

> Tahap awal. Proyek masih berupa template Unity URP + GDD. Belum ada kode gameplay,
> scene final, atau aset produksi. Lihat [`TODO.md`](TODO.md) untuk rencana kerja.

## Struktur Repositori

```
Assets/
  Docs/            GDD dan dokumen desain
  Scenes/          Scene Unity (saat ini: SampleScene)
  Settings/        Aset URP (pipeline, renderer, volume profile)
  TutorialInfo/    Bawaan template Unity (boleh dihapus saat produksi)
Packages/          Manifest & lockfile paket Unity
ProjectSettings/   Konfigurasi proyek Unity
```

## Menjalankan Proyek

1. Buka folder ini dengan **Unity Hub** menggunakan versi `6000.3.28f1`.
2. Tunggu import paket dan kompilasi skrip selesai.
3. Buka `Assets/Scenes/SampleScene.unity` dan tekan **Play**.

## Dokumentasi

| File | Isi |
| --- | --- |
| [`AGENTS.md`](../AGENTS.md) | Aturan kerja untuk kontributor dan agen AI |
| [`GDD_Five_Days_of_Haze_Complete.md`](GDD_Five_Days_of_Haze_Complete.md) | Game Design Document lengkap |
| [`STORY_5_DAYS.md`](STORY_5_DAYS.md) | Alur cerita dan beat per hari (Day 1–5) |
| [`ARCHITECTURE.md`](ARCHITECTURE.md) | Arsitektur teknis, struktur folder, dan sistem inti |
| [`TODO.md`](TODO.md) | Roadmap dan daftar tugas per milestone |
| [`TODO_3_STREAMS.md`](TODO_3_STREAMS.md) | Pembagian tugas 3 orang untuk 4 minggu |
| [`CONTRIBUTING.md`](CONTRIBUTING.md) | Alur kontribusi, branch, commit, dan review |
