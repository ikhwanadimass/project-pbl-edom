Imports PROJECT_PBL_2.Modules

Public Class FormUtamaAdmin
    Inherits System.Windows.Forms.Form

    Private currentChildForm As Form = Nothing
    Private currentNavButton As Button = Nothing

    Private Sub FormUtamaAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        lblUserInfo.Text = "👤 " & ModSession.CurrentNama & " | " & ModSession.CurrentSemester
        SetActiveButton(btnDashboard, "Dashboard Utama")
        BukaHalaman(New FormAdminDashboard())
    End Sub

    ' Prosedur untuk memuat child form ke dalam panelKonten
    Public Sub BukaHalaman(ByVal childForm As Form)
        If currentChildForm IsNot Nothing Then
            currentChildForm.Close()
            panelKonten.Controls.Remove(currentChildForm)
            currentChildForm.Dispose()
        End If

        currentChildForm = childForm
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        panelKonten.Controls.Add(childForm)
        panelKonten.Tag = childForm
        childForm.BringToFront()
        childForm.Show()
    End Sub

    Private Sub SetActiveButton(ByVal btn As Button, ByVal pageTitle As String)
        ' Reset warna tombol navigasi lainnya
        btnDashboard.BackColor = Color.Transparent
        btnDashboard.ForeColor = ModTheme.ColorSidebarText
        btnKelolaEdom.BackColor = Color.Transparent
        btnKelolaEdom.ForeColor = ModTheme.ColorSidebarText
        btnRiwayat.BackColor = Color.Transparent
        btnRiwayat.ForeColor = ModTheme.ColorSidebarText

        ' Aktifkan tombol yang dipilih
        currentNavButton = btn
        currentNavButton.BackColor = ModTheme.ColorSidebarActive
        currentNavButton.ForeColor = Color.White

        lblPageTitle.Text = pageTitle
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        SetActiveButton(btnDashboard, "Dashboard Utama")
        BukaHalaman(New FormAdminDashboard())
    End Sub

    Private Sub btnKelolaEdom_Click(sender As Object, e As EventArgs) Handles btnKelolaEdom.Click
        SetActiveButton(btnKelolaEdom, "Kelola Data EDOM")
        BukaHalaman(New FormAdminKelolaEdom())
    End Sub

    Private Sub btnRiwayat_Click(sender As Object, e As EventArgs) Handles btnRiwayat.Click
        SetActiveButton(btnRiwayat, "Riwayat & Review Kuisioner")
        BukaHalaman(New FormAdminRiwayatEdom())
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim dialogResult As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar dari sistem?",
            "Konfirmasi Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If dialogResult = DialogResult.Yes Then
            Me.Hide()
            Dim formLogin As New FormLogin()
            formLogin.Show()
        End If
    End Sub

    Private Sub FormUtamaAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

End Class

