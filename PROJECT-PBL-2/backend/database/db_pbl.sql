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
    nilai               INT           NOT NULL CONSTRAINT CK_edom_nilai CHECK (nilai BETWEEN 1 AND 5),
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
        nilai         INT NOT NULL CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 5),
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
   MIGRASI SKALA PENILAIAN 3 -> 5 (idempoten)
   Hanya berjalan jika constraint lama (BETWEEN 1 AND 3) masih terpasang.
   Mapping lama: 1 -> 1, 2 -> 3, 3 -> 5 (selaras _migrate_jawaban_scale SQLite).
   --------------------------------------------------------------------------- */
IF EXISTS (
    SELECT 1
    FROM sys.check_constraints cc
    JOIN sys.tables t ON t.object_id = cc.parent_object_id
    WHERE t.name = N'edom'
      AND cc.name = N'CK_edom_nilai'
      AND cc.definition LIKE N'%3%'
      AND cc.definition NOT LIKE N'%5%'
)
BEGIN
    ALTER TABLE dbo.edom DROP CONSTRAINT CK_edom_nilai;
    UPDATE dbo.edom
    SET nilai = CASE nilai WHEN 1 THEN 1 WHEN 2 THEN 3 WHEN 3 THEN 5 ELSE nilai END;
    ALTER TABLE dbo.edom
        ADD CONSTRAINT CK_edom_nilai CHECK (nilai BETWEEN 1 AND 5);
END
GO

IF EXISTS (
    SELECT 1
    FROM sys.check_constraints cc
    JOIN sys.tables t ON t.object_id = cc.parent_object_id
    WHERE t.name = N'jawaban'
      AND cc.name = N'ck_jawaban_nilai'
      AND cc.definition LIKE N'%3%'
      AND cc.definition NOT LIKE N'%5%'
)
BEGIN
    ALTER TABLE dbo.jawaban DROP CONSTRAINT ck_jawaban_nilai;
    UPDATE dbo.jawaban
    SET nilai = CASE nilai WHEN 1 THEN 1 WHEN 2 THEN 3 WHEN 3 THEN 5 ELSE nilai END;
    ALTER TABLE dbo.jawaban
        ADD CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 5);
END
GO

/* ---------------------------------------------------------------------------
   C. DATA AWAL & CONTOH (idempoten, selaras dengan app/seed.py)
   --------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE nim = 'admin')
    INSERT INTO dbo.users (nim, nama, [password]) VALUES ('admin', N'Danar Gading (Admin)', 'admin');
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE nim = '19750101')
    INSERT INTO dbo.users (nim, nama, [password]) VALUES ('19750101', N'Dr. Budi Santoso, M.Kom.', 'password123');
IF NOT EXISTS (SELECT 1 FROM dbo.users WHERE nim = '2507411056')
    INSERT INTO dbo.users (nim, nama, [password]) VALUES ('2507411056', N'Danar Gading', 'password123');

-- Pengaturan global
IF NOT EXISTS (SELECT 1 FROM dbo.pengaturan WHERE [key] = 'kuisioner_open')
    INSERT INTO dbo.pengaturan ([key], [value]) VALUES ('kuisioner_open', 'true');

-- 4 Kompetensi tetap
IF NOT EXISTS (SELECT 1 FROM dbo.kompetensi WHERE kode = 'pedagogik')
    INSERT INTO dbo.kompetensi (kode, nama, urutan) VALUES ('pedagogik', N'Kompetensi Pedagogik', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.kompetensi WHERE kode = 'profesional')
    INSERT INTO dbo.kompetensi (kode, nama, urutan) VALUES ('profesional', N'Kompetensi Profesional', 2);
IF NOT EXISTS (SELECT 1 FROM dbo.kompetensi WHERE kode = 'kepribadian')
    INSERT INTO dbo.kompetensi (kode, nama, urutan) VALUES ('kepribadian', N'Kompetensi Kepribadian', 3);
IF NOT EXISTS (SELECT 1 FROM dbo.kompetensi WHERE kode = 'sosial')
    INSERT INTO dbo.kompetensi (kode, nama, urutan) VALUES ('sosial', N'Kompetensi Sosial', 4);

-- Periode EDOM
IF NOT EXISTS (SELECT 1 FROM dbo.periode_edom WHERE semester = '2025/2026-Genap')
    INSERT INTO dbo.periode_edom (semester, label, tanggal_mulai, tanggal_selesai, is_active)
    VALUES ('2025/2026-Genap', N'2025/2026 Genap', '2026-06-01', '2026-06-30', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.periode_edom WHERE semester = '2026/2027-Ganjil')
    INSERT INTO dbo.periode_edom (semester, label, tanggal_mulai, tanggal_selesai, is_active)
    VALUES ('2026/2027-Ganjil', N'2026/2027 Ganjil', '2026-11-01', '2026-12-15', 1);

-- 4 Prodi
IF NOT EXISTS (SELECT 1 FROM dbo.prodi WHERE kode = 'TI')
    INSERT INTO dbo.prodi (kode, nama, jenjang) VALUES ('TI', N'Teknik Informatika', 'D3');
IF NOT EXISTS (SELECT 1 FROM dbo.prodi WHERE kode = 'TMJ')
    INSERT INTO dbo.prodi (kode, nama, jenjang) VALUES ('TMJ', N'Teknik Multimedia dan Jaringan', 'D4');
IF NOT EXISTS (SELECT 1 FROM dbo.prodi WHERE kode = 'TMD')
    INSERT INTO dbo.prodi (kode, nama, jenjang) VALUES ('TMD', N'Teknik Multimedia Digital', 'D4');
IF NOT EXISTS (SELECT 1 FROM dbo.prodi WHERE kode = 'RKS')
    INSERT INTO dbo.prodi (kode, nama, jenjang) VALUES ('RKS', N'Rekayasa Keamanan Siber', 'D4');

-- Kelas ganjil & genap
DECLARE @kelas_seed TABLE (kode VARCHAR(30), prodi_kode VARCHAR(20), semester_ke INT);
INSERT INTO @kelas_seed (kode, prodi_kode, semester_ke) VALUES
    ('TI-1A', 'TI', 1), ('TI-2A', 'TI', 2), ('TI-3A', 'TI', 3), ('TI-3B', 'TI', 3), ('TI-3C', 'TI', 3), ('TI-4A', 'TI', 4),
    ('TMJ-1A', 'TMJ', 1), ('TMJ-2A', 'TMJ', 2), ('TMJ-3A', 'TMJ', 3), ('TMJ-3B', 'TMJ', 3),
    ('TMD-1A', 'TMD', 1), ('TMD-2A', 'TMD', 2), ('TMD-3A', 'TMD', 3), ('TMD-3B', 'TMD', 3),
    ('RKS-1A', 'RKS', 1), ('RKS-2A', 'RKS', 2), ('RKS-3A', 'RKS', 3), ('RKS-3B', 'RKS', 3);
INSERT INTO dbo.kelas (kode, prodi_id, semester_ke)
SELECT s.kode, p.id, s.semester_ke
FROM @kelas_seed s
JOIN dbo.prodi p ON p.kode = s.prodi_kode
WHERE NOT EXISTS (SELECT 1 FROM dbo.kelas k WHERE k.kode = s.kode);

-- Dosen ber-NIP
DECLARE @dosen_seed TABLE (nip VARCHAR(30), nama NVARCHAR(120), prodi_kode VARCHAR(20));
INSERT INTO @dosen_seed (nip, nama, prodi_kode) VALUES
    ('19750101', N'Dr. Budi Santoso, M.Kom.', 'TI'),
    ('19800101', N'Dr. Siti Aminah, M.T.', 'TI'),
    ('19820315', N'Andi Wijaya, S.Kom., M.Cs.', 'TMJ'),
    ('19850720', N'Rina Kusuma, S.T., M.Kom.', 'TMD'),
    ('19881105', N'Hendra Pratama, M.Kom.', 'RKS');
INSERT INTO dbo.dosen (nip, nama, prodi_id)
SELECT s.nip, s.nama, p.id
FROM @dosen_seed s
JOIN dbo.prodi p ON p.kode = s.prodi_kode
WHERE NOT EXISTS (SELECT 1 FROM dbo.dosen d WHERE d.nip = s.nip);

-- Mata Kuliah
DECLARE @mk_seed TABLE (kode VARCHAR(30), nama NVARCHAR(120), sks INT);
INSERT INTO @mk_seed (kode, nama, sks) VALUES
    ('IF301', N'Kecerdasan Buatan', 3),
    ('IF302', N'Basis Data', 3),
    ('IF303', N'Pemrograman Visual', 3),
    ('IF304', N'Sistem Operasi', 3),
    ('IF305', N'Jaringan Komputer', 3),
    ('IF306', N'Keamanan Siber', 3),
    ('IF307', N'Desain Multimedia', 2),
    ('IF308', N'Teknologi Web', 3);
INSERT INTO dbo.mata_kuliah (kode, nama, sks)
SELECT s.kode, s.nama, s.sks
FROM @mk_seed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.mata_kuliah m WHERE m.kode = s.kode);

-- Mahasiswa per Kelas
DECLARE @mhs_seed TABLE (nim VARCHAR(30), nama NVARCHAR(120), kelas_kode VARCHAR(30));
INSERT INTO @mhs_seed (nim, nama, kelas_kode) VALUES
    ('25070101', N'Mahasiswa TI-1A 1', 'TI-1A'),   ('25070102', N'Mahasiswa TI-1A 2', 'TI-1A'),
    ('25070201', N'Mahasiswa TI-2A 1', 'TI-2A'),   ('25070202', N'Mahasiswa TI-2A 2', 'TI-2A'),
    ('2023001',  N'Bima Pratama', 'TI-3A'),        ('2023002',  N'Citra Dewi', 'TI-3A'),
    ('25070401', N'Mahasiswa TI-3B 1', 'TI-3B'),   ('25070402', N'Mahasiswa TI-3B 2', 'TI-3B'),
    ('2507411056', N'Danar Gading', 'TI-3C'),      ('2507411057', N'Aulia Rahman', 'TI-3C'),
    ('25070601', N'Mahasiswa TI-4A 1', 'TI-4A'),   ('25070602', N'Mahasiswa TI-4A 2', 'TI-4A'),
    ('25070701', N'Mahasiswa TMJ-1A 1', 'TMJ-1A'), ('25070702', N'Mahasiswa TMJ-1A 2', 'TMJ-1A'),
    ('25070801', N'Mahasiswa TMJ-2A 1', 'TMJ-2A'), ('25070802', N'Mahasiswa TMJ-2A 2', 'TMJ-2A'),
    ('25070901', N'Mahasiswa TMJ-3A 1', 'TMJ-3A'), ('25070902', N'Mahasiswa TMJ-3A 2', 'TMJ-3A'),
    ('25071001', N'Mahasiswa TMJ-3B 1', 'TMJ-3B'), ('25071002', N'Mahasiswa TMJ-3B 2', 'TMJ-3B'),
    ('25071101', N'Mahasiswa TMD-1A 1', 'TMD-1A'), ('25071102', N'Mahasiswa TMD-1A 2', 'TMD-1A'),
    ('25071201', N'Mahasiswa TMD-2A 1', 'TMD-2A'), ('25071202', N'Mahasiswa TMD-2A 2', 'TMD-2A'),
    ('25071301', N'Mahasiswa TMD-3A 1', 'TMD-3A'), ('25071302', N'Mahasiswa TMD-3A 2', 'TMD-3A'),
    ('25071401', N'Mahasiswa TMD-3B 1', 'TMD-3B'), ('25071402', N'Mahasiswa TMD-3B 2', 'TMD-3B'),
    ('25071501', N'Mahasiswa RKS-1A 1', 'RKS-1A'), ('25071502', N'Mahasiswa RKS-1A 2', 'RKS-1A'),
    ('25071601', N'Mahasiswa RKS-2A 1', 'RKS-2A'), ('25071602', N'Mahasiswa RKS-2A 2', 'RKS-2A'),
    ('25071701', N'Mahasiswa RKS-3A 1', 'RKS-3A'), ('25071702', N'Mahasiswa RKS-3A 2', 'RKS-3A'),
    ('25071801', N'Mahasiswa RKS-3B 1', 'RKS-3B'), ('25071802', N'Mahasiswa RKS-3B 2', 'RKS-3B');
INSERT INTO dbo.mahasiswa (nim, nama, kelas_id)
SELECT s.nim, s.nama, k.id
FROM @mhs_seed s
JOIN dbo.kelas k ON k.kode = s.kelas_kode
WHERE NOT EXISTS (SELECT 1 FROM dbo.mahasiswa m WHERE m.nim = s.nim);

-- Kuesioner awal (27 pertanyaan)
IF NOT EXISTS (SELECT 1 FROM dbo.kuesioner WHERE semester = '2026/2027-Ganjil')
BEGIN
    INSERT INTO dbo.kuesioner (semester, nama, status)
    VALUES ('2026/2027-Ganjil', N'EDOM 2026/2027-Ganjil', 'aktif');
    DECLARE @kid_awal INT = SCOPE_IDENTITY();
    DECLARE @q_seed TABLE (kode VARCHAR(30), urutan INT, teks NVARCHAR(1000));
    INSERT INTO @q_seed (kode, urutan, teks) VALUES
        ('pedagogik', 1, N'Kesiapan memberikan kuliah dan/atau praktek/praktikum'),
        ('pedagogik', 2, N'Keteraturan dan ketertiban penyelenggaraan perkuliahan'),
        ('pedagogik', 3, N'Kemampuan menghidupkan suasana kelas'),
        ('pedagogik', 4, N'Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas'),
        ('pedagogik', 5, N'Pemanfaatan media dan teknologi pembelajaran'),
        ('pedagogik', 6, N'Keanekaragaman cara pengukuran/penilaian hasil belajar'),
        ('pedagogik', 7, N'Pemberian umpan balik terhadap tugas/penilaian'),
        ('pedagogik', 8, N'Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah'),
        ('pedagogik', 9, N'Kesesuaian nilai yang diberikan dengan hasil belajar'),
        ('profesional', 1, N'Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)'),
        ('profesional', 2, N'Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi'),
        ('profesional', 3, N'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain'),
        ('profesional', 4, N'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan'),
        ('profesional', 5, N'Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)'),
        ('profesional', 6, N'Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan'),
        ('profesional', 7, N'Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen'),
        ('profesional', 8, N'Kemampuan menggunakan beragam teknologi komunikasi'),
        ('kepribadian', 1, N'Kewibawaan sebagai pribadi dosen'),
        ('kepribadian', 2, N'Kearifan dalam mengambil keputusan'),
        ('kepribadian', 3, N'Menjadi contoh dalam bersikap dan berperilaku'),
        ('kepribadian', 4, N'Satu kata dan tindakan'),
        ('kepribadian', 5, N'Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi'),
        ('kepribadian', 6, N'Adil dalam memperlakukan mahasiswa'),
        ('sosial', 1, N'Kemampuan menyampaikan pendapat'),
        ('sosial', 2, N'Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa'),
        ('sosial', 3, N'Mengenal dengan baik mahasiswa yang mengikuti kuliahnya'),
        ('sosial', 4, N'Toleransi terhadap keberagaman mahasiswa');
    INSERT INTO dbo.pertanyaan (kuesioner_id, kompetensi_id, urutan, teks)
    SELECT @kid_awal, c.id, q.urutan, q.teks
    FROM @q_seed q
    JOIN dbo.kompetensi c ON c.kode = q.kode;
END

-- Penugasan contoh
DECLARE @pen_seed TABLE (kelas VARCHAR(30), id_dosen VARCHAR(30), nama_dosen NVARCHAR(120), matkul NVARCHAR(120), semester VARCHAR(30), total_mhs INT);
INSERT INTO @pen_seed (kelas, id_dosen, nama_dosen, matkul, semester, total_mhs) VALUES
    ('TI-3C',  '19750101', N'Dr. Budi Santoso, M.Kom.',   N'Pemrograman Visual', '2026/2027-Ganjil', 2),
    ('TI-3A',  '19800101', N'Dr. Siti Aminah, M.T.',      N'Sistem Operasi',     '2026/2027-Ganjil', 2),
    ('TMJ-3A', '19820315', N'Andi Wijaya, S.Kom., M.Cs.', N'Teknologi Web',      '2026/2027-Ganjil', 2);
INSERT INTO dbo.penugasan (kelas, id_dosen, nama_dosen, matkul, semester, total_mhs)
SELECT s.kelas, s.id_dosen, s.nama_dosen, s.matkul, s.semester, s.total_mhs
FROM @pen_seed s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.penugasan p
    WHERE p.kelas = s.kelas AND p.id_dosen = s.id_dosen AND p.matkul = s.matkul AND p.semester = s.semester
);
GO
