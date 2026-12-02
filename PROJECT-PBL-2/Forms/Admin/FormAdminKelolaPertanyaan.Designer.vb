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
        Me.pnlInfoStatusBox = New System.Windows.Forms.Panel()
        Me.lblInfoStatus = New System.Windows.Forms.Label()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.lblTeksHint = New System.Windows.Forms.Label()
        Me.pnlInputTeks = New System.Windows.Forms.Panel()
        Me.txtTeksPertanyaan = New System.Windows.Forms.TextBox()
        Me.lblTeksPertanyaan = New System.Windows.Forms.Label()
        Me.cmbKompetensi = New System.Windows.Forms.ComboBox()
        Me.lblKompetensi = New System.Windows.Forms.Label()
        Me.lblFormSubtitle = New System.Windows.Forms.Label()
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
        Me.cmbFilterKompetensi = New System.Windows.Forms.ComboBox()
        Me.lblFilterKomp = New System.Windows.Forms.Label()
        Me.lblJumlahPertanyaan = New System.Windows.Forms.Label()
        Me.lblTabelTitle = New System.Windows.Forms.Label()
        Me.panelInputCard.SuspendLayout()
        Me.pnlInfoStatusBox.SuspendLayout()
        Me.pnlInputTeks.SuspendLayout()
        Me.panelTabelCard.SuspendLayout()
        CType(Me.dgvPertanyaan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelTabelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelInputCard
        '
        Me.panelInputCard.AutoScroll = True
        Me.panelInputCard.BackColor = System.Drawing.Color.White
        Me.panelInputCard.Controls.Add(Me.pnlInfoStatusBox)
        Me.panelInputCard.Controls.Add(Me.btnReset)
        Me.panelInputCard.Controls.Add(Me.btnHapus)
        Me.panelInputCard.Controls.Add(Me.btnUbah)
        Me.panelInputCard.Controls.Add(Me.btnTambah)
        Me.panelInputCard.Controls.Add(Me.lblTeksHint)
        Me.panelInputCard.Controls.Add(Me.pnlInputTeks)
        Me.panelInputCard.Controls.Add(Me.lblTeksPertanyaan)
        Me.panelInputCard.Controls.Add(Me.cmbKompetensi)
        Me.panelInputCard.Controls.Add(Me.lblKompetensi)
        Me.panelInputCard.Controls.Add(Me.lblFormSubtitle)
        Me.panelInputCard.Controls.Add(Me.lblFormPertanyaanTitle)
        Me.panelInputCard.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelInputCard.Location = New System.Drawing.Point(20, 18)
        Me.panelInputCard.Name = "panelInputCard"
        Me.panelInputCard.Padding = New System.Windows.Forms.Padding(18)
        Me.panelInputCard.Size = New System.Drawing.Size(368, 584)
        Me.panelInputCard.TabIndex = 0
        '
        'lblFormPertanyaanTitle
        '
        Me.lblFormPertanyaanTitle.AutoSize = True
        Me.lblFormPertanyaanTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormPertanyaanTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblFormPertanyaanTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblFormPertanyaanTitle.Name = "lblFormPertanyaanTitle"
        Me.lblFormPertanyaanTitle.Size = New System.Drawing.Size(156, 20)
        Me.lblFormPertanyaanTitle.TabIndex = 0
        Me.lblFormPertanyaanTitle.Text = "Tambah Pertanyaan"
        '
        'lblFormSubtitle
        '
        Me.lblFormSubtitle.AutoSize = True
        Me.lblFormSubtitle.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblFormSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblFormSubtitle.Location = New System.Drawing.Point(19, 38)
        Me.lblFormSubtitle.Name = "lblFormSubtitle"
        Me.lblFormSubtitle.Size = New System.Drawing.Size(260, 14)
        Me.lblFormSubtitle.TabIndex = 1
        Me.lblFormSubtitle.Text = "Butir penilaian pada Kuesioner aktif (skala 1–5)."
        '
        'lblKompetensi
        '
        Me.lblKompetensi.AutoSize = True
        Me.lblKompetensi.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblKompetensi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblKompetensi.Location = New System.Drawing.Point(18, 68)
        Me.lblKompetensi.Name = "lblKompetensi"
        Me.lblKompetensi.Size = New System.Drawing.Size(74, 15)
        Me.lblKompetensi.TabIndex = 2
        Me.lblKompetensi.Text = "Kompetensi"
        '
        'cmbKompetensi
        '
        Me.cmbKompetensi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKompetensi.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbKompetensi.FormattingEnabled = True
        Me.cmbKompetensi.Location = New System.Drawing.Point(18, 88)
        Me.cmbKompetensi.Name = "cmbKompetensi"
        Me.cmbKompetensi.Size = New System.Drawing.Size(330, 25)
        Me.cmbKompetensi.TabIndex = 3
        '
        'lblTeksPertanyaan
        '
        Me.lblTeksPertanyaan.AutoSize = True
        Me.lblTeksPertanyaan.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblTeksPertanyaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblTeksPertanyaan.Location = New System.Drawing.Point(18, 128)
        Me.lblTeksPertanyaan.Name = "lblTeksPertanyaan"
        Me.lblTeksPertanyaan.Size = New System.Drawing.Size(96, 15)
        Me.lblTeksPertanyaan.TabIndex = 4
        Me.lblTeksPertanyaan.Text = "Teks Pertanyaan"
        '
        'pnlInputTeks
        '
        Me.pnlInputTeks.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlInputTeks.Controls.Add(Me.txtTeksPertanyaan)
        Me.pnlInputTeks.Location = New System.Drawing.Point(18, 148)
        Me.pnlInputTeks.Name = "pnlInputTeks"
        Me.pnlInputTeks.Size = New System.Drawing.Size(330, 156)
        Me.pnlInputTeks.TabIndex = 5
        '
        'txtTeksPertanyaan
        '
        Me.txtTeksPertanyaan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTeksPertanyaan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtTeksPertanyaan.Location = New System.Drawing.Point(10, 8)
        Me.txtTeksPertanyaan.MaxLength = 1000
        Me.txtTeksPertanyaan.Multiline = True
        Me.txtTeksPertanyaan.Name = "txtTeksPertanyaan"
        Me.txtTeksPertanyaan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtTeksPertanyaan.Size = New System.Drawing.Size(310, 140)
        Me.txtTeksPertanyaan.TabIndex = 0
        '
        'lblTeksHint
        '
        Me.lblTeksHint.AutoSize = True
        Me.lblTeksHint.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblTeksHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblTeksHint.Location = New System.Drawing.Point(18, 310)
        Me.lblTeksHint.Name = "lblTeksHint"
        Me.lblTeksHint.Size = New System.Drawing.Size(222, 13)
        Me.lblTeksHint.TabIndex = 6
        Me.lblTeksHint.Text = "0 / 1000 karakter (minimal 5 karakter)."
        '
        'btnTambah
        '
        Me.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnTambah.Location = New System.Drawing.Point(18, 338)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(161, 38)
        Me.btnTambah.TabIndex = 7
        Me.btnTambah.Text = "Tambah"
        '
        'btnUbah
        '
        Me.btnUbah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUbah.Enabled = False
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnUbah.Location = New System.Drawing.Point(187, 338)
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.Size = New System.Drawing.Size(161, 38)
        Me.btnUbah.TabIndex = 8
        Me.btnUbah.Text = "Simpan Edit"
        '
        'btnHapus
        '
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.Enabled = False
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.Location = New System.Drawing.Point(18, 384)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(161, 34)
        Me.btnHapus.TabIndex = 9
        Me.btnHapus.Text = "Hapus"
        '
        'btnReset
        '
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.btnReset.Location = New System.Drawing.Point(187, 384)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(161, 34)
        Me.btnReset.TabIndex = 10
        Me.btnReset.Text = "Bersihkan"
        '
        'pnlInfoStatusBox
        '
        Me.pnlInfoStatusBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.pnlInfoStatusBox.Controls.Add(Me.lblInfoStatus)
        Me.pnlInfoStatusBox.Location = New System.Drawing.Point(18, 434)
        Me.pnlInfoStatusBox.Name = "pnlInfoStatusBox"
        Me.pnlInfoStatusBox.Padding = New System.Windows.Forms.Padding(12, 10, 12, 10)
        Me.pnlInfoStatusBox.Size = New System.Drawing.Size(330, 62)
        Me.pnlInfoStatusBox.TabIndex = 11
        '
        'lblInfoStatus
        '
        Me.lblInfoStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblInfoStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblInfoStatus.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblInfoStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblInfoStatus.Location = New System.Drawing.Point(12, 10)
        Me.lblInfoStatus.Name = "lblInfoStatus"
        Me.lblInfoStatus.Size = New System.Drawing.Size(306, 42)
        Me.lblInfoStatus.TabIndex = 0
        Me.lblInfoStatus.Text = "Klik baris pada tabel untuk mengubah atau menghapus Pertanyaan."
        '
        'panelSpacer
        '
        Me.panelSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panelSpacer.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelSpacer.Location = New System.Drawing.Point(388, 18)
        Me.panelSpacer.Name = "panelSpacer"
        Me.panelSpacer.Size = New System.Drawing.Size(16, 584)
        Me.panelSpacer.TabIndex = 1
        '
        'panelTabelCard
        '
        Me.panelTabelCard.BackColor = System.Drawing.Color.White
        Me.panelTabelCard.Controls.Add(Me.dgvPertanyaan)
        Me.panelTabelCard.Controls.Add(Me.panelTabelHeader)
        Me.panelTabelCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelTabelCard.Location = New System.Drawing.Point(404, 18)
        Me.panelTabelCard.Name = "panelTabelCard"
        Me.panelTabelCard.Padding = New System.Windows.Forms.Padding(18, 16, 18, 16)
        Me.panelTabelCard.Size = New System.Drawing.Size(552, 584)
        Me.panelTabelCard.TabIndex = 2
        '
        'panelTabelHeader
        '
        Me.panelTabelHeader.Controls.Add(Me.txtCariPertanyaan)
        Me.panelTabelHeader.Controls.Add(Me.cmbFilterKompetensi)
        Me.panelTabelHeader.Controls.Add(Me.lblFilterKomp)
        Me.panelTabelHeader.Controls.Add(Me.lblJumlahPertanyaan)
        Me.panelTabelHeader.Controls.Add(Me.lblTabelTitle)
        Me.panelTabelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTabelHeader.Location = New System.Drawing.Point(18, 16)
        Me.panelTabelHeader.Name = "panelTabelHeader"
        Me.panelTabelHeader.Size = New System.Drawing.Size(516, 86)
        Me.panelTabelHeader.TabIndex = 0
        '
        'lblTabelTitle
        '
        Me.lblTabelTitle.AutoSize = True
        Me.lblTabelTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTabelTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTabelTitle.Location = New System.Drawing.Point(0, 4)
        Me.lblTabelTitle.Name = "lblTabelTitle"
        Me.lblTabelTitle.Size = New System.Drawing.Size(202, 20)
        Me.lblTabelTitle.TabIndex = 0
        Me.lblTabelTitle.Text = "Daftar Pertanyaan Kuesioner"
        '
        'lblJumlahPertanyaan
        '
        Me.lblJumlahPertanyaan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJumlahPertanyaan.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahPertanyaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblJumlahPertanyaan.Location = New System.Drawing.Point(312, 4)
        Me.lblJumlahPertanyaan.Name = "lblJumlahPertanyaan"
        Me.lblJumlahPertanyaan.Size = New System.Drawing.Size(204, 22)
        Me.lblJumlahPertanyaan.TabIndex = 1
        Me.lblJumlahPertanyaan.Text = "0 Pertanyaan"
        Me.lblJumlahPertanyaan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblFilterKomp
        '
        Me.lblFilterKomp.AutoSize = True
        Me.lblFilterKomp.Font = New System.Drawing.Font("Segoe UI Semibold", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblFilterKomp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblFilterKomp.Location = New System.Drawing.Point(0, 50)
        Me.lblFilterKomp.Name = "lblFilterKomp"
        Me.lblFilterKomp.Size = New System.Drawing.Size(76, 15)
        Me.lblFilterKomp.TabIndex = 2
        Me.lblFilterKomp.Text = "Kompetensi:"
        '
        'cmbFilterKompetensi
        '
        Me.cmbFilterKompetensi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterKompetensi.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterKompetensi.FormattingEnabled = True
        Me.cmbFilterKompetensi.Location = New System.Drawing.Point(82, 46)
        Me.cmbFilterKompetensi.Name = "cmbFilterKompetensi"
        Me.cmbFilterKompetensi.Size = New System.Drawing.Size(184, 23)
        Me.cmbFilterKompetensi.TabIndex = 3
        '
        'txtCariPertanyaan
        '
        Me.txtCariPertanyaan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariPertanyaan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariPertanyaan.Location = New System.Drawing.Point(278, 45)
        Me.txtCariPertanyaan.Name = "txtCariPertanyaan"
        Me.txtCariPertanyaan.Size = New System.Drawing.Size(238, 24)
        Me.txtCariPertanyaan.TabIndex = 4
        '
        'dgvPertanyaan
        '
        Me.dgvPertanyaan.AllowUserToAddRows = False
        Me.dgvPertanyaan.AllowUserToDeleteRows = False
        Me.dgvPertanyaan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPertanyaan.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvPertanyaan.BackgroundColor = System.Drawing.Color.White
        Me.dgvPertanyaan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvPertanyaan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvPertanyaan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colKompKode, Me.colNo, Me.colKompetensi, Me.colTeks})
        Me.dgvPertanyaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPertanyaan.Location = New System.Drawing.Point(18, 102)
        Me.dgvPertanyaan.MultiSelect = False
        Me.dgvPertanyaan.Name = "dgvPertanyaan"
        Me.dgvPertanyaan.ReadOnly = True
        Me.dgvPertanyaan.RowHeadersVisible = False
        Me.dgvPertanyaan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPertanyaan.Size = New System.Drawing.Size(516, 466)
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
        Me.colNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.colNo.HeaderText = "No"
        Me.colNo.MinimumWidth = 52
        Me.colNo.Name = "colNo"
        Me.colNo.ReadOnly = True
        Me.colNo.Width = 54
        '
        'colKompetensi
        '
        Me.colKompetensi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.colKompetensi.HeaderText = "Kompetensi"
        Me.colKompetensi.MinimumWidth = 122
        Me.colKompetensi.Name = "colKompetensi"
        Me.colKompetensi.ReadOnly = True
        Me.colKompetensi.Width = 126
        '
        'colTeks
        '
        Me.colTeks.FillWeight = 100.0!
        Me.colTeks.HeaderText = "Teks Pertanyaan"
        Me.colTeks.Name = "colTeks"
        Me.colTeks.ReadOnly = True
        '
        'FormAdminKelolaPertanyaan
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
        Me.Name = "FormAdminKelolaPertanyaan"
        Me.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.Text = "Kelola Pertanyaan Kuesioner"
        Me.panelInputCard.ResumeLayout(False)
        Me.panelInputCard.PerformLayout()
        Me.pnlInfoStatusBox.ResumeLayout(False)
        Me.pnlInputTeks.ResumeLayout(False)
        Me.pnlInputTeks.PerformLayout()
        Me.panelTabelCard.ResumeLayout(False)
        CType(Me.dgvPertanyaan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelTabelHeader.ResumeLayout(False)
        Me.panelTabelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelInputCard As System.Windows.Forms.Panel
    Friend WithEvents lblFormPertanyaanTitle As System.Windows.Forms.Label
    Friend WithEvents lblFormSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblKompetensi As System.Windows.Forms.Label
    Friend WithEvents cmbKompetensi As System.Windows.Forms.ComboBox
    Friend WithEvents lblTeksPertanyaan As System.Windows.Forms.Label
    Friend WithEvents pnlInputTeks As System.Windows.Forms.Panel
    Friend WithEvents txtTeksPertanyaan As System.Windows.Forms.TextBox
    Friend WithEvents lblTeksHint As System.Windows.Forms.Label
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents btnUbah As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents pnlInfoStatusBox As System.Windows.Forms.Panel
    Friend WithEvents lblInfoStatus As System.Windows.Forms.Label
    Friend WithEvents panelSpacer As System.Windows.Forms.Panel
    Friend WithEvents panelTabelCard As System.Windows.Forms.Panel
    Friend WithEvents panelTabelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTabelTitle As System.Windows.Forms.Label
    Friend WithEvents lblJumlahPertanyaan As System.Windows.Forms.Label
    Friend WithEvents lblFilterKomp As System.Windows.Forms.Label
    Friend WithEvents cmbFilterKompetensi As System.Windows.Forms.ComboBox
    Friend WithEvents txtCariPertanyaan As System.Windows.Forms.TextBox
    Friend WithEvents dgvPertanyaan As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKompKode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKompetensi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTeks As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
