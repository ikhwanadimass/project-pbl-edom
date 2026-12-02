Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace Modules
    Public Module ModTheme
        ' =====================================================================
        ' Design System Tokens — EDOM Modern Windows 11 Workspace
        ' Primary Brand Teal (#0C7D9E), Academic Gold (#FFCC00), Deep Navy (#0B1F3A),
        ' Cool Mica Canvas (#F3F6FA), DM Sans / IBM Plex Mono typography.
        ' =====================================================================

        Private Const EM_SETCUEBANNER As Integer = &H1501

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Private Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
        End Function

        ' --- Sidebar & Brand Navigation ---
        Public ReadOnly ColorSidebar As Color = ColorTranslator.FromHtml("#0C7D9E")
        Public ReadOnly ColorSidebarGradientEnd As Color = ColorTranslator.FromHtml("#096885")
        Public ReadOnly ColorSidebarHover As Color = ColorTranslator.FromHtml("#128DB0")
        Public ReadOnly ColorSidebarActive As Color = ColorTranslator.FromHtml("#1A97BA")
        Public ReadOnly ColorSidebarFooter As Color = ColorTranslator.FromHtml("#085C75")
        Public ReadOnly ColorSidebarDivider As Color = ColorTranslator.FromHtml("#258FAD")
        Public ReadOnly ColorSidebarText As Color = ColorTranslator.FromHtml("#E6F4F8")
        Public ReadOnly ColorSidebarMuted As Color = ColorTranslator.FromHtml("#B8E1EE")
        Public ReadOnly ColorBrandGold As Color = ColorTranslator.FromHtml("#FFCC00")

        ' --- Surfaces & Borders ---
        Public ReadOnly ColorHeader As Color = Color.White
        Public ReadOnly ColorContentBg As Color = ColorTranslator.FromHtml("#F3F6FA")
        Public ReadOnly ColorCardBg As Color = Color.White
        Public ReadOnly ColorSurfaceSubtle As Color = ColorTranslator.FromHtml("#F1F5F9")
        Public ReadOnly ColorInputIdleBg As Color = ColorTranslator.FromHtml("#F8FAFC")
        Public ReadOnly ColorBorder As Color = ColorTranslator.FromHtml("#DDE5EE")
        Public ReadOnly ColorRowBorder As Color = ColorTranslator.FromHtml("#EDF2F7")

        ' --- Brand Primary & Accents ---
        Public ReadOnly ColorPrimary As Color = ColorTranslator.FromHtml("#0C7D9E")
        Public ReadOnly ColorPrimaryHover As Color = ColorTranslator.FromHtml("#096885")
        Public ReadOnly ColorPrimarySoft As Color = ColorTranslator.FromHtml("#E6F4F8")
        Public ReadOnly ColorPrimaryTint As Color = ColorTranslator.FromHtml("#D4ECF4")
        Public ReadOnly ColorPrimaryDeep As Color = ColorTranslator.FromHtml("#064559")

        ' --- Semantic Status Colors ---
        Public ReadOnly ColorSuccess As Color = ColorTranslator.FromHtml("#15803D")
        Public ReadOnly ColorSuccessHover As Color = ColorTranslator.FromHtml("#166534")
        Public ReadOnly ColorSuccessSoft As Color = ColorTranslator.FromHtml("#DCFCE7")
        Public ReadOnly ColorSuccessBorder As Color = ColorTranslator.FromHtml("#BBF7D0")

        Public ReadOnly ColorWarning As Color = ColorTranslator.FromHtml("#B45309")
        Public ReadOnly ColorWarningText As Color = ColorTranslator.FromHtml("#92400E")
        Public ReadOnly ColorWarningSoft As Color = ColorTranslator.FromHtml("#FEF3C7")
        Public ReadOnly ColorWarningBannerBg As Color = ColorTranslator.FromHtml("#FFFBEB")
        Public ReadOnly ColorWarningBorder As Color = ColorTranslator.FromHtml("#FCD34D")

        Public ReadOnly ColorDanger As Color = ColorTranslator.FromHtml("#DC2626")
        Public ReadOnly ColorDangerHover As Color = ColorTranslator.FromHtml("#B91C1C")
        Public ReadOnly ColorDangerText As Color = ColorTranslator.FromHtml("#B91C1C")
        Public ReadOnly ColorDangerSoft As Color = ColorTranslator.FromHtml("#FEE2E2")
        Public ReadOnly ColorDangerSoftHover As Color = ColorTranslator.FromHtml("#FECACA")

        Public ReadOnly ColorInfo As Color = ColorTranslator.FromHtml("#0369A1")
        Public ReadOnly ColorInfoSoft As Color = ColorTranslator.FromHtml("#E0F2FE")

        ' --- Typography Colors ---
        Public ReadOnly ColorTextPrimary As Color = ColorTranslator.FromHtml("#0B1F3A")
        Public ReadOnly ColorTextBody As Color = ColorTranslator.FromHtml("#334155")
        Public ReadOnly ColorTextSecondary As Color = ColorTranslator.FromHtml("#5B6B82")
        Public ReadOnly ColorTextMuted As Color = ColorTranslator.FromHtml("#737780")
        Public ReadOnly ColorTextPlaceholder As Color = ColorTranslator.FromHtml("#94A3B8")

        ' --- Radius & Spacing Constants ---
        Public Const RadiusCard As Integer = 10
        Public Const RadiusControl As Integer = 8
        Public Const RadiusLoginCard As Integer = 16

        ' --- Typography Resolution (DM Sans / IBM Plex Mono with clean Win11 fallbacks) ---
        Private _fontFamilyUi As String = Nothing
        Private _fontFamilyDisplay As String = Nothing
        Private _fontFamilyMono As String = Nothing

        Private Function ResolveFontFamily(candidates As String(), fallback As String) As String
            Try
                Using installed As New InstalledFontCollection()
                    Dim available As New HashSet(Of String)(
                        installed.Families.Select(Function(f) f.Name),
                        StringComparer.OrdinalIgnoreCase)

                    For Each candidate In candidates
                        If available.Contains(candidate) Then
                            Return candidate
                        End If
                    Next
                End Using
            Catch
            End Try
            Return fallback
        End Function

        Public ReadOnly Property FontFamilyUi As String
            Get
                If _fontFamilyUi Is Nothing Then
                    _fontFamilyUi = ResolveFontFamily(
                        New String() {"DM Sans", "Segoe UI Variable Text", "Segoe UI"},
                        "Segoe UI")
                End If
                Return _fontFamilyUi
            End Get
        End Property

        Public ReadOnly Property FontFamilyDisplay As String
            Get
                If _fontFamilyDisplay Is Nothing Then
                    _fontFamilyDisplay = ResolveFontFamily(
                        New String() {"DM Sans", "Segoe UI Variable Display", "Segoe UI"},
                        "Segoe UI")
                End If
                Return _fontFamilyDisplay
            End Get
        End Property

        Public ReadOnly Property FontFamilyMono As String
            Get
                If _fontFamilyMono Is Nothing Then
                    _fontFamilyMono = ResolveFontFamily(
                        New String() {"IBM Plex Mono", "Cascadia Mono", "Consolas"},
                        "Consolas")
                End If
                Return _fontFamilyMono
            End Get
        End Property

        Public Function GetUiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
            Return New Font(FontFamilyUi, size, style, GraphicsUnit.Point)
        End Function

        Public Function GetDisplayFont(size As Single, Optional style As FontStyle = FontStyle.Bold) As Font
            Return New Font(FontFamilyDisplay, size, style, GraphicsUnit.Point)
        End Function

        Public Function GetMonoFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
            Return New Font(FontFamilyMono, size, style, GraphicsUnit.Point)
        End Function

        ' --- WinForms Quality Helpers ---

        Public Sub EnableDoubleBuffering(ctrl As Control)
            If ctrl Is Nothing Then Return
            Try
                Dim prop As PropertyInfo = GetType(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance Or BindingFlags.NonPublic)
                If prop IsNot Nothing Then
                    prop.SetValue(ctrl, True, Nothing)
                End If
            Catch
            End Try
        End Sub

        Public Sub SetCueBanner(tb As TextBox, placeholder As String)
            If tb Is Nothing Then Return
            If tb.IsHandleCreated Then
                SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), placeholder)
            Else
                AddHandler tb.HandleCreated, Sub(s, ev) SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), placeholder)
            End If
        End Sub

        Public Sub ApplyFormThemeFonts(root As Control)
            If root Is Nothing Then Return

            Dim targetFamily As String = If(root.Font IsNot Nothing AndAlso root.Font.Size >= 12.0F, FontFamilyDisplay, FontFamilyUi)
            If root.Font IsNot Nothing Then
                Dim currentName As String = root.Font.Name
                If currentName.Equals("Segoe UI", StringComparison.OrdinalIgnoreCase) OrElse
                   currentName.Equals("Segoe UI Semibold", StringComparison.OrdinalIgnoreCase) OrElse
                   currentName.Equals("Microsoft Sans Serif", StringComparison.OrdinalIgnoreCase) OrElse
                   currentName.Equals("DM Sans", StringComparison.OrdinalIgnoreCase) Then
                    Dim newStyle As FontStyle = root.Font.Style
                    If currentName.Equals("Segoe UI Semibold", StringComparison.OrdinalIgnoreCase) Then
                        newStyle = newStyle Or FontStyle.Bold
                    End If
                    root.Font = New Font(targetFamily, root.Font.Size, newStyle, root.Font.Unit)
                End If
            End If

            For Each child As Control In root.Controls
                ApplyFormThemeFonts(child)
            Next
        End Sub

        ''' <summary>
        ''' Renders an anti-aliased Windows 11 rounded card with hairline border while keeping BackColor solid for child controls.
        ''' </summary>
        Public Sub AttachCardBorder(panel As Panel, Optional borderColor As Color? = Nothing, Optional radius As Integer = RadiusCard)
            If panel Is Nothing Then Return
            EnableDoubleBuffering(panel)
            Dim col As Color = If(borderColor.HasValue, borderColor.Value, ColorBorder)
            Dim r As Integer = Math.Max(0, radius)

            AddHandler panel.Resize, Sub(s, e) DirectCast(s, Control).Invalidate()
            AddHandler panel.Paint, Sub(s, e)
                                        Dim p As Panel = DirectCast(s, Panel)
                                        If p.Width <= 2 OrElse p.Height <= 2 Then Return
                                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

                                        If r > 0 Then
                                            Dim outerBg As Color = If(p.Parent IsNot Nothing AndAlso p.Parent.BackColor <> Color.Transparent, p.Parent.BackColor, ColorContentBg)
                                            Dim fullRect As New Rectangle(-1, -1, p.Width + 2, p.Height + 2)
                                            Dim cardRect As New Rectangle(0, 0, p.Width - 1, p.Height - 1)

                                            Using maskPath As New GraphicsPath(FillMode.Alternate)
                                                maskPath.AddRectangle(fullRect)
                                                Using innerPath As GraphicsPath = CreateRoundedPath(cardRect, r)
                                                    maskPath.AddPath(innerPath, False)
                                                End Using
                                                Using bgBrush As New SolidBrush(outerBg)
                                                    e.Graphics.FillPath(bgBrush, maskPath)
                                                End Using
                                            End Using

                                            Using borderPath As GraphicsPath = CreateRoundedPath(cardRect, r)
                                                Using pen As New Pen(col, 1.0F)
                                                    e.Graphics.DrawPath(pen, borderPath)
                                                End Using
                                            End Using
                                        Else
                                            Using pen As New Pen(col, 1.0F)
                                                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1)
                                            End Using
                                        End If
                                    End Sub
        End Sub

        Public Sub AttachBottomBorder(panel As Panel, Optional borderColor As Color? = Nothing, Optional thickness As Integer = 1)
            If panel Is Nothing Then Return
            EnableDoubleBuffering(panel)
            Dim col As Color = If(borderColor.HasValue, borderColor.Value, ColorBorder)
            AddHandler panel.Resize, Sub(s, e) DirectCast(s, Control).Invalidate()
            AddHandler panel.Paint, Sub(s, e)
                                        Dim p As Panel = DirectCast(s, Panel)
                                        Using pen As New Pen(col, thickness)
                                            Dim y As Integer = p.Height - Math.Max(1, thickness)
                                            e.Graphics.DrawLine(pen, 0, y, p.Width, y)
                                        End Using
                                    End Sub
        End Sub

        Public Sub AttachTopBorder(panel As Panel, Optional borderColor As Color? = Nothing, Optional thickness As Integer = 1)
            If panel Is Nothing Then Return
            EnableDoubleBuffering(panel)
            Dim col As Color = If(borderColor.HasValue, borderColor.Value, ColorBorder)
            AddHandler panel.Resize, Sub(s, e) DirectCast(s, Control).Invalidate()
            AddHandler panel.Paint, Sub(s, e)
                                        Dim p As Panel = DirectCast(s, Panel)
                                        Using pen As New Pen(col, thickness)
                                            e.Graphics.DrawLine(pen, 0, 0, p.Width, 0)
                                        End Using
                                    End Sub
        End Sub

        Public Sub StyleDataGridView(dgv As DataGridView)
            If dgv Is Nothing Then Return
            EnableDoubleBuffering(dgv)

            dgv.BackgroundColor = ColorCardBg
            dgv.BorderStyle = BorderStyle.None
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            dgv.EnableHeadersVisualStyles = False
            dgv.GridColor = ColorRowBorder
            dgv.RowHeadersVisible = False
            dgv.AllowUserToResizeRows = False

            dgv.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .BackColor = ColorSurfaceSubtle,
                .ForeColor = ColorTextSecondary,
                .Font = GetUiFont(8.25F, FontStyle.Bold),
                .SelectionBackColor = ColorSurfaceSubtle,
                .SelectionForeColor = ColorTextSecondary,
                .Padding = New Padding(12, 8, 12, 8),
                .WrapMode = DataGridViewTriState.True
            }
            dgv.ColumnHeadersHeight = 42
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            dgv.DefaultCellStyle = New DataGridViewCellStyle With {
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .BackColor = ColorCardBg,
                .ForeColor = ColorTextPrimary,
                .Font = GetUiFont(9.0F, FontStyle.Regular),
                .SelectionBackColor = ColorPrimarySoft,
                .SelectionForeColor = ColorTextPrimary,
                .Padding = New Padding(12, 6, 12, 6),
                .WrapMode = DataGridViewTriState.False
            }

            dgv.AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = ColorTranslator.FromHtml("#FAFBFD"),
                .ForeColor = ColorTextPrimary,
                .SelectionBackColor = ColorPrimarySoft,
                .SelectionForeColor = ColorTextPrimary
            }

            If dgv.RowTemplate.Height < 42 Then
                dgv.RowTemplate.Height = 44
            End If
        End Sub

        Public Sub StyleButtonPrimary(btn As Button, Optional icon As UiIconKind = UiIconKind.None)
            ModernUi.AttachModernButton(btn, ModernButtonVariant.Primary, icon, RadiusControl)
        End Sub

        Public Sub StyleButtonSecondary(btn As Button, Optional icon As UiIconKind = UiIconKind.None)
            ModernUi.AttachModernButton(btn, ModernButtonVariant.Secondary, icon, RadiusControl)
        End Sub

        Public Sub StyleButtonSuccess(btn As Button, Optional icon As UiIconKind = UiIconKind.None)
            ModernUi.AttachModernButton(btn, ModernButtonVariant.Success, icon, RadiusControl)
        End Sub

        Public Sub StyleButtonDanger(btn As Button, Optional icon As UiIconKind = UiIconKind.None)
            ModernUi.AttachModernButton(btn, ModernButtonVariant.Danger, icon, RadiusControl)
        End Sub

        Public Sub StyleButtonDangerSoft(btn As Button, Optional icon As UiIconKind = UiIconKind.None)
            ModernUi.AttachModernButton(btn, ModernButtonVariant.DangerSoft, icon, RadiusControl)
        End Sub

        Public Function CreateRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            If radius <= 0 OrElse rect.Width <= 0 OrElse rect.Height <= 0 Then
                path.AddRectangle(rect)
                Return path
            End If

            Dim maxRadius As Integer = Math.Min(rect.Width, rect.Height) \ 2
            Dim r As Integer = Math.Min(radius, Math.Max(1, maxRadius))
            Dim d As Integer = r * 2
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function

        Public Function CreateRoundedPathF(rect As RectangleF, radius As Single) As GraphicsPath
            Dim path As New GraphicsPath()
            If radius <= 0.0F OrElse rect.Width <= 0.0F OrElse rect.Height <= 0.0F Then
                path.AddRectangle(rect)
                Return path
            End If

            Dim maxRadius As Single = Math.Min(rect.Width, rect.Height) / 2.0F
            Dim r As Single = Math.Min(radius, Math.Max(0.5F, maxRadius))
            Dim d As Single = r * 2.0F
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Module
End Namespace
