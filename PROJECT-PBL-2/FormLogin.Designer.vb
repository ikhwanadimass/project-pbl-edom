<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLogin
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
        Me.pnlCard = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.pnlDivider = New System.Windows.Forms.Panel()
        Me.lblIdentifier = New System.Windows.Forms.Label()
        Me.pnlInputId = New System.Windows.Forms.Panel()
        Me.txtIdentifier = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.pnlInputPwd = New System.Windows.Forms.Panel()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.chkShowPassword = New System.Windows.Forms.CheckBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.lblFooter = New System.Windows.Forms.Label()
        Me.pnlCard.SuspendLayout()
        Me.pnlInputId.SuspendLayout()
        Me.pnlInputPwd.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlCard
        '
        Me.pnlCard.BackColor = System.Drawing.Color.White
        Me.pnlCard.Controls.Add(Me.lblJudul)
        Me.pnlCard.Controls.Add(Me.lblSubjudul)
        Me.pnlCard.Controls.Add(Me.pnlDivider)
        Me.pnlCard.Controls.Add(Me.lblIdentifier)
        Me.pnlCard.Controls.Add(Me.pnlInputId)
        Me.pnlCard.Controls.Add(Me.lblPassword)
        Me.pnlCard.Controls.Add(Me.pnlInputPwd)
        Me.pnlCard.Controls.Add(Me.chkShowPassword)
        Me.pnlCard.Controls.Add(Me.btnLogin)
        Me.pnlCard.Location = New System.Drawing.Point(36, 28)
        Me.pnlCard.Name = "pnlCard"
        Me.pnlCard.Size = New System.Drawing.Size(376, 386)
        Me.pnlCard.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(24, 28)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(328, 34)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "PORTAL EDOM"
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSubjudul
        '
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSubjudul.Location = New System.Drawing.Point(24, 62)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Size = New System.Drawing.Size(328, 20)
        Me.lblSubjudul.TabIndex = 1
        Me.lblSubjudul.Text = "Evaluasi Dosen Oleh Mahasiswa"
        Me.lblSubjudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlDivider
        '
        Me.pnlDivider.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.pnlDivider.Location = New System.Drawing.Point(28, 96)
        Me.pnlDivider.Name = "pnlDivider"
        Me.pnlDivider.Size = New System.Drawing.Size(320, 1)
        Me.pnlDivider.TabIndex = 2
        '
        'lblIdentifier
        '
        Me.lblIdentifier.AutoSize = True
        Me.lblIdentifier.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIdentifier.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblIdentifier.Location = New System.Drawing.Point(28, 114)
        Me.lblIdentifier.Name = "lblIdentifier"
        Me.lblIdentifier.Size = New System.Drawing.Size(64, 15)
        Me.lblIdentifier.TabIndex = 3
        Me.lblIdentifier.Text = "NIM / NIP"
        '
        'pnlInputId
        '
        Me.pnlInputId.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlInputId.Controls.Add(Me.txtIdentifier)
        Me.pnlInputId.Location = New System.Drawing.Point(28, 136)
        Me.pnlInputId.Name = "pnlInputId"
        Me.pnlInputId.Size = New System.Drawing.Size(320, 40)
        Me.pnlInputId.TabIndex = 4
        '
        'txtIdentifier
        '
        Me.txtIdentifier.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtIdentifier.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtIdentifier.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtIdentifier.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.txtIdentifier.Location = New System.Drawing.Point(12, 10)
        Me.txtIdentifier.Name = "txtIdentifier"
        Me.txtIdentifier.Size = New System.Drawing.Size(296, 19)
        Me.txtIdentifier.TabIndex = 0
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblPassword.Location = New System.Drawing.Point(28, 192)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(62, 15)
        Me.lblPassword.TabIndex = 5
        Me.lblPassword.Text = "Password"
        '
        'pnlInputPwd
        '
        Me.pnlInputPwd.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlInputPwd.Controls.Add(Me.txtPassword)
        Me.pnlInputPwd.Location = New System.Drawing.Point(28, 214)
        Me.pnlInputPwd.Name = "pnlInputPwd"
        Me.pnlInputPwd.Size = New System.Drawing.Size(320, 40)
        Me.pnlInputPwd.TabIndex = 6
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.txtPassword.Location = New System.Drawing.Point(12, 10)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(296, 19)
        Me.txtPassword.TabIndex = 0
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'chkShowPassword
        '
        Me.chkShowPassword.AutoSize = True
        Me.chkShowPassword.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkShowPassword.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.chkShowPassword.Location = New System.Drawing.Point(28, 268)
        Me.chkShowPassword.Name = "chkShowPassword"
        Me.chkShowPassword.Size = New System.Drawing.Size(125, 19)
        Me.chkShowPassword.TabIndex = 7
        Me.chkShowPassword.Text = "Tampilkan Password"
        Me.chkShowPassword.UseVisualStyleBackColor = True
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.Location = New System.Drawing.Point(28, 306)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(320, 44)
        Me.btnLogin.TabIndex = 8
        Me.btnLogin.Text = "Masuk"
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'lblFooter
        '
        Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(115, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblFooter.Location = New System.Drawing.Point(36, 426)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.Size = New System.Drawing.Size(376, 18)
        Me.lblFooter.TabIndex = 1
        Me.lblFooter.Text = "Gunakan akun NIM / NIP terdaftar untuk masuk"
        Me.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FormLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(448, 464)
        Me.Controls.Add(Me.lblFooter)
        Me.Controls.Add(Me.pnlCard)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FormLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login - Portal EDOM"
        Me.pnlCard.ResumeLayout(False)
        Me.pnlCard.PerformLayout()
        Me.pnlInputId.ResumeLayout(False)
        Me.pnlInputId.PerformLayout()
        Me.pnlInputPwd.ResumeLayout(False)
        Me.pnlInputPwd.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlCard As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents pnlDivider As System.Windows.Forms.Panel
    Friend WithEvents lblIdentifier As System.Windows.Forms.Label
    Friend WithEvents pnlInputId As System.Windows.Forms.Panel
    Friend WithEvents txtIdentifier As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents pnlInputPwd As System.Windows.Forms.Panel
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents chkShowPassword As System.Windows.Forms.CheckBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents lblFooter As System.Windows.Forms.Label
End Class
