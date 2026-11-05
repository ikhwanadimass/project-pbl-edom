Imports System.Windows.Forms.DataVisualization.Charting
Imports PROJECT_PBL_2.Modules

Public Class FormAdminDashboard
    Inherits System.Windows.Forms.Form

    Private dataTableMhs As DataTable

    Private Sub FormAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InisialisasiCards()
        InisialisasiPieCharts()
        InisialisasiDataMahasiswaBelumIsi()
    End Sub

    Private Sub InisialisasiCards()
        If ModSession.IsKuisionerOpen Then
            lblAksesVal.Text = "TERBUKA"
            lblAksesVal.ForeColor = ModTheme.ColorSuccess
        Else
            lblAksesVal.Text = "DITUTUP"
            lblAksesVal.ForeColor = ModTheme.ColorDanger
        End If
    End Sub

    Private Sub SetupPieChart(chart As Chart, prodiName As String, sudah As Integer, belum As Integer)
        chart.Series.Clear()
        Dim series As New Series("Series_" & prodiName)
        series.ChartType = SeriesChartType.Pie
        series.IsValueShownAsLabel = True

        Dim pointSudah As DataPoint = series.Points.Add(sudah)
        pointSudah.LegendText = "Sudah (" & sudah.ToString() & ")"
        pointSudah.Label = Math.Round((sudah / (sudah + belum)) * 100).ToString() & "%"
        pointSudah.Color = ModTheme.ColorSuccess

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

