Imports PROJECT_PBL_2.Modules

Public Class FormUtamaAdmin
    Inherits System.Windows.Forms.Form

    Private currentChildForm As Form = Nothing
    Private currentNavButton As Button = Nothing

    Private Sub FormUtamaAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.Equals(ModSession.Role, "admin", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show(
                "Akses ditolak. Halaman ini hanya dapat diakses oleh akun Admin.",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            Me.Hide()
            Dim formLogin As New FormLogin()
            formLogin.Show()
            Return
        End If

        Me.WindowState = FormWindowState.Maximized
        TerapkanTemaFigma()
        lblUserInfo.Text = "👤 " & ModSession.CurrentNama & " | " & ModSession.CurrentSemester
        SetActiveButton(btnDashboard, "Dashboard Utama")
        BukaHalaman(New FormAdminDashboard())
    End Sub

    Private Sub TerapkanTemaFigma()
        panelSidebar.BackColor = ModTheme.ColorSidebar
        panelNavBottom.BackColor = ModTheme.ColorSidebarFooter
        panelHeader.BackColor = ModTheme.ColorHeader
        panelKonten.BackColor = ModTheme.ColorContentBg

        lblBrandTitle.ForeColor = Color.White
        lblBrandSubtitle.ForeColor = ModTheme.ColorSidebarMuted
        lblPageTitle.ForeColor = ModTheme.ColorTextPrimary
        lblUserInfo.ForeColor = ModTheme.ColorTextSecondary

        ModTheme.AttachBottomBorder(panelBrand, ModTheme.ColorSidebarDivider, 1)
        ModTheme.AttachTopBorder(panelNavBottom, ModTheme.ColorSidebarDivider, 1)
        ModTheme.AttachBottomBorder(panelHeader, ModTheme.ColorBorder, 1)

        For Each navBtn In New Button() {btnDashboard, btnKelolaEdom, btnKelolaPertanyaan, btnRiwayat}
            navBtn.FlatAppearance.MouseOverBackColor = ModTheme.ColorSidebarHover
            navBtn.FlatAppearance.MouseDownBackColor = ModTheme.ColorSidebarActive
            AddHandler navBtn.Paint, AddressOf NavButton_Paint
        Next

        btnLogout.BackColor = ModTheme.ColorSidebarFooter
        btnLogout.ForeColor = Color.White
        btnLogout.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerHover
        btnLogout.FlatAppearance.MouseDownBackColor = ModTheme.ColorDangerHover

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub NavButton_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        If btn Is currentNavButton Then
            ' Garis aksen kuning emas (#FFCC00) di bawah item aktif sesuai sidebar Figma
            Using goldBrush As New SolidBrush(ModTheme.ColorBrandGold)
                e.Graphics.FillRectangle(goldBrush, 0, btn.Height - 3, btn.Width, 3)
            End Using
        End If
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
        btnKelolaPertanyaan.BackColor = Color.Transparent
        btnKelolaPertanyaan.ForeColor = ModTheme.ColorSidebarText
        btnRiwayat.BackColor = Color.Transparent
        btnRiwayat.ForeColor = ModTheme.ColorSidebarText

        ' Aktifkan tombol yang dipilih
        currentNavButton = btn
        currentNavButton.BackColor = ModTheme.ColorSidebarActive
        currentNavButton.ForeColor = Color.White

        btnDashboard.Invalidate()
        btnKelolaEdom.Invalidate()
        btnKelolaPertanyaan.Invalidate()
        btnRiwayat.Invalidate()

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

    Private Sub btnKelolaPertanyaan_Click(sender As Object, e As EventArgs) Handles btnKelolaPertanyaan.Click
        SetActiveButton(btnKelolaPertanyaan, "Kelola Pertanyaan EDOM")
        BukaHalaman(New FormAdminKelolaPertanyaan())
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
            ModSession.CurrentUser = ""
            ModSession.Token = ""
            ModSession.Role = ""
            ModSession.UserId = ""
            ApiService.SetToken(Nothing)
            ApiService.SetApiKey(Nothing)
            Me.Hide()
            Dim formLogin As New FormLogin()
            formLogin.Show()
        End If
    End Sub

    Private Sub FormUtamaAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

End Class

