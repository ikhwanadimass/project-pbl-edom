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

        Public Class ButirPertanyaan
            Public Property Id As Integer
            Public Property Kategori As String
            Public Property KompIndex As Integer
            Public Property Teks As String
            Public Property SelectedScore As Integer = 0
        End Class

        Private Structure MatrixGeometry
            Public RowWidth As Integer
            Public TextX As Integer
            Public TextWidth As Integer
            Public ScaleStartX As Integer
            Public ScaleColWidth As Integer
        End Structure

        ''' <summary>
        ''' Custom GDI+ Likert matrix row: aligned 1:1 with column headers, crisp rounded scale buttons, zero repetitive text clutter.
        ''' </summary>
        Private Class QuestionMatrixRow
            Inherits Panel

            Public ReadOnly Property Item As ButirPertanyaan
            Public ReadOnly Property DisplayNo As Integer
            Private ReadOnly _skala As List(Of SkalaItem)
            Private ReadOnly _isReadOnly As Boolean
            Private ReadOnly _onSelected As Action
            Private ReadOnly _toolTip As ToolTip

            Private _geom As MatrixGeometry
            Private _hoveredIndex As Integer = -1
            Private _lastTipIndex As Integer = -2

            Public Sub New(item As ButirPertanyaan, displayNo As Integer, skala As List(Of SkalaItem), isReadOnly As Boolean, geom As MatrixGeometry, toolTip As ToolTip, onSelected As Action)
                Me.Item = item
                Me.DisplayNo = displayNo
                _skala = skala
                _isReadOnly = isReadOnly
                _geom = geom
                _toolTip = toolTip
                _onSelected = onSelected

                Me.DoubleBuffered = True
                Me.ResizeRedraw = True
                Me.BackColor = ModTheme.ColorCardBg
                Me.Margin = New Padding(0)
                ApplyGeometry(geom)
            End Sub

            Public Sub ApplyGeometry(geom As MatrixGeometry)
                _geom = geom
                Me.Width = geom.RowWidth
                Dim textHeight As Integer = 36
                Using f As Font = ModTheme.GetUiFont(9.25F, FontStyle.Regular)
                    Dim measured = TextRenderer.MeasureText(
                        Item.Teks,
                        f,
                        New Size(Math.Max(160, geom.TextWidth), Integer.MaxValue),
                        TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl)
                    textHeight = measured.Height
                End Using
                Me.Height = Math.Max(64, textHeight + 28)
                Me.Invalidate()
            End Sub

            Private Function GetChoiceRect(index As Integer) As Rectangle
                Dim colX As Integer = _geom.ScaleStartX + (index * _geom.ScaleColWidth)
                Dim btnW As Integer = Math.Min(48, _geom.ScaleColWidth - 16)
                Dim btnH As Integer = 34
                Dim x As Integer = colX + (_geom.ScaleColWidth - btnW) \ 2
                Dim y As Integer = (Me.Height - btnH) \ 2
                Return New Rectangle(x, y, btnW, btnH)
            End Function

            Private Function HitTestChoice(pt As Point) As Integer
                For i As Integer = 0 To _skala.Count - 1
                    If GetChoiceRect(i).Contains(pt) Then Return i
                Next
                Return -1
            End Function

            Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
                MyBase.OnMouseMove(e)
                Dim hit As Integer = HitTestChoice(e.Location)

                If hit <> _lastTipIndex Then
                    _lastTipIndex = hit
                    If hit >= 0 AndAlso hit < _skala.Count Then
                        _toolTip.SetToolTip(Me, $"{_skala(hit).Nilai} — {_skala(hit).Label}")
                    Else
                        _toolTip.SetToolTip(Me, String.Empty)
                    End If
                End If

                If _isReadOnly Then
                    Me.Cursor = Cursors.Default
                    Return
                End If

                Me.Cursor = If(hit >= 0, Cursors.Hand, Cursors.Default)
                If hit <> _hoveredIndex Then
                    _hoveredIndex = hit
                    Me.Invalidate()
                End If
            End Sub

            Protected Overrides Sub OnMouseLeave(e As EventArgs)
                MyBase.OnMouseLeave(e)
                _lastTipIndex = -2
                If _hoveredIndex <> -1 Then
                    _hoveredIndex = -1
                    Me.Invalidate()
                End If
            End Sub

            Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
                MyBase.OnMouseClick(e)
                If _isReadOnly OrElse e.Button <> MouseButtons.Left Then Return
                Dim hit As Integer = HitTestChoice(e.Location)
                If hit >= 0 AndAlso hit < _skala.Count Then
                    Dim newVal As Integer = _skala(hit).Nilai
                    If Item.SelectedScore <> newVal Then
                        Item.SelectedScore = newVal
                        Me.Invalidate()
                        _onSelected?.Invoke()
                    End If
                End If
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.PixelOffsetMode = PixelOffsetMode.HighQuality

                Dim isAnswered As Boolean = (Item.SelectedScore > 0)
                Dim rowBg As Color = If(isAnswered, ColorTranslator.FromHtml("#F0F8FB"), ModTheme.ColorCardBg)
                Using bgBrush As New SolidBrush(rowBg)
                    g.FillRectangle(bgBrush, Me.ClientRectangle)
                End Using

                ' Bottom hairline divider inset cleanly
                Using divPen As New Pen(ModTheme.ColorRowBorder, 1.0F)
                    g.DrawLine(divPen, 20, Me.Height - 1, Me.Width - 20, Me.Height - 1)
                End Using

                ' Question number badge (rounded 6px, Brand Teal when answered)
                Dim badgeRect As New Rectangle(20, (Me.Height - 26) \ 2, 32, 26)
                Using badgePath = ModTheme.CreateRoundedPath(badgeRect, 6)
                    Using badgeBrush As New SolidBrush(If(isAnswered, ModTheme.ColorPrimary, ModTheme.ColorSurfaceSubtle))
                        g.FillPath(badgeBrush, badgePath)
                    End Using
                End Using
                Using noFont As Font = ModTheme.GetMonoFont(8.5F, FontStyle.Bold)
                    TextRenderer.DrawText(
                        g,
                        DisplayNo.ToString("00"),
                        noFont,
                        badgeRect,
                        If(isAnswered, Color.White, ModTheme.ColorTextSecondary),
                        TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                End Using

                ' Question text
                Dim textRect As New Rectangle(_geom.TextX, 10, _geom.TextWidth, Me.Height - 20)
                Using textFont As Font = ModTheme.GetUiFont(9.25F, FontStyle.Regular)
                    TextRenderer.DrawText(
                        g,
                        Item.Teks,
                        textFont,
                        textRect,
                        ModTheme.ColorTextPrimary,
                        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl Or TextFormatFlags.NoPrefix)
                End Using

                ' 1..5 Likert radio circle points aligned dead-center with header columns
                For i As Integer = 0 To _skala.Count - 1
                    Dim sk = _skala(i)
                    Dim hitRc = GetChoiceRect(i)
                    Dim isSelected As Boolean = (Item.SelectedScore = sk.Nilai)
                    Dim isHovered As Boolean = (Not _isReadOnly AndAlso i = _hoveredIndex)

                    Dim circleSize As Single = 22.0F
                    Dim cx As Single = hitRc.X + (hitRc.Width - circleSize) / 2.0F
                    Dim cy As Single = hitRc.Y + (hitRc.Height - circleSize) / 2.0F
                    Dim circleRect As New RectangleF(cx, cy, circleSize, circleSize)

                    If isSelected Then
                        Using fillBrush As New SolidBrush(Color.White)
                            g.FillEllipse(fillBrush, circleRect)
                        End Using
                        Using ringPen As New Pen(ModTheme.ColorPrimary, 2.0F)
                            g.DrawEllipse(ringPen, circleRect)
                        End Using
                        Dim dotSize As Single = 10.0F
                        Dim dotRect As New RectangleF(
                            cx + (circleSize - dotSize) / 2.0F,
                            cy + (circleSize - dotSize) / 2.0F,
                            dotSize,
                            dotSize)
                        Using dotBrush As New SolidBrush(ModTheme.ColorPrimary)
                            g.FillEllipse(dotBrush, dotRect)
                        End Using
                    ElseIf isHovered Then
                        Using fillBrush As New SolidBrush(ModTheme.ColorPrimarySoft)
                            g.FillEllipse(fillBrush, circleRect)
                        End Using
                        Using ringPen As New Pen(ModTheme.ColorPrimary, 1.75F)
                            g.DrawEllipse(ringPen, circleRect)
                        End Using
                    ElseIf _isReadOnly Then
                        Using fillBrush As New SolidBrush(ModTheme.ColorInputIdleBg)
                            g.FillEllipse(fillBrush, circleRect)
                        End Using
                        Using ringPen As New Pen(ModTheme.ColorRowBorder, 1.5F)
                            g.DrawEllipse(ringPen, circleRect)
                        End Using
                    Else
                        Using fillBrush As New SolidBrush(Color.White)
                            g.FillEllipse(fillBrush, circleRect)
                        End Using
                        Using ringPen As New Pen(ColorTranslator.FromHtml("#CBD5E1"), 1.75F)
                            g.DrawEllipse(ringPen, circleRect)
                        End Using
                    End If
                Next
            End Sub
        End Class

        Private ReadOnly _skalaList As New List(Of SkalaItem)
        Private ReadOnly listPertanyaan As New List(Of ButirPertanyaan)
        Private ReadOnly toolTipHelper As New ToolTip()

        Private ReadOnly _kompNames As String() = {"Pedagogik", "Profesional", "Kepribadian", "Sosial"}
        Private _tabButtons As Button()
        Private _flowPanels As FlowLayoutPanel()
        Private _activeTabIndex As Integer = 0
        Private _hoveredTabIndex As Integer = -1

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
            _flowPanels = New FlowLayoutPanel() {flowPedagogik, flowProfesional, flowKepribadian, flowSosial}
            InisialisasiTabKompetensi()
            TerapkanTemaModern()

            lblDosenInfo.Text = "Dosen: " & DosenName
            lblMatkulInfo.Text = $"Mata Kuliah: {MataKuliah}  •  Periode EDOM: {SemesterInfo}"

            If IsReadOnlyMode Then
                Me.Text = "Riwayat Evaluasi Dosen — " & DosenName
                lblTitle.Text = "Riwayat Evaluasi Dosen (Hanya Baca)"
                lblSubtitle.Text = "Menampilkan Jawaban Evaluasi skala 1–5 yang telah Anda kirimkan."
                btnSimpan.Visible = False
                btnBatal.Text = "Tutup"
                btnBatal.Location = New Point(pnlBottomBar.ClientSize.Width - btnBatal.Width - 24, 13)
            End If

            AddHandler pnlFlowHost.Resize, Sub(s, ev) SesuaikanLebarBarisMatrix()

            Try
                If IsReadOnlyMode Then
                    Await LoadReviewDataAsync()
                Else
                    Await LoadKuesionerDataAsync()
                End If
            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal memuat Kuesioner dari server: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            Catch ex As Exception
                MessageBox.Show("Gagal memuat Kuesioner dari server: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End Try
        End Sub

        Private Function GetActiveFlowWidth() As Integer
            If _flowPanels IsNot Nothing AndAlso _activeTabIndex >= 0 AndAlso _activeTabIndex < _flowPanels.Length AndAlso _flowPanels(_activeTabIndex) IsNot Nothing Then
                Return Math.Max(680, _flowPanels(_activeTabIndex).ClientSize.Width)
            End If
            Return Math.Max(680, pnlFlowHost.ClientSize.Width)
        End Function

        Private Function ComputeMatrixGeometry(containerWidth As Integer) As MatrixGeometry
            Dim count As Integer = Math.Max(1, _skalaList.Count)
            Dim rowW As Integer = Math.Max(680, containerWidth)
            ' Reserve enough width per scale column so labels like "Sangat Kurang" & "Sangat Baik" never truncate
            Dim colW As Integer = If(count >= 5, Math.Max(88, Math.Min(104, (rowW - 360) \ count)), 104)
            Dim scaleAreaW As Integer = count * colW
            Dim rightPad As Integer = 20
            Dim scaleStartX As Integer = Math.Max(300, rowW - scaleAreaW - rightPad)
            Dim textX As Integer = 64
            Dim textW As Integer = Math.Max(200, scaleStartX - textX - 20)

            Return New MatrixGeometry With {
                .RowWidth = rowW,
                .TextX = textX,
                .TextWidth = textW,
                .ScaleStartX = scaleStartX,
                .ScaleColWidth = colW
            }
        End Function

        Private Sub InisialisasiTabKompetensi()
            tblKompetensiTabs.Controls.Clear()
            _tabButtons = New Button(3) {}

            For i As Integer = 0 To 3
                Dim idx As Integer = i
                Dim btn As New Button With {
                    .Dock = DockStyle.Fill,
                    .Margin = New Padding(0, 0, If(i < 3, 10, 0), 0),
                    .FlatStyle = FlatStyle.Flat,
                    .Cursor = Cursors.Hand,
                    .Tag = idx,
                    .Text = $"{i + 1}. {_kompNames(i)}",
                    .UseVisualStyleBackColor = False
                }
                btn.FlatAppearance.BorderSize = 0
                ModTheme.EnableDoubleBuffering(btn)

                AddHandler btn.Click, Sub(s, e) PilihTabKompetensi(idx)
                AddHandler btn.MouseEnter, Sub(s, e)
                                               _hoveredTabIndex = idx
                                               btn.Invalidate()
                                           End Sub
                AddHandler btn.MouseLeave, Sub(s, e)
                                               If _hoveredTabIndex = idx Then _hoveredTabIndex = -1
                                               btn.Invalidate()
                                           End Sub
                AddHandler btn.Paint, AddressOf KompTabButton_Paint

                _tabButtons(i) = btn
                tblKompetensiTabs.Controls.Add(btn, i, 0)
            Next
        End Sub

        Private Sub KompTabButton_Paint(sender As Object, e As PaintEventArgs)
            Dim btn = DirectCast(sender, Button)
            Dim idx As Integer = CInt(btn.Tag)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Using clearBrush As New SolidBrush(ModTheme.ColorContentBg)
                g.FillRectangle(clearBrush, btn.ClientRectangle)
            End Using

            Dim isActive As Boolean = (idx = _activeTabIndex)
            Dim isHovered As Boolean = (idx = _hoveredTabIndex)

            Dim totalInTab As Integer = listPertanyaan.Where(Function(p) p.KompIndex = idx).Count()
            Dim filledInTab As Integer = listPertanyaan.Where(Function(p) p.KompIndex = idx AndAlso p.SelectedScore > 0).Count()
            Dim isComplete As Boolean = (totalInTab > 0 AndAlso filledInTab = totalInTab)

            Dim bg As Color = If(isActive, ModTheme.ColorPrimary, If(isHovered, ModTheme.ColorPrimarySoft, ModTheme.ColorCardBg))
            Dim borderCol As Color = If(isActive, ModTheme.ColorPrimary, If(isComplete, ModTheme.ColorSuccessBorder, ModTheme.ColorBorder))
            Dim fg As Color = If(isActive, Color.White, ModTheme.ColorTextPrimary)

            Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
            Using path = ModTheme.CreateRoundedPath(rect, ModTheme.RadiusControl)
                Using fillBrush As New SolidBrush(bg)
                    g.FillPath(fillBrush, path)
                End Using
                Using borderPen As New Pen(borderCol, 1.0F)
                    g.DrawPath(borderPen, path)
                End Using
            End Using

            ' Academic Gold accent bar on bottom of active tab
            If isActive Then
                Using goldBrush As New SolidBrush(ModTheme.ColorBrandGold)
                    Using goldPath = ModTheme.CreateRoundedPath(New Rectangle(14, btn.Height - 4, btn.Width - 28, 3), 2)
                        g.FillPath(goldBrush, goldPath)
                    End Using
                End Using
            End If

            Using titleFont As Font = ModTheme.GetUiFont(9.0F, FontStyle.Bold)
                TextRenderer.DrawText(g, btn.Text, titleFont, New Rectangle(14, 0, btn.Width - 78, btn.Height), fg, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            End Using

            Dim badgeText As String = $"{filledInTab}/{totalInTab}"
            Dim badgeBg As Color
            Dim badgeFg As Color
            If isActive Then
                badgeBg = Color.FromArgb(46, 255, 255, 255)
                badgeFg = Color.White
            ElseIf isComplete Then
                badgeBg = ModTheme.ColorSuccessSoft
                badgeFg = ModTheme.ColorSuccess
            Else
                badgeBg = ModTheme.ColorSurfaceSubtle
                badgeFg = ModTheme.ColorTextSecondary
            End If

            Using monoFont As Font = ModTheme.GetMonoFont(8.0F, FontStyle.Bold)
                Dim pillRect As New Rectangle(btn.Width - 58, (btn.Height - 22) \ 2, 46, 22)
                Using pillPath = ModTheme.CreateRoundedPath(pillRect, 11)
                    Using pBrush As New SolidBrush(badgeBg)
                        g.FillPath(pBrush, pillPath)
                    End Using
                End Using
                TextRenderer.DrawText(g, badgeText, monoFont, pillRect, badgeFg, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            End Using
        End Sub

        Private Sub PilihTabKompetensi(index As Integer)
            _activeTabIndex = Math.Max(0, Math.Min(3, index))
            For i As Integer = 0 To 3
                _flowPanels(i).Visible = (i = _activeTabIndex)
                If _tabButtons IsNot Nothing AndAlso _tabButtons(i) IsNot Nothing Then
                    _tabButtons(i).Invalidate()
                End If
            Next
            SesuaikanLebarBarisMatrix()
        End Sub

        Private Sub TerapkanTemaModern()
            ModTheme.EnableDoubleBuffering(Me)
            ModTheme.EnableDoubleBuffering(pnlHeader)
            ModTheme.EnableDoubleBuffering(pnlBottomBar)
            ModTheme.EnableDoubleBuffering(pnlMatrixCard)
            ModTheme.EnableDoubleBuffering(pnlMatrixHeaderHost)
            For Each flp In _flowPanels
                ModTheme.EnableDoubleBuffering(flp)
            Next

            Me.BackColor = ModTheme.ColorContentBg
            pnlBody.BackColor = ModTheme.ColorContentBg
            pnlTabSpacer.BackColor = ModTheme.ColorContentBg
            tblKompetensiTabs.BackColor = ModTheme.ColorContentBg

            pnlHeader.BackColor = ModTheme.ColorHeader
            pnlBottomBar.BackColor = ModTheme.ColorHeader
            pnlMatrixCard.BackColor = ModTheme.ColorCardBg
            pnlMatrixHeaderHost.BackColor = ModTheme.ColorInputIdleBg

            ModTheme.AttachBottomBorder(pnlHeader, ModTheme.ColorBorder, 1)
            ModTheme.AttachTopBorder(pnlBottomBar, ModTheme.ColorBorder, 1)
            ModTheme.AttachCardBorder(pnlMatrixCard, ModTheme.ColorBorder, ModTheme.RadiusCard)

            AddHandler pnlHeader.Paint, Sub(s, e)
                                            ModernUi.DrawSoftIconBadge(e.Graphics, New Rectangle(22, 18, 42, 42), UiIconKind.Book, Color.White, ModTheme.ColorPrimary, 10)
                                        End Sub
            AddHandler pnlMatrixHeaderHost.Paint, AddressOf PnlMatrixHeaderHost_Paint
            AddHandler pnlMatrixHeaderHost.Resize, Sub(s, e) pnlMatrixHeaderHost.Invalidate()

            lblTitle.ForeColor = ModTheme.ColorTextPrimary
            lblSubtitle.ForeColor = ModTheme.ColorTextSecondary
            lblDosenInfo.ForeColor = ModTheme.ColorPrimary
            lblMatkulInfo.ForeColor = ModTheme.ColorTextSecondary

            ModTheme.StyleButtonPrimary(btnSimpan, UiIconKind.Send)
            ModTheme.StyleButtonSecondary(btnBatal, UiIconKind.ArrowLeft)

            ModTheme.ApplyFormThemeFonts(Me)
            lblTitle.Font = ModTheme.GetDisplayFont(13.0F, FontStyle.Bold)
        End Sub

        Private Sub PnlMatrixHeaderHost_Paint(sender As Object, e As PaintEventArgs)
            Dim p = DirectCast(sender, Panel)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Using bgBrush As New SolidBrush(ModTheme.ColorInputIdleBg)
                g.FillRectangle(bgBrush, p.ClientRectangle)
            End Using

            Using borderPen As New Pen(ModTheme.ColorBorder, 1.0F)
                g.DrawLine(borderPen, 0, p.Height - 1, p.Width, p.Height - 1)
            End Using

            Dim geom = ComputeMatrixGeometry(GetActiveFlowWidth())

            Using headFont As Font = ModTheme.GetUiFont(8.0F, FontStyle.Bold)
                TextRenderer.DrawText(
                    g,
                    "BUTIR PERTANYAAN",
                    headFont,
                    New Rectangle(20, 0, geom.TextWidth + 44, p.Height),
                    ModTheme.ColorTextSecondary,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
            End Using

            If _skalaList.Count = 0 Then Return

            Using numFont As Font = ModTheme.GetMonoFont(8.5F, FontStyle.Bold)
                Using lblFont As Font = ModTheme.GetUiFont(7.25F, FontStyle.Regular)
                    For i As Integer = 0 To _skalaList.Count - 1
                        Dim sk = _skalaList(i)
                        Dim colX As Integer = geom.ScaleStartX + (i * geom.ScaleColWidth)
                        Dim numRect As New Rectangle(colX, 8, geom.ScaleColWidth, 16)
                        Dim lblRect As New Rectangle(colX + 2, 24, geom.ScaleColWidth - 4, 22)

                        TextRenderer.DrawText(
                            g,
                            sk.Nilai.ToString(),
                            numFont,
                            numRect,
                            ModTheme.ColorTextPrimary,
                            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

                        TextRenderer.DrawText(
                            g,
                            sk.Label,
                            lblFont,
                            lblRect,
                            ModTheme.ColorTextSecondary,
                            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
                    Next
                End Using
            End Using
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

            If Not IsReadOnlyMode Then
                Dim minItem = _skalaList.First()
                Dim maxItem = _skalaList.Last()
                lblSubtitle.Text = $"Pilih nilai pada skala {minItem.Nilai}–{maxItem.Nilai} ({minItem.Label} hingga {maxItem.Label}) untuk setiap Pertanyaan."
            End If
        End Sub

        Private Shared Function ResolveKompIndex(text As String) As Integer
            Dim lower As String = If(text, "").ToLowerInvariant()
            If lower.Contains("pedagogik") Then Return 0
            If lower.Contains("profesional") Then Return 1
            If lower.Contains("kepribadian") Then Return 2
            If lower.Contains("sosial") Then Return 3
            Return 0
        End Function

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
                Dim kIdx As Integer = ResolveKompIndex(kode & " " & namaKompetensi)
                Dim pertanyaanArr = komp("pertanyaan")

                For Each p In pertanyaanArr
                    Dim pid As Integer = CInt(p("id"))
                    Dim teks As String = If(p("teks"), "").ToString()

                    listPertanyaan.Add(New ButirPertanyaan With {
                        .Id = pid,
                        .Kategori = namaKompetensi,
                        .KompIndex = kIdx,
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
                MessageBox.Show("Sesi Mahasiswa tidak valid. Silakan masuk kembali.", "Sesi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            Dim endpoint As String = $"/penugasan/{PenugasanId}/evaluasi/{Uri.EscapeDataString(nim)}"
            Dim json As String = Await ApiService.GetAsync(endpoint)
            Dim obj = JObject.Parse(json)

            ParseSkalaFromApi(obj("skala"))
            listPertanyaan.Clear()
            Dim jawabanArr = obj("jawaban")
            For Each j In jawabanArr
                Dim nomor As Integer = CInt(j("nomor"))
                Dim kompetensiKode As String = If(j("kompetensi"), "").ToString()
                Dim teks As String = If(j("teks"), "").ToString()
                Dim nilai As Integer = CInt(If(j("nilai"), 0))

                Dim katName As String = "Kompetensi Profesional"
                Select Case kompetensiKode.ToLowerInvariant()
                    Case "pedagogik" : katName = "Kompetensi Pedagogik"
                    Case "profesional" : katName = "Kompetensi Profesional"
                    Case "kepribadian" : katName = "Kompetensi Kepribadian"
                    Case "sosial" : katName = "Kompetensi Sosial"
                End Select

                listPertanyaan.Add(New ButirPertanyaan With {
                    .Id = nomor,
                    .Kategori = katName,
                    .KompIndex = ResolveKompIndex(kompetensiKode),
                    .Teks = teks,
                    .SelectedScore = nilai
                })
            Next

            RenderSemuaPertanyaan()
            UpdateProgressCounter()
        End Function

        Private Sub RenderSemuaPertanyaan()
            For Each flp In _flowPanels
                flp.SuspendLayout()
                flp.Controls.Clear()
            Next

            Dim geom = ComputeMatrixGeometry(GetActiveFlowWidth())
            Dim displayNo As Integer = 1
            For Each item In listPertanyaan
                Dim rowCtrl As New QuestionMatrixRow(
                    item,
                    displayNo,
                    _skalaList,
                    IsReadOnlyMode,
                    geom,
                    toolTipHelper,
                    AddressOf UpdateProgressCounter)
                Dim targetIdx As Integer = Math.Max(0, Math.Min(3, item.KompIndex))
                _flowPanels(targetIdx).Controls.Add(rowCtrl)
                displayNo += 1
            Next

            For Each flp In _flowPanels
                flp.ResumeLayout()
            Next

            pnlMatrixHeaderHost.Invalidate()
            PilihTabKompetensi(0)
        End Sub

        Private Sub SesuaikanLebarBarisMatrix()
            If _skalaList.Count = 0 Then Return
            pnlMatrixHeaderHost.Invalidate()

            For Each flp In _flowPanels
                Dim geom = ComputeMatrixGeometry(flp.ClientSize.Width)
                flp.SuspendLayout()
                For Each ctrl As Control In flp.Controls
                    Dim rowCtrl = TryCast(ctrl, QuestionMatrixRow)
                    If rowCtrl IsNot Nothing Then
                        rowCtrl.ApplyGeometry(geom)
                    End If
                Next
                flp.ResumeLayout()
            Next
        End Sub

        Private Sub UpdateProgressCounter()
            Dim total As Integer = listPertanyaan.Count
            Dim terisiCount As Integer = listPertanyaan.Where(Function(p) p.SelectedScore > 0).Count()
            lblProgressCounter.Text = $"Terisi: {terisiCount} dari {total} Pertanyaan"

            If total > 0 AndAlso terisiCount = total Then
                lblProgressCounter.ForeColor = ModTheme.ColorSuccess
                btnSimpan.Enabled = True
            Else
                lblProgressCounter.ForeColor = ModTheme.ColorPrimaryDeep
            End If

            If _tabButtons IsNot Nothing Then
                For Each btn In _tabButtons
                    If btn IsNot Nothing Then btn.Invalidate()
                Next
            End If
        End Sub

        Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
            If Not IsReadOnlyMode AndAlso listPertanyaan.Any(Function(p) p.SelectedScore > 0) Then
                Dim dialog = MessageBox.Show("Apakah Anda yakin ingin membatalkan pengisian Kuesioner? Jawaban yang belum dikirim akan hilang.",
                                             "Konfirmasi Kembali", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If dialog <> DialogResult.Yes Then Return
            End If
            Me.Close()
        End Sub

        Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
            Dim belumTerisi = listPertanyaan.FirstOrDefault(Function(p) p.SelectedScore = 0)
            If belumTerisi IsNot Nothing Then
                MessageBox.Show("Pertanyaan pada '" & belumTerisi.Kategori & "' belum diisi lengkap!" & vbCrLf &
                                "Seluruh butir Pertanyaan wajib diisi sebelum mengirim Evaluasi.",
                                "Kelengkapan Kuesioner", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                PilihTabKompetensi(belumTerisi.KompIndex)
                Return
            End If

            Dim confirm = MessageBox.Show("Apakah Anda yakin ingin mengirim Evaluasi untuk Dosen " & DosenName & "?" & vbCrLf &
                                          "Data Evaluasi yang telah dikirim tidak dapat diubah kembali.",
                                          "Konfirmasi Kirim Evaluasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirm <> DialogResult.Yes Then Return

            btnSimpan.Enabled = False
            btnSimpan.Text = "Mengirim..."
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
                    MessageBox.Show("Sesi Mahasiswa tidak valid. Silakan masuk kembali.", "Sesi Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    btnSimpan.Enabled = True
                    btnSimpan.Text = "Kirim Evaluasi"
                    Return
                End If

                Dim payload As New JObject(
                    New JProperty("nim", nim),
                    New JProperty("jawaban", jawabanList)
                )

                Dim endpoint As String = $"/penugasan/{PenugasanId}/evaluasi"
                Await ApiService.PostAsync(endpoint, payload)

                MessageBox.Show("Evaluasi Kuesioner EDOM berhasil disimpan. Terima kasih atas partisipasi Anda.",
                                "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()

            Catch ex As ApiService.ApiException
                MessageBox.Show("Gagal mengirim Evaluasi: " & ex.ResponseContent, "Kesalahan Server", MessageBoxButtons.OK, MessageBoxIcon.Error)
                btnSimpan.Enabled = True
                btnSimpan.Text = "Kirim Evaluasi"
            Catch ex As Exception
                MessageBox.Show("Gagal mengirim Evaluasi: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                btnSimpan.Enabled = True
                btnSimpan.Text = "Kirim Evaluasi"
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
    End Class
End Namespace
