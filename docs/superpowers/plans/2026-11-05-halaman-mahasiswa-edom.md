# Halaman Mahasiswa EDOM Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Membangun seluruh antarmuka dan alur kerja (workflow) untuk pengguna Mahasiswa pada aplikasi desktop EDOM (Evaluasi Dosen Oleh Mahasiswa), mencakup dashboard status pengisian kuesioner, formulir pengisian 27 butir kuesioner 4 kompetensi, dan riwayat (review) hasil evaluasi yang telah diisi.

**Architecture:** Menggunakan arsitektur Windows Forms berbasis modul/service terpisah. Lapisan data (`DatabaseHelper` / `EdomRepository`) menangani interaksi SQL Server untuk mengambil daftar kelas/dosen mahasiswa dan menyimpan 27 butir respons kuesioner. Dua form utama disediakan: `FormMahasiswaDashboard` (daftar dosen & status pengisian per semester) dan `FormIsiKuesioner` (antarmuka formulir interaktif 27 butir yang mendukung mode Input dan mode Read-Only/Review).

**Tech Stack:** VB.NET, .NET Framework 4.7.2, Windows Forms, ADO.NET (`System.Data.SqlClient`), Microsoft SQL Server.

**Spec:** Dokumen Rencana PBL Kelompok Ceteerelceplusvi (Teknik Informatika 3C), Halaman 1-5 (Fitur Mahasiswa & 27 Butir Pertanyaan Evaluasi Dosen).

## Global Constraints

- Platform: Windows Forms (.NET Framework 4.7.2), VB.NET.
- Database: Microsoft SQL Server (`Data Source=DESKTOP-LVD5H57\SQLEXPRESS;Initial Catalog=db_pbl;Integrated Security=True`).
- Skala Penilaian Kuesioner: Skala Likert 1-4 (1: Kurang, 2: Cukup, 3: Baik, 4: Sangat Baik).
- Instrumen Kuesioner: Terdiri dari 27 butir terbagi dalam 4 kategori (Profesional: 8 butir, Pedagogik: 9 butir, Kepribadian: 6 butir, Sosial: 4 butir).
- Akses dan Keamanan: Mahasiswa hanya dapat mengisi kuesioner jika akses kuesioner semester tersebut berstatus aktif/terbuka. Mahasiswa tidak dapat mengubah kuesioner yang sudah di-submit (hanya dapat melihat review).

## Review Focus

1. **Pengisian Kuesioner Tidak Lengkap**: Mahasiswa mencoba menekan tombol "Simpan/Kirim" padahal masih ada butir pertanyaan yang belum dipilih nilainya -> Sistem harus menolak submit dan menyorot butir yang belum terisi.
2. **Kuesioner Sudah Terisi (Double Submit)**: Mahasiswa mencoba mengisi ulang dosen yang sudah berstatus "Sudah Diisi" -> Tombol pada tabel otomatis berubah menjadi "Lihat Riwayat" dan membuka form dalam mode Read-Only.
3. **Akses EDOM Ditutup**: Admin menutup periode EDOM untuk semester berjalan -> Mahasiswa tidak dapat membuka form pengisian kuesioner, hanya dapat melihat daftar dan riwayat.
4. **Perubahan Filter Semester/Tahun Ajaran**: Mahasiswa memilih semester lampau pada ComboBox -> Tabel daftar dosen harus langsung me-refresh data sesuai riwayat semester yang dipilih.
5. **Gagal Koneksi Database saat Submit**: Gangguan koneksi SQL Server di tengah-tengah penyimpanan 27 butir respons -> Sistem menggunakan SqlTransaction agar rollback aman dan tidak terjadi data parsial.

---

### Task 1: Skema Database & Model Data untuk EDOM Mahasiswa

**Files:**
- Create: `database/schema_edom.sql`
- Create: `PROJECT-PBL-2/Models/EdomModels.vb`
- Test: `PROJECT-PBL-2/Tests/TestDatabaseConnection.vb`

**Interfaces:**
- Consumes: None (Fondasi skema database SQL Server)
- Produces: 
  - `EdomModels.DosenAssignmentItem`: properties `IdJadwal As Integer`, `KodeMatkul As String`, `NamaMatkul As String`, `NipDosen As String`, `NamaDosen As String`, `SudahDiisi As Boolean`
  - `EdomModels.PertanyaanItem`: properties `IdPertanyaan As Integer`, `Kategori As String`, `TeksPertanyaan As String`, `NomorUrut As Integer`
  - `EdomModels.JawabanItem`: properties `IdPertanyaan As Integer`, `Skor As Integer`

- [ ] **Step 1: Tulis skrip DDL SQL untuk tabel penugasan, pertanyaan, dan respons kuesioner**

Buat file `database/schema_edom.sql` yang mendefinisikan tabel:
- `kategori_kompetensi` (id, nama_kategori)
- `pertanyaan_edom` (id, id_kategori, teks_pertanyaan, no_urut)
- `jadwal_edom` / penugasan (id, id_semester, id_kelas, id_matkul, nip_dosen, status_aktif)
- `jawaban_edom_header` (id, nim, id_jadwal, tanggal_isi, saran)
- `jawaban_edom_detail` (id_header, id_pertanyaan, skor)
Serta script seed untuk 27 butir pertanyaan sesuai dokumen perencanaan (Halaman 4 & 5).

- [ ] **Step 2: Buat model data kelas di `PROJECT-PBL-2/Models/EdomModels.vb`**

Implementasikan class model `DosenAssignmentItem`, `PertanyaanItem`, `JawabanItem`, dan `EdomHeaderItem` di `PROJECT-PBL-2/Models/EdomModels.vb`.

- [ ] **Step 3: Uji integritas model dan koneksi database**

Buat helper pengujian cepat `TestDatabaseConnection.vb` untuk memastikan model dapat diinstansiasi dan koneksi ADO.NET mengembalikan data pertanyaan.

- [ ] **Step 4: Commit perubahan Task 1**

```bash
git add database/schema_edom.sql PROJECT-PBL-2/Models/EdomModels.vb
git commit -m "feat(database): define EDOM schema, seed 27 questions, and data models"
```

---

### Task 2: Service Repository untuk Data Mahasiswa & Kuesioner

**Files:**
- Create: `PROJECT-PBL-2/Services/EdomRepository.vb`
- Modify: `PROJECT-PBL-2/PROJECT-PBL-2.vbproj`

**Interfaces:**
- Consumes: `EdomModels`, SQL Server connection string
- Produces:
  - `EdomRepository.GetSemesterList() As DataTable`
  - `EdomRepository.GetDosenByMahasiswa(nim As String, idSemester As Integer) As List(Of DosenAssignmentItem)`
  - `EdomRepository.GetPertanyaanEdom() As List(Of PertanyaanItem)`
  - `EdomRepository.GetJawabanByAssignment(nim As String, idJadwal As Integer) As Tuple(Of List(Of JawabanItem), String)`
  - `EdomRepository.SimpanJawabanEdom(nim As String, idJadwal As Integer, jawaban As List(Of JawabanItem), saran As String) As Boolean`

- [ ] **Step 1: Tulis class `EdomRepository` dengan pemanggilan ADO.NET yang parameterized**

Implementasikan seluruh method query dan transaksi penyimpanan menggunakan `SqlConnection`, `SqlCommand`, `SqlTransaction`, dan `SqlDataReader` dengan parameterisasi query (`@nim`, `@idJadwal`, dst.) untuk mencegah SQL injection.

- [ ] **Step 2: Tambahkan validasi rollback pada `SimpanJawabanEdom`**

Pastikan jika penyimpanan salah satu dari 27 butir jawaban gagal, seluruh transaksi di-rollback secara atomik dan mengembalikan `False`.

- [ ] **Step 3: Verifikasi build project**

Jalankan MSBuild / compile untuk memastikan kode repository bebas syntax error dan terdaftar di file project.

- [ ] **Step 4: Commit perubahan Task 2**

```bash
git add PROJECT-PBL-2/Services/EdomRepository.vb PROJECT-PBL-2/PROJECT-PBL-2.vbproj
git commit -m "feat(service): add EdomRepository with transaction support"
```

---

### Task 3: Form Dashboard Mahasiswa (`FormMahasiswaDashboard`)

**Files:**
- Create: `PROJECT-PBL-2/Views/FormMahasiswaDashboard.vb`
- Create: `PROJECT-PBL-2/Views/FormMahasiswaDashboard.Designer.vb`
- Create: `PROJECT-PBL-2/Views/FormMahasiswaDashboard.resx`
- Modify: `PROJECT-PBL-2/FormLogin.vb` (integrasikan redirect login untuk role Mahasiswa)

**Interfaces:**
- Consumes: `EdomRepository.GetSemesterList()`, `EdomRepository.GetDosenByMahasiswa()`, data session mahasiswa (`nim`, `nama`)
- Produces: Menampilkan ringkasan status pengisian kuesioner dan daftar dosen pengampu di DataGridView. Membuka `FormIsiKuesioner` saat tombol aksi diklik.

- [ ] **Step 1: Desain layout `FormMahasiswaDashboard` di Designer**

Tambahkan komponen:
- Header Card: Label Selamat Datang `[Nama Mahasiswa] ([NIM])`, Label Prodi & Kelas, Tombol Logout.
- Filter Section: ComboBox Semester / Tahun Ajaran.
- Banner Status: ProgressBar dan Label Progress (misal: "3 / 6 Dosen Selesai Dievaluasi - 50%").
- DataGridView (`dgvDosen`):
  - Kolom: Nomor, Kode Matkul, Nama Mata Kuliah, Dosen Pengampu, Status ("Belum Diisi" / "Sudah Diisi").
  - Kolom DataGridViewButtonColumn ("Aksi"): Berlabel "Isi Kuesioner" jika belum diisi (warna hijau/biru), atau "Lihat Review" jika sudah diisi (warna abu-abu/kuning).

- [ ] **Step 2: Implementasikan logic event di `FormMahasiswaDashboard.vb`**

- `Form_Load`: Muat data semester dan otomatis pilih semester aktif terbaru.
- `cboSemester_SelectedIndexChanged`: Refresh `dgvDosen` sesuai semester yang dipilih.
- `dgvDosen_CellContentClick`: Jika kolom aksi diklik, buka `FormIsiKuesioner` dengan mengirim parameter `idJadwal`, data dosen/matkul, dan mode (`ModeIsi` atau `ModeReview`).
- `RefreshDashboard()`: Fungsi untuk memperbarui tampilan setelah pengisian kuesioner selesai.

- [ ] **Step 3: Hubungkan login sukses di `FormLogin.vb` ke `FormMahasiswaDashboard`**

Perbarui event login agar setelah validasi user mahasiswa berhasil, sistem membuka `FormMahasiswaDashboard` dan menyembunyikan form login.

- [ ] **Step 4: Commit perubahan Task 3**

```bash
git add PROJECT-PBL-2/Views/FormMahasiswaDashboard* PROJECT-PBL-2/FormLogin.vb
git commit -m "feat(ui): implement FormMahasiswaDashboard with status and course list"
```

---

### Task 4: Form Kuesioner EDOM 27 Butir (`FormIsiKuesioner`)

**Files:**
- Create: `PROJECT-PBL-2/Views/FormIsiKuesioner.vb`
- Create: `PROJECT-PBL-2/Views/FormIsiKuesioner.Designer.vb`
- Create: `PROJECT-PBL-2/Views/FormIsiKuesioner.resx`
- Create: `PROJECT-PBL-2/Controls/ItemPertanyaanControl.vb` (UserControl untuk 1 butir pertanyaan + RadioButton 1-4)

**Interfaces:**
- Consumes: `EdomRepository.GetPertanyaanEdom()`, `EdomRepository.SimpanJawabanEdom()`, `EdomRepository.GetJawabanByAssignment()`
- Produces: Form input dan review kuesioner 27 butir. Mengembalikan dialog result `OK` jika kuesioner berhasil disimpan.

- [ ] **Step 1: Buat `ItemPertanyaanControl` sebagai komponen butir kuesioner yang dapat digunakan ulang**

Komponen berisi:
- Label nomor dan teks pertanyaan.
- 4 buah `RadioButton` berskala 1 (Kurang), 2 (Cukup), 3 (Baik), 4 (Sangat Baik).
- Property `SelectedScore As Integer` (mengembalikan 0 jika belum dipilih, atau nilai 1..4).
- Method `SetReadOnly(isReadOnly As Boolean)` untuk menonaktifkan radio button saat mode review.
- Method `SetScore(score As Integer)` untuk menampilkan nilai yang tersimpan saat mode review.

- [ ] **Step 2: Desain layout `FormIsiKuesioner`**

- Panel Header: Info Nama Dosen, Mata Kuliah, Semester, dan Kelas.
- TabControl atau Scrollable FlowLayoutPanel yang mengelompokkan 27 pertanyaan ke dalam 4 kategori:
  1. Kompetensi Profesional (8 pertanyaan)
  2. Kompetensi Pedagogik (9 pertanyaan)
  3. Kompetensi Kepribadian (6 pertanyaan)
  4. Kompetensi Sosial (4 pertanyaan)
- Section Saran: `TextBox` Multiline untuk kritik & masukan konstruktif.
- Panel Bawah: Tombol "Batal/Kembali" dan Tombol "Simpan Evaluasi".

- [ ] **Step 3: Implementasikan validasi & logika submit kuesioner**

- Validasi: Saat tombol "Simpan Evaluasi" ditekan, iterasi seluruh 27 kontrol butir pertanyaan. Jika ada yang nilainya 0 (belum dipilih), tampilkan pesan peringatan dan arahkan fokus/scroll ke pertanyaan tersebut.
- Simpan: Panggil `EdomRepository.SimpanJawabanEdom(...)` di dalam blok `Try...Catch`. Tampilkan pesan sukses dan tutup form dengan `DialogResult = DialogResult.OK`.
- Mode Review: Jika form dibuka dalam mode review, muat nilai jawaban yang tersimpan dari `EdomRepository.GetJawabanByAssignment(...)`, set seluruh kontrol ke mode read-only, sembunyikan tombol Simpan, dan hanya tampilkan tombol "Kembali".

- [ ] **Step 4: Commit perubahan Task 4**

```bash
git add PROJECT-PBL-2/Views/FormIsiKuesioner* PROJECT-PBL-2/Controls/ItemPertanyaanControl*
git commit -m "feat(ui): implement 27-item questionnaire form with validation and review mode"
```

---

### Task 5: Pengujian Terintegrasi & Verifikasi Alur Mahasiswa

**Files:**
- Modify: `PROJECT-PBL-2/Views/FormMahasiswaDashboard.vb` (perbaikan styling & error handling)
- Modify: `PROJECT-PBL-2/Views/FormIsiKuesioner.vb` (penyempurnaan feedback interaktif)

**Interfaces:**
- Consumes: Seluruh alur Login -> Dashboard Mahasiswa -> Pengisian Kuesioner -> Review Hasil
- Produces: Pengujian end-to-end terverifikasi

- [ ] **Step 1: Uji skenario mahasiswa baru login dan melihat daftar mata kuliah**

Verifikasi:
- Tabel menampilkan seluruh dosen sesuai semester yang dipilih.
- Status awal seluruh dosen adalah "Belum Diisi".
- Progress bar menunjukkan 0%.

- [ ] **Step 2: Uji validasi kelengkapan isian 27 butir pertanyaan**

Verifikasi:
- Klik tombol "Simpan" saat hanya 20 butir terisi -> Muncul pesan peringatan jelas, data tidak tersimpan.
- Isi seluruh 27 butir -> Data tersimpan sukses ke database SQL Server.

- [ ] **Step 3: Uji pembaruan status dan mode review**

Verifikasi:
- Setelah simpan, kuesioner dosen tersebut otomatis berubah status menjadi "Sudah Diisi".
- Tombol aksi berubah menjadi "Lihat Review".
- Klik "Lihat Review" membuka form kuesioner dengan nilai yang persis tersimpan sebelumnya dan semua kontrol terkunci (tidak bisa diedit).

- [ ] **Step 4: Commit perubahan Task 5**

```bash
git add PROJECT-PBL-2/Views/
git commit -m "test(e2e): verify student dashboard, questionnaire submission, and review flow"
```

