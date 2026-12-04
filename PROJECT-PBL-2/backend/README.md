# Panduan Menjalankan EDOM Backend

Panduan ini menjelaskan cara menjalankan backend EDOM (FastAPI + Fuzzy Mamdani) di Windows dari nol sampai server berjalan.

Ada **tiga cara** menjalankan backend sesuai mesin database lokal Anda:

| | Cara 1: SQLite | Cara 2: SQL Server | Cara 3: MySQL |
|---|---|---|---|
| Cocok untuk | Mencoba API dengan cepat | Integrasi penuh dengan aplikasi VB.NET | Pengembangan paralel dengan MySQL |
| Perlu pasang database server | Tidak | Ya (SQL Server) | Ya (MySQL 8.0+ / MariaDB) |
| Data contoh (akun, dosen, Penugasan TI-3C) | Tidak ada, database kosong | Ada, dari `db_pbl.sql` | Ada, dari `db_pbl_mysql.sql` |
| Tingkat kesulitan | Mudah | Sedang | Sedang |

Jika baru ingin melihat API berjalan, mulai dari **Cara 1**. Jika ingin memakai database persisten, pilih **Cara 2 (SQL Server)** atau **Cara 3 (MySQL)** sesuai preset di `.env.example`.

---

## Daftar Isi

1. [Prasyarat](#1-prasyarat)
2. [Persiapan Umum (wajib untuk kedua cara)](#2-persiapan-umum-wajib-untuk-kedua-cara)
3. [Cara 1: Menjalankan dengan SQLite](#3-cara-1-menjalankan-dengan-sqlite)
4. [Cara 2: Menjalankan dengan SQL Server](#4-cara-2-menjalankan-dengan-sql-server)
5. [Cara 3: Menjalankan dengan MySQL](#5-cara-3-menjalankan-dengan-mysql)
6. [Mengecek Server Berjalan](#6-mengecek-server-berjalan)
7. [Menjalankan Lagi di Lain Waktu](#7-menjalankan-lagi-di-lain-waktu)
8. [Pemecahan Masalah](#8-pemecahan-masalah)

---

## 1. Prasyarat

**Untuk kedua cara:**

- Python 3.10 atau lebih baru. Cek dengan `python --version`.
- Terminal PowerShell (bisa dari VS Code: menu **Terminal > New Terminal**).
- Folder proyek `PROJECT-PBL-2` sudah ada di komputer.

**Tambahan khusus Cara 2 (SQL Server):**

- SQL Server (Express atau Developer) yang statusnya `Running`.
- SQL Server Management Studio (SSMS).
- ODBC Driver 17 atau 18 for SQL Server.

---

## 2. Persiapan Umum (wajib untuk kedua cara)

Semua perintah dijalankan dari folder `backend`.

### Langkah 1: Masuk ke folder backend

```powershell
cd path\ke\PROJECT-PBL-2\backend
```

Ganti `path\ke` dengan lokasi folder di komputer Anda.

### Langkah 2: Buat virtual environment

```powershell
python -m venv venv
```

Jika `python` tidak dikenali, coba `py -m venv venv`.

### Langkah 3: Aktifkan virtual environment

```powershell
.\venv\Scripts\Activate.ps1
```

Jika muncul error tentang *execution policy*, jalankan ini dulu, lalu ulangi perintah di atas:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

Berhasil jika prompt terminal diawali `(venv)`.

### Langkah 4: Pasang dependensi

```powershell
pip install -r requirements.txt
```

Tunggu sampai selesai. Peringatan *"You are using pip version ..."* di akhir boleh diabaikan.

Setelah empat langkah ini, lanjut ke **Cara 1** atau **Cara 2**.

---

## 3. Cara 1: Menjalankan dengan SQLite

Tanpa `DATABASE_URL`, backend otomatis memakai SQLite dan membuat file `edom.db` sendiri. Tidak perlu `.env` dan tidak perlu SQL Server.

### Langkah 1: Jalankan server

```powershell
python -m uvicorn app.main:app --reload
```


```powershell
python -m uvicorn app.main:app --reload --env-file .env
```

### Langkah 2: Pastikan berhasil

Terminal menampilkan:

```
Uvicorn running on http://127.0.0.1:8000
```

Pada jalan pertama, tabel dibuat otomatis dan diisi 4 kompetensi serta kuesioner awal 27 butir.

### Langkah 3: Buka dokumentasi API

Buka `http://127.0.0.1:8000/docs` di browser. Lanjut ke bagian [Mengecek Server Berjalan](#5-mengecek-server-berjalan).

> **Catatan:** Database SQLite kosong, jadi `GET /penugasan` mengembalikan `[]`. Itu normal. Untuk mengisinya, buat paket EDOM lewat `POST /admin/penugasan` di halaman `/docs` dengan header `X-API-Key`. Karena tidak memakai `.env`, nilai `ADMIN_API_KEY` adalah nilai bawaan aplikasi. Jika ingin menentukan sendiri, buat file `.env` berisi `ADMIN_API_KEY=isi-sendiri` lalu jalankan dengan `--env-file .env`.
>
> Aplikasi VB.NET **tidak** membaca data SQLite ini. Untuk integrasi dengan VB.NET, gunakan Cara 2.

---

## 4. Cara 2: Menjalankan dengan SQL Server

### Langkah 1: Pastikan SQL Server berjalan

```powershell
Get-Service *SQL*
```

Cari layanan `SQL Server (...)` dengan status `Running`, lalu catat namanya:

- `MSSQLSERVER` berarti **instance default**. Nama server yang dipakai: `localhost`.
- `MSSQL$SQLEXPRESS` berarti **instance Express**. Nama server yang dipakai: `localhost\SQLEXPRESS`.

Jika statusnya `Stopped`, nyalakan lewat `services.msc`.

### Langkah 2: Sambungkan SSMS ke server

Buka SSMS. Pada jendela **Connect to Server**, isi:

| Kolom | Isi |
|---|---|
| Server type | Database Engine |
| Server name | `localhost` (atau `localhost\SQLEXPRESS`) |
| Authentication | Windows Authentication |
| Database Name | `<default>` atau `master` (**jangan** isi `db_pbl`, karena belum dibuat) |
| Trust Server Certificate | Centang |

Klik **Connect**. Berhasil jika server muncul di panel kiri beserta folder **Databases**.

### Langkah 3: Buat database dengan `db_pbl.sql`

1. Di SSMS, tekan `Ctrl + O` (File > Open > File).
2. Pilih file `db_pbl.sql` di dalam folder `backend\database\`.
3. Klik **Execute** (atau tekan `F5`).
4. Tunggu sampai panel **Messages** selesai, lalu klik kanan **Databases > Refresh**. Database `db_pbl` harus muncul.

Skrip ini membuat database `db_pbl`, tabel, dan data contoh (akun `admin/admin`, `19750101/123`, `2507411056/123`, serta satu paket EDOM TI-3C). Aman dijalankan ulang.

*Alternatif lewat terminal (jika `sqlcmd` terpasang), dari folder `backend`:*

```powershell
sqlcmd -S localhost -E -C -i database\db_pbl.sql
```

### Langkah 4: Cek ODBC Driver yang terpasang

```powershell
Get-OdbcDriver -Name "*SQL Server*" | Select-Object Name
```

Nama driver bisa muncul dua kali (versi 32-bit dan 64-bit), itu normal. Cari `ODBC Driver 17 for SQL Server` atau `ODBC Driver 18 for SQL Server`. Jika tidak ada keduanya, pasang **ODBC Driver 18 for SQL Server** dari situs Microsoft.

### Langkah 5: Buat file `.env`

```powershell
Copy-Item .env.example .env
```

Buka `.env`, lalu ganti seluruh isinya sesuai driver Anda.

**Jika memakai Driver 18** (disarankan):

```
DATABASE_URL=mssql+pyodbc://@localhost/db_pbl?driver=ODBC+Driver+18+for+SQL+Server&trusted_connection=yes&TrustServerCertificate=yes
ADMIN_API_KEY=dev-admin-key
DEFAULT_SEMESTER=2026/2027-Ganjil
```

**Jika memakai Driver 17:**

```
DATABASE_URL=mssql+pyodbc://@localhost/db_pbl?driver=ODBC+Driver+17+for+SQL+Server&trusted_connection=yes
ADMIN_API_KEY=dev-admin-key
DEFAULT_SEMESTER=2026/2027-Ganjil
```

Penjelasan tiap variabel:

| Variabel | Fungsi |
|---|---|
| `DATABASE_URL` | Alamat koneksi ke database. Ganti `localhost` menjadi `localhost\SQLEXPRESS` jika memakai instance Express. |
| `ADMIN_API_KEY` | Kunci untuk endpoint admin (header `X-API-Key`). Isi bebas untuk lokal. |
| `DEFAULT_SEMESTER` | Semester default, format `tahun ajaran-Ganjil/Genap`. |

Hal yang perlu diperhatikan saat mengisi `.env`:

- Satu variabel per baris, tanpa tulisan tambahan di ujung baris.
- Komentar harus berada di barisnya sendiri dan diawali `#`.
- Hanya satu baris `DATABASE_URL` yang aktif.
- Simpan file dengan `Ctrl + S`.

> Contoh di `.env.example` memakai nama komputer pembuatnya (`DESKTOP-LVD5H57\SQLEXPRESS`). Nama itu **harus diganti** dengan milik Anda, seperti pada contoh di atas.

### Langkah 6: Jalankan server

```powershell
python -m uvicorn app.main:app --reload --env-file .env
```

Berhasil jika terminal menampilkan `Uvicorn running on http://127.0.0.1:8000`. Lanjut ke bagian berikutnya.

---

## 5. Cara 3: Menjalankan dengan MySQL

1. Pastikan layanan MySQL 8.0+ / MariaDB lokal berjalan.
2. Jalankan skrip `database/db_pbl_mysql.sql` lewat MySQL client / Workbench / phpMyAdmin:

```powershell
mysql -u root -p < database/db_pbl_mysql.sql
```

3. Salin `.env.example` menjadi `.env`:

```powershell
Copy-Item .env.example .env
```

4. Aktifkan baris preset MySQL di `.env` (dan beri tanda `#` pada baris `DATABASE_URL` SQL Server):

```
DATABASE_URL=mysql+pymysql://root:@localhost:3306/db_pbl
ADMIN_API_KEY=dev-admin-key
DEFAULT_SEMESTER=2026/2027-Ganjil
```

5. Jalankan server:

```powershell
python -m uvicorn app.main:app --reload --env-file .env
```

---

## 6. Mengecek Server Berjalan

1. Buka `http://127.0.0.1:8000/docs` di browser. Ini halaman Swagger UI berisi semua endpoint.
2. Membuka `http://127.0.0.1:8000/` saja akan menampilkan `{"detail":"Not Found"}`. Itu normal, artinya server hidup.
3. Uji koneksi: klik **GET /penugasan**, lalu **Try it out**, lalu **Execute**.
   - **Cara 2 (SQL Server):** paket EDOM TI-3C muncul di Response body.
   - **Cara 1 (SQLite):** hasilnya `[]`.
4. Untuk endpoint admin, klik tombol **Authorize** di kanan atas, lalu isi `X-API-Key` dengan nilai `ADMIN_API_KEY`.

Untuk menghentikan server, tekan `Ctrl + C` di terminal. Server ikut berhenti jika terminalnya ditutup.

Untuk menjalankan tes otomatis (opsional):

```powershell
pytest
```

---

## 6. Menjalankan Lagi di Lain Waktu

Persiapan hanya perlu dilakukan sekali. Berikutnya cukup:

```powershell
cd path\ke\PROJECT-PBL-2\backend
.\venv\Scripts\Activate.ps1
python -m uvicorn app.main:app --reload --env-file .env
```

Untuk Cara 1 tanpa `.env`, hapus bagian `--env-file .env`. Untuk Cara 2, pastikan layanan SQL Server berstatus `Running`.

---

## 7. Pemecahan Masalah

| Pesan atau gejala | Penyebab dan solusi |
|---|---|
| `uvicorn is not recognized` | Virtual environment belum aktif atau dependensi belum terpasang. Aktifkan `venv`, lalu pakai `python -m uvicorn ...`. |
| `Activate.ps1 is not recognized` | Folder `venv` belum dibuat atau Anda tidak berada di folder `backend`. Ulangi Persiapan Umum. |
| Error *execution policy* saat mengaktifkan venv | Jalankan `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass`, lalu aktifkan ulang. |
| `Path '.env' does not exist` | File `.env` belum dibuat. Jalankan `Copy-Item .env.example .env`, atau jalankan tanpa `--env-file` untuk SQLite. |
| `Cannot open database "db_pbl"` (Error 4060) | `db_pbl.sql` belum dijalankan. Kerjakan Cara 2 langkah 3. Di SSMS, jangan isi Database Name dengan `db_pbl` sebelum database dibuat. |
| `Data source name not found` | Nama driver di `DATABASE_URL` tidak cocok dengan yang terpasang. Cek ulang dengan `Get-OdbcDriver`. |
| `certificate verify failed` | Tambahkan `&TrustServerCertificate=yes` di akhir `DATABASE_URL`. |
| `Login timeout expired` atau server tidak ditemukan | Nama server salah atau layanan SQL Server belum `Running`. Cek dengan `Get-Service *SQL*`. |
| `GET /penugasan` hasilnya `[]` pada SQL Server | `db_pbl.sql` belum dijalankan penuh. Jalankan ulang, skrip aman diulang. |
| `Address already in use` atau port 8000 terpakai | Jalankan dengan port lain: `python -m uvicorn app.main:app --reload --port 8001`. |
| `{"detail":"Not Found"}` di browser | Normal untuk alamat `/`. Buka `/docs`. |

Jika masih ada kendala, salin pesan error lengkap dari terminal untuk dicari penyebabnya.
