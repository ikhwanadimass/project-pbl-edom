# 01: Dataset 30 Kasus Uji & Verifikasi Otomatis Integral Kontinu vs. Aplikasi

**What to build:** Pengembang dan dosen penguji dapat menjalankan pengujian otomatis di backend untuk memverifikasi 30 kasus uji sintetis terstruktur pada empat **Skor Kompetensi** (**Pedagogik**, **Profesional**, **Kepribadian**, **Sosial**), membandingkan keluaran antarmuka publik perhitungan fuzzy (`skor_fuzzy`, label dan kode **Klaster Kinerja**) terhadap referensi centroid integral kontinu eksak tanpa mengubah mesin inferensi produksi (201 titik diskret dan 81 aturan tetap utuh).

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [x] Tersedia kumpulan 30 kasus uji deterministik yang mencakup 10 kasus tegas (1 aturan aktif, termasuk skenario campuran), 14 kasus zona tumpang tindih (`40–55` dan `65–80`), dan 6 kasus batas/ekstrem (`0`, `40`, `55`, `65`, `80`, `100`).
- [x] Tersedia kalkulator referensi integral kontinu analitik di sisi pengujian yang menghitung luas, momen pertama, centroid eksak, serta label dan kode **Klaster Kinerja** pada lima segmen domain (`[0, 40]`, `[40, 55]`, `[55, 65]`, `[65, 80]`, `[80, 100]`).
- [x] Suite pengujian backend memanggil seam publik `hitung_fuzzy` untuk seluruh 30 kasus uji dan memastikan label serta kode **Klaster Kinerja** cocok 100% dengan hasil integral kontinu eksak.
- [x] Suite pengujian memverifikasi selisih numerik `skor_fuzzy` (selisih absolut per kasus, MAE, RMSE, dan selisih maksimum) berada dalam batas toleransi diskretisasi 201 titik yang ditetapkan.
- [x] Seluruh pengujian backend yang sudah ada sebelumnya tetap lulus tanpa mengubah perilaku atau konfigurasi mesin inferensi produksi.
- [x] **[Revisi Code Review — Standards]** Pada `PROJECT-PBL-2/backend/tests/fuzzy_verifikasi_ref.py`, hilangkan duplikasi definisi `KOMPETENSI`, `LABELS`, `KLASTER_KODE`, `HIMPUNAN`, dan `_konsekuen()` dengan mengimpor dari `app.fuzzy.edom_config` (atau dokumentasikan secara eksplisit sebagai *oracle* independen bila memang sengaja dipisah).
- [x] **[Revisi Code Review — Standards]** Ubah tipe field `kategori` pada `KasusUji` dari `str` bebas menjadi `Literal["tegas", "tumpang_tindih", "batas"]` (atau `Enum`).

## Comments

- **2026-12-08 (Code Review):** Tidak ada pelanggaran standar keras (`GLOSSARY.md` & ADR-0003 terpenuhi). Perlu perbaikan ringan untuk *baseline smells* (*Duplicated Code* dan *Primitive Obsession*) di `fuzzy_verifikasi_ref.py`.
