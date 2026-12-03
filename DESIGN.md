---
name: EDOM — Modern Windows 11 Desktop Design System
description: Sistem desain antarmuka desktop VB.NET WinForms bergaya Modern Windows 11 Workspace untuk Evaluasi Dosen Oleh Mahasiswa (EDOM) dengan identitas Brand Teal (#0C7D9E) dan Academic Gold (#FFCC00).
colors:
  brand-teal: "#0C7D9E"
  brand-teal-hover: "#096885"
  brand-teal-deep: "#064559"
  brand-teal-soft: "#E6F4F8"
  brand-teal-tint: "#D4ECF4"
  academic-gold: "#FFCC00"
  sidebar-hover: "#128DB0"
  sidebar-active: "#1A97BA"
  sidebar-footer: "#085C75"
  sidebar-divider: "#258FAD"
  sidebar-text: "#E6F4F8"
  sidebar-muted: "#B8E1EE"
  deep-ink-navy: "#0B1F3A"
  slate-body: "#334155"
  slate-secondary: "#5B6B82"
  slate-muted: "#737780"
  slate-placeholder: "#94A3B8"
  cool-mica-canvas: "#F3F6FA"
  surface-white: "#FFFFFF"
  surface-subtle: "#F1F5F9"
  input-idle-bg: "#F8FAFC"
  border-hairline: "#DDE5EE"
  border-row: "#EDF2F7"
  status-success: "#15803D"
  status-success-hover: "#166534"
  status-success-soft: "#DCFCE7"
  status-success-border: "#BBF7D0"
  status-warning: "#B45309"
  status-warning-text: "#92400E"
  status-warning-soft: "#FEF3C7"
  status-warning-banner: "#FFFBEB"
  status-warning-border: "#FCD34D"
  status-danger: "#DC2626"
  status-danger-hover: "#B91C1C"
  status-danger-soft: "#FEE2E2"
  status-danger-soft-hover: "#FECACA"
  status-info: "#0369A1"
  status-info-soft: "#E0F2FE"
typography:
  display:
    fontFamily: "DM Sans, Segoe UI Variable Display, Segoe UI"
    fontSize: "17.5pt"
    fontWeight: 700
    lineHeight: 1.25
  headline:
    fontFamily: "DM Sans, Segoe UI Variable Display, Segoe UI"
    fontSize: "14.5pt"
    fontWeight: 700
    lineHeight: 1.3
  title:
    fontFamily: "DM Sans, Segoe UI Variable Text, Segoe UI"
    fontSize: "11pt"
    fontWeight: 700
    lineHeight: 1.35
  body:
    fontFamily: "DM Sans, Segoe UI Variable Text, Segoe UI"
    fontSize: "9pt"
    fontWeight: 400
    lineHeight: 1.45
  label:
    fontFamily: "DM Sans, Segoe UI Variable Text, Segoe UI"
    fontSize: "8.25pt"
    fontWeight: 700
    lineHeight: 1.3
  mono:
    fontFamily: "IBM Plex Mono, Cascadia Mono, Consolas"
    fontSize: "9pt"
    fontWeight: 700
    lineHeight: 1.4
rounded:
  control: "8px"
  card: "10px"
  login-card: "16px"
  pill: "999px"
spacing:
  xs: "4px"
  sm: "8px"
  md: "12px"
  lg: "16px"
  xl: "24px"
components:
  button-primary:
    backgroundColor: "{colors.brand-teal}"
    textColor: "{colors.surface-white}"
    typography: "{typography.body}"
    rounded: "{rounded.control}"
    padding: "8px 16px"
  button-primary-hover:
    backgroundColor: "{colors.brand-teal-hover}"
    textColor: "{colors.surface-white}"
  button-primary-active:
    backgroundColor: "{colors.brand-teal-deep}"
    textColor: "{colors.surface-white}"
  button-secondary:
    backgroundColor: "{colors.surface-subtle}"
    textColor: "{colors.slate-body}"
    typography: "{typography.body}"
    rounded: "{rounded.control}"
    padding: "8px 16px"
  button-secondary-hover:
    backgroundColor: "#EBF0F7"
    textColor: "{colors.slate-body}"
  button-success:
    backgroundColor: "{colors.status-success}"
    textColor: "{colors.surface-white}"
    rounded: "{rounded.control}"
    padding: "8px 16px"
  button-danger:
    backgroundColor: "{colors.status-danger}"
    textColor: "{colors.surface-white}"
    rounded: "{rounded.control}"
    padding: "8px 16px"
  button-danger-soft:
    backgroundColor: "{colors.status-danger-soft}"
    textColor: "{colors.status-danger-hover}"
    rounded: "{rounded.control}"
    padding: "8px 16px"
  card-default:
    backgroundColor: "{colors.surface-white}"
    textColor: "{colors.deep-ink-navy}"
    rounded: "{rounded.card}"
    padding: "16px"
  card-login:
    backgroundColor: "{colors.surface-white}"
    textColor: "{colors.deep-ink-navy}"
    rounded: "{rounded.login-card}"
    padding: "24px"
  input-default:
    backgroundColor: "{colors.input-idle-bg}"
    textColor: "{colors.deep-ink-navy}"
    typography: "{typography.body}"
    rounded: "{rounded.control}"
    padding: "8px 12px"
  nav-sidebar-item:
    backgroundColor: "{colors.brand-teal}"
    textColor: "{colors.sidebar-text}"
    typography: "{typography.body}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  nav-sidebar-item-active:
    backgroundColor: "{colors.sidebar-active}"
    textColor: "{colors.surface-white}"
    typography: "{typography.body}"
    rounded: "{rounded.control}"
  status-pill:
    backgroundColor: "{colors.status-success-soft}"
    textColor: "{colors.status-success}"
    typography: "{typography.label}"
    rounded: "{rounded.pill}"
    padding: "4px 12px"
---

# Design System: EDOM — Modern Windows 11 Desktop Design System

## Overview

**Creative North Star: "The Precision Academic Workspace"**

Sistem desain EDOM mengadopsi bahasa antarmuka **Modern Windows 11 Workspace** untuk aplikasi desktop VB.NET WinForms di lingkungan Jurusan Teknik Informatika dan Komputer. Seluruh peran—Admin, Dosen, dan Mahasiswa—bekerja di dalam satu kerangka visual yang tenang, responsif terhadap ukuran layar (*resizable* & *maximizable*), dan berwibawa secara akademik.

Identitas warna utama **Brand Teal** (`brand-teal`) dan aksen **Academic Gold** (`academic-gold`) dipertahankan sepenuhnya, kini dipadukan dengan kanvas sejuk bernuansa Mica (`cool-mica-canvas`), kartu putih membulat anti-aliased (`10px`), tombol dan input modern (`8px`), badge status berbentuk pil, visualisasi GDI+ kustom (ring donat partisipasi Prodi dan bar progres Kompetensi), serta sistem ikon vektor GDI+ seragam tanpa emoji.

**Key Characteristics:**
- Permukaan kartu putih bersih ber-radius `10px` dengan garis tepi 1px (`#DDE5EE`) di atas kanvas Cool Mica (`#F3F6FA`).
- Kontrol interaktif modern ber-radius `8px` berbasis tipografi bersih (tanpa ikon dekoratif berlebih) dengan respons hover minimal dan tenang.
- Navigasi sidebar Admin berwarna Brand Teal (`#0C7D9E`) dengan item pil aktif (`#1A97BA`) dan garis aksen Academic Gold (`#FFCC00`) setebal 3px di sisi bawah item aktif.
- Visualisasi data GDI+ kustom (`ProdiDonutCard` dan `CompetencyMeterRow`) serta badge status pil pada seluruh `DataGridView`.
- Tipografi `DM Sans` (fallback `Segoe UI Variable` / `Segoe UI`) untuk antarmuka dan `IBM Plex Mono` (fallback `Cascadia Mono` / `Consolas`) untuk angka KPI, NIM, ID, serta skor evaluasi.

## Colors

Palet warna mempertahankan identitas Brand Teal dan Academic Gold sebagai fondasi utama, ditopang oleh netralitas sejuk dan status semantik berkontras tinggi.

### Primary
- **Brand Teal** (`brand-teal`): Warna identitas utama untuk panel merek `FormLogin`, sidebar navigasi Admin, emblem header Dosen & Mahasiswa, tombol aksi primer, busur progres donat Prodi, tab aktif Kuesioner, dan bar Kompetensi.
- **Brand Teal Hover** (`brand-teal-hover`) & **Brand Teal Deep** (`brand-teal-deep`): Variasi lebih gelap untuk status hover, tekan (*pressed*), teks badge kompetensi, dan nilai rata-rata skor penting.
- **Brand Teal Soft** (`brand-teal-soft`) & **Brand Teal Tint** (`brand-teal-tint`): Latar sorotan baris terpilih `DataGridView`, baris pertanyaan Kuesioner yang sudah dijawab, dan node terpilih pada `TreeView` riwayat.

### Secondary
- **Academic Gold** (`academic-gold`): Aksen sekunder berenergi tinggi yang dicadangkan khusus untuk penanda garis aktif 3px pada item navigasi sidebar (`FormUtamaAdmin`), tab aktif Kuesioner (`FormIsiKuesioner`), dan garis aksen merek pada `FormLogin`.

### Neutral
- **Deep Ink Navy** (`deep-ink-navy`): Warna teks utama untuk judul halaman, judul kartu, angka KPI, dan isi teks pertanyaan.
- **Slate Body** (`slate-body`) & **Slate Secondary** (`slate-secondary`): Warna label formulir, subjudul halaman, dan header kolom tabel.
- **Slate Muted** (`slate-muted`) & **Slate Placeholder** (`slate-placeholder`): Teks catatan kaki, empty state tabel, dan petunjuk input.
- **Cool Mica Canvas** (`cool-mica-canvas`): Warna kanvas dasar seluruh ruang kerja agar kartu putih membulat terpisah dengan bersih.
- **Surface White** (`surface-white`), **Surface Subtle** (`surface-subtle`), & **Input Idle Bg** (`input-idle-bg`): Permukaan kartu, header tabel, chip identitas pengguna, tombol sekunder, dan latar input saat diam.
- **Border Hairline** (`border-hairline`) & **Border Row** (`border-row`): Garis bingkai kartu 1px, pemisah header/footer, dan pembatas baris tabel.

### Semantic Status
- **Success** (`status-success`, `status-success-hover`, `status-success-soft`, `status-success-border`): Status Periode EDOM terbuka, progres Evaluasi tuntas, Klaster Kinerja `Baik`, dan tombol buka akses.
- **Warning** (`status-warning`, `status-warning-text`, `status-warning-soft`, `status-warning-banner`, `status-warning-border`): Status pengisian `Sebagian`, Klaster Kinerja `Cukup`, banner peringatan akses tertutup, dan status Kuesioner terkunci.
- **Danger** (`status-danger`, `status-danger-hover`, `status-danger-soft`, `status-danger-soft-hover`): Status `Belum` / `Ditutup`, Klaster Kinerja `Kurang`, dan tombol destruktif (hapus, tutup akses, keluar).
- **Info** (`status-info`, `status-info-soft`): Penanda informasi netral-akademik.

### Named Rules
**The Academic Gold Scarcity Rule.** Warna Academic Gold hanya dipakai sebagai penanda aktif tipis (3px) dan tidak pernah dipakai sebagai warna latar tombol atau kartu.
**The Neutral Canvas Rule.** Seluruh area kerja utama menggunakan Cool Mica Canvas agar kartu putih membulat tampil kontras tanpa memerlukan bayangan berat.

## Typography

**Display Font:** `DM Sans` (dengan fallback `Segoe UI Variable Display`, `Segoe UI`)
**Body Font:** `DM Sans` (dengan fallback `Segoe UI Variable Text`, `Segoe UI`)
**Label/Mono Font:** `IBM Plex Mono` (dengan fallback `Cascadia Mono`, `Consolas`)

**Character:** Paduan `DM Sans` yang modern dan jernih dengan `IBM Plex Mono` menjaga teks Kuesioner nyaman dipindai sekaligus memastikan angka skor, NIM, dan partisipasi sejajar secara tabular.

### Hierarchy
- **Display** (Bold, 15pt–17.5pt, line-height 1.25): Judul portal pada `FormLogin`.
- **Headline** (Bold, 13.5pt–14.5pt, line-height 1.3): Judul halaman di header shell Admin, Dosen, dan Mahasiswa.
- **Title** (Bold, 10.5pt–11pt, line-height 1.35): Judul kartu konten dan judul seksi formulir.
- **Body** (Regular, 9pt–9.5pt, line-height 1.45): Teks pertanyaan Kuesioner, isi sel tabel `DataGridView`, dan kontrol input.
- **Label** (Bold, 8pt–8.75pt, line-height 1.3): Header kolom tabel, label input, teks badge pil, dan subjudul kartu.
- **Mono** (Bold/Regular, 8.25pt–25pt, line-height 1.4): Angka metrik KPI, persentase donat Prodi, skor rata-rata keseluruhan & Kompetensi Dosen, NIM, dan nomor urut tabel.

### Named Rules
**The Mono Score Rule.** Seluruh nilai numerik evaluasi, persentase donat, angka KPI, dan NIM menggunakan `IBM Plex Mono` agar perbandingan antar-baris selalu presisi.

## Layout

Seluruh layar operasional menggunakan struktur layout responsif (`Dock`, `Anchor`, dan `TableLayoutPanel`) dengan ukuran jendela fleksibel:

- **Portal Masuk (`FormLogin`)**: Kartu tunggal terpusat yang ringkas dan bersih (`412×408px` dengan radius `16px`) di atas kanvas Cool Mica (`#F3F6FA`), berisi judul, subjudul, input NIM/NIP dan Password yang bersih, opsi tampilkan password, serta tombol primer Brand Teal.
- **Shell Admin (`FormUtamaAdmin`)**: Membuka `Maximized` dengan sidebar tetap `244px`, header putih `72px` berisi judul + subjudul halaman dan chip identitas pengguna, serta kanvas konten ber-padding `20×18px`.
- **Dashboard Admin (`FormAdminDashboard`)**: 4 kartu KPI dalam `TableLayoutPanel` 4 kolom proporsional, diikuti 4 kartu `ProdiDonutCard` (`TI`, `TMJ`, `TMD`, `RKS`) dan kartu tabel daftar Mahasiswa belum tuntas.
- **Manajemen Admin (`FormAdminKelolaEdom`, `FormAdminKelolaPertanyaan`, `FormAdminRiwayatEdom`)**: Tata letak 2 kolom (kartu kontrol/filter di kiri, jarak `16px`, kartu tabel fleksibel di kanan).
- **Portal Dosen (`HalamanDosen`)**: Jendela *resizable* & *maximizable* (`MinimumSize 1024×640`) dengan header seragam `74px` dan ruang kerja 2 kolom (`58%` tabel per Mata Kuliah di kiri, `42%` kartu ringkasan hasil Evaluasi & status mutu mengajar + 4 bar Kompetensi di kanan).
- **Portal Mahasiswa (`FormMahasiswaDashboard` & `FormIsiKuesioner`)**: Header seragam `74px–78px`, toolbar Periode EDOM + jadwal + badge progres, tabel Penugasan ber-aksi cepat, serta formulir Kuesioner dengan 4 tab Kompetensi berprogres langsung dan matriks pertanyaan responsif.

## Elevation & Depth

Ruang kerja operasional mempertahankan pendekatan **Flat-by-Default** berbasis kontras permukaan (`#FFFFFF` di atas `#F3F6FA`) dan batas hairline 1px (`#DDE5EE`) yang digambar dengan anti-aliasing GDI+ tanpa *drop shadow*. Satu-satunya bayangan lembut bertingkat (6 lapis dengan offset turun) diterapkan secara khusus di belakang kartu mengambang `FormLogin`.

### Named Rules
**The Flat-By-Default Rule.** Kartu, tabel, dan grup kontrol di dalam ruang kerja tidak menggunakan drop shadow; pemisahan visual dicapai melalui perbedaan permukaan dan garis batas 1px.

## Shapes

Bahasa bentuk sistem menerapkan kelengkungan konsisten khas Windows 11 yang digambar mulus melalui GDI+ (`SmoothingMode.AntiAlias`):

- **Kartu Ruang Kerja (`10px` radius)**: Seluruh kartu KPI, kartu donat Prodi, kartu formulir, dan kontainer tabel menggunakan sudut membulat `10px` dengan masker sudut anti-aliased (`ModTheme.AttachCardBorder`).
- **Kontrol & Input (`8px` radius)**: Tombol aksi, kotak input/pencarian, tab Kompetensi, dan item navigasi sidebar menggunakan radius `8px`.
- **Kartu Masuk (`16px` radius)**: Kartu tunggal mengambang `FormLogin` menggunakan radius `16px`.
- **Badge Status & Chip Identitas (`pill` / tinggi ÷ 2)**: Status tabel (`Lengkap`, `Sebagian`, `Belum`, `Aktif`, `Ditutup`, `Sudah Terisi`, `Belum Terisi`), badge `Klaster Kinerja`, dan chip identitas pengguna pada header berbentuk pil penuh.

## Components

Seluruh komponen dikelola terpusat melalui `Modules\ModTheme.vb` dan `Modules\ModernUi.vb` dengan *double buffering* untuk mencegah kedipan render.

### Buttons
- **Shape:** Membulat `8px` (`ModernUi.AttachModernButton`) berbasis teks bersih dengan respons hover netral/tenang dan cincin fokus keyboard.
- **Variants:** `Primary` (`#0C7D9E`), `Secondary` (`#F1F5F9` berborder `#DDE5EE`, hover lembut `#EBF0F7`), `Success` (`#15803D`), `Danger` (`#DC2626`, termasuk tombol `Keluar` yang konsisten di halaman Admin, Dosen, dan Mahasiswa), `DangerSoft` (`#FEE2E2` berteks `#B91C1C`), dan `GhostOnDark`.

### Cards / Containers
- **Corner Style:** `10px` anti-aliased di seluruh dashboard; `16px` pada kartu `FormLogin`.
- **Background & Border:** Putih (`#FFFFFF`) dengan hairline `1px` (`#DDE5EE`); tanpa garis aksen satu sisi maupun badge ikon dekoratif pada kartu KPI.

### Inputs / Fields
- **Style:** Pembungkus `8px` (`ModernUi.AttachModernInputBox` / `WrapTextBoxInModernContainer`) berlatar `#F8FAFC` saat diam, beralih ke `#FFFFFF` dengan border `1.5px` Brand Teal (`#0C7D9E`) saat fokus, hanya memakai ikon vektor fungsional `Search` pada kolom pencarian dan *cue banner* native Windows.

### Navigation
- **Sidebar Admin (`FormUtamaAdmin`):** Latar Brand Teal (`#0C7D9E`) tanpa logo dekoratif besar di header brand, dengan tombol membulat `8px`, ikon navigasi subtil, hover transparan halus, aktif `#1A97BA` beraksen garis bawah Academic Gold `3px`.
- **Header Dosen & Mahasiswa:** Bilah putih `74px` berbasis tipografi bersih (judul + subjudul, chip identitas pil tanpa ikon berlebih, serta tombol Keluar).

### Data Visualizations & DataGridView
- **ProdiDonutCard (`FormAdminDashboard`):** Cincin donat GDI+ anti-aliased dengan ujung busur membulat, persentase tengah berfont `IBM Plex Mono`, dan legenda `Sudah` vs `Belum`.
- **CompetencyMeterRow (`HalamanDosen`):** Bar progres kapsul membulat dengan skor `IBM Plex Mono` rata kanan.
- **DataGridView (`StyleDataGridView` + `PaintStatusPillCell` + `PaintActionButtonCell`):** Baris tinggi `44px–46px`, header `#F1F5F9`, sorotan baris terpilih `#E6F4F8` menyatu penuh di belakang badge status pil dan tombol aksi teks bersih, serta pesan *empty state* terpusat saat data kosong.

## Do's and Don'ts

### Do:
- **Do** gunakan `ModTheme` dan `ModernUi` (`AttachCardBorder`, `AttachModernButton`, `AttachModernInputBox`, `PaintStatusPillCell`, `DrawVectorIcon`) agar seluruh form konsisten tanpa gaya ad-hoc.
- **Do** gunakan istilah resmi [GLOSSARY.md](GLOSSARY.md) (`Kuesioner`, `Penugasan`, `Evaluasi`, `Kompetensi`, `Klaster Kinerja`, `Periode EDOM`, `Dosen`, `Mahasiswa`, `Mata Kuliah`, `Prodi`, `Kelas`) di seluruh label UI dan pesan dialog.
- **Do** set `UseMnemonic = False` pada `Label` yang menampilkan simbol `&` (misalnya `Kelola Penugasan & Periode EDOM`) dan aktifkan `EnableDoubleBuffering` pada kontainer custom-paint.

### Don't:
- **Don't** menggunakan karakter emoji Unicode sebagai ikon tombol, navigasi, atau judul bagian; selalu pakai `ModernUi.DrawVectorIcon`.
- **Don't** menambahkan garis aksen satu sisi (*left accent bar*) pada kartu membulat atau drop shadow berat pada kartu ruang kerja.
- **Don't** memakai istilah terlarang seperti `Kuisioner`, `Paket EDOM`, `Review`, `Kategori`, `Matkul`, `Dosen Pengampu`, atau `Responden` pada teks UI yang terlihat pengguna.
