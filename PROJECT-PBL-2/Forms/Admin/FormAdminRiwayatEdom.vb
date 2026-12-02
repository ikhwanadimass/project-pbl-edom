Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminRiwayatEdom
    Inherits System.Windows.Forms.Form

    Private dtRiwayat As DataTable
    Private currentFilter As New TreeFilter(TreeFilterKind.All, "")
    Private currentSelectedLabel As String = "Teknik Informatika dan Komputer"
    Private _isInitializing As Boolean = False

    Private Enum TreeFilterKind
        All
        Prodi
        Kelas
    End Enum

    Private Enum StatusKategoriKind
        Lengkap
        Sebagian
        Belum
    End Enum

    Private Class TreeFilter
        Public ReadOnly Property Kind As TreeFilterKind
        Public ReadOnly Property Value As String

        Public Sub New(kind As TreeFilterKind, value As String)
            Me.Kind = kind
            Me.Value = value
        End Sub
    End Class

    Private Class PeriodeOption
        Public Property Semester As String
        Public Property Label As String
        Public Property IsActive As Boolean

        Public Overrides Function ToString() As String
            Return If(String.IsNullOrWhiteSpace(Label), Semester, Label)
        End Function
    End Class

    Private Async Sub FormAdminRiwayatEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TerapkanTemaModern()
        InisialisasiTabelRiwayat()
        AdminApiHelper.AktifkanApiKey()
        Await MuatMasterDataAsync()
        Await MuatRiwayatAsync()
    End Sub

    Private Sub FormAdminRiwayatEdom_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        AdminApiHelper.NonaktifkanApiKey()
    End Sub

    Private Sub TerapkanTemaModern()
        ModTheme.EnableDoubleBuffering(Me)
        Me.BackColor = ModTheme.ColorContentBg
        panelSpacer.BackColor = ModTheme.ColorContentBg

        panelFilterTree.BackColor = ModTheme.ColorCardBg
        panelDetailCard.BackColor = ModTheme.ColorCardBg
        ModTheme.AttachCardBorder(panelFilterTree, ModTheme.ColorBorder, ModTheme.RadiusCard)
        ModTheme.AttachCardBorder(panelDetailCard, ModTheme.ColorBorder, ModTheme.RadiusCard)
        ModTheme.AttachBottomBorder(panelTreeHeader, ModTheme.ColorRowBorder, 1)

        lblTreeTitle.ForeColor = ModTheme.ColorTextPrimary
        lblTreeTitle.UseMnemonic = False
        lblDetailTitle.ForeColor = ModTheme.ColorTextPrimary
        lblSemesterFilter.ForeColor = ModTheme.ColorTextSecondary
        lblStatusTerpilih.ForeColor = ModTheme.ColorPrimary

        treeKategori.ForeColor = ModTheme.ColorTextPrimary
        treeKategori.BackColor = ModTheme.ColorCardBg
        treeKategori.DrawMode = TreeViewDrawMode.OwnerDrawText
        AddHandler treeKategori.DrawNode, AddressOf TreeKategori_DrawNode

        ModernUi.WrapTextBoxInModernContainer(txtCariRiwayat, UiIconKind.Search, "Cari NIM atau nama Mahasiswa...", 34)

        ModTheme.StyleDataGridView(dgvRiwayat)
        colNIM.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNIM.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colKelas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        AddHandler dgvRiwayat.CellPainting, AddressOf DgvRiwayat_CellPainting
        AddHandler dgvRiwayat.Paint, AddressOf DgvRiwayat_PaintEmptyState

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub TreeKategori_DrawNode(sender As Object, e As DrawTreeNodeEventArgs)
        If e.Node Is Nothing OrElse e.Bounds.Height <= 0 Then Return

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim isSelected As Boolean = (e.State And TreeNodeStates.Selected) = TreeNodeStates.Selected
        Dim rowRect As New Rectangle(Math.Max(2, e.Bounds.X - 4), e.Bounds.Y + 2, Math.Max(40, treeKategori.ClientSize.Width - Math.Max(2, e.Bounds.X - 4) - 6), e.Bounds.Height - 4)

        Using clearBrush As New SolidBrush(ModTheme.ColorCardBg)
            g.FillRectangle(clearBrush, New Rectangle(e.Bounds.X - 4, e.Bounds.Y, treeKategori.ClientSize.Width - e.Bounds.X + 4, e.Bounds.Height))
        End Using

        If isSelected Then
            Using path = ModTheme.CreateRoundedPath(rowRect, 6)
                Using fillBrush As New SolidBrush(ModTheme.ColorPrimarySoft)
                    g.FillPath(fillBrush, path)
                End Using
            End Using
        End If

        Dim isParent As Boolean = (e.Node.Level < 2)
        Dim fontStyle As FontStyle = If(isSelected OrElse e.Node.Level = 0, FontStyle.Bold, FontStyle.Regular)
        Dim textColor As Color = If(isSelected, ModTheme.ColorPrimaryDeep, If(isParent, ModTheme.ColorTextPrimary, ModTheme.ColorTextBody))
        Using nodeFont As Font = ModTheme.GetUiFont(9.0F, fontStyle)
            Dim textRect As New Rectangle(rowRect.X + 8, rowRect.Y, rowRect.Width - 12, rowRect.Height)
            TextRenderer.DrawText(g, e.Node.Text, nodeFont, textRect, textColor, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        End Using
    End Sub

    Private Sub DgvRiwayat_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = colStatus.Index Then
            Dim statusText As String = Convert.ToString(If(e.Value, "Belum"))
            Dim catObj = dgvRiwayat.Rows(e.RowIndex).Tag
            Dim cat As StatusKategoriKind = If(TypeOf catObj Is StatusKategoriKind, DirectCast(catObj, StatusKategoriKind), StatusKategoriKind.Belum)

            Dim fg As Color
            Dim bg As Color
            Select Case cat
                Case StatusKategoriKind.Lengkap
                    fg = ModTheme.ColorSuccess
                    bg = ModTheme.ColorSuccessSoft
                Case StatusKategoriKind.Sebagian
                    fg = ModTheme.ColorWarningText
                    bg = ModTheme.ColorWarningSoft
                Case Else
                    fg = ModTheme.ColorDangerText
                    bg = ModTheme.ColorDangerSoft
            End Select

            ModernUi.PaintStatusPillCell(e, statusText, fg, bg)
        End If
    End Sub

    Private Sub DgvRiwayat_PaintEmptyState(sender As Object, e As PaintEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)
        If dgv.Rows.Count > 0 Then Return
        Dim area As New Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(40, dgv.Height - dgv.ColumnHeadersHeight))
        Using f As Font = ModTheme.GetUiFont(9.0F, FontStyle.Regular)
            TextRenderer.DrawText(e.Graphics, "Tidak ada data Evaluasi Mahasiswa pada filter terpilih.", f, area, ModTheme.ColorTextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub InisialisasiTabelRiwayat()
        dtRiwayat = New DataTable()
        dtRiwayat.Columns.Add("NIM", GetType(String))
        dtRiwayat.Columns.Add("Nama", GetType(String))
        dtRiwayat.Columns.Add("Prodi", GetType(String))
        dtRiwayat.Columns.Add("ProdiKode", GetType(String))
        dtRiwayat.Columns.Add("Kelas", GetType(String))
        dtRiwayat.Columns.Add("StatusKategori", GetType(StatusKategoriKind))
        dtRiwayat.Columns.Add("Status", GetType(String))
        dgvRiwayat.Rows.Clear()
    End Sub

    Private Shared Function ParseStatusKategori(raw As String) As StatusKategoriKind
        Dim parsed As StatusKategoriKind
        If [Enum].TryParse(raw, ignoreCase:=True, result:=parsed) Then
            Return parsed
        End If
        Return StatusKategoriKind.Belum
    End Function

    Private Async Function MuatMasterDataAsync() As Task
        _isInitializing = True
        Try
            Dim json As String = Await ApiService.GetAsync("/admin/master")
            Dim root = JObject.Parse(json)

            cmbSemesterFilter.Items.Clear()
            Dim periodeArr = TryCast(root("periode"), JArray)
            Dim activeIndex As Integer = 0
            If periodeArr IsNot Nothing Then
                For idx As Integer = 0 To periodeArr.Count - 1
                    Dim item = periodeArr(idx)
                    Dim opt As New PeriodeOption With {
                        .Semester = If(item("semester")?.ToString(), ""),
                        .Label = If(item("label")?.ToString(), ""),
                        .IsActive = CBool(If(item("is_active"), False))
                    }
                    cmbSemesterFilter.Items.Add(opt)
                    If opt.IsActive Then
                        activeIndex = idx
                    End If
                Next
            End If
            If cmbSemesterFilter.Items.Count > 0 Then
                cmbSemesterFilter.SelectedIndex = activeIndex
            End If

            MuatPohonDinamis(TryCast(root("prodi"), JArray), TryCast(root("kelas"), JArray))
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal memuat data master", ex)
        Finally
            _isInitializing = False
        End Try
    End Function

    Private Shared Function FormatProdiDisplay(nama As String, jenjang As String) As String
        Return If(String.IsNullOrWhiteSpace(jenjang), nama, nama & " " & jenjang)
    End Function

    Private Sub MuatPohonDinamis(prodiArr As JArray, kelasArr As JArray)
        treeKategori.Nodes.Clear()

        Dim rootNode As TreeNode = treeKategori.Nodes.Add("Teknik Informatika dan Komputer")
        rootNode.Tag = New TreeFilter(TreeFilterKind.All, "")

        Dim kelasByProdi As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
        If kelasArr IsNot Nothing Then
            For Each k In kelasArr
                Dim prodiKode As String = If(k("prodi_kode")?.ToString(), "")
                Dim kelasKode As String = If(k("kode")?.ToString(), "")
                If Not String.IsNullOrEmpty(prodiKode) AndAlso Not String.IsNullOrEmpty(kelasKode) Then
                    If Not kelasByProdi.ContainsKey(prodiKode) Then
                        kelasByProdi(prodiKode) = New List(Of String)()
                    End If
                    kelasByProdi(prodiKode).Add(kelasKode)
                End If
            Next
        End If

        Dim defaultSelectNode As TreeNode = rootNode
        Dim foundTi3c As Boolean = False

        If prodiArr IsNot Nothing Then
            For Each p In prodiArr
                Dim prodiKode As String = If(p("kode")?.ToString(), "")
                Dim prodiNama As String = If(p("nama")?.ToString(), prodiKode)
                Dim jenjang As String = If(p("jenjang")?.ToString(), "")
                Dim displayProdi As String = FormatProdiDisplay(prodiNama, jenjang)

                Dim nodeProdi As TreeNode = rootNode.Nodes.Add(displayProdi)
                nodeProdi.Tag = New TreeFilter(TreeFilterKind.Prodi, prodiKode)

                If kelasByProdi.ContainsKey(prodiKode) Then
                    For Each kelasKode In kelasByProdi(prodiKode)
                        Dim nodeKelas As TreeNode = nodeProdi.Nodes.Add(kelasKode)
                        nodeKelas.Tag = New TreeFilter(TreeFilterKind.Kelas, kelasKode)

                        If String.Equals(kelasKode, "TI-3C", StringComparison.OrdinalIgnoreCase) Then
                            defaultSelectNode = nodeKelas
                            foundTi3c = True
                        ElseIf Not foundTi3c AndAlso defaultSelectNode Is rootNode Then
                            defaultSelectNode = nodeKelas
                        End If
                    Next
                End If
            Next
        End If

        treeKategori.ExpandAll()
        treeKategori.SelectedNode = defaultSelectNode
        currentFilter = If(TryCast(defaultSelectNode.Tag, TreeFilter), New TreeFilter(TreeFilterKind.All, ""))
        currentSelectedLabel = defaultSelectNode.Text
        PerbaruiLabelStatusTerpilih(0)
    End Sub

    Private Async Function MuatRiwayatAsync() As Task
        If dtRiwayat Is Nothing Then Return
        Dim selectedPeriode = TryCast(cmbSemesterFilter.SelectedItem, PeriodeOption)
        If selectedPeriode Is Nothing OrElse String.IsNullOrWhiteSpace(selectedPeriode.Semester) Then
            dtRiwayat.Rows.Clear()
            TampilkanData()
            Return
        End If

        Try
            Dim endpoint As String = "/admin/riwayat?semester=" & Uri.EscapeDataString(selectedPeriode.Semester)
            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim root = JObject.Parse(json)

            dtRiwayat.Rows.Clear()
            Dim mhsArr = TryCast(root("mahasiswa"), JArray)
            If mhsArr IsNot Nothing Then
                For Each item In mhsArr
                    Dim prodiNama As String = If(item("prodi_nama")?.ToString(), "")
                    Dim prodiJenjang As String = If(item("prodi_jenjang")?.ToString(), "")
                    Dim prodiDisplay As String = FormatProdiDisplay(prodiNama, prodiJenjang)
                    Dim statusKategori As StatusKategoriKind = ParseStatusKategori(If(item("status_kategori")?.ToString(), ""))

                    dtRiwayat.Rows.Add(
                        If(item("nim")?.ToString(), ""),
                        If(item("nama")?.ToString(), ""),
                        prodiDisplay,
                        If(item("prodi_kode")?.ToString(), ""),
                        If(item("kelas")?.ToString(), ""),
                        statusKategori,
                        If(item("status")?.ToString(), "Belum (0/0)")
                    )
                Next
            End If

            TampilkanData()
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal memuat riwayat EDOM", ex)
        End Try
    End Function

    Private Sub PerbaruiLabelStatusTerpilih(jumlahTampil As Integer)
        Dim semLabel As String = If(cmbSemesterFilter.SelectedItem IsNot Nothing, cmbSemesterFilter.SelectedItem.ToString(), "-")
        lblStatusTerpilih.Text = $"Filter: {currentSelectedLabel}  •  {semLabel}  •  {jumlahTampil} Mahasiswa"
    End Sub

    Private Async Sub cmbSemesterFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSemesterFilter.SelectedIndexChanged
        If _isInitializing Then Return
        Await MuatRiwayatAsync()
    End Sub

    Private Sub treeKategori_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles treeKategori.AfterSelect
        If e.Node IsNot Nothing Then
            currentFilter = If(TryCast(e.Node.Tag, TreeFilter), New TreeFilter(TreeFilterKind.All, ""))
            currentSelectedLabel = e.Node.Text
            TampilkanData()
        End If
    End Sub

    Private Sub txtCariRiwayat_TextChanged(sender As Object, e As EventArgs) Handles txtCariRiwayat.TextChanged
        TampilkanData()
    End Sub

    Private Sub TampilkanData()
        If dtRiwayat Is Nothing OrElse dgvRiwayat Is Nothing Then Return

        Dim keyword As String = txtCariRiwayat.Text.Trim().ToLower()
        dgvRiwayat.Rows.Clear()

        Dim shown As Integer = 0
        For Each row As DataRow In dtRiwayat.Rows
            Dim lolosTreeNode As Boolean = False
            Select Case currentFilter.Kind
                Case TreeFilterKind.All
                    lolosTreeNode = True
                Case TreeFilterKind.Prodi
                    lolosTreeNode = String.Equals(row("ProdiKode").ToString(), currentFilter.Value, StringComparison.OrdinalIgnoreCase)
                Case TreeFilterKind.Kelas
                    lolosTreeNode = String.Equals(row("Kelas").ToString(), currentFilter.Value, StringComparison.OrdinalIgnoreCase)
            End Select

            If Not lolosTreeNode Then Continue For

            If keyword <> "" Then
                Dim nim As String = row("NIM").ToString().ToLower()
                Dim nama As String = row("Nama").ToString().ToLower()
                If Not (nim.Contains(keyword) OrElse nama.Contains(keyword)) Then
                    Continue For
                End If
            End If

            Dim statusText As String = row("Status").ToString()
            Dim statusKategori As StatusKategoriKind = DirectCast(row("StatusKategori"), StatusKategoriKind)

            Dim rowIndex As Integer = dgvRiwayat.Rows.Add(
                row("NIM"),
                row("Nama"),
                row("Prodi"),
                row("Kelas"),
                statusText
            )
            dgvRiwayat.Rows(rowIndex).Tag = statusKategori
            shown += 1
        Next

        PerbaruiLabelStatusTerpilih(shown)
        dgvRiwayat.Invalidate()
    End Sub

End Class
