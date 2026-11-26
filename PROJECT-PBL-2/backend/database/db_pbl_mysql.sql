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
    PRIMARY KEY (id),
    CONSTRAINT uq_app_users_username UNIQUE (username),
    INDEX ix_app_users_username (username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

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
    CONSTRAINT ck_edom_nilai CHECK (nilai BETWEEN 1 AND 3)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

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
    CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 3),
    CONSTRAINT uq_jawaban_evaluasi_pertanyaan UNIQUE (evaluasi_id, pertanyaan_id),
    INDEX ix_jawaban_evaluasi_id   (evaluasi_id),
    INDEX ix_jawaban_pertanyaan_id (pertanyaan_id),
    CONSTRAINT fk_jawaban_evaluasi   FOREIGN KEY (evaluasi_id)   REFERENCES evaluasi (id),
    CONSTRAINT fk_jawaban_pertanyaan FOREIGN KEY (pertanyaan_id) REFERENCES pertanyaan (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Pengaturan global, mis. kuisioner_open = true/false (tombol buka/tutup akses)
CREATE TABLE IF NOT EXISTS pengaturan (
    `key`   VARCHAR(50)  NOT NULL,
    `value` VARCHAR(200) NOT NULL,
    PRIMARY KEY (`key`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/* ---------------------------------------------------------------------------
   C. DATA CONTOH  (hapus bagian ini bila tidak diperlukan)
   Akun dari PROJECT_CONTEXT.md; ganti password sebelum dipakai sungguhan.
   --------------------------------------------------------------------------- */
INSERT IGNORE INTO users (nim, nama, password) VALUES
    ('admin', 'Danar Gading (Admin)', 'admin'),
    ('19750101', 'Dosen Contoh', '123'),
    ('2507411056', 'Danar Gading', '123');

-- Satu Penugasan contoh agar bisa langsung dicoba
INSERT IGNORE INTO penugasan (kelas, id_dosen, nama_dosen, matkul, semester, total_mhs) VALUES
    ('TI-3C', '19750101', 'Dosen Contoh', 'Kecerdasan Buatan', '2026/2027-Ganjil', 30);
