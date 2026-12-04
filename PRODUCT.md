# Product

<!-- impeccable:product-schema 1 -->

## Platform

desktop (VB.NET WinForms)

## Users

Sistem ini melayani tiga peran dalam satu aplikasi desktop:

- **Mahasiswa**: Peserta didik (diidentifikasi dengan NIM, terdaftar pada tepat satu **Kelas**) yang mengisi **Evaluasi** kinerja mengajar **Dosen** untuk setiap **Penugasan** di kelasnya pada **Periode EDOM** yang aktif.
- **Dosen**: Tenaga pengajar (diidentifikasi dengan NIP) yang memantau hasil **Evaluasi**, rata-rata nilai empat **Kompetensi**, saran mahasiswa, serta **Klaster Kinerja** pada mata kuliah yang diampu.
- **Admin**: Administrator jurusan yang mengelola data master (**Prodi**, **Kelas**, **Dosen**, **Mahasiswa**, **Mata Kuliah**), mengatur **Periode EDOM** dan **Penugasan**, mengelola **Kuesioner** dan **Pertanyaan**, serta memantau riwayat dan rekapitulasi hasil EDOM.

## Product Purpose

Menyediakan sistem **EDOM (Evaluasi Dosen Oleh Mahasiswa)** per semester untuk Jurusan Teknik Informatika dan Komputer (Prodi TI, TMJ, TMD, dan RKS) guna mengumpulkan penilaian terstruktur dari mahasiswa, mengolah skor kompetensi secara objektif, dan menghasilkan klasifikasi mutu mengajar dosen (**Kurang**, **Cukup**, **Baik**).

## Positioning

Menggabungkan alur operasional evaluasi akademik per **Penugasan** (kombinasi **Kelas**, **Dosen**, **Mata Kuliah**, dan semester) dengan inferensi **logika fuzzy Mamdani** atas empat **Kompetensi** (**Pedagogik**, **Profesional**, **Kepribadian**, **Sosial**) yang terpusat di backend REST API FastAPI.

## Operating Context

- **Antarmuka**: Aplikasi desktop VB.NET WinForms (`PROJECT-PBL-2.vbproj`) dengan form terpisah untuk login (`FormLogin`), Admin (`FormUtamaAdmin`, `FormAdminDashboard`, `FormAdminKelolaEdom`, `FormAdminKelolaPertanyaan`, `FormAdminRiwayatEdom`), Dosen (`HalamanDosen`), dan Mahasiswa (`FormMahasiswaDashboard`, `FormIsiKuesioner`).
- **Gerbang Data**: Seluruh baca-tulis data operasional dari WinForms melewati backend REST API FastAPI (`PROJECT-PBL-2/backend`), sesuai [ADR 0001](docs/adr/0001-fastapi-single-data-gateway.md).
- **Skala Penilaian**: Setiap **Pertanyaan** di dalam **Kuesioner** dinilai dengan skala 1 sampai 5 (`Sangat Kurang`, `Kurang`, `Cukup`, `Baik`, `Sangat Baik`) dan diagregasi menjadi **Skor Kompetensi** (0–100) untuk inferensi fuzzy Mamdani, disertai saran opsional pada setiap **Evaluasi**.

## Capabilities and Constraints

- **Kepatuhan Terminologi**: Seluruh label UI, pesan, dan dokumentasi wajib berbahasa Indonesia serta konsisten menggunakan istilah baku di [GLOSSARY.md](GLOSSARY.md) (misalnya **Prodi**, **Kelas**, **Dosen**, **Mahasiswa**, **Mata Kuliah**, **Periode EDOM**, **Penugasan**, **Kompetensi**, **Kuesioner**, **Pertanyaan**, **Evaluasi**, **Jawaban**, **Klaster Kinerja**) dan menghindari istilah yang dilarang.
- **Arsitektur Data Tunggal**: Akses SQL langsung dari WinForms dan tabel legacy `dbo.edom` dibekukan; validasi, perhitungan fuzzy Mamdani, dan abstraksi database (SQLite, SQL Server, MySQL) ditangani oleh backend FastAPI.
- **Keterbatasan Platform**: Aplikasi berjalan sebagai desktop Windows (WinForms), sehingga fitur browser live-preview web tidak berlaku.

## Brand Commitments

- **Bahasa**: Wajib menggunakan Bahasa Indonesia yang jelas dan formal-akademik sesuai konteks Jurusan Teknik Informatika dan Komputer.
- **Nama & Identitas**: Belum ada aset logo, palet institusi, atau pedoman visual mengikat yang ditetapkan dalam dokumen produk ini (tidak boleh mengarang klaim atau identitas institusi di luar yang tercatat).

## Evidence on Hand

- Kamus domain dan istilah baku: [GLOSSARY.md](GLOSSARY.md)
- Keputusan arsitektur backend, database, dan logika fuzzy: [docs/adr/0001-fastapi-single-data-gateway.md](docs/adr/0001-fastapi-single-data-gateway.md), [docs/adr/0002-dual-database-sqlserver-mysql.md](docs/adr/0002-dual-database-sqlserver-mysql.md), dan [docs/adr/0003-skala-5-normalisasi-100-dan-agregasi-fuzzy.md](docs/adr/0003-skala-5-normalisasi-100-dan-agregasi-fuzzy.md)
- Skema dan data contoh database: [PROJECT-PBL-2/backend/database/db_pbl.sql](PROJECT-PBL-2/backend/database/db_pbl.sql) dan [PROJECT-PBL-2/backend/database/db_pbl_mysql.sql](PROJECT-PBL-2/backend/database/db_pbl_mysql.sql)
- Belum ada bukti visual atau `DESIGN.md` yang terdokumentasi; testimoni, metrik kepuasan, atau klaim eksternal tidak tersedia dan tidak boleh dibuat-buat.

## Product Principles

1. **Konsistensi Domain**: Gunakan istilah resmi `GLOSSARY.md` secara konsisten di seluruh layar **Admin**, **Dosen**, dan **Mahasiswa**.
2. **Kejelasan Peran & Alur Tugas**: Setiap peran melihat alur kerja yang langsung mengarah ke tugas intinya (pengisian **Evaluasi** bagi **Mahasiswa**, pemantauan **Klaster Kinerja** bagi **Dosen**, dan pengelolaan siklus **Periode EDOM** bagi **Admin**).
3. **Integritas Data Terpusat**: UI tetap tipis dan bergantung pada kontrak API FastAPI serta hasil inferensi fuzzy Mamdani tanpa logika bisnis terpisah di klien.
4. **Keterbacaan & Ketertiban Operasional**: Utamakan keterbacaan tabel, formulir kuesioner, dan status periode agar pengguna dapat menyelesaikan tugas akademik dengan cepat dan minim kesalahan.
