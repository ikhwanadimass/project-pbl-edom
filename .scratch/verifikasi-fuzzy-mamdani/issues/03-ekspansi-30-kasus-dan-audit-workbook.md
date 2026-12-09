# 03: Ekspansi Penuh 30 Kasus Uji & Audit Akhir `pengujian_fuzzy.xlsx`

**What to build:** Dosen penguji dan mahasiswa dapat memeriksa seluruh 30 kasus uji terstruktur secara lengkap di dalam `pengujian_fuzzy.xlsx` beserta metrik verifikasi agregat (`% Kecocokan Label`, `% Kecocokan Klaster`, `MAE`, `RMSE`, dan `Selisih Maksimum`) yang terhitung otomatis dari rumus Excel dan teraudit konsisten dengan hasil pengujian otomatis backend.

**Blocked by:** 02: Tracer Bullet `pengujian_fuzzy.xlsx` (81 Aturan & Integral Kontinu pada 3 Kasus Wakil)

**Status:** ready-for-agent

- [x] Seluruh 30 kasus uji (10 tegas, 14 zona tumpang tindih, 6 batas/ekstrem) dari Ticket 01 terisi lengkap pada sheet Perhitungan Detail dan sheet Ringkasan Perbandingan di `pengujian_fuzzy.xlsx`.
- [x] Sheet Ringkasan Perbandingan menghitung otomatis dengan rumus Excel standar untuk semua 30 baris: selisih absolut per kasus, status kecocokan label dan kode **Klaster Kinerja**, `% Kecocokan Label`, `% Kecocokan Klaster`, `MAE`, `RMSE`, dan `Selisih Maksimum`.
- [x] Seluruh tampilan baris dan ringkasan baru tetap mematuhi aturan visual sederhana (warna teks bawaan, latar belakang kuning kontras/tebal hanya pada header dan ringkasan utama).
- [x] Audit otomatis memverifikasi seluruh sel rumus pada `pengujian_fuzzy.xlsx` bebas dari error rumus dan seluruh 30 nilai centroid kontinu, label, kode klaster, serta perbandingan skor aplikasi di workbook konsisten dengan hasil suite pengujian backend.
- [x] Suite pengujian backend lulus sepenuhnya setelah `pengujian_fuzzy.xlsx` selesai dibuat.
- [x] **[Revisi Code Review — Spec (Wajib)]** Tutup berkas di Excel / bersihkan lock file sementara `~$pengujian_fuzzy.xlsx`, lalu regenerasi `pengujian_fuzzy.xlsx` di disk agar memuat seluruh **30 kasus uji** (`K01`–`K30`), bukan versi lama 3 kasus (`K06`, `K15`, `K26`) dari commit `3e58172`.
- [x] **[Revisi Code Review — Spec (Wajib)]** Perluas `test_workbook_pengujian_fuzzy.py` agar uji struktur, 30 kasus, 81 aturan, rumus standar, dan gaya visual juga mengaudit langsung berkas `pengujian_fuzzy.xlsx` di repositori (bukan hanya berkas sementara di `tmp_path`), sehingga workbook yang basi langsung terdeteksi gagal bahkan di lingkungan tanpa Excel COM.
- [x] **[Revisi Code Review — Standards]** Di `test_workbook_pengujian_fuzzy.py`, hindari memanggil ulang `hitung_fuzzy_kontinu(kasus.skor)` dan `hitung_fuzzy(kasus.skor)` pada dua loop terpisah atas `DATASET_30_KASUS` dalam tes yang sama (*Duplicated Code*).
- [x] **[Revisi Code Review — Spec (Wajib)]** Jalankan `pytest` di `PROJECT-PBL-2/backend` dan pastikan 100% test lulus (memperbaiki kegagalan `AssertionError: assert 'K06' == 'K01'` pada `test_evaluasi_excel_live_cocok_dengan_integral_kontinu_dan_aplikasi`).

## Comments

- **2026-12-08 (Code Review):** `pytest` gagal (`1 failed, 81 passed`) karena `docs/pengujian_fuzzy.xlsx` di disk masih berisi 3 kasus wakil (`K06`, `K15`, `K26`) akibat belum diregenerasi (terdeteksi lock file `docs/~$pengujian_fuzzy.xlsx`). Selain itu, audit struktural baru menguji `tmp_path` dan belum mengaudit langsung berkas workbook di repo.
- **2026-12-08 (Resolved):** Lock file `docs/~$pengujian_fuzzy.xlsx` dibersihkan, `docs/pengujian_fuzzy.xlsx` diregenerasi untuk seluruh 30 kasus (`K01`–`K30`), audit berkas repo + deduplikasi referensi diterapkan di commit `b3bcb59`, dan `pytest` lulus 83/83.
