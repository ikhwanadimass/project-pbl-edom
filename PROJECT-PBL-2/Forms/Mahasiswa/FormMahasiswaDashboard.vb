Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Namespace Forms.Mahasiswa
    Public Class FormMahasiswaDashboard

        Private Class PeriodeItem
            Public Property Id As Integer
            Public Property Semester As String
            Public Property Label As String
            Public Property TanggalMulai As String
            Public Property TanggalSelesai As String
            Public Property IsActive As Boolean

            Public Overrides Function ToString() As String
                Return Label
            End Function
        End Class

        Private ReadOnly buttonFont As Font = ModTheme.GetUiFont(8.5!, FontStyle.Bold)
        Private _isLoggingOut As Boolean = False
        Private _isAksesTerbuka As Boolean = True
        Private _isInitializing As Boolean = False

        Private Async Sub FormMahasiswaDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            TerapkanTemaFigma()

            ' Set tanggal hari ini
            Dim identitasMhs As String = If(String.IsNullOrWhiteSpace(ModSession.Kelas),
                                            ModSession.CurrentNIM,
                                            ModSession.CurrentNIM & " - " & ModSession.Kelas)
            lblInfoHariIni.Text = "👤 " & ModSession.CurrentNama & " (" & identitasMhs & ") | " & DateTime.Now.ToString("dd/MM/yyyy")

            ' Event handlers untuk styling custom DataGridView
            AddHandler dgvEdom.CellFormatting, AddressOf DgvEdom_CellFormatting
            AddHandler dgvEdom.CellPainting, AddressOf DgvEdom_CellPainting
            AddHandler dgvEdom.CellContentClick, AddressOf DgvEdom_CellContentClick

            Await InitializeDashboardAsync()
        End Sub

        Private Sub TerapkanTemaFigma()
            Me.BackColor = ModTheme.ColorContentBg

            For Each card In New Panel() {pnlTopHeader, pnlFilterCard, pnlTableCard}
                card.BackColor = ModTheme.ColorCardBg
                ModTheme.AttachCardBorder(card, ModTheme.ColorBorder)
            Next

            pnlAlertWarning.BackColor = ModTheme.ColorWarningBannerBg
            lblAlertText.ForeColor = ModTheme.ColorWarning
            ModTheme.AttachCardBorder(pnlAlertWarning, ModTheme.ColorWarningBorder)

            pnlPeriodeInfo.BackColor = ModTheme.ColorSurfaceSubtle
            lblTanggalPengisian.ForeColor = ModTheme.ColorTextBody
            ModTheme.AttachBottomBorder(pnlPeriodeInfo, ModTheme.ColorBorder, 1)

            lblTitleHeader.ForeColor = ModTheme.ColorTextPrimary
            lblSubHeader.ForeColor = ModTheme.ColorTextSecondary
            lblInfoHariIni.ForeColor = ModTheme.ColorTextBody
            lblLabelTahunAkademik.ForeColor = ModTheme.ColorTextSecondary
            cboTahunAkademik.ForeColor = ModTheme.ColorTextPrimary

            ModTheme.StyleButtonDanger(btnLogout)
            ModTheme.StyleDataGridView(dgvEdom)
            dgvEdom.RowTemplate.Height = 44

            ModTheme.ApplyFormThemeFonts(Me)
        End Sub

        Private Async Function InitializeDashboardAsync() As Task
            _isInitializing = True
            Try
                cboTahunAkademik.Items.Clear()
                cboTahunAkademik.Items.Add("-- Pilih Tahun Akademik --")

                Dim jsonPeriode As String = Await ApiService.GetAsync("/periode")
                Dim arrPeriode = JArray.Parse(jsonPeriode)
                Dim activeIndex As Integer = -1

                For Each p In arrPeriode
                    Dim item As New PeriodeItem With {
                        .Id = CInt(p("id")),
                        .Semester = If(p("semester"), "").ToString(),
                        .Label = If(p("label"), If(p("semester"), "")).ToString(),
                        .TanggalMulai = If(p("tanggal_mulai"), "").ToString(),
                        .TanggalSelesai = If(p("tanggal_selesai"), "").ToString(),
                        .IsActive = CBool(If(p("is_active"), False))
                    }
                    Dim idx As Integer = cboTahunAkademik.Items.Add(item)
                    If item.IsActive AndAlso activeIndex = -1 Then
                        activeIndex = idx
                    End If
                Next

                If activeIndex > 0 Then
                    cboTahunAkademik.SelectedIndex = activeIndex
                ElseIf cboTahunAkademik.Items.Count > 1 Then
                    cboTahunAkademik.SelectedIndex = 1
                Else
                    cboTahunAkademik.SelectedIndex = 0
                End If
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal memuat daftar periode EDOM: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cboTahunAkademik.SelectedIndex = 0
            Catch ex As Exception
                MessageBox.Show("Gagal memuat daftar periode EDOM: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cboTahunAkademik.SelectedIndex = 0
            Finally
                _isInitializing = False
            End Try

            Await RefreshSemesterAndAksesAsync()
        End Function

        Private Async Sub cboTahunAkademik_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTahunAkademik.SelectedIndexChanged
            If _isInitializing Then Return
            Await RefreshSemesterAndAksesAsync()
        End Sub

        Private Async Function RefreshSemesterAndAksesAsync() As Task
            Await CheckAksesGlobalAsync()

            If cboTahunAkademik.SelectedIndex <= 0 Then
                pnlTableCard.Visible = False
                UpdateBannerVisibility()
                Return
            End If

            pnlTableCard.Visible = True
            Dim selectedPeriode = TryCast(cboTahunAkademik.SelectedItem, PeriodeItem)
            If selectedPeriode IsNot Nothing Then
                lblTanggalPengisian.Text = FormatRentangTanggal(selectedPeriode)
                ModSession.CurrentSemester = selectedPeriode.Semester
            Else
                lblTanggalPengisian.Text = "Tanggal Pengisian : -"
            End If

            UpdateBannerVisibility()
            Await LoadAssignmentsAsync()
        End Function

        Private Async Function CheckAksesGlobalAsync() As Task
            Try
                Dim json As String = Await ApiService.GetAsync("/akses")
                Dim obj = JObject.Parse(json)
                _isAksesTerbuka = CBool(If(obj("terbuka"), False))
                ModSession.IsKuisionerOpen = _isAksesTerbuka
            Catch
                _isAksesTerbuka = False
                ModSession.IsKuisionerOpen = False
            End Try
            dgvEdom.Invalidate()
        End Function

        Private Sub UpdateBannerVisibility()
            If cboTahunAkademik.SelectedIndex <= 0 Then
                lblAlertText.Text = "Silakan pilih Tahun Akademik terlebih dahulu untuk menampilkan daftar mata kuliah dan dosen yang akan dievaluasi."
                pnlAlertWarning.Visible = True
            ElseIf Not _isAksesTerbuka Then
                lblAlertText.Text = "Pengisian kuesioner EDOM saat ini sedang ditutup oleh Admin. Pengisian baru ditahan, namun Anda tetap dapat membuka Lihat Review."
                pnlAlertWarning.Visible = True
            Else
                pnlAlertWarning.Visible = False
            End If
        End Sub

        Private Function FormatRentangTanggal(periode As PeriodeItem) As String
            Dim idCulture As New CultureInfo("id-ID")
            Dim dtMulai As DateTime
            Dim dtSelesai As DateTime
            Dim okMulai = DateTime.TryParseExact(periode.TanggalMulai, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, dtMulai)
            Dim okSelesai = DateTime.TryParseExact(periode.TanggalSelesai, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, dtSelesai)

            Dim mulaiText As String = If(okMulai, dtMulai.ToString("dddd, dd MMMM yyyy", idCulture), periode.TanggalMulai)
            Dim selesaiText As String = If(okSelesai, dtSelesai.ToString("dddd, dd MMMM yyyy", idCulture), periode.TanggalSelesai)
            Return "Tanggal Pengisian : " & mulaiText & " s/d " & selesaiText
        End Function

        Private Async Function LoadAssignmentsAsync() As Task
            dgvEdom.Rows.Clear()
            If cboTahunAkademik.SelectedIndex <= 0 Then Return

            Dim selectedPeriode = TryCast(cboTahunAkademik.SelectedItem, PeriodeItem)
            Dim semesterApi As String = If(selectedPeriode IsNot Nothing, selectedPeriode.Semester, NormalizeSemester(cboTahunAkademik.SelectedItem.ToString()))
            Dim nim As String = ModSession.CurrentNIM
            If String.IsNullOrWhiteSpace(nim) Then
                MessageBox.Show("Sesi mahasiswa tidak ditemukan. Silakan login ulang.", "Sesi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim endpoint As String = $"/penugasan?nim={Uri.EscapeDataString(nim)}&semester={Uri.EscapeDataString(semesterApi)}"
            Try
                Dim json As String = Await ApiService.GetAsync(endpoint)
                Dim items = JArray.Parse(json)
                Dim no As Integer = 1
                For Each item In items
                    Dim pid As Integer = CInt(item("id"))
                    Dim matkul As String = If(item("matkul"), "").ToString()
                    Dim dosen As String = If(item("nama_dosen"), "").ToString()
                    Dim sudah As Boolean = CBool(If(item("sudah_mengisi"), False))
                    Dim status As String = If(sudah, "Sudah Terisi", "Belum Terisi")
                    Dim rowIndex As Integer = dgvEdom.Rows.Add(no, matkul, dosen, status, "Isi Kuisioner")
                    dgvEdom.Rows(rowIndex).Tag = pid
                    no += 1
                Next
                dgvEdom.Invalidate()
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal memuat data penugasan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data penugasan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Function

        Private Function NormalizeSemester(display As String) As String
            If String.IsNullOrWhiteSpace(display) Then Return display
            Dim m As Match = Regex.Match(display.Trim(), "^(\d{4})\s*/\s*(\d{4})\s+([Gg]anjil|[Gg]enap)$")
            If m.Success Then
                Dim tahun1 As String = m.Groups(1).Value
                Dim tahun2 As String = m.Groups(2).Value
                Dim periode As String = StrConv(m.Groups(3).Value, VbStrConv.ProperCase)
                Return tahun1 & "/" & tahun2 & "-" & periode
            End If
            Return display
        End Function

        Private Sub DgvEdom_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
            ' Kolom NO rata tengah dengan font mono sesuai gaya Figma
            If e.ColumnIndex = 0 Then
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                e.CellStyle.ForeColor = ModTheme.ColorTextSecondary
                e.CellStyle.Font = ModTheme.GetMonoFont(8.75!, FontStyle.Regular)
            End If

            ' Kolom STATUS: Warna soft pill sesuai badge Figma
            If e.ColumnIndex = 3 AndAlso e.Value IsNot Nothing Then
                Dim statusText As String = e.Value.ToString()
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                e.CellStyle.Font = ModTheme.GetUiFont(8.5!, FontStyle.Bold)

                If statusText.Equals("Belum Terisi", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.ForeColor = ModTheme.ColorDangerText
                    e.CellStyle.BackColor = ModTheme.ColorDangerSoft
                Else
                    e.CellStyle.ForeColor = ModTheme.ColorSuccess
                    e.CellStyle.BackColor = ModTheme.ColorSuccessSoft
                End If
            End If
        End Sub

        Private Sub DgvEdom_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
            ' Custom render untuk Kolom AKSI (Tombol Teal Brand Figma #0C7D9E / Secondary Surface)
            If e.RowIndex >= 0 AndAlso e.ColumnIndex = 4 Then
                e.PaintBackground(e.CellBounds, True)

                Dim buttonRect As New Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 6, e.CellBounds.Width - 20, e.CellBounds.Height - 12)
                Dim isBelumTerisi As Boolean = dgvEdom.Rows(e.RowIndex).Cells(3).Value?.ToString() = "Belum Terisi"
                Dim isFillActionEnabled As Boolean = isBelumTerisi AndAlso _isAksesTerbuka

                Dim btnColor As Color = If(isFillActionEnabled, ModTheme.ColorPrimary, ModTheme.ColorSurfaceSubtle)
                Dim textColor As Color = If(isFillActionEnabled, Color.White, If(isBelumTerisi, ModTheme.ColorTextSecondary, ModTheme.ColorTextBody))
                Dim btnText As String = If(isBelumTerisi,
                                           If(_isAksesTerbuka, "✎  Isi Kuisioner", "🔒  Akses Ditutup"),
                                           "👁  Lihat Review")

                Using brush As New SolidBrush(btnColor)
                    Using path As GraphicsPath = GetRoundedPath(buttonRect, 4)
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                        e.Graphics.FillPath(brush, path)

                        If Not isFillActionEnabled Then
                            Using borderPen As New Pen(ModTheme.ColorBorder, 1)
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
                Dim rowTag As Object = dgvEdom.Rows(e.RowIndex).Tag
                Dim pid As Integer
                If rowTag Is Nothing OrElse Not Integer.TryParse(rowTag.ToString(), pid) Then
                    MessageBox.Show("ID penugasan tidak tersedia pada baris yang dipilih.", "Data Tidak Valid",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                Dim semester As String = cboTahunAkademik.SelectedItem?.ToString()

                If status = "Belum Terisi" Then
                    If Not _isAksesTerbuka Then
                        MessageBox.Show("Pengisian kuesioner EDOM saat ini sedang ditutup oleh Admin.", "Akses Ditutup",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    ' Buka Form Kuesioner dalam Mode Isi
                    Using formKuisioner As New FormIsiKuesioner(pid, dosen, matkul, semester, False)
                        If formKuisioner.ShowDialog(Me) = DialogResult.OK Then
                            ' Perbarui status baris menjadi Sudah Terisi
                            dgvEdom.Rows(e.RowIndex).Cells(3).Value = "Sudah Terisi"
                            dgvEdom.InvalidateRow(e.RowIndex)
                        End If
                    End Using
                Else
                    ' Buka Form Kuesioner dalam Mode Review (Read-Only)
                    Using formReview As New FormIsiKuesioner(pid, dosen, matkul, semester, True)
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
                _isLoggingOut = True
                ModSession.LogoutToLogin(Me)
            End If
        End Sub

        Private Sub FormMahasiswaDashboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
            If Not _isLoggingOut Then
                Application.Exit()
            End If
        End Sub

    End Class
End Namespace


