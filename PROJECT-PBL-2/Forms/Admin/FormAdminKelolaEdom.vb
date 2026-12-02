Imports System.Drawing
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminKelolaEdom
    Inherits System.Windows.Forms.Form

    Private _isLoading As Boolean = False
    Private _isInitializing As Boolean = False
    Private _aksesTerbuka As Boolean = True

    Private Class KelasOption
        Public Property Kode As String
        Public Property JumlahMahasiswa As Integer

        Public Overrides Function ToString() As String
            Return Kode
        End Function
    End Class

    Private Class DosenOption
        Public Property Nip As String
        Public Property Nama As String

        Public Overrides Function ToString() As String
            Return Nama
        End Function
    End Class

    Private Class MataKuliahOption
        Public Property Nama As String

        Public Overrides Function ToString() As String
            Return Nama
        End Function
    End Class

    Private Class PeriodeOption
        Public Property Semester As String

        Public Overrides Function ToString() As String
            Return Semester
        End Function
    End Class

    Private Async Sub FormAdminKelolaEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.Equals(ModSession.Role, "admin", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Akses ditolak. Hanya akun Admin yang dapat mengelola Penugasan EDOM.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        TerapkanTemaModern()
        AdminApiHelper.AktifkanApiKey()
        Await LoadMasterDataAsync()
        LoadStatusAksesAsync()
        Await LoadAssignmentsAsync()
    End Sub

    Private Sub TerapkanTemaModern()
        ModTheme.EnableDoubleBuffering(Me)
        Me.BackColor = ModTheme.ColorContentBg
        panelSpacer.BackColor = ModTheme.ColorContentBg

        panelInputCard.BackColor = ModTheme.ColorCardBg
        panelTabelCard.BackColor = ModTheme.ColorCardBg
        ModTheme.AttachCardBorder(panelInputCard, ModTheme.ColorBorder, ModTheme.RadiusCard)
        ModTheme.AttachCardBorder(panelTabelCard, ModTheme.ColorBorder, ModTheme.RadiusCard)
        ModTheme.AttachCardBorder(pnlAksesBanner, ModTheme.ColorBorder, ModTheme.RadiusControl)

        lblInputTitle.ForeColor = ModTheme.ColorTextPrimary
        lblInputSubtitle.ForeColor = ModTheme.ColorTextSecondary
        lblAksesSectionTitle.ForeColor = ModTheme.ColorTextPrimary
        lblTabelEdomTitle.ForeColor = ModTheme.ColorTextPrimary
        lblTabelSub.ForeColor = ModTheme.ColorTextSecondary
        pnlAksesDivider.BackColor = ModTheme.ColorRowBorder

        For Each lbl In New Label() {lblKelas, lblDosen, lblMatkul, lblSemester}
            lbl.ForeColor = ModTheme.ColorTextBody
        Next

        For Each cmb In New ComboBox() {cmbKelas, cmbDosen, cmbMatkul, cmbSemester}
            cmb.ForeColor = ModTheme.ColorTextPrimary
            cmb.BackColor = ModTheme.ColorCardBg
        Next

        ModTheme.StyleButtonPrimary(btnSimpan, UiIconKind.Plus)
        ModTheme.StyleButtonDangerSoft(btnHapus, UiIconKind.Trash)
        ModTheme.StyleButtonSecondary(btnReset, UiIconKind.Reset)
        ModTheme.StyleButtonSuccess(btnBukaAkses, UiIconKind.Unlock)
        ModTheme.StyleButtonDanger(btnTutupAkses, UiIconKind.Lock)

        ModTheme.StyleDataGridView(dgvEdom)
        colId.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colId.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colId.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        colKelasEdom.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colStatusEdom.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        AddHandler dgvEdom.CellPainting, AddressOf DgvEdom_CellPainting
        AddHandler dgvEdom.Paint, AddressOf DgvEdom_PaintEmptyState

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub DgvEdom_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = colStatusEdom.Index Then
            Dim statusText As String = Convert.ToString(If(e.Value, "Aktif"))
            Dim isClosed As Boolean = statusText.IndexOf("Ditutup", StringComparison.OrdinalIgnoreCase) >= 0
            Dim fg As Color = If(isClosed, ModTheme.ColorDangerText, ModTheme.ColorSuccess)
            Dim bg As Color = If(isClosed, ModTheme.ColorDangerSoft, ModTheme.ColorSuccessSoft)
            ModernUi.PaintStatusPillCell(e, statusText, fg, bg)
        End If
    End Sub

    Private Sub DgvEdom_PaintEmptyState(sender As Object, e As PaintEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)
        If dgv.Rows.Count > 0 Then Return
        Dim area As New Rectangle(0, dgv.ColumnHeadersHeight, dgv.Width, Math.Max(40, dgv.Height - dgv.ColumnHeadersHeight))
        Using f As Font = ModTheme.GetUiFont(9.0F, FontStyle.Regular)
            TextRenderer.DrawText(e.Graphics, "Belum ada Penugasan pada Periode EDOM ini.", f, area, ModTheme.ColorTextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub FormAdminKelolaEdom_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        AdminApiHelper.NonaktifkanApiKey()
    End Sub

    Private Async Sub LoadStatusAksesAsync()
        Try
            Dim json As String = Await ApiService.GetAsync("/akses")
            Dim obj = JObject.Parse(json)
            Dim terbuka As Boolean = CBool(If(obj("terbuka"), False))
            UpdateStatusAksesLabel(terbuka)
            ModSession.IsKuisionerOpen = terbuka
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal memuat status akses", ex)
        End Try
    End Sub

    Private Sub UpdateStatusAksesLabel(terbuka As Boolean)
        _aksesTerbuka = terbuka
        If terbuka Then
            pnlAksesBanner.BackColor = ModTheme.ColorSuccessSoft
            lblStatusAksesInfo.Text = "Status saat ini: Periode EDOM TERBUKA"
            lblStatusAksesInfo.ForeColor = ModTheme.ColorSuccess
        Else
            pnlAksesBanner.BackColor = ModTheme.ColorDangerSoft
            lblStatusAksesInfo.Text = "Status saat ini: Periode EDOM DITUTUP"
            lblStatusAksesInfo.ForeColor = ModTheme.ColorDangerText
        End If
        pnlAksesBanner.Invalidate()
    End Sub

    Private Sub IsiComboBox(Of T)(cmb As ComboBox, arr As JArray, mapper As Func(Of JToken, T), Optional selectedIndex As Integer = 0)
        cmb.Items.Clear()
        If arr IsNot Nothing Then
            For Each item In arr
                cmb.Items.Add(mapper(item))
            Next
        End If
        If cmb.Items.Count > 0 Then
            cmb.SelectedIndex = Math.Min(Math.Max(selectedIndex, 0), cmb.Items.Count - 1)
        End If
    End Sub

    Private Async Function LoadMasterDataAsync() As Task
        _isInitializing = True
        Try
            Dim json As String = Await ApiService.GetAsync("/admin/master")
            Dim data = JObject.Parse(json)

            IsiComboBox(cmbKelas, TryCast(data("kelas"), JArray), Function(k) New KelasOption With {
                .Kode = If(k("kode"), "").ToString(),
                .JumlahMahasiswa = CInt(If(k("jumlah_mahasiswa"), 0))
            })

            IsiComboBox(cmbDosen, TryCast(data("dosen"), JArray), Function(d) New DosenOption With {
                .Nip = If(d("nip"), "").ToString(),
                .Nama = If(d("nama"), "").ToString()
            })

            IsiComboBox(cmbMatkul, TryCast(data("mata_kuliah"), JArray), Function(m) New MataKuliahOption With {
                .Nama = If(m("nama"), "").ToString()
            })

            Dim periodeArr = TryCast(data("periode"), JArray)
            Dim activeIndex As Integer = 0
            If periodeArr IsNot Nothing Then
                For idx As Integer = 0 To periodeArr.Count - 1
                    If CBool(If(periodeArr(idx)("is_active"), False)) Then
                        activeIndex = idx
                        Exit For
                    End If
                Next
            End If
            IsiComboBox(cmbSemester, periodeArr, Function(p) New PeriodeOption With {
                .Semester = If(p("semester"), "").ToString()
            }, activeIndex)
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal memuat data master", ex)
        Finally
            _isInitializing = False
        End Try
    End Function

    Private Async Sub cmbSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSemester.SelectedIndexChanged
        If _isInitializing Then Return
        Await LoadAssignmentsAsync()
    End Sub

    Private Async Function LoadAssignmentsAsync() As Task
        If _isLoading Then Return
        _isLoading = True
        dgvEdom.Rows.Clear()

        Try
            Dim semester As String = ""
            Dim selectedPeriode = TryCast(cmbSemester.SelectedItem, PeriodeOption)
            If selectedPeriode IsNot Nothing Then
                semester = selectedPeriode.Semester
            ElseIf cmbSemester.SelectedItem IsNot Nothing Then
                semester = cmbSemester.SelectedItem.ToString().Replace(" ", "")
            End If

            Dim endpoint As String = "/admin/penugasan"
            If Not String.IsNullOrWhiteSpace(semester) Then
                endpoint &= "?semester=" & Uri.EscapeDataString(semester)
            End If

            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim items = JArray.Parse(json)

            For Each item In items
                Dim id As Integer = CInt(item("id"))
                Dim kelas As String = If(item("kelas"), "").ToString()
                Dim dosen As String = If(item("nama_dosen"), "").ToString()
                Dim matkul As String = If(item("matkul"), "").ToString()
                Dim sem As String = If(item("semester"), "").ToString()
                Dim statusApi As String = If(item("status"), "Aktif").ToString()
                Dim progresPengisian As String = If(item("progres_pengisian"), "").ToString()
                Dim statusDisplay As String = If(String.IsNullOrWhiteSpace(progresPengisian), statusApi, $"{statusApi} ({progresPengisian})")

                dgvEdom.Rows.Add(id, kelas, dosen, matkul, sem, statusDisplay)
            Next

            lblTabelSub.Text = $"Periode {If(String.IsNullOrWhiteSpace(semester), "-", semester)}  •  {dgvEdom.Rows.Count} Penugasan terdaftar"
            dgvEdom.Invalidate()
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal memuat penugasan", ex)
        Finally
            _isLoading = False
        End Try
    End Function

    Private Sub ResetForm()
        If cmbKelas.Items.Count > 0 Then cmbKelas.SelectedIndex = 0
        If cmbDosen.Items.Count > 0 Then cmbDosen.SelectedIndex = 0
        If cmbMatkul.Items.Count > 0 Then cmbMatkul.SelectedIndex = 0
    End Sub

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim selectedKelas = TryCast(cmbKelas.SelectedItem, KelasOption)
        Dim selectedDosen = TryCast(cmbDosen.SelectedItem, DosenOption)
        Dim selectedMataKuliah = TryCast(cmbMatkul.SelectedItem, MataKuliahOption)
        Dim selectedPeriode = TryCast(cmbSemester.SelectedItem, PeriodeOption)

        If selectedKelas Is Nothing OrElse selectedDosen Is Nothing OrElse selectedMataKuliah Is Nothing OrElse selectedPeriode Is Nothing Then
            MessageBox.Show("Mohon lengkapi seluruh data Penugasan terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim payload As New With {
            Key .kelas = selectedKelas.Kode,
            Key .id_dosen = selectedDosen.Nip,
            Key .nama_dosen = selectedDosen.Nama,
            Key .matkul = selectedMataKuliah.Nama,
            Key .semester = selectedPeriode.Semester
        }

        Try
            Await ApiService.PostAsync("/admin/penugasan", payload)
            MessageBox.Show("Penugasan EDOM berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            Await LoadAssignmentsAsync()
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal menyimpan penugasan", ex)
        End Try
    End Sub

    Private Async Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If dgvEdom.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris Penugasan yang ingin dihapus pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus Penugasan yang dipilih?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim selectedId As Integer = Convert.ToInt32(dgvEdom.SelectedRows(0).Cells(0).Value)
            Try
                Await ApiService.DeleteAsync($"/admin/penugasan/{selectedId}")
                MessageBox.Show("Penugasan EDOM berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Await LoadAssignmentsAsync()
            Catch ex As Exception
                AdminApiHelper.TampilkanError("Gagal menghapus penugasan", ex)
            End Try
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Async Sub btnBukaAkses_Click(sender As Object, e As EventArgs) Handles btnBukaAkses.Click
        Try
            Await ApiService.PutAsync("/admin/akses", New With {Key .terbuka = True})
            UpdateStatusAksesLabel(True)
            ModSession.IsKuisionerOpen = True
            Await LoadAssignmentsAsync()
            MessageBox.Show("Akses pengisian Kuesioner EDOM untuk seluruh Mahasiswa berhasil DIBUKA.", "Status Periode EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal membuka akses", ex)
        End Try
    End Sub

    Private Async Sub btnTutupAkses_Click(sender As Object, e As EventArgs) Handles btnTutupAkses.Click
        Try
            Await ApiService.PutAsync("/admin/akses", New With {Key .terbuka = False})
            UpdateStatusAksesLabel(False)
            ModSession.IsKuisionerOpen = False
            Await LoadAssignmentsAsync()
            MessageBox.Show("Akses pengisian Kuesioner EDOM telah DITUTUP. Mahasiswa tidak dapat mengisi Evaluasi baru.", "Status Periode EDOM", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            AdminApiHelper.TampilkanError("Gagal menutup akses", ex)
        End Try
    End Sub

End Class
