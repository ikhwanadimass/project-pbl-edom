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
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblDosenInfo As System.Windows.Forms.Label
        Friend WithEvents lblMatkulInfo As System.Windows.Forms.Label
        Friend WithEvents pnlBody As System.Windows.Forms.Panel
        Friend WithEvents tblKompetensiTabs As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlTabSpacer As System.Windows.Forms.Panel
        Friend WithEvents pnlMatrixCard As System.Windows.Forms.Panel
        Friend WithEvents pnlMatrixHeaderHost As System.Windows.Forms.Panel
        Friend WithEvents pnlFlowHost As System.Windows.Forms.Panel
        Friend WithEvents flowProfesional As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents flowPedagogik As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents flowKepribadian As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents flowSosial As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents pnlBottomBar As System.Windows.Forms.Panel
        Friend WithEvents lblProgressCounter As System.Windows.Forms.Label
        Friend WithEvents btnKeluar As System.Windows.Forms.Button
        Friend WithEvents btnBatal As System.Windows.Forms.Button
        Friend WithEvents btnSimpan As System.Windows.Forms.Button

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblMatkulInfo = New System.Windows.Forms.Label()
            Me.lblDosenInfo = New System.Windows.Forms.Label()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.pnlBody = New System.Windows.Forms.Panel()
            Me.pnlMatrixCard = New System.Windows.Forms.Panel()
            Me.pnlFlowHost = New System.Windows.Forms.Panel()
            Me.flowSosial = New System.Windows.Forms.FlowLayoutPanel()
            Me.flowKepribadian = New System.Windows.Forms.FlowLayoutPanel()
            Me.flowPedagogik = New System.Windows.Forms.FlowLayoutPanel()
            Me.flowProfesional = New System.Windows.Forms.FlowLayoutPanel()
            Me.pnlMatrixHeaderHost = New System.Windows.Forms.Panel()
            Me.pnlTabSpacer = New System.Windows.Forms.Panel()
            Me.tblKompetensiTabs = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlBottomBar = New System.Windows.Forms.Panel()
            Me.lblProgressCounter = New System.Windows.Forms.Label()
            Me.btnSimpan = New System.Windows.Forms.Button()
            Me.btnBatal = New System.Windows.Forms.Button()
            Me.btnKeluar = New System.Windows.Forms.Button()
            Me.pnlHeader.SuspendLayout()
            Me.pnlBody.SuspendLayout()
            Me.pnlMatrixCard.SuspendLayout()
            Me.pnlFlowHost.SuspendLayout()
            Me.pnlBottomBar.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.White
            Me.pnlHeader.Controls.Add(Me.lblMatkulInfo)
            Me.pnlHeader.Controls.Add(Me.lblDosenInfo)
            Me.pnlHeader.Controls.Add(Me.lblSubtitle)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(1160, 78)
            Me.pnlHeader.TabIndex = 0
            '
            'lblTitle
            '
            Me.lblTitle.AutoSize = True
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.lblTitle.Location = New System.Drawing.Point(24, 15)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(346, 25)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Kuesioner Evaluasi Dosen Oleh Mahasiswa"
            '
            'lblSubtitle
            '
            Me.lblSubtitle.AutoSize = True
            Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 8.25!)
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblSubtitle.Location = New System.Drawing.Point(25, 43)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.Size = New System.Drawing.Size(320, 14)
            Me.lblSubtitle.TabIndex = 1
            Me.lblSubtitle.Text = "Pilih nilai pada skala 1–5 untuk setiap Pertanyaan."
            '
            'lblDosenInfo
            '
            Me.lblDosenInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblDosenInfo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
            Me.lblDosenInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
            Me.lblDosenInfo.Location = New System.Drawing.Point(604, 16)
            Me.lblDosenInfo.Name = "lblDosenInfo"
            Me.lblDosenInfo.Size = New System.Drawing.Size(532, 22)
            Me.lblDosenInfo.TabIndex = 2
            Me.lblDosenInfo.Text = "Dosen: -"
            Me.lblDosenInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblMatkulInfo
            '
            Me.lblMatkulInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblMatkulInfo.Font = New System.Drawing.Font("Segoe UI", 8.5!)
            Me.lblMatkulInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
            Me.lblMatkulInfo.Location = New System.Drawing.Point(604, 41)
            Me.lblMatkulInfo.Name = "lblMatkulInfo"
            Me.lblMatkulInfo.Size = New System.Drawing.Size(532, 20)
            Me.lblMatkulInfo.TabIndex = 3
            Me.lblMatkulInfo.Text = "Mata Kuliah: - | Periode EDOM: -"
            Me.lblMatkulInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'pnlBody
            '
            Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlBody.Controls.Add(Me.pnlMatrixCard)
            Me.pnlBody.Controls.Add(Me.pnlTabSpacer)
            Me.pnlBody.Controls.Add(Me.tblKompetensiTabs)
            Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBody.Location = New System.Drawing.Point(0, 78)
            Me.pnlBody.Name = "pnlBody"
            Me.pnlBody.Padding = New System.Windows.Forms.Padding(24, 16, 24, 16)
            Me.pnlBody.Size = New System.Drawing.Size(1160, 594)
            Me.pnlBody.TabIndex = 1
            '
            'tblKompetensiTabs
            '
            Me.tblKompetensiTabs.ColumnCount = 4
            Me.tblKompetensiTabs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tblKompetensiTabs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tblKompetensiTabs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tblKompetensiTabs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tblKompetensiTabs.Dock = System.Windows.Forms.DockStyle.Top
            Me.tblKompetensiTabs.Location = New System.Drawing.Point(24, 16)
            Me.tblKompetensiTabs.Name = "tblKompetensiTabs"
            Me.tblKompetensiTabs.RowCount = 1
            Me.tblKompetensiTabs.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tblKompetensiTabs.Size = New System.Drawing.Size(1112, 46)
            Me.tblKompetensiTabs.TabIndex = 0
            '
            'pnlTabSpacer
            '
            Me.pnlTabSpacer.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlTabSpacer.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlTabSpacer.Location = New System.Drawing.Point(24, 62)
            Me.pnlTabSpacer.Name = "pnlTabSpacer"
            Me.pnlTabSpacer.Size = New System.Drawing.Size(1112, 12)
            Me.pnlTabSpacer.TabIndex = 1
            '
            'pnlMatrixCard
            '
            Me.pnlMatrixCard.BackColor = System.Drawing.Color.White
            Me.pnlMatrixCard.Controls.Add(Me.pnlFlowHost)
            Me.pnlMatrixCard.Controls.Add(Me.pnlMatrixHeaderHost)
            Me.pnlMatrixCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlMatrixCard.Location = New System.Drawing.Point(24, 74)
            Me.pnlMatrixCard.Name = "pnlMatrixCard"
            Me.pnlMatrixCard.Padding = New System.Windows.Forms.Padding(1, 1, 1, 1)
            Me.pnlMatrixCard.Size = New System.Drawing.Size(1112, 504)
            Me.pnlMatrixCard.TabIndex = 2
            '
            'pnlMatrixHeaderHost
            '
            Me.pnlMatrixHeaderHost.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
            Me.pnlMatrixHeaderHost.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlMatrixHeaderHost.Location = New System.Drawing.Point(1, 1)
            Me.pnlMatrixHeaderHost.Name = "pnlMatrixHeaderHost"
            Me.pnlMatrixHeaderHost.Size = New System.Drawing.Size(1110, 52)
            Me.pnlMatrixHeaderHost.TabIndex = 0
            '
            'pnlFlowHost
            '
            Me.pnlFlowHost.BackColor = System.Drawing.Color.White
            Me.pnlFlowHost.Controls.Add(Me.flowSosial)
            Me.pnlFlowHost.Controls.Add(Me.flowKepribadian)
            Me.pnlFlowHost.Controls.Add(Me.flowPedagogik)
            Me.pnlFlowHost.Controls.Add(Me.flowProfesional)
            Me.pnlFlowHost.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlFlowHost.Location = New System.Drawing.Point(1, 53)
            Me.pnlFlowHost.Name = "pnlFlowHost"
            Me.pnlFlowHost.Size = New System.Drawing.Size(1110, 450)
            Me.pnlFlowHost.TabIndex = 1
            '
            'flowProfesional
            '
            Me.flowProfesional.AutoScroll = True
            Me.flowProfesional.BackColor = System.Drawing.Color.White
            Me.flowProfesional.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowProfesional.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowProfesional.Location = New System.Drawing.Point(0, 0)
            Me.flowProfesional.Name = "flowProfesional"
            Me.flowProfesional.Size = New System.Drawing.Size(1110, 450)
            Me.flowProfesional.TabIndex = 1
            Me.flowProfesional.Visible = False
            Me.flowProfesional.WrapContents = False
            '
            'flowPedagogik
            '
            Me.flowPedagogik.AutoScroll = True
            Me.flowPedagogik.BackColor = System.Drawing.Color.White
            Me.flowPedagogik.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowPedagogik.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowPedagogik.Location = New System.Drawing.Point(0, 0)
            Me.flowPedagogik.Name = "flowPedagogik"
            Me.flowPedagogik.Size = New System.Drawing.Size(1110, 450)
            Me.flowPedagogik.TabIndex = 0
            Me.flowPedagogik.WrapContents = False
            '
            'flowKepribadian
            '
            Me.flowKepribadian.AutoScroll = True
            Me.flowKepribadian.BackColor = System.Drawing.Color.White
            Me.flowKepribadian.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowKepribadian.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowKepribadian.Location = New System.Drawing.Point(0, 0)
            Me.flowKepribadian.Name = "flowKepribadian"
            Me.flowKepribadian.Size = New System.Drawing.Size(1110, 450)
            Me.flowKepribadian.TabIndex = 2
            Me.flowKepribadian.Visible = False
            Me.flowKepribadian.WrapContents = False
            '
            'flowSosial
            '
            Me.flowSosial.AutoScroll = True
            Me.flowSosial.BackColor = System.Drawing.Color.White
            Me.flowSosial.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flowSosial.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flowSosial.Location = New System.Drawing.Point(0, 0)
            Me.flowSosial.Name = "flowSosial"
            Me.flowSosial.Size = New System.Drawing.Size(1110, 450)
            Me.flowSosial.TabIndex = 3
            Me.flowSosial.Visible = False
            Me.flowSosial.WrapContents = False
            '
            'pnlBottomBar
            '
            Me.pnlBottomBar.BackColor = System.Drawing.Color.White
            Me.pnlBottomBar.Controls.Add(Me.lblProgressCounter)
            Me.pnlBottomBar.Controls.Add(Me.btnSimpan)
            Me.pnlBottomBar.Controls.Add(Me.btnBatal)
            Me.pnlBottomBar.Controls.Add(Me.btnKeluar)
            Me.pnlBottomBar.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlBottomBar.Location = New System.Drawing.Point(0, 676)
            Me.pnlBottomBar.Name = "pnlBottomBar"
            Me.pnlBottomBar.Size = New System.Drawing.Size(1160, 64)
            Me.pnlBottomBar.TabIndex = 2
            '
            'lblProgressCounter
            '
            Me.lblProgressCounter.AutoSize = True
            Me.lblProgressCounter.Font = New System.Drawing.Font("Segoe UI Semibold", 9.25!, System.Drawing.FontStyle.Bold)
            Me.lblProgressCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
            Me.lblProgressCounter.Location = New System.Drawing.Point(24, 24)
            Me.lblProgressCounter.Name = "lblProgressCounter"
            Me.lblProgressCounter.Size = New System.Drawing.Size(218, 16)
            Me.lblProgressCounter.TabIndex = 0
            Me.lblProgressCounter.Text = "Terisi: 0 dari 0 Pertanyaan"
            '
            'btnKeluar
            '
            Me.btnKeluar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnKeluar.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnKeluar.Location = New System.Drawing.Point(684, 13)
            Me.btnKeluar.Name = "btnKeluar"
            Me.btnKeluar.Size = New System.Drawing.Size(150, 38)
            Me.btnKeluar.TabIndex = 1
            Me.btnKeluar.Text = "Keluar Kuisioner"
            '
            'btnBatal
            '
            Me.btnBatal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnBatal.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnBatal.Location = New System.Drawing.Point(846, 13)
            Me.btnBatal.Name = "btnBatal"
            Me.btnBatal.Size = New System.Drawing.Size(120, 38)
            Me.btnBatal.TabIndex = 2
            Me.btnBatal.Text = "Kembali"
            '
            'btnSimpan
            '
            Me.btnSimpan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnSimpan.Location = New System.Drawing.Point(978, 13)
            Me.btnSimpan.Name = "btnSimpan"
            Me.btnSimpan.Size = New System.Drawing.Size(158, 38)
            Me.btnSimpan.TabIndex = 3
            Me.btnSimpan.Text = "Lanjut"
            '
            'FormIsiKuesioner
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(1160, 740)
            Me.Controls.Add(Me.pnlBody)
            Me.Controls.Add(Me.pnlBottomBar)
            Me.Controls.Add(Me.pnlHeader)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.MinimumSize = New System.Drawing.Size(980, 640)
            Me.Name = "FormIsiKuesioner"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Kuesioner Evaluasi Dosen Oleh Mahasiswa (EDOM)"
            Me.pnlHeader.ResumeLayout(False)
            Me.pnlHeader.PerformLayout()
            Me.pnlBody.ResumeLayout(False)
            Me.pnlMatrixCard.ResumeLayout(False)
            Me.pnlFlowHost.ResumeLayout(False)
            Me.pnlBottomBar.ResumeLayout(False)
            Me.pnlBottomBar.PerformLayout()
            Me.ResumeLayout(False)

        End Sub
    End Class
End Namespace
