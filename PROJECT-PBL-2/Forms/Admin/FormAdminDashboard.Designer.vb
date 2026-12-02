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
        Me.panelTopCards = New System.Windows.Forms.TableLayoutPanel()
        Me.cardTotalMhs = New System.Windows.Forms.Panel()
        Me.lblTotalMhsMeta = New System.Windows.Forms.Label()
        Me.lblTotalMhsVal = New System.Windows.Forms.Label()
        Me.lblTotalMhsTitle = New System.Windows.Forms.Label()
        Me.cardSudah = New System.Windows.Forms.Panel()
        Me.lblSudahMeta = New System.Windows.Forms.Label()
        Me.lblSudahVal = New System.Windows.Forms.Label()
        Me.lblSudahTitle = New System.Windows.Forms.Label()
        Me.cardBelum = New System.Windows.Forms.Panel()
        Me.lblBelumMeta = New System.Windows.Forms.Label()
        Me.lblBelumVal = New System.Windows.Forms.Label()
        Me.lblBelumTitle = New System.Windows.Forms.Label()
        Me.cardAkses = New System.Windows.Forms.Panel()
        Me.lblAksesMeta = New System.Windows.Forms.Label()
        Me.lblAksesVal = New System.Windows.Forms.Label()
        Me.lblAksesTitle = New System.Windows.Forms.Label()
        Me.panelCharts = New System.Windows.Forms.TableLayoutPanel()
        Me.panelTabelContainer = New System.Windows.Forms.Panel()
        Me.dgvBelumIsi = New System.Windows.Forms.DataGridView()
        Me.colNIM = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colProdi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelTabelHeader = New System.Windows.Forms.Panel()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblTabelSub = New System.Windows.Forms.Label()
        Me.lblTabelTitle = New System.Windows.Forms.Label()
        Me.panelTopCards.SuspendLayout()
        Me.cardTotalMhs.SuspendLayout()
        Me.cardSudah.SuspendLayout()
        Me.cardBelum.SuspendLayout()
        Me.cardAkses.SuspendLayout()
        Me.panelTabelContainer.SuspendLayout()
        CType(Me.dgvBelumIsi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelTopCards
        '
        Me.panelTopCards.ColumnCount = 4
        Me.panelTopCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelTopCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelTopCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelTopCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelTopCards.Controls.Add(Me.cardTotalMhs, 0, 0)
        Me.panelTopCards.Controls.Add(Me.cardSudah, 1, 0)
        Me.panelTopCards.Controls.Add(Me.cardBelum, 2, 0)
        Me.panelTopCards.Controls.Add(Me.cardAkses, 3, 0)
        Me.panelTopCards.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTopCards.Location = New System.Drawing.Point(20, 18)
        Me.panelTopCards.Name = "panelTopCards"
        Me.panelTopCards.Padding = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.panelTopCards.RowCount = 1
        Me.panelTopCards.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.panelTopCards.Size = New System.Drawing.Size(936, 108)
        Me.panelTopCards.TabIndex = 0
        '
        'cardTotalMhs
        '
        Me.cardTotalMhs.BackColor = System.Drawing.Color.White
        Me.cardTotalMhs.Controls.Add(Me.lblTotalMhsMeta)
        Me.cardTotalMhs.Controls.Add(Me.lblTotalMhsVal)
        Me.cardTotalMhs.Controls.Add(Me.lblTotalMhsTitle)
        Me.cardTotalMhs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cardTotalMhs.Location = New System.Drawing.Point(0, 0)
        Me.cardTotalMhs.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.cardTotalMhs.Name = "cardTotalMhs"
        Me.cardTotalMhs.Size = New System.Drawing.Size(222, 96)
        Me.cardTotalMhs.TabIndex = 0
        '
        'lblTotalMhsTitle
        '
        Me.lblTotalMhsTitle.AutoSize = True
        Me.lblTotalMhsTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMhsTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblTotalMhsTitle.Location = New System.Drawing.Point(16, 14)
        Me.lblTotalMhsTitle.Name = "lblTotalMhsTitle"
        Me.lblTotalMhsTitle.Size = New System.Drawing.Size(99, 15)
        Me.lblTotalMhsTitle.TabIndex = 0
        Me.lblTotalMhsTitle.Text = "Total Mahasiswa"
        '
        'lblTotalMhsVal
        '
        Me.lblTotalMhsVal.AutoSize = True
        Me.lblTotalMhsVal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMhsVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTotalMhsVal.Location = New System.Drawing.Point(15, 36)
        Me.lblTotalMhsVal.Name = "lblTotalMhsVal"
        Me.lblTotalMhsVal.Size = New System.Drawing.Size(28, 32)
        Me.lblTotalMhsVal.TabIndex = 1
        Me.lblTotalMhsVal.Text = "-"
        '
        'lblTotalMhsMeta
        '
        Me.lblTotalMhsMeta.AutoSize = True
        Me.lblTotalMhsMeta.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblTotalMhsMeta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(115, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblTotalMhsMeta.Location = New System.Drawing.Point(16, 70)
        Me.lblTotalMhsMeta.Name = "lblTotalMhsMeta"
        Me.lblTotalMhsMeta.Size = New System.Drawing.Size(134, 13)
        Me.lblTotalMhsMeta.TabIndex = 2
        Me.lblTotalMhsMeta.Text = "Terdaftar pada semester aktif"
        '
        'cardSudah
        '
        Me.cardSudah.BackColor = System.Drawing.Color.White
        Me.cardSudah.Controls.Add(Me.lblSudahMeta)
        Me.cardSudah.Controls.Add(Me.lblSudahVal)
        Me.cardSudah.Controls.Add(Me.lblSudahTitle)
        Me.cardSudah.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cardSudah.Location = New System.Drawing.Point(234, 0)
        Me.cardSudah.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.cardSudah.Name = "cardSudah"
        Me.cardSudah.Size = New System.Drawing.Size(222, 96)
        Me.cardSudah.TabIndex = 1
        '
        'lblSudahTitle
        '
        Me.lblSudahTitle.AutoSize = True
        Me.lblSudahTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblSudahTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSudahTitle.Location = New System.Drawing.Point(16, 14)
        Me.lblSudahTitle.Name = "lblSudahTitle"
        Me.lblSudahTitle.Size = New System.Drawing.Size(118, 15)
        Me.lblSudahTitle.TabIndex = 0
        Me.lblSudahTitle.Text = "Sudah Tuntas EDOM"
        '
        'lblSudahVal
        '
        Me.lblSudahVal.AutoSize = True
        Me.lblSudahVal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblSudahVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblSudahVal.Location = New System.Drawing.Point(15, 36)
        Me.lblSudahVal.Name = "lblSudahVal"
        Me.lblSudahVal.Size = New System.Drawing.Size(28, 32)
        Me.lblSudahVal.TabIndex = 1
        Me.lblSudahVal.Text = "-"
        '
        'lblSudahMeta
        '
        Me.lblSudahMeta.AutoSize = True
        Me.lblSudahMeta.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblSudahMeta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.lblSudahMeta.Location = New System.Drawing.Point(16, 70)
        Me.lblSudahMeta.Name = "lblSudahMeta"
        Me.lblSudahMeta.Size = New System.Drawing.Size(112, 13)
        Me.lblSudahMeta.TabIndex = 2
        Me.lblSudahMeta.Text = "0% tingkat partisipasi"
        '
        'cardBelum
        '
        Me.cardBelum.BackColor = System.Drawing.Color.White
        Me.cardBelum.Controls.Add(Me.lblBelumMeta)
        Me.cardBelum.Controls.Add(Me.lblBelumVal)
        Me.cardBelum.Controls.Add(Me.lblBelumTitle)
        Me.cardBelum.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cardBelum.Location = New System.Drawing.Point(468, 0)
        Me.cardBelum.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.cardBelum.Name = "cardBelum"
        Me.cardBelum.Size = New System.Drawing.Size(222, 96)
        Me.cardBelum.TabIndex = 2
        '
        'lblBelumTitle
        '
        Me.lblBelumTitle.AutoSize = True
        Me.lblBelumTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblBelumTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblBelumTitle.Location = New System.Drawing.Point(16, 14)
        Me.lblBelumTitle.Name = "lblBelumTitle"
        Me.lblBelumTitle.Size = New System.Drawing.Size(118, 15)
        Me.lblBelumTitle.TabIndex = 0
        Me.lblBelumTitle.Text = "Belum Tuntas EDOM"
        '
        'lblBelumVal
        '
        Me.lblBelumVal.AutoSize = True
        Me.lblBelumVal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBelumVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblBelumVal.Location = New System.Drawing.Point(15, 36)
        Me.lblBelumVal.Name = "lblBelumVal"
        Me.lblBelumVal.Size = New System.Drawing.Size(28, 32)
        Me.lblBelumVal.TabIndex = 1
        Me.lblBelumVal.Text = "-"
        '
        'lblBelumMeta
        '
        Me.lblBelumMeta.AutoSize = True
        Me.lblBelumMeta.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblBelumMeta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.lblBelumMeta.Location = New System.Drawing.Point(16, 70)
        Me.lblBelumMeta.Name = "lblBelumMeta"
        Me.lblBelumMeta.Size = New System.Drawing.Size(102, 13)
        Me.lblBelumMeta.TabIndex = 2
        Me.lblBelumMeta.Text = "Menunggu pengisian"
        '
        'cardAkses
        '
        Me.cardAkses.BackColor = System.Drawing.Color.White
        Me.cardAkses.Controls.Add(Me.lblAksesMeta)
        Me.cardAkses.Controls.Add(Me.lblAksesVal)
        Me.cardAkses.Controls.Add(Me.lblAksesTitle)
        Me.cardAkses.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cardAkses.Location = New System.Drawing.Point(702, 0)
        Me.cardAkses.Margin = New System.Windows.Forms.Padding(0)
        Me.cardAkses.Name = "cardAkses"
        Me.cardAkses.Size = New System.Drawing.Size(234, 96)
        Me.cardAkses.TabIndex = 3
        '
        'lblAksesTitle
        '
        Me.lblAksesTitle.AutoSize = True
        Me.lblAksesTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblAksesTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblAksesTitle.Location = New System.Drawing.Point(16, 14)
        Me.lblAksesTitle.Name = "lblAksesTitle"
        Me.lblAksesTitle.Size = New System.Drawing.Size(116, 15)
        Me.lblAksesTitle.TabIndex = 0
        Me.lblAksesTitle.Text = "Status Periode EDOM"
        '
        'lblAksesVal
        '
        Me.lblAksesVal.AutoSize = True
        Me.lblAksesVal.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblAksesVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.lblAksesVal.Location = New System.Drawing.Point(15, 38)
        Me.lblAksesVal.Name = "lblAksesVal"
        Me.lblAksesVal.Size = New System.Drawing.Size(26, 30)
        Me.lblAksesVal.TabIndex = 1
        Me.lblAksesVal.Text = "-"
        '
        'lblAksesMeta
        '
        Me.lblAksesMeta.AutoSize = True
        Me.lblAksesMeta.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblAksesMeta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(115, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblAksesMeta.Location = New System.Drawing.Point(16, 70)
        Me.lblAksesMeta.Name = "lblAksesMeta"
        Me.lblAksesMeta.Size = New System.Drawing.Size(126, 13)
        Me.lblAksesMeta.TabIndex = 2
        Me.lblAksesMeta.Text = "Pengisian kuesioner global"
        '
        'panelCharts
        '
        Me.panelCharts.ColumnCount = 4
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.panelCharts.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelCharts.Location = New System.Drawing.Point(20, 126)
        Me.panelCharts.Name = "panelCharts"
        Me.panelCharts.Padding = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.panelCharts.RowCount = 1
        Me.panelCharts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.panelCharts.Size = New System.Drawing.Size(936, 224)
        Me.panelCharts.TabIndex = 1
        '
        'panelTabelContainer
        '
        Me.panelTabelContainer.BackColor = System.Drawing.Color.White
        Me.panelTabelContainer.Controls.Add(Me.dgvBelumIsi)
        Me.panelTabelContainer.Controls.Add(Me.panelTabelHeader)
        Me.panelTabelContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelTabelContainer.Location = New System.Drawing.Point(20, 350)
        Me.panelTabelContainer.Name = "panelTabelContainer"
        Me.panelTabelContainer.Padding = New System.Windows.Forms.Padding(16, 14, 16, 14)
        Me.panelTabelContainer.Size = New System.Drawing.Size(936, 252)
        Me.panelTabelContainer.TabIndex = 2
        '
        'panelTabelHeader
        '
        Me.panelTabelHeader.Controls.Add(Me.txtCari)
        Me.panelTabelHeader.Controls.Add(Me.lblTabelSub)
        Me.panelTabelHeader.Controls.Add(Me.lblTabelTitle)
        Me.panelTabelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTabelHeader.Location = New System.Drawing.Point(16, 14)
        Me.panelTabelHeader.Name = "panelTabelHeader"
        Me.panelTabelHeader.Size = New System.Drawing.Size(904, 52)
        Me.panelTabelHeader.TabIndex = 0
        '
        'lblTabelTitle
        '
        Me.lblTabelTitle.AutoSize = True
        Me.lblTabelTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTabelTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTabelTitle.Location = New System.Drawing.Point(0, 4)
        Me.lblTabelTitle.Name = "lblTabelTitle"
        Me.lblTabelTitle.Size = New System.Drawing.Size(268, 20)
        Me.lblTabelTitle.TabIndex = 0
        Me.lblTabelTitle.Text = "Daftar Mahasiswa Belum Tuntas EDOM"
        '
        'lblTabelSub
        '
        Me.lblTabelSub.AutoSize = True
        Me.lblTabelSub.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblTabelSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblTabelSub.Location = New System.Drawing.Point(1, 26)
        Me.lblTabelSub.Name = "lblTabelSub"
        Me.lblTabelSub.Size = New System.Drawing.Size(220, 14)
        Me.lblTabelSub.TabIndex = 1
        Me.lblTabelSub.Text = "Memuat data partisipasi semester aktif..."
        '
        'txtCari
        '
        Me.txtCari.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCari.Location = New System.Drawing.Point(644, 12)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(260, 24)
        Me.txtCari.TabIndex = 2
        '
        'dgvBelumIsi
        '
        Me.dgvBelumIsi.AllowUserToAddRows = False
        Me.dgvBelumIsi.AllowUserToDeleteRows = False
        Me.dgvBelumIsi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBelumIsi.BackgroundColor = System.Drawing.Color.White
        Me.dgvBelumIsi.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvBelumIsi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBelumIsi.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNIM, Me.colNama, Me.colProdi, Me.colKelas, Me.colStatus})
        Me.dgvBelumIsi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvBelumIsi.Location = New System.Drawing.Point(16, 66)
        Me.dgvBelumIsi.Name = "dgvBelumIsi"
        Me.dgvBelumIsi.ReadOnly = True
        Me.dgvBelumIsi.RowHeadersVisible = False
        Me.dgvBelumIsi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBelumIsi.Size = New System.Drawing.Size(904, 172)
        Me.dgvBelumIsi.TabIndex = 1
        '
        'colNIM
        '
        Me.colNIM.FillWeight = 78.0!
        Me.colNIM.HeaderText = "NIM"
        Me.colNIM.Name = "colNIM"
        Me.colNIM.ReadOnly = True
        '
        'colNama
        '
        Me.colNama.FillWeight = 140.0!
        Me.colNama.HeaderText = "Nama Mahasiswa"
        Me.colNama.Name = "colNama"
        Me.colNama.ReadOnly = True
        '
        'colProdi
        '
        Me.colProdi.FillWeight = 115.0!
        Me.colProdi.HeaderText = "Prodi"
        Me.colProdi.Name = "colProdi"
        Me.colProdi.ReadOnly = True
        '
        'colKelas
        '
        Me.colKelas.FillWeight = 58.0!
        Me.colKelas.HeaderText = "Kelas"
        Me.colKelas.Name = "colKelas"
        Me.colKelas.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.FillWeight = 95.0!
        Me.colStatus.HeaderText = "Status Evaluasi"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'FormAdminDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(976, 620)
        Me.Controls.Add(Me.panelTabelContainer)
        Me.Controls.Add(Me.panelCharts)
        Me.Controls.Add(Me.panelTopCards)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminDashboard"
        Me.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.Text = "Dashboard Admin"
        Me.panelTopCards.ResumeLayout(False)
        Me.cardTotalMhs.ResumeLayout(False)
        Me.cardTotalMhs.PerformLayout()
        Me.cardSudah.ResumeLayout(False)
        Me.cardSudah.PerformLayout()
        Me.cardBelum.ResumeLayout(False)
        Me.cardBelum.PerformLayout()
        Me.cardAkses.ResumeLayout(False)
        Me.cardAkses.PerformLayout()
        Me.panelTabelContainer.ResumeLayout(False)
        CType(Me.dgvBelumIsi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelHeader.ResumeLayout(False)
        Me.panelTabelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTopCards As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cardTotalMhs As System.Windows.Forms.Panel
    Friend WithEvents lblTotalMhsTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalMhsVal As System.Windows.Forms.Label
    Friend WithEvents lblTotalMhsMeta As System.Windows.Forms.Label
    Friend WithEvents cardSudah As System.Windows.Forms.Panel
    Friend WithEvents lblSudahTitle As System.Windows.Forms.Label
    Friend WithEvents lblSudahVal As System.Windows.Forms.Label
    Friend WithEvents lblSudahMeta As System.Windows.Forms.Label
    Friend WithEvents cardBelum As System.Windows.Forms.Panel
    Friend WithEvents lblBelumTitle As System.Windows.Forms.Label
    Friend WithEvents lblBelumVal As System.Windows.Forms.Label
    Friend WithEvents lblBelumMeta As System.Windows.Forms.Label
    Friend WithEvents cardAkses As System.Windows.Forms.Panel
    Friend WithEvents lblAksesTitle As System.Windows.Forms.Label
    Friend WithEvents lblAksesVal As System.Windows.Forms.Label
    Friend WithEvents lblAksesMeta As System.Windows.Forms.Label
    Friend WithEvents panelCharts As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents panelTabelContainer As System.Windows.Forms.Panel
    Friend WithEvents panelTabelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTabelTitle As System.Windows.Forms.Label
    Friend WithEvents lblTabelSub As System.Windows.Forms.Label
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents dgvBelumIsi As System.Windows.Forms.DataGridView
    Friend WithEvents colNIM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNama As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colProdi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKelas As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
