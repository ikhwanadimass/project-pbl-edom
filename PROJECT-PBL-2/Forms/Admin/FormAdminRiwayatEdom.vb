Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminRiwayatEdom
    Inherits System.Windows.Forms.Form

    Private Const AdminApiKey As String = "dev-admin-key"
    Private dtRiwayat As DataTable
    Private currentFilter As New TreeFilter("ALL", "")
    Private currentSelectedLabel As String = "Teknik Informatika dan Komputer"
    Private _isInitializing As Boolean = False

    Private Class TreeFilter
        Public ReadOnly Property Kind As String
        Public ReadOnly Property Value As String

        Public Sub New(kind As String, value As String)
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
        TerapkanTemaFigma()
        InisialisasiTabelRiwayat()
        ApiService.SetApiKey(AdminApiKey)
        Await MuatMasterDataAsync()
        Await MuatRiwayatAsync()
    End Sub

    Private Sub FormAdminRiwayatEdom_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ApiService.SetApiKey(Nothing)
    End Sub

    Private Sub TerapkanTemaFigma()
        Me.BackColor = ModTheme.ColorContentBg

        panelFilterTree.BackColor = ModTheme.ColorCardBg
        panelDetailCard.BackColor = ModTheme.ColorCardBg
        ModTheme.AttachCardBorder(panelFilterTree, ModTheme.ColorBorder)
        ModTheme.AttachCardBorder(panelDetailCard, ModTheme.ColorBorder)

        lblTreeTitle.ForeColor = ModTheme.ColorTextPrimary
        lblDetailTitle.ForeColor = ModTheme.ColorTextPrimary
        lblSemesterFilter.ForeColor = ModTheme.ColorTextSecondary
        lblCariRiwayat.ForeColor = ModTheme.ColorTextSecondary
        lblStatusTerpilih.ForeColor = ModTheme.ColorPrimary

        treeKategori.ForeColor = ModTheme.ColorTextPrimary
        treeKategori.BackColor = ModTheme.ColorCardBg
        txtCariRiwayat.ForeColor = ModTheme.ColorTextPrimary
        txtCariRiwayat.BorderStyle = BorderStyle.FixedSingle

        ModTheme.StyleDataGridView(dgvRiwayat)
        colNIM.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNIM.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub InisialisasiTabelRiwayat()
        dtRiwayat = New DataTable()
        dtRiwayat.Columns.Add("NIM", GetType(String))
        dtRiwayat.Columns.Add("Nama", GetType(String))
        dtRiwayat.Columns.Add("Prodi", GetType(String))
        dtRiwayat.Columns.Add("ProdiKode", GetType(String))
        dtRiwayat.Columns.Add("Kelas", GetType(String))
        dtRiwayat.Columns.Add("StatusKategori", GetType(String))
        dtRiwayat.Columns.Add("Status", GetType(String))
        dgvRiwayat.Rows.Clear()
    End Sub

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
            TampilkanErrorApi("memuat data master", ex)
        Finally
            _isInitializing = False
        End Try
    End Function

    Private Shared Function FormatProdiDisplay(nama As String, jenjang As String) As String
        Return If(String.IsNullOrWhiteSpace(jenjang), nama, nama & " " & jenjang)
    End Function

    Private Shared Sub TampilkanErrorApi(konteks As String, ex As Exception)
        Dim apiEx = TryCast(ex, ApiService.ApiException)
        If apiEx IsNot Nothing Then
            MessageBox.Show("Gagal " & konteks & ": " & apiEx.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            MessageBox.Show("Gagal " & konteks & ": " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub MuatPohonDinamis(prodiArr As JArray, kelasArr As JArray)
        treeKategori.Nodes.Clear()

        Dim rootNode As TreeNode = treeKategori.Nodes.Add("Teknik Informatika dan Komputer")
        rootNode.Tag = New TreeFilter("ALL", "")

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
                nodeProdi.Tag = New TreeFilter("PRODI", prodiKode)

                If kelasByProdi.ContainsKey(prodiKode) Then
                    For Each kelasKode In kelasByProdi(prodiKode)
                        Dim nodeKelas As TreeNode = nodeProdi.Nodes.Add(kelasKode)
                        nodeKelas.Tag = New TreeFilter("KELAS", kelasKode)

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
        currentFilter = If(TryCast(defaultSelectNode.Tag, TreeFilter), New TreeFilter("ALL", ""))
        currentSelectedLabel = defaultSelectNode.Text
        PerbaruiLabelStatusTerpilih()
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

                    dtRiwayat.Rows.Add(
                        If(item("nim")?.ToString(), ""),
                        If(item("nama")?.ToString(), ""),
                        prodiDisplay,
                        If(item("prodi_kode")?.ToString(), ""),
                        If(item("kelas")?.ToString(), ""),
                        If(item("status_kategori")?.ToString(), "Belum"),
                        If(item("status")?.ToString(), "Belum (0/0)")
                    )
                Next
            End If

            PerbaruiLabelStatusTerpilih()
            TampilkanData()
        Catch ex As Exception
            TampilkanErrorApi("memuat riwayat EDOM", ex)
        End Try
    End Function

    Private Sub PerbaruiLabelStatusTerpilih()
        Dim semLabel As String = If(cmbSemesterFilter.SelectedItem IsNot Nothing, cmbSemesterFilter.SelectedItem.ToString(), "-")
        lblStatusTerpilih.Text = "Filter Aktif: " & currentSelectedLabel & " (" & semLabel & ")"
    End Sub

    Private Async Sub cmbSemesterFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSemesterFilter.SelectedIndexChanged
        If _isInitializing Then Return
        Await MuatRiwayatAsync()
    End Sub

    Private Sub treeKategori_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles treeKategori.AfterSelect
        If e.Node IsNot Nothing Then
            currentFilter = If(TryCast(e.Node.Tag, TreeFilter), New TreeFilter("ALL", ""))
            currentSelectedLabel = e.Node.Text
            PerbaruiLabelStatusTerpilih()
            TampilkanData()
        End If
    End Sub

    Private Sub txtCariRiwayat_TextChanged(sender As Object, e As EventArgs) Handles txtCariRiwayat.TextChanged
        TampilkanData()
    End Sub

    Private Sub TampilkanData()
        If dtRiwayat Is Nothing Then Return
        If dgvRiwayat Is Nothing Then Return

        Dim keyword As String = txtCariRiwayat.Text.Trim().ToLower()
        dgvRiwayat.Rows.Clear()

        For Each row As DataRow In dtRiwayat.Rows
            Dim lolosTreeNode As Boolean = False
            If currentFilter.Kind = "ALL" Then
                lolosTreeNode = True
            ElseIf currentFilter.Kind = "PRODI" Then
                lolosTreeNode = String.Equals(row("ProdiKode").ToString(), currentFilter.Value, StringComparison.OrdinalIgnoreCase)
            ElseIf currentFilter.Kind = "KELAS" Then
                lolosTreeNode = String.Equals(row("Kelas").ToString(), currentFilter.Value, StringComparison.OrdinalIgnoreCase)
            End If

            If Not lolosTreeNode Then Continue For

            If keyword <> "" Then
                Dim nim As String = row("NIM").ToString().ToLower()
                Dim nama As String = row("Nama").ToString().ToLower()
                If Not (nim.Contains(keyword) OrElse nama.Contains(keyword)) Then
                    Continue For
                End If
            End If

            Dim statusText As String = row("Status").ToString()
            Dim statusKategori As String = row("StatusKategori").ToString()

            Dim rowIndex As Integer = dgvRiwayat.Rows.Add(
                row("NIM"),
                row("Nama"),
                row("Prodi"),
                row("Kelas"),
                statusText
            )

            Dim statusCell = dgvRiwayat.Rows(rowIndex).Cells("colStatus")
            statusCell.Style.Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)

            If String.Equals(statusKategori, "Lengkap", StringComparison.OrdinalIgnoreCase) Then
                statusCell.Style.ForeColor = ModTheme.ColorSuccess
                statusCell.Style.BackColor = ModTheme.ColorSuccessSoft
            ElseIf String.Equals(statusKategori, "Sebagian", StringComparison.OrdinalIgnoreCase) Then
                statusCell.Style.ForeColor = ModTheme.ColorWarningText
                statusCell.Style.BackColor = ModTheme.ColorWarningSoft
            Else
                statusCell.Style.ForeColor = ModTheme.ColorDangerText
                statusCell.Style.BackColor = ModTheme.ColorDangerSoft
            End If
        Next
    End Sub

End Class
