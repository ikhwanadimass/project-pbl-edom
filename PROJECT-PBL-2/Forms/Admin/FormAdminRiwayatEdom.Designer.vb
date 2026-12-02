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
        Me.panelFilterTree = New System.Windows.Forms.Panel()
        Me.treeKategori = New System.Windows.Forms.TreeView()
        Me.panelTreeHeader = New System.Windows.Forms.Panel()
        Me.cmbSemesterFilter = New System.Windows.Forms.ComboBox()
        Me.lblSemesterFilter = New System.Windows.Forms.Label()
        Me.lblTreeTitle = New System.Windows.Forms.Label()
        Me.panelSpacer = New System.Windows.Forms.Panel()
        Me.panelDetailCard = New System.Windows.Forms.Panel()
        Me.dgvRiwayat = New System.Windows.Forms.DataGridView()
        Me.colNIM = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNamaMhs = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colProdi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelDetailHeader = New System.Windows.Forms.Panel()
        Me.txtCariRiwayat = New System.Windows.Forms.TextBox()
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
        Me.panelFilterTree.Location = New System.Drawing.Point(20, 18)
        Me.panelFilterTree.Name = "panelFilterTree"
        Me.panelFilterTree.Padding = New System.Windows.Forms.Padding(16, 16, 16, 14)
        Me.panelFilterTree.Size = New System.Drawing.Size(316, 584)
        Me.panelFilterTree.TabIndex = 0
        '
        'panelTreeHeader
        '
        Me.panelTreeHeader.Controls.Add(Me.cmbSemesterFilter)
        Me.panelTreeHeader.Controls.Add(Me.lblSemesterFilter)
        Me.panelTreeHeader.Controls.Add(Me.lblTreeTitle)
        Me.panelTreeHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTreeHeader.Location = New System.Drawing.Point(16, 16)
        Me.panelTreeHeader.Name = "panelTreeHeader"
        Me.panelTreeHeader.Size = New System.Drawing.Size(284, 92)
        Me.panelTreeHeader.TabIndex = 0
        '
        'lblTreeTitle
        '
        Me.lblTreeTitle.AutoSize = True
        Me.lblTreeTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTreeTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTreeTitle.Location = New System.Drawing.Point(0, 2)
        Me.lblTreeTitle.Name = "lblTreeTitle"
        Me.lblTreeTitle.Size = New System.Drawing.Size(172, 20)
        Me.lblTreeTitle.TabIndex = 0
        Me.lblTreeTitle.Text = "Filter Periode & Kelas"
        '
        'lblSemesterFilter
        '
        Me.lblSemesterFilter.AutoSize = True
        Me.lblSemesterFilter.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblSemesterFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSemesterFilter.Location = New System.Drawing.Point(1, 34)
        Me.lblSemesterFilter.Name = "lblSemesterFilter"
        Me.lblSemesterFilter.Size = New System.Drawing.Size(84, 15)
        Me.lblSemesterFilter.TabIndex = 1
        Me.lblSemesterFilter.Text = "Periode EDOM"
        '
        'cmbSemesterFilter
        '
        Me.cmbSemesterFilter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbSemesterFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSemesterFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbSemesterFilter.FormattingEnabled = True
        Me.cmbSemesterFilter.Location = New System.Drawing.Point(0, 54)
        Me.cmbSemesterFilter.Name = "cmbSemesterFilter"
        Me.cmbSemesterFilter.Size = New System.Drawing.Size(284, 23)
        Me.cmbSemesterFilter.TabIndex = 2
        '
        'treeKategori
        '
        Me.treeKategori.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.treeKategori.Dock = System.Windows.Forms.DockStyle.Fill
        Me.treeKategori.Font = New System.Drawing.Font("Segoe UI", 9.25!)
        Me.treeKategori.FullRowSelect = False
        Me.treeKategori.HideSelection = False
        Me.treeKategori.ItemHeight = 28
        Me.treeKategori.Location = New System.Drawing.Point(16, 108)
        Me.treeKategori.Name = "treeKategori"
        Me.treeKategori.ShowLines = False
        Me.treeKategori.ShowPlusMinus = True
        Me.treeKategori.ShowRootLines = True
        Me.treeKategori.Size = New System.Drawing.Size(284, 462)
        Me.treeKategori.TabIndex = 1
        '
        'panelSpacer
        '
        Me.panelSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panelSpacer.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelSpacer.Location = New System.Drawing.Point(336, 18)
        Me.panelSpacer.Name = "panelSpacer"
        Me.panelSpacer.Size = New System.Drawing.Size(16, 584)
        Me.panelSpacer.TabIndex = 1
        '
        'panelDetailCard
        '
        Me.panelDetailCard.BackColor = System.Drawing.Color.White
        Me.panelDetailCard.Controls.Add(Me.dgvRiwayat)
        Me.panelDetailCard.Controls.Add(Me.panelDetailHeader)
        Me.panelDetailCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelDetailCard.Location = New System.Drawing.Point(352, 18)
        Me.panelDetailCard.Name = "panelDetailCard"
        Me.panelDetailCard.Padding = New System.Windows.Forms.Padding(18, 16, 18, 16)
        Me.panelDetailCard.Size = New System.Drawing.Size(604, 584)
        Me.panelDetailCard.TabIndex = 2
        '
        'panelDetailHeader
        '
        Me.panelDetailHeader.Controls.Add(Me.txtCariRiwayat)
        Me.panelDetailHeader.Controls.Add(Me.lblStatusTerpilih)
        Me.panelDetailHeader.Controls.Add(Me.lblDetailTitle)
        Me.panelDetailHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelDetailHeader.Location = New System.Drawing.Point(18, 16)
        Me.panelDetailHeader.Name = "panelDetailHeader"
        Me.panelDetailHeader.Size = New System.Drawing.Size(568, 56)
        Me.panelDetailHeader.TabIndex = 0
        '
        'lblDetailTitle
        '
        Me.lblDetailTitle.AutoSize = True
        Me.lblDetailTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblDetailTitle.Location = New System.Drawing.Point(0, 2)
        Me.lblDetailTitle.Name = "lblDetailTitle"
        Me.lblDetailTitle.Size = New System.Drawing.Size(202, 20)
        Me.lblDetailTitle.TabIndex = 0
        Me.lblDetailTitle.Text = "Riwayat Evaluasi Mahasiswa"
        '
        'lblStatusTerpilih
        '
        Me.lblStatusTerpilih.AutoSize = True
        Me.lblStatusTerpilih.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblStatusTerpilih.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblStatusTerpilih.Location = New System.Drawing.Point(1, 26)
        Me.lblStatusTerpilih.Name = "lblStatusTerpilih"
        Me.lblStatusTerpilih.Size = New System.Drawing.Size(210, 14)
        Me.lblStatusTerpilih.TabIndex = 1
        Me.lblStatusTerpilih.Text = "Filter Aktif: Semua Kelas"
        '
        'txtCariRiwayat
        '
        Me.txtCariRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariRiwayat.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariRiwayat.Location = New System.Drawing.Point(348, 12)
        Me.txtCariRiwayat.Name = "txtCariRiwayat"
        Me.txtCariRiwayat.Size = New System.Drawing.Size(220, 24)
        Me.txtCariRiwayat.TabIndex = 2
        '
        'dgvRiwayat
        '
        Me.dgvRiwayat.AllowUserToAddRows = False
        Me.dgvRiwayat.AllowUserToDeleteRows = False
        Me.dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayat.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayat.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayat.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNIM, Me.colNamaMhs, Me.colProdi, Me.colKelas, Me.colStatus})
        Me.dgvRiwayat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRiwayat.Location = New System.Drawing.Point(18, 72)
        Me.dgvRiwayat.Name = "dgvRiwayat"
        Me.dgvRiwayat.ReadOnly = True
        Me.dgvRiwayat.RowHeadersVisible = False
        Me.dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayat.Size = New System.Drawing.Size(568, 496)
        Me.dgvRiwayat.TabIndex = 1
        '
        'colNIM
        '
        Me.colNIM.FillWeight = 82.0!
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
        Me.colProdi.FillWeight = 115.0!
        Me.colProdi.HeaderText = "Prodi"
        Me.colProdi.Name = "colProdi"
        Me.colProdi.ReadOnly = True
        '
        'colKelas
        '
        Me.colKelas.FillWeight = 62.0!
        Me.colKelas.HeaderText = "Kelas"
        Me.colKelas.Name = "colKelas"
        Me.colKelas.ReadOnly = True
        '
        'colStatus
        '
        Me.colStatus.FillWeight = 96.0!
        Me.colStatus.HeaderText = "Status Evaluasi"
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        '
        'FormAdminRiwayatEdom
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(976, 620)
        Me.Controls.Add(Me.panelDetailCard)
        Me.Controls.Add(Me.panelSpacer)
        Me.Controls.Add(Me.panelFilterTree)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminRiwayatEdom"
        Me.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.Text = "Riwayat Evaluasi EDOM"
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
    Friend WithEvents panelSpacer As System.Windows.Forms.Panel
    Friend WithEvents panelDetailCard As System.Windows.Forms.Panel
    Friend WithEvents panelDetailHeader As System.Windows.Forms.Panel
    Friend WithEvents lblDetailTitle As System.Windows.Forms.Label
    Friend WithEvents lblStatusTerpilih As System.Windows.Forms.Label
    Friend WithEvents txtCariRiwayat As System.Windows.Forms.TextBox
    Friend WithEvents dgvRiwayat As System.Windows.Forms.DataGridView
    Friend WithEvents colNIM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNamaMhs As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colProdi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKelas As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
