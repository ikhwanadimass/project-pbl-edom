Imports PROJECT_PBL_2.Modules

Public Class FormAdminKelolaEdom
    Inherits System.Windows.Forms.Form

    Private dtEdom As DataTable
    Private nextId As Integer = 5

    Private Sub FormAdminKelolaEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateStatusAksesLabel()
        InisialisasiDataEdom()
        ResetForm()
    End Sub

    Private Sub UpdateStatusAksesLabel()
        If ModSession.IsKuisionerOpen Then
            lblStatusAksesInfo.Text = "Status saat ini: Kuisioner TERBUKA"
            lblStatusAksesInfo.ForeColor = ModTheme.ColorSuccess
        Else
            lblStatusAksesInfo.Text = "Status saat ini: Kuisioner DITUTUP"
            lblStatusAksesInfo.ForeColor = ModTheme.ColorDanger
        End If
    End Sub

    Private Sub InisialisasiDataEdom()
        dtEdom = New DataTable()
        dtEdom.Columns.Add("ID", GetType(Integer))
        dtEdom.Columns.Add("Kelas", GetType(String))
        dtEdom.Columns.Add("Dosen", GetType(String))
        dtEdom.Columns.Add("Matkul", GetType(String))
        dtEdom.Columns.Add("Semester", GetType(String))
        dtEdom.Columns.Add("Status", GetType(String))

        ' Sample data paket EDOM
        dtEdom.Rows.Add(1, "TI-3C", "Dr. Ir. Hendra, M.Kom.", "Pemrograman Visual", "2026/2027 - Ganjil", "Aktif")
        dtEdom.Rows.Add(2, "TI-3A", "Siti Rahmawati, S.T., M.T.", "Basis Data Lanjut", "2026/2027 - Ganjil", "Aktif")
        dtEdom.Rows.Add(3, "TMJ-3B", "Agus Setiawan, M.Cs.", "Jaringan Komputer", "2026/2027 - Ganjil", "Aktif")
        dtEdom.Rows.Add(4, "RKS-3A", "Bambang Supriyadi, M.T.", "Sistem Keamanan Siber", "2026/2027 - Ganjil", "Aktif")

        MuatUlangTabel()
    End Sub

    Private Sub MuatUlangTabel()
        dgvEdom.Rows.Clear()
        For Each row As DataRow In dtEdom.Rows
            dgvEdom.Rows.Add(row("ID"), row("Kelas"), row("Dosen"), row("Matkul"), row("Semester"), row("Status"))
        Next
    End Sub

    Private Sub ResetForm()
        If cmbKelas.Items.Count > 0 Then cmbKelas.SelectedIndex = 0
        If cmbDosen.Items.Count > 0 Then cmbDosen.SelectedIndex = 0
        If cmbMatkul.Items.Count > 0 Then cmbMatkul.SelectedIndex = 0
        If cmbSemester.Items.Count > 0 Then cmbSemester.SelectedIndex = 0
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If cmbKelas.Text = "" OrElse cmbDosen.Text = "" OrElse cmbMatkul.Text = "" OrElse cmbSemester.Text = "" Then
            MessageBox.Show("Mohon lengkapi seluruh field data EDOM!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        dtEdom.Rows.Add(nextId, cmbKelas.Text, cmbDosen.Text, cmbMatkul.Text, cmbSemester.Text, "Aktif")
        nextId += 1
        MuatUlangTabel()

        MessageBox.Show("Paket data EDOM berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ResetForm()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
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
            For i As Integer = dtEdom.Rows.Count - 1 To 0 Step -1
                If Convert.ToInt32(dtEdom.Rows(i)("ID")) = selectedId Then
                    dtEdom.Rows.RemoveAt(i)
                    Exit For
                End If
            Next
            MuatUlangTabel()
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Sub btnBukaAkses_Click(sender As Object, e As EventArgs) Handles btnBukaAkses.Click
        ModSession.IsKuisionerOpen = True
        UpdateStatusAksesLabel()
        MessageBox.Show("Akses pengisian kuisioner EDOM untuk seluruh mahasiswa berhasil DIBUKA.", "Status Akses", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnTutupAkses_Click(sender As Object, e As EventArgs) Handles btnTutupAkses.Click
        ModSession.IsKuisionerOpen = False
        UpdateStatusAksesLabel()
        MessageBox.Show("Akses pengisian kuisioner EDOM telah DITUTUP. Mahasiswa tidak dapat mengisi kuisioner lagi.", "Status Akses", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

End Class

