<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAdminDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Title1 As System.Windows.Forms.DataVisualization.Charting.Title = New System.Windows.Forms.DataVisualization.Charting.Title()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Title2 As System.Windows.Forms.DataVisualization.Charting.Title = New System.Windows.Forms.DataVisualization.Charting.Title()
        Dim ChartArea3 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend3 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series3 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Title3 As System.Windows.Forms.DataVisualization.Charting.Title = New System.Windows.Forms.DataVisualization.Charting.Title()
        Dim ChartArea4 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend4 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Title4 As System.Windows.Forms.DataVisualization.Charting.Title = New System.Windows.Forms.DataVisualization.Charting.Title()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.panelTopCards = New System.Windows.Forms.Panel()
        Me.cardAkses = New System.Windows.Forms.Panel()
        Me.lblAksesVal = New System.Windows.Forms.Label()
        Me.lblAksesTitle = New System.Windows.Forms.Label()
        Me.cardBelum = New System.Windows.Forms.Panel()
        Me.lblBelumVal = New System.Windows.Forms.Label()
        Me.lblBelumTitle = New System.Windows.Forms.Label()
        Me.cardSudah = New System.Windows.Forms.Panel()
        Me.lblSudahVal = New System.Windows.Forms.Label()
        Me.lblSudahTitle = New System.Windows.Forms.Label()
        Me.cardTotalMhs = New System.Windows.Forms.Panel()
        Me.lblTotalMhsVal = New System.Windows.Forms.Label()
        Me.lblTotalMhsTitle = New System.Windows.Forms.Label()
        Me.panelCharts = New System.Windows.Forms.TableLayoutPanel()
        Me.chartTI = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chartTMJ = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chartTMD = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chartRKS = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.panelTabelContainer = New System.Windows.Forms.Panel()
        Me.dgvBelumIsi = New System.Windows.Forms.DataGridView()
        Me.colNIM = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colProdi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelTabelHeader = New System.Windows.Forms.Panel()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.lblTabelTitle = New System.Windows.Forms.Label()
        Me.panelTopCards.SuspendLayout()
        Me.cardAkses.SuspendLayout()
        Me.cardBelum.SuspendLayout()
        Me.cardSudah.SuspendLayout()
        Me.cardTotalMhs.SuspendLayout()
        Me.panelCharts.SuspendLayout()
        CType(Me.chartTI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartTMJ, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartTMD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartRKS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelContainer.SuspendLayout()
        CType(Me.dgvBelumIsi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelTopCards
        '
        Me.panelTopCards.Controls.Add(Me.cardAkses)
        Me.panelTopCards.Controls.Add(Me.cardBelum)
        Me.panelTopCards.Controls.Add(Me.cardSudah)
        Me.panelTopCards.Controls.Add(Me.cardTotalMhs)
        Me.panelTopCards.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTopCards.Location = New System.Drawing.Point(15, 15)
        Me.panelTopCards.Name = "panelTopCards"
        Me.panelTopCards.Size = New System.Drawing.Size(940, 85)
        Me.panelTopCards.TabIndex = 0
        '
        'cardAkses
        '
        Me.cardAkses.BackColor = System.Drawing.Color.White
        Me.cardAkses.Controls.Add(Me.lblAksesVal)
        Me.cardAkses.Controls.Add(Me.lblAksesTitle)
        Me.cardAkses.Location = New System.Drawing.Point(690, 0)
        Me.cardAkses.Name = "cardAkses"
        Me.cardAkses.Padding = New System.Windows.Forms.Padding(12)
        Me.cardAkses.Size = New System.Drawing.Size(220, 75)
        Me.cardAkses.TabIndex = 3
        '
        'lblAksesVal
        '
        Me.lblAksesVal.AutoSize = True
        Me.lblAksesVal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblAksesVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.lblAksesVal.Location = New System.Drawing.Point(10, 32)
        Me.lblAksesVal.Name = "lblAksesVal"
        Me.lblAksesVal.Size = New System.Drawing.Size(139, 37)
        Me.lblAksesVal.TabIndex = 1
        Me.lblAksesVal.Text = "TERBUKA"
        '
        'lblAksesTitle
        '
        Me.lblAksesTitle.AutoSize = True
        Me.lblAksesTitle.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblAksesTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblAksesTitle.Location = New System.Drawing.Point(11, 12)
        Me.lblAksesTitle.Name = "lblAksesTitle"
        Me.lblAksesTitle.Size = New System.Drawing.Size(155, 20)
        Me.lblAksesTitle.TabIndex = 0
        Me.lblAksesTitle.Text = "Status Akses Kuisioner"
        '
        'cardBelum
        '
        Me.cardBelum.BackColor = System.Drawing.Color.White
        Me.cardBelum.Controls.Add(Me.lblBelumVal)
        Me.cardBelum.Controls.Add(Me.lblBelumTitle)
        Me.cardBelum.Location = New System.Drawing.Point(460, 0)
        Me.cardBelum.Name = "cardBelum"
        Me.cardBelum.Padding = New System.Windows.Forms.Padding(12)
        Me.cardBelum.Size = New System.Drawing.Size(220, 75)
        Me.cardBelum.TabIndex = 2
        '
        'lblBelumVal
        '
        Me.lblBelumVal.AutoSize = True
        Me.lblBelumVal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBelumVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblBelumVal.Location = New System.Drawing.Point(10, 30)
        Me.lblBelumVal.Name = "lblBelumVal"
        Me.lblBelumVal.Size = New System.Drawing.Size(120, 41)
        Me.lblBelumVal.TabIndex = 1
        Me.lblBelumVal.Text = "95 Mhs"
        '
        'lblBelumTitle
        '
        Me.lblBelumTitle.AutoSize = True
        Me.lblBelumTitle.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBelumTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblBelumTitle.Location = New System.Drawing.Point(11, 12)
        Me.lblBelumTitle.Name = "lblBelumTitle"
        Me.lblBelumTitle.Size = New System.Drawing.Size(154, 20)
        Me.lblBelumTitle.TabIndex = 0
        Me.lblBelumTitle.Text = "Belum Mengisi EDOM"
        '
        'cardSudah
        '
        Me.cardSudah.BackColor = System.Drawing.Color.White
        Me.cardSudah.Controls.Add(Me.lblSudahVal)
        Me.cardSudah.Controls.Add(Me.lblSudahTitle)
        Me.cardSudah.Location = New System.Drawing.Point(230, 0)
        Me.cardSudah.Name = "cardSudah"
        Me.cardSudah.Padding = New System.Windows.Forms.Padding(12)
        Me.cardSudah.Size = New System.Drawing.Size(220, 75)
        Me.cardSudah.TabIndex = 1
        '
        'lblSudahVal
        '
        Me.lblSudahVal.AutoSize = True
        Me.lblSudahVal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblSudahVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblSudahVal.Location = New System.Drawing.Point(10, 30)
        Me.lblSudahVal.Name = "lblSudahVal"
        Me.lblSudahVal.Size = New System.Drawing.Size(137, 41)
        Me.lblSudahVal.TabIndex = 1
        Me.lblSudahVal.Text = "385 Mhs"
        '
        'lblSudahTitle
        '
        Me.lblSudahTitle.AutoSize = True
        Me.lblSudahTitle.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSudahTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSudahTitle.Location = New System.Drawing.Point(11, 12)
        Me.lblSudahTitle.Name = "lblSudahTitle"
        Me.lblSudahTitle.Size = New System.Drawing.Size(153, 20)
        Me.lblSudahTitle.TabIndex = 0
        Me.lblSudahTitle.Text = "Sudah Mengisi EDOM"
        '
        'cardTotalMhs
        '
        Me.cardTotalMhs.BackColor = System.Drawing.Color.White
        Me.cardTotalMhs.Controls.Add(Me.lblTotalMhsVal)
        Me.cardTotalMhs.Controls.Add(Me.lblTotalMhsTitle)
        Me.cardTotalMhs.Location = New System.Drawing.Point(0, 0)
        Me.cardTotalMhs.Name = "cardTotalMhs"
        Me.cardTotalMhs.Padding = New System.Windows.Forms.Padding(12)
        Me.cardTotalMhs.Size = New System.Drawing.Size(220, 75)
        Me.cardTotalMhs.TabIndex = 0
        '
        'lblTotalMhsVal
        '
        Me.lblTotalMhsVal.AutoSize = True
        Me.lblTotalMhsVal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMhsVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTotalMhsVal.Location = New System.Drawing.Point(10, 30)
        Me.lblTotalMhsVal.Name = "lblTotalMhsVal"
        Me.lblTotalMhsVal.Size = New System.Drawing.Size(137, 41)
        Me.lblTotalMhsVal.TabIndex = 1
        Me.lblTotalMhsVal.Text = "480 Mhs"
        '
        'lblTotalMhsTitle
        '
        Me.lblTotalMhsTitle.AutoSize = True
        Me.lblTotalMhsTitle.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblTotalMhsTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblTotalMhsTitle.Location = New System.Drawing.Point(11, 12)
        Me.lblTotalMhsTitle.Name = "lblTotalMhsTitle"
        Me.lblTotalMhsTitle.Size = New System.Drawing.Size(118, 20)
        Me.lblTotalMhsTitle.TabIndex = 0
        Me.lblTotalMhsTitle.Text = "Total Mahasiswa"
        '
        'panelCharts
        '
        Me.panelCharts.ColumnCount = 4
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.Controls.Add(Me.chartTI, 0, 0)
        Me.panelCharts.Controls.Add(Me.chartTMJ, 1, 0)
        Me.panelCharts.Controls.Add(Me.chartTMD, 2, 0)
        Me.panelCharts.Controls.Add(Me.chartRKS, 3, 0)
        Me.panelCharts.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelCharts.Location = New System.Drawing.Point(15, 100)
        Me.panelCharts.Name = "panelCharts"
        Me.panelCharts.RowCount = 1
        Me.panelCharts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.panelCharts.Size = New System.Drawing.Size(940, 220)
        Me.panelCharts.TabIndex = 1
        '
        'chartTI
        '
        ChartArea1.Name = "ChartArea1"
        Me.chartTI.ChartAreas.Add(ChartArea1)
        Me.chartTI.Dock = System.Windows.Forms.DockStyle.Fill
        Legend1.Alignment = System.Drawing.StringAlignment.Center
        Legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        Legend1.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Legend1.IsTextAutoFit = False
        Legend1.Name = "Legend1"
        Me.chartTI.Legends.Add(Legend1)
        Me.chartTI.Location = New System.Drawing.Point(3, 3)
        Me.chartTI.Name = "chartTI"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series1.Legend = "Legend1"
        Series1.Name = "SeriesTI"
        Me.chartTI.Series.Add(Series1)
        Me.chartTI.Size = New System.Drawing.Size(229, 214)
        Me.chartTI.TabIndex = 0
        Title1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Title1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Title1.Name = "Title1"
        Title1.Text = "Prodi TI (D4)"
        Me.chartTI.Titles.Add(Title1)
        '
        'chartTMJ
        '
        ChartArea2.Name = "ChartArea1"
        Me.chartTMJ.ChartAreas.Add(ChartArea2)
        Me.chartTMJ.Dock = System.Windows.Forms.DockStyle.Fill
        Legend2.Alignment = System.Drawing.StringAlignment.Center
        Legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        Legend2.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Legend2.IsTextAutoFit = False
        Legend2.Name = "Legend1"
        Me.chartTMJ.Legends.Add(Legend2)
        Me.chartTMJ.Location = New System.Drawing.Point(238, 3)
        Me.chartTMJ.Name = "chartTMJ"
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series2.Legend = "Legend1"
        Series2.Name = "SeriesTMJ"
        Me.chartTMJ.Series.Add(Series2)
        Me.chartTMJ.Size = New System.Drawing.Size(229, 214)
        Me.chartTMJ.TabIndex = 1
        Title2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Title2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Title2.Name = "Title1"
        Title2.Text = "Prodi TMJ (D4)"
        Me.chartTMJ.Titles.Add(Title2)
        '
        'chartTMD
        '
        ChartArea3.Name = "ChartArea1"
        Me.chartTMD.ChartAreas.Add(ChartArea3)
        Me.chartTMD.Dock = System.Windows.Forms.DockStyle.Fill
        Legend3.Alignment = System.Drawing.StringAlignment.Center
        Legend3.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        Legend3.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Legend3.IsTextAutoFit = False
        Legend3.Name = "Legend1"
        Me.chartTMD.Legends.Add(Legend3)
        Me.chartTMD.Location = New System.Drawing.Point(473, 3)
        Me.chartTMD.Name = "chartTMD"
        Series3.ChartArea = "ChartArea1"
        Series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series3.Legend = "Legend1"
        Series3.Name = "SeriesTMD"
        Me.chartTMD.Series.Add(Series3)
        Me.chartTMD.Size = New System.Drawing.Size(229, 214)
        Me.chartTMD.TabIndex = 2
        Title3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Title3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Title3.Name = "Title1"
        Title3.Text = "Prodi TMD (D4)"
        Me.chartTMD.Titles.Add(Title3)
        '
        'chartRKS
        '
        ChartArea4.Name = "ChartArea1"
        Me.chartRKS.ChartAreas.Add(ChartArea4)
        Me.chartRKS.Dock = System.Windows.Forms.DockStyle.Fill
        Legend4.Alignment = System.Drawing.StringAlignment.Center
        Legend4.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        Legend4.Font = New System.Drawing.Font("Segoe UI", 7.5!)
        Legend4.IsTextAutoFit = False
        Legend4.Name = "Legend1"
        Me.chartRKS.Legends.Add(Legend4)
        Me.chartRKS.Location = New System.Drawing.Point(708, 3)
        Me.chartRKS.Name = "chartRKS"
        Series4.ChartArea = "ChartArea1"
        Series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series4.Legend = "Legend1"
        Series4.Name = "SeriesRKS"
        Me.chartRKS.Series.Add(Series4)
        Me.chartRKS.Size = New System.Drawing.Size(229, 214)
        Me.chartRKS.TabIndex = 3
        Title4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Title4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Title4.Name = "Title1"
        Title4.Text = "Prodi RKS (D4)"
        Me.chartRKS.Titles.Add(Title4)
        '
        'panelTabelContainer
        '
        Me.panelTabelContainer.BackColor = System.Drawing.Color.White
        Me.panelTabelContainer.Controls.Add(Me.dgvBelumIsi)
        Me.panelTabelContainer.Controls.Add(Me.panelTabelHeader)
        Me.panelTabelContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelTabelContainer.Location = New System.Drawing.Point(15, 320)
        Me.panelTabelContainer.Name = "panelTabelContainer"
        Me.panelTabelContainer.Padding = New System.Windows.Forms.Padding(12)
        Me.panelTabelContainer.Size = New System.Drawing.Size(940, 265)
        Me.panelTabelContainer.TabIndex = 2
        '
        'dgvBelumIsi
        '
        Me.dgvBelumIsi.AllowUserToAddRows = False
        Me.dgvBelumIsi.AllowUserToDeleteRows = False
        Me.dgvBelumIsi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBelumIsi.BackgroundColor = System.Drawing.Color.White
        Me.dgvBelumIsi.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvBelumIsi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBelumIsi.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNIM, Me.colNama, Me.colProdi, Me.colKelas, Me.colStatus})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvBelumIsi.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvBelumIsi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvBelumIsi.Location = New System.Drawing.Point(12, 57)
        Me.dgvBelumIsi.Name = "dgvBelumIsi"
        Me.dgvBelumIsi.ReadOnly = True
        Me.dgvBelumIsi.RowHeadersVisible = False
        Me.dgvBelumIsi.RowHeadersWidth = 51
        Me.dgvBelumIsi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBelumIsi.Size = New System.Drawing.Size(916, 196)
        Me.dgvBelumIsi.TabIndex = 1
        '
        'colNIM
        '
        Me.colNIM.FillWeight = 85.0!
        Me.colNIM.HeaderText = "NIM"
        Me.colNIM.MinimumWidth = 6
        Me.colNIM.Name = "colNIM"
        Me.colNIM.ReadOnly = True
        '
        'colNama
        '
        Me.colNama.FillWeight = 140.0!
        Me.colNama.HeaderText = "Nama Mahasiswa"
        Me.colNama.MinimumWidth = 6
        Me.colNama.Name = "colNama"
        Me.colNama.ReadOnly = True
        '
        'colProdi
        '
        Me.colProdi.FillWeight = 110.0!
        Me.colProdi.HeaderText = "Program Studi"
        Me.colProdi.MinimumWidth = 6
        Me.colProdi.Name = "colProdi"
        Me.colProdi.ReadOnly = True
        '
        'colKelas
        '
        Me.colKelas.FillWeight = 60.0!
        Me.colKelas.HeaderText = "Kelas"
        Me.colKelas.MinimumWidth = 6
        Me.colKelas.Name = "colKelas"
        Me.colKelas.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.FillWeight = 80.0!
        Me.colStatus.HeaderText = "Status EDOM"
        Me.colStatus.MinimumWidth = 6
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'panelTabelHeader
        '
        Me.panelTabelHeader.Controls.Add(Me.txtCari)
        Me.panelTabelHeader.Controls.Add(Me.lblCari)
        Me.panelTabelHeader.Controls.Add(Me.lblTabelTitle)
        Me.panelTabelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTabelHeader.Location = New System.Drawing.Point(12, 12)
        Me.panelTabelHeader.Name = "panelTabelHeader"
        Me.panelTabelHeader.Size = New System.Drawing.Size(916, 45)
        Me.panelTabelHeader.TabIndex = 0
        '
        'txtCari
        '
        Me.txtCari.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCari.Location = New System.Drawing.Point(716, 10)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(200, 27)
        Me.txtCari.TabIndex = 2
        '
        'lblCari
        '
        Me.lblCari.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCari.AutoSize = True
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblCari.Location = New System.Drawing.Point(634, 14)
        Me.lblCari.Name = "lblCari"
        Me.lblCari.Size = New System.Drawing.Size(74, 20)
        Me.lblCari.TabIndex = 1
        Me.lblCari.Text = "Cari Data:"
        '
        'lblTabelTitle
        '
        Me.lblTabelTitle.AutoSize = True
        Me.lblTabelTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTabelTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTabelTitle.Location = New System.Drawing.Point(3, 11)
        Me.lblTabelTitle.Name = "lblTabelTitle"
        Me.lblTabelTitle.Size = New System.Drawing.Size(386, 25)
        Me.lblTabelTitle.TabIndex = 0
        Me.lblTabelTitle.Text = "📋 Daftar Mahasiswa Belum Mengisi EDOM"
        '
        'FormAdminDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(970, 600)
        Me.Controls.Add(Me.panelTabelContainer)
        Me.Controls.Add(Me.panelCharts)
        Me.Controls.Add(Me.panelTopCards)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminDashboard"
        Me.Padding = New System.Windows.Forms.Padding(15)
        Me.Text = "Dashboard Admin"
        Me.panelTopCards.ResumeLayout(False)
        Me.cardAkses.ResumeLayout(False)
        Me.cardAkses.PerformLayout()
        Me.cardBelum.ResumeLayout(False)
        Me.cardBelum.PerformLayout()
        Me.cardSudah.ResumeLayout(False)
        Me.cardSudah.PerformLayout()
        Me.cardTotalMhs.ResumeLayout(False)
        Me.cardTotalMhs.PerformLayout()
        Me.panelCharts.ResumeLayout(False)
        CType(Me.chartTI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartTMJ, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartTMD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartRKS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelContainer.ResumeLayout(False)
        CType(Me.dgvBelumIsi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelHeader.ResumeLayout(False)
        Me.panelTabelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTopCards As System.Windows.Forms.Panel
    Friend WithEvents cardTotalMhs As System.Windows.Forms.Panel
    Friend WithEvents lblTotalMhsTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalMhsVal As System.Windows.Forms.Label
    Friend WithEvents cardSudah As System.Windows.Forms.Panel
    Friend WithEvents lblSudahVal As System.Windows.Forms.Label
    Friend WithEvents lblSudahTitle As System.Windows.Forms.Label
    Friend WithEvents cardBelum As System.Windows.Forms.Panel
    Friend WithEvents lblBelumVal As System.Windows.Forms.Label
    Friend WithEvents lblBelumTitle As System.Windows.Forms.Label
    Friend WithEvents cardAkses As System.Windows.Forms.Panel
    Friend WithEvents lblAksesVal As System.Windows.Forms.Label
    Friend WithEvents lblAksesTitle As System.Windows.Forms.Label
    Friend WithEvents panelCharts As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents chartTI As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents chartTMJ As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents chartTMD As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents chartRKS As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents panelTabelContainer As System.Windows.Forms.Panel
    Friend WithEvents panelTabelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTabelTitle As System.Windows.Forms.Label
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents dgvBelumIsi As System.Windows.Forms.DataGridView
    Friend WithEvents colNIM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNama As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colProdi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKelas As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
