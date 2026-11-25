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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblNamaDosen = New System.Windows.Forms.Label()
        Me.lblSemester = New System.Windows.Forms.Label()
        Me.cmbSemester = New System.Windows.Forms.ComboBox()
        Me.grpMatkul = New System.Windows.Forms.GroupBox()
        Me.dgvHasil = New System.Windows.Forms.DataGridView()
        Me.colNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMatkul = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKelas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colResponden = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRata = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.grpKompetensi = New System.Windows.Forms.GroupBox()
        Me.pnlTrackSosial = New System.Windows.Forms.Panel()
        Me.pnlFillSosial = New System.Windows.Forms.Panel()
        Me.lblValSosial = New System.Windows.Forms.Label()
        Me.lblSosial = New System.Windows.Forms.Label()
        Me.pnlTrackKepribadian = New System.Windows.Forms.Panel()
        Me.pnlFillKepribadian = New System.Windows.Forms.Panel()
        Me.lblValKepribadian = New System.Windows.Forms.Label()
        Me.lblKepribadian = New System.Windows.Forms.Label()
        Me.pnlTrackPedagogik = New System.Windows.Forms.Panel()
        Me.pnlFillPedagogik = New System.Windows.Forms.Panel()
        Me.lblValPedagogik = New System.Windows.Forms.Label()
        Me.lblPedagogik = New System.Windows.Forms.Label()
        Me.pnlTrackProfesional = New System.Windows.Forms.Panel()
        Me.pnlFillProfesional = New System.Windows.Forms.Panel()
        Me.lblValProfesional = New System.Windows.Forms.Label()
        Me.lblProfesional = New System.Windows.Forms.Label()
        Me.lblKetTotal = New System.Windows.Forms.Label()
        Me.lblRataTotal = New System.Windows.Forms.Label()
        Me.lblSkalaTotal = New System.Windows.Forms.Label()
        Me.btnDetail = New System.Windows.Forms.Button()
        Me.btnCetak = New System.Windows.Forms.Button()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.grpMatkul.SuspendLayout()
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpKompetensi.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(30, 25)
        Me.lblJudul.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(219, 29)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Hasil EDOM Saya"
        '
        'lblNamaDosen
        '
        Me.lblNamaDosen.AutoSize = True
        Me.lblNamaDosen.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaDosen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblNamaDosen.Location = New System.Drawing.Point(32, 65)
        Me.lblNamaDosen.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNamaDosen.Name = "lblNamaDosen"
        Me.lblNamaDosen.Size = New System.Drawing.Size(273, 22)
        Me.lblNamaDosen.TabIndex = 1
        Me.lblNamaDosen.Text = "Dosen: Dr. Budi Santoso, M.Kom"
        '
        'lblSemester
        '
        Me.lblSemester.AutoSize = True
        Me.lblSemester.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSemester.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblSemester.Location = New System.Drawing.Point(788, 31)
        Me.lblSemester.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSemester.Name = "lblSemester"
        Me.lblSemester.Size = New System.Drawing.Size(91, 22)
        Me.lblSemester.TabIndex = 2
        Me.lblSemester.Text = "Semester:"
        '
        'cmbSemester
        '
        Me.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSemester.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSemester.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.cmbSemester.FormattingEnabled = True
        Me.cmbSemester.Location = New System.Drawing.Point(892, 26)
        Me.cmbSemester.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmbSemester.Name = "cmbSemester"
        Me.cmbSemester.Size = New System.Drawing.Size(388, 30)
        Me.cmbSemester.TabIndex = 3
        '
        'grpMatkul
        '
        Me.grpMatkul.BackColor = System.Drawing.Color.White
        Me.grpMatkul.Controls.Add(Me.dgvHasil)
        Me.grpMatkul.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpMatkul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.grpMatkul.Location = New System.Drawing.Point(36, 115)
        Me.grpMatkul.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.grpMatkul.Name = "grpMatkul"
        Me.grpMatkul.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.grpMatkul.Size = New System.Drawing.Size(728, 492)
        Me.grpMatkul.TabIndex = 4
        Me.grpMatkul.TabStop = False
        Me.grpMatkul.Text = "Hasil per mata kuliah"
        '
        'dgvHasil
        '
        Me.dgvHasil.AllowUserToAddRows = False
        Me.dgvHasil.AllowUserToDeleteRows = False
        Me.dgvHasil.AllowUserToResizeRows = False
        Me.dgvHasil.BackgroundColor = System.Drawing.Color.White
        Me.dgvHasil.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvHasil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHasil.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNo, Me.colMatkul, Me.colKelas, Me.colResponden, Me.colRata})
        Me.dgvHasil.Location = New System.Drawing.Point(18, 38)
        Me.dgvHasil.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.dgvHasil.MultiSelect = False
        Me.dgvHasil.Name = "dgvHasil"
        Me.dgvHasil.ReadOnly = True
        Me.dgvHasil.RowHeadersVisible = False
        Me.dgvHasil.RowHeadersWidth = 62
        Me.dgvHasil.RowTemplate.Height = 24
        Me.dgvHasil.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvHasil.Size = New System.Drawing.Size(690, 431)
        Me.dgvHasil.TabIndex = 0
        '
        'colNo
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.colNo.DefaultCellStyle = DataGridViewCellStyle3
        Me.colNo.HeaderText = "No"
        Me.colNo.MinimumWidth = 8
        Me.colNo.Name = "colNo"
        Me.colNo.ReadOnly = True
        Me.colNo.Width = 38
        '
        'colMatkul
        '
        Me.colMatkul.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colMatkul.HeaderText = "Mata kuliah"
        Me.colMatkul.MinimumWidth = 8
        Me.colMatkul.Name = "colMatkul"
        Me.colMatkul.ReadOnly = True
        '
        'colKelas
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.colKelas.DefaultCellStyle = DataGridViewCellStyle4
        Me.colKelas.HeaderText = "Kelas"
        Me.colKelas.MinimumWidth = 8
        Me.colKelas.Name = "colKelas"
        Me.colKelas.ReadOnly = True
        Me.colKelas.Width = 65
        '
        'colResponden
        '
        Me.colResponden.HeaderText = "Responden"
        Me.colResponden.MinimumWidth = 8
        Me.colResponden.Name = "colResponden"
        Me.colResponden.ReadOnly = True
        Me.colResponden.Width = 85
        '
        'colRata
        '
        Me.colRata.HeaderText = "Rata-rata"
        Me.colRata.MinimumWidth = 8
        Me.colRata.Name = "colRata"
        Me.colRata.ReadOnly = True
        Me.colRata.Width = 72
        '
        'grpKompetensi
        '
        Me.grpKompetensi.BackColor = System.Drawing.Color.White
        Me.grpKompetensi.Controls.Add(Me.pnlTrackSosial)
        Me.grpKompetensi.Controls.Add(Me.lblValSosial)
        Me.grpKompetensi.Controls.Add(Me.lblSosial)
        Me.grpKompetensi.Controls.Add(Me.pnlTrackKepribadian)
        Me.grpKompetensi.Controls.Add(Me.lblValKepribadian)
        Me.grpKompetensi.Controls.Add(Me.lblKepribadian)
        Me.grpKompetensi.Controls.Add(Me.pnlTrackPedagogik)
        Me.grpKompetensi.Controls.Add(Me.lblValPedagogik)
        Me.grpKompetensi.Controls.Add(Me.lblPedagogik)
        Me.grpKompetensi.Controls.Add(Me.pnlTrackProfesional)
        Me.grpKompetensi.Controls.Add(Me.lblValProfesional)
        Me.grpKompetensi.Controls.Add(Me.lblProfesional)
        Me.grpKompetensi.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpKompetensi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.grpKompetensi.Location = New System.Drawing.Point(788, 115)
        Me.grpKompetensi.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.grpKompetensi.Name = "grpKompetensi"
        Me.grpKompetensi.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.grpKompetensi.Size = New System.Drawing.Size(495, 492)
        Me.grpKompetensi.TabIndex = 5
        Me.grpKompetensi.TabStop = False
        Me.grpKompetensi.Text = "Rata-rata per kompetensi"
        '
        '
        'pnlTrackSosial
        '
        Me.pnlTrackSosial.BackColor = System.Drawing.Color.FromArgb(232, 236, 242)
        Me.pnlTrackSosial.Controls.Add(Me.pnlFillSosial)
        Me.pnlTrackSosial.Location = New System.Drawing.Point(26, 381)
        Me.pnlTrackSosial.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlTrackSosial.Name = "pnlTrackSosial"
        Me.pnlTrackSosial.Size = New System.Drawing.Size(444, 16)
        Me.pnlTrackSosial.TabIndex = 11
        '
        'pnlFillSosial
        '
        Me.pnlFillSosial.BackColor = System.Drawing.Color.FromArgb(12, 125, 158)
        Me.pnlFillSosial.Location = New System.Drawing.Point(0, 0)
        Me.pnlFillSosial.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlFillSosial.Name = "pnlFillSosial"
        Me.pnlFillSosial.Size = New System.Drawing.Size(381, 16)
        Me.pnlFillSosial.TabIndex = 0
        'lblValSosial
        '
        Me.lblValSosial.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValSosial.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblValSosial.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblValSosial.Name = "lblValSosial"
        Me.lblValSosial.Location = New System.Drawing.Point(340, 345)
        Me.lblValSosial.Size = New System.Drawing.Size(130, 26)
        Me.lblValSosial.TabIndex = 10
        Me.lblValSosial.Text = "4.29"
        Me.lblValSosial.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblSosial
        '
        Me.lblSosial.AutoSize = True
        Me.lblSosial.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSosial.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblSosial.Location = New System.Drawing.Point(21, 345)
        Me.lblSosial.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSosial.Name = "lblSosial"
        Me.lblSosial.Size = New System.Drawing.Size(59, 22)
        Me.lblSosial.TabIndex = 9
        Me.lblSosial.Text = "Sosial"
        '
        '
        'pnlTrackKepribadian
        '
        Me.pnlTrackKepribadian.BackColor = System.Drawing.Color.FromArgb(232, 236, 242)
        Me.pnlTrackKepribadian.Controls.Add(Me.pnlFillKepribadian)
        Me.pnlTrackKepribadian.Location = New System.Drawing.Point(26, 289)
        Me.pnlTrackKepribadian.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlTrackKepribadian.Name = "pnlTrackKepribadian"
        Me.pnlTrackKepribadian.Size = New System.Drawing.Size(444, 16)
        Me.pnlTrackKepribadian.TabIndex = 8
        '
        'pnlFillKepribadian
        '
        Me.pnlFillKepribadian.BackColor = System.Drawing.Color.FromArgb(12, 125, 158)
        Me.pnlFillKepribadian.Location = New System.Drawing.Point(0, 0)
        Me.pnlFillKepribadian.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlFillKepribadian.Name = "pnlFillKepribadian"
        Me.pnlFillKepribadian.Size = New System.Drawing.Size(401, 16)
        Me.pnlFillKepribadian.TabIndex = 0
        'lblValKepribadian
        '
        Me.lblValKepribadian.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValKepribadian.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblValKepribadian.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblValKepribadian.Name = "lblValKepribadian"
        Me.lblValKepribadian.Location = New System.Drawing.Point(340, 252)
        Me.lblValKepribadian.Size = New System.Drawing.Size(130, 26)
        Me.lblValKepribadian.TabIndex = 7
        Me.lblValKepribadian.Text = "2.52"
        Me.lblValKepribadian.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblKepribadian
        '
        Me.lblKepribadian.AutoSize = True
        Me.lblKepribadian.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKepribadian.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblKepribadian.Location = New System.Drawing.Point(21, 252)
        Me.lblKepribadian.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblKepribadian.Name = "lblKepribadian"
        Me.lblKepribadian.Size = New System.Drawing.Size(106, 22)
        Me.lblKepribadian.TabIndex = 6
        Me.lblKepribadian.Text = "Kepribadian"
        '
        '
        'pnlTrackPedagogik
        '
        Me.pnlTrackPedagogik.BackColor = System.Drawing.Color.FromArgb(232, 236, 242)
        Me.pnlTrackPedagogik.Controls.Add(Me.pnlFillPedagogik)
        Me.pnlTrackPedagogik.Location = New System.Drawing.Point(26, 196)
        Me.pnlTrackPedagogik.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlTrackPedagogik.Name = "pnlTrackPedagogik"
        Me.pnlTrackPedagogik.Size = New System.Drawing.Size(444, 16)
        Me.pnlTrackPedagogik.TabIndex = 5
        '
        'pnlFillPedagogik
        '
        Me.pnlFillPedagogik.BackColor = System.Drawing.Color.FromArgb(12, 125, 158)
        Me.pnlFillPedagogik.Location = New System.Drawing.Point(0, 0)
        Me.pnlFillPedagogik.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlFillPedagogik.Name = "pnlFillPedagogik"
        Me.pnlFillPedagogik.Size = New System.Drawing.Size(395, 16)
        Me.pnlFillPedagogik.TabIndex = 0
        'lblValPedagogik
        '
        Me.lblValPedagogik.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValPedagogik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblValPedagogik.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblValPedagogik.Name = "lblValPedagogik"
        Me.lblValPedagogik.Location = New System.Drawing.Point(340, 160)
        Me.lblValPedagogik.Size = New System.Drawing.Size(130, 26)
        Me.lblValPedagogik.TabIndex = 4
        Me.lblValPedagogik.Text = "4.45"
        Me.lblValPedagogik.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPedagogik
        '
        Me.lblPedagogik.AutoSize = True
        Me.lblPedagogik.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPedagogik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblPedagogik.Location = New System.Drawing.Point(21, 160)
        Me.lblPedagogik.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPedagogik.Name = "lblPedagogik"
        Me.lblPedagogik.Size = New System.Drawing.Size(95, 22)
        Me.lblPedagogik.TabIndex = 3
        Me.lblPedagogik.Text = "Pedagogik"
        '
        '
        'pnlTrackProfesional
        '
        Me.pnlTrackProfesional.BackColor = System.Drawing.Color.FromArgb(232, 236, 242)
        Me.pnlTrackProfesional.Controls.Add(Me.pnlFillProfesional)
        Me.pnlTrackProfesional.Location = New System.Drawing.Point(26, 104)
        Me.pnlTrackProfesional.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.pnlTrackProfesional.Name = "pnlTrackProfesional"
        Me.pnlTrackProfesional.Size = New System.Drawing.Size(444, 16)
        Me.pnlTrackProfesional.TabIndex = 2
        '
        'pnlFillProfesional
        '
        Me.pnlFillProfesional.BackColor = System.Drawing.Color.FromArgb(12, 125, 158)
        Me.pnlFillProfesional.Location = New System.Drawing.Point(0, 0)
        Me.pnlFillProfesional.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlFillProfesional.Name = "pnlFillProfesional"
        Me.pnlFillProfesional.Size = New System.Drawing.Size(389, 16)
        Me.pnlFillProfesional.TabIndex = 0
        'lblValProfesional
        '
        Me.lblValProfesional.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValProfesional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblValProfesional.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblValProfesional.Name = "lblValProfesional"
        Me.lblValProfesional.Location = New System.Drawing.Point(340, 68)
        Me.lblValProfesional.Size = New System.Drawing.Size(130, 26)
        Me.lblValProfesional.TabIndex = 1
        Me.lblValProfesional.Text = "4.38"
        Me.lblValProfesional.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblProfesional
        '
        Me.lblProfesional.AutoSize = True
        Me.lblProfesional.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProfesional.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblProfesional.Location = New System.Drawing.Point(21, 68)
        Me.lblProfesional.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblProfesional.Name = "lblProfesional"
        Me.lblProfesional.Size = New System.Drawing.Size(100, 22)
        Me.lblProfesional.TabIndex = 0
        Me.lblProfesional.Text = "Profesional"
        '
        'lblKetTotal
        '
        Me.lblKetTotal.AutoSize = True
        Me.lblKetTotal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKetTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblKetTotal.Location = New System.Drawing.Point(33, 646)
        Me.lblKetTotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblKetTotal.Name = "lblKetTotal"
        Me.lblKetTotal.Size = New System.Drawing.Size(193, 22)
        Me.lblKetTotal.TabIndex = 6
        Me.lblKetTotal.Text = "Rata-rata keseluruhan:"
        '
        'lblRataTotal
        '
        Me.lblRataTotal.AutoSize = True
        Me.lblRataTotal.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRataTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblRataTotal.Location = New System.Drawing.Point(232, 637)
        Me.lblRataTotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblRataTotal.Name = "lblRataTotal"
        Me.lblRataTotal.Size = New System.Drawing.Size(74, 32)
        Me.lblRataTotal.TabIndex = 7
        Me.lblRataTotal.Text = "4.41"
        '
        'lblSkalaTotal
        '
        Me.lblSkalaTotal.AutoSize = True
        Me.lblSkalaTotal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSkalaTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSkalaTotal.Location = New System.Drawing.Point(312, 646)
        Me.lblSkalaTotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSkalaTotal.Name = "lblSkalaTotal"
        Me.lblSkalaTotal.Size = New System.Drawing.Size(55, 22)
        Me.lblSkalaTotal.TabIndex = 8
        Me.lblSkalaTotal.Text = "/ 3.00"
        '
        'btnDetail
        '
        Me.btnDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnDetail.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDetail.FlatAppearance.BorderSize = 0
        Me.btnDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDetail.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetail.ForeColor = System.Drawing.Color.White
        Me.btnDetail.Location = New System.Drawing.Point(818, 634)
        Me.btnDetail.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnDetail.Name = "btnDetail"
        Me.btnDetail.Size = New System.Drawing.Size(142, 49)
        Me.btnDetail.TabIndex = 9
        Me.btnDetail.Text = "Lihat detail"
        Me.btnDetail.UseVisualStyleBackColor = False
        '
        'btnCetak
        '
        Me.btnCetak.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnCetak.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCetak.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.btnCetak.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCetak.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCetak.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.btnCetak.Location = New System.Drawing.Point(975, 634)
        Me.btnCetak.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCetak.Name = "btnCetak"
        Me.btnCetak.Size = New System.Drawing.Size(142, 49)
        Me.btnCetak.TabIndex = 10
        Me.btnCetak.Text = "Cetak"
        Me.btnCetak.UseVisualStyleBackColor = False
        '
        'btnKeluar
        '
        Me.btnKeluar.BackColor = System.Drawing.Color.FromArgb(CType(CType(229, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKeluar.FlatAppearance.BorderSize = 0
        Me.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeluar.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKeluar.ForeColor = System.Drawing.Color.White
        Me.btnKeluar.Location = New System.Drawing.Point(1132, 634)
        Me.btnKeluar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(150, 49)
        Me.btnKeluar.TabIndex = 11
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.UseVisualStyleBackColor = False
        '
        'HalamanDosen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1326, 725)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Controls.Add(Me.btnKeluar)
        Me.Controls.Add(Me.btnCetak)
        Me.Controls.Add(Me.btnDetail)
        Me.Controls.Add(Me.lblSkalaTotal)
        Me.Controls.Add(Me.lblRataTotal)
        Me.Controls.Add(Me.lblKetTotal)
        Me.Controls.Add(Me.grpKompetensi)
        Me.Controls.Add(Me.grpMatkul)
        Me.Controls.Add(Me.cmbSemester)
        Me.Controls.Add(Me.lblSemester)
        Me.Controls.Add(Me.lblNamaDosen)
        Me.Controls.Add(Me.lblJudul)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.Name = "HalamanDosen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "HalamanDosen — EDOM Politeknik"
        Me.grpMatkul.ResumeLayout(False)
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpKompetensi.ResumeLayout(False)
        Me.grpKompetensi.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNamaDosen As Label
    Friend WithEvents lblSemester As Label
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents grpMatkul As GroupBox
    Friend WithEvents dgvHasil As DataGridView
    Friend WithEvents grpKompetensi As GroupBox
    Friend WithEvents lblProfesional As Label
    Friend WithEvents lblValProfesional As Label
    Friend WithEvents pnlTrackProfesional As Panel
    Friend WithEvents pnlFillProfesional As Panel
    Friend WithEvents lblPedagogik As Label
    Friend WithEvents lblValPedagogik As Label
    Friend WithEvents pnlTrackPedagogik As Panel
    Friend WithEvents pnlFillPedagogik As Panel
    Friend WithEvents lblKepribadian As Label
    Friend WithEvents lblValKepribadian As Label
    Friend WithEvents pnlTrackKepribadian As Panel
    Friend WithEvents pnlFillKepribadian As Panel
    Friend WithEvents lblSosial As Label
    Friend WithEvents lblValSosial As Label
    Friend WithEvents pnlTrackSosial As Panel
    Friend WithEvents pnlFillSosial As Panel
    Friend WithEvents lblKetTotal As Label
    Friend WithEvents lblRataTotal As Label
    Friend WithEvents lblSkalaTotal As Label
    Friend WithEvents btnDetail As Button
    Friend WithEvents btnCetak As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents colNo As DataGridViewTextBoxColumn
    Friend WithEvents colMatkul As DataGridViewTextBoxColumn
    Friend WithEvents colKelas As DataGridViewTextBoxColumn
    Friend WithEvents colResponden As DataGridViewTextBoxColumn
    Friend WithEvents colRata As DataGridViewTextBoxColumn
End Class
