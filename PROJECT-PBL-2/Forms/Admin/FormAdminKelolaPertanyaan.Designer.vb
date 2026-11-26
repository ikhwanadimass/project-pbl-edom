<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAdminKelolaPertanyaan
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
        Me.lblInfoStatus = New System.Windows.Forms.Label()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.lblTeksHint = New System.Windows.Forms.Label()
        Me.txtTeksPertanyaan = New System.Windows.Forms.TextBox()
        Me.lblTeksPertanyaan = New System.Windows.Forms.Label()
        Me.cmbKompetensi = New System.Windows.Forms.ComboBox()
        Me.lblKompetensi = New System.Windows.Forms.Label()
        Me.lblFormPertanyaanTitle = New System.Windows.Forms.Label()
        Me.panelSpacer = New System.Windows.Forms.Panel()
        Me.panelTabelCard = New System.Windows.Forms.Panel()
        Me.dgvPertanyaan = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKompKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKompetensi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTeks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.panelTabelHeader = New System.Windows.Forms.Panel()
        Me.txtCariPertanyaan = New System.Windows.Forms.TextBox()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.cmbFilterKompetensi = New System.Windows.Forms.ComboBox()
        Me.lblFilterKomp = New System.Windows.Forms.Label()
        Me.lblJumlahPertanyaan = New System.Windows.Forms.Label()
        Me.lblTabelTitle = New System.Windows.Forms.Label()
        Me.panelInputCard.SuspendLayout()
        Me.panelTabelCard.SuspendLayout()
        CType(Me.dgvPertanyaan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelInputCard
        '
        Me.panelInputCard.AutoScroll = True
        Me.panelInputCard.BackColor = System.Drawing.Color.White
        Me.panelInputCard.Controls.Add(Me.lblInfoStatus)
        Me.panelInputCard.Controls.Add(Me.btnReset)
        Me.panelInputCard.Controls.Add(Me.btnHapus)
        Me.panelInputCard.Controls.Add(Me.btnUbah)
        Me.panelInputCard.Controls.Add(Me.btnTambah)
        Me.panelInputCard.Controls.Add(Me.lblTeksHint)
        Me.panelInputCard.Controls.Add(Me.txtTeksPertanyaan)
        Me.panelInputCard.Controls.Add(Me.lblTeksPertanyaan)
        Me.panelInputCard.Controls.Add(Me.cmbKompetensi)
        Me.panelInputCard.Controls.Add(Me.lblKompetensi)
        Me.panelInputCard.Controls.Add(Me.lblFormPertanyaanTitle)
        Me.panelInputCard.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelInputCard.Location = New System.Drawing.Point(15, 15)
        Me.panelInputCard.Name = "panelInputCard"
        Me.panelInputCard.Padding = New System.Windows.Forms.Padding(15)
        Me.panelInputCard.Size = New System.Drawing.Size(365, 570)
        Me.panelInputCard.TabIndex = 0
        '
        'lblFormPertanyaanTitle
        '
        Me.lblFormPertanyaanTitle.AutoSize = True
        Me.lblFormPertanyaanTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblFormPertanyaanTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblFormPertanyaanTitle.Location = New System.Drawing.Point(14, 18)
        Me.lblFormPertanyaanTitle.Name = "lblFormPertanyaanTitle"
        Me.lblFormPertanyaanTitle.Size = New System.Drawing.Size(172, 21)
        Me.lblFormPertanyaanTitle.TabIndex = 0
        Me.lblFormPertanyaanTitle.Text = "📝 Tambah Pertanyaan"
        '
        'lblKompetensi
        '
        Me.lblKompetensi.AutoSize = True
        Me.lblKompetensi.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKompetensi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblKompetensi.Location = New System.Drawing.Point(15, 58)
        Me.lblKompetensi.Name = "lblKompetensi"
        Me.lblKompetensi.Size = New System.Drawing.Size(124, 15)
        Me.lblKompetensi.TabIndex = 1
        Me.lblKompetensi.Text = "Kategori Kompetensi"
        '
        'cmbKompetensi
        '
        Me.cmbKompetensi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKompetensi.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbKompetensi.FormattingEnabled = True
        Me.cmbKompetensi.Location = New System.Drawing.Point(15, 80)
        Me.cmbKompetensi.Name = "cmbKompetensi"
        Me.cmbKompetensi.Size = New System.Drawing.Size(330, 25)
        Me.cmbKompetensi.TabIndex = 2
        '
        'lblTeksPertanyaan
        '
        Me.lblTeksPertanyaan.AutoSize = True
        Me.lblTeksPertanyaan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTeksPertanyaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblTeksPertanyaan.Location = New System.Drawing.Point(15, 122)
        Me.lblTeksPertanyaan.Name = "lblTeksPertanyaan"
        Me.lblTeksPertanyaan.Size = New System.Drawing.Size(100, 15)
        Me.lblTeksPertanyaan.TabIndex = 3
        Me.lblTeksPertanyaan.Text = "Teks Pertanyaan"
        '
        'txtTeksPertanyaan
        '
        Me.txtTeksPertanyaan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTeksPertanyaan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtTeksPertanyaan.Location = New System.Drawing.Point(15, 144)
        Me.txtTeksPertanyaan.MaxLength = 1000
        Me.txtTeksPertanyaan.Multiline = True
        Me.txtTeksPertanyaan.Name = "txtTeksPertanyaan"
        Me.txtTeksPertanyaan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtTeksPertanyaan.Size = New System.Drawing.Size(330, 150)
        Me.txtTeksPertanyaan.TabIndex = 4
        '
        'lblTeksHint
        '
        Me.lblTeksHint.AutoSize = True
        Me.lblTeksHint.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblTeksHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblTeksHint.Location = New System.Drawing.Point(15, 300)
        Me.lblTeksHint.Name = "lblTeksHint"
        Me.lblTeksHint.Size = New System.Drawing.Size(218, 13)
        Me.lblTeksHint.TabIndex = 5
        Me.lblTeksHint.Text = "Minimal 5 karakter, maksimal 1000 karakter."
        '
        'btnTambah
        '
        Me.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambah.FlatAppearance.BorderSize = 0
        Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambah.Location = New System.Drawing.Point(15, 330)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(161, 36)
        Me.btnTambah.TabIndex = 6
        Me.btnTambah.Text = "+ Tambah"
        Me.btnTambah.UseVisualStyleBackColor = False
        '
        'btnUbah
        '
        Me.btnUbah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUbah.Enabled = False
        Me.btnUbah.FlatAppearance.BorderSize = 0
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUbah.Location = New System.Drawing.Point(184, 330)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(161, 36)
        Me.btnUbah.TabIndex = 7
        Me.btnUbah.Text = "Simpan Edit"
        Me.btnUbah.UseVisualStyleBackColor = False
        '
        'btnHapus
        '
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.Enabled = False
        Me.btnHapus.FlatAppearance.BorderSize = 1
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.Location = New System.Drawing.Point(15, 376)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(161, 34)
        Me.btnHapus.TabIndex = 8
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.FlatAppearance.BorderSize = 1
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnReset.Location = New System.Drawing.Point(184, 376)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(161, 34)
        Me.btnReset.TabIndex = 9
        Me.btnReset.Text = "Bersihkan"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'lblInfoStatus
        '
        Me.lblInfoStatus.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblInfoStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblInfoStatus.Location = New System.Drawing.Point(15, 426)
        Me.lblInfoStatus.Name = "lblInfoStatus"
        Me.lblInfoStatus.Size = New System.Drawing.Size(330, 48)
        Me.lblInfoStatus.TabIndex = 10
        Me.lblInfoStatus.Text = ""
        '
        'panelSpacer
        '
        Me.panelSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panelSpacer.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelSpacer.Location = New System.Drawing.Point(380, 15)
        Me.panelSpacer.Name = "panelSpacer"
        Me.panelSpacer.Size = New System.Drawing.Size(15, 570)
        Me.panelSpacer.TabIndex = 1
        '
        'panelTabelCard
        '
        Me.panelTabelCard.BackColor = System.Drawing.Color.White
        Me.panelTabelCard.Controls.Add(Me.dgvPertanyaan)
        Me.panelTabelCard.Controls.Add(Me.panelTabelHeader)
        Me.panelTabelCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelTabelCard.Location = New System.Drawing.Point(395, 15)
        Me.panelTabelCard.Name = "panelTabelCard"
        Me.panelTabelCard.Padding = New System.Windows.Forms.Padding(15)
        Me.panelTabelCard.Size = New System.Drawing.Size(560, 570)
        Me.panelTabelCard.TabIndex = 2
        '
        'panelTabelHeader
        '
        Me.panelTabelHeader.Controls.Add(Me.txtCariPertanyaan)
        Me.panelTabelHeader.Controls.Add(Me.lblCari)
        Me.panelTabelHeader.Controls.Add(Me.cmbFilterKompetensi)
        Me.panelTabelHeader.Controls.Add(Me.lblFilterKomp)
        Me.panelTabelHeader.Controls.Add(Me.lblJumlahPertanyaan)
        Me.panelTabelHeader.Controls.Add(Me.lblTabelTitle)
        Me.panelTabelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTabelHeader.Location = New System.Drawing.Point(15, 15)
        Me.panelTabelHeader.Name = "panelTabelHeader"
        Me.panelTabelHeader.Size = New System.Drawing.Size(530, 82)
        Me.panelTabelHeader.TabIndex = 0
        '
        'lblTabelTitle
        '
        Me.lblTabelTitle.AutoSize = True
        Me.lblTabelTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblTabelTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTabelTitle.Location = New System.Drawing.Point(3, 6)
        Me.lblTabelTitle.Name = "lblTabelTitle"
        Me.lblTabelTitle.Size = New System.Drawing.Size(212, 21)
        Me.lblTabelTitle.TabIndex = 0
        Me.lblTabelTitle.Text = "📚 Daftar Pertanyaan EDOM"
        '
        'lblJumlahPertanyaan
        '
        Me.lblJumlahPertanyaan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJumlahPertanyaan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahPertanyaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblJumlahPertanyaan.Location = New System.Drawing.Point(326, 8)
        Me.lblJumlahPertanyaan.Name = "lblJumlahPertanyaan"
        Me.lblJumlahPertanyaan.Size = New System.Drawing.Size(200, 20)
        Me.lblJumlahPertanyaan.TabIndex = 1
        Me.lblJumlahPertanyaan.Text = "0 pertanyaan"
        Me.lblJumlahPertanyaan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblFilterKomp
        '
        Me.lblFilterKomp.AutoSize = True
        Me.lblFilterKomp.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFilterKomp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblFilterKomp.Location = New System.Drawing.Point(3, 47)
        Me.lblFilterKomp.Name = "lblFilterKomp"
        Me.lblFilterKomp.Size = New System.Drawing.Size(37, 15)
        Me.lblFilterKomp.TabIndex = 2
        Me.lblFilterKomp.Text = "Filter:"
        '
        'cmbFilterKompetensi
        '
        Me.cmbFilterKompetensi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterKompetensi.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterKompetensi.FormattingEnabled = True
        Me.cmbFilterKompetensi.Location = New System.Drawing.Point(46, 43)
        Me.cmbFilterKompetensi.Name = "cmbFilterKompetensi"
        Me.cmbFilterKompetensi.Size = New System.Drawing.Size(185, 23)
        Me.cmbFilterKompetensi.TabIndex = 3
        '
        'lblCari
        '
        Me.lblCari.AutoSize = True
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblCari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblCari.Location = New System.Drawing.Point(244, 47)
        Me.lblCari.Name = "lblCari"
        Me.lblCari.Size = New System.Drawing.Size(32, 15)
        Me.lblCari.TabIndex = 4
        Me.lblCari.Text = "Cari:"
        '
        'txtCariPertanyaan
        '
        Me.txtCariPertanyaan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariPertanyaan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariPertanyaan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariPertanyaan.Location = New System.Drawing.Point(282, 43)
        Me.txtCariPertanyaan.Name = "txtCariPertanyaan"
        Me.txtCariPertanyaan.Size = New System.Drawing.Size(244, 23)
        Me.txtCariPertanyaan.TabIndex = 5
        '
        'dgvPertanyaan
        '
        Me.dgvPertanyaan.AllowUserToAddRows = False
        Me.dgvPertanyaan.AllowUserToDeleteRows = False
        Me.dgvPertanyaan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPertanyaan.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvPertanyaan.BackgroundColor = System.Drawing.Color.White
        Me.dgvPertanyaan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvPertanyaan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPertanyaan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colKompKode, Me.colNo, Me.colKompetensi, Me.colTeks})
        Me.dgvPertanyaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPertanyaan.Location = New System.Drawing.Point(15, 97)
        Me.dgvPertanyaan.MultiSelect = False
        Me.dgvPertanyaan.Name = "dgvPertanyaan"
        Me.dgvPertanyaan.ReadOnly = True
        Me.dgvPertanyaan.RowHeadersVisible = False
        Me.dgvPertanyaan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPertanyaan.Size = New System.Drawing.Size(530, 458)
        Me.dgvPertanyaan.TabIndex = 1
        '
        'colId
        '
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        Me.colId.Visible = False
        '
        'colKompKode
        '
        Me.colKompKode.HeaderText = "Kode"
        Me.colKompKode.Name = "colKompKode"
        Me.colKompKode.ReadOnly = True
        Me.colKompKode.Visible = False
        '
        'colNo
        '
        Me.colNo.FillWeight = 8.0!
        Me.colNo.HeaderText = "No"
        Me.colNo.Name = "colNo"
        Me.colNo.ReadOnly = True
        '
        'colKompetensi
        '
        Me.colKompetensi.FillWeight = 22.0!
        Me.colKompetensi.HeaderText = "Kompetensi"
        Me.colKompetensi.Name = "colKompetensi"
        Me.colKompetensi.ReadOnly = True
        '
        'colTeks
        '
        Me.colTeks.FillWeight = 70.0!
        Me.colTeks.HeaderText = "Teks Pertanyaan"
        Me.colTeks.Name = "colTeks"
        Me.colTeks.ReadOnly = True
        '
        'FormAdminKelolaPertanyaan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(970, 600)
        Me.Controls.Add(Me.panelTabelCard)
        Me.Controls.Add(Me.panelSpacer)
        Me.Controls.Add(Me.panelInputCard)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormAdminKelolaPertanyaan"
        Me.Padding = New System.Windows.Forms.Padding(15, 15, 15, 15)
        Me.Text = "Kelola Pertanyaan EDOM"
        Me.panelInputCard.ResumeLayout(False)
        Me.panelInputCard.PerformLayout()
        Me.panelTabelCard.ResumeLayout(False)
        CType(Me.dgvPertanyaan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelHeader.ResumeLayout(False)
        Me.panelTabelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelInputCard As System.Windows.Forms.Panel
    Friend WithEvents lblFormPertanyaanTitle As System.Windows.Forms.Label
    Friend WithEvents lblKompetensi As System.Windows.Forms.Label
    Friend WithEvents cmbKompetensi As System.Windows.Forms.ComboBox
    Friend WithEvents lblTeksPertanyaan As System.Windows.Forms.Label
    Friend WithEvents txtTeksPertanyaan As System.Windows.Forms.TextBox
    Friend WithEvents lblTeksHint As System.Windows.Forms.Label
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents lblInfoStatus As System.Windows.Forms.Label
    Friend WithEvents panelSpacer As System.Windows.Forms.Panel
    Friend WithEvents panelTabelCard As System.Windows.Forms.Panel
    Friend WithEvents panelTabelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTabelTitle As System.Windows.Forms.Label
    Friend WithEvents lblJumlahPertanyaan As System.Windows.Forms.Label
    Friend WithEvents lblFilterKomp As System.Windows.Forms.Label
    Friend WithEvents cmbFilterKompetensi As System.Windows.Forms.ComboBox
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents txtCariPertanyaan As System.Windows.Forms.TextBox
    Friend WithEvents dgvPertanyaan As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKompKode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKompetensi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTeks As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
