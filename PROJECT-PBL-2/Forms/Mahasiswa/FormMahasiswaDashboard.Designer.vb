Namespace Forms.Mahasiswa
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FormMahasiswaDashboard
        Inherits System.Windows.Forms.Form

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
        Friend WithEvents pnlStudentChip As System.Windows.Forms.Panel
        Friend WithEvents lblInfoHariIni As System.Windows.Forms.Label
        Friend WithEvents btnLogout As System.Windows.Forms.Button
        Friend WithEvents pnlBody As System.Windows.Forms.Panel
        Friend WithEvents pnlAlertWarning As System.Windows.Forms.Panel
        Friend WithEvents lblAlertText As System.Windows.Forms.Label
        Friend WithEvents pnlAlertSpacer As System.Windows.Forms.Panel
        Friend WithEvents pnlFilterCard As System.Windows.Forms.Panel
        Friend WithEvents lblLabelTahunAkademik As System.Windows.Forms.Label
        Friend WithEvents cboTahunAkademik As System.Windows.Forms.ComboBox
        Friend WithEvents lblTanggalPengisian As System.Windows.Forms.Label
        Friend WithEvents pnlProgresBadge As System.Windows.Forms.Panel
        Friend WithEvents lblProgresSummary As System.Windows.Forms.Label
        Friend WithEvents pnlFilterSpacer As System.Windows.Forms.Panel
        Friend WithEvents pnlTableCard As System.Windows.Forms.Panel
        Friend WithEvents pnlPeriodeInfo As System.Windows.Forms.Panel
        Friend WithEvents lblTableTitle As System.Windows.Forms.Label
        Friend WithEvents lblTableSub As System.Windows.Forms.Label
        Friend WithEvents dgvEdom As System.Windows.Forms.DataGridView
        Friend WithEvents colNo As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colMataKuliah As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colDosen As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colStatus As System.Windows.Forms.DataGridViewTextBoxColumn
        Friend WithEvents colAksi As System.Windows.Forms.DataGridViewButtonColumn

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlTopHeader = New System.Windows.Forms.Panel()
            Me.btnLogout = New System.Windows.Forms.Button()
            Me.pnlStudentChip = New System.Windows.Forms.Panel()
            Me.lblInfoHariIni = New System.Windows.Forms.Label()
            Me.lblSubHeader = New System.Windows.Forms.Label()
            Me.lblTitleHeader = New System.Windows.Forms.Label()
            Me.pnlBody = New System.Windows.Forms.Panel()
            Me.pnlTableCard = New System.Windows.Forms.Panel()
            Me.dgvEdom = New System.Windows.Forms.DataGridView()
            Me.colNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colMataKuliah = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colDosen = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
            Me.colAksi = New System.Windows.Forms.DataGridViewButtonColumn()
            Me.pnlPeriodeInfo = New System.Windows.Forms.Panel()
            Me.lblTableSub = New System.Windows.Forms.Label()
            Me.lblTableTitle = New System.Windows.Forms.Label()
            Me.pnlFilterSpacer = New System.Windows.Forms.Panel()
            Me.pnlFilterCard = New System.Windows.Forms.Panel()
            Me.pnlProgresBadge = New System.Windows.Forms.Panel()
            Me.lblProgresSummary = New System.Windows.Forms.Label()
            Me.lblTanggalPengisian = New System.Windows.Forms.Label()
            Me.cboTahunAkademik = New System.Windows.Forms.ComboBox()
            Me.lblLabelTahunAkademik = New System.Windows.Forms.Label()
            Me.pnlAlertSpacer = New System.Windows.Forms.Panel()
            Me.pnlAlertWarning = New System.Windows.Forms.Panel()
            Me.lblAlertText = New System.Windows.Forms.Label()
            Me.pnlTopHeader.SuspendLayout()
            Me.pnlStudentChip.SuspendLayout()
            Me.pnlBody.SuspendLayout()
            Me.pnlTableCard.SuspendLayout()
            CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlPeriodeInfo.SuspendLayout()
            Me.pnlFilterCard.SuspendLayout()
            Me.pnlProgresBadge.SuspendLayout()
            Me.pnlAlertWarning.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlTopHeader
            '
            Me.pnlTopHeader.BackColor = System.Drawing.Color.White
            Me.pnlTopHeader.Controls.Add(Me.btnLogout)
            Me.pnlTopHeader.Controls.Add(Me.pnlStudentChip)
            Me.pnlTopHeader.Controls.Add(Me.lblSubHeader)
            Me.pnlTopHeader.Controls.Add(Me.lblTitleHeader)
            Me.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlTopHeader.Location = New System.Drawing.Point(0, 0)
            Me.pnlTopHeader.Name = "pnlTopHeader"
            Me.pnlTopHeader.Size = New System.Drawing.Size(1180, 74)
            Me.pnlTopHeader.TabIndex = 0
            '
            'lblTitleHeader
            '
            Me.lblTitleHeader.AutoSize = True
            Me.lblTitleHeader.Font = New System.Drawing.Font("Segoe UI", 13.5!, System.Drawing.FontStyle.Bold)
            Me.lblTitleHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.lblTitleHeader.Location = New System.Drawing.Point(74, 14)
            Me.lblTitleHeader.Name = "lblTitleHeader"
            Me.lblTitleHeader.Size = New System.Drawing.Size(348, 25)
            Me.lblTitleHeader.TabIndex = 0
            Me.lblTitleHeader.Text = "Evaluasi Dosen Oleh Mahasiswa (EDOM)"
            '
            'lblSubHeader
            '
            Me.lblSubHeader.AutoSize = True
            Me.lblSubHeader.Font = New System.Drawing.Font("Segoe UI", 8.25!)
            Me.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblSubHeader.Location = New System.Drawing.Point(75, 42)
            Me.lblSubHeader.Name = "lblSubHeader"
            Me.lblSubHeader.Size = New System.Drawing.Size(356, 14)
            Me.lblSubHeader.TabIndex = 1
            Me.lblSubHeader.Text = "Politeknik Negeri Jakarta  •  Jurusan Teknik Informatika dan Komputer"
            '
            'pnlStudentChip
            '
            Me.pnlStudentChip.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlStudentChip.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
            Me.pnlStudentChip.Controls.Add(Me.lblInfoHariIni)
            Me.pnlStudentChip.Location = New System.Drawing.Point(674, 19)
            Me.pnlStudentChip.Name = "pnlStudentChip"
            Me.pnlStudentChip.Size = New System.Drawing.Size(366, 36)
            Me.pnlStudentChip.TabIndex = 2
            '
            'lblInfoHariIni
            '
            Me.lblInfoHariIni.BackColor = System.Drawing.Color.Transparent
            Me.lblInfoHariIni.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
            Me.lblInfoHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
            Me.lblInfoHariIni.Location = New System.Drawing.Point(34, 0)
            Me.lblInfoHariIni.Name = "lblInfoHariIni"
            Me.lblInfoHariIni.Size = New System.Drawing.Size(322, 36)
            Me.lblInfoHariIni.TabIndex = 0
            Me.lblInfoHariIni.Text = "Mahasiswa"
            Me.lblInfoHariIni.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'btnLogout
            '
            Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnLogout.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnLogout.Location = New System.Drawing.Point(1054, 19)
            Me.btnLogout.Name = "btnLogout"
            Me.btnLogout.Size = New System.Drawing.Size(102, 36)
            Me.btnLogout.TabIndex = 3
            Me.btnLogout.Text = "Keluar"
            '
            'pnlBody
            '
            Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlBody.Controls.Add(Me.pnlTableCard)
            Me.pnlBody.Controls.Add(Me.pnlFilterSpacer)
            Me.pnlBody.Controls.Add(Me.pnlFilterCard)
            Me.pnlBody.Controls.Add(Me.pnlAlertSpacer)
            Me.pnlBody.Controls.Add(Me.pnlAlertWarning)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 74)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(24, 18, 24, 20)
            Me.pnlBody.Size = New System.Drawing.Size(1180, 626)
            Me.pnlBody.TabIndex = 1
            '
            'pnlAlertWarning
            '
            Me.pnlAlertWarning.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(235, Byte), Integer))
            Me.pnlAlertWarning.Controls.Add(Me.lblAlertText)
            Me.pnlAlertWarning.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlAlertWarning.Location = New System.Drawing.Point(24, 18)
            Me.pnlAlertWarning.Name = "pnlAlertWarning"
            Me.pnlAlertWarning.Size = New System.Drawing.Size(1132, 46)
            Me.pnlAlertWarning.TabIndex = 0
            Me.pnlAlertWarning.Visible = False
            '
            'lblAlertText
            '
            Me.lblAlertText.BackColor = System.Drawing.Color.Transparent
            Me.lblAlertText.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
            Me.lblAlertText.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(9, Byte), Integer))
            Me.lblAlertText.Location = New System.Drawing.Point(42, 0)
            Me.lblAlertText.Name = "lblAlertText"
            Me.lblAlertText.Size = New System.Drawing.Size(1074, 46)
            Me.lblAlertText.TabIndex = 0
            Me.lblAlertText.Text = "Silakan pilih Periode EDOM terlebih dahulu."
            Me.lblAlertText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'pnlAlertSpacer
            '
            Me.pnlAlertSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlAlertSpacer.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlAlertSpacer.Location = New System.Drawing.Point(24, 64)
            Me.pnlAlertSpacer.Name = "pnlAlertSpacer"
            Me.pnlAlertSpacer.Size = New System.Drawing.Size(1132, 12)
            Me.pnlAlertSpacer.TabIndex = 1
            Me.pnlAlertSpacer.Visible = False
            '
            'pnlFilterCard
            '
            Me.pnlFilterCard.BackColor = System.Drawing.Color.White
            Me.pnlFilterCard.Controls.Add(Me.pnlProgresBadge)
            Me.pnlFilterCard.Controls.Add(Me.lblTanggalPengisian)
            Me.pnlFilterCard.Controls.Add(Me.cboTahunAkademik)
            Me.pnlFilterCard.Controls.Add(Me.lblLabelTahunAkademik)
            Me.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlFilterCard.Location = New System.Drawing.Point(24, 76)
            Me.pnlFilterCard.Name = "pnlFilterCard"
            Me.pnlFilterCard.Size = New System.Drawing.Size(1132, 86)
            Me.pnlFilterCard.TabIndex = 2
            '
            'lblLabelTahunAkademik
            '
            Me.lblLabelTahunAkademik.AutoSize = True
            Me.lblLabelTahunAkademik.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
            Me.lblLabelTahunAkademik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblLabelTahunAkademik.Location = New System.Drawing.Point(20, 14)
            Me.lblLabelTahunAkademik.Name = "lblLabelTahunAkademik"
            Me.lblLabelTahunAkademik.Size = New System.Drawing.Size(84, 15)
            Me.lblLabelTahunAkademik.TabIndex = 0
            Me.lblLabelTahunAkademik.Text = "Periode EDOM"
            '
            'cboTahunAkademik
            '
            Me.cboTahunAkademik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboTahunAkademik.Font = New System.Drawing.Font("Segoe UI", 9.5!)
            Me.cboTahunAkademik.FormattingEnabled = True
            Me.cboTahunAkademik.Location = New System.Drawing.Point(20, 36)
            Me.cboTahunAkademik.Name = "cboTahunAkademik"
            Me.cboTahunAkademik.Size = New System.Drawing.Size(350, 25)
            Me.cboTahunAkademik.TabIndex = 1
            '
            'lblTanggalPengisian
            '
            Me.lblTanggalPengisian.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTanggalPengisian.Font = New System.Drawing.Font("Segoe UI", 8.75!)
            Me.lblTanggalPengisian.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
            Me.lblTanggalPengisian.Location = New System.Drawing.Point(394, 38)
            Me.lblTanggalPengisian.Name = "lblTanggalPengisian"
            Me.lblTanggalPengisian.Size = New System.Drawing.Size(512, 22)
            Me.lblTanggalPengisian.TabIndex = 2
            Me.lblTanggalPengisian.Text = "Jadwal Pengisian: -"
            Me.lblTanggalPengisian.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'pnlProgresBadge
            '
            Me.pnlProgresBadge.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlProgresBadge.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
            Me.pnlProgresBadge.Controls.Add(Me.lblProgresSummary)
            Me.pnlProgresBadge.Location = New System.Drawing.Point(922, 26)
            Me.pnlProgresBadge.Name = "pnlProgresBadge"
            Me.pnlProgresBadge.Size = New System.Drawing.Size(190, 34)
            Me.pnlProgresBadge.TabIndex = 3
            '
            'lblProgresSummary
            '
            Me.lblProgresSummary.BackColor = System.Drawing.Color.Transparent
            Me.lblProgresSummary.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblProgresSummary.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
            Me.lblProgresSummary.ForeColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(89, Byte), Integer))
            Me.lblProgresSummary.Location = New System.Drawing.Point(0, 0)
            Me.lblProgresSummary.Name = "lblProgresSummary"
            Me.lblProgresSummary.Size = New System.Drawing.Size(190, 34)
            Me.lblProgresSummary.TabIndex = 0
            Me.lblProgresSummary.Text = "0 / 0 Penugasan Selesai"
            Me.lblProgresSummary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'pnlFilterSpacer
            '
            Me.pnlFilterSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlFilterSpacer.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlFilterSpacer.Location = New System.Drawing.Point(24, 162)
            Me.pnlFilterSpacer.Name = "pnlFilterSpacer"
            Me.pnlFilterSpacer.Size = New System.Drawing.Size(1132, 14)
            Me.pnlFilterSpacer.TabIndex = 3
            '
            'pnlTableCard
            '
            Me.pnlTableCard.BackColor = System.Drawing.Color.White
            Me.pnlTableCard.Controls.Add(Me.dgvEdom)
            Me.pnlTableCard.Controls.Add(Me.pnlPeriodeInfo)
            Me.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlTableCard.Location = New System.Drawing.Point(24, 176)
            Me.pnlTableCard.Name = "pnlTableCard"
            Me.pnlTableCard.Padding = New System.Windows.Forms.Padding(18, 16, 18, 16)
            Me.pnlTableCard.Size = New System.Drawing.Size(1132, 430)
            Me.pnlTableCard.TabIndex = 4
            '
            'pnlPeriodeInfo
            '
            Me.pnlPeriodeInfo.BackColor = System.Drawing.Color.White
            Me.pnlPeriodeInfo.Controls.Add(Me.lblTableSub)
            Me.pnlPeriodeInfo.Controls.Add(Me.lblTableTitle)
            Me.pnlPeriodeInfo.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlPeriodeInfo.Location = New System.Drawing.Point(18, 16)
            Me.pnlPeriodeInfo.Name = "pnlPeriodeInfo"
            Me.pnlPeriodeInfo.Size = New System.Drawing.Size(1096, 52)
            Me.pnlPeriodeInfo.TabIndex = 0
            '
            'lblTableTitle
            '
            Me.lblTableTitle.AutoSize = True
            Me.lblTableTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
            Me.lblTableTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.lblTableTitle.Location = New System.Drawing.Point(0, 2)
            Me.lblTableTitle.Name = "lblTableTitle"
            Me.lblTableTitle.Size = New System.Drawing.Size(218, 20)
            Me.lblTableTitle.TabIndex = 0
            Me.lblTableTitle.Text = "Daftar Penugasan Mata Kuliah"
            '
            'lblTableSub
            '
            Me.lblTableSub.AutoSize = True
            Me.lblTableSub.Font = New System.Drawing.Font("Segoe UI", 8.25!)
            Me.lblTableSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblTableSub.Location = New System.Drawing.Point(1, 24)
            Me.lblTableSub.Name = "lblTableSub"
            Me.lblTableSub.Size = New System.Drawing.Size(392, 14)
            Me.lblTableSub.TabIndex = 1
            Me.lblTableSub.Text = "Pilih Penugasan untuk mengisi Kuesioner atau melihat Evaluasi yang telah dikirim."
            '
            'dgvEdom
            '
            Me.dgvEdom.AllowUserToAddRows = False
            Me.dgvEdom.AllowUserToDeleteRows = False
            Me.dgvEdom.AllowUserToResizeRows = False
            Me.dgvEdom.BackgroundColor = System.Drawing.Color.White
            Me.dgvEdom.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvEdom.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNo, Me.colMataKuliah, Me.colDosen, Me.colStatus, Me.colAksi})
            Me.dgvEdom.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvEdom.Location = New System.Drawing.Point(18, 68)
            Me.dgvEdom.MultiSelect = False
            Me.dgvEdom.Name = "dgvEdom"
            Me.dgvEdom.ReadOnly = True
            Me.dgvEdom.RowHeadersVisible = False
            Me.dgvEdom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvEdom.Size = New System.Drawing.Size(1096, 346)
            Me.dgvEdom.TabIndex = 1
            '
            'colNo
            '
            Me.colNo.HeaderText = "No"
            Me.colNo.Name = "colNo"
            Me.colNo.ReadOnly = True
            Me.colNo.Width = 56
            '
            'colMataKuliah
            '
            Me.colMataKuliah.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colMataKuliah.FillWeight = 42.0!
            Me.colMataKuliah.HeaderText = "Mata Kuliah"
            Me.colMataKuliah.Name = "colMataKuliah"
            Me.colMataKuliah.ReadOnly = True
            '
            'colDosen
            '
            Me.colDosen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            Me.colDosen.FillWeight = 38.0!
            Me.colDosen.HeaderText = "Dosen"
            Me.colDosen.Name = "colDosen"
            Me.colDosen.ReadOnly = True
            '
            'colStatus
            '
            Me.colStatus.HeaderText = "Status Evaluasi"
            Me.colStatus.Name = "colStatus"
            Me.colStatus.ReadOnly = True
            Me.colStatus.Width = 156
            '
            'colAksi
            '
            Me.colAksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.colAksi.HeaderText = "Aksi"
            Me.colAksi.Name = "colAksi"
            Me.colAksi.ReadOnly = True
            Me.colAksi.Text = "Isi Kuesioner"
            Me.colAksi.UseColumnTextForButtonValue = True
            Me.colAksi.Width = 166
            '
            'FormMahasiswaDashboard
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(1180, 700)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.pnlTopHeader)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.MinimumSize = New System.Drawing.Size(960, 580)
            Me.Name = "FormMahasiswaDashboard"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Portal Mahasiswa — Evaluasi Dosen Oleh Mahasiswa (EDOM)"
            Me.pnlTopHeader.ResumeLayout(False)
            Me.pnlTopHeader.PerformLayout()
            Me.pnlStudentChip.ResumeLayout(False)
            Me.pnlBody.ResumeLayout(False)
            Me.pnlTableCard.ResumeLayout(False)
            CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlPeriodeInfo.ResumeLayout(False)
            Me.pnlPeriodeInfo.PerformLayout()
            Me.pnlFilterCard.ResumeLayout(False)
            Me.pnlFilterCard.PerformLayout()
            Me.pnlProgresBadge.ResumeLayout(False)
            Me.pnlAlertWarning.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
    End Class
End Namespace
