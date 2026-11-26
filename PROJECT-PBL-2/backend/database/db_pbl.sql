/* ==========================================================================
   db_pbl.sql  -  Database EDOM (Microsoft SQL Server 2016+ / SQL Express)

   Cara pakai:
     SSMS -> File > Open > File... -> pilih file ini -> Execute (F5)
     atau: sqlcmd -S DESKTOP-LVD5H57\SQLEXPRESS -E -i db_pbl.sql

   Aman dijalankan berulang kali (semua pembuatan bersyarat IF ... IS NULL).

   Isi:
     A. Tabel yang sudah dipakai aplikasi VB.NET : users, edom (lama)
     B. Tabel baru untuk backend Python        : kompetensi, kuesioner, pertanyaan,
                                                  penugasan, evaluasi, jawaban, pengaturan
     C. Data contoh (akun login + 1 paket EDOM)  - hapus jika tidak perlu

   Catatan: isi tabel kompetensi, pengaturan, dan kuesioner awal 27 butir TIDAK
   ditulis di sini; backend mengisinya sendiri saat pertama dijalankan
   (app/seed.py) supaya daftar pertanyaan hanya punya satu sumber.
   ========================================================================== */

IF DB_ID(N'db_pbl') IS NULL
    CREATE DATABASE db_pbl;
GO

USE db_pbl;
GO

/* ---------------------------------------------------------------------------
   A. TABEL APLIKASI VB.NET
   --------------------------------------------------------------------------- */

-- Akun login (FormLogin.vb). Password masih plaintext sesuai aplikasi saat ini.
IF OBJECT_ID(N'dbo.users', N'U') IS NULL
CREATE TABLE dbo.users (
    nim        VARCHAR(30)   NOT NULL CONSTRAINT PK_users PRIMARY KEY,  -- NIM / NIP / username
    nama       NVARCHAR(100) NOT NULL,
    [password] VARCHAR(100)  NOT NULL
);
GO

-- Akun autentikasi backend; terpisah dari tabel users legacy agar skema lama tetap utuh.
IF OBJECT_ID(N'dbo.app_users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.app_users (
        id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_app_users PRIMARY KEY,
        username        VARCHAR(50)   NOT NULL CONSTRAINT UQ_app_users_username UNIQUE,
        hashed_password VARCHAR(255)  NOT NULL,
        role            VARCHAR(20)   NOT NULL,
        nim_nip         VARCHAR(30)   NULL,
        nama            NVARCHAR(120) NULL
    );
    CREATE INDEX ix_app_users_username ON dbo.app_users (username);
END;
GO
IF COL_LENGTH(N'dbo.app_users', N'nama') IS NULL
    ALTER TABLE dbo.app_users ADD nama NVARCHAR(120) NULL;
GO

-- LEGACY: hasil EDOM per kompetensi (dipakai HalamanDosen.vb versi lama).
-- Backend baru memakai tabel evaluasi + jawaban; tabel ini dibiarkan agar aplikasi lama tidak error.
IF OBJECT_ID(N'dbo.edom', N'U') IS NULL
CREATE TABLE dbo.edom (
    id                  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_edom PRIMARY KEY,
    id_dosen            VARCHAR(30)   NOT NULL,
    nim                 VARCHAR(30)   NOT NULL,
    matkul              NVARCHAR(120) NOT NULL,
    kelas               VARCHAR(30)   NOT NULL,
    semester            VARCHAR(30)   NOT NULL,
    kategori_kompetensi VARCHAR(30)   NOT NULL,
    nilai               INT           NOT NULL CONSTRAINT CK_edom_nilai CHECK (nilai BETWEEN 1 AND 3),
    total_mhs           INT           NOT NULL
);
GO

/* ---------------------------------------------------------------------------
   B. TABEL BACKEND PYTHON (cocok dengan app/models.py)
   --------------------------------------------------------------------------- */

-- 4 kompetensi tetap = 4 variabel input fuzzy
IF OBJECT_ID(N'dbo.kompetensi', N'U') IS NULL
CREATE TABLE dbo.kompetensi (
    id     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_kompetensi PRIMARY KEY,
    kode   VARCHAR(30)  NOT NULL CONSTRAINT UQ_kompetensi_kode UNIQUE,
    nama   NVARCHAR(60) NOT NULL,
    urutan INT          NOT NULL
);
GO

-- Satu set pertanyaan EDOM untuk satu semester. status: draft | aktif | arsip
IF OBJECT_ID(N'dbo.kuesioner', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.kuesioner (
        id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_kuesioner PRIMARY KEY,
        semester   VARCHAR(30)   NOT NULL,
        nama       NVARCHAR(120) NOT NULL,
        status     VARCHAR(10)   NOT NULL CONSTRAINT DF_kuesioner_status  DEFAULT 'draft',
        created_at DATETIME      NOT NULL CONSTRAINT DF_kuesioner_created DEFAULT GETUTCDATE(),
        CONSTRAINT CK_kuesioner_status CHECK (status IN ('draft', 'aktif', 'arsip'))
    );
    CREATE INDEX ix_kuesioner_semester ON dbo.kuesioner (semester);
END
GO

IF OBJECT_ID(N'dbo.pertanyaan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.pertanyaan (
        id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_pertanyaan PRIMARY KEY,
        kuesioner_id  INT           NOT NULL CONSTRAINT FK_pertanyaan_kuesioner  REFERENCES dbo.kuesioner (id),
        kompetensi_id INT           NOT NULL CONSTRAINT FK_pertanyaan_kompetensi REFERENCES dbo.kompetensi (id),
        urutan        INT           NOT NULL,   -- urutan di dalam kompetensinya
        teks          NVARCHAR(1000) NOT NULL
    );
    CREATE INDEX ix_pertanyaan_kuesioner_id ON dbo.pertanyaan (kuesioner_id);
END
GO

-- Paket EDOM: kelas + dosen + mata kuliah + semester (FormAdminKelolaEdom)
IF OBJECT_ID(N'dbo.penugasan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.penugasan (
        id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_penugasan PRIMARY KEY,
        kelas      VARCHAR(30)   NOT NULL,
        id_dosen   VARCHAR(30)   NOT NULL,      -- NIP, sama dengan users.nim
        nama_dosen NVARCHAR(120) NOT NULL,
        matkul     NVARCHAR(120) NOT NULL,
        semester   VARCHAR(30)   NOT NULL,      -- format 2026/2027-Ganjil
        total_mhs  INT           NOT NULL,
        CONSTRAINT UQ_penugasan UNIQUE (kelas, id_dosen, matkul, semester)
    );
    CREATE INDEX ix_penugasan_kelas    ON dbo.penugasan (kelas);
    CREATE INDEX ix_penugasan_id_dosen ON dbo.penugasan (id_dosen);
    CREATE INDEX ix_penugasan_semester ON dbo.penugasan (semester);
END
GO

-- Satu mahasiswa mengisi satu paket EDOM (maksimal sekali)
IF OBJECT_ID(N'dbo.evaluasi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.evaluasi (
        id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_evaluasi PRIMARY KEY,
        penugasan_id INT           NOT NULL CONSTRAINT FK_evaluasi_penugasan REFERENCES dbo.penugasan (id),
        kuesioner_id INT           NOT NULL CONSTRAINT FK_evaluasi_kuesioner REFERENCES dbo.kuesioner (id),
        nim          VARCHAR(30)   NOT NULL,
        saran        NVARCHAR(2000) NULL,
        created_at   DATETIME      NOT NULL CONSTRAINT DF_evaluasi_created DEFAULT GETUTCDATE(),
        CONSTRAINT UQ_evaluasi_penugasan_nim UNIQUE (penugasan_id, nim)
    );
    CREATE INDEX ix_evaluasi_penugasan_id ON dbo.evaluasi (penugasan_id);
    CREATE INDEX ix_evaluasi_kuesioner_id ON dbo.evaluasi (kuesioner_id);
    CREATE INDEX ix_evaluasi_nim          ON dbo.evaluasi (nim);
END
GO

IF OBJECT_ID(N'dbo.jawaban', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.jawaban (
        id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_jawaban PRIMARY KEY,
        evaluasi_id   INT NOT NULL CONSTRAINT FK_jawaban_evaluasi   REFERENCES dbo.evaluasi (id),
        pertanyaan_id INT NOT NULL CONSTRAINT FK_jawaban_pertanyaan REFERENCES dbo.pertanyaan (id),
        nilai         INT NOT NULL CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 3),
        CONSTRAINT UQ_jawaban_evaluasi_pertanyaan UNIQUE (evaluasi_id, pertanyaan_id)
    );
    CREATE INDEX ix_jawaban_evaluasi_id   ON dbo.jawaban (evaluasi_id);
    CREATE INDEX ix_jawaban_pertanyaan_id ON dbo.jawaban (pertanyaan_id);
END
GO

-- Pengaturan global, mis. kuisioner_open = true/false (tombol buka/tutup akses)
IF OBJECT_ID(N'dbo.pengaturan', N'U') IS NULL
CREATE TABLE dbo.pengaturan (
    [key]   VARCHAR(50)  NOT NULL CONSTRAINT PK_pengaturan PRIMARY KEY,
    [value] VARCHAR(200) NOT NULL
);
GO

/* ---------------------------------------------------------------------------
   B2. TABEL MASTER AKADEMIK & PERIODE EDOM
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.prodi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.prodi (
        id      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_prodi PRIMARY KEY,
        kode    VARCHAR(20)   NOT NULL CONSTRAINT UQ_prodi_kode UNIQUE,
        nama    NVARCHAR(120) NOT NULL,
        jenjang VARCHAR(10)   NOT NULL CONSTRAINT DF_prodi_jenjang DEFAULT 'D4'
    );
    CREATE INDEX ix_prodi_kode ON dbo.prodi (kode);
END
GO

IF OBJECT_ID(N'dbo.kelas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.kelas (
        id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_kelas PRIMARY KEY,
        kode        VARCHAR(30) NOT NULL CONSTRAINT UQ_kelas_kode UNIQUE,
        prodi_id    INT         NOT NULL CONSTRAINT FK_kelas_prodi REFERENCES dbo.prodi (id),
        semester_ke INT         NOT NULL
    );
    CREATE INDEX ix_kelas_kode     ON dbo.kelas (kode);
    CREATE INDEX ix_kelas_prodi_id ON dbo.kelas (prodi_id);
END
GO

IF OBJECT_ID(N'dbo.dosen', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.dosen (
        id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_dosen PRIMARY KEY,
        nip      VARCHAR(30)   NOT NULL CONSTRAINT UQ_dosen_nip UNIQUE,
        nama     NVARCHAR(120) NOT NULL,
        prodi_id INT           NULL CONSTRAINT FK_dosen_prodi REFERENCES dbo.prodi (id)
    );
    CREATE INDEX ix_dosen_nip ON dbo.dosen (nip);
END
GO

IF OBJECT_ID(N'dbo.mahasiswa', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.mahasiswa (
        id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_mahasiswa PRIMARY KEY,
        nim      VARCHAR(30)   NOT NULL CONSTRAINT UQ_mahasiswa_nim UNIQUE,
        nama     NVARCHAR(120) NOT NULL,
        kelas_id INT           NOT NULL CONSTRAINT FK_mahasiswa_kelas REFERENCES dbo.kelas (id)
    );
    CREATE INDEX ix_mahasiswa_nim      ON dbo.mahasiswa (nim);
    CREATE INDEX ix_mahasiswa_kelas_id ON dbo.mahasiswa (kelas_id);
END
GO

IF OBJECT_ID(N'dbo.mata_kuliah', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.mata_kuliah (
        id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_mata_kuliah PRIMARY KEY,
        kode VARCHAR(30)   NOT NULL CONSTRAINT UQ_mata_kuliah_kode UNIQUE,
        nama NVARCHAR(120) NOT NULL,
        sks  INT           NOT NULL CONSTRAINT DF_mata_kuliah_sks DEFAULT 2
    );
    CREATE INDEX ix_mata_kuliah_kode ON dbo.mata_kuliah (kode);
END
GO

IF OBJECT_ID(N'dbo.periode_edom', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.periode_edom (
        id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_periode_edom PRIMARY KEY,
        semester        VARCHAR(30)   NOT NULL CONSTRAINT UQ_periode_edom_semester UNIQUE,
        label           NVARCHAR(100) NOT NULL,
        tanggal_mulai   DATE          NOT NULL,
        tanggal_selesai DATE          NOT NULL,
        is_active       BIT           NOT NULL CONSTRAINT DF_periode_edom_active DEFAULT 0
    );
    CREATE INDEX ix_periode_edom_semester ON dbo.periode_edom (semester);
END
GO

/* ---------------------------------------------------------------------------
   MIGRASI SKALA PENILAIAN 5 -> 3
   Mapping lama: 1-2 -> 1 (Kurang), 3 -> 2 (Cukup), 4-5 -> 3 (Baik).
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.CK_edom_nilai', N'C') IS NOT NULL
    ALTER TABLE dbo.edom DROP CONSTRAINT CK_edom_nilai;
GO
UPDATE dbo.edom
SET nilai = CASE WHEN nilai <= 2 THEN 1 WHEN nilai = 3 THEN 2 ELSE 3 END;
GO
ALTER TABLE dbo.edom
    ADD CONSTRAINT CK_edom_nilai CHECK (nilai BETWEEN 1 AND 3);
GO

IF OBJECT_ID(N'dbo.ck_jawaban_nilai', N'C') IS NOT NULL
    ALTER TABLE dbo.jawaban DROP CONSTRAINT ck_jawaban_nilai;
GO
UPDATE dbo.jawaban
SET nilai = CASE WHEN nilai <= 2 THEN 1 WHEN nilai = 3 THEN 2 ELSE 3 END;
GO
ALTER TABLE dbo.jawaban
    ADD CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 3);
GO

/* ---------------------------------------------------------------------------
   C. DATA CONTOH  (hapus bagian ini bila tidak diperlukan)
   Akun dari PROJECT_CONTEXT.md; ganti password sebelum dipakai sungguhan.
   --------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE nim = 'admin')
    INSERT INTO dbo.users (nim, nama, [password]) VALUES ('admin', N'Danar Gading (Admin)', 'admin');
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE nim = '19750101')
    INSERT INTO dbo.users (nim, nama, [password]) VALUES ('19750101', N'Dosen Contoh', '123');
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE nim = '2507411056')
    INSERT INTO dbo.users (nim, nama, [password]) VALUES ('2507411056', N'Danar Gading', '123');

-- Satu paket EDOM contoh agar bisa langsung dicoba
IF NOT EXISTS (
    SELECT 1 FROM dbo.penugasan
    WHERE kelas = 'TI-3C' AND id_dosen = '19750101'
      AND matkul = N'Kecerdasan Buatan' AND semester = '2026/2027-Ganjil'
)
    INSERT INTO dbo.penugasan (kelas, id_dosen, nama_dosen, matkul, semester, total_mhs)
    VALUES ('TI-3C', '19750101', N'Dosen Contoh', N'Kecerdasan Buatan', '2026/2027-Ganjil', 30);
GO
