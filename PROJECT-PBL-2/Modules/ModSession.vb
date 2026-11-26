Imports System.Linq
Imports System.Windows.Forms

Namespace Modules
    Public Module ModSession
        ' Canonical EDOM session fields
        Public CurrentUser As String = ""
        Public Token As String = ""
        Public Role As String = ""
        Public UserId As String = ""
        Public Nama As String = ""
        Public Kelas As String = ""
        Public CurrentSemester As String = "2026/2027-Ganjil"
        Public IsKuisionerOpen As Boolean = True

        ' Legacy property wrappers pointing to canonical fields (zero duplicate state)
        Public Property CurrentNIM As String
            Get
                Return UserId
            End Get
            Set(value As String)
                UserId = value
            End Set
        End Property

        Public Property CurrentNama As String
            Get
                Return Nama
            End Get
            Set(value As String)
                Nama = value
            End Set
        End Property

        Public Property CurrentRole As String
            Get
                If String.IsNullOrEmpty(Role) Then Return ""
                Return StrConv(Role, VbStrConv.ProperCase)
            End Get
            Set(value As String)
                Role = If(value, "").ToLowerInvariant()
            End Set
        End Property

        Public Sub Clear()
            CurrentUser = ""
            Token = ""
            Role = ""
            UserId = ""
            Nama = ""
            Kelas = ""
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
