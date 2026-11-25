Namespace Forms.Mahasiswa
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FormMahasiswaDashboard
        Inherits System.Windows.Forms.Form

        ' Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()>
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

        Friend WithEvents pnlTopHeader As System.Windows.Forms.Panel
        Friend WithEvents lblTitleHeader As System.Windows.Forms.Label
        Friend WithEvents lblSubHeader As System.Windows.Forms.Label
        Friend WithEvents lblInfoHariIni As System.Windows.Forms.Label
        Friend WithEvents pnlAlertWarning As System.Windows.Forms.Panel
        Friend WithEvents lblAlertText As System.Windows.Forms.Label
        Friend WithEvents pnlFilterCard As System.Windows.Forms.Panel
        Friend WithEvents lblLabelTahunAkademik As System.Windows.Forms.Label
        Friend WithEvents cboTahunAkademik As System.Windows.Forms.ComboBox
        Friend WithEvents pnlTableCard As System.Windows.Forms.Panel
        Friend WithEvents pnlPeriodeInfo As System.Windows.Forms.Panel
        Friend WithEvents lblTanggalPengisian As System.Windows.Forms.Label
        Friend WithEvents dgvEdom As System.Windows.Forms.DataGridView
        Friend WithEvents colNo As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colMataKuliah As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDosen As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colAksi As System.Windows.Forms.DataGridViewButtonColumn
        Friend WithEvents btnLogout As System.Windows.Forms.Button

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Dim dataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim dataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim dataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Me.btnLogout = New System.Windows.Forms.Button()
            Me.pnlTopHeader = New System.Windows.Forms.Panel()
            Me.lblInfoHariIni = New System.Windows.Forms.Label()
            Me.lblSubHeader = New System.Windows.Forms.Label()
            Me.lblTitleHeader = New System.Windows.Forms.Label()
            Me.pnlAlertWarning = New System.Windows.Forms.Panel()
            Me.lblAlertText = New System.Windows.Forms.Label()
            Me.pnlFilterCard = New System.Windows.Forms.Panel()
            Me.cboTahunAkademik = New System.Windows.Forms.ComboBox()
            Me.lblLabelTahunAkademik = New System.Windows.Forms.Label()
            Me.pnlTableCard = New System.Windows.Forms.Panel()
            Me.dgvEdom = New System.Windows.Forms.DataGridView()
            Me.colNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colMataKuliah = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDosen = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colAksi = New System.Windows.Forms.DataGridViewButtonColumn()
            Me.btnLogout = New System.Windows.Forms.Button()
            Me.pnlPeriodeInfo = New System.Windows.Forms.Panel()
            Me.lblTanggalPengisian = New System.Windows.Forms.Label()
            Me.pnlTopHeader.SuspendLayout()
            Me.pnlAlertWarning.SuspendLayout()
            Me.pnlFilterCard.SuspendLayout()
            Me.pnlTableCard.SuspendLayout()
            CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlPeriodeInfo.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlTopHeader
            '
            Me.pnlTopHeader.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlTopHeader.BackColor = System.Drawing.Color.White
            Me.pnlTopHeader.Controls.Add(Me.btnLogout)
            Me.pnlTopHeader.Controls.Add(Me.btnLogout)
            Me.pnlTopHeader.Controls.Add(Me.lblInfoHariIni)
            Me.pnlTopHeader.Controls.Add(Me.lblSubHeader)
            Me.pnlTopHeader.Controls.Add(Me.lblTitleHeader)
            Me.pnlTopHeader.Location = New System.Drawing.Point(24, 20)
            Me.pnlTopHeader.Name = "pnlTopHeader"
            Me.pnlTopHeader.Padding = New System.Windows.Forms.Padding(18, 14, 18, 14)
            Me.pnlTopHeader.Size = New System.Drawing.Size(1072, 70)
            Me.pnlTopHeader.TabIndex = 0
            '
            'lblInfoHariIni
            '
            Me.lblInfoHariIni.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblInfoHariIni.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblInfoHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
            Me.lblInfoHariIni.Location = New System.Drawing.Point(490, 24)
            Me.lblInfoHariIni.Name = "lblInfoHariIni"
            Me.lblInfoHariIni.Size = New System.Drawing.Size(445, 23)
            Me.lblInfoHariIni.TabIndex = 2
            Me.lblInfoHariIni.Text = "Hari ini : Kamis, 05 November 2026 | 2026/2027 Ganjil"
            Me.lblInfoHariIni.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'btnLogout
            '
            Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(62, Byte), Integer))
            Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnLogout.FlatAppearance.BorderSize = 0
            Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnLogout.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnLogout.ForeColor = System.Drawing.Color.White
            Me.btnLogout.Location = New System.Drawing.Point(945, 17)
            Me.btnLogout.Name = "btnLogout"
            Me.btnLogout.Size = New System.Drawing.Size(105, 36)
            Me.btnLogout.TabIndex = 3
            Me.btnLogout.Text = "🚪 Logout"
            Me.btnLogout.UseVisualStyleBackColor = False
            '
            'lblSubHeader
            '
            Me.lblSubHeader.AutoSize = True
            Me.lblSubHeader.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblSubHeader.Location = New System.Drawing.Point(18, 42)
            Me.lblSubHeader.Name = "lblSubHeader"
            Me.lblSubHeader.Size = New System.Drawing.Size(273, 13)
            Me.lblSubHeader.TabIndex = 1
            Me.lblSubHeader.Text = "Politeknik Negeri Jakarta • Jurusan Teknik Informatika"
            '
            'lblTitleHeader
            '
            Me.lblTitleHeader.AutoSize = True
            Me.lblTitleHeader.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTitleHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.lblTitleHeader.Location = New System.Drawing.Point(17, 16)
            Me.lblTitleHeader.Name = "lblTitleHeader"
            Me.lblTitleHeader.Size = New System.Drawing.Size(395, 21)
            Me.lblTitleHeader.TabIndex = 0
            Me.lblTitleHeader.Text = "Isian Kuisioner Evaluasi Dosen Mengajar (EDOM)"
            '
            'pnlAlertWarning
            '
            Me.pnlAlertWarning.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlAlertWarning.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(237, Byte), Integer))
            Me.pnlAlertWarning.Controls.Add(Me.lblAlertText)
            Me.pnlAlertWarning.Location = New System.Drawing.Point(24, 102)
            Me.pnlAlertWarning.Name = "pnlAlertWarning"
            Me.pnlAlertWarning.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.pnlAlertWarning.Size = New System.Drawing.Size(1072, 46)
            Me.pnlAlertWarning.TabIndex = 1
            Me.pnlAlertWarning.Visible = False
            '
            'lblAlertText
            '
            Me.lblAlertText.AutoSize = True
            Me.lblAlertText.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAlertText.ForeColor = System.Drawing.Color.FromArgb(CType(CType(194, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(12, Byte), Integer))
            Me.lblAlertText.Location = New System.Drawing.Point(16, 14)
            Me.lblAlertText.Name = "lblAlertText"
            Me.lblAlertText.Size = New System.Drawing.Size(534, 17)
            Me.lblAlertText.TabIndex = 0
            Me.lblAlertText.Text = "⚠  Untuk melihat atau mengisi kuisioner, silahkan pilih tahun akademik terlebih d" &
        "ahulu."
            '
            'pnlFilterCard
            '
            Me.pnlFilterCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlFilterCard.BackColor = System.Drawing.Color.White
            Me.pnlFilterCard.Controls.Add(Me.cboTahunAkademik)
            Me.pnlFilterCard.Controls.Add(Me.lblLabelTahunAkademik)
            Me.pnlFilterCard.Location = New System.Drawing.Point(24, 160)
            Me.pnlFilterCard.Name = "pnlFilterCard"
            Me.pnlFilterCard.Padding = New System.Windows.Forms.Padding(20)
            Me.pnlFilterCard.Size = New System.Drawing.Size(1072, 86)
            Me.pnlFilterCard.TabIndex = 2
            '
            'cboTahunAkademik
            '
            Me.cboTahunAkademik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTahunAkademik.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cboTahunAkademik.FormattingEnabled = True
            Me.cboTahunAkademik.Location = New System.Drawing.Point(23, 40)
            Me.cboTahunAkademik.Name = "cboTahunAkademik"
            Me.cboTahunAkademik.Size = New System.Drawing.Size(420, 25)
            Me.cboTahunAkademik.TabIndex = 1
            '
            'lblLabelTahunAkademik
            '
            Me.lblLabelTahunAkademik.AutoSize = True
            Me.lblLabelTahunAkademik.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblLabelTahunAkademik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblLabelTahunAkademik.Location = New System.Drawing.Point(20, 18)
            Me.lblLabelTahunAkademik.Name = "lblLabelTahunAkademik"
            Me.lblLabelTahunAkademik.Size = New System.Drawing.Size(109, 13)
            Me.lblLabelTahunAkademik.TabIndex = 0
            Me.lblLabelTahunAkademik.Text = "TAHUN AKADEMIK"
            '
            'pnlTableCard
            '
            Me.pnlTableCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlTableCard.BackColor = System.Drawing.Color.White
            Me.pnlTableCard.Controls.Add(Me.dgvEdom)
            Me.pnlTableCard.Controls.Add(Me.pnlPeriodeInfo)
            Me.pnlTableCard.Location = New System.Drawing.Point(24, 260)
            Me.pnlTableCard.Name = "pnlTableCard"
            Me.pnlTableCard.Size = New System.Drawing.Size(1072, 380)
            Me.pnlTableCard.TabIndex = 3
            '
            'dgvEdom
            '
            Me.dgvEdom.AllowUserToAddRows = False
            Me.dgvEdom.AllowUserToDeleteRows = False
            Me.dgvEdom.AllowUserToResizeRows = False
            Me.dgvEdom.BackgroundColor = System.Drawing.Color.White
            Me.dgvEdom.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvEdom.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
            Me.dgvEdom.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
            dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            dataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.dgvEdom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
            Me.dgvEdom.ColumnHeadersHeight = 44
            Me.dgvEdom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            Me.dgvEdom.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNo, Me.colMataKuliah, Me.colDosen, Me.colStatus, Me.colAksi})
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White
            dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            dataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.dgvEdom.DefaultCellStyle = dataGridViewCellStyle2
            Me.dgvEdom.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvEdom.EnableHeadersVisualStyles = False
            Me.dgvEdom.GridColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(242, Byte), Integer))
            Me.dgvEdom.Location = New System.Drawing.Point(0, 44)
            Me.dgvEdom.MultiSelect = False
            Me.dgvEdom.Name = "dgvEdom"
            Me.dgvEdom.ReadOnly = True
            Me.dgvEdom.RowHeadersVisible = False
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            Me.dgvEdom.RowsDefaultCellStyle = dataGridViewCellStyle3
            Me.dgvEdom.RowTemplate.Height = 44
            Me.dgvEdom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvEdom.Size = New System.Drawing.Size(1072, 336)
            Me.dgvEdom.TabIndex = 1
            '
            'colNo
            '
            Me.colNo.HeaderText = "NO"
            Me.colNo.Name = "colNo"
            Me.colNo.ReadOnly = True
            Me.colNo.Width = 60
            '
            'colMataKuliah
            '
            Me.colMataKuliah.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colMataKuliah.FillWeight = 42.0!
            Me.colMataKuliah.HeaderText = "MATAKULIAH"
            Me.colMataKuliah.Name = "colMataKuliah"
            Me.colMataKuliah.ReadOnly = True
            '
            'colDosen
            '
            Me.colDosen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colDosen.FillWeight = 38.0!
            Me.colDosen.HeaderText = "DOSEN PENGAMPU"
            Me.colDosen.Name = "colDosen"
            Me.colDosen.ReadOnly = True
            '
            'colStatus
            '
            Me.colStatus.HeaderText = "STATUS"
            Me.colStatus.Name = "colStatus"
            Me.colStatus.ReadOnly = True
            Me.colStatus.Width = 140
            '
            'colAksi
            '
            Me.colAksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colAksi.HeaderText = "AKSI"
            Me.colAksi.Name = "colAksi"
            Me.colAksi.ReadOnly = True
            Me.colAksi.Text = "Isi Kuisioner"
            Me.colAksi.UseColumnTextForButtonValue = True
            Me.colAksi.Width = 150
            '
            'pnlPeriodeInfo
            '
            Me.pnlPeriodeInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlPeriodeInfo.Controls.Add(Me.lblTanggalPengisian)
            Me.pnlPeriodeInfo.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlPeriodeInfo.Location = New System.Drawing.Point(0, 0)
            Me.pnlPeriodeInfo.Name = "pnlPeriodeInfo"
            Me.pnlPeriodeInfo.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
            Me.pnlPeriodeInfo.Size = New System.Drawing.Size(1072, 44)
            Me.pnlPeriodeInfo.TabIndex = 0
            '
            'lblTanggalPengisian
            '
            Me.lblTanggalPengisian.AutoSize = True
            Me.lblTanggalPengisian.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTanggalPengisian.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
            Me.lblTanggalPengisian.Location = New System.Drawing.Point(14, 14)
            Me.lblTanggalPengisian.Name = "lblTanggalPengisian"
            Me.lblTanggalPengisian.Size = New System.Drawing.Size(378, 15)
            Me.lblTanggalPengisian.TabIndex = 0
            Me.lblTanggalPengisian.Text = "Tanggal Pengisian : Senin, 30 November 2026 s/d Rabu, 23 Desember 2026"
            '
            'FormMahasiswaDashboard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(1120, 660)
            Me.Controls.Add(Me.pnlTableCard)
            Me.Controls.Add(Me.pnlFilterCard)
            Me.Controls.Add(Me.pnlAlertWarning)
            Me.Controls.Add(Me.pnlTopHeader)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.MinimumSize = New System.Drawing.Size(950, 550)
            Me.Name = "FormMahasiswaDashboard"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Dashboard Mahasiswa - Evaluasi Dosen Mengajar (EDOM)"
            Me.pnlTopHeader.ResumeLayout(False)
            Me.pnlTopHeader.PerformLayout()
            Me.pnlAlertWarning.ResumeLayout(False)
            Me.pnlAlertWarning.PerformLayout()
            Me.pnlFilterCard.ResumeLayout(False)
            Me.pnlFilterCard.PerformLayout()
            Me.pnlTableCard.ResumeLayout(False)
            CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlPeriodeInfo.ResumeLayout(False)
            Me.pnlPeriodeInfo.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
    End Class
End Namespace



