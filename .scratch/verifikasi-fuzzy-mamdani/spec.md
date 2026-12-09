# Verifikasi Perhitungan Fuzzy Mamdani (30 Kasus Uji & Integral Kontinu Excel)

Status: ready-for-agent

## Problem Statement

Saat ini repositori sudah memiliki mesin inferensi fuzzy Mamdani diskret (201 titik pada domain `0–100`) beserta unit test untuk properti matematis dasar, tetapi belum memiliki bukti verifikasi tertulis maupun pengujian otomatis yang membandingkan keluaran aplikasi terhadap perhitungan manual Mamdani berbasis integral kontinu eksak. Untuk kebutuhan audit akademik dan evaluasi PBL, mahasiswa dan dosen pembimbing memerlukan pembuktian bahwa seluruh tahapan perhitungan — fuzzifikasi, evaluasi 81 aturan, implikasi, agregasi, defuzzifikasi centroid, serta penetapan **Klaster Kinerja** — pada aplikasi berjalan konsisten dengan perhitungan teoretis di Excel pada sampel kasus uji yang representatif (termasuk zona tumpang tindih antar himpunan).

## Solution

Menyediakan dua artefak verifikasi yang saling selaras tanpa mengubah logika mesin fuzzy produksi:

1. **Workbook Excel verifikasi (`pengujian_fuzzy.xlsx`)** di direktori dokumentasi proyek yang memuat **30 kasus uji sintetis terstruktur** (10 kasus tegas, 14 kasus zona tumpang tindih, dan 6 kasus batas/ekstrem) beserta seluruh langkah perhitungan Mamdani menggunakan **rumus Excel murni** (tanpa makro/VBA) dan metode **integral kontinu eksak** untuk centroid, lalu membandingkannya dengan keluaran aplikasi (`skor_fuzzy`, label dan kode **Klaster Kinerja**) melalui metrik kecocokan label/klaster, selisih absolut, MAE, RMSE, dan selisih maksimum. Tampilan dibuat sederhana tanpa mengubah warna teks bawaan, hanya menggunakan warna latar belakang kuning kontras/tebal pada header dan sel ringkasan penting.
2. **Pengujian otomatis backend (`pytest`)** yang menjalankan 30 kasus uji yang sama melalui antarmuka publik perhitungan fuzzy, mencocokkannya dengan nilai integral kontinu eksak, serta memastikan kecocokan **Klaster Kinerja** 100% dan selisih numerik `skor_fuzzy` berada dalam batas toleransi diskretisasi.

## User Stories

1. As a mahasiswa pengembang, I want a structured set of 30 test cases covering crisp, overlap, and boundary inputs across all four **Kompetensi**, so that every inference stage of the fuzzy engine is exercised thoroughly.
2. As a dosen penguji, I want all 81 rules of the fuzzy system to remain intact during testing, so that no input combination falls into an uncovered gap without active rules.
3. As a dosen penguji, I want to see the step-by-step fuzzification values for **Pedagogik**, **Profesional**, **Kepribadian**, and **Sosial** in Excel, so that I can verify the trapezoidal membership degrees against the `0–100` **Skor Kompetensi** scale.
4. As a dosen penguji, I want each of the 81 rules to be evaluated explicitly using standard Excel formulas (`MIN` for `AND` antecedents and `MAX` per consequent), so that I can click any cell and trace why specific rules fire.
5. As a dosen penguji, I want the Excel workbook to compute the output centroid using an exact continuous analytical integral across the five piecewise segments (`[0, 40]`, `[40, 55]`, `[55, 65]`, `[65, 80]`, `[80, 100]`), so that the manual reference reflects true continuous Mamdani integration without macro dependencies.
6. As a mahasiswa pengembang, I want the continuous centroid formula in Excel to break down overlapping slopes at exact clipping and intersection points, so that the calculated area and first moment match analytical calculus without discretization error.
7. As a dosen penguji, I want the Excel workbook to derive the final **Klaster Kinerja** label (`Kurang`, `Cukup`, `Baik`) and cluster code (`1`, `3`, `4`) from the continuous centroid's membership degrees, so that classification equivalence with the application is transparent.
8. As a mahasiswa pengembang, I want a side-by-side comparison table in `pengujian_fuzzy.xlsx` showing Excel continuous results versus application discrete results, so that any discrepancy between continuous theory and 201-point discretization is immediately visible.
9. As a dosen penguji, I want summary verification metrics (`% Kecocokan Label`, `% Kecocokan Klaster`, `MAE`, `RMSE`, and `Selisih Maksimum`) calculated automatically in Excel, so that I can assess numerical fidelity at a glance.
10. As a dosen penguji, I want `pengujian_fuzzy.xlsx` to use a clean, minimal visual layout with default text color and bold/high-contrast yellow background fills only on headers and key summary cells, so that the spreadsheet remains readable and easy to inspect or print.
11. As a mahasiswa pengembang, I want an automated verification test in the backend test suite running the exact same 30 test cases, so that future changes to fuzzy configuration or inference never silently break agreement with the continuous Excel reference.
12. As a mahasiswa pengembang, I want the automated test to assert 100% match on **Klaster Kinerja** label and code and enforce a strict discretization tolerance on `skor_fuzzy`, so that CI catches regressions while allowing expected sub-step differences between 201-point and continuous integration.
13. As a maintainer, I want the production Mamdani inference engine (201 discrete points, 81 rules, Ruspini partition on `0–100`) to remain unmodified, so that existing behavior for **Dosen** and **Penugasan** reports stays consistent with accepted architectural decisions.
14. As a mahasiswa pengembang, I want the verification spreadsheet stored in the project documentation directory under the exact name `pengujian_fuzzy.xlsx`, so that team members and lecturers can locate it easily alongside existing project documentation.

## Implementation Decisions

- **Pertahankan mesin produksi apa adanya**: Mesin inferensi fuzzy Mamdani (diskret 201 titik pada domain `0–100`) dan konfigurasi EDOM (4 variabel input **Kompetensi**, 3 term linguistik **Klaster Kinerja** `Kurang`/`Cukup`/`Baik` dengan kode `1`/`3`/`4`, kurva trapesium partisi Ruspini, dan basis lengkap 81 aturan) tidak diubah.
- **Komposisi 30 kasus uji sintetis terstruktur**: Sampel uji dibagi secara deterministik menjadi 10 kasus tegas (hanya 1 aturan aktif, termasuk kasus campuran seperti 3 `Baik` + 1 `Kurang` dan 2 `Baik` + 2 `Kurang`), 14 kasus zona tumpang tindih (`40–55` dan `65–80` di mana 2 hingga 16 aturan aktif bersamaan untuk menguji operator `min` dan `max`), serta 6 kasus batas/ekstrem (`0`, `40`, `55`, `65`, `80`, `100`).
- **Arsitektur `pengujian_fuzzy.xlsx` dengan rumus Excel murni**:
  - Tidak menggunakan makro/VBA maupun referensi eksternal.
  - Menyediakan sheet basis aturan (seluruh 81 aturan beserta bobot level dan konsekuennya), sheet perhitungan detail per kasus (fuzzifikasi 4 **Kompetensi**, evaluasi 81 aturan dengan `MIN`, kekuatan maksimum per output `Kurang`/`Cukup`/`Baik` dengan `MAX`, serta integrasi kontinu analitik), dan sheet ringkasan perbandingan Excel vs. Aplikasi.
  - Tidak menyertakan sheet atau kolom ground-truth/pakar (confusion matrix akurasi pakar di luar cakupan verifikasi rumus ini).
- **Metode integral kontinu eksak di Excel**:
  - Kurva agregasi output bersifat linear sepotong-sepotong pada 5 rentang domain: `[0, 40]`, `[40, 55]`, `[55, 65]`, `[65, 80]`, dan `[80, 100]`.
  - Rentang datar (`[0, 40]`, `[55, 65]`, `[80, 100]`) diintegralkan langsung sebagai persegi panjang dengan tinggi kekuatan output masing-masing.
  - Rentang transisi (`[40, 55]` dan `[65, 80]`) dipecah pada seluruh titik potong potensial (titik potong kurva kiri, titik potong kurva kanan, titik tengah simetri, serta perpotongan garis miring dengan batas ketinggian lawan), diurutkan dengan `SMALL`, dievaluasi nilai fungsi maksimumnya di tiap titik batas, lalu dijumlahkan luas $\frac{y_a + y_b}{2}(b - a)$ dan momen $\frac{b - a}{6}(y_a(2a + b) + y_b(a + 2b))$ untuk memperoleh centroid kontinu eksak $\frac{\text{Total Momen}}{\text{Total Luas}}$.
- **Konvensi visual workbook**: Tata letak sederhana tanpa pewarnaan berlebihan; seluruh teks tetap memakai warna bawaan (hitam/default); hanya menggunakan latar belakang kuning kontras/tebal pada baris header tabel dan sel ringkasan hasil/metrik utama.
- **Seam pengujian tunggal di backend**: Pengujian otomatis berinteraksi melalui antarmuka publik perhitungan fuzzy tingkat tinggi (yang menerima peta 4 **Skor Kompetensi** dan mengembalikan `skor_fuzzy`, **Klaster Kinerja**, dan derajat keanggotaan) serta membandingkannya terhadap fungsi hitung integral kontinu analitik di sisi test untuk 30 kasus uji yang sama.
- **Kriteria lulus verifikasi**: Kecocokan label dan kode **Klaster Kinerja** wajib 100% antara hasil kontinu Excel dan hasil diskret 201 titik aplikasi; selisih numerik `skor_fuzzy` dilaporkan melalui selisih absolut, MAE, RMSE, dan selisih maksimum dengan batas toleransi diskretisasi (maksimal $\le 0.5$ atau $\le 1.0$ sesuai batas empiris metode diskret 201 titik).

## Testing Decisions

- **Prinsip pengujian perilaku eksternal**: Test hanya menguji perilaku keluaran eksternal dari seam publik perhitungan fuzzy berdasarkan empat **Skor Kompetensi** masukannya — bukan menguji fungsi internal atau struktur data privat mesin inferensi — sehingga implementasi internal tetap bebas direfaktor selama kontrak matematis dan hasilnya terjaga.
- **Seam yang diuji**:
  - Seam utama: fungsi publik perhitungan skor & **Klaster Kinerja** fuzzy pada modul konfigurasi fuzzy EDOM (yang menjadi sumber kebenaran bersama bagi endpoint API `/fuzzy/hitung` maupun agregasi hasil **Dosen**).
  - Tidak perlu menduplikasi pengujian 30 kasus di lapisan HTTP maupun lapisan database **Penugasan**, karena endpoint API dan agregasi responden sudah memiliki cakupan integrasi tersendiri.
- **Prior art di codebase**: Mengikuti pola pengujian parametrik dan properti yang sudah ada pada suite unit test fuzzy backend saat ini (yang menguji bentuk kurva, partisi domain `0–100`, kelengkapan 81 aturan, monotonitas **Klaster Kinerja**, kasus campuran, dan trace detail), diperluas dengan kasus uji verifikasi 30 skenario terhadap perhitungan integral kontinu analitik serta konsistensi terhadap isi workbook Excel.

## Out of Scope

- Mengubah mesin inferensi produksi dari diskret 201 titik menjadi integral kontinu atau mengubah parameter kurva trapesium dan 81 aturan yang telah ditetapkan pada ADR terkait.
- Pengumpulan data kuesioner lapangan riil atau pelabelan pakar (*ground truth*) untuk menghitung *confusion matrix* akurasi model terhadap penilaian subjektif manusia.
- Penambahan endpoint baru atau perubahan tampilan antarmuka pengguna (VB.NET maupun web).

## Further Notes

- Jika di kemudian hari diperlukan validasi akurasi empiris terhadap penilaian pakar/dosen (terpisah dari verifikasi rumus Mamdani ini), dataset berlabel pakar dapat ditambahkan sebagai upaya terpisah tanpa mengubah struktur verifikasi rumus pada `pengujian_fuzzy.xlsx`.
- Pastikan seluruh rumus Excel kompatibel dengan Microsoft Excel standar dan LibreOffice Calc (hindari fungsi khusus versi terbaru seperti `LET` atau `LAMBDA` agar tidak memicu `#NAME?` saat dibuka di komputer dosen).
