Imports System.Drawing
Imports System.Globalization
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

    Private Structure KlasterStyle
        Public ReadOnly Foreground As Color
        Public ReadOnly Background As Color
        Public ReadOnly Border As Color

        Public Sub New(fg As Color, bg As Color, borderCol As Color)
            Foreground = fg
            Background = bg
            Border = borderCol
        End Sub
    End Structure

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

        For Each card In New Panel() {pnlMatkulCard, pnlRingkasanCard, pnlKompetensiCard}
            card.BackColor = ModTheme.ColorCardBg
            ModTheme.AttachCardBorder(card, ModTheme.ColorBorder, ModTheme.RadiusCard)
        Next

        AddHandler pnlRingkasanCard.Paint, AddressOf PnlRingkasanCard_Paint
        AddHandler pnlRingkasanCard.Resize, AddressOf PnlRingkasanCard_Resize

        lblJudul.ForeColor = ModTheme.ColorTextPrimary
        lblNamaDosen.ForeColor = ModTheme.ColorTextSecondary
        lblSemester.ForeColor = ModTheme.ColorTextBody
        lblMatkulTitle.ForeColor = ModTheme.ColorTextPrimary
        lblMatkulSub.ForeColor = ModTheme.ColorTextSecondary
        lblKetTotal.ForeColor = ModTheme.ColorTextPrimary
        lblSkorTotal.ForeColor = ModTheme.ColorPrimary
        lblSkalaSuffix.ForeColor = ModTheme.ColorTextSecondary
        lblSkalaTotal.ForeColor = ModTheme.ColorTextSecondary
        lblDerajatTotal.ForeColor = ModTheme.ColorTextSecondary
        lblKompTitle.ForeColor = ModTheme.ColorTextPrimary
        lblKompSub.ForeColor = ModTheme.ColorTextSecondary

        ModTheme.StyleDataGridView(dgvHasil)
        dgvHasil.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 8, 8, 8)
        dgvHasil.DefaultCellStyle.Padding = New Padding(8, 6, 8, 6)

        colNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colNo.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNo.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colNo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colKelas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colKelas.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colResponden.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colResponden.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colResponden.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colSkor.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colSkor.DefaultCellStyle.Font = ModTheme.GetMonoFont(9.25F, FontStyle.Bold)
        colSkor.DefaultCellStyle.ForeColor = ModTheme.ColorPrimaryDeep
        colSkor.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight

        colKlaster.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colKlaster.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        colDerajat.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colDerajat.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.25F, FontStyle.Regular)
        colDerajat.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colDerajat.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft

        AddHandler dgvHasil.Paint, AddressOf DgvHasil_PaintEmptyState
        AddHandler dgvHasil.CellPainting, AddressOf DgvHasil_CellPainting

        ModTheme.StyleButtonDanger(btnKeluar)

        ModTheme.ApplyFormThemeFonts(Me)
        lblJudul.Font = ModTheme.GetDisplayFont(14.0F, FontStyle.Bold)
        lblSkorTotal.Font = ModTheme.GetMonoFont(25.0F, FontStyle.Bold)
        lblSkalaTotal.Font = ModTheme.GetUiFont(8.5F, FontStyle.Regular)
        lblDerajatTotal.Font = ModTheme.GetMonoFont(8.25F, FontStyle.Regular)
    End Sub

    Private Shared Function GetKlasterStyle(klaster As String) As KlasterStyle
        Select Case If(klaster, "").Trim().ToLowerInvariant()
            Case "baik"
                Return New KlasterStyle(ModTheme.ColorSuccess, ModTheme.ColorSuccessSoft, ModTheme.ColorSuccessBorder)
            Case "cukup"
                Return New KlasterStyle(ModTheme.ColorWarningText, ModTheme.ColorWarningSoft, ModTheme.ColorWarningBorder)
            Case "kurang"
                Return New KlasterStyle(ModTheme.ColorDangerText, ModTheme.ColorDangerSoft, ModTheme.ColorDangerSoftHover)
            Case Else
                Return New KlasterStyle(ModTheme.ColorTextSecondary, ModTheme.ColorSurfaceSubtle, ModTheme.ColorBorder)
        End Select
    End Function

    Private Sub PnlRingkasanCard_Paint(sender As Object, e As PaintEventArgs)
        Dim p = DirectCast(sender, Panel)
        Dim st = GetKlasterStyle(_klasterLabel)
        Dim fg As Color = st.Foreground
        Dim bg As Color = st.Background
        Dim borderCol As Color = st.Border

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

    Private Sub DgvHasil_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex <> colKlaster.Index Then Return
        Dim klaster As String = If(e.Value IsNot Nothing, e.Value.ToString().Trim(), "-")
        If klaster = "-" Then Return
        Dim st = GetKlasterStyle(klaster)
        ModernUi.PaintStatusPillCell(e, klaster, st.Foreground, st.Background, st.Border, showDot:=True)
    End Sub

    Private Sub PnlRingkasanCard_Resize(sender As Object, e As EventArgs)
        AdjustRingkasanLayout()
    End Sub

    Private Sub AdjustRingkasanLayout()
        lblSkalaSuffix.Left = lblSkorTotal.Right + 8
        lblSkalaSuffix.Top = lblSkorTotal.Top + 18

        Dim availW As Integer = Math.Max(180, pnlRingkasanCard.ClientSize.Width - 40)
        Dim measured = TextRenderer.MeasureText(lblDerajatTotal.Text, lblDerajatTotal.Font, New Size(availW, Integer.MaxValue), TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
        lblDerajatTotal.Width = availW
        lblDerajatTotal.Height = Math.Max(18, measured.Height + 2)
        pnlRingkasanCard.Height = Math.Max(176, lblDerajatTotal.Bottom + 18)
    End Sub

    Private Sub DgvHasil_PaintEmptyState(sender As Object, e As PaintEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)
        If dgv.Rows.Count > 0 Then Return
        Dim area As New Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(40, dgv.Height - dgv.ColumnHeadersHeight))
        Using f As Font = ModTheme.GetUiFont(9.0F, FontStyle.Regular)
            TextRenderer.DrawText(e.Graphics, "Belum ada hasil Evaluasi pada Periode EDOM terpilih.", f, area, ModTheme.ColorTextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub SetRingkasanEmptyState(Optional statusText As String = "Belum ada Evaluasi Mahasiswa pada Periode EDOM ini.")
        lblSkorTotal.Text = "-"
        lblSkalaSuffix.Text = "Skor"
        _klasterLabel = "Belum Ada Data"
        lblSkalaTotal.Text = statusText
        lblDerajatTotal.Text = "Derajat (μ) — " & FormatDerajat(Nothing, False)
        AdjustRingkasanLayout()
    End Sub

    Private Sub ResetHasilTampilan()
        dgvHasil.Rows.Clear()
        If _meterProfesional IsNot Nothing Then _meterProfesional.SetScore(0.0)
        If _meterPedagogik IsNot Nothing Then _meterPedagogik.SetScore(0.0)
        If _meterKepribadian IsNot Nothing Then _meterKepribadian.SetScore(0.0)
        If _meterSosial IsNot Nothing Then _meterSosial.SetScore(0.0)

        SetRingkasanEmptyState()
        pnlRingkasanCard.Invalidate()
        dgvHasil.Invalidate()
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
                    Dim jumlahRespBaris As Integer = TryReadRoundedInt(itemObj, "jumlah_responden")

                    Dim itemFuzzy = TryCast(itemObj("fuzzy"), JObject)
                    Dim skorText As String = "-"
                    Dim klasterText As String = "-"
                    Dim derajatCompact As String = "-"
                    Dim derajatTooltip As String = "Belum ada data evaluasi."

                    Dim skorRow As Double = 0.0
                    If itemFuzzy IsNot Nothing AndAlso jumlahRespBaris > 0 AndAlso TryReadDouble(itemFuzzy("skor_fuzzy"), skorRow) Then
                        skorText = skorRow.ToString("0.00")
                        Dim labelToken = itemFuzzy("label")
                        klasterText = If(IsValidJsonToken(labelToken), labelToken.ToString().Trim(), "-")
                        Dim derajatObj = TryCast(itemFuzzy("derajat"), JObject)
                        derajatCompact = FormatDerajat(derajatObj, True)
                        derajatTooltip = FormatDerajat(derajatObj, False)
                    End If

                    Dim rowIdx As Integer = dgvHasil.Rows.Add(no.ToString(), matkul, kelas, responden, skorText, klasterText, derajatCompact)
                    dgvHasil.Rows(rowIdx).Cells(colDerajat.Index).ToolTipText = derajatTooltip
                    no += 1
                Next
            End If

            ' Ringkasan kompetensi & hasil inferensi Mamdani
            Dim ringkasan = TryCast(obj("ringkasan"), JObject)
            If ringkasan IsNot Nothing Then
                Dim rataKomp = TryCast(ringkasan("rata_kompetensi"), JObject)
                If rataKomp IsNot Nothing Then
                    For Each prop In rataKomp
                        Dim rata As Double = 0.0
                        If Not TryReadDouble(prop.Value, rata) Then Continue For
                        Dim kategori As String = prop.Key.ToLower()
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

                ' Tampilkan skor centroid, klaster, derajat keanggotaan, dan jumlah evaluasi masuk
                Dim jumlahEvaluasi As Integer = TryReadRoundedInt(ringkasan, "jumlah_responden")
                Dim jumlahMatkul As Integer = dgvHasil.Rows.Count
                Dim statusEvaluasiText As String = "Belum ada Evaluasi Mahasiswa pada Periode EDOM ini."
                If jumlahEvaluasi > 0 Then
                    If jumlahMatkul > 0 Then
                        statusEvaluasiText = $"Berdasarkan {jumlahEvaluasi} Evaluasi Mahasiswa pada {jumlahMatkul} Mata Kuliah."
                    Else
                        statusEvaluasiText = $"Berdasarkan {jumlahEvaluasi} Evaluasi Mahasiswa pada Periode EDOM ini."
                    End If
                End If

                Dim fuzzy = TryCast(ringkasan("fuzzy"), JObject)
                Dim skorFuzzy As Double = 0.0
                If fuzzy IsNot Nothing AndAlso jumlahEvaluasi > 0 AndAlso TryReadDouble(fuzzy("skor_fuzzy"), skorFuzzy) Then
                    lblSkorTotal.Text = skorFuzzy.ToString("0.00")
                    Dim labelToken = fuzzy("label")
                    _klasterLabel = If(IsValidJsonToken(labelToken), labelToken.ToString().Trim(), "Belum Ada Data")
                    lblSkalaTotal.Text = statusEvaluasiText
                    lblDerajatTotal.Text = "Derajat (μ) — " & FormatDerajat(TryCast(fuzzy("derajat"), JObject), False)
                    AdjustRingkasanLayout()
                Else
                    SetRingkasanEmptyState(statusEvaluasiText)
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

    Private Shared Function TryReadRoundedInt(obj As JObject, key As String) As Integer
        Dim value As Double = 0.0
        If obj IsNot Nothing AndAlso TryReadDouble(obj(key), value) Then
            Return CInt(Math.Round(value))
        End If
        Return 0
    End Function

    Private Shared Function TryReadDouble(token As JToken, ByRef value As Double) As Boolean
        If Not IsValidJsonToken(token) Then Return False
        If token.Type = JTokenType.Float OrElse token.Type = JTokenType.Integer Then
            value = token.Value(Of Double)()
            Return True
        End If
        Return Double.TryParse(token.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, value)
    End Function

    Private Shared Function FormatDerajat(derajat As JObject, compact As Boolean) As String
        Dim keys As String() = {"Kurang", "Cukup", "Baik"}
        Dim prefixes As String() = {"K", "C", "B"}
        Dim parts(keys.Length - 1) As String

        For i As Integer = 0 To keys.Length - 1
            Dim mu As Double = 0.0
            Dim valText As String = "-"
            If derajat IsNot Nothing AndAlso TryReadDouble(derajat(keys(i)), mu) Then
                valText = mu.ToString("0.000")
            End If

            If compact Then
                parts(i) = prefixes(i) & ":" & valText
            Else
                parts(i) = keys(i) & ": " & valText
            End If
        Next

        Return String.Join(If(compact, " ", " · "), parts)
    End Function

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
