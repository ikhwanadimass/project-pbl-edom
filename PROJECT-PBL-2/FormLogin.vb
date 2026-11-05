Imports System.Data.SqlClient

Public Class FormLogin

    ' Sesuaikan server dan nama database
    Private ReadOnly connString As String =
        "Data Source=DESKTOP-LVD5H57\SQLEXPRESS;Initial Catalog=db_pbl;Integrated Security=True"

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
        Dim nim As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text

        If nim = "" OrElse password = "" Then
            MessageBox.Show("NIM dan Password harus diisi!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim query As String =
                    "SELECT COUNT(*) FROM users WHERE nim = @nim AND password = @password"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", nim)
                    cmd.Parameters.AddWithValue("@password", password)

                    Dim hasil As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If hasil > 0 Then
                        MessageBox.Show("Login berhasil!", "Sukses",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)

                        Dim formDosen As New HalamanDosen()
                        formDosen.IdDosen = nim
                        formDosen.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("NIM atau Password salah!", "Login Gagal",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                        TextBox2.Clear()
                        TextBox2.Focus()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal terhubung ke database: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class