Namespace Forms.Mahasiswa
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FormIsiKuesioner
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

        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblDosenInfo As System.Windows.Forms.Label
        Friend WithEvents lblMatkulInfo As System.Windows.Forms.Label
        Friend WithEvents tabKompetensi As System.Windows.Forms.TabControl
        Friend WithEvents tabProfesional As System.Windows.Forms.TabPage
        Friend WithEvents tabPedagogik As System.Windows.Forms.TabPage
        Friend WithEvents tabKepribadian As System.Windows.Forms.TabPage
        Friend WithEvents tabSosial As System.Windows.Forms.TabPage
        Friend WithEvents pnlSaranCard As System.Windows.Forms.Panel
        Friend WithEvents lblSaranTitle As System.Windows.Forms.Label
        Friend WithEvents txtSaran As System.Windows.Forms.TextBox
        Friend WithEvents pnlBottomBar As System.Windows.Forms.Panel
        Friend WithEvents btnBatal As System.Windows.Forms.Button
        Friend WithEvents btnSimpan As System.Windows.Forms.Button
        Friend WithEvents lblProgressCounter As System.Windows.Forms.Label
        Friend WithEvents flowProfesional As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents flowPedagogik As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents flowKepribadian As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents flowSosial As System.Windows.Forms.FlowLayoutPanel

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblMatkulInfo = New System.Windows.Forms.Label()
            Me.lblDosenInfo = New System.Windows.Forms.Label()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.tabKompetensi = New System.Windows.Forms.TabControl()
            Me.tabProfesional = New System.Windows.Forms.TabPage()
            Me.flowProfesional = New System.Windows.Forms.FlowLayoutPanel()
            Me.tabPedagogik = New System.Windows.Forms.TabPage()
            Me.flowPedagogik = New System.Windows.Forms.FlowLayoutPanel()
            Me.tabKepribadian = New System.Windows.Forms.TabPage()
            Me.flowKepribadian = New System.Windows.Forms.FlowLayoutPanel()
            Me.tabSosial = New System.Windows.Forms.TabPage()
            Me.flowSosial = New System.Windows.Forms.FlowLayoutPanel()
            Me.pnlSaranCard = New System.Windows.Forms.Panel()
            Me.txtSaran = New System.Windows.Forms.TextBox()
            Me.lblSaranTitle = New System.Windows.Forms.Label()
            Me.pnlBottomBar = New System.Windows.Forms.Panel()
            Me.lblProgressCounter = New System.Windows.Forms.Label()
            Me.btnSimpan = New System.Windows.Forms.Button()
            Me.btnBatal = New System.Windows.Forms.Button()
            Me.pnlHeader.SuspendLayout()
            Me.tabKompetensi.SuspendLayout()
            Me.tabProfesional.SuspendLayout()
            Me.tabPedagogik.SuspendLayout()
            Me.tabKepribadian.SuspendLayout()
            Me.tabSosial.SuspendLayout()
            Me.pnlSaranCard.SuspendLayout()
            Me.pnlBottomBar.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.White
            Me.pnlHeader.Controls.Add(Me.lblMatkulInfo)
            Me.pnlHeader.Controls.Add(Me.lblDosenInfo)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Padding = New System.Windows.Forms.Padding(24, 16, 24, 16)
            Me.pnlHeader.Size = New System.Drawing.Size(1080, 76)
            Me.pnlHeader.TabIndex = 0
            '
            'lblMatkulInfo
            '
            Me.lblMatkulInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblMatkulInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblMatkulInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblMatkulInfo.Location = New System.Drawing.Point(520, 42)
            Me.lblMatkulInfo.Name = "lblMatkulInfo"
            Me.lblMatkulInfo.Size = New System.Drawing.Size(536, 22)
            Me.lblMatkulInfo.TabIndex = 2
            Me.lblMatkulInfo.Text = "Mata Kuliah: TIK309 - Grafika Komputer (3C) | Semester: 2026/2027 Ganjil"
            Me.lblMatkulInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblDosenInfo
            '
            Me.lblDosenInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblDosenInfo.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDosenInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
            Me.lblDosenInfo.Location = New System.Drawing.Point(520, 16)
            Me.lblDosenInfo.Name = "lblDosenInfo"
            Me.lblDosenInfo.Size = New System.Drawing.Size(536, 24)
            Me.lblDosenInfo.TabIndex = 1
            Me.lblDosenInfo.Text = "Dosen Pengampu: ANGGI MARDIYONO"
            Me.lblDosenInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblTitle
            '
            Me.lblTitle.AutoSize = True
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.lblTitle.Location = New System.Drawing.Point(24, 26)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(503, 32)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Formulir Evaluasi Dosen Mengajar (EDOM)"
            '
            'tabKompetensi
            '
            Me.tabKompetensi.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tabKompetensi.Controls.Add(Me.tabProfesional)
            Me.tabKompetensi.Controls.Add(Me.tabPedagogik)
            Me.tabKompetensi.Controls.Add(Me.tabKepribadian)
            Me.tabKompetensi.Controls.Add(Me.tabSosial)
            Me.tabKompetensi.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.tabKompetensi.ItemSize = New System.Drawing.Size(190, 36)
            Me.tabKompetensi.Location = New System.Drawing.Point(24, 92)
            Me.tabKompetensi.Name = "tabKompetensi"
            Me.tabKompetensi.SelectedIndex = 0
            Me.tabKompetensi.Size = New System.Drawing.Size(1032, 464)
            Me.tabKompetensi.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
            Me.tabKompetensi.TabIndex = 1
            '
            'tabProfesional
            '
            Me.tabProfesional.BackColor = System.Drawing.Color.White
            Me.tabProfesional.Controls.Add(Me.flowProfesional)
            Me.tabProfesional.Location = New System.Drawing.Point(4, 40)
            Me.tabProfesional.Name = "tabProfesional"
            Me.tabProfesional.Padding = New System.Windows.Forms.Padding(12)
            Me.tabProfesional.Size = New System.Drawing.Size(1024, 420)
            Me.tabProfesional.TabIndex = 0
            Me.tabProfesional.Text = "1. Professional"
            '
            'flowProfesional
            '
            Me.flowProfesional.AutoScroll = True
            Me.flowProfesional.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowProfesional.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowProfesional.Location = New System.Drawing.Point(12, 12)
            Me.flowProfesional.Name = "flowProfesional"
            Me.flowProfesional.Size = New System.Drawing.Size(1000, 396)
            Me.flowProfesional.TabIndex = 0
            Me.flowProfesional.WrapContents = False
            '
            'tabPedagogik
            '
            Me.tabPedagogik.BackColor = System.Drawing.Color.White
            Me.tabPedagogik.Controls.Add(Me.flowPedagogik)
            Me.tabPedagogik.Location = New System.Drawing.Point(4, 40)
            Me.tabPedagogik.Name = "tabPedagogik"
            Me.tabPedagogik.Padding = New System.Windows.Forms.Padding(12)
            Me.tabPedagogik.Size = New System.Drawing.Size(1024, 420)
            Me.tabPedagogik.TabIndex = 1
            Me.tabPedagogik.Text = "2. Pedagogik"
            '
            'flowPedagogik
            '
            Me.flowPedagogik.AutoScroll = True
            Me.flowPedagogik.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowPedagogik.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowPedagogik.Location = New System.Drawing.Point(12, 12)
            Me.flowPedagogik.Name = "flowPedagogik"
            Me.flowPedagogik.Size = New System.Drawing.Size(1000, 396)
            Me.flowPedagogik.TabIndex = 1
            Me.flowPedagogik.WrapContents = False
            '
            'tabKepribadian
            '
            Me.tabKepribadian.BackColor = System.Drawing.Color.White
            Me.tabKepribadian.Controls.Add(Me.flowKepribadian)
            Me.tabKepribadian.Location = New System.Drawing.Point(4, 40)
            Me.tabKepribadian.Name = "tabKepribadian"
            Me.tabKepribadian.Padding = New System.Windows.Forms.Padding(12)
            Me.tabKepribadian.Size = New System.Drawing.Size(1024, 420)
            Me.tabKepribadian.TabIndex = 2
            Me.tabKepribadian.Text = "3. Kepribadian"
            '
            'flowKepribadian
            '
            Me.flowKepribadian.AutoScroll = True
            Me.flowKepribadian.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowKepribadian.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowKepribadian.Location = New System.Drawing.Point(12, 12)
            Me.flowKepribadian.Name = "flowKepribadian"
            Me.flowKepribadian.Size = New System.Drawing.Size(1000, 396)
            Me.flowKepribadian.TabIndex = 1
            Me.flowKepribadian.WrapContents = False
            '
            'tabSosial
            '
            Me.tabSosial.BackColor = System.Drawing.Color.White
            Me.tabSosial.Controls.Add(Me.flowSosial)
            Me.tabSosial.Location = New System.Drawing.Point(4, 40)
            Me.tabSosial.Name = "tabSosial"
            Me.tabSosial.Padding = New System.Windows.Forms.Padding(12)
            Me.tabSosial.Size = New System.Drawing.Size(1024, 420)
            Me.tabSosial.TabIndex = 3
            Me.tabSosial.Text = "4. Sosial"
            '
            'flowSosial
            '
            Me.flowSosial.AutoScroll = True
            Me.flowSosial.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowSosial.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowSosial.Location = New System.Drawing.Point(12, 12)
            Me.flowSosial.Name = "flowSosial"
            Me.flowSosial.Size = New System.Drawing.Size(1000, 396)
            Me.flowSosial.TabIndex = 1
            Me.flowSosial.WrapContents = False
            '
            'pnlSaranCard
            '
            Me.pnlSaranCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlSaranCard.BackColor = System.Drawing.Color.White
            Me.pnlSaranCard.Controls.Add(Me.txtSaran)
            Me.pnlSaranCard.Controls.Add(Me.lblSaranTitle)
            Me.pnlSaranCard.Location = New System.Drawing.Point(24, 566)
            Me.pnlSaranCard.Name = "pnlSaranCard"
            Me.pnlSaranCard.Padding = New System.Windows.Forms.Padding(16, 10, 16, 10)
            Me.pnlSaranCard.Size = New System.Drawing.Size(1032, 85)
            Me.pnlSaranCard.TabIndex = 2
            '
            'txtSaran
            '
            Me.txtSaran.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSaran.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtSaran.Location = New System.Drawing.Point(16, 30)
            Me.txtSaran.Multiline = True
            Me.txtSaran.Name = "txtSaran"
            Me.txtSaran.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.txtSaran.Size = New System.Drawing.Size(1000, 45)
            Me.txtSaran.TabIndex = 1
            '
            'lblSaranTitle
            '
            Me.lblSaranTitle.AutoSize = True
            Me.lblSaranTitle.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSaranTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
            Me.lblSaranTitle.Location = New System.Drawing.Point(14, 10)
            Me.lblSaranTitle.Name = "lblSaranTitle"
            Me.lblSaranTitle.Size = New System.Drawing.Size(430, 23)
            Me.lblSaranTitle.TabIndex = 0
            Me.lblSaranTitle.Text = "Kritik, Saran, atau Masukan untuk Dosen (Opsional):"
            '
            'pnlBottomBar
            '
            Me.pnlBottomBar.BackColor = System.Drawing.Color.White
            Me.pnlBottomBar.Controls.Add(Me.lblProgressCounter)
            Me.pnlBottomBar.Controls.Add(Me.btnSimpan)
            Me.pnlBottomBar.Controls.Add(Me.btnBatal)
            Me.pnlBottomBar.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlBottomBar.Location = New System.Drawing.Point(0, 660)
            Me.pnlBottomBar.Name = "pnlBottomBar"
            Me.pnlBottomBar.Padding = New System.Windows.Forms.Padding(24, 12, 24, 12)
            Me.pnlBottomBar.Size = New System.Drawing.Size(1080, 60)
            Me.pnlBottomBar.TabIndex = 3
            '
            'lblProgressCounter
            '
            Me.lblProgressCounter.AutoSize = True
            Me.lblProgressCounter.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblProgressCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
            Me.lblProgressCounter.Location = New System.Drawing.Point(24, 21)
            Me.lblProgressCounter.Name = "lblProgressCounter"
            Me.lblProgressCounter.Size = New System.Drawing.Size(288, 25)
            Me.lblProgressCounter.TabIndex = 2
            Me.lblProgressCounter.Text = "Total Terisi: 0 dari 27 Pertanyaan"
            '
            'btnSimpan
            '
            Me.btnSimpan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
            Me.btnSimpan.FlatAppearance.BorderSize = 0
            Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSimpan.ForeColor = System.Drawing.Color.White
            Me.btnSimpan.Location = New System.Drawing.Point(936, 12)
            Me.btnSimpan.Name = "btnSimpan"
            Me.btnSimpan.Size = New System.Drawing.Size(120, 36)
            Me.btnSimpan.TabIndex = 1
            Me.btnSimpan.Text = "Kirim"
            Me.btnSimpan.UseVisualStyleBackColor = False
            '
            'btnBatal
            '
            Me.btnBatal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnBatal.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.btnBatal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(227, Byte), Integer), CType(CType(236, Byte), Integer))
            Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnBatal.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
            Me.btnBatal.Location = New System.Drawing.Point(800, 12)
            Me.btnBatal.Name = "btnBatal"
            Me.btnBatal.Size = New System.Drawing.Size(120, 36)
            Me.btnBatal.TabIndex = 0
            Me.btnBatal.Text = "Kembali"
            Me.btnBatal.UseVisualStyleBackColor = False
            '
            'FormIsiKuesioner
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 25.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(1080, 720)
            Me.Controls.Add(Me.pnlBottomBar)
            Me.Controls.Add(Me.pnlSaranCard)
            Me.Controls.Add(Me.tabKompetensi)
            Me.Controls.Add(Me.pnlHeader)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.MinimumSize = New System.Drawing.Size(950, 650)
            Me.Name = "FormIsiKuesioner"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Formulir Evaluasi Dosen Mengajar (EDOM)"
            Me.pnlHeader.ResumeLayout(False)
            Me.pnlHeader.PerformLayout()
            Me.tabKompetensi.ResumeLayout(False)
            Me.tabProfesional.ResumeLayout(False)
            Me.tabPedagogik.ResumeLayout(False)
            Me.tabKepribadian.ResumeLayout(False)
            Me.tabSosial.ResumeLayout(False)
            Me.pnlSaranCard.ResumeLayout(False)
            Me.pnlSaranCard.PerformLayout()
            Me.pnlBottomBar.ResumeLayout(False)
            Me.pnlBottomBar.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
    End Class
End Namespace

