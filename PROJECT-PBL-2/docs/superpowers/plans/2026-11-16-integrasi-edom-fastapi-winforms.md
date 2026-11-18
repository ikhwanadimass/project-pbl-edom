# EDOM Integration & Modernization Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Mengintegrasikan backend FastAPI dengan frontend VB.NET WinForms, menerapkan autentikasi, dan memodernisasi tampilan UI.

**Architecture:** Backend bertindak sebagai sumber data tunggal (Single Source of Truth) via REST API. Frontend berkomunikasi menggunakan modul `ApiService` berbasis `HttpClient`. UI diperbarui menjadi Flat Design dengan kontrol dinamis.

**Tech Stack:** Python (FastAPI, SQLAlchemy, JWT), VB.NET (WinForms, Newtonsoft.Json, HttpClient).

**Spec:** `docs/superpowers/specs/2026-11-16-integrasi-edom-design.md` (Design doc yang telah disetujui di percakapan).

## Global Constraints

- Backend harus menggunakan port `8000`.
- Format semester wajib `YYYY/YYYY-Ganjil` (pakai tanda hubung).
- Auth admin menggunakan `X-API-Key`, mahasiswa/dosen menggunakan JWT atau token-based login.
- VB.NET tidak boleh menggunakan SQL Connection langsung untuk operasional harian.

## Review Focus

- **JSON Parsing Errors:** Pastikan `ApiService` di VB.NET dapat menangani error 400/422 dari FastAPI dengan pesan yang ramah pengguna.
- **Dynamic Controls:** Form kuesioner harus bisa merender soal sebanyak apapun yang dikirim dari API tanpa pecah layout.
- **Auth Persistence:** Token harus tersimpan selama sesi aplikasi berjalan agar tidak perlu login ulang setiap buka form.
- **Semester Normalization:** Pastikan input semester di UI mahasiswa (`2026/2027 Ganjil`) diconvert menjadi format API (`2026/2027-Ganjil`).
- **Fuzzy Accuracy:** Verifikasi hasil fuzzy di UI dosen sama persis dengan yang dihitung di backend.

---

## Task 1: Backend Auth & User Enhancement

**Files:**
- Create: `backend/app/routers/auth.py`
- Modify: `backend/app/models.py`, `backend/app/main.py`, `backend/app/schemas.py`
- Test: `backend/tests/test_auth.py`

**Interfaces:**
- Produces: `POST /auth/login` yang mengembalikan token dan role.

- [ ] **Step 1: Update models.py** - Tambahkan model `User` dengan field `username`, `hashed_password`, `role` (admin/dosen/mahasiswa), dan `nim_nip` (FK ke profil).
- [ ] **Step 2: Implementasi hashing password** - Gunakan `passlib[bcrypt]`.
- [ ] **Step 3: Buat router auth.py** - Implementasi login logic.
- [ ] **Step 4: Integrasi di main.py** - Include router auth.
- [ ] **Step 5: Test login** - Pastikan token dikembalikan untuk user yang valid.

---

## Task 2: VB.NET ApiService & Login Integration

**Files:**
- Create: `Modules/ApiService.vb`, `Modules/ModSession.vb`
- Modify: `FormLogin.vb`

**Interfaces:**
- Consumes: `POST /auth/login` dari Task 1.
- Produces: Fungsi global `ApiService.GetAsync()`, `ApiService.PostAsync()`, dan variabel `ModSession.CurrentUser`.

- [ ] **Step 1: Buat ApiService.vb** - Implementasi `HttpClient` dengan penanganan header `Authorization` (Bearer token).
- [ ] **Step 2: Buat ModSession.vb** - Untuk menyimpan info user yang sedang login (NIM, Nama, Token).
- [ ] **Step 3: Update FormLogin.vb** - Ubah logic login dari SQL langsung ke panggil `ApiService.PostAsync("/auth/login")`.
- [ ] **Step 4: Test Login UI** - Pastikan bisa masuk ke dashboard yang sesuai role-nya.

---

## Task 3: Integrasi Kuesioner Mahasiswa (Dynamic)

**Files:**
- Modify: `Forms/Mahasiswa/FormMahasiswaDashboard.vb`, `Forms/Mahasiswa/FormIsiKuesioner.vb`

**Interfaces:**
- Consumes: `GET /penugasan`, `GET /penugasan/{pid}/kuesioner`, `POST /penugasan/{pid}/evaluasi`.

- [ ] **Step 1: Load Dashboard Mahasiswa** - Ambil data dari `/penugasan?nim=xxx` via API, isi ke DataGridView.
- [ ] **Step 2: Dynamic Kuesioner** - Di `FormIsiKuesioner`, hapus kontrol soal statis. Buat fungsi untuk create `Label` dan `RadioButton` secara runtime berdasarkan data kuesioner dari API.
- [ ] **Step 3: Submit Evaluasi** - Kumpulkan jawaban mahasiswa, kirim via `POST /penugasan/{pid}/evaluasi`.
- [ ] **Step 4: Test Alur Mahasiswa** - Pastikan kuesioner terisi dan tersimpan di database backend.

---

## Task 4: Integrasi Hasil Dosen & Admin

**Files:**
- Modify: `Forms/Dosen/HalamanDosen.vb`, `Forms/Admin/FormAdminKelolaEdom.vb`

**Interfaces:**
- Consumes: `GET /hasil/dosen/{id}`, `/admin/penugasan`, `/admin/akses`.

- [ ] **Step 1: Halaman Dosen** - Ganti query SQL lama dengan call API `/hasil/dosen/{id}`. Tampilkan hasil fuzzy (label dan skor).
- [ ] **Step 2: Admin Kelola EDOM** - Hubungkan tombol "Buka/Tutup EDOM" ke API `/admin/akses`.
- [ ] **Step 3: Admin Penugasan** - Implementasi CRUD penugasan melalui API `/admin/penugasan`.
- [ ] **Step 4: Test Verifikasi Hasil** - Pastikan rekapitulasi data akurat.

---

## Task 5: UI Modernization (Flat Design)

**Files:**
- Modify: Semua file `.vb` Form utama.

- [ ] **Step 1: Global Style Update** - Atur `FormBorderStyle` ke `None` (opsional untuk custom border) atau gunakan `FlatAppearance` pada semua Button.
- [ ] **Step 2: Color Palette** - Gunakan Biru Navy (#001f3f) dan Kuning Emas (#ffcc00) sebagai aksen utama.
- [ ] **Step 3: Font Modernization** - Ubah font default ke `Segoe UI`, size 9pt atau 10pt.
- [ ] **Step 4: Dashboard Cleanup** - Perbaiki spacing dan padding pada dashboard mahasiswa dan admin agar lebih lega.
- [ ] **Step 5: Final Review** - Pastikan semua interaksi terasa responsif.
