<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HalamanDosen
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlTopHeader = New System.Windows.Forms.Panel()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.cmbSemester = New System.Windows.Forms.ComboBox()
        Me.lblSemester = New System.Windows.Forms.Label()
        Me.lblNamaDosen = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.tblWorkspace = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlMatkulCard = New System.Windows.Forms.Panel()
        Me.dgvHasil = New System.Windows.Forms.DataGridView()
        Me.colNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMatkul = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colResponden = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSkor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKlaster = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDerajat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlMatkulHeader = New System.Windows.Forms.Panel()
        Me.lblMatkulSub = New System.Windows.Forms.Label()
        Me.lblMatkulTitle = New System.Windows.Forms.Label()
        Me.pnlRightColumn = New System.Windows.Forms.Panel()
        Me.pnlKompetensiCard = New System.Windows.Forms.Panel()
        Me.pnlKompetensiList = New System.Windows.Forms.Panel()
        Me.lblKompSub = New System.Windows.Forms.Label()
        Me.lblKompTitle = New System.Windows.Forms.Label()
        Me.pnlRightSpacer = New System.Windows.Forms.Panel()
        Me.pnlRingkasanCard = New System.Windows.Forms.Panel()
        Me.lblDerajatTotal = New System.Windows.Forms.Label()
        Me.lblSkalaTotal = New System.Windows.Forms.Label()
        Me.lblSkalaSuffix = New System.Windows.Forms.Label()
        Me.lblSkorTotal = New System.Windows.Forms.Label()
        Me.lblKetTotal = New System.Windows.Forms.Label()
        Me.pnlTopHeader.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.tblWorkspace.SuspendLayout()
        Me.pnlMatkulCard.SuspendLayout()
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlMatkulHeader.SuspendLayout()
        Me.pnlRightColumn.SuspendLayout()
        Me.pnlKompetensiCard.SuspendLayout()
        Me.pnlRingkasanCard.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTopHeader
        '
        Me.pnlTopHeader.BackColor = System.Drawing.Color.White
        Me.pnlTopHeader.Controls.Add(Me.btnKeluar)
        Me.pnlTopHeader.Controls.Add(Me.cmbSemester)
        Me.pnlTopHeader.Controls.Add(Me.lblSemester)
        Me.pnlTopHeader.Controls.Add(Me.lblNamaDosen)
        Me.pnlTopHeader.Controls.Add(Me.lblJudul)
        Me.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlTopHeader.Name = "pnlTopHeader"
        Me.pnlTopHeader.Size = New System.Drawing.Size(1220, 74)
        Me.pnlTopHeader.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(24, 14)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(198, 25)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Hasil Evaluasi Dosen"
        '
        'lblNamaDosen
        '
        Me.lblNamaDosen.AutoSize = True
        Me.lblNamaDosen.Font = New System.Drawing.Font("Segoe UI", 8.75!)
        Me.lblNamaDosen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblNamaDosen.Location = New System.Drawing.Point(25, 42)
        Me.lblNamaDosen.Name = "lblNamaDosen"
        Me.lblNamaDosen.Size = New System.Drawing.Size(102, 15)
        Me.lblNamaDosen.TabIndex = 1
        Me.lblNamaDosen.Text = "Dosen: -"
        '
        'lblSemester
        '
        Me.lblSemester.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSemester.AutoSize = True
        Me.lblSemester.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblSemester.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblSemester.Location = New System.Drawing.Point(746, 29)
        Me.lblSemester.Name = "lblSemester"
        Me.lblSemester.Size = New System.Drawing.Size(88, 15)
        Me.lblSemester.TabIndex = 2
        Me.lblSemester.Text = "Periode EDOM:"
        '
        'cmbSemester
        '
        Me.cmbSemester.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSemester.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbSemester.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbSemester.FormattingEnabled = True
        Me.cmbSemester.Location = New System.Drawing.Point(842, 24)
        Me.cmbSemester.Name = "cmbSemester"
        Me.cmbSemester.Size = New System.Drawing.Size(230, 25)
        Me.cmbSemester.TabIndex = 3
        '
        'btnKeluar
        '
        Me.btnKeluar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKeluar.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnKeluar.Location = New System.Drawing.Point(1088, 19)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(108, 36)
        Me.btnKeluar.TabIndex = 4
        Me.btnKeluar.Text = "Keluar"
        '
        'pnlBody
        '
        Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlBody.Controls.Add(Me.tblWorkspace)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 74)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Padding = New System.Windows.Forms.Padding(24, 20, 24, 20)
        Me.pnlBody.Size = New System.Drawing.Size(1220, 646)
        Me.pnlBody.TabIndex = 1
        '
        'tblWorkspace
        '
        Me.tblWorkspace.ColumnCount = 2
        Me.tblWorkspace.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.0!))
        Me.tblWorkspace.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.0!))
        Me.tblWorkspace.Controls.Add(Me.pnlMatkulCard, 0, 0)
        Me.tblWorkspace.Controls.Add(Me.pnlRightColumn, 1, 0)
        Me.tblWorkspace.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblWorkspace.Location = New System.Drawing.Point(24, 20)
        Me.tblWorkspace.Name = "tblWorkspace"
        Me.tblWorkspace.RowCount = 1
        Me.tblWorkspace.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblWorkspace.Size = New System.Drawing.Size(1172, 606)
        Me.tblWorkspace.TabIndex = 0
        '
        'pnlMatkulCard
        '
        Me.pnlMatkulCard.BackColor = System.Drawing.Color.White
        Me.pnlMatkulCard.Controls.Add(Me.dgvHasil)
        Me.pnlMatkulCard.Controls.Add(Me.pnlMatkulHeader)
        Me.pnlMatkulCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMatkulCard.Location = New System.Drawing.Point(0, 0)
        Me.pnlMatkulCard.Margin = New System.Windows.Forms.Padding(0, 0, 16, 0)
        Me.pnlMatkulCard.Name = "pnlMatkulCard"
        Me.pnlMatkulCard.Padding = New System.Windows.Forms.Padding(18, 16, 18, 16)
        Me.pnlMatkulCard.Size = New System.Drawing.Size(663, 606)
        Me.pnlMatkulCard.TabIndex = 0
        '
        'pnlMatkulHeader
        '
        Me.pnlMatkulHeader.Controls.Add(Me.lblMatkulSub)
        Me.pnlMatkulHeader.Controls.Add(Me.lblMatkulTitle)
        Me.pnlMatkulHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlMatkulHeader.Location = New System.Drawing.Point(18, 16)
        Me.pnlMatkulHeader.Name = "pnlMatkulHeader"
        Me.pnlMatkulHeader.Size = New System.Drawing.Size(627, 50)
        Me.pnlMatkulHeader.TabIndex = 0
        '
        'lblMatkulTitle
        '
        Me.lblMatkulTitle.AutoSize = True
        Me.lblMatkulTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblMatkulTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblMatkulTitle.Location = New System.Drawing.Point(0, 2)
        Me.lblMatkulTitle.Name = "lblMatkulTitle"
        Me.lblMatkulTitle.Size = New System.Drawing.Size(218, 20)
        Me.lblMatkulTitle.TabIndex = 0
        Me.lblMatkulTitle.Text = "Hasil Evaluasi per Mata Kuliah"
        '
        'lblMatkulSub
        '
        Me.lblMatkulSub.AutoSize = True
        Me.lblMatkulSub.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblMatkulSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblMatkulSub.Location = New System.Drawing.Point(1, 24)
        Me.lblMatkulSub.Name = "lblMatkulSub"
        Me.lblMatkulSub.Size = New System.Drawing.Size(266, 14)
        Me.lblMatkulSub.TabIndex = 1
        Me.lblMatkulSub.Text = "Rincian partisipasi Mahasiswa, skor, klaster, dan derajat keanggotaan per Kelas."
        '
        'dgvHasil
        '
        Me.dgvHasil.AllowUserToAddRows = False
        Me.dgvHasil.AllowUserToDeleteRows = False
        Me.dgvHasil.AllowUserToResizeRows = False
        Me.dgvHasil.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvHasil.BackgroundColor = System.Drawing.Color.White
        Me.dgvHasil.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvHasil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvHasil.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNo, Me.colMatkul, Me.colKelas, Me.colResponden, Me.colSkor, Me.colKlaster, Me.colDerajat})
        Me.dgvHasil.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvHasil.Location = New System.Drawing.Point(18, 66)
        Me.dgvHasil.MultiSelect = False
        Me.dgvHasil.Name = "dgvHasil"
        Me.dgvHasil.ReadOnly = True
        Me.dgvHasil.RowHeadersVisible = False
        Me.dgvHasil.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvHasil.Size = New System.Drawing.Size(627, 524)
        Me.dgvHasil.TabIndex = 1
        '
        'colNo
        '
        Me.colNo.FillWeight = 24.0!
        Me.colNo.HeaderText = "No"
        Me.colNo.Name = "colNo"
        Me.colNo.ReadOnly = True
        '
        'colMatkul
        '
        Me.colMatkul.FillWeight = 104.0!
        Me.colMatkul.HeaderText = "Mata Kuliah"
        Me.colMatkul.Name = "colMatkul"
        Me.colMatkul.ReadOnly = True
        '
        'colKelas
        '
        Me.colKelas.FillWeight = 44.0!
        Me.colKelas.HeaderText = "Kelas"
        Me.colKelas.Name = "colKelas"
        Me.colKelas.ReadOnly = True
        '
        'colResponden
        '
        Me.colResponden.FillWeight = 54.0!
        Me.colResponden.HeaderText = "Partisipasi"
        Me.colResponden.Name = "colResponden"
        Me.colResponden.ReadOnly = True
        '
        'colSkor
        '
        Me.colSkor.FillWeight = 44.0!
        Me.colSkor.HeaderText = "Skor"
        Me.colSkor.Name = "colSkor"
        Me.colSkor.ReadOnly = True
        '
        'colKlaster
        '
        Me.colKlaster.FillWeight = 58.0!
        Me.colKlaster.HeaderText = "Klaster"
        Me.colKlaster.Name = "colKlaster"
        Me.colKlaster.ReadOnly = True
        '
        'colDerajat
        '
        Me.colDerajat.FillWeight = 132.0!
        Me.colDerajat.HeaderText = "Derajat (μ)"
        Me.colDerajat.Name = "colDerajat"
        Me.colDerajat.ReadOnly = True
        '
        'pnlRightColumn
        '
        Me.pnlRightColumn.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRightColumn.Controls.Add(Me.pnlKompetensiCard)
        Me.pnlRightColumn.Controls.Add(Me.pnlRightSpacer)
        Me.pnlRightColumn.Controls.Add(Me.pnlRingkasanCard)
        Me.pnlRightColumn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRightColumn.Location = New System.Drawing.Point(679, 0)
        Me.pnlRightColumn.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlRightColumn.Name = "pnlRightColumn"
        Me.pnlRightColumn.Size = New System.Drawing.Size(493, 606)
        Me.pnlRightColumn.TabIndex = 1
        '
        'pnlRingkasanCard
        '
        Me.pnlRingkasanCard.BackColor = System.Drawing.Color.White
        Me.pnlRingkasanCard.Controls.Add(Me.lblDerajatTotal)
        Me.pnlRingkasanCard.Controls.Add(Me.lblSkalaTotal)
        Me.pnlRingkasanCard.Controls.Add(Me.lblSkalaSuffix)
        Me.pnlRingkasanCard.Controls.Add(Me.lblSkorTotal)
        Me.pnlRingkasanCard.Controls.Add(Me.lblKetTotal)
        Me.pnlRingkasanCard.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlRingkasanCard.Location = New System.Drawing.Point(0, 0)
        Me.pnlRingkasanCard.Name = "pnlRingkasanCard"
        Me.pnlRingkasanCard.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.pnlRingkasanCard.Size = New System.Drawing.Size(493, 180)
        Me.pnlRingkasanCard.TabIndex = 0
        '
        'lblKetTotal
        '
        Me.lblKetTotal.AutoSize = True
        Me.lblKetTotal.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblKetTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblKetTotal.Location = New System.Drawing.Point(20, 18)
        Me.lblKetTotal.Name = "lblKetTotal"
        Me.lblKetTotal.Size = New System.Drawing.Size(184, 19)
        Me.lblKetTotal.TabIndex = 0
        Me.lblKetTotal.Text = "Ringkasan Hasil Evaluasi"
        '
        'lblSkorTotal
        '
        Me.lblSkorTotal.AutoSize = True
        Me.lblSkorTotal.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblSkorTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblSkorTotal.Location = New System.Drawing.Point(18, 48)
        Me.lblSkorTotal.Name = "lblSkorTotal"
        Me.lblSkorTotal.Size = New System.Drawing.Size(96, 48)
        Me.lblSkorTotal.TabIndex = 1
        Me.lblSkorTotal.Text = "-"
        '
        'lblSkalaSuffix
        '
        Me.lblSkalaSuffix.AutoSize = True
        Me.lblSkalaSuffix.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblSkalaSuffix.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSkalaSuffix.Location = New System.Drawing.Point(132, 66)
        Me.lblSkalaSuffix.Name = "lblSkalaSuffix"
        Me.lblSkalaSuffix.Size = New System.Drawing.Size(34, 19)
        Me.lblSkalaSuffix.TabIndex = 2
        Me.lblSkalaSuffix.Text = "Skor"
        '
        'lblSkalaTotal
        '
        Me.lblSkalaTotal.AutoSize = True
        Me.lblSkalaTotal.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSkalaTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSkalaTotal.Location = New System.Drawing.Point(20, 112)
        Me.lblSkalaTotal.Name = "lblSkalaTotal"
        Me.lblSkalaTotal.Size = New System.Drawing.Size(218, 15)
        Me.lblSkalaTotal.TabIndex = 3
        Me.lblSkalaTotal.Text = "Belum ada Evaluasi Mahasiswa pada Periode EDOM ini."
        '
        'lblDerajatTotal
        '
        Me.lblDerajatTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDerajatTotal.Font = New System.Drawing.Font("Consolas", 8.25!)
        Me.lblDerajatTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblDerajatTotal.Location = New System.Drawing.Point(20, 136)
        Me.lblDerajatTotal.Name = "lblDerajatTotal"
        Me.lblDerajatTotal.Size = New System.Drawing.Size(453, 32)
        Me.lblDerajatTotal.TabIndex = 4
        Me.lblDerajatTotal.Text = "Derajat (μ) — Kurang: - · Cukup: - · Baik: -"
        '
        'pnlRightSpacer
        '
        Me.pnlRightSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlRightSpacer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlRightSpacer.Location = New System.Drawing.Point(0, 180)
        Me.pnlRightSpacer.Name = "pnlRightSpacer"
        Me.pnlRightSpacer.Size = New System.Drawing.Size(493, 16)
        Me.pnlRightSpacer.TabIndex = 1
        '
        'pnlKompetensiCard
        '
        Me.pnlKompetensiCard.BackColor = System.Drawing.Color.White
        Me.pnlKompetensiCard.Controls.Add(Me.pnlKompetensiList)
        Me.pnlKompetensiCard.Controls.Add(Me.lblKompSub)
        Me.pnlKompetensiCard.Controls.Add(Me.lblKompTitle)
        Me.pnlKompetensiCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKompetensiCard.Location = New System.Drawing.Point(0, 196)
        Me.pnlKompetensiCard.Name = "pnlKompetensiCard"
        Me.pnlKompetensiCard.Padding = New System.Windows.Forms.Padding(20, 18, 20, 18)
        Me.pnlKompetensiCard.Size = New System.Drawing.Size(493, 410)
        Me.pnlKompetensiCard.TabIndex = 2
        '
        'lblKompTitle
        '
        Me.lblKompTitle.AutoSize = True
        Me.lblKompTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblKompTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblKompTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblKompTitle.Name = "lblKompTitle"
        Me.lblKompTitle.Size = New System.Drawing.Size(185, 20)
        Me.lblKompTitle.TabIndex = 0
        Me.lblKompTitle.Text = "Rata-rata per Kompetensi"
        '
        'lblKompSub
        '
        Me.lblKompSub.AutoSize = True
        Me.lblKompSub.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblKompSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblKompSub.Location = New System.Drawing.Point(21, 40)
        Me.lblKompSub.Name = "lblKompSub"
        Me.lblKompSub.Size = New System.Drawing.Size(268, 14)
        Me.lblKompSub.TabIndex = 1
        Me.lblKompSub.Text = "Skor empat Kompetensi utama pada skala 0–100."
        '
        'pnlKompetensiList
        '
        Me.pnlKompetensiList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlKompetensiList.BackColor = System.Drawing.Color.White
        Me.pnlKompetensiList.Location = New System.Drawing.Point(20, 72)
        Me.pnlKompetensiList.Name = "pnlKompetensiList"
        Me.pnlKompetensiList.Size = New System.Drawing.Size(453, 314)
        Me.pnlKompetensiList.TabIndex = 2
        '
        'HalamanDosen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1220, 720)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlTopHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimumSize = New System.Drawing.Size(1024, 640)
        Me.Name = "HalamanDosen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Portal Dosen — Evaluasi Dosen Oleh Mahasiswa (EDOM)"
        Me.pnlTopHeader.ResumeLayout(False)
        Me.pnlTopHeader.PerformLayout()
        Me.pnlBody.ResumeLayout(False)
        Me.tblWorkspace.ResumeLayout(False)
        Me.pnlMatkulCard.ResumeLayout(False)
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlMatkulHeader.ResumeLayout(False)
        Me.pnlMatkulHeader.PerformLayout()
        Me.pnlRightColumn.ResumeLayout(False)
        Me.pnlKompetensiCard.ResumeLayout(False)
        Me.pnlKompetensiCard.PerformLayout()
        Me.pnlRingkasanCard.ResumeLayout(False)
        Me.pnlRingkasanCard.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTopHeader As Panel
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNamaDosen As Label
    Friend WithEvents lblSemester As Label
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents btnKeluar As Button
    Friend WithEvents pnlBody As Panel
    Friend WithEvents tblWorkspace As TableLayoutPanel
    Friend WithEvents pnlMatkulCard As Panel
    Friend WithEvents pnlMatkulHeader As Panel
    Friend WithEvents lblMatkulTitle As Label
    Friend WithEvents lblMatkulSub As Label
    Friend WithEvents dgvHasil As DataGridView
    Friend WithEvents colNo As DataGridViewTextBoxColumn
    Friend WithEvents colMatkul As DataGridViewTextBoxColumn
    Friend WithEvents colKelas As DataGridViewTextBoxColumn
    Friend WithEvents colResponden As DataGridViewTextBoxColumn
    Friend WithEvents colSkor As DataGridViewTextBoxColumn
    Friend WithEvents colKlaster As DataGridViewTextBoxColumn
    Friend WithEvents colDerajat As DataGridViewTextBoxColumn
    Friend WithEvents pnlRightColumn As Panel
    Friend WithEvents pnlRingkasanCard As Panel
    Friend WithEvents lblKetTotal As Label
    Friend WithEvents lblSkorTotal As Label
    Friend WithEvents lblSkalaSuffix As Label
    Friend WithEvents lblSkalaTotal As Label
    Friend WithEvents lblDerajatTotal As Label
    Friend WithEvents pnlRightSpacer As Panel
    Friend WithEvents pnlKompetensiCard As Panel
    Friend WithEvents lblKompTitle As Label
    Friend WithEvents lblKompSub As Label
    Friend WithEvents pnlKompetensiList As Panel
End Class
