Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Net.Http
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Forms.Mahasiswa
Imports PROJECT_PBL_2.Modules

Public Class FormLogin

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.AcceptButton = btnLogin
        Me.BackColor = ModTheme.ColorContentBg

        ModTheme.EnableDoubleBuffering(pnlCard)
        pnlCard.BackColor = ModTheme.ColorCardBg
        ModTheme.AttachCardBorder(pnlCard, ModTheme.ColorBorder, ModTheme.RadiusLoginCard)

        lblFormHeading.ForeColor = ModTheme.ColorTextPrimary
        lblFormSubheading.ForeColor = ModTheme.ColorTextSecondary
        pnlDivider.BackColor = ModTheme.ColorRowBorder
        lblIdentifier.ForeColor = ModTheme.ColorTextBody
        lblPassword.ForeColor = ModTheme.ColorTextBody
        chkShowPassword.ForeColor = ModTheme.ColorTextSecondary
        lblFooter.ForeColor = ModTheme.ColorTextMuted

        ModernUi.AttachModernInputBox(pnlInputId, txtIdentifier, UiIconKind.None, "Masukkan NIM atau NIP", ModTheme.RadiusControl)
        ModernUi.AttachModernInputBox(pnlInputPwd, txtPassword, UiIconKind.None, "Masukkan password", ModTheme.RadiusControl)
        ModTheme.StyleButtonPrimary(btnLogin)

        ModTheme.ApplyFormThemeFonts(Me)
        lblFormHeading.Font = ModTheme.GetDisplayFont(15.0F, FontStyle.Bold)

        txtPassword.UseSystemPasswordChar = True
        txtIdentifier.Focus()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Public Sub ResetForm()
        txtIdentifier.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        txtPassword.UseSystemPasswordChar = True
        btnLogin.Text = "Masuk"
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
        btnLogin.Text = "Memeriksa akun..."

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
            btnLogin.Text = "Masuk"
            btnLogin.Enabled = True
        End Try
    End Sub

End Class
