Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Net.Http
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Forms.Mahasiswa
Imports PROJECT_PBL_2.Modules

Public Class FormLogin

    Private Const EM_SETCUEBANNER As Integer = &H1501

    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function

    Private ReadOnly ColorInputIdleBg As Color = ColorTranslator.FromHtml("#F8FAFC")
    Private _isIdFocused As Boolean = False
    Private _isPwdFocused As Boolean = False

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.AcceptButton = btnLogin
        Me.BackColor = ModTheme.ColorContentBg

        pnlCard.BackColor = ModTheme.ColorCardBg
        lblJudul.ForeColor = ModTheme.ColorPrimary
        lblSubjudul.ForeColor = ModTheme.ColorTextSecondary
        pnlDivider.BackColor = ModTheme.ColorRowBorder
        lblIdentifier.ForeColor = ModTheme.ColorTextBody
        lblPassword.ForeColor = ModTheme.ColorTextBody
        txtIdentifier.ForeColor = ModTheme.ColorTextPrimary
        txtPassword.ForeColor = ModTheme.ColorTextPrimary
        chkShowPassword.ForeColor = ModTheme.ColorTextSecondary
        lblFooter.ForeColor = ModTheme.ColorTextMuted

        ModTheme.StyleButtonPrimary(btnLogin)
        ModTheme.ApplyFormThemeFonts(Me)
        lblJudul.Font = ModTheme.GetDisplayFont(17.0F, FontStyle.Bold)

        ApplyRoundedRegions()
        SetInputCueBanner(txtIdentifier, "Masukkan NIM atau NIP")
        SetInputCueBanner(txtPassword, "Masukkan password")

        txtPassword.UseSystemPasswordChar = True
        txtIdentifier.Focus()
    End Sub

    Private Sub ApplyRoundedRegions()
        Using cardPath = ModTheme.CreateRoundedPath(New Rectangle(0, 0, pnlCard.Width, pnlCard.Height), 14)
            pnlCard.Region = New Region(cardPath)
        End Using
        Using btnPath = ModTheme.CreateRoundedPath(New Rectangle(0, 0, btnLogin.Width, btnLogin.Height), 8)
            btnLogin.Region = New Region(btnPath)
        End Using
    End Sub

    Private Shared Sub SetInputCueBanner(tb As TextBox, placeholder As String)
        If tb.IsHandleCreated Then
            SendMessage(tb.Handle, EM_SETCUEBANNER, IntPtr.Zero, placeholder)
        Else
            AddHandler tb.HandleCreated, Sub(s, ev) SendMessage(tb.Handle, EM_SETCUEBANNER, IntPtr.Zero, placeholder)
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' Bayangan lembut bertingkat di belakang kartu login
        Dim baseRect As New Rectangle(pnlCard.Left, pnlCard.Top, pnlCard.Width, pnlCard.Height)
        For offset As Integer = 1 To 4
            Dim shadowRect As New Rectangle(baseRect.X - offset + 1, baseRect.Y + offset + 1, baseRect.Width + (offset - 1) * 2, baseRect.Height + (offset - 1) * 2)
            Dim alpha As Integer = Math.Max(4, 18 - offset * 4)
            Using path = ModTheme.CreateRoundedPath(shadowRect, 14 + offset)
                Using brush As New SolidBrush(Color.FromArgb(alpha, 15, 23, 42))
                    e.Graphics.FillPath(brush, path)
                End Using
            End Using
        Next
    End Sub

    Private Sub pnlCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' Aksen bar brand teal (#0C7D9E) di tepi atas kartu
        Using accentBrush As New SolidBrush(ModTheme.ColorPrimary)
            e.Graphics.FillRectangle(accentBrush, 0, 0, pnlCard.Width, 4)
        End Using

        ' Border halus membulat mengikuti Region kartu
        Using borderPath = ModTheme.CreateRoundedPath(New Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1), 14)
            Using pen As New Pen(ModTheme.ColorBorder, 1)
                e.Graphics.DrawPath(pen, borderPath)
            End Using
        End Using
    End Sub

    Private Sub PaintInputContainer(panel As Panel, isFocused As Boolean, e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, panel.Width - 1, panel.Height - 1)
        Dim bg As Color = If(isFocused, ModTheme.ColorCardBg, ColorInputIdleBg)
        Dim borderCol As Color = If(isFocused, ModTheme.ColorPrimary, ModTheme.ColorBorder)
        Dim borderWidth As Single = If(isFocused, 1.5F, 1.0F)

        Using path = ModTheme.CreateRoundedPath(rect, 8)
            Using fillBrush As New SolidBrush(bg)
                e.Graphics.FillPath(fillBrush, path)
            End Using
            Using borderPen As New Pen(borderCol, borderWidth)
                e.Graphics.DrawPath(borderPen, path)
            End Using
        End Using
    End Sub

    Private Sub pnlInputId_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputId.Paint
        PaintInputContainer(pnlInputId, _isIdFocused, e)
    End Sub

    Private Sub pnlInputPwd_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputPwd.Paint
        PaintInputContainer(pnlInputPwd, _isPwdFocused, e)
    End Sub

    Private Sub pnlInputId_Click(sender As Object, e As EventArgs) Handles pnlInputId.Click
        txtIdentifier.Focus()
    End Sub

    Private Sub pnlInputPwd_Click(sender As Object, e As EventArgs) Handles pnlInputPwd.Click
        txtPassword.Focus()
    End Sub

    Private Sub txtIdentifier_Enter(sender As Object, e As EventArgs) Handles txtIdentifier.Enter
        _isIdFocused = True
        txtIdentifier.BackColor = ModTheme.ColorCardBg
        pnlInputId.Invalidate()
    End Sub

    Private Sub txtIdentifier_Leave(sender As Object, e As EventArgs) Handles txtIdentifier.Leave
        _isIdFocused = False
        txtIdentifier.BackColor = ColorInputIdleBg
        pnlInputId.Invalidate()
    End Sub

    Private Sub txtPassword_Enter(sender As Object, e As EventArgs) Handles txtPassword.Enter
        _isPwdFocused = True
        txtPassword.BackColor = ModTheme.ColorCardBg
        pnlInputPwd.Invalidate()
    End Sub

    Private Sub txtPassword_Leave(sender As Object, e As EventArgs) Handles txtPassword.Leave
        _isPwdFocused = False
        txtPassword.BackColor = ColorInputIdleBg
        pnlInputPwd.Invalidate()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter
        btnLogin.BackColor = ModTheme.ColorPrimaryHover
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = ModTheme.ColorPrimary
    End Sub

    Public Sub ResetForm()
        txtIdentifier.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        txtPassword.UseSystemPasswordChar = True
        btnLogin.Enabled = True
        txtIdentifier.Focus()
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtIdentifier.Text.Trim().ToLower()
        Dim password As String = txtPassword.Text.Trim()

        ' Validasi input kosong
        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("NIM/NIP dan Password harus diisi!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        btnLogin.Enabled = False

        Try
            ' Panggil endpoint login FastAPI
            Dim payload As New With {Key .username = username, Key .password = password}
            Dim jsonResponse As String = Await ApiService.PostAsync("/auth/login", payload)

            Dim obj As JObject = JObject.Parse(jsonResponse)
            Dim token As String = obj("access_token").ToString()
            Dim role As String = obj("role").ToString()
            Dim nimNipToken As JToken = obj("nim_nip")
            Dim namaToken As JToken = obj("nama")
            Dim kelasToken As JToken = obj("kelas")
            Dim nimNip As String = If(nimNipToken IsNot Nothing AndAlso nimNipToken.Type <> JTokenType.Null AndAlso Not String.IsNullOrWhiteSpace(nimNipToken.ToString()), nimNipToken.ToString(), username)
            Dim nama As String = If(namaToken IsNot Nothing AndAlso namaToken.Type <> JTokenType.Null, namaToken.ToString(), username)
            Dim kelas As String = If(kelasToken IsNot Nothing AndAlso kelasToken.Type <> JTokenType.Null, kelasToken.ToString(), "")

            ' Simpan session (properti legacy CurrentNIM/CurrentNama/CurrentRole merujuk ke field kanonik)
            ModSession.CurrentUser = username
            ModSession.Token = token
            ModSession.Role = role
            ModSession.UserId = nimNip
            ModSession.Nama = nama
            ModSession.Kelas = kelas

            ApiService.SetToken(token)

            ' Arahkan ke dashboard sesuai role
            Select Case role.ToLowerInvariant()
                Case "admin"
                    Dim formAdmin As New FormUtamaAdmin()
                    formAdmin.Show()
                    Me.Hide()

                Case "dosen"
                    Dim formDosen As New HalamanDosen()
                    formDosen.IdDosen = ModSession.UserId
                    formDosen.Show()
                    Me.Hide()

                Case "mahasiswa"
                    Dim formMhs As New FormMahasiswaDashboard()
                    formMhs.Show()
                    Me.Hide()

                Case Else
                    MessageBox.Show("Role '" & role & "' tidak dikenali.", "Login Gagal",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Select

        Catch ex As HttpRequestException
            If ex.Message.Contains("401") Then
                MessageBox.Show("NIM/NIP atau Password salah. Silakan periksa kembali.", "Gagal Masuk",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Gagal terhubung ke server: " & ex.Message, "Kesalahan Koneksi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            txtPassword.Clear()
            txtPassword.Focus()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat login: " & ex.Message, "Kesalahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()

        Finally
            btnLogin.Enabled = True
        End Try
    End Sub

End Class
