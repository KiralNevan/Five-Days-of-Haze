# Kredit & Lisensi Aset UI

Dokumen ini mencatat aset pihak ketiga yang dipakai oleh pembaruan visual UI
(HUD, komputer, telepon, dan dokumen). Semua aset dipilih agar dapat dipakai
untuk proyek komersial.

## Font

| Aset | Pembuat | Lisensi | Pemakaian | Sumber |
| --- | --- | --- | --- | --- |
| Barlow | The Barlow Project Authors (Jeremy Tribby) | SIL Open Font License 1.1 | HUD, aplikasi komputer, label umum | https://github.com/jpt/barlow |
| Courier Prime | The Courier Prime Project Authors (Quote-Unquote Apps) | SIL Open Font License 1.1 | Dokumen, badan surat, telepon; role/progres dialog interogasi | https://github.com/quoteunquoteapps/CourierPrime |
| Crimson Text | Sebastian Kosch | SIL Open Font License 1.1 | Badan teks dialog interogasi | https://github.com/google/fonts/tree/main/ofl/crimsontext |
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
| Night Desk kit (`ink`, `paper`, `interrogation-left`) + Kenney UI Pack RPG Expansion | Night Desk; Kenney (komponen dasar) | Kit: bebas dipakai/ubah/distribusi untuk proyek komersial, kredit opsional; komponen Kenney: CC0 1.0 Universal | Panel 9-slice dan nameplate dialog interogasi | `Assets/_Project/UI/ThirdParty/NightDesk/SOURCES.txt` (tanpa URL publik; ikuti register & `LICENSE.txt`) |

## Aset yang Dihasilkan Prosedural

`Assets/_Project/UI/Generated/*.png` (RuledPaper, SealWatermark, Signature,
Silhouette, Scanlines, Vignette, PhosphorGlow) dan sprite 9-slice di
`Assets/_Project/UI/Office/*.asset` dibuat ulang oleh
`Assets/_Project/Scripts/Editor/BureaucracyUiRevamp.cs` dan
`Assets/_Project/Scripts/Editor/OfficeTrialBuilder.cs`. Aset ini milik proyek
dan tidak memerlukan atribusi pihak ketiga.

## Tekstur PBR Lingkungan Kantor (3D)

| Aset | Pembuat | Lisensi | Pemakaian | Sumber |
| --- | --- | --- | --- | --- |
| Floor Tiles 06 (`floor_tiles_06`) | Poly Haven | CC0 1.0 Universal | Lantai ruangan & selasar (`Office_Floor`) | https://polyhaven.com/a/floor_tiles_06 |
| Painted Plaster Wall (`painted_plaster_wall`) | Poly Haven | CC0 1.0 Universal | Dinding kantor (`Office_Wall`, `Office_WallDark`) | https://polyhaven.com/a/painted_plaster_wall |
| White Stucco (`white_stucco`) | Poly Haven | CC0 1.0 Universal | Plafon ruangan (`Office_Ceiling`) | https://polyhaven.com/a/white_stucco |
| Wood Table 001 (`wood_table_001`) | Poly Haven | CC0 1.0 Universal | Meja kerja, pintu, kusen jendela (`Office_Wood`) | https://polyhaven.com/a/wood_table_001 |
| Dark Wood (`dark_wood`) | Poly Haven | CC0 1.0 Universal | Kaki meja & bingkai kayu gelap (`Office_WoodDark`) | https://polyhaven.com/a/dark_wood |
| Poly Wool Herringbone (`poly_wool_herringbone`) | Poly Haven | CC0 1.0 Universal | Karpet lantai & keset (`Office_Rug`) | https://polyhaven.com/a/poly_wool_herringbone |
| Fabric Pattern 07 (`fabric_pattern_07`) | Poly Haven | CC0 1.0 Universal | Material kain (`Office_Fabric`) | https://polyhaven.com/a/fabric_pattern_07 |
| Metal Plate (`metal_plate`) | Poly Haven | CC0 1.0 Universal | Bingkai logam & engsel (`Office_Metal`) | https://polyhaven.com/a/metal_plate |
| Scuba Suede (`scuba_suede`) | Poly Haven | CC0 1.0 Universal | Tekstur mikro plastik & kap lampu meja (`Office_Plastic`, `Office_LampShade`) | https://polyhaven.com/a/scuba_suede |
| Paper001 (`Paper001`) | AmbientCG (Lennart Demes) | CC0 1.0 Universal | Tumpukan berkas & kertas (`Office_Paper`, `Office_PaperOld`) | https://ambientcg.com/view?id=Paper001 |

## Model 3D Open-Source Lingkungan Kantor

| Aset | Pembuat | Lisensi | Pemakaian | Sumber |
| --- | --- | --- | --- | --- |
| Sofa 02 (`sofa_02`) | Poly Haven | CC0 1.0 Universal | Sofa ruang tamu (`Env_Sofa`) | https://polyhaven.com/a/sofa_02 |
| Modern Coffee Table 01 (`modern_coffee_table_01`) | Poly Haven | CC0 1.0 Universal | Meja tamu (`Env_CoffeeTable`) | https://polyhaven.com/a/modern_coffee_table_01 |
| Modern Arm Chair 01 (`modern_arm_chair_01`) | Poly Haven | CC0 1.0 Universal | Kursi tamu (`Env_LoungeArmchair`) | https://polyhaven.com/a/modern_arm_chair_01 |
| Wooden Bookshelf Worn (`wooden_bookshelf_worn`) | Poly Haven | CC0 1.0 Universal | Rak buku arsip (`Env_Bookshelf`) | https://polyhaven.com/a/wooden_bookshelf_worn |
| Book Encyclopedia Set 01 (`book_encyclopedia_set_01`) | Poly Haven | CC0 1.0 Universal | Buku di rak & lemari (`Env_Books_Set_*`, `Env_Cabinet_Books`) | https://polyhaven.com/a/book_encyclopedia_set_01 |
| Binder Notebook (`binder_notebook`) | Poly Haven | CC0 1.0 Universal | Map binder di rak (`Env_Bookshelf_Binders`) | https://polyhaven.com/a/binder_notebook |
| Drawer Cabinet (`drawer_cabinet`) | Poly Haven | CC0 1.0 Universal | Lemari arsip kanan (`Env_DrawerCabinet`) | https://polyhaven.com/a/drawer_cabinet |
| Modern Wooden Cabinet (`modern_wooden_cabinet`) | Poly Haven | CC0 1.0 Universal | Meja credenza depan (`Env_Credenza`) | https://polyhaven.com/a/modern_wooden_cabinet |
| Side Table 01 (`side_table_01`) | Poly Haven | CC0 1.0 Universal | Meja dudukan printer (`Env_PrinterStand`) | https://polyhaven.com/a/side_table_01 |
| Cardboard Box 01 (`cardboard_box_01`) | Poly Haven | CC0 1.0 Universal | Kardus arsip (`Env_ArchiveBox_*`) | https://polyhaven.com/a/cardboard_box_01 |
| Potted Plant 02 (`potted_plant_02`) | Poly Haven | CC0 1.0 Universal | Tanaman hias sudut (`Env_PottedPlant`) | https://polyhaven.com/a/potted_plant_02 |
| Ceiling Fan (`ceiling_fan`) | Poly Haven | CC0 1.0 Universal | Kipas plafon tengah (`Env_CeilingFan`) | https://polyhaven.com/a/ceiling_fan |
| Mounted Fluorescent Lights (`mounted_fluorescent_lights`) | Poly Haven | CC0 1.0 Universal | Lampu neon plafon (`Env_CeilingLight_*`) | https://polyhaven.com/a/mounted_fluorescent_lights |
| Industrial Wall Sconce (`industrial_wall_sconce`) | Poly Haven | CC0 1.0 Universal | Lampu tempel dinding kiri (`Env_WallSconce`) | https://polyhaven.com/a/industrial_wall_sconce |
| Wall Clock (`wall_clock`) | Poly Haven | CC0 1.0 Universal | Jam dinding (`Env_WallClock`) | https://polyhaven.com/a/wall_clock |
| Hanging Picture Frame 02 (`hanging_picture_frame_02`) | Poly Haven | CC0 1.0 Universal | Bingkai lukisan dinding & lorong (`Env_WallFrame_*`) | https://polyhaven.com/a/hanging_picture_frame_02 |
| Standing Picture Frame 01 (`standing_picture_frame_01`) | Poly Haven | CC0 1.0 Universal | Bingkai foto meja credenza (`Env_Credenza_PhotoFrame`) | https://polyhaven.com/a/standing_picture_frame_01 |
| Office Notepads (`office_notepads`) | Poly Haven | CC0 1.0 Universal | Catatan/kertas di meja tamu & credenza | https://polyhaven.com/a/office_notepads |
| Fan (Standing Fan) | Neko | CC-BY 3.0 | Kipas angin berdiri (`Env_StandingFan`) | https://poly.pizza/m/QrJbW8duc6 |
| Light Floor | Quaternius | CC0 1.0 Universal | Lampu lantai sudut (`Env_FloorLamp`) | https://poly.pizza/m/eBQtooeh43 |
| Office Printer / Copier | Bruno Oliveira | CC-BY 3.0 | Mesin printer/fotokopi (`Env_Printer`) | https://poly.pizza/m/bgNnmejxBa- |
| Air conditioner (Wall Split) | Poly by Google | CC-BY 3.0 | Unit AC dinding (`Env_AirConditioner`) | https://poly.pizza/m/5KohLH0xc8d |
| Message board | Poly by Google | CC-BY 3.0 | Papan tulis/pengumuman (`Env_NoticeBoard`) | https://poly.pizza/m/fDpegPgEB0j |
| Cup | Poly by Google | CC-BY 3.0 | Cangkir kopi meja tamu (`Env_CoffeeMug`) | https://poly.pizza/m/dqGq-Rlzv2V |
| Kenney Furniture Kit (`coatRackStanding`, `trashcan`) | Kenney | CC0 1.0 Universal | Gantungan baju & tempat sampah (`Env_CoatRack`, `Env_TrashBin`) | https://kenney.nl/assets/furniture-kit |

## Model 3D Karakter

| Aset | Pembuat | Lisensi | Pemakaian | Sumber |
| --- | --- | --- | --- | --- |
| Detektif “Character 1” | Tidak diketahui (aset pengguna) | **Belum dikonfirmasi** | Inspektur 3D (`DetectiveModel.prefab`) | `D:\Assets_Game\character-type-detective` |
| Man in Suit | Quaternius | CC0 1.0 Universal | Fallback model inspektur | https://poly.pizza/m/mQnGoME1ez |

> Lisensi aset detektif belum disertakan di folder sumber. Konfirmasi lisensi sebelum
> distribusi build; jangan menganggapnya CC0.

Catatan CC-BY 3.0: aset Poly.pizza bertanda CC-BY 3.0 wajib menyertakan kredit pembuat & tautan lisensi pada rilis build. Seluruh aset Poly Haven, AmbientCG, Kenney, dan Quaternius di atas berlisensi CC0 1.0 Universal (bebas atribusi & komersial).
