<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUtamaAdmin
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
        Me.panelSidebar = New System.Windows.Forms.Panel()
        Me.panelNavBottom = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.panelNavMenu = New System.Windows.Forms.Panel()
        Me.btnRiwayat = New System.Windows.Forms.Button()
        Me.btnKelolaPertanyaan = New System.Windows.Forms.Button()
        Me.btnKelolaEdom = New System.Windows.Forms.Button()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.panelBrand = New System.Windows.Forms.Panel()
        Me.lblBrandSubtitle = New System.Windows.Forms.Label()
        Me.lblBrandTitle = New System.Windows.Forms.Label()
        Me.panelHeader = New System.Windows.Forms.Panel()
        Me.lblUserInfo = New System.Windows.Forms.Label()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.panelKonten = New System.Windows.Forms.Panel()
        Me.panelSidebar.SuspendLayout()
        Me.panelNavBottom.SuspendLayout()
        Me.panelNavMenu.SuspendLayout()
        Me.panelBrand.SuspendLayout()
        Me.panelHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelSidebar
        '
        Me.panelSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.panelSidebar.Controls.Add(Me.panelNavMenu)
        Me.panelSidebar.Controls.Add(Me.panelNavBottom)
        Me.panelSidebar.Controls.Add(Me.panelBrand)
        Me.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelSidebar.Location = New System.Drawing.Point(0, 0)
        Me.panelSidebar.Name = "panelSidebar"
        Me.panelSidebar.Size = New System.Drawing.Size(230, 700)
        Me.panelSidebar.TabIndex = 0
        '
        'panelBrand
        '
        Me.panelBrand.Controls.Add(Me.lblBrandSubtitle)
        Me.panelBrand.Controls.Add(Me.lblBrandTitle)
        Me.panelBrand.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelBrand.Location = New System.Drawing.Point(0, 0)
        Me.panelBrand.Name = "panelBrand"
        Me.panelBrand.Size = New System.Drawing.Size(230, 80)
        Me.panelBrand.TabIndex = 0
        '
        'lblBrandTitle
        '
        Me.lblBrandTitle.AutoSize = True
        Me.lblBrandTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrandTitle.ForeColor = System.Drawing.Color.White
        Me.lblBrandTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblBrandTitle.Name = "lblBrandTitle"
        Me.lblBrandTitle.Size = New System.Drawing.Size(117, 25)
        Me.lblBrandTitle.TabIndex = 0
        Me.lblBrandTitle.Text = "EDOM APP"
        '
        'lblBrandSubtitle
        '
        Me.lblBrandSubtitle.AutoSize = True
        Me.lblBrandSubtitle.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.lblBrandSubtitle.Location = New System.Drawing.Point(21, 46)
        Me.lblBrandSubtitle.Name = "lblBrandSubtitle"
        Me.lblBrandSubtitle.Size = New System.Drawing.Size(130, 15)
        Me.lblBrandSubtitle.TabIndex = 1
        Me.lblBrandSubtitle.Text = "Administrator Portal"
        '
        'panelNavMenu
        '
        Me.panelNavMenu.Controls.Add(Me.btnRiwayat)
        Me.panelNavMenu.Controls.Add(Me.btnKelolaPertanyaan)
        Me.panelNavMenu.Controls.Add(Me.btnKelolaEdom)
        Me.panelNavMenu.Controls.Add(Me.btnDashboard)
        Me.panelNavMenu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelNavMenu.Location = New System.Drawing.Point(0, 80)
        Me.panelNavMenu.Name = "panelNavMenu"
        Me.panelNavMenu.Padding = New System.Windows.Forms.Padding(10, 15, 10, 10)
        Me.panelNavMenu.Size = New System.Drawing.Size(230, 560)
        Me.panelNavMenu.TabIndex = 1
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.Location = New System.Drawing.Point(10, 15)
        Me.btnDashboard.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(210, 44)
        Me.btnDashboard.TabIndex = 0
        Me.btnDashboard.Text = "  📊   Dashboard"
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnKelolaEdom
        '
        Me.btnKelolaEdom.BackColor = System.Drawing.Color.Transparent
        Me.btnKelolaEdom.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKelolaEdom.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnKelolaEdom.FlatAppearance.BorderSize = 0
        Me.btnKelolaEdom.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKelolaEdom.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKelolaEdom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnKelolaEdom.Location = New System.Drawing.Point(10, 67)
        Me.btnKelolaEdom.Margin = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.btnKelolaEdom.Name = "btnKelolaEdom"
        Me.btnKelolaEdom.Size = New System.Drawing.Size(210, 44)
        Me.btnKelolaEdom.TabIndex = 1
        Me.btnKelolaEdom.Text = "  📝   Kelola EDOM"
        Me.btnKelolaEdom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKelolaEdom.UseVisualStyleBackColor = False
        '
        'btnKelolaPertanyaan
        '
        Me.btnKelolaPertanyaan.BackColor = System.Drawing.Color.Transparent
        Me.btnKelolaPertanyaan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKelolaPertanyaan.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnKelolaPertanyaan.FlatAppearance.BorderSize = 0
        Me.btnKelolaPertanyaan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKelolaPertanyaan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKelolaPertanyaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnKelolaPertanyaan.Location = New System.Drawing.Point(10, 111)
        Me.btnKelolaPertanyaan.Margin = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.btnKelolaPertanyaan.Name = "btnKelolaPertanyaan"
        Me.btnKelolaPertanyaan.Size = New System.Drawing.Size(210, 44)
        Me.btnKelolaPertanyaan.TabIndex = 2
        Me.btnKelolaPertanyaan.Text = "  📋   Kelola Pertanyaan"
        Me.btnKelolaPertanyaan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKelolaPertanyaan.UseVisualStyleBackColor = False
        '
        'btnRiwayat
        '
        Me.btnRiwayat.BackColor = System.Drawing.Color.Transparent
        Me.btnRiwayat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRiwayat.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnRiwayat.FlatAppearance.BorderSize = 0
        Me.btnRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRiwayat.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRiwayat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnRiwayat.Location = New System.Drawing.Point(10, 119)
        Me.btnRiwayat.Margin = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.btnRiwayat.Name = "btnRiwayat"
        Me.btnRiwayat.Size = New System.Drawing.Size(210, 44)
        Me.btnRiwayat.TabIndex = 2
        Me.btnRiwayat.Text = "  📂   Riwayat & Review"
        Me.btnRiwayat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRiwayat.UseVisualStyleBackColor = False
        '
        'panelNavBottom
        '
        Me.panelNavBottom.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(126, Byte), Integer))
        Me.panelNavBottom.Controls.Add(Me.btnLogout)
        Me.panelNavBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelNavBottom.Location = New System.Drawing.Point(0, 640)
        Me.panelNavBottom.Name = "panelNavBottom"
        Me.panelNavBottom.Padding = New System.Windows.Forms.Padding(10)
        Me.panelNavBottom.Size = New System.Drawing.Size(230, 60)
        Me.panelNavBottom.TabIndex = 2
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(126, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(10, 10)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(210, 40)
        Me.btnLogout.TabIndex = 0
        Me.btnLogout.Text = "🚪  Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'panelHeader
        '
        Me.panelHeader.BackColor = System.Drawing.Color.White
        Me.panelHeader.Controls.Add(Me.lblUserInfo)
        Me.panelHeader.Controls.Add(Me.lblPageTitle)
        Me.panelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelHeader.Location = New System.Drawing.Point(230, 0)
        Me.panelHeader.Name = "panelHeader"
        Me.panelHeader.Size = New System.Drawing.Size(970, 70)
        Me.panelHeader.TabIndex = 1
        '
        'lblPageTitle
        '
        Me.lblPageTitle.AutoSize = True
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblPageTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Size = New System.Drawing.Size(119, 30)
        Me.lblPageTitle.TabIndex = 0
        Me.lblPageTitle.Text = "Dashboard"
        '
        'lblUserInfo
        '
        Me.lblUserInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUserInfo.AutoSize = True
        Me.lblUserInfo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblUserInfo.Location = New System.Drawing.Point(680, 26)
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Size = New System.Drawing.Size(265, 17)
        Me.lblUserInfo.TabIndex = 1
        Me.lblUserInfo.Text = "👤 Danar Gading (Admin) | 2026/2027-Ganjil"
        Me.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'panelKonten
        '
        Me.panelKonten.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.panelKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelKonten.Location = New System.Drawing.Point(230, 70)
        Me.panelKonten.Name = "panelKonten"
        Me.panelKonten.Size = New System.Drawing.Size(970, 630)
        Me.panelKonten.TabIndex = 2
        '
        'FormUtamaAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 700)
        Me.Controls.Add(Me.panelKonten)
        Me.Controls.Add(Me.panelHeader)
        Me.Controls.Add(Me.panelSidebar)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MinimumSize = New System.Drawing.Size(1000, 600)
        Me.Name = "FormUtamaAdmin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistem Evaluasi Dosen Oleh Mahasiswa (EDOM) - Administrator"
        Me.panelSidebar.ResumeLayout(False)
        Me.panelNavBottom.ResumeLayout(False)
        Me.panelNavMenu.ResumeLayout(False)
        Me.panelBrand.ResumeLayout(False)
        Me.panelBrand.PerformLayout()
        Me.panelHeader.ResumeLayout(False)
        Me.panelHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelSidebar As System.Windows.Forms.Panel
    Friend WithEvents panelBrand As System.Windows.Forms.Panel
    Friend WithEvents lblBrandTitle As System.Windows.Forms.Label
    Friend WithEvents lblBrandSubtitle As System.Windows.Forms.Label
    Friend WithEvents panelNavMenu As System.Windows.Forms.Panel
    Friend WithEvents btnDashboard As System.Windows.Forms.Button
    Friend WithEvents btnKelolaEdom As System.Windows.Forms.Button
    Friend WithEvents btnKelolaPertanyaan As System.Windows.Forms.Button
    Friend WithEvents btnRiwayat As System.Windows.Forms.Button
    Friend WithEvents panelNavBottom As System.Windows.Forms.Panel
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents panelHeader As System.Windows.Forms.Panel
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents lblUserInfo As System.Windows.Forms.Label
    Friend WithEvents panelKonten As System.Windows.Forms.Panel
End Class
