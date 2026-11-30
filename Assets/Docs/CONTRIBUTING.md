# CONTRIBUTING — Five Days of Haze

Panduan kontribusi untuk tim (dan agen AI). Aturan lengkap ada di `AGENTS.md`.

## Prasyarat

- **Unity Hub** + editor **6000.3.28f1**.
- Git.
- (Opsional) Rider atau Visual Studio dengan integrasi Unity.

## Setup

1. Clone repositori.
2. Buka lewat Unity Hub dengan versi editor yang sesuai.
3. Pastikan Console bersih setelah import.
4. Buka `Assets/_Project/Scenes/Office.unity` untuk smoke test.

## Alur Branch

```
main                  branch stabil (dilindungi)
feat/<slug>           fitur baru
fix/<slug>            perbaikan bug
docs/<slug>           dokumentasi
chore/<slug>          tooling/konfigurasi
```

Aturan: **jangan commit langsung ke `main`**. Buat branch lebih dulu, baru staging.

## Commit

Format: `tipe: ringkasan singkat` (imperatif, huruf kecil).

```
feat: tambah MeterSystem dengan clamp 0-100
fix: cegah Suspicion turun di bawah nol
docs: perjelas alur ending di ARCHITECTURE
chore: tambah assembly definition Core
```

- Satu commit = satu perubahan logis.
- Stage path spesifik; jangan `git add -A` / `git add .`.
- Sertakan penjelasan singkat di body bila perubahan tidak trivial.

## Pull Request

- Judul jelas; tautkan issue/TODO terkait.
- Isi: apa yang berubah, kenapa, dan cara menguji.
- Lampirkan screenshot/GIF untuk perubahan visual.
- Pastikan compile bersih dan tidak ada error Console.
- Minimal satu reviewer sebelum merge.

## Standar Kode

- Identifier & nama file: **Inggris**; dokumentasi: **Indonesia**.
- Namespace `FiveDaysOfHaze.<Domain>`.
- `[SerializeField] private` untuk referensi scene; hindari field publik.
- Logika murni dipisah dari `MonoBehaviour` agar bisa diuji.
- Parameter gameplay di `ScriptableObject`, bukan hardcode.
- Input lewat Input System, bukan API legacy.
- Tanpa komentar kecuali diminta atau untuk menjelaskan "kenapa" yang tidak jelas.

## Aset

- Simpan aset di bawah `Assets/_Project/`.
- Nama file deskriptif: `Prefab_MonitorCRT`, `SO_Document_FakeReceipt_01`, `SFX_Stamp_Approve`.
- Jangan commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, atau build.
- Hindari aset berlisensi tidak jelas; catat atribusi di kredit.

## Definisi "Selesai"

- [ ] Kompilasi tanpa error.
- [ ] Scene terkait bisa dimainkan.
- [ ] Perubahan gameplay diuji (jalur sukses & gagal).
- [ ] Test relevan lulus (bila ada).
- [ ] Dokumentasi diperbarui jika arsitektur/keputusan berubah.
- [ ] `TODO.md` diperbarui bila menyelesaikan/menambah item.
