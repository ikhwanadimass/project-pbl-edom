Imports System.Drawing
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class HalamanDosen

    Public Property IdDosen As String   ' diisi dari FormLogin
    Private _isLoggingOut As Boolean = False

    Private _meterProfesional As ModernUi.CompetencyMeterRow
    Private _meterPedagogik As ModernUi.CompetencyMeterRow
    Private _meterKepribadian As ModernUi.CompetencyMeterRow
    Private _meterSosial As ModernUi.CompetencyMeterRow

    Private _klasterLabel As String = "Belum Ada Data"

    Private Sub HalamanDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InisialisasiMeterKompetensi()
        TerapkanTemaModern()
        ResetHasilTampilan()
        If String.IsNullOrWhiteSpace(IdDosen) Then
            IdDosen = ModSession.UserId
        End If
        lblNamaDosen.Text = "Dosen: " & ModSession.CurrentNama
        LoadSemesterAsync()
    End Sub

    Private Sub InisialisasiMeterKompetensi()
        _meterProfesional = New ModernUi.CompetencyMeterRow("Kompetensi Profesional")
        _meterPedagogik = New ModernUi.CompetencyMeterRow("Kompetensi Pedagogik")
        _meterKepribadian = New ModernUi.CompetencyMeterRow("Kompetensi Kepribadian")
        _meterSosial = New ModernUi.CompetencyMeterRow("Kompetensi Sosial")

        pnlKompetensiList.Controls.Clear()
        Dim meters As ModernUi.CompetencyMeterRow() = {_meterProfesional, _meterPedagogik, _meterKepribadian, _meterSosial}
        For i As Integer = meters.Length - 1 To 0 Step -1
            Dim m = meters(i)
            m.Dock = DockStyle.Top
            m.Height = 68
            pnlKompetensiList.Controls.Add(m)
        Next
    End Sub

    Private Sub TerapkanTemaModern()
        ModTheme.EnableDoubleBuffering(Me)
        ModTheme.EnableDoubleBuffering(pnlTopHeader)
        ModTheme.EnableDoubleBuffering(tblWorkspace)
        Me.BackColor = ModTheme.ColorContentBg
        pnlBody.BackColor = ModTheme.ColorContentBg
        pnlRightColumn.BackColor = ModTheme.ColorContentBg
        pnlRightSpacer.BackColor = ModTheme.ColorContentBg

        pnlTopHeader.BackColor = ModTheme.ColorHeader
        ModTheme.AttachBottomBorder(pnlTopHeader, ModTheme.ColorBorder, 1)
        AddHandler pnlTopHeader.Paint, Sub(s, e)
                                           ModernUi.DrawSoftIconBadge(e.Graphics, New Rectangle(22, 16, 42, 42), UiIconKind.AcademicCap, Color.White, ModTheme.ColorPrimary, 10)
                                       End Sub

        For Each card In New Panel() {pnlMatkulCard, pnlRingkasanCard, pnlKompetensiCard}
            card.BackColor = ModTheme.ColorCardBg
            ModTheme.AttachCardBorder(card, ModTheme.ColorBorder, ModTheme.RadiusCard)
        Next

        AddHandler pnlRingkasanCard.Paint, AddressOf PnlRingkasanCard_Paint

        lblJudul.ForeColor = ModTheme.ColorTextPrimary
        lblNamaDosen.ForeColor = ModTheme.ColorTextSecondary
        lblSemester.ForeColor = ModTheme.ColorTextBody
        lblMatkulTitle.ForeColor = ModTheme.ColorTextPrimary
        lblMatkulSub.ForeColor = ModTheme.ColorTextSecondary
        lblKetTotal.ForeColor = ModTheme.ColorTextPrimary
        lblRataTotal.ForeColor = ModTheme.ColorPrimary
        lblSkalaSuffix.ForeColor = ModTheme.ColorTextSecondary
        lblSkalaTotal.ForeColor = ModTheme.ColorTextSecondary
        lblKompTitle.ForeColor = ModTheme.ColorTextPrimary
        lblKompSub.ForeColor = ModTheme.ColorTextSecondary

        ModTheme.StyleDataGridView(dgvHasil)
        colNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colNo.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNo.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colNo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colKelas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colKelas.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colResponden.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colResponden.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colResponden.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colRata.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colRata.DefaultCellStyle.Font = ModTheme.GetMonoFont(9.25F, FontStyle.Bold)
        colRata.DefaultCellStyle.ForeColor = ModTheme.ColorPrimaryDeep
        colRata.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        AddHandler dgvHasil.Paint, AddressOf DgvHasil_PaintEmptyState

        ModTheme.StyleButtonDanger(btnKeluar, UiIconKind.Logout)

        ModTheme.ApplyFormThemeFonts(Me)
        lblJudul.Font = ModTheme.GetDisplayFont(14.0F, FontStyle.Bold)
        lblRataTotal.Font = ModTheme.GetMonoFont(25.0F, FontStyle.Bold)
        lblSkalaTotal.Font = ModTheme.GetUiFont(8.5F, FontStyle.Regular)
    End Sub

    Private Sub PnlRingkasanCard_Paint(sender As Object, e As PaintEventArgs)
        Dim p = DirectCast(sender, Panel)
        Dim fg As Color
        Dim bg As Color
        Dim borderCol As Color

        Select Case _klasterLabel.Trim().ToLowerInvariant()
            Case "baik"
                fg = ModTheme.ColorSuccess
                bg = ModTheme.ColorSuccessSoft
                borderCol = ModTheme.ColorSuccessBorder
            Case "cukup"
                fg = ModTheme.ColorWarningText
                bg = ModTheme.ColorWarningSoft
                borderCol = ModTheme.ColorWarningBorder
            Case "kurang"
                fg = ModTheme.ColorDangerText
                bg = ModTheme.ColorDangerSoft
                borderCol = ModTheme.ColorDangerSoftHover
            Case Else
                fg = ModTheme.ColorTextSecondary
                bg = ModTheme.ColorSurfaceSubtle
                borderCol = ModTheme.ColorBorder
        End Select

        Dim badgeText As String = If(String.IsNullOrWhiteSpace(_klasterLabel), "Belum Ada Data", _klasterLabel.Trim())
        Using badgeFont As Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)
            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Dim measured = TextRenderer.MeasureText(e.Graphics, badgeText, badgeFont, New Size(Integer.MaxValue, Integer.MaxValue), flags)
            Dim pillW As Integer = measured.Width + 30
            Dim pillH As Integer = 28
            Dim pillRect As New Rectangle(p.Width - pillW - 20, 57, pillW, pillH)
            ModernUi.DrawPillBadge(e.Graphics, pillRect, badgeText, fg, bg, borderCol, badgeFont, showDot:=True)
        End Using
    End Sub

    Private Sub DgvHasil_PaintEmptyState(sender As Object, e As PaintEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)
        If dgv.Rows.Count > 0 Then Return
        Dim area As New Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(40, dgv.Height - dgv.ColumnHeadersHeight))
        Using f As Font = ModTheme.GetUiFont(9.0F, FontStyle.Regular)
            TextRenderer.DrawText(e.Graphics, "Belum ada hasil Evaluasi pada Periode EDOM terpilih.", f, area, ModTheme.ColorTextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub ResetHasilTampilan()
        dgvHasil.Rows.Clear()
        If _meterProfesional IsNot Nothing Then _meterProfesional.SetScore(0.0)
        If _meterPedagogik IsNot Nothing Then _meterPedagogik.SetScore(0.0)
        If _meterKepribadian IsNot Nothing Then _meterKepribadian.SetScore(0.0)
        If _meterSosial IsNot Nothing Then _meterSosial.SetScore(0.0)

        lblRataTotal.Text = "0.00"
        _klasterLabel = "Belum Ada Data"
        lblSkalaTotal.Text = "Belum ada Evaluasi Mahasiswa pada Periode EDOM ini."
        PosSuffix()
        pnlRingkasanCard.Invalidate()
        dgvHasil.Invalidate()
    End Sub

    Private Sub PosSuffix()
        lblSkalaSuffix.Left = lblRataTotal.Right + 6
    End Sub

    Private Async Sub LoadSemesterAsync()
        cmbSemester.Items.Clear()

        Dim id As String = If(IdDosen, ModSession.UserId)
        If String.IsNullOrWhiteSpace(id) Then
            Await TambahSemesterFallbackAsync()
            Return
        End If

        Dim needFallback As Boolean = False
        Try
            Dim endpoint As String = $"/hasil/dosen/{Uri.EscapeDataString(id)}/semester"
            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim items = JArray.Parse(json)
            If items.Count = 0 Then
                needFallback = True
            Else
                For Each item In items
                    cmbSemester.Items.Add(item.ToString())
                Next
                cmbSemester.SelectedIndex = 0
            End If
        Catch ex As ApiService.ApiException
            If ex.StatusCode = 404 Then
                needFallback = True
            Else
                MessageBox.Show("Gagal memuat Periode EDOM: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat Periode EDOM: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        If needFallback Then
            Await TambahSemesterFallbackAsync()
        End If
    End Sub

    Private Async Function TambahSemesterFallbackAsync() As Task
        Try
            Dim json As String = Await ApiService.GetAsync("/periode")
            Dim arr = JArray.Parse(json)
            Dim activeIndex As Integer = -1

            For Each p In arr
                Dim sem As String = If(p("semester"), "").ToString()
                If String.IsNullOrWhiteSpace(sem) OrElse cmbSemester.Items.Contains(sem) Then Continue For
                Dim idx As Integer = cmbSemester.Items.Add(sem)
                If CBool(If(p("is_active"), False)) AndAlso activeIndex = -1 Then
                    activeIndex = idx
                End If
            Next

            If activeIndex >= 0 Then
                cmbSemester.SelectedIndex = activeIndex
            ElseIf cmbSemester.Items.Count > 0 Then
                cmbSemester.SelectedIndex = 0
            End If
        Catch
            ' Biarkan daftar semester kosong jika endpoint periode tidak dapat dijangkau
        End Try
    End Function

    Private Sub cmbSemester_SelectedIndexChanged(sender As Object, e As EventArgs) _
            Handles cmbSemester.SelectedIndexChanged
        LoadHasilAsync()
    End Sub

    Private Async Sub LoadHasilAsync()
        ResetHasilTampilan()

        Dim semesterAktif As String = If(cmbSemester.SelectedItem IsNot Nothing, cmbSemester.SelectedItem.ToString(), "")
        If String.IsNullOrWhiteSpace(semesterAktif) Then Return

        Dim id As String = If(IdDosen, ModSession.UserId)
        If String.IsNullOrWhiteSpace(id) Then Return

        Dim endpoint As String = $"/hasil/dosen/{Uri.EscapeDataString(id)}?semester={Uri.EscapeDataString(semesterAktif)}"

        Try
            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim obj = JObject.Parse(json)

            ' Nama dosen dari API (fallback ke session)
            Dim namaToken = obj("nama_dosen")
            Dim namaApi As String = If(IsValidJsonToken(namaToken), namaToken.ToString(), ModSession.CurrentNama)
            If Not String.IsNullOrWhiteSpace(namaApi) Then
                lblNamaDosen.Text = "Dosen: " & namaApi
            End If

            ' Rincian per mata kuliah
            Dim perMatkul = TryCast(obj("per_matkul"), JArray)
            If perMatkul IsNot Nothing Then
                Dim no As Integer = 1
                For Each item As JToken In perMatkul
                    Dim itemObj = TryCast(item, JObject)
                    If itemObj Is Nothing Then Continue For
                    Dim matkul As String = If(IsValidJsonToken(itemObj("matkul")), itemObj("matkul").ToString(), "")
                    Dim kelas As String = If(IsValidJsonToken(itemObj("kelas")), itemObj("kelas").ToString(), "")
                    Dim responden As String = If(IsValidJsonToken(itemObj("responden")), itemObj("responden").ToString(), "0/0")
                    Dim rataToken = itemObj("rata_total")
                    Dim rata As Double = If(IsValidJsonToken(rataToken), Val(rataToken), 0.0)
                    dgvHasil.Rows.Add(no.ToString(), matkul, kelas, responden, rata.ToString("0.00"))
                    no += 1
                Next
            End If

            ' Ringkasan kompetensi & fuzzy
            Dim ringkasan = TryCast(obj("ringkasan"), JObject)
            If ringkasan IsNot Nothing Then
                Dim rataKomp = TryCast(ringkasan("rata_kompetensi"), JObject)
                If rataKomp IsNot Nothing Then
                    For Each prop In rataKomp
                        If Not IsValidJsonToken(prop.Value) Then Continue For
                        Dim kategori As String = prop.Key.ToLower()
                        Dim rata As Double = Val(prop.Value)
                        Select Case kategori
                            Case "profesional"
                                _meterProfesional.SetScore(rata)
                            Case "pedagogik"
                                _meterPedagogik.SetScore(rata)
                            Case "kepribadian"
                                _meterKepribadian.SetScore(rata)
                            Case "sosial"
                                _meterSosial.SetScore(rata)
                        End Select
                    Next
                End If

                Dim rataTotalToken = ringkasan("rata_total")
                Dim rataTotal As Double = If(IsValidJsonToken(rataTotalToken), Val(rataTotalToken), 0.0)
                lblRataTotal.Text = rataTotal.ToString("0.00")
                PosSuffix()

                ' Tampilkan status hasil Evaluasi dari backend FastAPI dan jumlah Evaluasi Mahasiswa yang masuk
                Dim jumlahEvaluasi As Integer = If(IsValidJsonToken(ringkasan("jumlah_responden")), CInt(Val(ringkasan("jumlah_responden"))), 0)
                Dim jumlahMatkul As Integer = dgvHasil.Rows.Count
                Dim fuzzy = TryCast(ringkasan("fuzzy"), JObject)
                If fuzzy IsNot Nothing AndAlso jumlahEvaluasi > 0 Then
                    Dim labelToken = fuzzy("label")
                    Dim label As String = If(IsValidJsonToken(labelToken), labelToken.ToString().Trim(), "Belum Ada Data")
                    _klasterLabel = label
                    If jumlahMatkul > 0 Then
                        lblSkalaTotal.Text = $"Berdasarkan {jumlahEvaluasi} Evaluasi Mahasiswa pada {jumlahMatkul} Mata Kuliah."
                    Else
                        lblSkalaTotal.Text = $"Berdasarkan {jumlahEvaluasi} Evaluasi Mahasiswa pada Periode EDOM ini."
                    End If
                Else
                    _klasterLabel = "Belum Ada Data"
                    lblSkalaTotal.Text = "Belum ada Evaluasi Mahasiswa pada Periode EDOM ini."
                End If
                pnlRingkasanCard.Invalidate()
            End If

            dgvHasil.Invalidate()
        Catch ex As ApiService.ApiException
            If ex.StatusCode <> 404 Then
                MessageBox.Show("Gagal memuat hasil Evaluasi: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat hasil Evaluasi: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function IsValidJsonToken(token As JToken) As Boolean
        Return token IsNot Nothing AndAlso token.Type <> JTokenType.Null
    End Function

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim dialogResult As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar dari akun Dosen?",
            "Konfirmasi Keluar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If dialogResult = DialogResult.Yes Then
            _isLoggingOut = True
            ModSession.LogoutToLogin(Me)
        End If
    End Sub

    Private Sub HalamanDosen_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not _isLoggingOut Then
            Application.Exit()
        End If
    End Sub
End Class
