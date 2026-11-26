# FastAPI sebagai Gerbang Data Tunggal

Status: accepted

Aplikasi desktop WinForms (VB.NET) sebelumnya mengakses database secara langsung lewat `SqlConnection` (`ModKoneksi.vb`) dan tabel legacy `dbo.edom`. Kami memutuskan seluruh baca-tulis data operasional dari WinForms wajib melewati backend REST API FastAPI, dan akses SQL langsung maupun tabel `dbo.edom` dibekukan.

Keputusan ini memusatkan validasi, perhitungan fuzzy Mamdani, dan abstraksi database di satu tempat sehingga UI desktop tetap tipis dan dapat mendukung lebih dari satu mesin database tanpa mengubah aplikasi WinForms.
