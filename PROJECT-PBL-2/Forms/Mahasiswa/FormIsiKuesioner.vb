Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Namespace Forms.Mahasiswa
    Public Class FormIsiKuesioner

        Public Property DosenName As String = "ANGGI MARDIYONO"
        Public Property MataKuliah As String = "TIK309 - Grafika Komputer (3C)"
        Public Property SemesterInfo As String = "2026/2027 Ganjil"
        Public Property IsReadOnlyMode As Boolean = False

        ' 5 Skala Penilaian Bersih
        Public Shared ReadOnly SkalaPenilaian As String() = {
            "Sangat Kurang",
            "Kurang",
            "Cukup",
            "Baik",
            "Sangat Baik"
        }

        ' Struktur data butir pertanyaan
        Public Class ButirPertanyaan
            Public Property Id As Integer
            Public Property Kategori As String
            Public Property Teks As String
            Public Property SelectedScore As Integer = 0
            Public Property RadioButtons As New List(Of RadioButton)
        End Class

        Private ReadOnly listPertanyaan As New List(Of ButirPertanyaan)
        Private ReadOnly colorBrandGreen As Color = Color.FromArgb(13, 92, 58)
        Private ReadOnly toolTipHelper As New ToolTip()

        Public Sub New()
            InitializeComponent()
        End Sub

        Public Sub New(dosen As String, matkul As String, semester As String, isReadOnly As Boolean)
            InitializeComponent()
            Me.DosenName = dosen
            Me.MataKuliah = matkul
            Me.SemesterInfo = semester
            Me.IsReadOnlyMode = isReadOnly
        End Sub

        Private Sub FormIsiKuesioner_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Setup header info
            lblDosenInfo.Text = "Dosen Pengampu: " & DosenName
            lblMatkulInfo.Text = "Mata Kuliah: " & MataKuliah & " | Semester: " & SemesterInfo

            If IsReadOnlyMode Then
                Me.Text = "Review Riwayat Evaluasi Dosen Mengajar - " & DosenName
                lblTitle.Text = "Riwayat / Review Evaluasi Dosen (Read-Only)"
                btnSimpan.Visible = False
                btnBatal.Text = "Tutup"
                txtSaran.ReadOnly = True
                txtSaran.Text = "Penyampaian materi perkuliahan sangat jelas dan interaktif. Tugas-tugas yang diberikan sangat relevan dengan kebutuhan industri."
            End If

            InisialisasiDaftarPertanyaan()
            RenderSemuaPertanyaan()
            UpdateProgressCounter()
        End Sub

        Private Sub InisialisasiDaftarPertanyaan()
            listPertanyaan.Clear()

            ' 1. PROFESSIONAL (8 BUTIR)
            Dim profesional = {
                "Dosen mampu memberi contoh yang relevan dari konsep yang diajarkan sesuai dengan bidang Program Studi.",
                "Dosen mampu menjelaskan keterkaitan antara topik yang diajarkan dengan disiplin ilmu atau bidang studi lainnya.",
                "Dosen mampu menjelaskan relevansi materi kuliah dengan penerapan di kehidupan nyata dan dunia kerja.",
                "Dosen menguasai isu-isu mutakhir serta memperbarui materi dan referensi perkuliahan secara berkala.",
                "Dosen memanfaatkan hasil-hasil riset atau penelitian untuk meningkatkan mutu materi pembelajaran.",
                "Dosen melibatkan mahasiswa dalam kegiatan penelitian, kajian ilmiah, atau proyek rekayasa/desain.",
                "Dosen cakap memanfaatkan beragam platform dan teknologi komunikasi pendukung pembelajaran.",
                "Dosen menyajikan pokok bahasan secara terstruktur, terarah, dan sesuai dengan Rencana Pembelajaran Semester (RPS)."
            }
            For i As Integer = 0 To profesional.Length - 1
                listPertanyaan.Add(New ButirPertanyaan With {
                    .Id = i + 1,
                    .Kategori = "Professional",
                    .Teks = profesional(i)
                })
            Next

            ' 2. PEDAGOGIK (9 BUTIR)
            Dim pedagogik = {
                "Dosen menunjukkan kesiapan yang matang sebelum memulai sesi perkuliahan teori maupun praktikum.",
                "Dosen menyelenggarakan perkuliahan secara tertib, teratur, dan konsisten terhadap jadwal.",
                "Dosen mampu membangun suasana kelas yang dinamis, interaktif, dan komunikatif.",
                "Dosen menyampaikan materi dengan artikulasi yang jelas serta memberikan jawaban yang lugas atas pertanyaan mahasiswa.",
                "Dosen mengoptimalkan pemanfaatan media ajar dan teknologi modern dalam proses pengajaran.",
                "Dosen menerapkan metode evaluasi dan asesmen belajar yang variatif dan objektif.",
                "Dosen memberikan umpan balik (feedback) dan evaluasi yang membangun terhadap tugas maupun ujian mahasiswa.",
                "Dosen memberikan tugas dan materi ujian yang selaras dengan tujuan capaian pembelajaran mata kuliah.",
                "Dosen memberikan penilaian yang proporsional, transparan, dan sesuai dengan capaian hasil belajar mahasiswa."
            }
            For i As Integer = 0 To pedagogik.Length - 1
                listPertanyaan.Add(New ButirPertanyaan With {
                    .Id = profesional.Length + i + 1,
                    .Kategori = "Pedagogik",
                    .Teks = pedagogik(i)
                })
            Next

            ' 3. KEPRIBADIAN (6 BUTIR)
            Dim kepribadian = {
                "Dosen menunjukkan kebijaksanaan dan kearifan dalam setiap pengambilan keputusan di kelas.",
                "Dosen memiliki integritas tinggi serta konsistensi antara perkataan dan perbuatan.",
                "Dosen mampu mengendalikan diri dan tetap bersikap tenang dalam berbagai situasi maupun tekanan.",
                "Dosen bersikap adil, objektif, dan tidak diskriminatif dalam memperlakukan setiap mahasiswa.",
                "Dosen menjadi teladan yang baik (role model) dalam bersikap, bertutur kata, dan beretika.",
                "Dosen memancarkan integritas moral dan kewibawaan yang pantas sebagai seorang pendidik."
            }
            For i As Integer = 0 To kepribadian.Length - 1
                listPertanyaan.Add(New ButirPertanyaan With {
                    .Id = profesional.Length + pedagogik.Length + i + 1,
                    .Kategori = "Kepribadian",
                    .Teks = kepribadian(i)
                })
            Next

            ' 4. SOSIAL (4 BUTIR)
            Dim sosial = {
                "Dosen mampu menyampaikan pandangan, ide, dan arahan secara santun, lugas, dan persuasif.",
                "Dosen terbuka dalam menerima kritik, saran, maupun masukan konstruktif dari mahasiswa.",
                "Dosen berusaha mengenal kepribadian, potensi, dan dinamika mahasiswa yang diajarnya.",
                "Dosen menjunjung tinggi sikap toleransi, empati, dan inklusivitas terhadap latar belakang keberagaman mahasiswa."
            }
            For i As Integer = 0 To sosial.Length - 1
                listPertanyaan.Add(New ButirPertanyaan With {
                    .Id = profesional.Length + pedagogik.Length + kepribadian.Length + i + 1,
                    .Kategori = "Sosial",
                    .Teks = sosial(i)
                })
            Next
        End Sub

        Private Sub RenderSemuaPertanyaan()
            flowProfesional.SuspendLayout()
            flowPedagogik.SuspendLayout()
            flowKepribadian.SuspendLayout()
            flowSosial.SuspendLayout()

            flowProfesional.Controls.Clear()
            flowPedagogik.Controls.Clear()
            flowKepribadian.Controls.Clear()
            flowSosial.Controls.Clear()

            ' Tambahkan Header Matrix Kolom untuk Setiap Tab
            flowProfesional.Controls.Add(BuatMatrixHeader())
            flowPedagogik.Controls.Add(BuatMatrixHeader())
            flowKepribadian.Controls.Add(BuatMatrixHeader())
            flowSosial.Controls.Add(BuatMatrixHeader())

            For Each item In listPertanyaan
                Dim itemPanel As Panel = BuatItemPertanyaanCard(item)

                Select Case item.Kategori
                    Case "Professional", "Profesional"
                        flowProfesional.Controls.Add(itemPanel)
                    Case "Pedagogik"
                        flowPedagogik.Controls.Add(itemPanel)
                    Case "Kepribadian"
                        flowKepribadian.Controls.Add(itemPanel)
                    Case "Sosial"
                        flowSosial.Controls.Add(itemPanel)
                End Select
            Next

            flowProfesional.ResumeLayout()
            flowPedagogik.ResumeLayout()
            flowKepribadian.ResumeLayout()
            flowSosial.ResumeLayout()
        End Sub

        ''' <summary>
        ''' Header Bar Matrix Kolom (Menata kolom skala secara presisi)
        ''' </summary>
        Private Function BuatMatrixHeader() As Panel
            Dim pnlMatrixHeader As New Panel With {
                .Width = 970,
                .Height = 36,
                .BackColor = Color.FromArgb(241, 245, 249),
                .Margin = New Padding(0, 0, 0, 8),
                .Padding = New Padding(12, 0, 12, 0)
            }

            Dim lblTitleCol As New Label With {
                .Text = "BUTIR PERTANYAAN",
                .Font = New Font("Segoe UI", 8.25!, FontStyle.Bold),
                .ForeColor = Color.FromArgb(71, 85, 105),
                .Location = New Point(12, 9),
                .Size = New Size(450, 20),
                .TextAlign = ContentAlignment.MiddleLeft
            }
            pnlMatrixHeader.Controls.Add(lblTitleCol)

            Dim colPositions = {480, 580, 670, 760, 850}
            Dim colWidths = {95, 85, 85, 85, 100}

            For i As Integer = 0 To SkalaPenilaian.Length - 1
                Dim lblSkala As New Label With {
                    .Text = SkalaPenilaian(i),
                    .Font = New Font("Segoe UI", 8.25!, FontStyle.Bold),
                    .ForeColor = Color.FromArgb(51, 65, 85),
                    .Location = New Point(colPositions(i), 8),
                    .Size = New Size(colWidths(i), 20),
                    .TextAlign = ContentAlignment.MiddleCenter
                }
                pnlMatrixHeader.Controls.Add(lblSkala)
            Next

            Return pnlMatrixHeader
        End Function

        Private Function BuatItemPertanyaanCard(item As ButirPertanyaan) As Panel
            Dim pnlItem As New Panel With {
                .Width = 970,
                .Height = 62,
                .BackColor = Color.White,
                .Margin = New Padding(0, 0, 0, 6),
                .Padding = New Padding(12, 8, 12, 8)
            }

            ' Label Nomor & Teks Pertanyaan
            Dim lblTeks As New Label With {
                .Text = item.Id.ToString() & ". " & item.Teks,
                .Font = New Font("Segoe UI", 9.0!, FontStyle.Regular),
                .ForeColor = Color.FromArgb(30, 41, 59),
                .Location = New Point(12, 8),
                .Size = New Size(455, 46),
                .TextAlign = ContentAlignment.MiddleLeft
            }
            pnlItem.Controls.Add(lblTeks)

            Dim colPositions = {480, 580, 670, 760, 850}
            Dim colWidths = {95, 85, 85, 85, 100}

            For scoreIndex As Integer = 1 To 5
                Dim scaleName As String = SkalaPenilaian(scoreIndex - 1)
                Dim rb As New RadioButton With {
                    .Text = scaleName,
                    .Tag = scoreIndex,
                    .Font = New Font("Segoe UI", 8.0!, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(100, 116, 139),
                    .Location = New Point(colPositions(scoreIndex - 1), 19),
                    .Size = New Size(colWidths(scoreIndex - 1), 24),
                    .Cursor = If(IsReadOnlyMode, Cursors.Default, Cursors.Hand),
                    .AutoCheck = Not IsReadOnlyMode
                }

                toolTipHelper.SetToolTip(rb, scaleName)

                ' Mode Review: Tampilkan data contoh yang tersimpan
                If IsReadOnlyMode Then
                    Dim sampleVal As Integer = If(item.Id Mod 2 = 0, 5, 4)
                    If scoreIndex = sampleVal Then
                        rb.Checked = True
                        rb.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
                        rb.ForeColor = colorBrandGreen
                        item.SelectedScore = sampleVal
                    Else
                        rb.Enabled = False
                    End If
                Else
                    AddHandler rb.CheckedChanged, Sub(s, ev)
                                                      Dim currentRb = DirectCast(s, RadioButton)
                                                      If currentRb.Checked Then
                                                          item.SelectedScore = CInt(currentRb.Tag)
                                                          currentRb.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
                                                          currentRb.ForeColor = colorBrandGreen
                                                          pnlItem.BackColor = Color.FromArgb(248, 250, 252)
                                                          UpdateProgressCounter()
                                                      Else
                                                          currentRb.Font = New Font("Segoe UI", 8.0!, FontStyle.Regular)
                                                          currentRb.ForeColor = Color.FromArgb(100, 116, 139)
                                                      End If
                                                  End Sub
                End If

                item.RadioButtons.Add(rb)
                pnlItem.Controls.Add(rb)
            Next

            Return pnlItem
        End Function

        Private Sub UpdateProgressCounter()
            Dim terisiCount As Integer = listPertanyaan.Where(Function(p) p.SelectedScore > 0).Count()
            lblProgressCounter.Text = "Total Terisi: " & terisiCount.ToString() & " dari " & listPertanyaan.Count.ToString() & " Pertanyaan"

            If terisiCount = listPertanyaan.Count Then
                lblProgressCounter.ForeColor = colorBrandGreen
                btnSimpan.Enabled = True
            Else
                lblProgressCounter.ForeColor = Color.FromArgb(220, 38, 38)
            End If
        End Sub

        Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
            If Not IsReadOnlyMode AndAlso listPertanyaan.Any(Function(p) p.SelectedScore > 0) Then
                Dim dialog = MessageBox.Show("Apakah Anda yakin ingin membatalkan pengisian kuesioner? Perubahan yang belum disimpan akan hilang.",
                                             "Konfirmasi Batal", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If dialog <> DialogResult.Yes Then Return
            End If
            Me.Close()
        End Sub

        Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            ' Validasi kelengkapan 27 butir
            Dim belumTerisi = listPertanyaan.FirstOrDefault(Function(p) p.SelectedScore = 0)
            If belumTerisi IsNot Nothing Then
                MessageBox.Show("Pertanyaan nomor " & belumTerisi.Id.ToString() & " pada kategori '" & belumTerisi.Kategori & "' belum diisi!" & vbCrLf &
                                "Seluruh 27 butir pertanyaan wajib diisi sebelum menyimpan evaluasi.",
                                "Kelengkapan Kuesioner", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                ' Arahkan langsung ke tab yang belum lengkap
                Select Case belumTerisi.Kategori
                    Case "Professional", "Profesional" : tabKompetensi.SelectedTab = tabProfesional
                    Case "Pedagogik" : tabKompetensi.SelectedTab = tabPedagogik
                    Case "Kepribadian" : tabKompetensi.SelectedTab = tabKepribadian
                    Case "Sosial" : tabKompetensi.SelectedTab = tabSosial
                End Select
                Return
            End If

            ' Konfirmasi submit
            Dim confirm = MessageBox.Show("Apakah Anda yakin ingin mengirim evaluasi untuk Dosen " & DosenName & "?" & vbCrLf &
                                          "Data evaluasi yang telah dikirim tidak dapat diubah kembali.",
                                          "Konfirmasi Kirim Evaluasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                MessageBox.Show("Evaluasi kuesioner EDOM berhasil disimpan. Terima kasih atas partisipasi Anda!",
                                "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        End Sub

        Private Sub flowProfesional_Paint(sender As Object, e As PaintEventArgs) Handles flowProfesional.Paint

        End Sub
    End Class
End Namespace

