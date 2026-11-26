Imports System.Linq
Imports System.Windows.Forms

Namespace Modules
    Public Module ModSession
        ' New EDOM session fields (Task 2)
        Public CurrentUser As String = ""
        Public Token As String = ""
        Public Role As String = ""
        Public UserId As String = ""
        Public Nama As String = ""
        Public Kelas As String = ""

        ' Legacy fields still used by existing forms
        Public CurrentNIM As String = ""
        Public CurrentNama As String = ""
        Public CurrentRole As String = ""
        Public CurrentSemester As String = "2026/2027-Ganjil"
        Public IsKuisionerOpen As Boolean = True

        Public Sub Clear()
            CurrentUser = ""
            Token = ""
            Role = ""
            UserId = ""
            Nama = ""
            Kelas = ""
            CurrentNIM = ""
            CurrentNama = ""
            CurrentRole = ""
            CurrentSemester = "2026/2027-Ganjil"
            IsKuisionerOpen = True
        End Sub

        Public Sub LogoutToLogin(currentForm As Form)
            Clear()
            ApiService.SetToken(Nothing)
            ApiService.SetApiKey(Nothing)

            Dim loginForm As FormLogin = Application.OpenForms.OfType(Of FormLogin)().FirstOrDefault()
            If loginForm Is Nothing OrElse loginForm.IsDisposed Then
                loginForm = New FormLogin()
            End If
            loginForm.ResetForm()
            loginForm.Show()
            loginForm.Activate()

            If currentForm IsNot Nothing AndAlso Not currentForm.IsDisposed Then
                currentForm.Close()
            End If
        End Sub
    End Module
End Namespace
