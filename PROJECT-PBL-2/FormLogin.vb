Imports PROJECT_PBL_2.Modules
Imports PROJECT_PBL_2.Forms.Mahasiswa

Public Class FormLogin

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.UseSystemPasswordChar = True
        Me.AcceptButton = Button1
        Me.StartPosition = FormStartPosition.CenterScreen
        TextBox1.Focus()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        TextBox2.UseSystemPasswordChar = Not CheckBox1.Checked
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim username As String = TextBox1.Text.Trim().ToLower()
        Dim password As String = TextBox2.Text.Trim()

        If username = "" OrElse password = "" Then
            MessageBox.Show("NIM/Username dan Password harus diisi!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' ================= AKUN DUMMY LOGIN =================
        ' 1. Akun Admin
        If username = "admin" AndAlso (password = "admin" OrElse password = "123" OrElse password = "admin123") Then
            ModSession.CurrentNIM = "ADMIN01"
            ModSession.CurrentNama = "Danar Gading (Admin)"
            ModSession.CurrentRole = "Admin"

            MessageBox.Show("Login berhasil sebagai Administrator!", "Selamat Datang",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim formAdmin As New FormUtamaAdmin()
            formAdmin.Show()
            Me.Hide()
            Return
        End If

        ' 2. Akun Mahasiswa
        ' Menerima username "mhs", "mahasiswa", atau NIM mahasiswa (misal 2507411056, atau awalan 23/24/25/26)
        Dim isMahasiswaUser As Boolean = (username = "mhs" OrElse username = "mahasiswa" OrElse
                                          username = "2507411056" OrElse
                                          username.StartsWith("23") OrElse username.StartsWith("24") OrElse
                                          username.StartsWith("25") OrElse username.StartsWith("26"))

        Dim isMahasiswaPass As Boolean = (password = "123" OrElse password = "mhs" OrElse password = "mahasiswa" OrElse password = "password")

        If isMahasiswaUser AndAlso isMahasiswaPass Then
            Dim namaMhs As String = "Danar Gading"
            If username = "2507411021" Then
                namaMhs = "Farhan Hariri"
            ElseIf username = "2507411088" Then
                namaMhs = "Muhamad Yogi Iswara"
            ElseIf username = "2507411059" Then
                namaMhs = "Muhammad Farhan"
            ElseIf username = "2507411022" Then
                namaMhs = "Muhammad Ikhwan"
            End If

            ModSession.CurrentNIM = TextBox1.Text.Trim()
            ModSession.CurrentNama = namaMhs & " (Mahasiswa)"
            ModSession.CurrentRole = "Mahasiswa"

            MessageBox.Show("Login berhasil sebagai Mahasiswa: " & namaMhs & "!", "Selamat Datang",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim formMhs As New FormMahasiswaDashboard()
            formMhs.Show()
            Me.Hide()
            Return
        End If

        ' Gagal login
        MessageBox.Show("NIM/Username atau Password salah!" & vbCrLf & vbCrLf &
                        "Akun Demo:" & vbCrLf &
                        "• Admin: admin / admin" & vbCrLf &
                        "• Mahasiswa: 2507411056 / 123 (atau mhs / 123)",
                        "Login Gagal",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        TextBox2.Clear()
        TextBox2.Focus()
    End Sub

End Class
