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

        Private _isLoggingOut As Boolean = False
        Private _isAksesTerbuka As Boolean = True
        Private _isInitializing As Boolean = False

        Private Async Sub FormMahasiswaDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            TerapkanTemaModern()

            Dim identitasMhs As String = If(String.IsNullOrWhiteSpace(ModSession.Kelas),
                                            ModSession.CurrentNIM,
                                            ModSession.CurrentNIM & " • " & ModSession.Kelas)
            lblInfoHariIni.Text = $"{ModSession.CurrentNama} ({identitasMhs})"
            SesuaikanLebarStudentChip()

            AddHandler dgvEdom.CellFormatting, AddressOf DgvEdom_CellFormatting
            AddHandler dgvEdom.CellPainting, AddressOf DgvEdom_CellPainting
            AddHandler dgvEdom.CellContentClick, AddressOf DgvEdom_CellContentClick
            AddHandler dgvEdom.Paint, AddressOf DgvEdom_PaintEmptyState

            pnlTableCard.Visible = False
            UpdateBannerVisibility()
            Await InitializeDashboardAsync()
        End Sub

        Private Sub SesuaikanLebarStudentChip()
            Using g = Me.CreateGraphics()
                Dim measured = TextRenderer.MeasureText(g, lblInfoHariIni.Text, lblInfoHariIni.Font)
                Dim desiredW As Integer = Math.Max(220, Math.Min(460, measured.Width + 52))
                pnlStudentChip.Width = desiredW
                pnlStudentChip.Left = btnLogout.Left - desiredW - 14
                lblInfoHariIni.Width = desiredW - 42
            End Using
            pnlStudentChip.Invalidate()
        End Sub

        Private Sub TerapkanTemaModern()
            ModTheme.EnableDoubleBuffering(Me)
            ModTheme.EnableDoubleBuffering(pnlTopHeader)
            ModTheme.EnableDoubleBuffering(pnlStudentChip)
            ModTheme.EnableDoubleBuffering(pnlProgresBadge)

            Me.BackColor = ModTheme.ColorContentBg
            pnlBody.BackColor = ModTheme.ColorContentBg
            pnlAlertSpacer.BackColor = ModTheme.ColorContentBg
            pnlFilterSpacer.BackColor = ModTheme.ColorContentBg

            pnlTopHeader.BackColor = ModTheme.ColorHeader
            ModTheme.AttachBottomBorder(pnlTopHeader, ModTheme.ColorBorder, 1)
            AddHandler pnlTopHeader.Paint, Sub(s, e)
                                               ModernUi.DrawSoftIconBadge(e.Graphics, New Rectangle(22, 16, 42, 42), UiIconKind.AcademicCap, Color.White, ModTheme.ColorPrimary, 10)
                                           End Sub
            AddHandler pnlTopHeader.Resize, Sub(s, e)
                                                pnlStudentChip.Left = btnLogout.Left - pnlStudentChip.Width - 14
                                            End Sub
            AddHandler pnlStudentChip.Paint, AddressOf PnlStudentChip_Paint

            For Each card In New Panel() {pnlFilterCard, pnlTableCard}
                card.BackColor = ModTheme.ColorCardBg
                ModTheme.AttachCardBorder(card, ModTheme.ColorBorder, ModTheme.RadiusCard)
            Next

            pnlAlertWarning.BackColor = ModTheme.ColorWarningBannerBg
            lblAlertText.ForeColor = ModTheme.ColorWarning
            ModTheme.AttachCardBorder(pnlAlertWarning, ModTheme.ColorWarningBorder, ModTheme.RadiusCard)
            AddHandler pnlAlertWarning.Paint, Sub(s, e)
                                                  ModernUi.DrawVectorIcon(e.Graphics, UiIconKind.AlertTriangle, New RectangleF(16.0F, 15.0F, 16.0F, 16.0F), ModTheme.ColorWarning, 1.75F)
                                              End Sub

            ModTheme.AttachCardBorder(pnlProgresBadge, ModTheme.ColorPrimaryTint, ModTheme.RadiusControl)

            lblTitleHeader.ForeColor = ModTheme.ColorTextPrimary
            lblSubHeader.ForeColor = ModTheme.ColorTextSecondary
            lblInfoHariIni.ForeColor = ModTheme.ColorTextBody
            lblLabelTahunAkademik.ForeColor = ModTheme.ColorTextSecondary
            lblTanggalPengisian.ForeColor = ModTheme.ColorTextBody
            lblTableTitle.ForeColor = ModTheme.ColorTextPrimary
            lblTableSub.ForeColor = ModTheme.ColorTextSecondary
            cboTahunAkademik.ForeColor = ModTheme.ColorTextPrimary

            ModTheme.StyleButtonDanger(btnLogout, UiIconKind.Logout)
            ModTheme.StyleDataGridView(dgvEdom)
            dgvEdom.RowTemplate.Height = 46
            colNo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            colAksi.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ModTheme.ApplyFormThemeFonts(Me)
            lblTitleHeader.Font = ModTheme.GetDisplayFont(13.5F, FontStyle.Bold)
        End Sub

        Private Sub PnlStudentChip_Paint(sender As Object, e As PaintEventArgs)
            Dim p = DirectCast(sender, Panel)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Using clearBrush As New SolidBrush(ModTheme.ColorHeader)
                g.FillRectangle(clearBrush, p.ClientRectangle)
            End Using

            Dim rect As New Rectangle(0, 0, p.Width - 1, p.Height - 1)
            Using path = ModTheme.CreateRoundedPath(rect, p.Height \ 2)
                Using fillBrush As New SolidBrush(ModTheme.ColorSurfaceSubtle)
                    g.FillPath(fillBrush, path)
                End Using
                Using borderPen As New Pen(ModTheme.ColorBorder, 1.0F)
                    g.DrawPath(borderPen, path)
                End Using
            End Using

            ModernUi.DrawVectorIcon(g, UiIconKind.User, New RectangleF(13.0F, (p.Height - 14.0F) / 2.0F, 14.0F, 14.0F), ModTheme.ColorPrimary, 1.7F)
        End Sub

        Private Sub DgvEdom_PaintEmptyState(sender As Object, e As PaintEventArgs)
            Dim dgv = DirectCast(sender, DataGridView)
            If dgv.Rows.Count > 0 Then Return
            Dim area As New Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(40, dgv.Height - dgv.ColumnHeadersHeight))
            Using f As Font = ModTheme.GetUiFont(9.0F, FontStyle.Regular)
                TextRenderer.DrawText(e.Graphics, "Belum ada Penugasan Evaluasi untuk Kelas Anda pada Periode EDOM ini.", f, area, ModTheme.ColorTextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            End Using
        End Sub

        Private Sub PerbaruiProgresRingkasan()
            Dim total As Integer = dgvEdom.Rows.Count
            Dim selesai As Integer = 0
            For Each row As DataGridViewRow In dgvEdom.Rows
                If String.Equals(Convert.ToString(row.Cells(3).Value), "Sudah Terisi", StringComparison.OrdinalIgnoreCase) Then
                    selesai += 1
                End If
            Next

            lblProgresSummary.Text = $"{selesai} / {total} Penugasan Selesai"
            If total > 0 AndAlso selesai = total Then
                pnlProgresBadge.BackColor = ModTheme.ColorSuccessSoft
                lblProgresSummary.ForeColor = ModTheme.ColorSuccess
            Else
                pnlProgresBadge.BackColor = ModTheme.ColorPrimarySoft
                lblProgresSummary.ForeColor = ModTheme.ColorPrimaryDeep
            End If
            pnlProgresBadge.Invalidate()
        End Sub

        Private Async Function InitializeDashboardAsync() As Task
            _isInitializing = True
            Try
                cboTahunAkademik.Items.Clear()
                cboTahunAkademik.Items.Add("-- Pilih Periode EDOM --")

                Dim jsonPeriode As String = Await ApiService.GetAsync("/periode")
                Dim arrPeriode = JArray.Parse(jsonPeriode)

                For Each p In arrPeriode
                    Dim item As New PeriodeItem With {
                        .Id = CInt(p("id")),
                        .Semester = If(p("semester"), "").ToString(),
                        .Label = If(p("label"), If(p("semester"), "")).ToString(),
                        .TanggalMulai = If(p("tanggal_mulai"), "").ToString(),
                        .TanggalSelesai = If(p("tanggal_selesai"), "").ToString(),
                        .IsActive = CBool(If(p("is_active"), False))
                    }
                    cboTahunAkademik.Items.Add(item)
                Next

                ' Mulai pada pilihan placeholder agar Mahasiswa memilih Periode EDOM terlebih dahulu
                cboTahunAkademik.SelectedIndex = 0
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal memuat daftar Periode EDOM: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cboTahunAkademik.SelectedIndex = 0
            Catch ex As Exception
                MessageBox.Show("Gagal memuat daftar Periode EDOM: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
                dgvEdom.Rows.Clear()
                pnlTableCard.Visible = False
                lblTanggalPengisian.Text = "Jadwal Pengisian: -"
                PerbaruiProgresRingkasan()
                UpdateBannerVisibility()
                Return
            End If

            pnlTableCard.Visible = True
            Dim selectedPeriode = TryCast(cboTahunAkademik.SelectedItem, PeriodeItem)
            If selectedPeriode IsNot Nothing Then
                lblTanggalPengisian.Text = FormatRentangTanggal(selectedPeriode)
                ModSession.CurrentSemester = selectedPeriode.Semester
            Else
                lblTanggalPengisian.Text = "Jadwal Pengisian: -"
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
                lblAlertText.Text = "Pilih Periode EDOM terlebih dahulu untuk menampilkan daftar Penugasan Mata Kuliah dan Dosen."
                pnlAlertWarning.Visible = True
                pnlAlertSpacer.Visible = True
            ElseIf Not _isAksesTerbuka Then
                lblAlertText.Text = "Pengisian Kuesioner EDOM sedang ditutup oleh Admin. Pengisian baru ditahan, namun Anda tetap dapat membuka Lihat Evaluasi."
                pnlAlertWarning.Visible = True
                pnlAlertSpacer.Visible = True
            Else
                pnlAlertWarning.Visible = False
                pnlAlertSpacer.Visible = False
            End If
        End Sub

        Private Function FormatRentangTanggal(periode As PeriodeItem) As String
            Dim idCulture As New CultureInfo("id-ID")
            Dim dtMulai As DateTime
            Dim dtSelesai As DateTime
            Dim okMulai = DateTime.TryParseExact(periode.TanggalMulai, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, dtMulai)
            Dim okSelesai = DateTime.TryParseExact(periode.TanggalSelesai, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, dtSelesai)

            Dim mulaiText As String = If(okMulai, dtMulai.ToString("dd MMM yyyy", idCulture), periode.TanggalMulai)
            Dim selesaiText As String = If(okSelesai, dtSelesai.ToString("dd MMM yyyy", idCulture), periode.TanggalSelesai)
            Return $"Jadwal Pengisian: {mulaiText} s/d {selesaiText}"
        End Function

        Private Async Function LoadAssignmentsAsync() As Task
            dgvEdom.Rows.Clear()
            If cboTahunAkademik.SelectedIndex <= 0 Then
                PerbaruiProgresRingkasan()
                Return
            End If

            Dim selectedPeriode = TryCast(cboTahunAkademik.SelectedItem, PeriodeItem)
            Dim semesterApi As String = If(selectedPeriode IsNot Nothing, selectedPeriode.Semester, NormalizeSemester(cboTahunAkademik.SelectedItem.ToString()))
            Dim nim As String = ModSession.CurrentNIM
            If String.IsNullOrWhiteSpace(nim) Then
                MessageBox.Show("Sesi Mahasiswa tidak ditemukan. Silakan masuk kembali.", "Sesi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                    Dim rowIndex As Integer = dgvEdom.Rows.Add(no, matkul, dosen, status, "Isi Kuesioner")
                    dgvEdom.Rows(rowIndex).Tag = pid
                    no += 1
                Next
                PerbaruiProgresRingkasan()
                dgvEdom.Invalidate()
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal memuat data Penugasan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data Penugasan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If e.ColumnIndex = 0 Then
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                e.CellStyle.ForeColor = ModTheme.ColorTextSecondary
                e.CellStyle.Font = ModTheme.GetMonoFont(8.75!, FontStyle.Regular)
            End If
        End Sub

        Private Sub DgvEdom_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 Then Return

            If e.ColumnIndex = 3 Then
                Dim statusText As String = Convert.ToString(If(e.Value, "Belum Terisi"))
                Dim isBelum As Boolean = statusText.Equals("Belum Terisi", StringComparison.OrdinalIgnoreCase)
                Dim fg As Color = If(isBelum, ModTheme.ColorDangerText, ModTheme.ColorSuccess)
                Dim bg As Color = If(isBelum, ModTheme.ColorDangerSoft, ModTheme.ColorSuccessSoft)
                ModernUi.PaintStatusPillCell(e, statusText, fg, bg)
            ElseIf e.ColumnIndex = 4 Then
                Dim isBelumTerisi As Boolean = String.Equals(Convert.ToString(dgvEdom.Rows(e.RowIndex).Cells(3).Value), "Belum Terisi", StringComparison.OrdinalIgnoreCase)
                If isBelumTerisi Then
                    If _isAksesTerbuka Then
                        ModernUi.PaintActionButtonCell(e, "Isi Kuesioner", UiIconKind.Edit, isPrimary:=True, isDisabled:=False)
                    Else
                        ModernUi.PaintActionButtonCell(e, "Akses Ditutup", UiIconKind.Lock, isPrimary:=False, isDisabled:=True)
                    End If
                Else
                    ModernUi.PaintActionButtonCell(e, "Lihat Evaluasi", UiIconKind.Eye, isPrimary:=False, isDisabled:=False)
                End If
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
                    MessageBox.Show("ID Penugasan tidak tersedia pada baris yang dipilih.", "Data Tidak Valid",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                Dim semester As String = cboTahunAkademik.SelectedItem?.ToString()

                If status = "Belum Terisi" Then
                    If Not _isAksesTerbuka Then
                        MessageBox.Show("Pengisian Kuesioner EDOM saat ini sedang ditutup oleh Admin.", "Akses Ditutup",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    Using formKuesioner As New FormIsiKuesioner(pid, dosen, matkul, semester, False)
                        If formKuesioner.ShowDialog(Me) = DialogResult.OK Then
                            dgvEdom.Rows(e.RowIndex).Cells(3).Value = "Sudah Terisi"
                            dgvEdom.InvalidateRow(e.RowIndex)
                            PerbaruiProgresRingkasan()
                        End If
                    End Using
                Else
                    Using formReview As New FormIsiKuesioner(pid, dosen, matkul, semester, True)
                        formReview.ShowDialog(Me)
                    End Using
                End If
            End If
        End Sub

        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            Dim dialogResult As DialogResult = MessageBox.Show(
                "Apakah Anda yakin ingin keluar dari akun Mahasiswa?",
                "Konfirmasi Keluar",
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
