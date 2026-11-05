Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Forms.Mahasiswa
    Public Class FormMahasiswaDashboard

        Private ReadOnly colorBrandGreen As Color = Color.FromArgb(13, 92, 58)       ' #0D5C3A Sesuai header & tombol referensi
        Private ReadOnly colorBrandGreenHover As Color = Color.FromArgb(9, 70, 43)
        Private ReadOnly colorBelumTerisiRed As Color = Color.FromArgb(220, 38, 38)   ' Merah status
        Private ReadOnly colorSudahTerisiGreen As Color = Color.FromArgb(22, 163, 74) ' Hijau status
        Private ReadOnly buttonFont As New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold)

        Private Sub FormMahasiswaDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Set tanggal hari ini
            lblInfoHariIni.Text = "👤 " & PROJECT_PBL_2.Modules.ModSession.CurrentNama & " (" & PROJECT_PBL_2.Modules.ModSession.CurrentNIM & ") | " & DateTime.Now.ToString("dd/MM/yyyy")

            ' Inisialisasi Pilihan Semester
            cboTahunAkademik.Items.Clear()
            cboTahunAkademik.Items.Add("-- Pilih Tahun Akademik --")
            cboTahunAkademik.Items.Add("2026/2027 Ganjil")
            cboTahunAkademik.Items.Add("2025/2026 Genap")
            cboTahunAkademik.Items.Add("2025/2026 Ganjil")

            ' Default pilih semester aktif
            cboTahunAkademik.SelectedIndex = 1

            ' Event handlers untuk styling custom DataGridView
            AddHandler dgvEdom.CellFormatting, AddressOf DgvEdom_CellFormatting
            AddHandler dgvEdom.CellPainting, AddressOf DgvEdom_CellPainting
            AddHandler dgvEdom.CellContentClick, AddressOf DgvEdom_CellContentClick

            LoadSampleData()
        End Sub

        Private Sub cboTahunAkademik_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTahunAkademik.SelectedIndexChanged
            If cboTahunAkademik.SelectedIndex <= 0 Then
                ' Jika belum pilih tahun akademik, tampilkan alert kuning dan sembunyikan/nonaktifkan tabel
                pnlAlertWarning.Visible = True
                pnlTableCard.Visible = False
            Else
                ' Jika sudah memilih, sembunyikan alert dan tampilkan tabel EDOM
                pnlAlertWarning.Visible = False
                pnlTableCard.Visible = True
                lblTanggalPengisian.Text = "Tanggal Pengisian : Senin, 30 November 2026 s/d Rabu, 23 Desember 2026"
            End If
        End Sub

        Private Sub LoadSampleData()
            dgvEdom.Rows.Clear()

            ' Data sesuai sampel dari referensi gambar
            Dim samples = New Object()() {
                New Object() {1, "TIK309 - Grafika Komputer (3C)", "ANGGI MARDIYONO", "Belum Terisi", "Isi Kuisioner"},
                New Object() {2, "TIK308 - Analisis dan Desain Sistem Informasi (3C)", "ANITA HIDAYATI", "Belum Terisi", "Isi Kuisioner"},
                New Object() {3, "TIK306 - Pemrograman Web Lanjut (3C)", "ASEP TAUFIK MUHARRAM", "Belum Terisi", "Isi Kuisioner"},
                New Object() {4, "TIK302 - Manajemen Proyek TIK (3C)", "BAMBANG WARSUTA", "Belum Terisi", "Isi Kuisioner"},
                New Object() {5, "TIK301 - Pemrograman Visual (3C)", "CHAIRUL FIKRI", "Belum Terisi", "Isi Kuisioner"},
                New Object() {6, "TIK310 - Sistem Terdistribusi (3C)", "DELIANA ARNALDY", "Belum Terisi", "Isi Kuisioner"},
                New Object() {7, "TIK305 - Metode Numerik (3C)", "FAJAR SEPTIAN", "Belum Terisi", "Isi Kuisioner"},
                New Object() {8, "TIK303 - Desain UI/UX (3C)", "IWAN SONJAYA", "Belum Terisi", "Isi Kuisioner"},
                New Object() {9, "TIK307 - Pemrograman Basis Data (3C)", "RISNA SARI", "Belum Terisi", "Isi Kuisioner"},
                New Object() {10, "TIK304 - Kecerdasan Buatan (3C)", "RIZKI ELISA NALAWATI", "Belum Terisi", "Isi Kuisioner"}
            }

            For Each rowData In samples
                dgvEdom.Rows.Add(rowData)
            Next
        End Sub

        Private Sub DgvEdom_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
            ' Kolom NO rata tengah
            If e.ColumnIndex = 0 Then
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139)
            End If

            ' Kolom STATUS: Warna merah jika Belum Terisi, Hijau jika Sudah Terisi
            If e.ColumnIndex = 3 AndAlso e.Value IsNot Nothing Then
                Dim statusText As String = e.Value.ToString()
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                e.CellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)

                If statusText.Equals("Belum Terisi", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.ForeColor = colorBelumTerisiRed
                Else
                    e.CellStyle.ForeColor = colorSudahTerisiGreen
                End If
            End If
        End Sub

        Private Sub DgvEdom_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
            ' Custom render untuk Kolom AKSI (Tombol Hijau Berdesain Elegan dengan Icon Edit)
            If e.RowIndex >= 0 AndAlso e.ColumnIndex = 4 Then
                e.PaintBackground(e.CellBounds, True)

                Dim buttonRect As New Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 6, e.CellBounds.Width - 20, e.CellBounds.Height - 12)
                Dim isBelumTerisi As Boolean = dgvEdom.Rows(e.RowIndex).Cells(3).Value?.ToString() = "Belum Terisi"

                Dim btnColor As Color = If(isBelumTerisi, colorBrandGreen, Color.FromArgb(241, 245, 249))
                Dim textColor As Color = If(isBelumTerisi, Color.White, Color.FromArgb(51, 65, 85))
                Dim btnText As String = If(isBelumTerisi, "✎  Isi Kuisioner", "👁  Lihat Review")

                Using brush As New SolidBrush(btnColor)
                    Using path As GraphicsPath = GetRoundedPath(buttonRect, 6)
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                        e.Graphics.FillPath(brush, path)

                        If Not isBelumTerisi Then
                            Using borderPen As New Pen(Color.FromArgb(203, 213, 225), 1)
                                e.Graphics.DrawPath(borderPen, path)
                            End Using
                        End If
                    End Using
                End Using

                TextRenderer.DrawText(e.Graphics, btnText, buttonFont, buttonRect, textColor,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

                e.Handled = True
            End If
        End Sub

        Private Sub DgvEdom_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)
            If e.RowIndex >= 0 AndAlso e.ColumnIndex = 4 Then
                Dim matkul As String = dgvEdom.Rows(e.RowIndex).Cells(1).Value.ToString()
                Dim dosen As String = dgvEdom.Rows(e.RowIndex).Cells(2).Value.ToString()
                Dim status As String = dgvEdom.Rows(e.RowIndex).Cells(3).Value.ToString()
                Dim semester As String = cboTahunAkademik.SelectedItem?.ToString()

                If status = "Belum Terisi" Then
                    ' Buka Form Kuesioner dalam Mode Isi
                    Using formKuisioner As New FormIsiKuesioner(dosen, matkul, semester, False)
                        If formKuisioner.ShowDialog(Me) = DialogResult.OK Then
                            ' Perbarui status baris menjadi Sudah Terisi
                            dgvEdom.Rows(e.RowIndex).Cells(3).Value = "Sudah Terisi"
                            dgvEdom.InvalidateRow(e.RowIndex)
                        End If
                    End Using
                Else
                    ' Buka Form Kuesioner dalam Mode Review (Read-Only)
                    Using formReview As New FormIsiKuesioner(dosen, matkul, semester, True)
                        formReview.ShowDialog(Me)
                    End Using
                End If
            End If
        End Sub

        Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim d As Integer = radius * 2
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function


        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            Dim dialogResult As DialogResult = MessageBox.Show(
                "Apakah Anda yakin ingin keluar dari akun Mahasiswa?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If dialogResult = DialogResult.Yes Then
                Dim formLogin As New FormLogin()
                formLogin.Show()
                Me.Close()
            End If
        End Sub

    End Class
End Namespace


