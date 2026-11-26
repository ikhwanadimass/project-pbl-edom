Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports Newtonsoft.Json.Linq
Imports PROJECT_PBL_2.Modules

Namespace Forms.Mahasiswa
    Public Class FormIsiKuesioner

        Public Property PenugasanId As Integer
        Public Property DosenName As String = ""
        Public Property MataKuliah As String = ""
        Public Property SemesterInfo As String = ""
        Public Property IsReadOnlyMode As Boolean = False

        Private Class SkalaItem
            Public Property Nilai As Integer
            Public Property Label As String
        End Class

        ' Struktur data butir pertanyaan
        Public Class ButirPertanyaan
            Public Property Id As Integer
            Public Property Kategori As String
            Public Property Teks As String
            Public Property SelectedScore As Integer = 0
            Public Property RadioButtons As New List(Of RadioButton)
        End Class

        Private ReadOnly _skalaList As New List(Of SkalaItem)
        Private ReadOnly listPertanyaan As New List(Of ButirPertanyaan)
        Private ReadOnly toolTipHelper As New ToolTip()

        Public Sub New()
            InitializeComponent()
        End Sub

        Public Sub New(penugasanId As Integer, dosen As String, matkul As String, semester As String, isReadOnly As Boolean)
            InitializeComponent()
            Me.PenugasanId = penugasanId
            Me.DosenName = dosen
            Me.MataKuliah = matkul
            Me.SemesterInfo = semester
            Me.IsReadOnlyMode = isReadOnly
        End Sub

        Private Async Sub FormIsiKuesioner_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            TerapkanTemaFigma()

            ' Setup header info
            lblDosenInfo.Text = "Dosen Pengampu: " & DosenName
            lblMatkulInfo.Text = "Mata Kuliah: " & MataKuliah & " | Semester: " & SemesterInfo

            If IsReadOnlyMode Then
                Me.Text = "Review Riwayat Evaluasi Dosen Mengajar - " & DosenName
                lblTitle.Text = "Riwayat / Review Evaluasi Dosen (Read-Only)"
                btnSimpan.Visible = False
                btnBatal.Text = "Tutup"
                txtSaran.ReadOnly = True
            End If

            Try
                If IsReadOnlyMode Then
                    Await LoadReviewDataAsync()
                Else
                    Await LoadKuesionerDataAsync()
                End If
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal memuat kuesioner dari server: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            Catch ex As Exception
                MessageBox.Show("Gagal memuat kuesioner dari server: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End Try
        End Sub

        Private Sub TerapkanTemaFigma()
            Me.BackColor = ModTheme.ColorContentBg

            pnlHeader.BackColor = ModTheme.ColorHeader
            pnlBottomBar.BackColor = ModTheme.ColorHeader
            pnlSaranCard.BackColor = ModTheme.ColorCardBg

            ModTheme.AttachBottomBorder(pnlHeader, ModTheme.ColorBorder, 1)
            ModTheme.AttachTopBorder(pnlBottomBar, ModTheme.ColorBorder, 1)
            ModTheme.AttachCardBorder(pnlSaranCard, ModTheme.ColorBorder)

            lblTitle.ForeColor = ModTheme.ColorTextPrimary
            lblDosenInfo.ForeColor = ModTheme.ColorPrimary
            lblMatkulInfo.ForeColor = ModTheme.ColorTextSecondary
            lblSaranTitle.ForeColor = ModTheme.ColorTextBody
            txtSaran.ForeColor = ModTheme.ColorTextPrimary
            txtSaran.BorderStyle = BorderStyle.FixedSingle

            ModTheme.StyleButtonPrimary(btnSimpan)
            ModTheme.StyleButtonSecondary(btnBatal)

            ModTheme.ApplyFormThemeFonts(Me)
        End Sub

        Private Sub ParseSkalaFromApi(skalaToken As JToken)
            _skalaList.Clear()
            If skalaToken Is Nothing OrElse skalaToken.Type <> JTokenType.Array Then
                Throw New InvalidOperationException("Data skala penilaian tidak ditemukan pada respons API.")
            End If

            Dim parsed = New List(Of SkalaItem)
            For Each s In skalaToken
                parsed.Add(New SkalaItem With {
                    .Nilai = CInt(s("nilai")),
                    .Label = If(s("label"), "").ToString()
                })
            Next

            If parsed.Count = 0 Then
                Throw New InvalidOperationException("Daftar skala penilaian dari API kosong.")
            End If

            _skalaList.AddRange(parsed.OrderBy(Function(x) x.Nilai))
        End Sub

        Private Async Function LoadKuesionerDataAsync() As Task
            Dim endpoint As String = $"/penugasan/{PenugasanId}/kuesioner"
            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim obj = JObject.Parse(json)

            ParseSkalaFromApi(obj("skala"))

            listPertanyaan.Clear()
            Dim kuesionerObj = obj("kuesioner")
            Dim kompetensiArr = kuesionerObj("kompetensi")

            For Each komp In kompetensiArr
                Dim kode As String = If(komp("kode"), "").ToString()
                Dim namaKompetensi As String = If(komp("nama"), kode).ToString()
                Dim pertanyaanArr = komp("pertanyaan")

                For Each p In pertanyaanArr
                    Dim pid As Integer = CInt(p("id"))
                    Dim teks As String = If(p("teks"), "").ToString()

                    listPertanyaan.Add(New ButirPertanyaan With {
                        .Id = pid,
                        .Kategori = namaKompetensi,
                        .Teks = teks
                    })
                Next
            Next

            RenderSemuaPertanyaan()
            UpdateProgressCounter()
        End Function

        Private Async Function LoadReviewDataAsync() As Task
            Dim nim As String = ModSession.CurrentNIM
            If String.IsNullOrWhiteSpace(nim) Then
                MessageBox.Show("Sesi mahasiswa tidak valid. Silakan login ulang.", "Sesi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            Dim endpoint As String = $"/penugasan/{PenugasanId}/evaluasi/{Uri.EscapeDataString(nim)}"
            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim obj = JObject.Parse(json)

            ParseSkalaFromApi(obj("skala"))
            txtSaran.Text = If(obj("saran"), "").ToString()

            listPertanyaan.Clear()
            Dim jawabanArr = obj("jawaban")
            For Each j In jawabanArr
                Dim nomor As Integer = CInt(j("nomor"))
                Dim kompetensiKode As String = If(j("kompetensi"), "").ToString()
                Dim teks As String = If(j("teks"), "").ToString()
                Dim nilai As Integer = CInt(If(j("nilai"), 0))

                ' Map kompetensi code to readable name
                Dim katName As String = "Professional"
                Select Case kompetensiKode.ToLowerInvariant()
                    Case "pedagogik" : katName = "Kompetensi Pedagogik"
                    Case "profesional" : katName = "Kompetensi Profesional"
                    Case "kepribadian" : katName = "Kompetensi Kepribadian"
                    Case "sosial" : katName = "Kompetensi Sosial"
                End Select

                listPertanyaan.Add(New ButirPertanyaan With {
                    .Id = nomor,
                    .Kategori = katName,
                    .Teks = teks,
                    .SelectedScore = nilai
                })
            Next

            RenderSemuaPertanyaan()
            UpdateProgressCounter()
        End Function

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

            Dim displayNo As Integer = 1
            For Each item In listPertanyaan
                Dim itemPanel As Panel = BuatItemPertanyaanCard(item, displayNo)

                Dim katLower As String = item.Kategori.ToLowerInvariant()
                If katLower.Contains("profesional") Then
                    flowProfesional.Controls.Add(itemPanel)
                ElseIf katLower.Contains("pedagogik") Then
                    flowPedagogik.Controls.Add(itemPanel)
                ElseIf katLower.Contains("kepribadian") Then
                    flowKepribadian.Controls.Add(itemPanel)
                ElseIf katLower.Contains("sosial") Then
                    flowSosial.Controls.Add(itemPanel)
                Else
                    flowProfesional.Controls.Add(itemPanel)
                End If
                displayNo += 1
            Next

            flowProfesional.ResumeLayout()
            flowPedagogik.ResumeLayout()
            flowKepribadian.ResumeLayout()
            flowSosial.ResumeLayout()
        End Sub

        Private Function BuatMatrixHeader() As Panel
            Dim pnlMatrixHeader As New Panel With {
                .Width = 970,
                .Height = 36,
                .BackColor = ModTheme.ColorSurfaceSubtle,
                .Margin = New Padding(0, 0, 0, 8),
                .Padding = New Padding(12, 0, 12, 0)
            }
            ModTheme.AttachBottomBorder(pnlMatrixHeader, ModTheme.ColorBorder, 1)

            Dim lblTitleCol As New Label With {
                .Text = "BUTIR PERTANYAAN",
                .Font = ModTheme.GetUiFont(8.25!, FontStyle.Bold),
                .ForeColor = ModTheme.ColorTextSecondary,
                .Location = New Point(12, 9),
                .Size = New Size(450, 20),
                .TextAlign = ContentAlignment.MiddleLeft
            }
            pnlMatrixHeader.Controls.Add(lblTitleCol)

            Dim startX As Integer = 560
            Dim colStep As Integer = 120
            Dim colWidth As Integer = 110

            For i As Integer = 0 To _skalaList.Count - 1
                Dim lblSkala As New Label With {
                    .Text = _skalaList(i).Label.ToUpperInvariant(),
                    .Font = ModTheme.GetUiFont(8.25!, FontStyle.Bold),
                    .ForeColor = ModTheme.ColorTextSecondary,
                    .Location = New Point(startX + (i * colStep), 8),
                    .Size = New Size(colWidth, 20),
                    .TextAlign = ContentAlignment.MiddleCenter
                }
                pnlMatrixHeader.Controls.Add(lblSkala)
            Next

            Return pnlMatrixHeader
        End Function

        Private Function BuatItemPertanyaanCard(item As ButirPertanyaan, displayNo As Integer) As Panel
            Dim pnlItem As New Panel With {
                .Width = 970,
                .Height = 62,
                .BackColor = ModTheme.ColorCardBg,
                .Margin = New Padding(0, 0, 0, 6),
                .Padding = New Padding(12, 8, 12, 8)
            }
            ModTheme.AttachBottomBorder(pnlItem, ModTheme.ColorRowBorder, 1)

            Dim lblTeks As New Label With {
                .Text = displayNo.ToString() & ". " & item.Teks,
                .Font = ModTheme.GetUiFont(9.0!, FontStyle.Regular),
                .ForeColor = ModTheme.ColorTextPrimary,
                .Location = New Point(12, 8),
                .Size = New Size(455, 46),
                .TextAlign = ContentAlignment.MiddleLeft
            }
            pnlItem.Controls.Add(lblTeks)

            Dim startX As Integer = 560
            Dim colStep As Integer = 120
            Dim colWidth As Integer = 110

            For i As Integer = 0 To _skalaList.Count - 1
                Dim skalaItem As SkalaItem = _skalaList(i)
                Dim rb As New RadioButton With {
                    .Text = skalaItem.Label,
                    .Tag = skalaItem.Nilai,
                    .Font = ModTheme.GetUiFont(8.5!, FontStyle.Regular),
                    .ForeColor = ModTheme.ColorTextSecondary,
                    .Location = New Point(startX + (i * colStep), 19),
                    .Size = New Size(colWidth, 24),
                    .Cursor = If(IsReadOnlyMode, Cursors.Default, Cursors.Hand),
                    .AutoCheck = Not IsReadOnlyMode
                }

                toolTipHelper.SetToolTip(rb, skalaItem.Label)

                If IsReadOnlyMode Then
                    If item.SelectedScore = skalaItem.Nilai Then
                        rb.Checked = True
                        rb.Font = ModTheme.GetUiFont(8.5!, FontStyle.Bold)
                        rb.ForeColor = ModTheme.ColorPrimary
                    Else
                        rb.Enabled = False
                    End If
                Else
                    If item.SelectedScore = skalaItem.Nilai Then
                        rb.Checked = True
                        rb.Font = ModTheme.GetUiFont(8.5!, FontStyle.Bold)
                        rb.ForeColor = ModTheme.ColorPrimary
                        pnlItem.BackColor = ModTheme.ColorPrimarySoft
                    End If

                    AddHandler rb.CheckedChanged, Sub(s, ev)
                                                      Dim currentRb = DirectCast(s, RadioButton)
                                                      If currentRb.Checked Then
                                                          item.SelectedScore = CInt(currentRb.Tag)
                                                          currentRb.Font = ModTheme.GetUiFont(8.5!, FontStyle.Bold)
                                                          currentRb.ForeColor = ModTheme.ColorPrimary
                                                          pnlItem.BackColor = ModTheme.ColorPrimarySoft
                                                          UpdateProgressCounter()
                                                      Else
                                                          currentRb.Font = ModTheme.GetUiFont(8.5!, FontStyle.Regular)
                                                          currentRb.ForeColor = ModTheme.ColorTextSecondary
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
                lblProgressCounter.ForeColor = ModTheme.ColorSuccess
                btnSimpan.Enabled = True
            Else
                lblProgressCounter.ForeColor = ModTheme.ColorDangerText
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

        Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            Dim belumTerisi = listPertanyaan.FirstOrDefault(Function(p) p.SelectedScore = 0)
            If belumTerisi IsNot Nothing Then
                MessageBox.Show("Pertanyaan pada kategori '" & belumTerisi.Kategori & "' belum diisi lengkap!" & vbCrLf &
                                "Seluruh butir pertanyaan wajib diisi sebelum menyimpan evaluasi.",
                                "Kelengkapan Kuesioner", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Dim katLower As String = belumTerisi.Kategori.ToLowerInvariant()
                If katLower.Contains("profesional") Then tabKompetensi.SelectedTab = tabProfesional
                If katLower.Contains("pedagogik") Then tabKompetensi.SelectedTab = tabPedagogik
                If katLower.Contains("kepribadian") Then tabKompetensi.SelectedTab = tabKepribadian
                If katLower.Contains("sosial") Then tabKompetensi.SelectedTab = tabSosial
                Return
            End If

            Dim confirm = MessageBox.Show("Apakah Anda yakin ingin mengirim evaluasi untuk Dosen " & DosenName & "?" & vbCrLf &
                                          "Data evaluasi yang telah dikirim tidak dapat diubah kembali.",
                                          "Konfirmasi Kirim Evaluasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirm <> DialogResult.Yes Then Return

            btnSimpan.Enabled = False
            Try
                Dim jawabanList As New JArray()
                For Each item In listPertanyaan
                    jawabanList.Add(New JObject(
                        New JProperty("pertanyaan_id", item.Id),
                        New JProperty("nilai", item.SelectedScore)
                    ))
                Next

                Dim nim As String = ModSession.CurrentNIM
                If String.IsNullOrWhiteSpace(nim) Then
                    MessageBox.Show("Sesi mahasiswa tidak valid. Silakan login ulang.", "Sesi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    btnSimpan.Enabled = True
                    Return
                End If

                Dim payload As New JObject(
                    New JProperty("nim", nim),
                    New JProperty("saran", txtSaran.Text.Trim()),
                    New JProperty("jawaban", jawabanList)
                )

                Dim endpoint As String = $"/penugasan/{PenugasanId}/evaluasi"
                Await ApiService.PostAsync(endpoint, payload)

                MessageBox.Show("Evaluasi kuesioner EDOM berhasil disimpan. Terima kasih atas partisipasi Anda!",
                                "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()

            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal mengirim evaluasi: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
                btnSimpan.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Gagal mengirim evaluasi: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                btnSimpan.Enabled = True
            End Try
        End Sub

        Private Function NormalizeSemester(display As String) As String
            If String.IsNullOrWhiteSpace(display) Then Return display
            Dim m As Match = Regex.Match(display.Trim(), "^(\d{4})\s*/\s*(\d{4})\s+([Gg]anjil|[Gg]enap)$")
            If m.Success Then
                Dim tahun1 As String = m.Groups(1).Value
                Dim tahun2 As String = m.Groups(2).Value
                Dim periode As String = StrConv(m.Groups(3).Value, VbStrConv.ProperCase)
                Return tahun1 & "/" & tahun2 & "-" & periode
            End If
            Return display
        End Function

        Private Sub flowProfesional_Paint(sender As Object, e As PaintEventArgs) Handles flowProfesional.Paint

        End Sub
    End Class
End Namespace
