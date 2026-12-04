# Skala Penilaian 1–5, Normalisasi Skor Kompetensi 0–100, dan Agregasi Fuzzy Mamdani

Status: accepted

Berdasarkan hasil konsultasi kebutuhan EDOM, antarmuka pengisian **Kuesioner** oleh **Mahasiswa** tetap mempertahankan 5 pilihan skala penilaian (`1: Sangat Kurang`, `2: Kurang`, `3: Cukup`, `4: Baik`, `5: Sangat Baik`), sementara mesin inferensi fuzzy Mamdani menggunakan 5 *membership function* trapesium (4 variabel input **Kompetensi** dan 1 variabel output **Klaster Kinerja**) pada domain `0–100` dengan 3 term linguistik (`Kurang`, `Cukup`, `Baik`). Kami memutuskan mengonversi himpunan **Jawaban** per **Kompetensi** menjadi **Skor Kompetensi** dengan rumus `rata_jawaban * 20` (rentang efektif `20–100` sehingga rata-rata `4/5` = `80` dan `5/5` = `100`, tahan terhadap jumlah **Pertanyaan** yang berbeda dan dinamis per semester), lalu menyelaraskan kurva trapesium ke `Kurang (0, 0, 40, 55)`, `Cukup (40, 55, 65, 80)`, dan `Baik (65, 80, 100, 100)`. Untuk banyak **Mahasiswa** yang menilai **Dosen** yang sama, sistem mengambil rata-rata **Skor Kompetensi** antar **Mahasiswa** terlebih dahulu lalu menjalankan inferensi Mamdani sekali guna menghindari fuzzifikasi ulang.

## Considered Options

- **Normalisasi linier penuh `(rata_jawaban - 1) * 25` (0–100)** dengan kurva `(0,0,25,50)`, `(25,50,50,75)`, `(50,75,100,100)`: ditolak karena skor persentase proporsional (`4/5 = 80`, `3/5 = 60`, `5/5 = 100`) lebih intuitif bagi **Dosen** dan pemangku kepentingan akademik.
- **Penjumlahan poin mentah tanpa normalisasi jumlah butir**: ditolak karena jumlah **Pertanyaan** berbeda tiap **Kompetensi** (9, 8, 6, 4) dan dapat diubah per semester, sehingga total maksimum tidak akan stabil di 100.
- **Fuzzifikasi ulang atas hasil fuzzifikasi tiap Mahasiswa**: ditolak sesuai arahan klien karena hasil EDOM yang masuk ke **Dosen** adalah nilai rata-rata; `distribusi_klaster` per **Mahasiswa** tetap dipertahankan di respons API semata sebagai statistik sebaran dan tidak menjadi input inferensi akhir **Dosen**.

## Consequences

- Semua **Jawaban** bernilai `1` (`20`) dan `2` (`40`) tegas masuk `Kurang` ($\mu = 1.0$), semua `3` (`60`) tepat berada di puncak `Cukup` ($\mu = 1.0$), dan semua `4` (`80`) maupun `5` (`100`) tegas masuk `Baik` ($\mu = 1.0$), sambil tetap menjaga partisi Ruspini ($\sum \mu = 1.0$) di seluruh domain `0–100`.
- Pada portal **Dosen** (`HalamanDosen`), nilai besar utama di kartu ringkasan menampilkan hasil defuzzifikasi *centroid* (`skor_fuzzy`) dengan label `Skor` (tanpa suffix `/ 100`, karena *centroid* trapesium bahu kanan `Baik` secara matematis memuncak di sekitar `86.038` meski semua nilai sempurna), disertai badge **Klaster Kinerja** dan baris derajat keanggotaan ($\mu$) `Kurang`/`Cukup`/`Baik`, sementara tabel per **Mata Kuliah** menampilkan `Skor` (`skor_fuzzy`), `Klaster`, dan `Derajat (μ)` dan panel rincian **Kompetensi** tetap menampilkan rata-rata **Skor Kompetensi** (`0–100`).
- Seluruh dialek database (SQLite, SQL Server, dan MySQL) wajib menjaga constraint `nilai BETWEEN 1 AND 5` beserta migrasi idempoten bersyarat `1→1, 2→3, 3→5` untuk database lama yang masih memakai `BETWEEN 1 AND 3`.
