<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAdminKelolaEdom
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
        Me.panelInputCard = New System.Windows.Forms.Panel()
        Me.pnlAksesDivider = New System.Windows.Forms.Panel()
        Me.btnTutupAkses = New System.Windows.Forms.Button()
        Me.btnBukaAkses = New System.Windows.Forms.Button()
        Me.pnlAksesBanner = New System.Windows.Forms.Panel()
        Me.lblStatusAksesInfo = New System.Windows.Forms.Label()
        Me.lblAksesSectionTitle = New System.Windows.Forms.Label()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.cmbSemester = New System.Windows.Forms.ComboBox()
        Me.lblSemester = New System.Windows.Forms.Label()
        Me.cmbMatkul = New System.Windows.Forms.ComboBox()
        Me.lblMatkul = New System.Windows.Forms.Label()
        Me.cmbDosen = New System.Windows.Forms.ComboBox()
        Me.lblDosen = New System.Windows.Forms.Label()
        Me.cmbKelas = New System.Windows.Forms.ComboBox()
        Me.lblKelas = New System.Windows.Forms.Label()
        Me.lblInputSubtitle = New System.Windows.Forms.Label()
        Me.lblInputTitle = New System.Windows.Forms.Label()
        Me.panelSpacer = New System.Windows.Forms.Panel()
        Me.panelTabelCard = New System.Windows.Forms.Panel()
        Me.dgvEdom = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelasEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDosenEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMatkulEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSemesterEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatusEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelTabelHeader = New System.Windows.Forms.Panel()
        Me.lblTabelSub = New System.Windows.Forms.Label()
        Me.lblTabelEdomTitle = New System.Windows.Forms.Label()
        Me.panelInputCard.SuspendLayout()
        Me.pnlAksesBanner.SuspendLayout()
        Me.panelTabelCard.SuspendLayout()
        CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelInputCard
        '
        Me.panelInputCard.AutoScroll = True
        Me.panelInputCard.BackColor = System.Drawing.Color.White
        Me.panelInputCard.Controls.Add(Me.btnTutupAkses)
        Me.panelInputCard.Controls.Add(Me.btnBukaAkses)
        Me.panelInputCard.Controls.Add(Me.pnlAksesBanner)
        Me.panelInputCard.Controls.Add(Me.lblAksesSectionTitle)
        Me.panelInputCard.Controls.Add(Me.pnlAksesDivider)
        Me.panelInputCard.Controls.Add(Me.btnReset)
        Me.panelInputCard.Controls.Add(Me.btnHapus)
        Me.panelInputCard.Controls.Add(Me.btnSimpan)
        Me.panelInputCard.Controls.Add(Me.cmbSemester)
        Me.panelInputCard.Controls.Add(Me.lblSemester)
        Me.panelInputCard.Controls.Add(Me.cmbMatkul)
        Me.panelInputCard.Controls.Add(Me.lblMatkul)
        Me.panelInputCard.Controls.Add(Me.cmbDosen)
        Me.panelInputCard.Controls.Add(Me.lblDosen)
        Me.panelInputCard.Controls.Add(Me.cmbKelas)
        Me.panelInputCard.Controls.Add(Me.lblKelas)
        Me.panelInputCard.Controls.Add(Me.lblInputSubtitle)
        Me.panelInputCard.Controls.Add(Me.lblInputTitle)
        Me.panelInputCard.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelInputCard.Location = New System.Drawing.Point(20, 18)
        Me.panelInputCard.Name = "panelInputCard"
        Me.panelInputCard.Padding = New System.Windows.Forms.Padding(18)
        Me.panelInputCard.Size = New System.Drawing.Size(354, 584)
        Me.panelInputCard.TabIndex = 0
        '
        'lblInputTitle
        '
        Me.lblInputTitle.AutoSize = True
        Me.lblInputTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblInputTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblInputTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblInputTitle.Name = "lblInputTitle"
        Me.lblInputTitle.Size = New System.Drawing.Size(156, 20)
        Me.lblInputTitle.TabIndex = 0
        Me.lblInputTitle.Text = "Tambah Penugasan"
        '
        'lblInputSubtitle
        '
        Me.lblInputSubtitle.AutoSize = True
        Me.lblInputSubtitle.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblInputSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblInputSubtitle.Location = New System.Drawing.Point(19, 38)
        Me.lblInputSubtitle.Name = "lblInputSubtitle"
        Me.lblInputSubtitle.Size = New System.Drawing.Size(268, 14)
        Me.lblInputSubtitle.TabIndex = 1
        Me.lblInputSubtitle.Text = "Tetapkan Kelas, Dosen, dan Mata Kuliah per Periode."
        '
        'lblKelas
        '
        Me.lblKelas.AutoSize = True
        Me.lblKelas.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblKelas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblKelas.Location = New System.Drawing.Point(18, 68)
        Me.lblKelas.Name = "lblKelas"
        Me.lblKelas.Size = New System.Drawing.Size(36, 15)
        Me.lblKelas.TabIndex = 2
        Me.lblKelas.Text = "Kelas"
        '
        'cmbKelas
        '
        Me.cmbKelas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKelas.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbKelas.FormattingEnabled = True
        Me.cmbKelas.Location = New System.Drawing.Point(18, 88)
        Me.cmbKelas.Name = "cmbKelas"
        Me.cmbKelas.Size = New System.Drawing.Size(316, 25)
        Me.cmbKelas.TabIndex = 3
        '
        'lblDosen
        '
        Me.lblDosen.AutoSize = True
        Me.lblDosen.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblDosen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblDosen.Location = New System.Drawing.Point(18, 128)
        Me.lblDosen.Name = "lblDosen"
        Me.lblDosen.Size = New System.Drawing.Size(42, 15)
        Me.lblDosen.TabIndex = 4
        Me.lblDosen.Text = "Dosen"
        '
        'cmbDosen
        '
        Me.cmbDosen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDosen.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbDosen.FormattingEnabled = True
        Me.cmbDosen.Location = New System.Drawing.Point(18, 148)
        Me.cmbDosen.Name = "cmbDosen"
        Me.cmbDosen.Size = New System.Drawing.Size(316, 25)
        Me.cmbDosen.TabIndex = 5
        '
        'lblMatkul
        '
        Me.lblMatkul.AutoSize = True
        Me.lblMatkul.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblMatkul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblMatkul.Location = New System.Drawing.Point(18, 188)
        Me.lblMatkul.Name = "lblMatkul"
        Me.lblMatkul.Size = New System.Drawing.Size(72, 15)
        Me.lblMatkul.TabIndex = 6
        Me.lblMatkul.Text = "Mata Kuliah"
        '
        'cmbMatkul
        '
        Me.cmbMatkul.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMatkul.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbMatkul.FormattingEnabled = True
        Me.cmbMatkul.Location = New System.Drawing.Point(18, 208)
        Me.cmbMatkul.Name = "cmbMatkul"
        Me.cmbMatkul.Size = New System.Drawing.Size(316, 25)
        Me.cmbMatkul.TabIndex = 7
        '
        'lblSemester
        '
        Me.lblSemester.AutoSize = True
        Me.lblSemester.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblSemester.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblSemester.Location = New System.Drawing.Point(18, 248)
        Me.lblSemester.Name = "lblSemester"
        Me.lblSemester.Size = New System.Drawing.Size(84, 15)
        Me.lblSemester.TabIndex = 8
        Me.lblSemester.Text = "Periode EDOM"
        '
        'cmbSemester
        '
        Me.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSemester.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbSemester.FormattingEnabled = True
        Me.cmbSemester.Location = New System.Drawing.Point(18, 268)
        Me.cmbSemester.Name = "cmbSemester"
        Me.cmbSemester.Size = New System.Drawing.Size(316, 25)
        Me.cmbSemester.TabIndex = 9
        '
        'btnSimpan
        '
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.Location = New System.Drawing.Point(18, 314)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(316, 38)
        Me.btnSimpan.TabIndex = 10
        Me.btnSimpan.Text = "Simpan Penugasan"
        '
        'btnHapus
        '
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.Location = New System.Drawing.Point(18, 360)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(154, 34)
        Me.btnHapus.TabIndex = 11
        Me.btnHapus.Text = "Hapus Terpilih"
        '
        'btnReset
        '
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnReset.Location = New System.Drawing.Point(180, 360)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(154, 34)
        Me.btnReset.TabIndex = 12
        Me.btnReset.Text = "Bersihkan"
        '
        'pnlAksesDivider
        '
        Me.pnlAksesDivider.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlAksesDivider.Location = New System.Drawing.Point(18, 414)
        Me.pnlAksesDivider.Name = "pnlAksesDivider"
        Me.pnlAksesDivider.Size = New System.Drawing.Size(316, 1)
        Me.pnlAksesDivider.TabIndex = 13
        '
        'lblAksesSectionTitle
        '
        Me.lblAksesSectionTitle.AutoSize = True
        Me.lblAksesSectionTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblAksesSectionTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblAksesSectionTitle.Location = New System.Drawing.Point(18, 430)
        Me.lblAksesSectionTitle.Name = "lblAksesSectionTitle"
        Me.lblAksesSectionTitle.Size = New System.Drawing.Size(195, 17)
        Me.lblAksesSectionTitle.TabIndex = 14
        Me.lblAksesSectionTitle.Text = "Kontrol Akses Periode EDOM"
        '
        'pnlAksesBanner
        '
        Me.pnlAksesBanner.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlAksesBanner.Controls.Add(Me.lblStatusAksesInfo)
        Me.pnlAksesBanner.Location = New System.Drawing.Point(18, 456)
        Me.pnlAksesBanner.Name = "pnlAksesBanner"
        Me.pnlAksesBanner.Size = New System.Drawing.Size(316, 38)
        Me.pnlAksesBanner.TabIndex = 15
        '
        'lblStatusAksesInfo
        '
        Me.lblStatusAksesInfo.BackColor = System.Drawing.Color.Transparent
        Me.lblStatusAksesInfo.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblStatusAksesInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblStatusAksesInfo.Location = New System.Drawing.Point(12, 0)
        Me.lblStatusAksesInfo.Name = "lblStatusAksesInfo"
        Me.lblStatusAksesInfo.Size = New System.Drawing.Size(292, 38)
        Me.lblStatusAksesInfo.TabIndex = 0
        Me.lblStatusAksesInfo.Text = "Memuat status akses..."
        Me.lblStatusAksesInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnBukaAkses
        '
        Me.btnBukaAkses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBukaAkses.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnBukaAkses.Location = New System.Drawing.Point(18, 506)
        Me.btnBukaAkses.Name = "btnBukaAkses"
        Me.btnBukaAkses.Size = New System.Drawing.Size(154, 38)
        Me.btnBukaAkses.TabIndex = 16
        Me.btnBukaAkses.Text = "Buka Akses"
        '
        'btnTutupAkses
        '
        Me.btnTutupAkses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTutupAkses.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnTutupAkses.Location = New System.Drawing.Point(180, 506)
        Me.btnTutupAkses.Name = "btnTutupAkses"
        Me.btnTutupAkses.Size = New System.Drawing.Size(154, 38)
        Me.btnTutupAkses.TabIndex = 17
        Me.btnTutupAkses.Text = "Tutup Akses"
        '
        'panelSpacer
        '
        Me.panelSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panelSpacer.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelSpacer.Location = New System.Drawing.Point(374, 18)
        Me.panelSpacer.Name = "panelSpacer"
        Me.panelSpacer.Size = New System.Drawing.Size(16, 584)
        Me.panelSpacer.TabIndex = 1
        '
        'panelTabelCard
        '
        Me.panelTabelCard.BackColor = System.Drawing.Color.White
        Me.panelTabelCard.Controls.Add(Me.dgvEdom)
        Me.panelTabelCard.Controls.Add(Me.panelTabelHeader)
        Me.panelTabelCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelTabelCard.Location = New System.Drawing.Point(390, 18)
        Me.panelTabelCard.Name = "panelTabelCard"
        Me.panelTabelCard.Padding = New System.Windows.Forms.Padding(18, 16, 18, 16)
        Me.panelTabelCard.Size = New System.Drawing.Size(566, 584)
        Me.panelTabelCard.TabIndex = 2
        '
        'panelTabelHeader
        '
        Me.panelTabelHeader.Controls.Add(Me.lblTabelSub)
        Me.panelTabelHeader.Controls.Add(Me.lblTabelEdomTitle)
        Me.panelTabelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTabelHeader.Location = New System.Drawing.Point(18, 16)
        Me.panelTabelHeader.Name = "panelTabelHeader"
        Me.panelTabelHeader.Size = New System.Drawing.Size(530, 52)
        Me.panelTabelHeader.TabIndex = 0
        '
        'lblTabelEdomTitle
        '
        Me.lblTabelEdomTitle.AutoSize = True
        Me.lblTabelEdomTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTabelEdomTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTabelEdomTitle.Location = New System.Drawing.Point(0, 2)
        Me.lblTabelEdomTitle.Name = "lblTabelEdomTitle"
        Me.lblTabelEdomTitle.Size = New System.Drawing.Size(185, 20)
        Me.lblTabelEdomTitle.TabIndex = 0
        Me.lblTabelEdomTitle.Text = "Daftar Penugasan EDOM"
        '
        'lblTabelSub
        '
        Me.lblTabelSub.AutoSize = True
        Me.lblTabelSub.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblTabelSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblTabelSub.Location = New System.Drawing.Point(1, 24)
        Me.lblTabelSub.Name = "lblTabelSub"
        Me.lblTabelSub.Size = New System.Drawing.Size(210, 14)
        Me.lblTabelSub.TabIndex = 1
        Me.lblTabelSub.Text = "Pilih baris untuk menghapus Penugasan."
        '
        'dgvEdom
        '
        Me.dgvEdom.AllowUserToAddRows = False
        Me.dgvEdom.AllowUserToDeleteRows = False
        Me.dgvEdom.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEdom.BackgroundColor = System.Drawing.Color.White
        Me.dgvEdom.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvEdom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvEdom.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colKelasEdom, Me.colDosenEdom, Me.colMatkulEdom, Me.colSemesterEdom, Me.colStatusEdom})
        Me.dgvEdom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEdom.Location = New System.Drawing.Point(18, 68)
        Me.dgvEdom.MultiSelect = False
        Me.dgvEdom.Name = "dgvEdom"
        Me.dgvEdom.ReadOnly = True
        Me.dgvEdom.RowHeadersVisible = False
        Me.dgvEdom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEdom.Size = New System.Drawing.Size(530, 500)
        Me.dgvEdom.TabIndex = 1
        '
        'colId
        '
        Me.colId.FillWeight = 28.0!
        Me.colId.HeaderText = "ID"
        Me.colId.MinimumWidth = 42
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        '
        'colKelasEdom
        '
        Me.colKelasEdom.FillWeight = 56.0!
        Me.colKelasEdom.HeaderText = "Kelas"
        Me.colKelasEdom.MinimumWidth = 68
        Me.colKelasEdom.Name = "colKelasEdom"
        Me.colKelasEdom.ReadOnly = True
        '
        'colDosenEdom
        '
        Me.colDosenEdom.FillWeight = 112.0!
        Me.colDosenEdom.HeaderText = "Dosen"
        Me.colDosenEdom.MinimumWidth = 110
        Me.colDosenEdom.Name = "colDosenEdom"
        Me.colDosenEdom.ReadOnly = True
        '
        'colMatkulEdom
        '
        Me.colMatkulEdom.FillWeight = 104.0!
        Me.colMatkulEdom.HeaderText = "Mata Kuliah"
        Me.colMatkulEdom.MinimumWidth = 105
        Me.colMatkulEdom.Name = "colMatkulEdom"
        Me.colMatkulEdom.ReadOnly = True
        '
        'colSemesterEdom
        '
        Me.colSemesterEdom.FillWeight = 94.0!
        Me.colSemesterEdom.HeaderText = "Periode"
        Me.colSemesterEdom.MinimumWidth = 116
        Me.colSemesterEdom.Name = "colSemesterEdom"
        Me.colSemesterEdom.ReadOnly = True
        '
        'colStatusEdom
        '
        Me.colStatusEdom.FillWeight = 112.0!
        Me.colStatusEdom.HeaderText = "Status"
        Me.colStatusEdom.MinimumWidth = 136
        Me.colStatusEdom.Name = "colStatusEdom"
        Me.colStatusEdom.ReadOnly = True
        '
        'FormAdminKelolaEdom
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(976, 620)
        Me.Controls.Add(Me.panelTabelCard)
        Me.Controls.Add(Me.panelSpacer)
        Me.Controls.Add(Me.panelInputCard)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminKelolaEdom"
        Me.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.Text = "Kelola Penugasan EDOM"
        Me.panelInputCard.ResumeLayout(False)
        Me.panelInputCard.PerformLayout()
        Me.pnlAksesBanner.ResumeLayout(False)
        Me.panelTabelCard.ResumeLayout(False)
        CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelHeader.ResumeLayout(False)
        Me.panelTabelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelInputCard As System.Windows.Forms.Panel
    Friend WithEvents lblInputTitle As System.Windows.Forms.Label
    Friend WithEvents lblInputSubtitle As System.Windows.Forms.Label
    Friend WithEvents cmbKelas As System.Windows.Forms.ComboBox
    Friend WithEvents lblKelas As System.Windows.Forms.Label
    Friend WithEvents cmbDosen As System.Windows.Forms.ComboBox
    Friend WithEvents lblDosen As System.Windows.Forms.Label
    Friend WithEvents cmbMatkul As System.Windows.Forms.ComboBox
    Friend WithEvents lblMatkul As System.Windows.Forms.Label
    Friend WithEvents cmbSemester As System.Windows.Forms.ComboBox
    Friend WithEvents lblSemester As System.Windows.Forms.Label
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents pnlAksesDivider As System.Windows.Forms.Panel
    Friend WithEvents lblAksesSectionTitle As System.Windows.Forms.Label
    Friend WithEvents pnlAksesBanner As System.Windows.Forms.Panel
    Friend WithEvents lblStatusAksesInfo As System.Windows.Forms.Label
    Friend WithEvents btnBukaAkses As System.Windows.Forms.Button
    Friend WithEvents btnTutupAkses As System.Windows.Forms.Button
    Friend WithEvents panelSpacer As System.Windows.Forms.Panel
    Friend WithEvents panelTabelCard As System.Windows.Forms.Panel
    Friend WithEvents panelTabelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTabelEdomTitle As System.Windows.Forms.Label
    Friend WithEvents lblTabelSub As System.Windows.Forms.Label
    Friend WithEvents dgvEdom As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKelasEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDosenEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMatkulEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSemesterEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatusEdom As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
