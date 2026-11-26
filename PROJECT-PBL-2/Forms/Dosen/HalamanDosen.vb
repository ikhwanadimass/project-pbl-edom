Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class HalamanDosen

    Public Property IdDosen As String   ' diisi dari FormLogin
    Private _isLoggingOut As Boolean = False

    Private Sub HalamanDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TerapkanTemaFigma()
        ResetHasilTampilan()
        If String.IsNullOrWhiteSpace(IdDosen) Then
            IdDosen = ModSession.UserId
        End If
        lblNamaDosen.Text = "Dosen: " & ModSession.CurrentNama
        LoadSemesterAsync()
    End Sub

    Private Sub TerapkanTemaFigma()
        Me.BackColor = ModTheme.ColorContentBg

        lblJudul.ForeColor = ModTheme.ColorTextPrimary
        lblNamaDosen.ForeColor = ModTheme.ColorTextSecondary
        lblSemester.ForeColor = ModTheme.ColorTextBody
        lblKetTotal.ForeColor = ModTheme.ColorTextBody
        lblRataTotal.ForeColor = ModTheme.ColorPrimary
        lblSkalaTotal.ForeColor = ModTheme.ColorTextSecondary

        grpMatkul.BackColor = ModTheme.ColorCardBg
        grpMatkul.ForeColor = ModTheme.ColorTextPrimary
        grpKompetensi.BackColor = ModTheme.ColorCardBg
        grpKompetensi.ForeColor = ModTheme.ColorTextPrimary

        For Each track In New Panel() {pnlTrackProfesional, pnlTrackPedagogik, pnlTrackKepribadian, pnlTrackSosial}
            track.BackColor = ModTheme.ColorRowBorder
        Next
        For Each fill In New Panel() {pnlFillProfesional, pnlFillPedagogik, pnlFillKepribadian, pnlFillSosial}
            fill.BackColor = ModTheme.ColorPrimary
        Next

        For Each lbl In New Label() {lblProfesional, lblPedagogik, lblKepribadian, lblSosial}
            lbl.ForeColor = ModTheme.ColorTextBody
        Next

        ModTheme.StyleDataGridView(dgvHasil)
        colRata.DefaultCellStyle.Font = ModTheme.GetMonoFont(9.0F, FontStyle.Bold)
        colRata.DefaultCellStyle.ForeColor = ModTheme.ColorPrimaryDeep

        ModTheme.StyleButtonDanger(btnKeluar)

        ModTheme.ApplyFormThemeFonts(Me)

        For Each lblVal In New Label() {lblValProfesional, lblValPedagogik, lblValKepribadian, lblValSosial}
            lblVal.ForeColor = ModTheme.ColorTextPrimary
            lblVal.Font = ModTheme.GetMonoFont(9.5F, FontStyle.Bold)
        Next
    End Sub

    Private Sub ResetHasilTampilan()
        dgvHasil.Rows.Clear()
        For Each fill In New Panel() {pnlFillProfesional, pnlFillPedagogik, pnlFillKepribadian, pnlFillSosial}
            fill.Width = 0
        Next
        For Each lblVal In New Label() {lblValProfesional, lblValPedagogik, lblValKepribadian, lblValSosial}
            lblVal.Text = "0.00"
        Next
        lblRataTotal.Text = "0.00"
        lblSkalaTotal.Text = "/ 3.00"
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
                MessageBox.Show("Gagal memuat semester: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat semester: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
                                SetKompetensiScore(pnlTrackProfesional, pnlFillProfesional, lblValProfesional, rata)
                            Case "pedagogik"
                                SetKompetensiScore(pnlTrackPedagogik, pnlFillPedagogik, lblValPedagogik, rata)
                            Case "kepribadian"
                                SetKompetensiScore(pnlTrackKepribadian, pnlFillKepribadian, lblValKepribadian, rata)
                            Case "sosial"
                                SetKompetensiScore(pnlTrackSosial, pnlFillSosial, lblValSosial, rata)
                        End Select
                    Next
                End If

                Dim rataTotalToken = ringkasan("rata_total")
                Dim rataTotal As Double = If(IsValidJsonToken(rataTotalToken), Val(rataTotalToken), 0.0)
                lblRataTotal.Text = rataTotal.ToString("0.00")

                ' Tampilkan hasil fuzzy (label, skor fuzzy, derajat tertinggi)
                Dim fuzzy = TryCast(ringkasan("fuzzy"), JObject)
                If fuzzy IsNot Nothing Then
                    Dim labelToken = fuzzy("label")
                    Dim label As String = If(IsValidJsonToken(labelToken), labelToken.ToString(), "-")
                    Dim skorToken = fuzzy("skor_fuzzy")
                    Dim skorFuzzy As Double = If(IsValidJsonToken(skorToken), Val(skorToken), 0.0)
                    Dim derajat = TryCast(fuzzy("derajat"), JObject)
                    Dim derajatMax As Double = 0.0
                    If derajat IsNot Nothing Then
                        For Each prop In derajat
                            If Not IsValidJsonToken(prop.Value) Then Continue For
                            Dim d As Double = Val(prop.Value)
                            If d > derajatMax Then derajatMax = d
                        Next
                    End If
                    lblSkalaTotal.Text = $"{label} ({skorFuzzy.ToString("0.000")}, μ={derajatMax.ToString("0.000")})"
                Else
                    lblSkalaTotal.Text = "/ 3.00"
                End If
            End If

        Catch ex As ApiService.ApiException
            If ex.StatusCode <> 404 Then
                MessageBox.Show("Gagal memuat hasil: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat hasil: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function IsValidJsonToken(token As JToken) As Boolean
        Return token IsNot Nothing AndAlso token.Type <> JTokenType.Null
    End Function

    ''' <summary>
    ''' Mengatur nilai skor kompetensi, ukuran bar meter datar, warna gradien kategori, dan label skor
    ''' </summary>
    Private Sub SetKompetensiScore(trackPanel As Panel, fillPanel As Panel, lblVal As Label, score As Double)
        lblVal.Text = score.ToString("0.00")
        Dim clampedScore As Double = Math.Max(1.0, Math.Min(3.0, score))
        fillPanel.Width = CInt(((clampedScore - 1.0) / 2.0) * trackPanel.Width)
        fillPanel.BackColor = ModTheme.ColorPrimary ' Brand Teal Figma (#0C7D9E) seragam untuk semua bar
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim dialogResult As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar dari akun Dosen?",
            "Konfirmasi Logout",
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
