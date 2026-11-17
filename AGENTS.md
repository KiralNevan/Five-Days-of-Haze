# AGENTS.md — Five Days of Haze

Panduan ini berlaku untuk seluruh repositori. Baca sebelum mengubah kode, scene, atau aset.

## Ringkasan Proyek

Game simulasi birokrasi naratif 3D low-poly di **Unity 6000.3.28f1** dengan **URP 17.3**.
Sumber kebenaran desain ada di `Assets/Docs/GDD_Five_Days_of_Haze_Complete.md`.
Jika instruksi bertentangan dengan GDD, tanyakan dulu sebelum berasumsi.

## Aturan Wajib

- **Jangan mengarang sistem yang belum ada.** Saat ini proyek hanya berisi template URP,
  `SampleScene`, dan GDD. Belum ada kode gameplay. Verifikasi dengan membaca file dulu.
- **Jangan commit ke `main` secara langsung.** Selalu buat branch (`feat/…`, `fix/…`,
  `docs/…`, `chore/…`) sebelum staging.
- **Stage secara spesifik.** Jangan pakai `git add -A` atau `git add .`; stage path yang
  benar-benar diubah lalu cek `git status` sebelum commit.
- **Jangan menambah komentar kode kecuali diminta.**
- **Jangan commit aset generated/binary besar** tanpa persetujuan (mis. build, `Library/`,
  `Temp/`, `Logs/`, `UserSettings/` sudah di-ignore — jangan diubah).
- **Jangan menyentuh `ProjectSettings/` atau `Packages/manifest.json`** untuk perubahan
  non-teknis tanpa diskusi; perubahan di sana memengaruhi seluruh tim.

## Konvensi Unity

- **Bahasa kode:** identifier dan nama file dalam **Inggris**; komentar (jika ada) dan
  dokumentasi dalam **Indonesia**.
- **Namespace:** `FiveDaysOfHaze.<Domain>` (contoh: `FiveDaysOfHaze.Budgeting`).
- **Script** ditempatkan sesuai domain di `Assets/_Project/Scripts/<Domain>/`.
- **Assembly Definition** per domain; hindari satu assembly raksasa.
- **Data-driven:** parameter gameplay (anggaran, bobot meter, isi dokumen, dialog) disimpan di
  **ScriptableObject** di `Assets/_Project/Data/`, bukan hardcode di `MonoBehaviour`.
- **Kosa kata anggaran:** gunakan hanya "anggaran", "batas anggaran", atau "total anggaran" di
  UI, dokumen, komentar, dan kode. Istilah lama untuk anggaran tidak boleh dipakai lagi.
- **Input** memakai **Input System** (`Assets/InputSystem_Actions.inputactions`), bukan
  `Input.GetKey` legacy.
- **Referensi scene:** gunakan `[SerializeField] private`, hindari `public` field.
- **UI** memakai **uGUI** (`com.unity.ugui`) kecuali disepakati lain (UI Toolkit).
- **Waktu game** harus lewat satu sumber (`GameClock`), jangan pakai `Time.deltaTime`
  langsung di banyak tempat untuk logika hari/jam.

## Alur Kerja Git

1. `git status -sb` — pastikan posisi dan kondisi tree.
2. `git switch -c feat/short-slug` — branch sebelum staging.
3. Stage path spesifik, review `git status`.
4. Commit dengan pesan inline `-m 'tipe: ringkasan'`.
5. Push branch dan buka PR; laporkan URL PR ke pengguna.
6. Jangan `git push --force` ke branch bersama tanpa permintaan eksplisit.

## Verifikasi Sebelum Menyatakan Selesai

- Kompilasi bersih: tidak ada error di Console Unity.
- Scene yang diubah tetap bisa dimainkan (tekan Play, cek error runtime).
- Untuk perubahan gameplay: uji minimal satu jalur sukses dan satu jalur gagal.
- Jalankan test yang tersedia (Unity Test Framework `1.8.0`) bila ada.
- Laporkan bukti (output/log), bukan asumsi.

## Struktur Target (ringkas)

```
Assets/_Project/
  Art/          Model, material, texture, VFX
  Audio/        Musik, SFX, ambience
  Data/         ScriptableObject (dokumen, dialog, konfigurasi)
  Prefabs/      Prefab gameplay & UI
  Scenes/       MainMenu, Office, Ending_*
  Scripts/      Kode per domain (lihat Assets/Docs/ARCHITECTURE.md)
  Settings/     Aset konfigurasi runtime
  UI/           Layout, sprite, style
```

Lihat `Assets/Docs/ARCHITECTURE.md` untuk detail sistem dan `Assets/Docs/TODO.md` untuk urutan pengerjaan.

## Unity MCP

Proyek memakai **MCP for Unity** (`com.coplaydev.unity-mcp`, pin `v10.3.0`) yang terdaftar di
`Packages/manifest.json`. Bridge berjalan di port **6400** selama Unity Editor terbuka.

- Jika tool MCP melaporkan "No Unity Editor instances found", pastikan Unity terbuka dengan
  proyek ini dan bridge aktif (`Window → MCP for Unity`).
- Aktifkan **Auto-Start on Editor Load** di Advanced Settings agar bridge hidup otomatis.
- Jangan mengubah `Packages/manifest.json` untuk paket ini tanpa alasan; versi di-pin agar
  cocok dengan MCP server `10.3.0`.
