# TODO — Five Days of Haze

Roadmap pengerjaan. Urutan milestone dirancang agar vertical slice bisa dimainkan lebih dulu
sebelum produksi konten penuh. Tandai `[x]` saat selesai.

> Untuk pembagian kerja **3 orang dalam 4 minggu**, lihat [`TODO_3_STREAMS.md`](TODO_3_STREAMS.md).

## M0 — Fondasi Proyek

- [x] Buat struktur folder `Assets/_Project/` sesuai `ARCHITECTURE.md`.
- [ ] Hapus/arsipkan aset `TutorialInfo` setelah tidak dipakai.
- [x] Tambahkan Assembly Definition per domain (`Core`, `Gameplay`, `UI`, `Audio`, `Editor`).
- [ ] Konfigurasi Input System: map `Desk` (Point, Click, Interact) + fallback gamepad.
- [ ] Tetapkan `PC_RPAsset` di Graphics/Quality Settings untuk build PC.
- [ ] Buat scene `Boot` dan `MainMenu`.
- [ ] Setup `.editorconfig` dan konvensi penamaan aset.
- [ ] Konfigurasi build Windows x64 dan resolusi 1920×1080.

## M1 — Vertical Slice (1 Hari, 1 Dokumen, 1 Telepon)

- [x] `GameClock`: 09:00–17:00 dengan skala waktu, event `HourChanged`.
- [x] `MeterSystem`: Corruption & Suspicion, clamp 0–100, event `MeterChanged`.
- [ ] `BudgetManager`: anggaran Rp 10 Miliar, 4 pos, validasi total.
- [x] `DocumentSystem`: buka dokumen, stempel Setuju/Tolak, terapkan dampak meter.
- [x] `PhoneSystem`: satu panggilan darurat + satu tawaran suap, opsi dialog.
- [x] `HUDController`: meter bar, jam, indikator hari.
- [x] Interaksi 3D dasar: raycast ke Monitor, Berkas, Telepon.
- [ ] `EndingResolver`: empat cabang berdasarkan Corruption + `ApiTertangani` (tanpa scene akhir dulu).
- [ ] Playtest internal: satu shift penuh bisa diselesaikan.

## M2 — Konten & Siklus 5 Hari

- [ ] `DayConfig` (SO) untuk hari 1–5: jadwal dokumen, telepon, ambang kesulitan.
- [ ] Tulis 5 hari konten dokumen (memo, kuitansi fiktif, surat darurat, memo segel).
- [ ] Tulis dialog telepon: lapangan, korporasi, jurnalis, audit internal.
- [ ] `DocumentDefinition` & `PhoneCallDefinition` (SO) + validasi editor.
- [ ] Variasi dokumen berdasarkan kondisi hotspot (data satelit).
- [ ] Balancing meter lewat `MeterConfig` (PlayMode test + playtest).
- [ ] Sistem konsekuensi: pelepasan segel, pengabaian panggilan, kecerobohan meja.
- [ ] `InvestigationSystem`: inspektur polisi datang jika Suspicion ≥ 70% di hari 1–4, dialog pilihan ganda, dan penangkapan instan jika jawaban salah (lihat `PLAN_INSPECTOR_EVENT.md`).
- [ ] Konten interogasi awal: 4 pertanyaan × 3 opsi di `InvestigationDefinition` (SO).

## M3 — Presentasi & Diegetic Feedback

- [ ] Model low-poly ruang 304: meja, monitor CRT, lemari arsip, telepon kabel.
- [ ] UI diegetik monitor: 4 tab (Alokasi, Hotspot, Realisasi, Pengajuan Darurat).
- [ ] Peta satelit hotspot interaktif + indikator PM2.5 per kabupaten.
- [ ] `WindowAtmosphere`: langit, kabut, getaran kaca sesuai tingkat kebakaran.
- [ ] Efek stempel fisik, animasi tangan/kursor, suara stempel.
- [ ] Musik dark ambient + Sape' Dayak; SFX telepon, jam, ambience asap.
- [ ] Pop-up peringatan dini (ketimpangan anggaran, kebocoran audit).
- [ ] Overlay interogasi inspektur polisi + indikator peringatan Suspicion 70% di HUD.

## M4 — Ending, Meta, dan Polish

- [ ] Scene/adegan ending: Happy (Sang Penjaga Rimba), Bad (Tanggung & Rugi), Bad (Negeri dalam Kabut), Wealthy but Paranoid.
- [ ] Urutan OTT game over instan (blitz, dobrakan pintu, konferensi pers) — dipakai ulang untuk `PlayerArrested` dari interogasi inspektur.
- [ ] `SaveSystem`: simpan/muat per hari, auto-save saat `DayEnded`.
- [ ] Menu pengaturan: volume, sensitivitas, resolusi, fullscreen.
- [ ] Layar kredit, disclaimer fiksi, atribusi aset.
- [ ] Onboarding/tutorial non-intrusif untuk tiga stasiun meja.
- [ ] Aksesibilitas: subtitle, skala UI, pengingat kontrol.

## M5 — QA & Rilis

- [ ] EditMode test: Budget, Meter, EndingResolver, validasi dokumen.
- [ ] PlayMode test: alur satu hari penuh.
- [ ] Uji jalur gagal: Suspicion 100% sebelum Jumat; semua cabang ending.
- [ ] Profiling performa (CPU/GPU/memori), optimasi particle smoke.
- [ ] Build Windows x64, uji di mesin tanpa Unity.
- [ ] Halaman Steam/Itch.io, trailer, screenshot.
- [ ] Lokalisasi (ID primer; opsi EN).

## Backlog / Ide

- [ ] Mode "Endless Audit" (skor bertahan hidup).
- [ ] Galeri dokumen & keputusan setelah ending.
- [ ] Statistik akhir: total dana disunat, jumlah korban ISPA, efektivitas pemadaman.
- [ ] Dukungan gamepad penuh.
- [ ] Localization table terpusat.

## Catatan

- Jangan mulai M2 sebelum vertical slice (M1) bisa dimainkan end-to-end.
- Setiap milestone harus meninggalkan build yang bisa dijalankan.
- Perbarui `ARCHITECTURE.md` bila keputusan teknis berubah.
