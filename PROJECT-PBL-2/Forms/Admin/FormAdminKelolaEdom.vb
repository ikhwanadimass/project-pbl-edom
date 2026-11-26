Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminKelolaEdom
    Inherits System.Windows.Forms.Form

    Private Const AdminApiKey As String = "dev-admin-key"
    Private _isLoading As Boolean = False
    Private _isInitializing As Boolean = False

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
        Public Property Kode As String
        Public Property Nama As String

        Public Overrides Function ToString() As String
            Return Nama
        End Function
    End Class

    Private Class PeriodeOption
        Public Property Semester As String
        Public Property Label As String
        Public Property IsActive As Boolean

        Public Overrides Function ToString() As String
            Return Semester
        End Function
    End Class

    Private Async Sub FormAdminKelolaEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.Equals(ModSession.Role, "admin", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Akses ditolak. Hanya akun Admin yang dapat mengelola data EDOM.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        TerapkanTemaFigma()
        ApiService.SetApiKey(AdminApiKey)
        Await LoadMasterDataAsync()
        LoadStatusAksesAsync()
        Await LoadAssignmentsAsync()
    End Sub

    Private Sub TerapkanTemaFigma()
        Me.BackColor = ModTheme.ColorContentBg

        panelInputCard.BackColor = ModTheme.ColorCardBg
        panelTabelCard.BackColor = ModTheme.ColorCardBg
        ModTheme.AttachCardBorder(panelInputCard, ModTheme.ColorBorder)
        ModTheme.AttachCardBorder(panelTabelCard, ModTheme.ColorBorder)

        lblInputTitle.ForeColor = ModTheme.ColorTextPrimary
        lblAksesSectionTitle.ForeColor = ModTheme.ColorTextPrimary
        lblTabelEdomTitle.ForeColor = ModTheme.ColorTextPrimary
        lblStatusAksesInfo.ForeColor = ModTheme.ColorTextSecondary

        For Each lbl In New Label() {lblKelas, lblDosen, lblMatkul, lblSemester}
            lbl.ForeColor = ModTheme.ColorTextBody
        Next

        For Each cmb In New ComboBox() {cmbKelas, cmbDosen, cmbMatkul, cmbSemester}
            cmb.ForeColor = ModTheme.ColorTextPrimary
            cmb.BackColor = ModTheme.ColorCardBg
        Next

        ModTheme.StyleButtonPrimary(btnSimpan)
        ModTheme.StyleButtonDangerSoft(btnHapus)
        ModTheme.StyleButtonSecondary(btnReset)
        ModTheme.StyleButtonSuccess(btnBukaAkses)
        ModTheme.StyleButtonDanger(btnTutupAkses)

        ModTheme.StyleDataGridView(dgvEdom)
        colId.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colId.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colStatusEdom.DefaultCellStyle.ForeColor = ModTheme.ColorSuccess
        colStatusEdom.DefaultCellStyle.BackColor = ModTheme.ColorSuccessSoft
        colStatusEdom.DefaultCellStyle.Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub FormAdminKelolaEdom_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ApiService.SetApiKey(Nothing)
    End Sub

    Private Async Sub LoadStatusAksesAsync()
        Try
            Dim json As String = Await ApiService.GetAsync("/akses")
            Dim obj = JObject.Parse(json)
            Dim terbuka As Boolean = CBool(If(obj("terbuka"), False))
            UpdateStatusAksesLabel(terbuka)
            ModSession.IsKuisionerOpen = terbuka
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal memuat status akses: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat status akses: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateStatusAksesLabel(terbuka As Boolean)
        If terbuka Then
            lblStatusAksesInfo.Text = "Status saat ini: Kuisioner TERBUKA"
            lblStatusAksesInfo.ForeColor = ModTheme.ColorSuccess
        Else
            lblStatusAksesInfo.Text = "Status saat ini: Kuisioner DITUTUP"
            lblStatusAksesInfo.ForeColor = ModTheme.ColorDanger
        End If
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
                .Kode = If(m("kode"), "").ToString(),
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
                .Semester = If(p("semester"), "").ToString(),
                .Label = If(p("label"), "").ToString(),
                .IsActive = CBool(If(p("is_active"), False))
            }, activeIndex)
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal memuat data master: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data master: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

                Dim rowIndex As Integer = dgvEdom.Rows.Add(id, kelas, dosen, matkul, sem, statusDisplay)
                If String.Equals(statusApi, "Ditutup", StringComparison.OrdinalIgnoreCase) Then
                    Dim statusCell = dgvEdom.Rows(rowIndex).Cells("colStatusEdom")
                    statusCell.Style.ForeColor = ModTheme.ColorDanger
                    statusCell.Style.BackColor = Color.FromArgb(254, 226, 226)
                End If
            Next
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal memuat penugasan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat penugasan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            MessageBox.Show("Mohon lengkapi seluruh field data EDOM!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
            MessageBox.Show("Paket data EDOM berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
            Await LoadAssignmentsAsync()
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal menyimpan penugasan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan penugasan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If dgvEdom.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris data EDOM yang ingin dihapus pada tabel!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus data EDOM yang dipilih?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Dim selectedId As Integer = Convert.ToInt32(dgvEdom.SelectedRows(0).Cells(0).Value)
            Try
                Await ApiService.DeleteAsync($"/admin/penugasan/{selectedId}")
                MessageBox.Show("Data EDOM berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Await LoadAssignmentsAsync()
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal menghapus penugasan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus penugasan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            MessageBox.Show("Akses pengisian kuisioner EDOM untuk seluruh mahasiswa berhasil DIBUKA.", "Status Akses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal membuka akses: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal membuka akses: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub btnTutupAkses_Click(sender As Object, e As EventArgs) Handles btnTutupAkses.Click
        Try
            Await ApiService.PutAsync("/admin/akses", New With {Key .terbuka = False})
            UpdateStatusAksesLabel(False)
            ModSession.IsKuisionerOpen = False
            Await LoadAssignmentsAsync()
            MessageBox.Show("Akses pengisian kuisioner EDOM telah DITUTUP. Mahasiswa tidak dapat mengisi kuisioner lagi.", "Status Akses", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal menutup akses: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menutup akses: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class

