# 02: Tracer Bullet `pengujian_fuzzy.xlsx` (81 Aturan & Integral Kontinu pada 3 Kasus Wakil)

**What to build:** Dosen penguji dapat membuka berkas `pengujian_fuzzy.xlsx` di direktori dokumentasi proyek yang menampilkan struktur lengkap perhitungan Mamdani manual berbasis rumus Excel standar (tanpa makro/VBA), dan langsung menelusuri seluruh tahap — fuzzifikasi empat **Skor Kompetensi**, evaluasi 81 aturan (`MIN`/`MAX`), implikasi dan integrasi kontinu analitik lima segmen, hingga perbandingan terhadap hasil aplikasi — secara tervalidasi pada 3 kasus wakil (1 tegas, 1 zona tumpang tindih, dan 1 batas/ekstrem).

**Blocked by:** 01: Dataset 30 Kasus Uji & Verifikasi Otomatis Integral Kontinu vs. Aplikasi

**Status:** ready-for-agent

- [x] Berkas `pengujian_fuzzy.xlsx` dibuat di direktori dokumentasi proyek melalui generator deterministik tanpa merusak dependensi runtime produksi.
- [x] Workbook memuat sheet Basis 81 Aturan lengkap beserta level masing-masing **Kompetensi** dan konsekuen **Klaster Kinerja**, sheet Perhitungan Detail (fuzzifikasi, evaluasi 81 aturan dengan `MIN`, kekuatan output `Kurang`/`Cukup`/`Baik` dengan `MAX`, serta integrasi kontinu analitik berbasis rumus Excel standar `SMALL`, `MIN`, `MAX`, `SUM`), dan sheet Ringkasan Perbandingan.
- [x] Tiga kasus wakil (1 tegas, 1 tumpang tindih, 1 batas/ekstrem) terisi penuh dengan rumus aktif yang kompatibel dengan Excel dan LibreOffice Calc (tanpa `LET`/`LAMBDA`) serta bebas error rumus (`#NAME?`, `#VALUE!`, `#REF!`, `#DIV/0!`).
- [x] Nilai centroid kontinu, label **Klaster Kinerja**, dan kode klaster dari rumus Excel untuk ketiga kasus wakil cocok persis dengan referensi analitik pada Ticket 01, dan disandingkan dengan keluaran aplikasi beserta selisihnya.
- [x] Tampilan workbook sederhana: warna teks tetap bawaan (hitam/default), tanpa pewarnaan berlebihan, hanya menggunakan latar belakang kuning kontras/tebal pada header tabel dan sel ringkasan penting, serta tidak menyertakan sheet ground-truth pakar.
- [x] **[Revisi Code Review — Standards]** Pada `PROJECT-PBL-2/backend/scripts/generate_pengujian_fuzzy.py`, ekstrak duplikasi loop & styling blok `Sub-Luas`/`Luas` dan `Sub-Momen`/`Momen` di `_bangun_segmen_transisi` menjadi satu helper bersama.
- [x] **[Revisi Code Review — Standards]** Ekstrak 3 rumus `IF` berjenjang pemetaan `"Kurang"`/`"Cukup"`/`"Baik"` ke referensi sel menjadi satu helper pembuat rumus lookup (*Repeated Switches*).
- [x] **[Revisi Code Review — Standards]** Ubah `summary_specs` (tuple 7 elemen) menjadi `@dataclass` kecil yang eksplisit (*Primitive Obsession*), dan bundel parameter berulang pada `_bangun_segmen_datar` / `_bangun_segmen_transisi` ke dalam dataclass spesifikasi segmen (*Data Clumps*).
- [x] **[Revisi Code Review — Spec]** Pastikan lokasi keluaran berkas workbook selaras dengan kesepakatan proyek (`PROJECT-PBL-2/docs/pengujian_fuzzy.xlsx` bila mengikuti Q9, atau `docs/pengujian_fuzzy.xlsx` secara konsisten di generator dan test) dan bebas dari lock file sementara `~$pengujian_fuzzy.xlsx`.

## Comments

- **2026-12-08 (Code Review):** Rumus integral kontinu 5 segmen, `MIN`/`MAX` 81 aturan, kompatibilitas tanpa `LET`/`LAMBDA`, dan styling kuning kontras sudah sesuai spec. Perlu refactor 4 *baseline smells* di `generate_pengujian_fuzzy.py` dan penyesuaian lokasi output workbook.
- **2026-12-08 (Resolved):** Semua revisi diimplementasikan di commit `b3bcb59` (`_bangun_blok_sub_integral`, `_tulis_baris_segmen`, `_rumus_lookup_label`, `SummaryRowSpec`, `SegmenSpec`), output konsisten di `docs/pengujian_fuzzy.xlsx` tanpa lock file, dan `pytest` lulus 83/83.
