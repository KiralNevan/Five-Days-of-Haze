# Kredit & Lisensi Aset UI

Dokumen ini mencatat aset pihak ketiga yang dipakai oleh pembaruan visual UI
(HUD, komputer, telepon, dan dokumen). Semua aset dipilih agar dapat dipakai
untuk proyek komersial.

## Font

| Aset | Pembuat | Lisensi | Pemakaian | Sumber |
| --- | --- | --- | --- | --- |
| Barlow | The Barlow Project Authors (Jeremy Tribby) | SIL Open Font License 1.1 | HUD, aplikasi komputer, label umum | https://github.com/jpt/barlow |
| Courier Prime | The Courier Prime Project Authors (Quote-Unquote Apps) | SIL Open Font License 1.1 | Dokumen, badan surat, telepon | https://github.com/quoteunquoteapps/CourierPrime |
| IBM Plex Mono | IBM Corp. | SIL Open Font License 1.1 | Monitor, label teknis, nominal | https://github.com/IBM/plex |
| Special Elite | Astigmatic (Brian J. Bonislawsky) | Apache License 2.0 | Stempel/cap dokumen | https://fonts.google.com/specimen/Special+Elite |

Catatan OFL: font boleh dipakai, disematkan, dan didistribusikan bersama game,
tetapi tidak boleh dijual sebagai font mandiri. Nama Reserved Font Name
("Plex" untuk IBM Plex) tidak boleh dipakai untuk versi modifikasi. Teks
lisensi lengkap tersedia pada tautan sumber masing-masing font.

## Tekstur & Sprite

| Aset | Pembuat | Lisensi | Pemakaian | Sumber |
| --- | --- | --- | --- | --- |
| Paper001 (2K Color) | AmbientCG (Lennart Demes) | CC0 1.0 Universal | Tekstur kertas dokumen dan memo | https://ambientcg.com/view?id=Paper001 |
| Kenney UI Pack (`input_rectangle`, `input_outline_square`) | Kenney | CC0 1.0 Universal | Basis 9-slice `Form_Panel` dan `Form_Key` | https://kenney.nl/assets/ui-pack |

## Aset yang Dihasilkan Prosedural

`Assets/_Project/UI/Generated/*.png` (RuledPaper, SealWatermark, Signature,
Silhouette, Scanlines, Vignette, PhosphorGlow) dan sprite 9-slice di
`Assets/_Project/UI/Office/*.asset` dibuat ulang oleh
`Assets/_Project/Scripts/Editor/BureaucracyUiRevamp.cs` dan
`Assets/_Project/Scripts/Editor/OfficeTrialBuilder.cs`. Aset ini milik proyek
dan tidak memerlukan atribusi pihak ketiga.

## Catatan Aset Scene

Scene Office juga memuat paket model perabot dan kota dari
`Assets/_Project/Art/ThirdParty` (PolyPizza, KenneyCity, KenneyFurniture,
KenneyVFX, PolyHaven). Paket tersebut bukan bagian dari perubahan UI ini.
Lisensi model PolyPizza bervariasi per model (CC0 atau CC-BY 3.0) dan harus
diverifikasi pada halaman model masing-masing di https://poly.pizza sebelum
build rilis; sertakan atribusi pembuatnya. Paket Kenney dan PolyHaven yang
dipakai di scene mengikuti lisensi CC0 dari sumbernya.
