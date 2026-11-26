Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Public Class FormAdminKelolaPertanyaan
    Inherits System.Windows.Forms.Form

    Private Const AdminApiKey As String = "dev-admin-key"

    Private Class KompetensiItem
        Public Property Kode As String
        Public Property Nama As String

        Public Overrides Function ToString() As String
            Return Nama
        End Function
    End Class

    Private Class PertanyaanRow
        Public Property Id As Integer
        Public Property Nomor As Integer
        Public Property KompetensiKode As String
        Public Property KompetensiNama As String
        Public Property Teks As String
    End Class

    Private _allPertanyaan As New List(Of PertanyaanRow)()
    Private _activeKuesionerId As Integer? = Nothing
    Private _activeKuesionerTerkunci As Boolean = False
    Private _editingPertanyaanId As Integer? = Nothing
    Private _isLoading As Boolean = False

    Private Function EnsureAdminAccess() As Boolean
        If Not String.Equals(ModSession.Role, "admin", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show(
                "Akses ditolak. Hanya akun Admin yang dapat mengelola pertanyaan EDOM.",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Async Sub FormAdminKelolaPertanyaan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not EnsureAdminAccess() Then
            Me.Close()
            Return
        End If

        TerapkanTemaFigma()
        InisialisasiKompetensi()
        ApiService.SetApiKey(AdminApiKey)
        Await LoadActiveKuesionerAsync()
    End Sub

    Private Sub FormAdminKelolaPertanyaan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ApiService.SetApiKey(Nothing)
    End Sub

    Private Sub TerapkanTemaFigma()
        Me.BackColor = ModTheme.ColorContentBg
        panelSpacer.BackColor = ModTheme.ColorContentBg

        panelInputCard.BackColor = ModTheme.ColorCardBg
        panelTabelCard.BackColor = ModTheme.ColorCardBg
        ModTheme.AttachCardBorder(panelInputCard, ModTheme.ColorBorder)
        ModTheme.AttachCardBorder(panelTabelCard, ModTheme.ColorBorder)

        lblFormPertanyaanTitle.ForeColor = ModTheme.ColorTextPrimary
        lblTabelTitle.ForeColor = ModTheme.ColorTextPrimary
        lblJumlahPertanyaan.ForeColor = ModTheme.ColorPrimary

        For Each lbl In New Label() {lblKompetensi, lblTeksPertanyaan}
            lbl.ForeColor = ModTheme.ColorTextBody
        Next

        For Each lbl In New Label() {lblTeksHint, lblInfoStatus, lblFilterKomp, lblCari}
            lbl.ForeColor = ModTheme.ColorTextSecondary
        Next

        For Each cmb In New ComboBox() {cmbKompetensi, cmbFilterKompetensi}
            cmb.ForeColor = ModTheme.ColorTextPrimary
            cmb.BackColor = ModTheme.ColorCardBg
        Next

        txtTeksPertanyaan.ForeColor = ModTheme.ColorTextPrimary
        txtTeksPertanyaan.BackColor = ModTheme.ColorCardBg
        txtCariPertanyaan.ForeColor = ModTheme.ColorTextPrimary
        txtCariPertanyaan.BackColor = ModTheme.ColorCardBg

        ModTheme.StyleButtonPrimary(btnTambah)
        ModTheme.StyleButtonSuccess(btnUbah)
        ModTheme.StyleButtonDangerSoft(btnHapus)
        ModTheme.StyleButtonSecondary(btnReset)

        ModTheme.StyleDataGridView(dgvPertanyaan)
        colNo.DefaultCellStyle.Font = ModTheme.GetMonoFont(8.75F, FontStyle.Regular)
        colNo.DefaultCellStyle.ForeColor = ModTheme.ColorTextSecondary
        colNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colKompetensi.DefaultCellStyle.ForeColor = ModTheme.ColorPrimaryDeep
        colKompetensi.DefaultCellStyle.Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)
        colTeks.DefaultCellStyle.WrapMode = DataGridViewTriState.True

        ModTheme.ApplyFormThemeFonts(Me)
    End Sub

    Private Sub InisialisasiKompetensi()
        Dim daftar As New List(Of KompetensiItem) From {
            New KompetensiItem With {.Kode = "pedagogik", .Nama = "Kompetensi Pedagogik"},
            New KompetensiItem With {.Kode = "profesional", .Nama = "Kompetensi Profesional"},
            New KompetensiItem With {.Kode = "kepribadian", .Nama = "Kompetensi Kepribadian"},
            New KompetensiItem With {.Kode = "sosial", .Nama = "Kompetensi Sosial"}
        }

        cmbKompetensi.Items.Clear()
        cmbFilterKompetensi.Items.Clear()
        cmbFilterKompetensi.Items.Add(New KompetensiItem With {.Kode = "", .Nama = "Semua Kompetensi"})

        For Each item In daftar
            cmbKompetensi.Items.Add(item)
            cmbFilterKompetensi.Items.Add(item)
        Next

        If cmbKompetensi.Items.Count > 0 Then cmbKompetensi.SelectedIndex = 0
        If cmbFilterKompetensi.Items.Count > 0 Then cmbFilterKompetensi.SelectedIndex = 0
    End Sub

    Private Async Function LoadActiveKuesionerAsync() As Task
        If _isLoading Then Return
        _isLoading = True

        Try
            Dim listJson As String = Await ApiService.GetAsync("/admin/kuesioner")
            Dim arr As JArray = JArray.Parse(listJson)

            Dim targetId As Integer? = Nothing
            For Each obj As JObject In arr
                Dim status As String = If(obj("status"), "").ToString()
                If status.Equals("aktif", StringComparison.OrdinalIgnoreCase) Then
                    targetId = CInt(obj("id"))
                    Exit For
                End If
            Next

            If Not targetId.HasValue AndAlso arr.Count > 0 Then
                targetId = CInt(arr(0)("id"))
            End If

            If Not targetId.HasValue Then
                _activeKuesionerId = Nothing
                _activeKuesionerTerkunci = False
                _allPertanyaan.Clear()
                RenderTabelPertanyaan()
                UpdateControlsState()
                lblInfoStatus.Text = "Kuesioner aktif belum tersedia di server."
                lblInfoStatus.ForeColor = ModTheme.ColorWarning
                Return
            End If

            Dim detailJson As String = Await ApiService.GetAsync($"/admin/kuesioner/{targetId.Value}")
            Dim detail As JObject = JObject.Parse(detailJson)

            _activeKuesionerId = CInt(detail("id"))
            _activeKuesionerTerkunci = CBool(If(detail("terkunci"), False))

            _allPertanyaan.Clear()
            Dim kompArray = TryCast(detail("kompetensi"), JArray)
            If kompArray IsNot Nothing Then
                For Each komp As JObject In kompArray
                    Dim kode As String = If(komp("kode"), "").ToString()
                    Dim namaKomp As String = If(komp("nama"), kode).ToString()
                    Dim pArray = TryCast(komp("pertanyaan"), JArray)
                    If pArray IsNot Nothing Then
                        For Each p As JObject In pArray
                            _allPertanyaan.Add(New PertanyaanRow With {
                                .Id = CInt(p("id")),
                                .Nomor = CInt(If(p("nomor"), 0)),
                                .KompetensiKode = kode,
                                .KompetensiNama = namaKomp,
                                .Teks = If(p("teks"), "").ToString()
                            })
                        Next
                    End If
                Next
            End If

            ResetFormPertanyaan()
            RenderTabelPertanyaan()
            UpdateControlsState()
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal memuat pertanyaan EDOM: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat pertanyaan EDOM: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = False
        End Try
    End Function

    Private Sub RenderTabelPertanyaan()
        Dim filterKode As String = ""
        Dim filterItem = TryCast(cmbFilterKompetensi.SelectedItem, KompetensiItem)
        If filterItem IsNot Nothing Then
            filterKode = filterItem.Kode
        End If
        Dim keyword As String = txtCariPertanyaan.Text.Trim().ToLowerInvariant()

        dgvPertanyaan.Rows.Clear()

        Dim visibleCount As Integer = 0
        For Each row In _allPertanyaan
            If Not String.IsNullOrEmpty(filterKode) AndAlso Not row.KompetensiKode.Equals(filterKode, StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            If Not String.IsNullOrEmpty(keyword) AndAlso
               Not row.Teks.ToLowerInvariant().Contains(keyword) AndAlso
               Not row.KompetensiNama.ToLowerInvariant().Contains(keyword) Then
                Continue For
            End If

            Dim shortKomp As String = row.KompetensiNama.Replace("Kompetensi ", "")
            dgvPertanyaan.Rows.Add(row.Id, row.KompetensiKode, row.Nomor, shortKomp, row.Teks)
            visibleCount += 1
        Next

        dgvPertanyaan.ClearSelection()
        lblJumlahPertanyaan.Text = $"{visibleCount} dari {_allPertanyaan.Count} pertanyaan"
    End Sub

    Private Sub UpdateControlsState()
        Dim hasKuesioner As Boolean = _activeKuesionerId.HasValue
        Dim canEdit As Boolean = hasKuesioner AndAlso Not _activeKuesionerTerkunci

        If _activeKuesionerTerkunci Then
            lblInfoStatus.Text = "Kuesioner ini sudah memiliki responden sehingga pertanyaan tidak dapat diubah."
            lblInfoStatus.ForeColor = ModTheme.ColorWarning
        Else
            lblInfoStatus.Text = "Klik salah satu baris di tabel untuk mengedit atau menghapus pertanyaan."
            lblInfoStatus.ForeColor = ModTheme.ColorTextSecondary
        End If

        cmbKompetensi.Enabled = canEdit
        txtTeksPertanyaan.Enabled = canEdit
        btnTambah.Enabled = canEdit
        btnUbah.Enabled = canEdit AndAlso _editingPertanyaanId.HasValue
        btnHapus.Enabled = canEdit AndAlso _editingPertanyaanId.HasValue
        btnReset.Enabled = canEdit
    End Sub

    Private Sub ResetFormPertanyaan()
        _editingPertanyaanId = Nothing
        lblFormPertanyaanTitle.Text = "📝 Tambah Pertanyaan"
        txtTeksPertanyaan.Clear()
        dgvPertanyaan.ClearSelection()
        UpdateControlsState()
    End Sub

    Private Sub cmbFilterKompetensi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterKompetensi.SelectedIndexChanged
        RenderTabelPertanyaan()
    End Sub

    Private Sub txtCariPertanyaan_TextChanged(sender As Object, e As EventArgs) Handles txtCariPertanyaan.TextChanged
        RenderTabelPertanyaan()
    End Sub

    Private Sub dgvPertanyaan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPertanyaan.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvPertanyaan.Rows.Count Then Return

        Dim row = dgvPertanyaan.Rows(e.RowIndex)
        Dim pid As Integer = Convert.ToInt32(row.Cells("colId").Value)
        Dim kode As String = Convert.ToString(row.Cells("colKompKode").Value)
        Dim teks As String = Convert.ToString(row.Cells("colTeks").Value)

        _editingPertanyaanId = pid
        lblFormPertanyaanTitle.Text = $"✏️ Edit Pertanyaan #{pid}"

        For i As Integer = 0 To cmbKompetensi.Items.Count - 1
            Dim item = TryCast(cmbKompetensi.Items(i), KompetensiItem)
            If item IsNot Nothing AndAlso item.Kode.Equals(kode, StringComparison.OrdinalIgnoreCase) Then
                cmbKompetensi.SelectedIndex = i
                Exit For
            End If
        Next

        txtTeksPertanyaan.Text = teks
        UpdateControlsState()
    End Sub

    Private Async Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not EnsureAdminAccess() Then Return
        If Not _activeKuesionerId.HasValue Then
            MessageBox.Show("Kuesioner aktif tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedKomp = TryCast(cmbKompetensi.SelectedItem, KompetensiItem)
        Dim teks As String = txtTeksPertanyaan.Text.Trim()
        If selectedKomp Is Nothing OrElse teks.Length < 5 Then
            MessageBox.Show("Teks pertanyaan wajib diisi minimal 5 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTeksPertanyaan.Focus()
            Return
        End If

        Dim payload As New With {
            Key .kompetensi_kode = selectedKomp.Kode,
            Key .teks = teks
        }

        btnTambah.Enabled = False
        Try
            Await ApiService.PostAsync($"/admin/kuesioner/{_activeKuesionerId.Value}/pertanyaan", payload)
            MessageBox.Show("Pertanyaan EDOM berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Await LoadActiveKuesionerAsync()
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal menambahkan pertanyaan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan pertanyaan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UpdateControlsState()
        End Try
    End Sub

    Private Async Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not EnsureAdminAccess() Then Return
        If Not _editingPertanyaanId.HasValue OrElse Not _activeKuesionerId.HasValue Then
            MessageBox.Show("Pilih pertanyaan dari tabel terlebih dahulu untuk diubah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedKomp = TryCast(cmbKompetensi.SelectedItem, KompetensiItem)
        Dim teks As String = txtTeksPertanyaan.Text.Trim()
        If selectedKomp Is Nothing OrElse teks.Length < 5 Then
            MessageBox.Show("Teks pertanyaan wajib diisi minimal 5 karakter.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTeksPertanyaan.Focus()
            Return
        End If

        Dim payload As New With {
            Key .kompetensi_kode = selectedKomp.Kode,
            Key .teks = teks
        }

        btnUbah.Enabled = False
        Try
            Await ApiService.PutAsync($"/admin/pertanyaan/{_editingPertanyaanId.Value}", payload)
            MessageBox.Show("Pertanyaan EDOM berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Await LoadActiveKuesionerAsync()
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal mengubah pertanyaan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah pertanyaan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UpdateControlsState()
        End Try
    End Sub

    Private Async Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not EnsureAdminAccess() Then Return
        If Not _editingPertanyaanId.HasValue OrElse Not _activeKuesionerId.HasValue Then
            MessageBox.Show("Pilih pertanyaan dari tabel yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus pertanyaan #{_editingPertanyaanId.Value}?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If konfirmasi <> DialogResult.Yes Then Return

        btnHapus.Enabled = False
        Try
            Await ApiService.DeleteAsync($"/admin/pertanyaan/{_editingPertanyaanId.Value}")
            MessageBox.Show("Pertanyaan EDOM berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Await LoadActiveKuesionerAsync()
        Catch ex As ApiService.ApiException
            MessageBox.Show("Gagal menghapus pertanyaan: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menghapus pertanyaan: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UpdateControlsState()
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetFormPertanyaan()
    End Sub
End Class
