Imports System.Windows.Forms.DataVisualization.Charting
Imports PROJECT_PBL_2.Modules

Public Class FormAdminDashboard
    Inherits System.Windows.Forms.Form

    Private dataTableMhs As DataTable

    Private Sub FormAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TerapkanTemaFigma()
        InisialisasiCards()
        InisialisasiPieCharts()
        InisialisasiDataMahasiswaBelumIsi()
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

        Dim pointSudah As DataPoint = series.Points.Add(sudah)
        pointSudah.LegendText = "Sudah (" & sudah.ToString() & ")"
        pointSudah.Label = Math.Round((sudah / (sudah + belum)) * 100).ToString() & "%"
        pointSudah.Color = ModTheme.ColorPrimary

        Dim pointBelum As DataPoint = series.Points.Add(belum)
        pointBelum.LegendText = "Belum (" & belum.ToString() & ")"
        pointBelum.Label = Math.Round((belum / (sudah + belum)) * 100).ToString() & "%"
        pointBelum.Color = ModTheme.ColorDanger

        chart.Series.Add(series)
    End Sub

    Private Sub InisialisasiPieCharts()
        ' 4 Prodi sesuai PDF: TI, TMJ, TMD, RKS
        SetupPieChart(chartTI, "TI", 105, 15)
        SetupPieChart(chartTMJ, "TMJ", 95, 25)
        SetupPieChart(chartTMD, "TMD", 98, 22)
        SetupPieChart(chartRKS, "RKS", 87, 33)
    End Sub

    Private Sub InisialisasiDataMahasiswaBelumIsi()
        dataTableMhs = New DataTable()
        dataTableMhs.Columns.Add("NIM", GetType(String))
        dataTableMhs.Columns.Add("Nama", GetType(String))
        dataTableMhs.Columns.Add("Prodi", GetType(String))
        dataTableMhs.Columns.Add("Kelas", GetType(String))
        dataTableMhs.Columns.Add("Status", GetType(String))

        ' Sample data simulasi mahasiswa belum isi EDOM
        dataTableMhs.Rows.Add("2507411001", "Ahmad Fauzi", "Teknik Informatika", "TI-3A", "Belum Mengisi")
        dataTableMhs.Rows.Add("2507411005", "Budi Santoso", "Teknik Multimedia dan Jaringan", "TMJ-3B", "Belum Mengisi")
        dataTableMhs.Rows.Add("2507411012", "Citra Kirana", "Teknik Multimedia Digital", "TMD-3A", "Belum Mengisi")
        dataTableMhs.Rows.Add("2507411019", "Dimas Pratama", "Rekayasa Keamanan Siber", "RKS-3A", "Belum Mengisi")
        dataTableMhs.Rows.Add("2507411028", "Eka Putri", "Teknik Informatika", "TI-3B", "Belum Mengisi")
        dataTableMhs.Rows.Add("2507411035", "Fajar Nugraha", "Teknik Multimedia dan Jaringan", "TMJ-3A", "Belum Mengisi")
        dataTableMhs.Rows.Add("2507411041", "Gilang Ramadhan", "Rekayasa Keamanan Siber", "RKS-3B", "Belum Mengisi")

        dgvBelumIsi.Rows.Clear()
        For Each row As DataRow In dataTableMhs.Rows
            dgvBelumIsi.Rows.Add(row("NIM"), row("Nama"), row("Prodi"), row("Kelas"), row("Status"))
        Next
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        Dim keyword As String = txtCari.Text.Trim().ToLower()
        dgvBelumIsi.Rows.Clear()

        For Each row As DataRow In dataTableMhs.Rows
            If keyword = "" OrElse
               row("NIM").ToString().ToLower().Contains(keyword) OrElse
               row("Nama").ToString().ToLower().Contains(keyword) OrElse
               row("Prodi").ToString().ToLower().Contains(keyword) OrElse
               row("Kelas").ToString().ToLower().Contains(keyword) Then
                dgvBelumIsi.Rows.Add(row("NIM"), row("Nama"), row("Prodi"), row("Kelas"), row("Status"))
            End If
        Next
    End Sub

End Class

