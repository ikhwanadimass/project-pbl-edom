Public Class FormMahasiswaPlaceholder
    Inherits System.Windows.Forms.Form

    Private Sub InitializeComponent()
        Dim lbl As New System.Windows.Forms.Label()
        lbl.Text = "Halaman Mahasiswa - Dalam Persiapan Tim PBL"
        lbl.Dock = System.Windows.Forms.DockStyle.Fill
        lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        lbl.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Controls.Add(lbl)
        Me.Text = "Portal Mahasiswa"
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub
End Class
