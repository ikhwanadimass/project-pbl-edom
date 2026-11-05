Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms
Imports PROJECT_PBL_2.Modules
Imports PROJECT_PBL_2.Forms.Mahasiswa

Public Class FormLogin

    Private ReadOnly colorPrimary As Color = Color.FromArgb(37, 99, 235)       ' #2563EB
    Private ReadOnly colorPrimaryHover As Color = Color.FromArgb(29, 78, 216)  ' #1D4ED8
    Private ReadOnly colorBorder As Color = Color.FromArgb(226, 232, 240)       ' #E2E8F0

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.AcceptButton = btnLogin
        txtPassword.UseSystemPasswordChar = True
        txtIdentifier.Focus()
    End Sub

    Private Sub pnlCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint
        ' Gambar border tipis halus 1px mengelilingi kartu login
        Using pen As New Pen(colorBorder, 1)
            e.Graphics.DrawRectangle(pen, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1)
        End Using
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter
        btnLogin.BackColor = colorPrimaryHover
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = colorPrimary
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim inputUser As String = txtIdentifier.Text.Trim()
        Dim username As String = inputUser.ToLower()
        Dim password As String = txtPassword.Text.Trim()

        ' Validasi input kosong
        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("NIM/NIP dan Password harus diisi!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' ================= 1. COBA LOGIN DATABASE SQL SERVER =================
        Try
            Using conn As New SqlConnection(ModKoneksi.ConnString)
                conn.Open()
                Dim query As String = "SELECT nim, nama FROM users WHERE nim = @nim AND password = @password"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", inputUser)
                    cmd.Parameters.AddWithValue("@password", password)

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim dbNim As String = reader("nim").ToString()
                            Dim dbNama As String = reader("nama").ToString()

                            ModSession.CurrentNIM = dbNim
                            ModSession.CurrentNama = dbNama

                            ' Deteksi role berdasarkan format NIP atau username
                            If username = "admin" OrElse dbNim.ToLower().StartsWith("adm") Then
                                ModSession.CurrentRole = "Admin"
                                Dim formAdmin As New FormUtamaAdmin()
                                formAdmin.Show()
                                Me.Hide()
                                Return
                            ElseIf username.StartsWith("19") OrElse username.StartsWith("dosen") Then
                                ModSession.CurrentRole = "Dosen"
                                Dim formDosen As New HalamanDosen()
                                formDosen.IdDosen = dbNim
                                formDosen.Show()
                                Me.Hide()
                                Return
                            Else
                                ModSession.CurrentRole = "Mahasiswa"
                                Dim formMhs As New FormMahasiswaDashboard()
                                formMhs.Show()
                                Me.Hide()
                                Return
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Database offline / belum siap -> Lanjut ke fallback autentikasi lokal
        End Try

        ' ================= 2. FALLBACK AUTENTIKASI LOKAL =================
        ' A. Role Admin
        If username = "admin" AndAlso (password = "admin" OrElse password = "123" OrElse password = "admin123") Then
            ModSession.CurrentNIM = "ADMIN01"
            ModSession.CurrentNama = "Administrator"
            ModSession.CurrentRole = "Admin"

            Dim formAdmin As New FormUtamaAdmin()
            formAdmin.Show()
            Me.Hide()
            Return
        End If

        ' B. Role Dosen (NIP / username dosen)
        Dim isDosenUser As Boolean = (username = "dosen" OrElse username = "dosen01" OrElse username.StartsWith("19"))
        Dim isDosenPass As Boolean = (password = "123" OrElse password = "dosen" OrElse password = "dosen123" OrElse password = "password")

        If isDosenUser AndAlso isDosenPass Then
            ModSession.CurrentNIM = If(username = "dosen", "19750101", inputUser)
            ModSession.CurrentNama = "Dr. Budi Santoso, M.Kom (Dosen)"
            ModSession.CurrentRole = "Dosen"

            Dim formDosen As New HalamanDosen()
            formDosen.IdDosen = ModSession.CurrentNIM
            formDosen.Show()
            Me.Hide()
            Return
        End If

        ' C. Role Mahasiswa (NIM mahasiswa)
        Dim isMahasiswaUser As Boolean = (username = "mhs" OrElse username = "mahasiswa" OrElse
                                          username = "2507411056" OrElse
                                          username.StartsWith("23") OrElse username.StartsWith("24") OrElse
                                          username.StartsWith("25") OrElse username.StartsWith("26"))

        Dim isMahasiswaPass As Boolean = (password = "123" OrElse password = "mhs" OrElse password = "mahasiswa" OrElse password = "password")

        If isMahasiswaUser AndAlso isMahasiswaPass Then
            Dim namaMhs As String = "Mahasiswa"
            If username = "2507411056" Then
                namaMhs = "Danar Gading"
            ElseIf username = "2507411021" Then
                namaMhs = "Farhan Hariri"
            ElseIf username = "2507411088" Then
                namaMhs = "Muhamad Yogi Iswara"
            ElseIf username = "2507411059" Then
                namaMhs = "Muhammad Farhan"
            ElseIf username = "2507411022" Then
                namaMhs = "Muhammad Ikhwan"
            End If

            ModSession.CurrentNIM = inputUser
            ModSession.CurrentNama = namaMhs & " (Mahasiswa)"
            ModSession.CurrentRole = "Mahasiswa"

            Dim formMhs As New FormMahasiswaDashboard()
            formMhs.Show()
            Me.Hide()
            Return
        End If

        ' ================= GAGAL LOGIN =================
        MessageBox.Show("NIM/NIP atau Password salah. Silakan periksa kembali.", "Gagal Masuk",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        txtPassword.Clear()
        txtPassword.Focus()
    End Sub

End Class
