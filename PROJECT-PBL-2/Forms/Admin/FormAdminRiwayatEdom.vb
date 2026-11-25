Imports PROJECT_PBL_2.Modules

Public Class FormAdminRiwayatEdom
    Inherits System.Windows.Forms.Form

    Private dtRiwayat As DataTable
    Private currentSelectedFilter As String = "TI-3C"

    Private Sub FormAdminRiwayatEdom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TerapkanTemaFigma()
        InisialisasiDataRiwayat()
        If cmbSemesterFilter.Items.Count > 0 Then
            cmbSemesterFilter.SelectedIndex = 0 ' Default: 2026/2027 - Ganjil (Sem 1, 3, 5, 7)
        End If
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

    ' Event saat pengguna mengganti filter Semester (Ganjil / Genap)
    Private Sub cmbSemesterFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSemesterFilter.SelectedIndexChanged
        Dim isGanjil As Boolean = cmbSemesterFilter.Text.Contains("Ganjil")
        MuatPohonKategori(isGanjil)
    End Sub

    Private Sub MuatPohonKategori(ByVal isGanjil As Boolean)
        treeKategori.Nodes.Clear()

        Dim rootNode As TreeNode = treeKategori.Nodes.Add("Teknik Informatika dan Komputer")

        Dim prodiList As String() = {
            "Teknik Informatika D4",
            "Teknik Multimedia dan Jaringan D4",
            "Teknik Multimedia Digital D4",
            "Rekayasa Keamanan Siber D4"
        }

        Dim kodeProdi As String() = {"TI", "TMJ", "TMD", "RKS"}
        Dim semesters As Integer() = If(isGanjil, New Integer() {1, 3, 5, 7}, New Integer() {2, 4, 6, 8})

        Dim defaultSelectNode As TreeNode = Nothing

        For i As Integer = 0 To prodiList.Length - 1
            Dim prodiName As String = prodiList(i)
            Dim prodiKode As String = kodeProdi(i)
            Dim nodeProdi As TreeNode = rootNode.Nodes.Add(prodiName)

            For Each sem As Integer In semesters
                ' Tambahkan kelas A dan B (dan C untuk TI-3)
                Dim kelasA As String = prodiKode & "-" & sem.ToString() & "A"
                Dim kelasB As String = prodiKode & "-" & sem.ToString() & "B"

                Dim nodeA As TreeNode = nodeProdi.Nodes.Add(kelasA)
                Dim nodeB As TreeNode = nodeProdi.Nodes.Add(kelasB)

                If defaultSelectNode Is Nothing Then
                    defaultSelectNode = nodeA
                End If

                If prodiKode = "TI" AndAlso sem = 3 Then
                    Dim nodeC As TreeNode = nodeProdi.Nodes.Add("TI-3C")
                    If isGanjil Then defaultSelectNode = nodeC
                End If
            Next
        Next

        treeKategori.ExpandAll()
        If defaultSelectNode IsNot Nothing Then
            treeKategori.SelectedNode = defaultSelectNode
        End If
    End Sub

    Private Sub InisialisasiDataRiwayat()
        dtRiwayat = New DataTable()
        dtRiwayat.Columns.Add("NIM", GetType(String))
        dtRiwayat.Columns.Add("Nama", GetType(String))
        dtRiwayat.Columns.Add("Prodi", GetType(String))
        dtRiwayat.Columns.Add("Kelas", GetType(String))
        dtRiwayat.Columns.Add("SemesterTipe", GetType(String)) ' Ganjil atau Genap
        dtRiwayat.Columns.Add("Status", GetType(String))       ' Sudah Mengisi / Belum Mengisi

        ' Tambahkan data dummy mahasiswa lengkap untuk TI, TMJ, TMD, RKS (Ganjil & Genap)
        TambahDataDummy()
    End Sub

    Private Sub TambahDataDummy()
        ' =================== SEMESTER GANJIL ===================
        ' TI Semester 3 (Kelompok PBL Ceteerelceplusvi di TI-3C)
        TambahMhs("2507411056", "Danar Gading", "Teknik Informatika D4", "TI-3C", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411021", "Farhan Hariri", "Teknik Informatika D4", "TI-3C", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411088", "Muhamad Yogi Iswara", "Teknik Informatika D4", "TI-3C", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411059", "Muhammad Farhan", "Teknik Informatika D4", "TI-3C", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411022", "Muhammad Ikhwan", "Teknik Informatika D4", "TI-3C", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411099", "Rafi Ahmad Pratama", "Teknik Informatika D4", "TI-3C", "Ganjil", "Belum Mengisi")

        ' TI-3A & TI-3B
        TambahMhs("2507411001", "Ahmad Fauzi", "Teknik Informatika D4", "TI-3A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411002", "Bima Sakti", "Teknik Informatika D4", "TI-3A", "Ganjil", "Belum Mengisi")
        TambahMhs("2507411003", "Cahyo Utomo", "Teknik Informatika D4", "TI-3A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411004", "Dinda Permata", "Teknik Informatika D4", "TI-3B", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507411005", "Eka Putri Lestari", "Teknik Informatika D4", "TI-3B", "Ganjil", "Belum Mengisi")

        ' TI Semester 1 (Angkatan 2026)
        TambahMhs("2607411010", "Aditya Bagus", "Teknik Informatika D4", "TI-1A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2607411011", "Bella Safitri", "Teknik Informatika D4", "TI-1A", "Ganjil", "Belum Mengisi")
        TambahMhs("2607411020", "Chairil Anwar", "Teknik Informatika D4", "TI-1B", "Ganjil", "Sudah Mengisi")
        TambahMhs("2607411021", "Devi Maharani", "Teknik Informatika D4", "TI-1B", "Ganjil", "Belum Mengisi")

        ' TI Semester 5 (Angkatan 2024)
        TambahMhs("2407411030", "Galang Perkasa", "Teknik Informatika D4", "TI-5A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2407411031", "Hana Fitria", "Teknik Informatika D4", "TI-5A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2407411040", "Irfan Hakim", "Teknik Informatika D4", "TI-5B", "Ganjil", "Belum Mengisi")
        TambahMhs("2407411041", "Jessica Mila", "Teknik Informatika D4", "TI-5B", "Ganjil", "Sudah Mengisi")

        ' TI Semester 7 (Angkatan 2023)
        TambahMhs("2307411050", "Kurnia Sandi", "Teknik Informatika D4", "TI-7A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2307411051", "Lina Marlina", "Teknik Informatika D4", "TI-7A", "Ganjil", "Belum Mengisi")
        TambahMhs("2307411060", "Mario Teguh", "Teknik Informatika D4", "TI-7B", "Ganjil", "Sudah Mengisi")

        ' TMJ Semester 1, 3, 5, 7
        TambahMhs("2607421001", "Naufal Zaki", "Teknik Multimedia dan Jaringan D4", "TMJ-1A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2607421002", "Olivia Putri", "Teknik Multimedia dan Jaringan D4", "TMJ-1B", "Ganjil", "Belum Mengisi")
        TambahMhs("2507421010", "Pandu Wijaya", "Teknik Multimedia dan Jaringan D4", "TMJ-3A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507421011", "Qori Sandioriva", "Teknik Multimedia dan Jaringan D4", "TMJ-3B", "Ganjil", "Belum Mengisi")
        TambahMhs("2407421020", "Rangga Raditya", "Teknik Multimedia dan Jaringan D4", "TMJ-5A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2407421021", "Salsa Bila", "Teknik Multimedia dan Jaringan D4", "TMJ-5B", "Ganjil", "Sudah Mengisi")
        TambahMhs("2307421030", "Tio Nugroho", "Teknik Multimedia dan Jaringan D4", "TMJ-7A", "Ganjil", "Belum Mengisi")
        TambahMhs("2307421031", "Umar Faruq", "Teknik Multimedia dan Jaringan D4", "TMJ-7B", "Ganjil", "Sudah Mengisi")

        ' TMD Semester 1, 3, 5, 7
        TambahMhs("2607431001", "Vina Panduwinata", "Teknik Multimedia Digital D4", "TMD-1A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2607431002", "Wahyu Hidayat", "Teknik Multimedia Digital D4", "TMD-1B", "Ganjil", "Belum Mengisi")
        TambahMhs("2507431010", "Xavier Malik", "Teknik Multimedia Digital D4", "TMD-3A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507431011", "Yasmin Zahra", "Teknik Multimedia Digital D4", "TMD-3B", "Ganjil", "Belum Mengisi")
        TambahMhs("2407431020", "Zainal Abidin", "Teknik Multimedia Digital D4", "TMD-5A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2407431021", "Aldo Jonathan", "Teknik Multimedia Digital D4", "TMD-5B", "Ganjil", "Sudah Mengisi")
        TambahMhs("2307431030", "Bunga Citra", "Teknik Multimedia Digital D4", "TMD-7A", "Ganjil", "Belum Mengisi")
        TambahMhs("2307431031", "Chandra Darusman", "Teknik Multimedia Digital D4", "TMD-7B", "Ganjil", "Sudah Mengisi")

        ' RKS Semester 1, 3, 5, 7
        TambahMhs("2607441001", "Deni Saputra", "Rekayasa Keamanan Siber D4", "RKS-1A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2607441002", "Erna Susanti", "Rekayasa Keamanan Siber D4", "RKS-1B", "Ganjil", "Belum Mengisi")
        TambahMhs("2507441010", "Gilang Ramadhan", "Rekayasa Keamanan Siber D4", "RKS-3A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2507441011", "Hesti Purwadinata", "Rekayasa Keamanan Siber D4", "RKS-3B", "Ganjil", "Belum Mengisi")
        TambahMhs("2407441020", "Indra Priawan", "Rekayasa Keamanan Siber D4", "RKS-5A", "Ganjil", "Sudah Mengisi")
        TambahMhs("2407441021", "Joko Anwar", "Rekayasa Keamanan Siber D4", "RKS-5B", "Ganjil", "Sudah Mengisi")
        TambahMhs("2307441030", "Kenzo Sebastian", "Rekayasa Keamanan Siber D4", "RKS-7A", "Ganjil", "Belum Mengisi")
        TambahMhs("2307441031", "Luna Maya", "Rekayasa Keamanan Siber D4", "RKS-7B", "Ganjil", "Sudah Mengisi")

        ' =================== SEMESTER GENAP ===================
        ' TI Semester 2, 4, 6, 8
        TambahMhs("2607412001", "Ahmad Zaki", "Teknik Informatika D4", "TI-2A", "Genap", "Sudah Mengisi")
        TambahMhs("2607412002", "Bintang Samudra", "Teknik Informatika D4", "TI-2B", "Genap", "Belum Mengisi")
        TambahMhs("2507412010", "Citra Kirana", "Teknik Informatika D4", "TI-4A", "Genap", "Sudah Mengisi")
        TambahMhs("2507412011", "Doni Salman", "Teknik Informatika D4", "TI-4B", "Genap", "Belum Mengisi")
        TambahMhs("2407412020", "Eko Yuli", "Teknik Informatika D4", "TI-6A", "Genap", "Sudah Mengisi")
        TambahMhs("2407412021", "Fira Basuki", "Teknik Informatika D4", "TI-6B", "Genap", "Sudah Mengisi")
        TambahMhs("2307412030", "Genta Buana", "Teknik Informatika D4", "TI-8A", "Genap", "Belum Mengisi")
        TambahMhs("2307412031", "Helmi Yahya", "Teknik Informatika D4", "TI-8B", "Genap", "Sudah Mengisi")

        ' TMJ Semester 2, 4, 6, 8
        TambahMhs("2607422001", "Iwan Fals", "Teknik Multimedia dan Jaringan D4", "TMJ-2A", "Genap", "Sudah Mengisi")
        TambahMhs("2607422002", "Julia Perez", "Teknik Multimedia dan Jaringan D4", "TMJ-2B", "Genap", "Belum Mengisi")
        TambahMhs("2507422010", "Kiki Amalia", "Teknik Multimedia dan Jaringan D4", "TMJ-4A", "Genap", "Sudah Mengisi")
        TambahMhs("2507422011", "Lukman Sardi", "Teknik Multimedia dan Jaringan D4", "TMJ-4B", "Genap", "Belum Mengisi")
        TambahMhs("2407422020", "Maudy Ayunda", "Teknik Multimedia dan Jaringan D4", "TMJ-6A", "Genap", "Sudah Mengisi")
        TambahMhs("2407422021", "Nino Fernandez", "Teknik Multimedia dan Jaringan D4", "TMJ-6B", "Genap", "Sudah Mengisi")
        TambahMhs("2307422030", "Oki Setiana", "Teknik Multimedia dan Jaringan D4", "TMJ-8A", "Genap", "Belum Mengisi")
        TambahMhs("2307422031", "Prilly Latuconsina", "Teknik Multimedia dan Jaringan D4", "TMJ-8B", "Genap", "Sudah Mengisi")

        ' TMD Semester 2, 4, 6, 8
        TambahMhs("2607432001", "Qausar Harta", "Teknik Multimedia Digital D4", "TMD-2A", "Genap", "Sudah Mengisi")
        TambahMhs("2607432002", "Raisa Andriana", "Teknik Multimedia Digital D4", "TMD-2B", "Genap", "Belum Mengisi")
        TambahMhs("2507432010", "Sule Prikitiew", "Teknik Multimedia Digital D4", "TMD-4A", "Genap", "Sudah Mengisi")
        TambahMhs("2507432011", "Tukul Arwana", "Teknik Multimedia Digital D4", "TMD-4B", "Genap", "Belum Mengisi")
        TambahMhs("2407432020", "Uya Kuya", "Teknik Multimedia Digital D4", "TMD-6A", "Genap", "Sudah Mengisi")
        TambahMhs("2407432021", "Vino G Bastian", "Teknik Multimedia Digital D4", "TMD-6B", "Genap", "Sudah Mengisi")
        TambahMhs("2307432030", "Wulan Guritno", "Teknik Multimedia Digital D4", "TMD-8A", "Genap", "Belum Mengisi")
        TambahMhs("2307432031", "Xena Warrior", "Teknik Multimedia Digital D4", "TMD-8B", "Genap", "Sudah Mengisi")

        ' RKS Semester 2, 4, 6, 8
        TambahMhs("2607442001", "Yayan Ruhian", "Rekayasa Keamanan Siber D4", "RKS-2A", "Genap", "Sudah Mengisi")
        TambahMhs("2607442002", "Zaskia Sungkar", "Rekayasa Keamanan Siber D4", "RKS-2B", "Genap", "Belum Mengisi")
        TambahMhs("2507442010", "Ari Lasso", "Rekayasa Keamanan Siber D4", "RKS-4A", "Genap", "Sudah Mengisi")
        TambahMhs("2507442011", "Bams Samsons", "Rekayasa Keamanan Siber D4", "RKS-4B", "Genap", "Belum Mengisi")
        TambahMhs("2407442020", "Charly Van Houtten", "Rekayasa Keamanan Siber D4", "RKS-6A", "Genap", "Sudah Mengisi")
        TambahMhs("2407442021", "Duta Sheila", "Rekayasa Keamanan Siber D4", "RKS-6B", "Genap", "Sudah Mengisi")
        TambahMhs("2307442030", "Ebiet G Ade", "Rekayasa Keamanan Siber D4", "RKS-8A", "Genap", "Belum Mengisi")
        TambahMhs("2307442031", "Fariz RM", "Rekayasa Keamanan Siber D4", "RKS-8B", "Genap", "Sudah Mengisi")
    End Sub

    Private Sub TambahMhs(nim As String, nama As String, prodi As String, kelas As String, semTipe As String, status As String)
        dtRiwayat.Rows.Add(nim, nama, prodi, kelas, semTipe, status)
    End Sub

    Private Sub treeKategori_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles treeKategori.AfterSelect
        If e.Node IsNot Nothing Then
            currentSelectedFilter = e.Node.Text
            lblStatusTerpilih.Text = "Filter Aktif: " & e.Node.Text & " (" & cmbSemesterFilter.Text.Split("("c)(0).Trim() & ")"
            TampilkanData()
        End If
    End Sub

    Private Sub txtCariRiwayat_TextChanged(sender As Object, e As EventArgs) Handles txtCariRiwayat.TextChanged
        TampilkanData()
    End Sub

    Private Sub TampilkanData()
        If dtRiwayat Is Nothing Then Return
        If dgvRiwayat Is Nothing Then Return

        Dim isGanjil As Boolean = cmbSemesterFilter.Text.Contains("Ganjil")
        Dim semesterFilterTarget As String = If(isGanjil, "Ganjil", "Genap")
        Dim keyword As String = txtCariRiwayat.Text.Trim().ToLower()

        dgvRiwayat.Rows.Clear()

        For Each row As DataRow In dtRiwayat.Rows
            ' Filter 1: Cek tipe semester (Ganjil vs Genap)
            If row("SemesterTipe").ToString() <> semesterFilterTarget Then
                Continue For
            End If

            ' Filter 2: Cek node TreeView yang sedang dipilih
            Dim lolosTreeNode As Boolean = False
            If currentSelectedFilter = "Teknik Informatika dan Komputer" Then
                lolosTreeNode = True
            ElseIf currentSelectedFilter.Contains("Teknik Informatika D4") Then
                lolosTreeNode = row("Prodi").ToString().Contains("Teknik Informatika D4")
            ElseIf currentSelectedFilter.Contains("Teknik Multimedia dan Jaringan D4") Then
                lolosTreeNode = row("Prodi").ToString().Contains("Teknik Multimedia dan Jaringan D4")
            ElseIf currentSelectedFilter.Contains("Teknik Multimedia Digital D4") Then
                lolosTreeNode = row("Prodi").ToString().Contains("Teknik Multimedia Digital D4")
            ElseIf currentSelectedFilter.Contains("Rekayasa Keamanan Siber D4") Then
                lolosTreeNode = row("Prodi").ToString().Contains("Rekayasa Keamanan Siber D4")
            Else
                ' Berarti node kelas spesifik, misal "TI-3C", "TMJ-1A", dst.
                lolosTreeNode = (row("Kelas").ToString() = currentSelectedFilter)
            End If

            If Not lolosTreeNode Then Continue For

            ' Filter 3: Cek pencarian keyword (NIM / Nama Mahasiswa)
            If keyword <> "" Then
                Dim nim As String = row("NIM").ToString().ToLower()
                Dim nama As String = row("Nama").ToString().ToLower()
                If Not (nim.Contains(keyword) OrElse nama.Contains(keyword)) Then
                    Continue For
                End If
            End If

            ' Masukkan ke DataGridView
            Dim rowIndex As Integer = dgvRiwayat.Rows.Add(
                row("NIM"),
                row("Nama"),
                row("Prodi"),
                row("Kelas"),
                row("Status")
            )

            ' Beri warna status sesuai badge Figma: Hijau lembut untuk "Sudah Mengisi", Merah lembut untuk "Belum Mengisi"
            If row("Status").ToString() = "Sudah Mengisi" Then
                dgvRiwayat.Rows(rowIndex).Cells("colStatus").Style.ForeColor = ModTheme.ColorSuccess
                dgvRiwayat.Rows(rowIndex).Cells("colStatus").Style.BackColor = ModTheme.ColorSuccessSoft
                dgvRiwayat.Rows(rowIndex).Cells("colStatus").Style.Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)
            Else
                dgvRiwayat.Rows(rowIndex).Cells("colStatus").Style.ForeColor = ModTheme.ColorDangerText
                dgvRiwayat.Rows(rowIndex).Cells("colStatus").Style.BackColor = ModTheme.ColorDangerSoft
                dgvRiwayat.Rows(rowIndex).Cells("colStatus").Style.Font = ModTheme.GetUiFont(8.5F, FontStyle.Bold)
            End If
        Next
    End Sub

End Class

