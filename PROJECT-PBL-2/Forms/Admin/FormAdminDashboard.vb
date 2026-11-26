Imports System.Windows.Forms.DataVisualization.Charting
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminDashboard
    Inherits System.Windows.Forms.Form

    Private Const AdminApiKey As String = "dev-admin-key"
    Private dataTableMhs As DataTable

    Private Sub FormAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TerapkanTemaFigma()
        InisialisasiTabelKosong()
        InisialisasiCards()
        ApiService.SetApiKey(AdminApiKey)
        MuatDashboardAsync()
    End Sub

    Private Sub FormAdminDashboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ApiService.SetApiKey(Nothing)
    End Sub

    Private Sub TerapkanTemaFigma()
        Me.BackColor = ModTheme.ColorContentBg

        For Each card In New Panel() {cardTotalMhs, cardSudah, cardBelum, cardAkses, panelTabelContainer}
            card.BackColor = ModTheme.ColorCardBg
            ModTheme.AttachCardBorder(card, ModTheme.ColorBorder)
        Next

        For Each lblTitle In New Label() {lblTotalMhsTitle, lblSudahTitle, lblBelumTitle, lblAksesTitle, lblCari}
            lblTitle.ForeColor = ModTheme.ColorTextSecondary
        Next

        For Each lblVal In New Label() {lblTotalMhsVal, lblSudahVal, lblBelumVal, lblTabelTitle}
            lblVal.ForeColor = ModTheme.ColorTextPrimary
        Next

        txtCari.ForeColor = ModTheme.ColorTextPrimary
        txtCari.BorderStyle = BorderStyle.FixedSingle

        ModTheme.StyleDataGridView(dgvBelumIsi)
        colNIM.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNIM.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colStatus.DefaultCellStyle.ForeColor = ModTheme.ColorDangerText
        colStatus.DefaultCellStyle.BackColor = ModTheme.ColorDangerSoft
        colStatus.DefaultCellStyle.Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)

        For Each ch In New Chart() {chartTI, chartTMJ, chartTMD, chartRKS}
            ch.BackColor = ModTheme.ColorCardBg
            ch.BorderlineColor = ModTheme.ColorBorder
            ch.BorderlineDashStyle = ChartDashStyle.Solid
            ch.BorderlineWidth = 1
            If ch.Titles.Count > 0 Then
                ch.Titles(0).ForeColor = ModTheme.ColorTextPrimary
                ch.Titles(0).Font = ModTheme.GetUiFont(9.5F, FontStyle.Bold)
            End If
            If ch.Legends.Count > 0 Then
                ch.Legends(0).ForeColor = ModTheme.ColorTextSecondary
                ch.Legends(0).Font = ModTheme.GetUiFont(7.75F, FontStyle.Regular)
            End If
        Next

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub InisialisasiTabelKosong()
        dataTableMhs = New DataTable()
        dataTableMhs.Columns.Add("NIM", GetType(String))
        dataTableMhs.Columns.Add("Nama", GetType(String))
        dataTableMhs.Columns.Add("Prodi", GetType(String))
        dataTableMhs.Columns.Add("Kelas", GetType(String))
        dataTableMhs.Columns.Add("Status", GetType(String))
        dgvBelumIsi.Rows.Clear()
    End Sub

    Private Sub InisialisasiCards()
        If ModSession.IsKuisionerOpen Then
            lblAksesVal.Text = "TERBUKA"
            lblAksesVal.ForeColor = ModTheme.ColorSuccess
        Else
            lblAksesVal.Text = "DITUTUP"
            lblAksesVal.ForeColor = ModTheme.ColorDangerText
        End If
    End Sub

    Private Sub SetupPieChart(chart As Chart, prodiName As String, sudah As Integer, belum As Integer)
        chart.Series.Clear()
        Dim series As New Series("Series_" & prodiName)
        series.ChartType = SeriesChartType.Pie
        series.IsValueShownAsLabel = True
        series.Font = ModTheme.GetUiFont(8.0F, FontStyle.Bold)
        series.LabelForeColor = Color.White

        Dim total As Integer = sudah + belum
        If total <= 0 Then
            Dim emptyPoint As DataPoint = series.Points.Add(1)
            emptyPoint.LegendText = "Belum Ada Data (0)"
            emptyPoint.Label = "0%"
            emptyPoint.Color = ModTheme.ColorBorder
            chart.Series.Add(series)
            Return
        End If

        Dim pctSudah As Integer = CInt(Math.Round((sudah / CDbl(total)) * 100.0))
        Dim pctBelum As Integer = 100 - pctSudah

        Dim pointSudah As DataPoint = series.Points.Add(sudah)
        pointSudah.LegendText = "Sudah (" & sudah.ToString() & ")"
        pointSudah.Label = If(sudah > 0, pctSudah.ToString() & "%", "")
        pointSudah.Color = ModTheme.ColorPrimary

        Dim pointBelum As DataPoint = series.Points.Add(belum)
        pointBelum.LegendText = "Belum (" & belum.ToString() & ")"
        pointBelum.Label = If(belum > 0, pctBelum.ToString() & "%", "")
        pointBelum.Color = ModTheme.ColorDanger

        chart.Series.Add(series)
    End Sub

    Private Async Sub MuatDashboardAsync()
        Try
            Dim endpoint As String = "/admin/dashboard"
            If Not String.IsNullOrWhiteSpace(ModSession.CurrentSemester) Then
                Dim semParam As String = ModSession.CurrentSemester.Replace(" ", "")
                endpoint &= "?semester=" & Uri.EscapeDataString(semParam)
            End If

            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim obj As JObject = JObject.Parse(json)

            Dim totalMhs As Integer = CInt(If(obj("total_mahasiswa"), 0))
            Dim sudahTuntas As Integer = CInt(If(obj("sudah_tuntas"), 0))
            Dim belumTuntas As Integer = CInt(If(obj("belum_tuntas"), 0))
            Dim aksesTerbuka As Boolean = CBool(If(obj("akses_terbuka"), False))

            lblTotalMhsVal.Text = totalMhs.ToString() & " Mhs"
            lblSudahVal.Text = sudahTuntas.ToString() & " Mhs"
            lblBelumVal.Text = belumTuntas.ToString() & " Mhs"
            ModSession.IsKuisionerOpen = aksesTerbuka
            InisialisasiCards()

            Dim chartMap As New Dictionary(Of String, Chart)(StringComparer.OrdinalIgnoreCase) From {
                {"TI", chartTI},
                {"TMJ", chartTMJ},
                {"TMD", chartTMD},
                {"RKS", chartRKS}
            }
            Dim perProdiArr As JArray = TryCast(obj("per_prodi"), JArray)
            If perProdiArr IsNot Nothing Then
                For Each item As JObject In perProdiArr
                    Dim kode As String = Convert.ToString(item("kode"))
                    If chartMap.ContainsKey(kode) Then
                        Dim sCount As Integer = CInt(If(item("sudah"), 0))
                        Dim bCount As Integer = CInt(If(item("belum"), 0))
                        SetupPieChart(chartMap(kode), kode, sCount, bCount)
                    End If
                Next
            End If

            dataTableMhs.Rows.Clear()
            Dim belumArr As JArray = TryCast(obj("mahasiswa_belum_tuntas"), JArray)
            If belumArr IsNot Nothing Then
                For Each mhs As JObject In belumArr
                    Dim nim As String = Convert.ToString(mhs("nim"))
                    Dim nama As String = Convert.ToString(mhs("nama"))
                    Dim prodi As String = Convert.ToString(If(mhs("prodi_nama"), mhs("prodi_kode")))
                    Dim kelas As String = Convert.ToString(mhs("kelas"))
                    Dim status As String = Convert.ToString(mhs("status"))
                    dataTableMhs.Rows.Add(nim, nama, prodi, kelas, status)
                Next
            End If

            TampilkanDataBelumIsi(txtCari.Text)

        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal memuat dashboard admin: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat dashboard admin: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TampilkanDataBelumIsi(rawKeyword As String)
        If dataTableMhs Is Nothing Then Return
        Dim keyword As String = If(rawKeyword, "").Trim().ToLower()
        dgvBelumIsi.Rows.Clear()

        For Each row As DataRow In dataTableMhs.Rows
            If keyword = "" OrElse
               row("NIM").ToString().ToLower().Contains(keyword) OrElse
               row("Nama").ToString().ToLower().Contains(keyword) OrElse
               row("Prodi").ToString().ToLower().Contains(keyword) OrElse
               row("Kelas").ToString().ToLower().Contains(keyword) OrElse
               row("Status").ToString().ToLower().Contains(keyword) Then
                dgvBelumIsi.Rows.Add(row("NIM"), row("Nama"), row("Prodi"), row("Kelas"), row("Status"))
            End If
        Next
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TampilkanDataBelumIsi(txtCari.Text)
    End Sub

End Class
