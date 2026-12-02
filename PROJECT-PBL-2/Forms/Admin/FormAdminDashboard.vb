Imports System.Drawing
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminDashboard
    Inherits System.Windows.Forms.Form

    Private dataTableMhs As DataTable
    Private _prodiCards As Dictionary(Of String, ModernUi.ProdiDonutCard)
    Private _isAksesTerbuka As Boolean = False

    Private Sub FormAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InisialisasiKartuProdi()
        TerapkanTemaModern()
        InisialisasiTabelKosong()
        ResetPlaceholder()
        AdminApiHelper.AktifkanApiKey()
        MuatDashboardAsync()
    End Sub

    Private Sub FormAdminDashboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        AdminApiHelper.NonaktifkanApiKey()
    End Sub

    Private Sub InisialisasiKartuProdi()
        _prodiCards = New Dictionary(Of String, ModernUi.ProdiDonutCard)(StringComparer.OrdinalIgnoreCase) From {
            {"TI", New ModernUi.ProdiDonutCard("TI", "Prodi TI (D4)")},
            {"TMJ", New ModernUi.ProdiDonutCard("TMJ", "Prodi TMJ (D4)")},
            {"TMD", New ModernUi.ProdiDonutCard("TMD", "Prodi TMD (D4)")},
            {"RKS", New ModernUi.ProdiDonutCard("RKS", "Prodi RKS (D4)")}
        }

        panelCharts.Controls.Clear()
        Dim keys As String() = {"TI", "TMJ", "TMD", "RKS"}
        For i As Integer = 0 To keys.Length - 1
            Dim card = _prodiCards(keys(i))
            card.Dock = DockStyle.Fill
            card.Margin = New Padding(0, 0, If(i < keys.Length - 1, 12, 0), 0)
            panelCharts.Controls.Add(card, i, 0)
        Next
    End Sub

    Private Sub TerapkanTemaModern()
        ModTheme.EnableDoubleBuffering(Me)
        ModTheme.EnableDoubleBuffering(panelTopCards)
        ModTheme.EnableDoubleBuffering(panelCharts)
        Me.BackColor = ModTheme.ColorContentBg
        panelTopCards.BackColor = ModTheme.ColorContentBg
        panelCharts.BackColor = ModTheme.ColorContentBg

        For Each card In New Panel() {cardTotalMhs, cardSudah, cardBelum, cardAkses, panelTabelContainer}
            card.BackColor = ModTheme.ColorCardBg
            ModTheme.AttachCardBorder(card, ModTheme.ColorBorder, ModTheme.RadiusCard)
        Next

        ' Ikon badge lembut di sudut kanan atas masing-masing kartu KPI
        AttachKpiIcon(cardTotalMhs, UiIconKind.Users, ModTheme.ColorPrimary, ModTheme.ColorPrimarySoft)
        AttachKpiIcon(cardSudah, UiIconKind.CheckCircle, ModTheme.ColorSuccess, ModTheme.ColorSuccessSoft)
        AttachKpiIcon(cardBelum, UiIconKind.Clock, ModTheme.ColorDanger, ModTheme.ColorDangerSoft)
        AddHandler cardAkses.Paint, Sub(s, e)
                                        Dim p = DirectCast(s, Panel)
                                        Dim iconKind = If(_isAksesTerbuka, UiIconKind.Unlock, UiIconKind.Lock)
                                        Dim fg = If(_isAksesTerbuka, ModTheme.ColorSuccess, ModTheme.ColorDanger)
                                        Dim bg = If(_isAksesTerbuka, ModTheme.ColorSuccessSoft, ModTheme.ColorDangerSoft)
                                        ModernUi.DrawSoftIconBadge(e.Graphics, New Rectangle(p.Width - 46, 14, 32, 32), iconKind, fg, bg, 8)
                                    End Sub

        For Each lblTitle In New Label() {lblTotalMhsTitle, lblSudahTitle, lblBelumTitle, lblAksesTitle, lblTabelSub}
            lblTitle.ForeColor = ModTheme.ColorTextSecondary
        Next

        For Each lblVal In New Label() {lblTotalMhsVal, lblSudahVal, lblBelumVal, lblTabelTitle}
            lblVal.ForeColor = ModTheme.ColorTextPrimary
        Next

        lblTotalMhsMeta.ForeColor = ModTheme.ColorTextMuted
        lblSudahMeta.ForeColor = ModTheme.ColorSuccess
        lblBelumMeta.ForeColor = ModTheme.ColorDangerText
        lblAksesMeta.ForeColor = ModTheme.ColorTextMuted

        ModernUi.WrapTextBoxInModernContainer(txtCari, UiIconKind.Search, "Cari NIM, nama, prodi, atau kelas...", 34)

        ModTheme.StyleDataGridView(dgvBelumIsi)
        colNIM.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNIM.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colKelas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        AddHandler dgvBelumIsi.CellPainting, AddressOf DgvBelumIsi_CellPainting
        AddHandler dgvBelumIsi.Paint, AddressOf DgvBelumIsi_PaintEmptyState

        ModTheme.ApplyFormThemeFonts(Me)
        lblTotalMhsVal.Font = ModTheme.GetMonoFont(17.5F, FontStyle.Bold)
        lblSudahVal.Font = ModTheme.GetMonoFont(17.5F, FontStyle.Bold)
        lblBelumVal.Font = ModTheme.GetMonoFont(17.5F, FontStyle.Bold)
        lblAksesVal.Font = ModTheme.GetDisplayFont(15.0F, FontStyle.Bold)
    End Sub

    Private Sub AttachKpiIcon(card As Panel, icon As UiIconKind, fg As Color, bg As Color)
        AddHandler card.Paint, Sub(s, e)
                                   Dim p = DirectCast(s, Panel)
                                   ModernUi.DrawSoftIconBadge(e.Graphics, New Rectangle(p.Width - 46, 14, 32, 32), icon, fg, bg, 8)
                               End Sub
    End Sub

    Private Sub DgvBelumIsi_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = colStatus.Index Then
            Dim statusText As String = Convert.ToString(If(e.Value, "Belum Tuntas"))
            Dim isPartial As Boolean = statusText.IndexOf("Sebagian", StringComparison.OrdinalIgnoreCase) >= 0
            Dim fg As Color = If(isPartial, ModTheme.ColorWarningText, ModTheme.ColorDangerText)
            Dim bg As Color = If(isPartial, ModTheme.ColorWarningSoft, ModTheme.ColorDangerSoft)
            ModernUi.PaintStatusPillCell(e, statusText, fg, bg)
        End If
    End Sub

    Private Sub DgvBelumIsi_PaintEmptyState(sender As Object, e As PaintEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)
        If dgv.Rows.Count > 0 Then Return

        Dim msg As String = If(String.IsNullOrWhiteSpace(txtCari.Text),
                               "Seluruh Mahasiswa telah menuntaskan Evaluasi pada Periode EDOM ini.",
                               "Tidak ada data Mahasiswa yang cocok dengan kata kunci pencarian.")
        Dim area As New Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(40, dgv.Height - dgv.ColumnHeadersHeight))
        Using f As Font = ModTheme.GetUiFont(9.0F, FontStyle.Regular)
            TextRenderer.DrawText(e.Graphics, msg, f, area, ModTheme.ColorTextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub InisialisasiTabelKosong()
        dataTableMhs = New DataTable()
        dataTableMhs.Columns.Add("NIM", GetType(String))
        dataTableMhs.Columns.Add("Nama", GetType(String))
        dataTableMhs.Columns.Add("Prodi", GetType(String))
        dataTableMhs.Columns.Add("Kelas", GetType(String))
        dataTableMhs.Columns.Add("Status", GetType(String))
        dgvBelumIsi.Rows.Clear()
    End Sub

    Private Sub ResetPlaceholder()
        lblTotalMhsVal.Text = "-"
        lblSudahVal.Text = "-"
        lblBelumVal.Text = "-"
        lblAksesVal.Text = "-"
        lblAksesVal.ForeColor = ModTheme.ColorTextSecondary
        lblSudahMeta.Text = "Menunggu data..."
        lblBelumMeta.Text = "Menunggu data..."
        lblTabelTitle.Text = "Daftar Mahasiswa Belum Tuntas EDOM"
        lblTabelSub.Text = "Memuat data partisipasi semester aktif..."
        If _prodiCards IsNot Nothing Then
            For Each card In _prodiCards.Values
                card.SetData(0, 0)
            Next
        End If
        If dataTableMhs IsNot Nothing Then
            dataTableMhs.Rows.Clear()
        End If
        dgvBelumIsi.Rows.Clear()
    End Sub

    Private Sub UpdateAksesLabel(terbuka As Boolean)
        _isAksesTerbuka = terbuka
        If terbuka Then
            lblAksesVal.Text = "TERBUKA"
            lblAksesVal.ForeColor = ModTheme.ColorSuccess
            lblAksesMeta.Text = "Mahasiswa dapat mengisi Kuesioner"
        Else
            lblAksesVal.Text = "DITUTUP"
            lblAksesVal.ForeColor = ModTheme.ColorDangerText
            lblAksesMeta.Text = "Pengisian baru sementara ditahan"
        End If
        cardAkses.Invalidate()
    End Sub

    Private Async Sub MuatDashboardAsync()
        Try
            Dim json As String = Await ApiService.GetAsync("/admin/dashboard")
            Dim obj As JObject = JObject.Parse(json)

            Dim semesterAktif As String = Convert.ToString(If(obj("semester"), ""))
            Dim totalMhs As Integer = CInt(If(obj("total_mahasiswa"), 0))
            Dim sudahTuntas As Integer = CInt(If(obj("sudah_tuntas"), 0))
            Dim belumTuntas As Integer = CInt(If(obj("belum_tuntas"), 0))
            Dim aksesTerbuka As Boolean = CBool(If(obj("akses_terbuka"), False))

            If Not String.IsNullOrWhiteSpace(semesterAktif) Then
                ModSession.CurrentSemester = semesterAktif
                Dim parentShell = TryCast(Me.ParentForm, FormUtamaAdmin)
                If parentShell IsNot Nothing Then
                    parentShell.PerbaruiUserInfo()
                End If
            End If

            Dim pctSudah As Integer = If(totalMhs > 0, CInt(Math.Round((sudahTuntas / CDbl(totalMhs)) * 100.0)), 0)
            Dim pctBelum As Integer = If(totalMhs > 0, 100 - pctSudah, 0)

            lblTotalMhsVal.Text = totalMhs.ToString("N0")
            lblSudahVal.Text = sudahTuntas.ToString("N0")
            lblBelumVal.Text = belumTuntas.ToString("N0")
            lblSudahMeta.Text = $"{pctSudah}% dari total Mahasiswa"
            lblBelumMeta.Text = $"{pctBelum}% belum menuntaskan"

            ModSession.IsKuisionerOpen = aksesTerbuka
            UpdateAksesLabel(aksesTerbuka)

            Dim perProdiArr As JArray = TryCast(obj("per_prodi"), JArray)
            If perProdiArr IsNot Nothing Then
                For Each item As JObject In perProdiArr
                    Dim kode As String = Convert.ToString(item("kode"))
                    If _prodiCards.ContainsKey(kode) Then
                        Dim sCount As Integer = CInt(If(item("sudah"), 0))
                        Dim bCount As Integer = CInt(If(item("belum"), 0))
                        _prodiCards(kode).SetData(sCount, bCount)
                    End If
                Next
            End If

            dataTableMhs.Rows.Clear()
            Dim belumArr As JArray = TryCast(obj("mahasiswa_belum_tuntas"), JArray)
            If belumArr IsNot Nothing Then
                For Each mhs As JObject In belumArr
                    Dim nim As String = Convert.ToString(mhs("nim"))
                    Dim nama As String = Convert.ToString(mhs("nama"))
                    Dim prodi As String = Convert.ToString(If(mhs("prodi_nama"), mhs("prodi_kode")))
                    Dim kelas As String = Convert.ToString(mhs("kelas"))
                    Dim status As String = Convert.ToString(mhs("status"))
                    dataTableMhs.Rows.Add(nim, nama, prodi, kelas, status)
                Next
            End If

            TampilkanDataBelumIsi(txtCari.Text)

        Catch ex As Exception
            ResetPlaceholder()
            AdminApiHelper.TampilkanError("Gagal memuat dashboard admin", ex)
        End Try
    End Sub

    Private Sub TampilkanDataBelumIsi(rawKeyword As String)
        If dataTableMhs Is Nothing Then Return
        Dim keyword As String = If(rawKeyword, "").Trim().ToLower()
        dgvBelumIsi.Rows.Clear()

        Dim shown As Integer = 0
        For Each row As DataRow In dataTableMhs.Rows
            If keyword = "" OrElse
               row("NIM").ToString().ToLower().Contains(keyword) OrElse
               row("Nama").ToString().ToLower().Contains(keyword) OrElse
               row("Prodi").ToString().ToLower().Contains(keyword) OrElse
               row("Kelas").ToString().ToLower().Contains(keyword) OrElse
               row("Status").ToString().ToLower().Contains(keyword) Then
                dgvBelumIsi.Rows.Add(row("NIM"), row("Nama"), row("Prodi"), row("Kelas"), row("Status"))
                shown += 1
            End If
        Next

        Dim semLabel As String = If(String.IsNullOrWhiteSpace(ModSession.CurrentSemester), "-", ModSession.CurrentSemester)
        lblTabelSub.Text = $"Periode {semLabel}  •  Menampilkan {shown} dari {dataTableMhs.Rows.Count} Mahasiswa belum tuntas"
        dgvBelumIsi.Invalidate()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TampilkanDataBelumIsi(txtCari.Text)
    End Sub

End Class
