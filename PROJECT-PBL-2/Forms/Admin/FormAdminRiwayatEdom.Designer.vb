<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAdminRiwayatEdom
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.panelFilterTree = New System.Windows.Forms.Panel()
        Me.treeKategori = New System.Windows.Forms.TreeView()
        Me.panelTreeHeader = New System.Windows.Forms.Panel()
        Me.cmbSemesterFilter = New System.Windows.Forms.ComboBox()
        Me.lblSemesterFilter = New System.Windows.Forms.Label()
        Me.lblTreeTitle = New System.Windows.Forms.Label()
        Me.panelDetailCard = New System.Windows.Forms.Panel()
        Me.dgvRiwayat = New System.Windows.Forms.DataGridView()
        Me.colNIM = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNamaMhs = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colProdi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelDetailHeader = New System.Windows.Forms.Panel()
        Me.txtCariRiwayat = New System.Windows.Forms.TextBox()
        Me.lblCariRiwayat = New System.Windows.Forms.Label()
        Me.lblStatusTerpilih = New System.Windows.Forms.Label()
        Me.lblDetailTitle = New System.Windows.Forms.Label()
        Me.panelFilterTree.SuspendLayout()
        Me.panelTreeHeader.SuspendLayout()
        Me.panelDetailCard.SuspendLayout()
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelDetailHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelFilterTree
        '
        Me.panelFilterTree.BackColor = System.Drawing.Color.White
        Me.panelFilterTree.Controls.Add(Me.treeKategori)
        Me.panelFilterTree.Controls.Add(Me.panelTreeHeader)
        Me.panelFilterTree.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelFilterTree.Location = New System.Drawing.Point(15, 15)
        Me.panelFilterTree.Name = "panelFilterTree"
        Me.panelFilterTree.Padding = New System.Windows.Forms.Padding(12)
        Me.panelFilterTree.Size = New System.Drawing.Size(320, 570)
        Me.panelFilterTree.TabIndex = 0
        '
        'treeKategori
        '
        Me.treeKategori.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.treeKategori.Dock = System.Windows.Forms.DockStyle.Fill
        Me.treeKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.treeKategori.FullRowSelect = True
        Me.treeKategori.HideSelection = False
        Me.treeKategori.ItemHeight = 24
        Me.treeKategori.Location = New System.Drawing.Point(12, 95)
        Me.treeKategori.Name = "treeKategori"
        Me.treeKategori.ShowLines = True
        Me.treeKategori.ShowPlusMinus = True
        Me.treeKategori.ShowRootLines = True
        Me.treeKategori.Size = New System.Drawing.Size(296, 463)
        Me.treeKategori.TabIndex = 1
        '
        'panelTreeHeader
        '
        Me.panelTreeHeader.Controls.Add(Me.cmbSemesterFilter)
        Me.panelTreeHeader.Controls.Add(Me.lblSemesterFilter)
        Me.panelTreeHeader.Controls.Add(Me.lblTreeTitle)
        Me.panelTreeHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTreeHeader.Location = New System.Drawing.Point(12, 12)
        Me.panelTreeHeader.Name = "panelTreeHeader"
        Me.panelTreeHeader.Size = New System.Drawing.Size(296, 83)
        Me.panelTreeHeader.TabIndex = 0
        '
        'cmbSemesterFilter
        '
        Me.cmbSemesterFilter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbSemesterFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSemesterFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbSemesterFilter.FormattingEnabled = True
        Me.cmbSemesterFilter.Items.AddRange(New Object() { _
            "2026/2027 - Ganjil (Sem 1, 3, 5, 7)", _
            "2026/2027 - Genap (Sem 2, 4, 6, 8)", _
            "2025/2026 - Ganjil (Sem 1, 3, 5, 7)", _
            "2025/2026 - Genap (Sem 2, 4, 6, 8)"})
        Me.cmbSemesterFilter.Location = New System.Drawing.Point(6, 52)
        Me.cmbSemesterFilter.Name = "cmbSemesterFilter"
        Me.cmbSemesterFilter.Size = New System.Drawing.Size(284, 23)
        Me.cmbSemesterFilter.TabIndex = 2
        '
        'lblSemesterFilter
        '
        Me.lblSemesterFilter.AutoSize = True
        Me.lblSemesterFilter.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblSemesterFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSemesterFilter.Location = New System.Drawing.Point(3, 33)
        Me.lblSemesterFilter.Name = "lblSemesterFilter"
        Me.lblSemesterFilter.Size = New System.Drawing.Size(86, 15)
        Me.lblSemesterFilter.TabIndex = 1
        Me.lblSemesterFilter.Text = "Pilih Semester:"
        '
        'lblTreeTitle
        '
        Me.lblTreeTitle.AutoSize = True
        Me.lblTreeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTreeTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTreeTitle.Location = New System.Drawing.Point(3, 7)
        Me.lblTreeTitle.Name = "lblTreeTitle"
        Me.lblTreeTitle.Size = New System.Drawing.Size(188, 20)
        Me.lblTreeTitle.TabIndex = 0
        Me.lblTreeTitle.Text = "📁 Filter Semester && Kelas"
        '
        'panelDetailCard
        '
        Me.panelDetailCard.BackColor = System.Drawing.Color.White
        Me.panelDetailCard.Controls.Add(Me.dgvRiwayat)
        Me.panelDetailCard.Controls.Add(Me.panelDetailHeader)
        Me.panelDetailCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelDetailCard.Location = New System.Drawing.Point(350, 15)
        Me.panelDetailCard.Name = "panelDetailCard"
        Me.panelDetailCard.Padding = New System.Windows.Forms.Padding(15)
        Me.panelDetailCard.Size = New System.Drawing.Size(605, 570)
        Me.panelDetailCard.TabIndex = 1
        '
        'dgvRiwayat
        '
        Me.dgvRiwayat.AllowUserToAddRows = False
        Me.dgvRiwayat.AllowUserToDeleteRows = False
        Me.dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayat.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayat.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRiwayat.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNIM, Me.colNamaMhs, Me.colProdi, Me.colKelas, Me.colStatus})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayat.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvRiwayat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRiwayat.Location = New System.Drawing.Point(15, 68)
        Me.dgvRiwayat.Name = "dgvRiwayat"
        Me.dgvRiwayat.ReadOnly = True
        Me.dgvRiwayat.RowHeadersVisible = False
        Me.dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayat.Size = New System.Drawing.Size(575, 487)
        Me.dgvRiwayat.TabIndex = 1
        '
        'colNIM
        '
        Me.colNIM.FillWeight = 85.0!
        Me.colNIM.HeaderText = "NIM"
        Me.colNIM.Name = "colNIM"
        Me.colNIM.ReadOnly = True
        '
        'colNamaMhs
        '
        Me.colNamaMhs.FillWeight = 140.0!
        Me.colNamaMhs.HeaderText = "Nama Mahasiswa"
        Me.colNamaMhs.Name = "colNamaMhs"
        Me.colNamaMhs.ReadOnly = True
        '
        'colProdi
        '
        Me.colProdi.FillWeight = 120.0!
        Me.colProdi.HeaderText = "Program Studi"
        Me.colProdi.Name = "colProdi"
        Me.colProdi.ReadOnly = True
        '
        'colKelas
        '
        Me.colKelas.FillWeight = 65.0!
        Me.colKelas.HeaderText = "Kelas"
        Me.colKelas.Name = "colKelas"
        Me.colKelas.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.FillWeight = 90.0!
        Me.colStatus.HeaderText = "Status EDOM"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'panelDetailHeader
        '
        Me.panelDetailHeader.Controls.Add(Me.txtCariRiwayat)
        Me.panelDetailHeader.Controls.Add(Me.lblCariRiwayat)
        Me.panelDetailHeader.Controls.Add(Me.lblStatusTerpilih)
        Me.panelDetailHeader.Controls.Add(Me.lblDetailTitle)
        Me.panelDetailHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelDetailHeader.Location = New System.Drawing.Point(15, 15)
        Me.panelDetailHeader.Name = "panelDetailHeader"
        Me.panelDetailHeader.Size = New System.Drawing.Size(575, 53)
        Me.panelDetailHeader.TabIndex = 0
        '
        'txtCariRiwayat
        '
        Me.txtCariRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariRiwayat.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariRiwayat.Location = New System.Drawing.Point(405, 17)
        Me.txtCariRiwayat.Name = "txtCariRiwayat"
        Me.txtCariRiwayat.Size = New System.Drawing.Size(165, 23)
        Me.txtCariRiwayat.TabIndex = 3
        '
        'lblCariRiwayat
        '
        Me.lblCariRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCariRiwayat.AutoSize = True
        Me.lblCariRiwayat.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCariRiwayat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblCariRiwayat.Location = New System.Drawing.Point(313, 21)
        Me.lblCariRiwayat.Name = "lblCariRiwayat"
        Me.lblCariRiwayat.Size = New System.Drawing.Size(89, 15)
        Me.lblCariRiwayat.TabIndex = 2
        Me.lblCariRiwayat.Text = "Cari Mahasiswa:"
        '
        'lblStatusTerpilih
        '
        Me.lblStatusTerpilih.AutoSize = True
        Me.lblStatusTerpilih.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblStatusTerpilih.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblStatusTerpilih.Location = New System.Drawing.Point(4, 32)
        Me.lblStatusTerpilih.Name = "lblStatusTerpilih"
        Me.lblStatusTerpilih.Size = New System.Drawing.Size(188, 15)
        Me.lblStatusTerpilih.TabIndex = 1
        Me.lblStatusTerpilih.Text = "Filter Aktif: TI-3C (Teknik Informatika D4)"
        '
        'lblDetailTitle
        '
        Me.lblDetailTitle.AutoSize = True
        Me.lblDetailTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblDetailTitle.Location = New System.Drawing.Point(3, 8)
        Me.lblDetailTitle.Name = "lblDetailTitle"
        Me.lblDetailTitle.Size = New System.Drawing.Size(235, 21)
        Me.lblDetailTitle.TabIndex = 0
        Me.lblDetailTitle.Text = "📑 Riwayat Hasil Kuisioner EDOM"
        '
        'FormAdminRiwayatEdom
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(970, 600)
        Me.Controls.Add(Me.panelDetailCard)
        Me.Controls.Add(Me.panelFilterTree)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminRiwayatEdom"
        Me.Padding = New System.Windows.Forms.Padding(15)
        Me.Text = "Riwayat & Review EDOM"
        Me.panelFilterTree.ResumeLayout(False)
        Me.panelTreeHeader.ResumeLayout(False)
        Me.panelTreeHeader.PerformLayout()
        Me.panelDetailCard.ResumeLayout(False)
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelDetailHeader.ResumeLayout(False)
        Me.panelDetailHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelFilterTree As System.Windows.Forms.Panel
    Friend WithEvents panelTreeHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTreeTitle As System.Windows.Forms.Label
    Friend WithEvents lblSemesterFilter As System.Windows.Forms.Label
    Friend WithEvents cmbSemesterFilter As System.Windows.Forms.ComboBox
    Friend WithEvents treeKategori As System.Windows.Forms.TreeView
    Friend WithEvents panelDetailCard As System.Windows.Forms.Panel
    Friend WithEvents panelDetailHeader As System.Windows.Forms.Panel
    Friend WithEvents lblDetailTitle As System.Windows.Forms.Label
    Friend WithEvents lblStatusTerpilih As System.Windows.Forms.Label
    Friend WithEvents lblCariRiwayat As System.Windows.Forms.Label
    Friend WithEvents txtCariRiwayat As System.Windows.Forms.TextBox
    Friend WithEvents dgvRiwayat As System.Windows.Forms.DataGridView
    Friend WithEvents colNIM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNamaMhs As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colProdi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKelas As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
