/* ==========================================================================
   db_pbl_mysql.sql  -  Database EDOM (MySQL 8.0+ / MariaDB 10.5+)

   Cara pakai:
     mysql -u root -p < database/db_pbl_mysql.sql
     atau jalankan isi skrip ini lewat MySQL Workbench / phpMyAdmin / DBeaver.

   Aman dijalankan berulang kali (CREATE ... IF NOT EXISTS & INSERT IGNORE).

   Isi:
     A. Tabel yang sudah dipakai aplikasi VB.NET : users, edom (lama)
     B. Tabel baru untuk backend Python        : app_users, kompetensi, kuesioner,
                                                  pertanyaan, penugasan, evaluasi,
                                                  jawaban, pengaturan
     C. Data contoh (akun login + 1 Penugasan)   - hapus jika tidak perlu

   Catatan: isi tabel kompetensi, pengaturan, dan kuesioner awal 27 butir TIDAK
   ditulis di sini; backend mengisinya sendiri saat pertama dijalankan
   (app/seed.py) supaya daftar pertanyaan hanya punya satu sumber.
   ========================================================================== */

CREATE DATABASE IF NOT EXISTS db_pbl
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE db_pbl;

/* ---------------------------------------------------------------------------
   A. TABEL APLIKASI VB.NET
   --------------------------------------------------------------------------- */

-- Akun login (FormLogin.vb). Password masih plaintext sesuai aplikasi saat ini.
CREATE TABLE IF NOT EXISTS users (
    nim      VARCHAR(30)  NOT NULL,
    nama     VARCHAR(100) NOT NULL,
    password VARCHAR(100) NOT NULL,
    PRIMARY KEY (nim)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Akun autentikasi backend; terpisah dari tabel users legacy agar skema lama tetap utuh.
CREATE TABLE IF NOT EXISTS app_users (
    id              INT AUTO_INCREMENT NOT NULL,
    username        VARCHAR(50)  NOT NULL,
    hashed_password VARCHAR(255) NOT NULL,
    role            VARCHAR(20)  NOT NULL,
    nim_nip         VARCHAR(30)  NULL,
    nama            VARCHAR(120) NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_app_users_username UNIQUE (username),
    INDEX ix_app_users_username (username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Migrasi idempoten kolom nama untuk database MySQL 8.0+ / MariaDB 10.5+ yang sudah ada.
SET @app_users_has_nama := (
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'app_users'
      AND COLUMN_NAME = 'nama'
);
SET @sql_add_app_users_nama := IF(
    @app_users_has_nama = 0,
    'ALTER TABLE app_users ADD COLUMN nama VARCHAR(120) NULL',
    'SELECT 1'
);
PREPARE stmt_add_app_users_nama FROM @sql_add_app_users_nama;
EXECUTE stmt_add_app_users_nama;
DEALLOCATE PREPARE stmt_add_app_users_nama;

-- LEGACY: hasil EDOM per kompetensi (dipakai HalamanDosen.vb versi lama).
-- Backend baru memakai tabel evaluasi + jawaban; tabel ini dibiarkan agar aplikasi lama tidak error.
CREATE TABLE IF NOT EXISTS edom (
    id                  INT AUTO_INCREMENT NOT NULL,
    id_dosen            VARCHAR(30)  NOT NULL,
    nim                 VARCHAR(30)  NOT NULL,
    matkul              VARCHAR(120) NOT NULL,
    kelas               VARCHAR(30)  NOT NULL,
    semester            VARCHAR(30)  NOT NULL,
    kategori_kompetensi VARCHAR(30)  NOT NULL,
    nilai               INT          NOT NULL,
    total_mhs           INT          NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_edom_nilai CHECK (nilai BETWEEN 1 AND 5)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Migrasi idempoten skala 1-3 -> 1-5 untuk tabel edom pada MySQL 8.0+ / MariaDB 10.5+ yang sudah ada.
SET @edom_old_scale := (
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.CHECK_CONSTRAINTS
    WHERE CONSTRAINT_SCHEMA = DATABASE()
      AND CONSTRAINT_NAME = 'ck_edom_nilai'
      AND CHECK_CLAUSE LIKE '%3%'
      AND CHECK_CLAUSE NOT LIKE '%5%'
);
SET @sql_drop_ck_edom := IF(
    @edom_old_scale > 0,
    'ALTER TABLE edom DROP CONSTRAINT ck_edom_nilai',
    'SELECT 1'
);
PREPARE stmt_drop_ck_edom FROM @sql_drop_ck_edom;
EXECUTE stmt_drop_ck_edom;
DEALLOCATE PREPARE stmt_drop_ck_edom;

SET @sql_mig_edom := IF(
    @edom_old_scale > 0,
    'UPDATE edom SET nilai = CASE nilai WHEN 1 THEN 1 WHEN 2 THEN 3 WHEN 3 THEN 5 ELSE nilai END',
    'SELECT 1'
);
PREPARE stmt_mig_edom FROM @sql_mig_edom;
EXECUTE stmt_mig_edom;
DEALLOCATE PREPARE stmt_mig_edom;

SET @sql_add_ck_edom := IF(
    @edom_old_scale > 0,
    'ALTER TABLE edom ADD CONSTRAINT ck_edom_nilai CHECK (nilai BETWEEN 1 AND 5)',
    'SELECT 1'
);
PREPARE stmt_add_ck_edom FROM @sql_add_ck_edom;
EXECUTE stmt_add_ck_edom;
DEALLOCATE PREPARE stmt_add_ck_edom;

/* ---------------------------------------------------------------------------
   B. TABEL BACKEND PYTHON (cocok dengan app/models.py)
   --------------------------------------------------------------------------- */

-- 4 kompetensi tetap = 4 variabel input fuzzy
CREATE TABLE IF NOT EXISTS kompetensi (
    id     INT AUTO_INCREMENT NOT NULL,
    kode   VARCHAR(30) NOT NULL,
    nama   VARCHAR(60) NOT NULL,
    urutan INT         NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_kompetensi_kode UNIQUE (kode)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Satu set pertanyaan EDOM untuk satu semester. status: draft | aktif | arsip
CREATE TABLE IF NOT EXISTS kuesioner (
    id         INT AUTO_INCREMENT NOT NULL,
    semester   VARCHAR(30)  NOT NULL,
    nama       VARCHAR(120) NOT NULL,
    status     VARCHAR(10)  NOT NULL DEFAULT 'draft',
    created_at DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT ck_kuesioner_status CHECK (status IN ('draft', 'aktif', 'arsip')),
    INDEX ix_kuesioner_semester (semester)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS pertanyaan (
    id            INT AUTO_INCREMENT NOT NULL,
    kuesioner_id  INT           NOT NULL,
    kompetensi_id INT           NOT NULL,
    urutan        INT           NOT NULL, -- urutan di dalam kompetensinya
    teks          VARCHAR(1000) NOT NULL,
    PRIMARY KEY (id),
    INDEX ix_pertanyaan_kuesioner_id (kuesioner_id),
    CONSTRAINT fk_pertanyaan_kuesioner  FOREIGN KEY (kuesioner_id)  REFERENCES kuesioner (id),
    CONSTRAINT fk_pertanyaan_kompetensi FOREIGN KEY (kompetensi_id) REFERENCES kompetensi (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Penugasan: kelas + dosen + mata kuliah + semester (FormAdminKelolaEdom)
CREATE TABLE IF NOT EXISTS penugasan (
    id         INT AUTO_INCREMENT NOT NULL,
    kelas      VARCHAR(30)  NOT NULL,
    id_dosen   VARCHAR(30)  NOT NULL,     -- NIP, sama dengan users.nim
    nama_dosen VARCHAR(120) NOT NULL,
    matkul     VARCHAR(120) NOT NULL,
    semester   VARCHAR(30)  NOT NULL,     -- format 2026/2027-Ganjil
    total_mhs  INT          NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_penugasan UNIQUE (kelas, id_dosen, matkul, semester),
    INDEX ix_penugasan_kelas    (kelas),
    INDEX ix_penugasan_id_dosen (id_dosen),
    INDEX ix_penugasan_semester (semester)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Satu mahasiswa mengisi satu Penugasan (maksimal sekali)
CREATE TABLE IF NOT EXISTS evaluasi (
    id           INT AUTO_INCREMENT NOT NULL,
    penugasan_id INT           NOT NULL,
    kuesioner_id INT           NOT NULL,
    nim          VARCHAR(30)   NOT NULL,
    saran        VARCHAR(2000) NULL,
    created_at   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT uq_evaluasi_penugasan_nim UNIQUE (penugasan_id, nim),
    INDEX ix_evaluasi_penugasan_id (penugasan_id),
    INDEX ix_evaluasi_kuesioner_id (kuesioner_id),
    INDEX ix_evaluasi_nim          (nim),
    CONSTRAINT fk_evaluasi_penugasan FOREIGN KEY (penugasan_id) REFERENCES penugasan (id),
    CONSTRAINT fk_evaluasi_kuesioner FOREIGN KEY (kuesioner_id) REFERENCES kuesioner (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS jawaban (
    id            INT AUTO_INCREMENT NOT NULL,
    evaluasi_id   INT NOT NULL,
    pertanyaan_id INT NOT NULL,
    nilai         INT NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 5),
    CONSTRAINT uq_jawaban_evaluasi_pertanyaan UNIQUE (evaluasi_id, pertanyaan_id),
    INDEX ix_jawaban_evaluasi_id   (evaluasi_id),
    INDEX ix_jawaban_pertanyaan_id (pertanyaan_id),
    CONSTRAINT fk_jawaban_evaluasi   FOREIGN KEY (evaluasi_id)   REFERENCES evaluasi (id),
    CONSTRAINT fk_jawaban_pertanyaan FOREIGN KEY (pertanyaan_id) REFERENCES pertanyaan (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Migrasi idempoten skala 1-3 -> 1-5 untuk tabel jawaban pada MySQL 8.0+ / MariaDB 10.5+ yang sudah ada.
SET @jawaban_old_scale := (
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.CHECK_CONSTRAINTS
    WHERE CONSTRAINT_SCHEMA = DATABASE()
      AND CONSTRAINT_NAME = 'ck_jawaban_nilai'
      AND CHECK_CLAUSE LIKE '%3%'
      AND CHECK_CLAUSE NOT LIKE '%5%'
);
SET @sql_drop_ck_jawaban := IF(
    @jawaban_old_scale > 0,
    'ALTER TABLE jawaban DROP CONSTRAINT ck_jawaban_nilai',
    'SELECT 1'
);
PREPARE stmt_drop_ck_jawaban FROM @sql_drop_ck_jawaban;
EXECUTE stmt_drop_ck_jawaban;
DEALLOCATE PREPARE stmt_drop_ck_jawaban;

SET @sql_mig_jawaban := IF(
    @jawaban_old_scale > 0,
    'UPDATE jawaban SET nilai = CASE nilai WHEN 1 THEN 1 WHEN 2 THEN 3 WHEN 3 THEN 5 ELSE nilai END',
    'SELECT 1'
);
PREPARE stmt_mig_jawaban FROM @sql_mig_jawaban;
EXECUTE stmt_mig_jawaban;
DEALLOCATE PREPARE stmt_mig_jawaban;

SET @sql_add_ck_jawaban := IF(
    @jawaban_old_scale > 0,
    'ALTER TABLE jawaban ADD CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 5)',
    'SELECT 1'
);
PREPARE stmt_add_ck_jawaban FROM @sql_add_ck_jawaban;
EXECUTE stmt_add_ck_jawaban;
DEALLOCATE PREPARE stmt_add_ck_jawaban;

-- Pengaturan global, mis. kuisioner_open = true/false (tombol buka/tutup akses)
CREATE TABLE IF NOT EXISTS pengaturan (
    `key`   VARCHAR(50)  NOT NULL,
    `value` VARCHAR(200) NOT NULL,
    PRIMARY KEY (`key`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/* ---------------------------------------------------------------------------
   B2. TABEL MASTER AKADEMIK & PERIODE EDOM
   --------------------------------------------------------------------------- */
CREATE TABLE IF NOT EXISTS prodi (
    id      INT AUTO_INCREMENT NOT NULL,
    kode    VARCHAR(20)  NOT NULL,
    nama    VARCHAR(120) NOT NULL,
    jenjang VARCHAR(10)  NOT NULL DEFAULT 'D4',
    PRIMARY KEY (id),
    CONSTRAINT uq_prodi_kode UNIQUE (kode),
    INDEX ix_prodi_kode (kode)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS kelas (
    id          INT AUTO_INCREMENT NOT NULL,
    kode        VARCHAR(30) NOT NULL,
    prodi_id    INT         NOT NULL,
    semester_ke INT         NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_kelas_kode UNIQUE (kode),
    INDEX ix_kelas_kode (kode),
    INDEX ix_kelas_prodi_id (prodi_id),
    CONSTRAINT fk_kelas_prodi FOREIGN KEY (prodi_id) REFERENCES prodi (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS dosen (
    id       INT AUTO_INCREMENT NOT NULL,
    nip      VARCHAR(30)  NOT NULL,
    nama     VARCHAR(120) NOT NULL,
    prodi_id INT          NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_dosen_nip UNIQUE (nip),
    INDEX ix_dosen_nip (nip),
    CONSTRAINT fk_dosen_prodi FOREIGN KEY (prodi_id) REFERENCES prodi (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS mahasiswa (
    id       INT AUTO_INCREMENT NOT NULL,
    nim      VARCHAR(30)  NOT NULL,
    nama     VARCHAR(120) NOT NULL,
    kelas_id INT          NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_mahasiswa_nim UNIQUE (nim),
    INDEX ix_mahasiswa_nim (nim),
    INDEX ix_mahasiswa_kelas_id (kelas_id),
    CONSTRAINT fk_mahasiswa_kelas FOREIGN KEY (kelas_id) REFERENCES kelas (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS mata_kuliah (
    id   INT AUTO_INCREMENT NOT NULL,
    kode VARCHAR(30)  NOT NULL,
    nama VARCHAR(120) NOT NULL,
    sks  INT          NOT NULL DEFAULT 2,
    PRIMARY KEY (id),
    CONSTRAINT uq_mata_kuliah_kode UNIQUE (kode),
    INDEX ix_mata_kuliah_kode (kode)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS periode_edom (
    id              INT AUTO_INCREMENT NOT NULL,
    semester        VARCHAR(30)  NOT NULL,
    label           VARCHAR(100) NOT NULL,
    tanggal_mulai   DATE         NOT NULL,
    tanggal_selesai DATE         NOT NULL,
    is_active       TINYINT(1)   NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    CONSTRAINT uq_periode_edom_semester UNIQUE (semester),
    INDEX ix_periode_edom_semester (semester)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/* ---------------------------------------------------------------------------
   C. DATA AWAL & CONTOH (idempoten, selaras dengan app/seed.py)
   --------------------------------------------------------------------------- */
INSERT IGNORE INTO users (nim, nama, password) VALUES
    ('admin', 'Danar Gading (Admin)', 'admin'),
    ('19750101', 'Dr. Budi Santoso, M.Kom.', 'password123'),
    ('2507411056', 'Danar Gading', 'password123');

-- Pengaturan global
INSERT IGNORE INTO pengaturan (`key`, `value`) VALUES
    ('kuisioner_open', 'true');

-- 4 Kompetensi tetap
INSERT IGNORE INTO kompetensi (kode, nama, urutan) VALUES
    ('pedagogik', 'Kompetensi Pedagogik', 1),
    ('profesional', 'Kompetensi Profesional', 2),
    ('kepribadian', 'Kompetensi Kepribadian', 3),
    ('sosial', 'Kompetensi Sosial', 4);

-- Periode EDOM
INSERT IGNORE INTO periode_edom (semester, label, tanggal_mulai, tanggal_selesai, is_active) VALUES
    ('2025/2026-Genap', '2025/2026 Genap', '2026-06-01', '2026-06-30', 0),
    ('2026/2027-Ganjil', '2026/2027 Ganjil', '2026-11-01', '2026-12-15', 1);

-- 4 Prodi
INSERT IGNORE INTO prodi (kode, nama, jenjang) VALUES
    ('TI', 'Teknik Informatika', 'D3'),
    ('TMJ', 'Teknik Multimedia dan Jaringan', 'D4'),
    ('TMD', 'Teknik Multimedia Digital', 'D4'),
    ('RKS', 'Rekayasa Keamanan Siber', 'D4');

-- Kelas ganjil & genap
INSERT IGNORE INTO kelas (kode, prodi_id, semester_ke)
SELECT s.kode, p.id, s.semester_ke
FROM (
    SELECT 'TI-1A' AS kode, 'TI' AS pk, 1 AS semester_ke UNION ALL
    SELECT 'TI-2A',  'TI',  2 UNION ALL
    SELECT 'TI-3A',  'TI',  3 UNION ALL
    SELECT 'TI-3B',  'TI',  3 UNION ALL
    SELECT 'TI-3C',  'TI',  3 UNION ALL
    SELECT 'TI-4A',  'TI',  4 UNION ALL
    SELECT 'TMJ-1A', 'TMJ', 1 UNION ALL
    SELECT 'TMJ-2A', 'TMJ', 2 UNION ALL
    SELECT 'TMJ-3A', 'TMJ', 3 UNION ALL
    SELECT 'TMJ-3B', 'TMJ', 3 UNION ALL
    SELECT 'TMD-1A', 'TMD', 1 UNION ALL
    SELECT 'TMD-2A', 'TMD', 2 UNION ALL
    SELECT 'TMD-3A', 'TMD', 3 UNION ALL
    SELECT 'TMD-3B', 'TMD', 3 UNION ALL
    SELECT 'RKS-1A', 'RKS', 1 UNION ALL
    SELECT 'RKS-2A', 'RKS', 2 UNION ALL
    SELECT 'RKS-3A', 'RKS', 3 UNION ALL
    SELECT 'RKS-3B', 'RKS', 3
) s
JOIN prodi p ON p.kode = s.pk;

-- Dosen ber-NIP
INSERT IGNORE INTO dosen (nip, nama, prodi_id)
SELECT s.nip, s.nama, p.id
FROM (
    SELECT '19750101' AS nip, 'Dr. Budi Santoso, M.Kom.' AS nama, 'TI' AS pk UNION ALL
    SELECT '19800101', 'Dr. Siti Aminah, M.T.', 'TI' UNION ALL
    SELECT '19820315', 'Andi Wijaya, S.Kom., M.Cs.', 'TMJ' UNION ALL
    SELECT '19850720', 'Rina Kusuma, S.T., M.Kom.', 'TMD' UNION ALL
    SELECT '19881105', 'Hendra Pratama, M.Kom.', 'RKS'
) s
JOIN prodi p ON p.kode = s.pk;

-- Mata Kuliah
INSERT IGNORE INTO mata_kuliah (kode, nama, sks) VALUES
    ('IF301', 'Kecerdasan Buatan', 3),
    ('IF302', 'Basis Data', 3),
    ('IF303', 'Pemrograman Visual', 3),
    ('IF304', 'Sistem Operasi', 3),
    ('IF305', 'Jaringan Komputer', 3),
    ('IF306', 'Keamanan Siber', 3),
    ('IF307', 'Desain Multimedia', 2),
    ('IF308', 'Teknologi Web', 3);

-- Mahasiswa per Kelas
INSERT IGNORE INTO mahasiswa (nim, nama, kelas_id)
SELECT s.nim, s.nama, k.id
FROM (
    SELECT '25070101' AS nim, 'Mahasiswa TI-1A 1' AS nama, 'TI-1A' AS kk UNION ALL
    SELECT '25070102', 'Mahasiswa TI-1A 2', 'TI-1A' UNION ALL
    SELECT '25070201', 'Mahasiswa TI-2A 1', 'TI-2A' UNION ALL
    SELECT '25070202', 'Mahasiswa TI-2A 2', 'TI-2A' UNION ALL
    SELECT '2023001',  'Bima Pratama', 'TI-3A' UNION ALL
    SELECT '2023002',  'Citra Dewi', 'TI-3A' UNION ALL
    SELECT '25070401', 'Mahasiswa TI-3B 1', 'TI-3B' UNION ALL
    SELECT '25070402', 'Mahasiswa TI-3B 2', 'TI-3B' UNION ALL
    SELECT '2507411056', 'Danar Gading', 'TI-3C' UNION ALL
    SELECT '2507411057', 'Aulia Rahman', 'TI-3C' UNION ALL
    SELECT '25070601', 'Mahasiswa TI-4A 1', 'TI-4A' UNION ALL
    SELECT '25070602', 'Mahasiswa TI-4A 2', 'TI-4A' UNION ALL
    SELECT '25070701', 'Mahasiswa TMJ-1A 1', 'TMJ-1A' UNION ALL
    SELECT '25070702', 'Mahasiswa TMJ-1A 2', 'TMJ-1A' UNION ALL
    SELECT '25070801', 'Mahasiswa TMJ-2A 1', 'TMJ-2A' UNION ALL
    SELECT '25070802', 'Mahasiswa TMJ-2A 2', 'TMJ-2A' UNION ALL
    SELECT '25070901', 'Mahasiswa TMJ-3A 1', 'TMJ-3A' UNION ALL
    SELECT '25070902', 'Mahasiswa TMJ-3A 2', 'TMJ-3A' UNION ALL
    SELECT '25071001', 'Mahasiswa TMJ-3B 1', 'TMJ-3B' UNION ALL
    SELECT '25071002', 'Mahasiswa TMJ-3B 2', 'TMJ-3B' UNION ALL
    SELECT '25071101', 'Mahasiswa TMD-1A 1', 'TMD-1A' UNION ALL
    SELECT '25071102', 'Mahasiswa TMD-1A 2', 'TMD-1A' UNION ALL
    SELECT '25071201', 'Mahasiswa TMD-2A 1', 'TMD-2A' UNION ALL
    SELECT '25071202', 'Mahasiswa TMD-2A 2', 'TMD-2A' UNION ALL
    SELECT '25071301', 'Mahasiswa TMD-3A 1', 'TMD-3A' UNION ALL
    SELECT '25071302', 'Mahasiswa TMD-3A 2', 'TMD-3A' UNION ALL
    SELECT '25071401', 'Mahasiswa TMD-3B 1', 'TMD-3B' UNION ALL
    SELECT '25071402', 'Mahasiswa TMD-3B 2', 'TMD-3B' UNION ALL
    SELECT '25071501', 'Mahasiswa RKS-1A 1', 'RKS-1A' UNION ALL
    SELECT '25071502', 'Mahasiswa RKS-1A 2', 'RKS-1A' UNION ALL
    SELECT '25071601', 'Mahasiswa RKS-2A 1', 'RKS-2A' UNION ALL
    SELECT '25071602', 'Mahasiswa RKS-2A 2', 'RKS-2A' UNION ALL
    SELECT '25071701', 'Mahasiswa RKS-3A 1', 'RKS-3A' UNION ALL
    SELECT '25071702', 'Mahasiswa RKS-3A 2', 'RKS-3A' UNION ALL
    SELECT '25071801', 'Mahasiswa RKS-3B 1', 'RKS-3B' UNION ALL
    SELECT '25071802', 'Mahasiswa RKS-3B 2', 'RKS-3B'
) s
JOIN kelas k ON k.kode = s.kk;

-- Kuesioner awal (27 pertanyaan)
INSERT INTO kuesioner (semester, nama, status)
SELECT '2026/2027-Ganjil', 'EDOM 2026/2027-Ganjil', 'aktif'
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM kuesioner WHERE semester = '2026/2027-Ganjil');

SET @kid_awal := (SELECT id FROM kuesioner WHERE semester = '2026/2027-Ganjil' ORDER BY id LIMIT 1);

INSERT INTO pertanyaan (kuesioner_id, kompetensi_id, urutan, teks)
SELECT @kid_awal, c.id, q.urutan, q.teks
FROM (
    SELECT 'pedagogik' AS kode, 1 AS urutan, 'Kesiapan memberikan kuliah dan/atau praktek/praktikum' AS teks UNION ALL
    SELECT 'pedagogik', 2, 'Keteraturan dan ketertiban penyelenggaraan perkuliahan' UNION ALL
    SELECT 'pedagogik', 3, 'Kemampuan menghidupkan suasana kelas' UNION ALL
    SELECT 'pedagogik', 4, 'Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas' UNION ALL
    SELECT 'pedagogik', 5, 'Pemanfaatan media dan teknologi pembelajaran' UNION ALL
    SELECT 'pedagogik', 6, 'Keanekaragaman cara pengukuran/penilaian hasil belajar' UNION ALL
    SELECT 'pedagogik', 7, 'Pemberian umpan balik terhadap tugas/penilaian' UNION ALL
    SELECT 'pedagogik', 8, 'Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah' UNION ALL
    SELECT 'pedagogik', 9, 'Kesesuaian nilai yang diberikan dengan hasil belajar' UNION ALL
    SELECT 'profesional', 1, 'Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)' UNION ALL
    SELECT 'profesional', 2, 'Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi' UNION ALL
    SELECT 'profesional', 3, 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain' UNION ALL
    SELECT 'profesional', 4, 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan' UNION ALL
    SELECT 'profesional', 5, 'Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)' UNION ALL
    SELECT 'profesional', 6, 'Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan' UNION ALL
    SELECT 'profesional', 7, 'Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen' UNION ALL
    SELECT 'profesional', 8, 'Kemampuan menggunakan beragam teknologi komunikasi' UNION ALL
    SELECT 'kepribadian', 1, 'Kewibawaan sebagai pribadi dosen' UNION ALL
    SELECT 'kepribadian', 2, 'Kearifan dalam mengambil keputusan' UNION ALL
    SELECT 'kepribadian', 3, 'Menjadi contoh dalam bersikap dan berperilaku' UNION ALL
    SELECT 'kepribadian', 4, 'Satu kata dan tindakan' UNION ALL
    SELECT 'kepribadian', 5, 'Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi' UNION ALL
    SELECT 'kepribadian', 6, 'Adil dalam memperlakukan mahasiswa' UNION ALL
    SELECT 'sosial', 1, 'Kemampuan menyampaikan pendapat' UNION ALL
    SELECT 'sosial', 2, 'Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa' UNION ALL
    SELECT 'sosial', 3, 'Mengenal dengan baik mahasiswa yang mengikuti kuliahnya' UNION ALL
    SELECT 'sosial', 4, 'Toleransi terhadap keberagaman mahasiswa'
) q
JOIN kompetensi c ON c.kode = q.kode
WHERE NOT EXISTS (
    SELECT 1 FROM pertanyaan p
    WHERE p.kuesioner_id = @kid_awal AND p.kompetensi_id = c.id AND p.urutan = q.urutan
);

-- Penugasan contoh
INSERT IGNORE INTO penugasan (kelas, id_dosen, nama_dosen, matkul, semester, total_mhs) VALUES
    ('TI-3C',  '19750101', 'Dr. Budi Santoso, M.Kom.',   'Pemrograman Visual', '2026/2027-Ganjil', 2),
    ('TI-3A',  '19800101', 'Dr. Siti Aminah, M.T.',      'Sistem Operasi',     '2026/2027-Ganjil', 2),
    ('TMJ-3A', '19820315', 'Andi Wijaya, S.Kom., M.Cs.', 'Teknologi Web',      '2026/2027-Ganjil', 2);
