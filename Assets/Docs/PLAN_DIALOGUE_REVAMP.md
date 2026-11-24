# PLAN - Dialogue Revamp: Briefing Bu Ratna, Topik, dan Inspektur

Status: **disetujui untuk implementasi.**

## Tujuan

- Briefing pagi otomatis: Bu Ratna berdiri di samping Arya, membacakan agenda hari itu,
  lalu berjalan ke mejanya dan duduk.
- Percakapan lanjutan dimulai oleh Arya lewat pilihan topik, bukan satu blok teks.
- Semua cutscene, dialog, interogasi, dan rapat **tidak menghentikan jam kantor**.
- Konten Inspektur Baskara ditulis ulang; mekanik interogasi disesuaikan.

## Referensi

- Hub-and-spoke: Mass Effect, The Witcher, Disco Elysium. Pemain memilih topik,
  mendengar jawaban, kembali ke hub, dan selalu bisa keluar.
- Intro linear ala JRPG/visual novel: briefing disampaikan beberapa halaman pendek.
- NPC memory: briefing hanya sekali per hari.

## Alur

### Briefing pagi

1. Saat hari dimulai, `OfficeSession` memanggil briefing jika hari itu belum pernah.
2. `AssistantPresenter` menempatkan Bu Ratna di samping kursi Arya, menghadap Arya.
3. `AssistantView` menampilkan satu halaman per `Lanjut`/klik/E. Teks memakai efek ketik.
4. Isi:
   - sapaan harian dari `AssistantDefinition.Greeting(day)`;
   - ringkasan jumlah agenda;
   - agenda pagi dan siang yang dihasilkan dari `ObjectiveSystem`/`DayConfig`;
   - kalimat penutup dari `AssistantDefinition.MorningClosing`.
5. Setelah halaman terakhir, dialog ditutup dan Bu Ratna berjalan ke mejanya lalu duduk.
6. Jam tetap berjalan selama briefing.

### Percakapan lanjutan

1. Interaksi `E` membuka pilihan topik Arya.
2. Topik awal:
   - Apa yang harus saya kerjakan sekarang?
   - Berkas apa yang berikutnya?
   - Jam berapa sekarang?
   - Tidak ada. Saya kembali bekerja.
3. Jawaban Bu Ratna mengembalikan pemain ke daftar topik; opsi keluar selalu ada.
4. Label topik dan kalimat penutup disimpan di `AssistantDefinition`; respons dinamis
   memakai state objective/document/clock.

## UI

- `AssistantView` punya dua mode:
  - **Line**: portrait, nama, role, teks dengan typewriter, tombol Lanjut.
  - **Topics**: nameplate Arya, prompt, tombol pertanyaan.
- `E`/klik pertama menyelesaikan efek ketik; berikutnya lanjut. `Esc` menutup.
- Portrait Bu Ratna tetap memakai RenderTexture yang sudah ada.
- Saat briefing, player input dikunci tetapi jam berjalan.

## Jam

- Hapus `Pause`/`Resume` dari `MeetingSystem`, `InvestigationSystem`, dan alur inspektur
  di `OfficeSession`.
- Perbarui test dan dokumentasi yang masih menyatakan jam berhenti.
- Arrest/ending tetap boleh menghentikan permainan; aturan ini untuk cutscene/dialog/rapat.

## Inspektur Baskara

- Tetap 4 pertanyaan, 3 jawaban.
- Hanya jawaban fatal pada pertanyaan koper yang langsung menangkap.
- Nilai kecurigaan:
  - jawaban jujur: -5;
  - jawaban evasif: +4 (koper +5);
  - jawaban menantang: +8.
- Tulis ulang intro, pertanyaan, jawaban, reaksi, dan penutup di
  `PoliceInspector.yarn` dan `PoliceInspector.asset`.
- Perbaiki sapaan “siang” menjadi “pagi” agar cocok dengan kedatangan pukul 09.00.

## Test

- Update PlayMode untuk menutup briefing pagi sebelum skenario lain.
- Update test jam: inspektur dan rapat tidak lagi `IsPaused`.
- Tambah test briefing/topik jika memungkinkan.
- Jalankan EditMode dan PlayMode.
