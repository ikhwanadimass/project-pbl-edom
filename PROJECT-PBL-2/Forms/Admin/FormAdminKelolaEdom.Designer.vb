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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.panelInputCard = New System.Windows.Forms.Panel()
        Me.btnTutupAkses = New System.Windows.Forms.Button()
        Me.btnBukaAkses = New System.Windows.Forms.Button()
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
        Me.lblInputTitle = New System.Windows.Forms.Label()
        Me.panelTabelCard = New System.Windows.Forms.Panel()
        Me.dgvEdom = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelasEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDosenEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMatkulEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSemesterEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatusEdom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelTabelHeader = New System.Windows.Forms.Panel()
        Me.lblTabelEdomTitle = New System.Windows.Forms.Label()
        Me.panelInputCard.SuspendLayout()
        Me.panelTabelCard.SuspendLayout()
        CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelInputCard
        '
        Me.panelInputCard.BackColor = System.Drawing.Color.White
        Me.panelInputCard.Controls.Add(Me.btnTutupAkses)
        Me.panelInputCard.Controls.Add(Me.btnBukaAkses)
        Me.panelInputCard.Controls.Add(Me.lblStatusAksesInfo)
        Me.panelInputCard.Controls.Add(Me.lblAksesSectionTitle)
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
        Me.panelInputCard.Controls.Add(Me.lblInputTitle)
        Me.panelInputCard.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelInputCard.Location = New System.Drawing.Point(15, 15)
        Me.panelInputCard.Name = "panelInputCard"
        Me.panelInputCard.Padding = New System.Windows.Forms.Padding(15)
        Me.panelInputCard.Size = New System.Drawing.Size(340, 570)
        Me.panelInputCard.TabIndex = 0
        '
        'btnTutupAkses
        '
        Me.btnTutupAkses.BackColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnTutupAkses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTutupAkses.FlatAppearance.BorderSize = 0
        Me.btnTutupAkses.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTutupAkses.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnTutupAkses.ForeColor = System.Drawing.Color.White
        Me.btnTutupAkses.Location = New System.Drawing.Point(165, 495)
        Me.btnTutupAkses.Name = "btnTutupAkses"
        Me.btnTutupAkses.Size = New System.Drawing.Size(145, 36)
        Me.btnTutupAkses.TabIndex = 15
        Me.btnTutupAkses.Text = "🔒 Tutup Akses"
        Me.btnTutupAkses.UseVisualStyleBackColor = False
        '
        'btnBukaAkses
        '
        Me.btnBukaAkses.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnBukaAkses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBukaAkses.FlatAppearance.BorderSize = 0
        Me.btnBukaAkses.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBukaAkses.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.btnBukaAkses.ForeColor = System.Drawing.Color.White
        Me.btnBukaAkses.Location = New System.Drawing.Point(15, 495)
        Me.btnBukaAkses.Name = "btnBukaAkses"
        Me.btnBukaAkses.Size = New System.Drawing.Size(144, 36)
        Me.btnBukaAkses.TabIndex = 14
        Me.btnBukaAkses.Text = "🔓 Buka Akses"
        Me.btnBukaAkses.UseVisualStyleBackColor = False
        '
        'lblStatusAksesInfo
        '
        Me.lblStatusAksesInfo.AutoSize = True
        Me.lblStatusAksesInfo.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblStatusAksesInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblStatusAksesInfo.Location = New System.Drawing.Point(15, 467)
        Me.lblStatusAksesInfo.Name = "lblStatusAksesInfo"
        Me.lblStatusAksesInfo.Size = New System.Drawing.Size(200, 15)
        Me.lblStatusAksesInfo.TabIndex = 13
        Me.lblStatusAksesInfo.Text = "Status saat ini: Kuisioner TERBUKA"
        '
        'lblAksesSectionTitle
        '
        Me.lblAksesSectionTitle.AutoSize = True
        Me.lblAksesSectionTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblAksesSectionTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblAksesSectionTitle.Location = New System.Drawing.Point(14, 442)
        Me.lblAksesSectionTitle.Name = "lblAksesSectionTitle"
        Me.lblAksesSectionTitle.Size = New System.Drawing.Size(193, 17)
        Me.lblAksesSectionTitle.TabIndex = 12
        Me.lblAksesSectionTitle.Text = "⚙ Kontrol Akses Pengisian EDOM"
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.FlatAppearance.BorderSize = 0
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnReset.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.btnReset.Location = New System.Drawing.Point(215, 375)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(95, 34)
        Me.btnReset.TabIndex = 11
        Me.btnReset.Text = "Bersihkan"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnHapus
        '
        Me.btnHapus.BackColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(26, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.btnHapus.Location = New System.Drawing.Point(115, 375)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(94, 34)
        Me.btnHapus.TabIndex = 10
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.ForeColor = System.Drawing.Color.White
        Me.btnSimpan.Location = New System.Drawing.Point(15, 375)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(94, 34)
        Me.btnSimpan.TabIndex = 9
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'cmbSemester
        '
        Me.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSemester.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbSemester.FormattingEnabled = True
        Me.cmbSemester.Items.AddRange(New Object() {"2026/2027 - Ganjil", "2026/2027 - Genap", "2025/2026 - Ganjil", "2025/2026 - Genap"})
        Me.cmbSemester.Location = New System.Drawing.Point(15, 310)
        Me.cmbSemester.Name = "cmbSemester"
        Me.cmbSemester.Size = New System.Drawing.Size(295, 25)
        Me.cmbSemester.TabIndex = 8
        '
        'lblSemester
        '
        Me.lblSemester.AutoSize = True
        Me.lblSemester.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSemester.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblSemester.Location = New System.Drawing.Point(15, 290)
        Me.lblSemester.Name = "lblSemester"
        Me.lblSemester.Size = New System.Drawing.Size(129, 15)
        Me.lblSemester.TabIndex = 7
        Me.lblSemester.Text = "Semester / Tahun Ajaran"
        '
        'cmbMatkul
        '
        Me.cmbMatkul.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMatkul.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbMatkul.FormattingEnabled = True
        Me.cmbMatkul.Items.AddRange(New Object() {"Pemrograman Visual", "Basis Data Lanjut", "Jaringan Komputer", "Sistem Keamanan Siber", "Kecerdasan Buatan"})
        Me.cmbMatkul.Location = New System.Drawing.Point(15, 235)
        Me.cmbMatkul.Name = "cmbMatkul"
        Me.cmbMatkul.Size = New System.Drawing.Size(295, 25)
        Me.cmbMatkul.TabIndex = 6
        '
        'lblMatkul
        '
        Me.lblMatkul.AutoSize = True
        Me.lblMatkul.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblMatkul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblMatkul.Location = New System.Drawing.Point(15, 215)
        Me.lblMatkul.Name = "lblMatkul"
        Me.lblMatkul.Size = New System.Drawing.Size(72, 15)
        Me.lblMatkul.TabIndex = 5
        Me.lblMatkul.Text = "Mata Kuliah"
        '
        'cmbDosen
        '
        Me.cmbDosen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDosen.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbDosen.FormattingEnabled = True
        Me.cmbDosen.Items.AddRange(New Object() {"Dr. Ir. Hendra, M.Kom.", "Siti Rahmawati, S.T., M.T.", "Agus Setiawan, M.Cs.", "Dewi Lestari, M.Kom.", "Bambang Supriyadi, M.T."})
        Me.cmbDosen.Location = New System.Drawing.Point(15, 160)
        Me.cmbDosen.Name = "cmbDosen"
        Me.cmbDosen.Size = New System.Drawing.Size(295, 25)
        Me.cmbDosen.TabIndex = 4
        '
        'lblDosen
        '
        Me.lblDosen.AutoSize = True
        Me.lblDosen.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDosen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblDosen.Location = New System.Drawing.Point(15, 140)
        Me.lblDosen.Name = "lblDosen"
        Me.lblDosen.Size = New System.Drawing.Size(76, 15)
        Me.lblDosen.TabIndex = 3
        Me.lblDosen.Text = "Nama Dosen"
        '
        'cmbKelas
        '
        Me.cmbKelas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKelas.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbKelas.FormattingEnabled = True
        Me.cmbKelas.Items.AddRange(New Object() {"TI-3A", "TI-3B", "TI-3C", "TMJ-3A", "TMJ-3B", "TMD-3A", "TMD-3B", "RKS-3A", "RKS-3B"})
        Me.cmbKelas.Location = New System.Drawing.Point(15, 85)
        Me.cmbKelas.Name = "cmbKelas"
        Me.cmbKelas.Size = New System.Drawing.Size(295, 25)
        Me.cmbKelas.TabIndex = 2
        '
        'lblKelas
        '
        Me.lblKelas.AutoSize = True
        Me.lblKelas.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKelas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblKelas.Location = New System.Drawing.Point(15, 65)
        Me.lblKelas.Name = "lblKelas"
        Me.lblKelas.Size = New System.Drawing.Size(35, 15)
        Me.lblKelas.TabIndex = 1
        Me.lblKelas.Text = "Kelas"
        '
        'lblInputTitle
        '
        Me.lblInputTitle.AutoSize = True
        Me.lblInputTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblInputTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblInputTitle.Location = New System.Drawing.Point(14, 15)
        Me.lblInputTitle.Name = "lblInputTitle"
        Me.lblInputTitle.Size = New System.Drawing.Size(182, 21)
        Me.lblInputTitle.TabIndex = 0
        Me.lblInputTitle.Text = "📝 Form Pembuatan EDOM"
        '
        'panelTabelCard
        '
        Me.panelTabelCard.BackColor = System.Drawing.Color.White
        Me.panelTabelCard.Controls.Add(Me.dgvEdom)
        Me.panelTabelCard.Controls.Add(Me.panelTabelHeader)
        Me.panelTabelCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelTabelCard.Location = New System.Drawing.Point(370, 15)
        Me.panelTabelCard.Name = "panelTabelCard"
        Me.panelTabelCard.Padding = New System.Windows.Forms.Padding(15)
        Me.panelTabelCard.Size = New System.Drawing.Size(585, 570)
        Me.panelTabelCard.TabIndex = 1
        '
        'dgvEdom
        '
        Me.dgvEdom.AllowUserToAddRows = False
        Me.dgvEdom.AllowUserToDeleteRows = False
        Me.dgvEdom.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEdom.BackgroundColor = System.Drawing.Color.White
        Me.dgvEdom.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvEdom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEdom.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colKelasEdom, Me.colDosenEdom, Me.colMatkulEdom, Me.colSemesterEdom, Me.colStatusEdom})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvEdom.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvEdom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEdom.Location = New System.Drawing.Point(15, 60)
        Me.dgvEdom.Name = "dgvEdom"
        Me.dgvEdom.ReadOnly = True
        Me.dgvEdom.RowHeadersVisible = False
        Me.dgvEdom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEdom.Size = New System.Drawing.Size(555, 495)
        Me.dgvEdom.TabIndex = 1
        '
        'colId
        '
        Me.colId.FillWeight = 40.0!
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        '
        'colKelasEdom
        '
        Me.colKelasEdom.FillWeight = 60.0!
        Me.colKelasEdom.HeaderText = "Kelas"
        Me.colKelasEdom.Name = "colKelasEdom"
        Me.colKelasEdom.ReadOnly = True
        '
        'colDosenEdom
        '
        Me.colDosenEdom.FillWeight = 120.0!
        Me.colDosenEdom.HeaderText = "Dosen Pengampu"
        Me.colDosenEdom.Name = "colDosenEdom"
        Me.colDosenEdom.ReadOnly = True
        '
        'colMatkulEdom
        '
        Me.colMatkulEdom.FillWeight = 110.0!
        Me.colMatkulEdom.HeaderText = "Mata Kuliah"
        Me.colMatkulEdom.Name = "colMatkulEdom"
        Me.colMatkulEdom.ReadOnly = True
        '
        'colSemesterEdom
        '
        Me.colSemesterEdom.FillWeight = 85.0!
        Me.colSemesterEdom.HeaderText = "Semester"
        Me.colSemesterEdom.Name = "colSemesterEdom"
        Me.colSemesterEdom.ReadOnly = True
        '
        'colStatusEdom
        '
        Me.colStatusEdom.FillWeight = 65.0!
        Me.colStatusEdom.HeaderText = "Status"
        Me.colStatusEdom.Name = "colStatusEdom"
        Me.colStatusEdom.ReadOnly = True
        '
        'panelTabelHeader
        '
        Me.panelTabelHeader.Controls.Add(Me.lblTabelEdomTitle)
        Me.panelTabelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTabelHeader.Location = New System.Drawing.Point(15, 15)
        Me.panelTabelHeader.Name = "panelTabelHeader"
        Me.panelTabelHeader.Size = New System.Drawing.Size(555, 45)
        Me.panelTabelHeader.TabIndex = 0
        '
        'lblTabelEdomTitle
        '
        Me.lblTabelEdomTitle.AutoSize = True
        Me.lblTabelEdomTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblTabelEdomTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTabelEdomTitle.Location = New System.Drawing.Point(3, 11)
        Me.lblTabelEdomTitle.Name = "lblTabelEdomTitle"
        Me.lblTabelEdomTitle.Size = New System.Drawing.Size(225, 21)
        Me.lblTabelEdomTitle.TabIndex = 0
        Me.lblTabelEdomTitle.Text = "📊 Daftar Paket Kuisioner EDOM"
        '
        'FormAdminKelolaEdom
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(970, 600)
        Me.Controls.Add(Me.panelTabelCard)
        Me.Controls.Add(Me.panelInputCard)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminKelolaEdom"
        Me.Padding = New System.Windows.Forms.Padding(15, 15, 15, 15)
        Me.Text = "Kelola Data EDOM"
        Me.panelInputCard.ResumeLayout(False)
        Me.panelInputCard.PerformLayout()
        Me.panelTabelCard.ResumeLayout(False)
        CType(Me.dgvEdom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelHeader.ResumeLayout(False)
        Me.panelTabelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelInputCard As System.Windows.Forms.Panel
    Friend WithEvents lblInputTitle As System.Windows.Forms.Label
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
    Friend WithEvents lblAksesSectionTitle As System.Windows.Forms.Label
    Friend WithEvents lblStatusAksesInfo As System.Windows.Forms.Label
    Friend WithEvents btnBukaAkses As System.Windows.Forms.Button
    Friend WithEvents btnTutupAkses As System.Windows.Forms.Button
    Friend WithEvents panelTabelCard As System.Windows.Forms.Panel
    Friend WithEvents panelTabelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTabelEdomTitle As System.Windows.Forms.Label
    Friend WithEvents dgvEdom As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKelasEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDosenEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMatkulEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSemesterEdom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStatusEdom As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
