Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Modules
    Public Enum UiIconKind
        None = 0
        Dashboard
        Assignment
        Questions
        History
        User
        Logout
        Lock
        Unlock
        Search
        Plus
        Edit
        Trash
        Reset
        Eye
        Check
        CheckCircle
        AlertTriangle
        Calendar
        AcademicCap
        Book
        Users
        Clock
        Sliders
        Send
        ArrowLeft
    End Enum

    Public Enum ModernButtonVariant
        Primary
        Secondary
        Success
        Danger
        DangerSoft
        GhostOnDark
    End Enum

    Public Module ModernUi

        Private Class ButtonVisualState
            Public Property VariantKind As ModernButtonVariant
            Public Property IconKind As UiIconKind
            Public Property Radius As Integer
            Public Property IsHovered As Boolean
            Public Property IsPressed As Boolean
        End Class

        Private ReadOnly _buttonStates As New Dictionary(Of Button, ButtonVisualState)()

        ' =====================================================================
        ' 1. Crisp 16x16 Vector Icon Renderer (GDI+ 1.75px stroke, rounded caps)
        ' =====================================================================

        Public Sub DrawVectorIcon(g As Graphics, kind As UiIconKind, bounds As RectangleF, strokeColor As Color, Optional strokeWidth As Single = 1.65F)
            If kind = UiIconKind.None OrElse bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return

            Dim prevSmooth = g.SmoothingMode
            Dim prevOffset = g.PixelOffsetMode
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim sx As Single = bounds.Width / 16.0F
            Dim sy As Single = bounds.Height / 16.0F
            Dim ox As Single = bounds.X
            Dim oy As Single = bounds.Y

            Dim pt = Function(x As Single, y As Single) New PointF(ox + x * sx, oy + y * sy)
            Dim rc = Function(x As Single, y As Single, w As Single, h As Single) New RectangleF(ox + x * sx, oy + y * sy, w * sx, h * sy)

            Using pen As New Pen(strokeColor, strokeWidth) With {
                .StartCap = LineCap.Round,
                .EndCap = LineCap.Round,
                .LineJoin = LineJoin.Round
            }
                Using brush As New SolidBrush(strokeColor)
                    Select Case kind
                        Case UiIconKind.Dashboard
                            g.DrawRectangle(pen, ox + 1.5F * sx, oy + 1.5F * sy, 5.2F * sx, 5.2F * sy)
                            g.DrawRectangle(pen, ox + 9.3F * sx, oy + 1.5F * sy, 5.2F * sx, 5.2F * sy)
                            g.DrawRectangle(pen, ox + 1.5F * sx, oy + 9.3F * sy, 5.2F * sx, 5.2F * sy)
                            g.DrawRectangle(pen, ox + 9.3F * sx, oy + 9.3F * sy, 5.2F * sx, 5.2F * sy)

                        Case UiIconKind.Assignment
                            g.DrawRectangle(pen, ox + 2.5F * sx, oy + 2.5F * sy, 11.0F * sx, 12.0F * sy)
                            g.DrawLine(pen, pt(5.5F, 2.5F), pt(5.5F, 1.2F))
                            g.DrawLine(pen, pt(10.5F, 2.5F), pt(10.5F, 1.2F))
                            g.DrawLine(pen, pt(5.5F, 1.2F), pt(10.5F, 1.2F))
                            g.DrawLine(pen, pt(5.0F, 7.0F), pt(11.0F, 7.0F))
                            g.DrawLine(pen, pt(5.0F, 10.2F), pt(9.5F, 10.2F))

                        Case UiIconKind.Questions
                            g.DrawLine(pen, pt(5.5F, 3.5F), pt(14.0F, 3.5F))
                            g.DrawLine(pen, pt(5.5F, 8.0F), pt(14.0F, 8.0F))
                            g.DrawLine(pen, pt(5.5F, 12.5F), pt(14.0F, 12.5F))
                            g.FillEllipse(brush, rc(1.6F, 2.5F, 2.0F, 2.0F))
                            g.FillEllipse(brush, rc(1.6F, 7.0F, 2.0F, 2.0F))
                            g.FillEllipse(brush, rc(1.6F, 11.5F, 2.0F, 2.0F))

                        Case UiIconKind.History, UiIconKind.Clock
                            g.DrawEllipse(pen, rc(1.5F, 1.5F, 13.0F, 13.0F))
                            g.DrawLine(pen, pt(8.0F, 4.5F), pt(8.0F, 8.2F))
                            g.DrawLine(pen, pt(8.0F, 8.2F), pt(10.8F, 10.0F))

                        Case UiIconKind.User
                            g.DrawEllipse(pen, rc(5.0F, 1.8F, 6.0F, 6.0F))
                            g.DrawArc(pen, rc(2.2F, 9.2F, 11.6F, 9.0F), 195, 150)

                        Case UiIconKind.Users
                            g.DrawEllipse(pen, rc(3.2F, 2.2F, 4.8F, 4.8F))
                            g.DrawArc(pen, rc(1.0F, 8.8F, 9.2F, 8.0F), 195, 150)
                            g.DrawEllipse(pen, rc(9.2F, 3.2F, 3.8F, 3.8F))
                            g.DrawArc(pen, rc(8.6F, 9.2F, 6.6F, 7.0F), 210, 120)

                        Case UiIconKind.Logout
                            g.DrawLine(pen, pt(6.5F, 2.0F), pt(2.5F, 2.0F))
                            g.DrawLine(pen, pt(2.5F, 2.0F), pt(2.5F, 14.0F))
                            g.DrawLine(pen, pt(2.5F, 14.0F), pt(6.5F, 14.0F))
                            g.DrawLine(pen, pt(6.5F, 8.0F), pt(13.8F, 8.0F))
                            g.DrawLine(pen, pt(10.8F, 5.0F), pt(13.8F, 8.0F))
                            g.DrawLine(pen, pt(10.8F, 11.0F), pt(13.8F, 8.0F))

                        Case UiIconKind.Lock
                            g.DrawRectangle(pen, ox + 2.8F * sx, oy + 7.2F * sy, 10.4F * sx, 7.2F * sy)
                            g.DrawArc(pen, rc(4.6F, 1.8F, 6.8F, 9.6F), 180, 180)

                        Case UiIconKind.Unlock
                            g.DrawRectangle(pen, ox + 2.8F * sx, oy + 7.2F * sy, 10.4F * sx, 7.2F * sy)
                            g.DrawArc(pen, rc(4.6F, 1.8F, 6.8F, 9.6F), 195, 135)

                        Case UiIconKind.Search
                            g.DrawEllipse(pen, rc(2.0F, 2.0F, 9.2F, 9.2F))
                            g.DrawLine(pen, pt(10.2F, 10.2F), pt(14.2F, 14.2F))

                        Case UiIconKind.Plus
                            g.DrawLine(pen, pt(8.0F, 2.5F), pt(8.0F, 13.5F))
                            g.DrawLine(pen, pt(2.5F, 8.0F), pt(13.5F, 8.0F))

                        Case UiIconKind.Edit
                            g.DrawLine(pen, pt(10.8F, 2.4F), pt(13.6F, 5.2F))
                            g.DrawLine(pen, pt(13.6F, 5.2F), pt(5.8F, 13.0F))
                            g.DrawLine(pen, pt(5.8F, 13.0F), pt(2.2F, 13.8F))
                            g.DrawLine(pen, pt(2.2F, 13.8F), pt(3.0F, 10.2F))
                            g.DrawLine(pen, pt(3.0F, 10.2F), pt(10.8F, 2.4F))

                        Case UiIconKind.Trash
                            g.DrawLine(pen, pt(2.2F, 4.2F), pt(13.8F, 4.2F))
                            g.DrawLine(pen, pt(5.6F, 4.2F), pt(6.2F, 2.0F))
                            g.DrawLine(pen, pt(6.2F, 2.0F), pt(9.8F, 2.0F))
                            g.DrawLine(pen, pt(9.8F, 2.0F), pt(10.4F, 4.2F))
                            g.DrawLine(pen, pt(3.8F, 4.2F), pt(4.6F, 14.0F))
                            g.DrawLine(pen, pt(4.6F, 14.0F), pt(11.4F, 14.0F))
                            g.DrawLine(pen, pt(11.4F, 14.0F), pt(12.2F, 4.2F))

                        Case UiIconKind.Reset
                            g.DrawArc(pen, rc(2.2F, 2.2F, 11.6F, 11.6F), 30, 290)
                            g.DrawLine(pen, pt(2.5F, 2.8F), pt(2.5F, 6.2F))
                            g.DrawLine(pen, pt(2.5F, 6.2F), pt(5.9F, 6.2F))

                        Case UiIconKind.Eye
                            g.DrawArc(pen, rc(1.2F, 3.2F, 13.6F, 9.6F), 205, 130)
                            g.DrawArc(pen, rc(1.2F, 3.2F, 13.6F, 9.6F), 25, 130)
                            g.DrawEllipse(pen, rc(6.0F, 6.0F, 4.0F, 4.0F))

                        Case UiIconKind.Check
                            g.DrawLine(pen, pt(2.5F, 8.5F), pt(6.2F, 12.2F))
                            g.DrawLine(pen, pt(6.2F, 12.2F), pt(13.5F, 4.2F))

                        Case UiIconKind.CheckCircle
                            g.DrawEllipse(pen, rc(1.5F, 1.5F, 13.0F, 13.0F))
                            g.DrawLine(pen, pt(5.0F, 8.2F), pt(7.2F, 10.4F))
                            g.DrawLine(pen, pt(7.2F, 10.4F), pt(11.4F, 5.8F))

                        Case UiIconKind.AlertTriangle
                            g.DrawLine(pen, pt(8.0F, 1.8F), pt(14.4F, 13.4F))
                            g.DrawLine(pen, pt(14.4F, 13.4F), pt(1.6F, 13.4F))
                            g.DrawLine(pen, pt(1.6F, 13.4F), pt(8.0F, 1.8F))
                            g.DrawLine(pen, pt(8.0F, 6.2F), pt(8.0F, 9.6F))
                            g.FillEllipse(brush, rc(7.1F, 11.0F, 1.8F, 1.8F))

                        Case UiIconKind.Calendar
                            g.DrawRectangle(pen, ox + 1.8F * sx, oy + 3.2F * sy, 12.4F * sx, 11.0F * sy)
                            g.DrawLine(pen, pt(1.8F, 6.6F), pt(14.2F, 6.6F))
                            g.DrawLine(pen, pt(5.0F, 1.6F), pt(5.0F, 4.2F))
                            g.DrawLine(pen, pt(11.0F, 1.6F), pt(11.0F, 4.2F))

                        Case UiIconKind.AcademicCap
                            g.DrawPolygon(pen, New PointF() {pt(8.0F, 2.2F), pt(14.8F, 5.8F), pt(8.0F, 9.4F), pt(1.2F, 5.8F)})
                            g.DrawLine(pen, pt(3.8F, 7.4F), pt(3.8F, 11.8F))
                            g.DrawArc(pen, rc(3.8F, 9.6F, 8.4F, 4.4F), 0, 180)
                            g.DrawLine(pen, pt(12.2F, 7.4F), pt(12.2F, 11.8F))

                        Case UiIconKind.Book
                            g.DrawLine(pen, pt(8.0F, 3.6F), pt(8.0F, 13.4F))
                            g.DrawLine(pen, pt(8.0F, 3.6F), pt(2.2F, 2.6F))
                            g.DrawLine(pen, pt(2.2F, 2.6F), pt(2.2F, 12.2F))
                            g.DrawLine(pen, pt(2.2F, 12.2F), pt(8.0F, 13.4F))
                            g.DrawLine(pen, pt(8.0F, 3.6F), pt(13.8F, 2.6F))
                            g.DrawLine(pen, pt(13.8F, 2.6F), pt(13.8F, 12.2F))
                            g.DrawLine(pen, pt(13.8F, 12.2F), pt(8.0F, 13.4F))

                        Case UiIconKind.Sliders
                            g.DrawLine(pen, pt(2.0F, 4.5F), pt(14.0F, 4.5F))
                            g.DrawLine(pen, pt(2.0F, 11.5F), pt(14.0F, 11.5F))
                            g.FillEllipse(brush, rc(4.4F, 2.8F, 3.4F, 3.4F))
                            g.FillEllipse(brush, rc(8.6F, 9.8F, 3.4F, 3.4F))

                        Case UiIconKind.Send
                            g.DrawPolygon(pen, New PointF() {pt(14.2F, 2.2F), pt(1.8F, 7.4F), pt(7.2F, 9.2F), pt(9.0F, 14.2F)})
                            g.DrawLine(pen, pt(14.2F, 2.2F), pt(7.2F, 9.2F))

                        Case UiIconKind.ArrowLeft
                            g.DrawLine(pen, pt(13.5F, 8.0F), pt(2.8F, 8.0F))
                            g.DrawLine(pen, pt(6.8F, 4.0F), pt(2.8F, 8.0F))
                            g.DrawLine(pen, pt(6.8F, 12.0F), pt(2.8F, 8.0F))
                    End Select
                End Using
            End Using

            g.SmoothingMode = prevSmooth
            g.PixelOffsetMode = prevOffset
        End Sub

        ' =====================================================================
        ' 2. Anti-Aliased Modern Rounded Button (Standard Button + Custom Paint)
        ' =====================================================================

        Public Sub AttachModernButton(btn As Button, variantKind As ModernButtonVariant, Optional icon As UiIconKind = UiIconKind.None, Optional radius As Integer = ModTheme.RadiusControl)
            If btn Is Nothing Then Return
            ModTheme.EnableDoubleBuffering(btn)

            Dim alreadyAttached As Boolean = _buttonStates.ContainsKey(btn)
            Dim state As ButtonVisualState
            If alreadyAttached Then
                state = _buttonStates(btn)
            Else
                state = New ButtonVisualState()
                _buttonStates(btn) = state
            End If

            state.VariantKind = variantKind
            state.IconKind = icon
            state.Radius = radius

            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False

            If Not alreadyAttached Then
                AddHandler btn.MouseEnter, Sub(s, e)
                                               state.IsHovered = True
                                               btn.Invalidate()
                                           End Sub
                AddHandler btn.MouseLeave, Sub(s, e)
                                               state.IsHovered = False
                                               state.IsPressed = False
                                               btn.Invalidate()
                                           End Sub
                AddHandler btn.MouseDown, Sub(s, e)
                                              state.IsPressed = True
                                              btn.Invalidate()
                                          End Sub
                AddHandler btn.MouseUp, Sub(s, e)
                                            state.IsPressed = False
                                            btn.Invalidate()
                                        End Sub
                AddHandler btn.GotFocus, Sub(s, e) btn.Invalidate()
                AddHandler btn.LostFocus, Sub(s, e) btn.Invalidate()
                AddHandler btn.EnabledChanged, Sub(s, e) btn.Invalidate()
                AddHandler btn.Resize, Sub(s, e) btn.Invalidate()
                AddHandler btn.Disposed, Sub(s, e) _buttonStates.Remove(btn)
                AddHandler btn.Paint, AddressOf ModernButton_Paint
            End If

            btn.Invalidate()
        End Sub

        Private Sub ModernButton_Paint(sender As Object, e As PaintEventArgs)
            Dim btn = DirectCast(sender, Button)
            Dim state As ButtonVisualState = Nothing
            If Not _buttonStates.TryGetValue(btn, state) Then Return

            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim parentBg As Color = If(btn.Parent IsNot Nothing AndAlso btn.Parent.BackColor <> Color.Transparent, btn.Parent.BackColor, ModTheme.ColorCardBg)
            Using clearBrush As New SolidBrush(parentBg)
                g.FillRectangle(clearBrush, btn.ClientRectangle)
            End Using

            Dim bg As Color
            Dim fg As Color
            Dim borderCol As Color = Color.Transparent

            If Not btn.Enabled Then
                bg = ModTheme.ColorSurfaceSubtle
                fg = ModTheme.ColorTextPlaceholder
                borderCol = ModTheme.ColorBorder
            Else
                Select Case state.VariantKind
                    Case ModernButtonVariant.Primary
                        bg = If(state.IsPressed, ModTheme.ColorPrimaryDeep, If(state.IsHovered, ModTheme.ColorPrimaryHover, ModTheme.ColorPrimary))
                        fg = Color.White
                    Case ModernButtonVariant.Secondary
                        bg = If(state.IsPressed, Color.FromArgb(226, 232, 240), If(state.IsHovered, Color.FromArgb(235, 240, 247), ModTheme.ColorSurfaceSubtle))
                        fg = ModTheme.ColorTextBody
                        borderCol = If(state.IsHovered, Color.FromArgb(196, 207, 220), ModTheme.ColorBorder)
                    Case ModernButtonVariant.Success
                        bg = If(state.IsPressed, ModTheme.ColorSuccessHover, If(state.IsHovered, ModTheme.ColorSuccessHover, ModTheme.ColorSuccess))
                        fg = Color.White
                    Case ModernButtonVariant.Danger
                        bg = If(state.IsPressed, ModTheme.ColorDangerHover, If(state.IsHovered, ModTheme.ColorDangerHover, ModTheme.ColorDanger))
                        fg = Color.White
                    Case ModernButtonVariant.DangerSoft
                        bg = If(state.IsPressed, ModTheme.ColorDangerSoftHover, If(state.IsHovered, Color.FromArgb(254, 215, 215), ModTheme.ColorDangerSoft))
                        fg = ModTheme.ColorDangerText
                        borderCol = ModTheme.ColorDangerSoftHover
                    Case ModernButtonVariant.GhostOnDark
                        bg = If(state.IsPressed, ModTheme.ColorPrimaryDeep, If(state.IsHovered, Color.FromArgb(11, 108, 136), ModTheme.ColorSidebarFooter))
                        fg = Color.White
                    Case Else
                        bg = ModTheme.ColorPrimary
                        fg = Color.White
                End Select
            End If

            Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
            Using path As GraphicsPath = ModTheme.CreateRoundedPath(rect, state.Radius)
                Using fillBrush As New SolidBrush(bg)
                    g.FillPath(fillBrush, path)
                End Using

                If borderCol <> Color.Transparent Then
                    Using borderPen As New Pen(borderCol, 1.0F)
                        g.DrawPath(borderPen, path)
                    End Using
                End If

                If btn.Focused AndAlso btn.Enabled Then
                    Dim focusRect As New Rectangle(2, 2, btn.Width - 5, btn.Height - 5)
                    Using focusPath As GraphicsPath = ModTheme.CreateRoundedPath(focusRect, Math.Max(2, state.Radius - 2))
                        Using focusPen As New Pen(Color.FromArgb(140, If(fg = Color.White, Color.White, ModTheme.ColorPrimary)), 1.25F)
                            g.DrawPath(focusPen, focusPath)
                        End Using
                    End Using
                End If
            End Using

            Dim labelText As String = If(btn.Text, "").Trim()
            Dim textFlags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Dim measured As Size = TextRenderer.MeasureText(g, labelText, btn.Font, New Size(Integer.MaxValue, Integer.MaxValue), textFlags)

            If state.IconKind <> UiIconKind.None Then
                Dim iconSize As Single = 14.0F
                Dim gap As Integer = If(String.IsNullOrEmpty(labelText), 0, 7)
                Dim totalW As Integer = CInt(iconSize) + gap + measured.Width
                Dim startX As Integer = Math.Max(10, (btn.Width - totalW) \ 2)
                If btn.TextAlign = ContentAlignment.MiddleLeft Then
                    startX = 14
                End If
                Dim iconY As Single = (btn.Height - iconSize) / 2.0F
                DrawVectorIcon(g, state.IconKind, New RectangleF(startX, iconY, iconSize, iconSize), fg, 1.7F)

                If Not String.IsNullOrEmpty(labelText) Then
                    Dim textRect As New Rectangle(startX + CInt(iconSize) + gap, 0, btn.Width - (startX + CInt(iconSize) + gap) - 8, btn.Height)
                    TextRenderer.DrawText(g, labelText, btn.Font, textRect, fg, textFlags)
                End If
            Else
                Dim drawFlags As TextFormatFlags = textFlags Or If(btn.TextAlign = ContentAlignment.MiddleLeft, TextFormatFlags.Left, TextFormatFlags.HorizontalCenter)
                Dim textRect As New Rectangle(10, 0, btn.Width - 20, btn.Height)
                TextRenderer.DrawText(g, labelText, btn.Font, textRect, fg, drawFlags)
            End If
        End Sub

        ' =====================================================================
        ' 3. Modern Rounded Input Container (Focus Ring + Optional Icon)
        ' =====================================================================

        Public Sub AttachModernInputBox(container As Panel, tb As TextBox, Optional icon As UiIconKind = UiIconKind.None, Optional placeholder As String = Nothing, Optional radius As Integer = ModTheme.RadiusControl)
            If container Is Nothing OrElse tb Is Nothing Then Return
            ModTheme.EnableDoubleBuffering(container)

            Dim isFocused As Boolean = False
            tb.BorderStyle = BorderStyle.None
            tb.BackColor = ModTheme.ColorInputIdleBg
            tb.ForeColor = ModTheme.ColorTextPrimary

            If Not String.IsNullOrEmpty(placeholder) Then
                ModTheme.SetCueBanner(tb, placeholder)
            End If

            Dim layoutInner = Sub()
                                  Dim leftPad As Integer = If(icon <> UiIconKind.None, 32, 11)
                                  Dim rightPad As Integer = 10
                                  Dim topPad As Integer = If(tb.Multiline, 8, Math.Max(4, (container.Height - tb.Height) \ 2))
                                  tb.Location = New Point(leftPad, topPad)
                                  tb.Width = Math.Max(40, container.Width - leftPad - rightPad)
                                  If tb.Multiline Then
                                      tb.Height = Math.Max(24, container.Height - 16)
                                  End If
                              End Sub

            layoutInner()
            AddHandler container.Resize, Sub(s, e)
                                             layoutInner()
                                             container.Invalidate()
                                         End Sub
            AddHandler container.Click, Sub(s, e) tb.Focus()
            AddHandler tb.Enter, Sub(s, e)
                                     isFocused = True
                                     tb.BackColor = ModTheme.ColorCardBg
                                     container.Invalidate()
                                 End Sub
            AddHandler tb.Leave, Sub(s, e)
                                     isFocused = False
                                     tb.BackColor = ModTheme.ColorInputIdleBg
                                     container.Invalidate()
                                 End Sub
            AddHandler tb.EnabledChanged, Sub(s, e)
                                              tb.BackColor = If(tb.Enabled, If(isFocused, ModTheme.ColorCardBg, ModTheme.ColorInputIdleBg), ModTheme.ColorSurfaceSubtle)
                                              container.Invalidate()
                                          End Sub
            AddHandler container.Paint, Sub(s, e)
                                            Dim p = DirectCast(s, Panel)
                                            Dim g = e.Graphics
                                            g.SmoothingMode = SmoothingMode.AntiAlias
                                            g.PixelOffsetMode = PixelOffsetMode.HighQuality

                                            Dim outerBg As Color = If(p.Parent IsNot Nothing AndAlso p.Parent.BackColor <> Color.Transparent, p.Parent.BackColor, ModTheme.ColorCardBg)
                                            Using clearBrush As New SolidBrush(outerBg)
                                                g.FillRectangle(clearBrush, p.ClientRectangle)
                                            End Using

                                            Dim bg As Color = If(Not tb.Enabled, ModTheme.ColorSurfaceSubtle, If(isFocused, ModTheme.ColorCardBg, ModTheme.ColorInputIdleBg))
                                            Dim borderCol As Color = If(isFocused AndAlso tb.Enabled, ModTheme.ColorPrimary, ModTheme.ColorBorder)
                                            Dim borderW As Single = If(isFocused AndAlso tb.Enabled, 1.5F, 1.0F)

                                            Dim rect As New Rectangle(0, 0, p.Width - 1, p.Height - 1)
                                            Using path As GraphicsPath = ModTheme.CreateRoundedPath(rect, radius)
                                                Using fillBrush As New SolidBrush(bg)
                                                    g.FillPath(fillBrush, path)
                                                End Using
                                                Using pen As New Pen(borderCol, borderW)
                                                    g.DrawPath(pen, path)
                                                End Using
                                            End Using

                                            If icon <> UiIconKind.None Then
                                                Dim iconCol As Color = If(isFocused, ModTheme.ColorPrimary, ModTheme.ColorTextPlaceholder)
                                                Dim iconY As Single = If(tb.Multiline, 10.0F, (p.Height - 14.0F) / 2.0F)
                                                DrawVectorIcon(g, icon, New RectangleF(10.0F, iconY, 14.0F, 14.0F), iconCol, 1.6F)
                                            End If
                                        End Sub
        End Sub

        ''' <summary>
        ''' Wraps a standalone TextBox inside a rounded search/input box dynamically without breaking Designer bindings.
        ''' </summary>
        Public Function WrapTextBoxInModernContainer(tb As TextBox, Optional icon As UiIconKind = UiIconKind.None, Optional placeholder As String = Nothing, Optional height As Integer = 34) As Panel
            If tb Is Nothing OrElse tb.Parent Is Nothing Then Return Nothing
            Dim parent As Control = tb.Parent
            Dim wrapper As New Panel With {
                .Location = New Point(tb.Left, tb.Top - Math.Max(0, (height - tb.Height) \ 2)),
                .Size = New Size(tb.Width, height),
                .Anchor = tb.Anchor,
                .BackColor = ModTheme.ColorCardBg,
                .TabIndex = tb.TabIndex
            }
            tb.Anchor = AnchorStyles.None
            parent.Controls.Remove(tb)
            wrapper.Controls.Add(tb)
            parent.Controls.Add(wrapper)
            wrapper.BringToFront()
            AttachModernInputBox(wrapper, tb, icon, placeholder, ModTheme.RadiusControl)
            Return wrapper
        End Function

        ' =====================================================================
        ' 4. DataGridView Pill Status Badges & Action Button Cells
        ' =====================================================================

        Public Sub PaintStatusPillCell(e As DataGridViewCellPaintingEventArgs, text As String, fg As Color, bg As Color, Optional borderCol As Color? = Nothing, Optional showDot As Boolean = True)
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.SelectionBackground Or DataGridViewPaintParts.Border)

            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim pillFont As Font = ModTheme.GetUiFont(8.25F, FontStyle.Bold)
            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Dim textSize As Size = TextRenderer.MeasureText(g, text, pillFont, New Size(e.CellBounds.Width - 24, e.CellBounds.Height), flags)

            Dim dotExtra As Integer = If(showDot, 12, 0)
            Dim pillW As Integer = Math.Min(e.CellBounds.Width - 16, textSize.Width + 20 + dotExtra)
            Dim pillH As Integer = Math.Min(26, e.CellBounds.Height - 10)
            Dim pillX As Integer = e.CellBounds.X + Math.Max(8, (e.CellBounds.Width - pillW) \ 2)
            Dim pillY As Integer = e.CellBounds.Y + (e.CellBounds.Height - pillH) \ 2
            Dim pillRect As New Rectangle(pillX, pillY, pillW, pillH)

            Using path As GraphicsPath = ModTheme.CreateRoundedPath(pillRect, pillH \ 2)
                Using brush As New SolidBrush(bg)
                    g.FillPath(brush, path)
                End Using
                If borderCol.HasValue Then
                    Using pen As New Pen(borderCol.Value, 1.0F)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using

            Dim contentX As Integer = pillRect.X + 10
            If showDot Then
                Using dotBrush As New SolidBrush(fg)
                    g.FillEllipse(dotBrush, contentX, pillRect.Y + (pillH - 6) \ 2, 6, 6)
                End Using
                contentX += 11
            End If

            Dim textRect As New Rectangle(contentX, pillRect.Y, pillRect.Right - contentX - 8, pillH)
            TextRenderer.DrawText(g, text, pillFont, textRect, fg, flags)
            pillFont.Dispose()
            e.Handled = True
        End Sub

        Public Sub PaintActionButtonCell(e As DataGridViewCellPaintingEventArgs, text As String, icon As UiIconKind, isPrimary As Boolean, isDisabled As Boolean)
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.SelectionBackground Or DataGridViewPaintParts.Border)

            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim btnH As Integer = Math.Min(30, e.CellBounds.Height - 12)
            Dim btnRect As New Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2, e.CellBounds.Width - 20, btnH)

            Dim bg As Color
            Dim fg As Color
            Dim borderCol As Color = Color.Transparent

            If isPrimary Then
                bg = ModTheme.ColorPrimary
                fg = Color.White
            ElseIf isDisabled Then
                bg = ModTheme.ColorSurfaceSubtle
                fg = ModTheme.ColorTextMuted
                borderCol = ModTheme.ColorBorder
            Else
                bg = ModTheme.ColorCardBg
                fg = ModTheme.ColorPrimaryDeep
                borderCol = ModTheme.ColorBorder
            End If

            Using path As GraphicsPath = ModTheme.CreateRoundedPath(btnRect, 7)
                Using brush As New SolidBrush(bg)
                    g.FillPath(brush, path)
                End Using
                If borderCol <> Color.Transparent Then
                    Using pen As New Pen(borderCol, 1.0F)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using

            Dim btnFont As Font = ModTheme.GetUiFont(8.25F, FontStyle.Bold)
            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Dim measured As Size = TextRenderer.MeasureText(g, text, btnFont, New Size(btnRect.Width, btnRect.Height), flags)
            Dim iconSize As Single = 13.0F
            Dim gap As Integer = If(icon <> UiIconKind.None, 6, 0)
            Dim totalW As Integer = measured.Width + If(icon <> UiIconKind.None, CInt(iconSize) + gap, 0)
            Dim startX As Integer = btnRect.X + Math.Max(8, (btnRect.Width - totalW) \ 2)

            If icon <> UiIconKind.None Then
                DrawVectorIcon(g, icon, New RectangleF(startX, btnRect.Y + (btnRect.Height - iconSize) / 2.0F, iconSize, iconSize), fg, 1.6F)
                startX += CInt(iconSize) + gap
            End If

            Dim textRect As New Rectangle(startX, btnRect.Y, btnRect.Right - startX - 6, btnRect.Height)
            TextRenderer.DrawText(g, text, btnFont, textRect, fg, flags)
            btnFont.Dispose()
            e.Handled = True
        End Sub

        ' =====================================================================
        ' 5. Reusable Soft Icon Badge + Pill Helper
        ' =====================================================================

        Public Sub DrawSoftIconBadge(g As Graphics, rect As Rectangle, icon As UiIconKind, iconColor As Color, badgeBg As Color, Optional radius As Integer = 8)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Using path As GraphicsPath = ModTheme.CreateRoundedPath(rect, radius)
                Using bgBrush As New SolidBrush(badgeBg)
                    g.FillPath(bgBrush, path)
                End Using
            End Using

            Dim iconSize As Single = Math.Min(rect.Width, rect.Height) * 0.52F
            Dim iconRect As New RectangleF(
                rect.X + (rect.Width - iconSize) / 2.0F,
                rect.Y + (rect.Height - iconSize) / 2.0F,
                iconSize,
                iconSize)
            DrawVectorIcon(g, icon, iconRect, iconColor, 1.75F)
        End Sub

        Public Sub DrawPillBadge(g As Graphics, rect As Rectangle, text As String, fg As Color, bg As Color, borderCol As Color, font As Font, Optional showDot As Boolean = True)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            Using path As GraphicsPath = ModTheme.CreateRoundedPath(rect, rect.Height \ 2)
                Using brush As New SolidBrush(bg)
                    g.FillPath(brush, path)
                End Using
                If borderCol <> Color.Transparent Then
                    Using pen As New Pen(borderCol, 1.0F)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using

            Dim x As Integer = rect.X + 10
            If showDot Then
                Using dotBrush As New SolidBrush(fg)
                    g.FillEllipse(dotBrush, x, rect.Y + (rect.Height - 6) \ 2, 6, 6)
                End Using
                x += 11
            End If

            Dim textRect As New Rectangle(x, rect.Y, rect.Right - x - 8, rect.Height)
            TextRenderer.DrawText(g, text, font, textRect, fg, TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix)
        End Sub

        ' =====================================================================
        ' 6. Custom GDI+ Participation Donut Ring Card (Admin Dashboard)
        ' =====================================================================

        Public Class ProdiDonutCard
            Inherits Panel

            Public Property KodeProdi As String = ""
            Public Property NamaProdi As String = ""
            Public Property SudahCount As Integer = 0
            Public Property BelumCount As Integer = 0

            Public Sub New(kode As String, nama As String)
                Me.KodeProdi = kode
                Me.NamaProdi = nama
                Me.BackColor = ModTheme.ColorCardBg
                Me.DoubleBuffered = True
                Me.ResizeRedraw = True
            End Sub

            Public Sub SetData(sudah As Integer, belum As Integer)
                Me.SudahCount = Math.Max(0, sudah)
                Me.BelumCount = Math.Max(0, belum)
                Me.Invalidate()
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.PixelOffsetMode = PixelOffsetMode.HighQuality

                Dim parentBg As Color = If(Me.Parent IsNot Nothing AndAlso Me.Parent.BackColor <> Color.Transparent, Me.Parent.BackColor, ModTheme.ColorContentBg)
                Using clearBrush As New SolidBrush(parentBg)
                    g.FillRectangle(clearBrush, Me.ClientRectangle)
                End Using

                Dim cardRect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
                Using cardPath As GraphicsPath = ModTheme.CreateRoundedPath(cardRect, ModTheme.RadiusCard)
                    Using cardBrush As New SolidBrush(ModTheme.ColorCardBg)
                        g.FillPath(cardBrush, cardPath)
                    End Using
                    Using borderPen As New Pen(ModTheme.ColorBorder, 1.0F)
                        g.DrawPath(borderPen, cardPath)
                    End Using
                End Using

                ' Header: Prodi name + D4 badge
                Using titleFont As Font = ModTheme.GetUiFont(9.5F, FontStyle.Bold)
                    Using subFont As Font = ModTheme.GetUiFont(7.75F, FontStyle.Regular)
                        TextRenderer.DrawText(g, NamaProdi, titleFont, New Rectangle(14, 12, Me.Width - 28, 20), ModTheme.ColorTextPrimary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
                        Dim total As Integer = SudahCount + BelumCount
                        Dim subText As String = If(total > 0, $"{total} Mahasiswa terdaftar", "Belum ada data")
                        TextRenderer.DrawText(g, subText, subFont, New Rectangle(14, 31, Me.Width - 28, 16), ModTheme.ColorTextSecondary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
                    End Using
                End Using

                ' Donut ring geometry
                Dim totalMhs As Integer = SudahCount + BelumCount
                Dim pct As Double = If(totalMhs > 0, (SudahCount / CDbl(totalMhs)) * 100.0, 0.0)
                Dim pctInt As Integer = CInt(Math.Round(pct))

                Dim ringAreaTop As Integer = 52
                Dim ringAreaBottom As Integer = Me.Height - 40
                Dim availH As Integer = Math.Max(64, ringAreaBottom - ringAreaTop)
                Dim diameter As Integer = Math.Min(110, Math.Min(Me.Width - 48, availH - 8))
                Dim ringX As Single = (Me.Width - diameter) / 2.0F
                Dim ringY As Single = ringAreaTop + (availH - diameter) / 2.0F
                Dim ringRect As New RectangleF(ringX, ringY, diameter, diameter)
                Dim strokeW As Single = Math.Max(8.0F, diameter * 0.12F)

                Using trackPen As New Pen(ModTheme.ColorRowBorder, strokeW)
                    g.DrawEllipse(trackPen, ringRect)
                End Using

                If totalMhs > 0 Then
                    Dim sweepSudah As Single = CSng((SudahCount / CDbl(totalMhs)) * 360.0)
                    If BelumCount > 0 AndAlso SudahCount > 0 Then
                        Using belumPen As New Pen(ModTheme.ColorDangerSoftHover, strokeW)
                            g.DrawArc(belumPen, ringRect, -90.0F + sweepSudah, 360.0F - sweepSudah)
                        End Using
                    ElseIf BelumCount > 0 AndAlso SudahCount = 0 Then
                        Using belumPen As New Pen(ModTheme.ColorDangerSoftHover, strokeW)
                            g.DrawEllipse(belumPen, ringRect)
                        End Using
                    End If

                    If SudahCount > 0 Then
                        Using sudahPen As New Pen(ModTheme.ColorPrimary, strokeW) With {
                            .StartCap = LineCap.Round,
                            .EndCap = LineCap.Round
                        }
                            g.DrawArc(sudahPen, ringRect, -90.0F, Math.Max(4.0F, sweepSudah))
                        End Using
                    End If
                End If

                ' Center percentage in Mono font
                Using pctFont As Font = ModTheme.GetMonoFont(13.5F, FontStyle.Bold)
                    Dim centerRect As New Rectangle(CInt(ringX), CInt(ringY), diameter, diameter)
                    TextRenderer.DrawText(g, pctInt.ToString() & "%", pctFont, centerRect, ModTheme.ColorTextPrimary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                End Using

                ' Footer legend: Sudah vs Belum
                Dim footY As Integer = Me.Height - 32
                Using divPen As New Pen(ModTheme.ColorRowBorder, 1.0F)
                    g.DrawLine(divPen, 14, footY - 4, Me.Width - 14, footY - 4)
                End Using

                Using legFont As Font = ModTheme.GetUiFont(8.0F, FontStyle.Bold)
                    Dim halfW As Integer = (Me.Width - 28) \ 2
                    Using tealBrush As New SolidBrush(ModTheme.ColorPrimary)
                        g.FillEllipse(tealBrush, 14, footY + 7, 7, 7)
                    End Using
                    TextRenderer.DrawText(g, $"Sudah: {SudahCount}", legFont, New Rectangle(25, footY, halfW - 10, 22), ModTheme.ColorTextBody, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)

                    Dim rightX As Integer = 14 + halfW
                    Using redBrush As New SolidBrush(ModTheme.ColorDanger)
                        g.FillEllipse(redBrush, rightX, footY + 7, 7, 7)
                    End Using
                    TextRenderer.DrawText(g, $"Belum: {BelumCount}", legFont, New Rectangle(rightX + 11, footY, halfW - 10, 22), ModTheme.ColorTextSecondary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
                End Using
            End Sub
        End Class

        ' =====================================================================
        ' 7. Custom GDI+ Competency Progress Meter (HalamanDosen)
        ' =====================================================================

        Public Class CompetencyMeterRow
            Inherits Panel

            Public Property CompetencyName As String = ""
            Public Property ScoreValue As Double = 0.0

            Public Sub New(name As String)
                Me.CompetencyName = name
                Me.BackColor = ModTheme.ColorCardBg
                Me.DoubleBuffered = True
                Me.ResizeRedraw = True
                Me.Height = 62
            End Sub

            Public Sub SetScore(score As Double)
                Me.ScoreValue = Math.Max(0.0, Math.Min(100.0, score))
                Me.Invalidate()
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.PixelOffsetMode = PixelOffsetMode.HighQuality

                Using clearBrush As New SolidBrush(ModTheme.ColorCardBg)
                    g.FillRectangle(clearBrush, Me.ClientRectangle)
                End Using

                ' Top row: Label left + Mono score right
                Using lblFont As Font = ModTheme.GetUiFont(9.25F, FontStyle.Bold)
                    TextRenderer.DrawText(g, CompetencyName, lblFont, New Rectangle(0, 4, Me.Width - 100, 22), ModTheme.ColorTextBody, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
                End Using

                Using valFont As Font = ModTheme.GetMonoFont(10.0F, FontStyle.Bold)
                    TextRenderer.DrawText(g, ScoreValue.ToString("0.00"), valFont, New Rectangle(Me.Width - 100, 3, 100, 24), ModTheme.ColorTextPrimary, TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
                End Using

                ' Track bar (rounded capsule)
                Dim trackY As Integer = 34
                Dim trackH As Integer = 10
                Dim trackRect As New Rectangle(0, trackY, Math.Max(10, Me.Width - 1), trackH)
                Using trackPath As GraphicsPath = ModTheme.CreateRoundedPath(trackRect, trackH \ 2)
                    Using trackBrush As New SolidBrush(ModTheme.ColorRowBorder)
                        g.FillPath(trackBrush, trackPath)
                    End Using
                End Using

                ' Fill bar
                If ScoreValue > 0.0 Then
                    Dim fillW As Integer = Math.Max(trackH, CInt(Math.Round((ScoreValue / 100.0) * trackRect.Width)))
                    Dim fillRect As New Rectangle(0, trackY, Math.Min(trackRect.Width, fillW), trackH)
                    Using fillPath As GraphicsPath = ModTheme.CreateRoundedPath(fillRect, trackH \ 2)
                        Using fillBrush As New SolidBrush(ModTheme.ColorPrimary)
                            g.FillPath(fillBrush, fillPath)
                        End Using
                    End Using
                End If
            End Sub
        End Class

    End Module
End Namespace
