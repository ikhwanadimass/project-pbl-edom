Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms

Namespace Modules
    Public Module ModTheme
        ' =====================================================================
        ' Design System Tokens — Extracted from Figma (SIGNET PNJ Design System)
        ' Primary Brand Teal (#0C7D9E), Gold Accent (#FFCC00), Deep Navy (#0B1F3A),
        ' Clean Neutral Canvas (#F5F6FA), DM Sans / IBM Plex Mono typography.
        ' =====================================================================

        ' --- Sidebar & Brand Navigation ---
        Public ReadOnly ColorSidebar As Color = ColorTranslator.FromHtml("#0C7D9E")
        Public ReadOnly ColorSidebarGradientEnd As Color = ColorTranslator.FromHtml("#139AC2")
        Public ReadOnly ColorSidebarHover As Color = ColorTranslator.FromHtml("#139AC2")
        Public ReadOnly ColorSidebarActive As Color = ColorTranslator.FromHtml("#3794AF")
        Public ReadOnly ColorSidebarFooter As Color = ColorTranslator.FromHtml("#00637E")
        Public ReadOnly ColorSidebarDivider As Color = ColorTranslator.FromHtml("#3896B2")
        Public ReadOnly ColorSidebarText As Color = ColorTranslator.FromHtml("#E6F4F8")
        Public ReadOnly ColorSidebarMuted As Color = ColorTranslator.FromHtml("#B8E1EE")
        Public ReadOnly ColorBrandGold As Color = ColorTranslator.FromHtml("#FFCC00")

        ' --- Surfaces & Borders ---
        Public ReadOnly ColorHeader As Color = Color.White
        Public ReadOnly ColorContentBg As Color = ColorTranslator.FromHtml("#F5F6FA")
        Public ReadOnly ColorCardBg As Color = Color.White
        Public ReadOnly ColorSurfaceSubtle As Color = ColorTranslator.FromHtml("#F1F5FA")
        Public ReadOnly ColorBorder As Color = ColorTranslator.FromHtml("#DDE3EC")
        Public ReadOnly ColorRowBorder As Color = ColorTranslator.FromHtml("#E8ECF2")

        ' --- Brand Primary & Accents ---
        Public ReadOnly ColorPrimary As Color = ColorTranslator.FromHtml("#0C7D9E")
        Public ReadOnly ColorPrimaryHover As Color = ColorTranslator.FromHtml("#00637E")
        Public ReadOnly ColorPrimarySoft As Color = ColorTranslator.FromHtml("#E6F4F8")
        Public ReadOnly ColorPrimaryTint As Color = ColorTranslator.FromHtml("#DCEFF5")
        Public ReadOnly ColorPrimaryDeep As Color = ColorTranslator.FromHtml("#064559")

        ' --- Semantic Status Colors ---
        Public ReadOnly ColorSuccess As Color = ColorTranslator.FromHtml("#15803D")
        Public ReadOnly ColorSuccessHover As Color = ColorTranslator.FromHtml("#166534")
        Public ReadOnly ColorSuccessSoft As Color = ColorTranslator.FromHtml("#DCFCE7")

        Public ReadOnly ColorWarning As Color = ColorTranslator.FromHtml("#C2410C")
        Public ReadOnly ColorWarningText As Color = ColorTranslator.FromHtml("#925500")
        Public ReadOnly ColorWarningSoft As Color = ColorTranslator.FromHtml("#FFF3D6")
        Public ReadOnly ColorWarningBannerBg As Color = ColorTranslator.FromHtml("#FFF7ED")
        Public ReadOnly ColorWarningBorder As Color = ColorTranslator.FromHtml("#F3C34D")

        Public ReadOnly ColorDanger As Color = ColorTranslator.FromHtml("#E53E3E")
        Public ReadOnly ColorDangerHover As Color = ColorTranslator.FromHtml("#BA1A1A")
        Public ReadOnly ColorDangerText As Color = ColorTranslator.FromHtml("#BA1A1A")
        Public ReadOnly ColorDangerSoft As Color = ColorTranslator.FromHtml("#FEE2E2")
        Public ReadOnly ColorDangerSoftHover As Color = ColorTranslator.FromHtml("#FECACA")

        Public ReadOnly ColorInfo As Color = ColorTranslator.FromHtml("#0369A1")
        Public ReadOnly ColorInfoSoft As Color = ColorTranslator.FromHtml("#E0F2FE")

        ' --- Typography Colors ---
        Public ReadOnly ColorTextPrimary As Color = ColorTranslator.FromHtml("#0B1F3A")
        Public ReadOnly ColorTextBody As Color = ColorTranslator.FromHtml("#34445C")
        Public ReadOnly ColorTextSecondary As Color = ColorTranslator.FromHtml("#5B6B82")
        Public ReadOnly ColorTextMuted As Color = ColorTranslator.FromHtml("#737780")
        Public ReadOnly ColorTextPlaceholder As Color = ColorTranslator.FromHtml("#9CA3AF")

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

        ' --- Reusable WinForms Styling Helpers ---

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

        Public Sub AttachCardBorder(panel As Panel, Optional borderColor As Color? = Nothing)
            If panel Is Nothing Then Return
            Dim col As Color = If(borderColor.HasValue, borderColor.Value, ColorBorder)
            AddHandler panel.Paint, Sub(s, e)
                                        Dim p As Panel = DirectCast(s, Panel)
                                        Using pen As New Pen(col, 1)
                                            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1)
                                        End Using
                                    End Sub
        End Sub

        Public Sub AttachBottomBorder(panel As Panel, Optional borderColor As Color? = Nothing, Optional thickness As Integer = 1)
            If panel Is Nothing Then Return
            Dim col As Color = If(borderColor.HasValue, borderColor.Value, ColorBorder)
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
            Dim col As Color = If(borderColor.HasValue, borderColor.Value, ColorBorder)
            AddHandler panel.Paint, Sub(s, e)
                                        Dim p As Panel = DirectCast(s, Panel)
                                        Using pen As New Pen(col, thickness)
                                            e.Graphics.DrawLine(pen, 0, 0, p.Width, 0)
                                        End Using
                                    End Sub
        End Sub

        Public Sub StyleDataGridView(dgv As DataGridView)
            If dgv Is Nothing Then Return

            dgv.BackgroundColor = ColorCardBg
            dgv.BorderStyle = BorderStyle.None
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            dgv.EnableHeadersVisualStyles = False
            dgv.GridColor = ColorRowBorder
            dgv.RowHeadersVisible = False

            dgv.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .BackColor = ColorSurfaceSubtle,
                .ForeColor = ColorTextSecondary,
                .Font = GetUiFont(8.5F, FontStyle.Bold),
                .SelectionBackColor = ColorSurfaceSubtle,
                .SelectionForeColor = ColorTextSecondary,
                .Padding = New Padding(10, 6, 10, 6),
                .WrapMode = DataGridViewTriState.True
            }
            dgv.ColumnHeadersHeight = 40
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            dgv.DefaultCellStyle = New DataGridViewCellStyle With {
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .BackColor = ColorCardBg,
                .ForeColor = ColorTextPrimary,
                .Font = GetUiFont(9.0F, FontStyle.Regular),
                .SelectionBackColor = ColorPrimarySoft,
                .SelectionForeColor = ColorTextPrimary,
                .Padding = New Padding(10, 4, 10, 4),
                .WrapMode = DataGridViewTriState.False
            }

            dgv.AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = ColorCardBg,
                .ForeColor = ColorTextPrimary,
                .SelectionBackColor = ColorPrimarySoft,
                .SelectionForeColor = ColorTextPrimary
            }

            If dgv.RowTemplate.Height < 38 Then
                dgv.RowTemplate.Height = 40
            End If
        End Sub

        Public Sub StyleButtonPrimary(btn As Button)
            If btn Is Nothing Then Return
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = ColorPrimaryHover
            btn.FlatAppearance.MouseDownBackColor = ColorPrimaryDeep
            btn.BackColor = ColorPrimary
            btn.ForeColor = Color.White
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False
        End Sub

        Public Sub StyleButtonSecondary(btn As Button)
            If btn Is Nothing Then Return
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = ColorBorder
            btn.FlatAppearance.MouseOverBackColor = ColorPrimarySoft
            btn.FlatAppearance.MouseDownBackColor = ColorPrimaryTint
            btn.BackColor = ColorSurfaceSubtle
            btn.ForeColor = ColorTextBody
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False
        End Sub

        Public Sub StyleButtonSuccess(btn As Button)
            If btn Is Nothing Then Return
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = ColorSuccessHover
            btn.FlatAppearance.MouseDownBackColor = ColorSuccessHover
            btn.BackColor = ColorSuccess
            btn.ForeColor = Color.White
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False
        End Sub

        Public Sub StyleButtonDanger(btn As Button)
            If btn Is Nothing Then Return
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = ColorDangerHover
            btn.FlatAppearance.MouseDownBackColor = ColorDangerHover
            btn.BackColor = ColorDanger
            btn.ForeColor = Color.White
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False
        End Sub

        Public Sub StyleButtonDangerSoft(btn As Button)
            If btn Is Nothing Then Return
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = ColorDangerSoftHover
            btn.FlatAppearance.MouseOverBackColor = ColorDangerSoftHover
            btn.FlatAppearance.MouseDownBackColor = ColorDangerSoftHover
            btn.BackColor = ColorDangerSoft
            btn.ForeColor = ColorDangerText
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False
        End Sub

        Public Function CreateRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim d As Integer = radius * 2
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Module
End Namespace
