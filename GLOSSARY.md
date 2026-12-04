# EDOM (Evaluasi Dosen Oleh Mahasiswa)

Sistem evaluasi kinerja mengajar **Dosen** oleh **Mahasiswa** per semester untuk Jurusan Teknik Informatika dan Komputer, dengan klasifikasi hasil berbasis logika fuzzy Mamdani.

## Akademik & Aktor

**Prodi**:
Program studi di lingkungan jurusan (TI, TMJ, TMD, dan RKS) yang membawahi beberapa **Kelas**.
_Avoid_: Jurusan, departemen

**Kelas**:
Rombongan belajar dalam satu **Prodi** dan tingkat semester (misalnya `TI-3C`) tempat sekelompok **Mahasiswa** terdaftar.
_Avoid_: Rombel, grup kelas

**Dosen**:
Tenaga pengajar yang diidentifikasi dengan NIP dan mengampu satu atau lebih **Mata Kuliah** pada suatu **Penugasan**.
_Avoid_: Pengampu, pengajar

**Mahasiswa**:
Peserta didik yang diidentifikasi dengan NIM, terdaftar pada tepat satu **Kelas**, dan berhak mengisi **Evaluasi** untuk setiap **Penugasan** di kelasnya.
_Avoid_: Responden, user mahasiswa

**Mata Kuliah**:
Satuan pembelajaran yang diajarkan oleh **Dosen** kepada satu **Kelas** dalam suatu semester.
_Avoid_: Matkul, MK

## Pengaturan & Penugasan

**Periode EDOM**:
Rentang waktu resmi pengisian **Evaluasi** pada satu semester akademik, beserta status buka atau tutup akses pengisian yang ditetapkan administrator.
_Avoid_: Tahun akademik, jadwal kuisioner

**Penugasan**:
Kombinasi unik antara **Kelas**, **Dosen**, **Mata Kuliah**, dan semester yang menjadi objek penilaian dalam satu **Periode EDOM**.
_Avoid_: Paket EDOM, paket kuisioner

## Instrumen & Penilaian

**Kompetensi**:
Salah satu dari empat dimensi penilaian kinerja mengajar (**Pedagogik**, **Profesional**, **Kepribadian**, dan **Sosial**) yang menjadi aspek pengelompokan **Pertanyaan** dan variabel penilaian.
_Avoid_: Kategori, aspek penilaian, unsur penilaian

**Kuesioner**:
Himpunan **Pertanyaan** terstruktur per **Kompetensi** yang berlaku untuk seluruh **Penugasan** pada satu semester.
_Avoid_: Kuisioner, angket, form pertanyaan

**Pertanyaan**:
Satu butir pernyataan penilaian di dalam **Kuesioner** yang termasuk ke dalam tepat satu **Kompetensi** dan dinilai dengan skala 1 sampai 5 (`Sangat Kurang`, `Kurang`, `Cukup`, `Baik`, `Sangat Baik`).
_Avoid_: Soal, butir kuisioner

**Evaluasi**:
Satu pengajuan penilaian yang dikirim oleh satu **Mahasiswa** untuk satu **Penugasan**, berisi himpunan **Jawaban** lengkap dan saran opsional.
_Avoid_: Review, submission, isian

**Jawaban**:
Nilai skala 1 sampai 5 yang diberikan **Mahasiswa** terhadap satu **Pertanyaan** di dalam sebuah **Evaluasi**.
_Avoid_: Skor butir, rating

**Skor Kompetensi**:
Nilai agregat berskala 0 sampai 100 dari himpunan **Jawaban** pada satu **Kompetensi** yang menjadi masukan penilaian mutu mengajar.
_Avoid_: Crisp input, nilai unsur, skor kategori

**Klaster Kinerja**:
Kategori akhir mutu mengajar **Dosen** (`Kurang`, `Cukup`, atau `Baik`) yang dihasilkan dari inferensi fuzzy Mamdani atas rata-rata **Skor Kompetensi** pada empat **Kompetensi**.
_Avoid_: Grade, predikat, skor akhir
