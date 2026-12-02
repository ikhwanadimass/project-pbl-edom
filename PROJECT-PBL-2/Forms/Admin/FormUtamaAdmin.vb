Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports PROJECT_PBL_2.Modules

Public Class FormUtamaAdmin
    Inherits System.Windows.Forms.Form

    Private currentChildForm As Form = Nothing
    Private currentNavButton As Button = Nothing
    Private hoveredNavButton As Button = Nothing
    Private _isLoggingOut As Boolean = False

    Private ReadOnly _navIcons As New Dictionary(Of Button, UiIconKind)()

    Private Sub FormUtamaAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.Equals(ModSession.Role, "admin", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show(
                "Akses ditolak. Halaman ini hanya dapat diakses oleh akun Admin.",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            _isLoggingOut = True
            ModSession.LogoutToLogin(Me)
            Return
        End If

        Me.WindowState = FormWindowState.Maximized
        TerapkanTemaModern()
        PerbaruiUserInfo()
        SetActiveButton(btnDashboard, "Dashboard Utama", "Ringkasan partisipasi evaluasi mahasiswa per Prodi pada Periode EDOM aktif.")
        BukaHalaman(New FormAdminDashboard())
    End Sub

    Public Sub PerbaruiUserInfo()
        Dim namaDisplay As String = If(String.IsNullOrWhiteSpace(ModSession.CurrentNama), "Admin", ModSession.CurrentNama)
        Dim semDisplay As String = If(String.IsNullOrWhiteSpace(ModSession.CurrentSemester), "-", ModSession.CurrentSemester)
        lblUserInfo.Text = $"{namaDisplay}  •  {semDisplay}"

        ' Sesuaikan lebar chip agar teks tidak terpotong
        Using g = Me.CreateGraphics()
            Dim textSize = TextRenderer.MeasureText(g, lblUserInfo.Text, lblUserInfo.Font)
            Dim desiredW As Integer = Math.Max(210, Math.Min(420, textSize.Width + 54))
            pnlUserChip.Width = desiredW
            pnlUserChip.Left = panelHeader.ClientSize.Width - desiredW - 24
            lblUserInfo.Width = desiredW - 42
        End Using
        pnlUserChip.Invalidate()
    End Sub

    Private Sub TerapkanTemaModern()
        ModTheme.EnableDoubleBuffering(Me)
        ModTheme.EnableDoubleBuffering(panelSidebar)
        ModTheme.EnableDoubleBuffering(panelBrand)
        ModTheme.EnableDoubleBuffering(panelNavMenu)
        ModTheme.EnableDoubleBuffering(panelHeader)
        ModTheme.EnableDoubleBuffering(pnlUserChip)

        panelSidebar.BackColor = ModTheme.ColorSidebar
        panelNavBottom.BackColor = ModTheme.ColorSidebarFooter
        panelHeader.BackColor = ModTheme.ColorHeader
        panelKonten.BackColor = ModTheme.ColorContentBg

        lblBrandTitle.ForeColor = Color.White
        lblBrandSubtitle.ForeColor = ModTheme.ColorSidebarMuted
        lblPageTitle.ForeColor = ModTheme.ColorTextPrimary
        lblPageTitle.UseMnemonic = False
        lblPageSubtitle.ForeColor = ModTheme.ColorTextSecondary
        lblPageSubtitle.UseMnemonic = False
        lblUserInfo.ForeColor = ModTheme.ColorTextBody

        ModTheme.AttachBottomBorder(panelBrand, ModTheme.ColorSidebarDivider, 1)
        ModTheme.AttachTopBorder(panelNavBottom, ModTheme.ColorSidebarDivider, 1)
        ModTheme.AttachBottomBorder(panelHeader, ModTheme.ColorBorder, 1)

        AddHandler panelBrand.Paint, AddressOf PanelBrand_Paint
        AddHandler pnlUserChip.Paint, AddressOf PnlUserChip_Paint
        AddHandler panelHeader.Resize, Sub(s, e)
                                           pnlUserChip.Left = panelHeader.ClientSize.Width - pnlUserChip.Width - 24
                                       End Sub

        _navIcons(btnDashboard) = UiIconKind.Dashboard
        _navIcons(btnKelolaEdom) = UiIconKind.Assignment
        _navIcons(btnKelolaPertanyaan) = UiIconKind.Questions
        _navIcons(btnRiwayat) = UiIconKind.History

        For Each navBtn In New Button() {btnDashboard, btnKelolaEdom, btnKelolaPertanyaan, btnRiwayat}
            ModTheme.EnableDoubleBuffering(navBtn)
            navBtn.FlatStyle = FlatStyle.Flat
            navBtn.FlatAppearance.BorderSize = 0
            navBtn.BackColor = ModTheme.ColorSidebar
            AddHandler navBtn.MouseEnter, Sub(s, e)
                                              hoveredNavButton = DirectCast(s, Button)
                                              hoveredNavButton.Invalidate()
                                          End Sub
            AddHandler navBtn.MouseLeave, Sub(s, e)
                                              Dim b = DirectCast(s, Button)
                                              If hoveredNavButton Is b Then hoveredNavButton = Nothing
                                              b.Invalidate()
                                          End Sub
            AddHandler navBtn.Paint, AddressOf NavButton_Paint
        Next

        ModernUi.AttachModernButton(btnLogout, ModernButtonVariant.GhostOnDark, UiIconKind.Logout, ModTheme.RadiusControl)

        ModTheme.ApplyFormThemeFonts(Me)
        lblBrandTitle.Font = ModTheme.GetDisplayFont(13.0F, FontStyle.Bold)
        lblPageTitle.Font = ModTheme.GetDisplayFont(14.5F, FontStyle.Bold)
    End Sub

    Private Sub PanelBrand_Paint(sender As Object, e As PaintEventArgs)
        Dim badgeRect As New Rectangle(16, 20, 42, 42)
        ModernUi.DrawSoftIconBadge(e.Graphics, badgeRect, UiIconKind.AcademicCap, Color.White, Color.FromArgb(42, 255, 255, 255), 10)
    End Sub

    Private Sub PnlUserChip_Paint(sender As Object, e As PaintEventArgs)
        Dim p = DirectCast(sender, Panel)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Using clearBrush As New SolidBrush(ModTheme.ColorHeader)
            g.FillRectangle(clearBrush, p.ClientRectangle)
        End Using

        Dim rect As New Rectangle(0, 0, p.Width - 1, p.Height - 1)
        Using path = ModTheme.CreateRoundedPath(rect, p.Height \ 2)
            Using fillBrush As New SolidBrush(ModTheme.ColorSurfaceSubtle)
                g.FillPath(fillBrush, path)
            End Using
            Using borderPen As New Pen(ModTheme.ColorBorder, 1.0F)
                g.DrawPath(borderPen, path)
            End Using
        End Using

        ModernUi.DrawVectorIcon(g, UiIconKind.User, New RectangleF(13.0F, (p.Height - 14.0F) / 2.0F, 14.0F, 14.0F), ModTheme.ColorPrimary, 1.7F)
    End Sub

    Private Sub NavButton_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Using clearBrush As New SolidBrush(ModTheme.ColorSidebar)
            g.FillRectangle(clearBrush, btn.ClientRectangle)
        End Using

        Dim isActive As Boolean = (btn Is currentNavButton)
        Dim isHovered As Boolean = (btn Is hoveredNavButton)
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)

        If isActive OrElse isHovered Then
            Dim fillCol As Color = If(isActive, ModTheme.ColorSidebarActive, ModTheme.ColorSidebarHover)
            Using path = ModTheme.CreateRoundedPath(rect, ModTheme.RadiusControl)
                Using fillBrush As New SolidBrush(fillCol)
                    g.FillPath(fillBrush, path)
                End Using
            End Using
        End If

        ' Garis aksen Academic Gold (#FFCC00) setebal 3px di bawah item navigasi aktif
        If isActive Then
            Using goldBrush As New SolidBrush(ModTheme.ColorBrandGold)
                Using goldPath = ModTheme.CreateRoundedPath(New Rectangle(10, btn.Height - 4, btn.Width - 20, 3), 2)
                    g.FillPath(goldBrush, goldPath)
                End Using
            End Using
        End If

        Dim fg As Color = If(isActive, Color.White, ModTheme.ColorSidebarText)
        Dim iconKind As UiIconKind = If(_navIcons.ContainsKey(btn), _navIcons(btn), UiIconKind.None)
        If iconKind <> UiIconKind.None Then
            Dim iconColor As Color = If(isActive, ModTheme.ColorBrandGold, ModTheme.ColorSidebarText)
            ModernUi.DrawVectorIcon(g, iconKind, New RectangleF(14.0F, (btn.Height - 16.0F) / 2.0F, 16.0F, 16.0F), iconColor, 1.7F)
        End If

        Dim textRect As New Rectangle(42, 0, btn.Width - 52, btn.Height)
        Dim fontToUse As Font = ModTheme.GetUiFont(9.5F, If(isActive, FontStyle.Bold, FontStyle.Regular))
        TextRenderer.DrawText(g, btn.Text, fontToUse, textRect, fg, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
        fontToUse.Dispose()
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

    Private Sub SetActiveButton(ByVal btn As Button, ByVal pageTitle As String, ByVal pageSubtitle As String)
        currentNavButton = btn

        btnDashboard.Invalidate()
        btnKelolaEdom.Invalidate()
        btnKelolaPertanyaan.Invalidate()
        btnRiwayat.Invalidate()

        lblPageTitle.Text = pageTitle
        lblPageSubtitle.Text = pageSubtitle
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        SetActiveButton(btnDashboard, "Dashboard Utama", "Ringkasan partisipasi evaluasi mahasiswa per Prodi pada Periode EDOM aktif.")
        BukaHalaman(New FormAdminDashboard())
    End Sub

    Private Sub btnKelolaEdom_Click(sender As Object, e As EventArgs) Handles btnKelolaEdom.Click
        SetActiveButton(btnKelolaEdom, "Kelola Penugasan & Periode EDOM", "Atur Penugasan Kelas, Dosen, Mata Kuliah, serta buka atau tutup akses pengisian.")
        BukaHalaman(New FormAdminKelolaEdom())
    End Sub

    Private Sub btnKelolaPertanyaan_Click(sender As Object, e As EventArgs) Handles btnKelolaPertanyaan.Click
        SetActiveButton(btnKelolaPertanyaan, "Kelola Pertanyaan Kuesioner", "Susun butir Pertanyaan untuk empat Kompetensi penilaian kinerja mengajar Dosen.")
        BukaHalaman(New FormAdminKelolaPertanyaan())
    End Sub

    Private Sub btnRiwayat_Click(sender As Object, e As EventArgs) Handles btnRiwayat.Click
        SetActiveButton(btnRiwayat, "Riwayat Evaluasi Mahasiswa", "Pantau status ketuntasan Evaluasi per Prodi, Kelas, dan Periode EDOM.")
        BukaHalaman(New FormAdminRiwayatEdom())
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim dialogResult As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar dari sistem?",
            "Konfirmasi Keluar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If dialogResult = DialogResult.Yes Then
            _isLoggingOut = True
            ModSession.LogoutToLogin(Me)
        End If
    End Sub

    Private Sub FormUtamaAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not _isLoggingOut Then
            Application.Exit()
        End If
    End Sub

End Class
