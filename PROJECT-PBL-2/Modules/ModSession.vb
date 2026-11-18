Namespace Modules
    Public Module ModSession
        ' New EDOM session fields (Task 2)
        Public CurrentUser As String = ""
        Public Token As String = ""
        Public Role As String = ""
        Public UserId As String = ""

        ' Legacy fields still used by existing forms
        Public CurrentNIM As String = "ADMIN01"
        Public CurrentNama As String = "Danar Gading (Admin)"
        Public CurrentRole As String = "Admin"
        Public CurrentSemester As String = "2026/2027-Ganjil"
        Public IsKuisionerOpen As Boolean = True
    End Module
End Namespace
