Imports System.Windows.Forms

Namespace Modules
    Public Module AdminApiHelper
        Public Const AdminApiKey As String = "dev-admin-key"

        Public Sub AktifkanApiKey()
            ApiService.SetApiKey(AdminApiKey)
        End Sub

        Public Sub NonaktifkanApiKey()
            ApiService.SetApiKey(Nothing)
        End Sub

        Public Sub TampilkanError(aksi As String, ex As Exception)
            Dim apiEx = TryCast(ex, ApiService.ApiException)
            If apiEx IsNot Nothing Then
                MessageBox.Show($"{aksi}: {apiEx.ResponseContent}", "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show($"{aksi}: {ex.Message}", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub
    End Module
End Namespace
