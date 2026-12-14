Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO
Imports System.Reflection
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace Helpers
    ''' <summary>
    ''' Explicit editorial font weights mapped to bundled Inter static TrueType files.
    ''' </summary>
    Public Enum EditorialFontWeight
        Regular = 400
        Medium = 500
        SemiBold = 600
        Bold = 700
    End Enum

    ''' <summary>
    ''' Centralizes Heaven's Brew visual design tokens, bundled Inter + Playfair Display typography,
    ''' spacing constants, WinForms control styling, and non-locking image helpers.
    ''' </summary>
    Public NotInheritable Class ThemeHelper
        Private Sub New()
        End Sub

        Private Const FR_PRIVATE As UInteger = &H10UI

        <DllImport("gdi32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function AddFontResourceEx(lpszFilename As String, fl As UInteger, pdv As IntPtr) As Integer
        End Function

        <DllImport("gdi32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
        Private Shared Function RemoveFontResourceEx(lpFileName As String, fl As UInteger, pdv As IntPtr) As Boolean
        End Function

        ' Official brand palette (approx. 85% white/neutral, 12% dark ink, 3% red accent)
        Public Shared ReadOnly AccentRed As Color = ColorTranslator.FromHtml("#FE2E4B")
        Public Shared ReadOnly AccentRedSoft As Color = ColorTranslator.FromHtml("#FFF2F4")
        Public Shared ReadOnly PrimaryBlack As Color = ColorTranslator.FromHtml("#0F0E0E")
        Public Shared ReadOnly SecondaryBlack As Color = ColorTranslator.FromHtml("#161316")
        Public Shared ReadOnly SecondaryText As Color = ColorTranslator.FromHtml("#4B4A4B")
        Public Shared ReadOnly MutedText As Color = ColorTranslator.FromHtml("#666466") ' >= 5.5:1 on white (WCAG AA)
        Public Shared ReadOnly White As Color = ColorTranslator.FromHtml("#FFFFFF")

        ' Restrained neutral surfaces, interaction tokens, and hairlines
        Public Shared ReadOnly SurfaceBackground As Color = ColorTranslator.FromHtml("#F5F5F5")
        Public Shared ReadOnly SubtlePanel As Color = ColorTranslator.FromHtml("#FAFAFA")
        Public Shared ReadOnly InteractionGray As Color = ColorTranslator.FromHtml("#F0F0F0")
        Public Shared ReadOnly BorderGray As Color = ColorTranslator.FromHtml("#E8E8E8")
        Public Shared ReadOnly ControlBorder As Color = ColorTranslator.FromHtml("#D6D6D6")
        Public Shared ReadOnly RowRuleGray As Color = ColorTranslator.FromHtml("#F1F1F1")
        Public Shared ReadOnly HoverBackground As Color = InteractionGray
        Public Shared ReadOnly SelectedRowBackground As Color = ColorTranslator.FromHtml("#F4F4F4")
        Public Shared ReadOnly DisabledBackground As Color = ColorTranslator.FromHtml("#EAEAEA")
        Public Shared ReadOnly DisabledText As Color = ColorTranslator.FromHtml("#9A989A")
        Public Shared ReadOnly SuccessGreen As Color = ColorTranslator.FromHtml("#166534")
        Public Shared ReadOnly SuccessSoft As Color = ColorTranslator.FromHtml("#ECFDF3")

        ' Spacing and corner radius scale (pixels)
        Public Const Space4 As Integer = 4
        Public Const Space8 As Integer = 8
        Public Const Space12 As Integer = 12
        Public Const Space16 As Integer = 16
        Public Const Space24 As Integer = 24
        Public Const Space32 As Integer = 32
        Public Const ButtonCornerRadius As Integer = 4

        Private NotInheritable Class RoundedButtonState
            Public DefaultFill As Color
            Public HoverFill As Color
            Public TextColor As Color
            Public HoverTextColor As Color
            Public BorderColor As Color?
            Public HoverBorderColor As Color?
            Public Radius As Integer = ButtonCornerRadius
            Public IsHovered As Boolean = False
            Public HandlersWired As Boolean = False
        End Class

        Private Shared ReadOnly _roundedButtons As New ConditionalWeakTable(Of Button, RoundedButtonState)()

        Private Shared ReadOnly _fontSync As New Object()
        Private Shared _fontsInitialized As Boolean = False
        Private Shared _privateFonts As PrivateFontCollection = Nothing
        Private Shared ReadOnly _registeredGdiPaths As New List(Of String)()

        Private Shared _interRegularFamily As FontFamily = Nothing
        Private Shared _interMediumFamily As FontFamily = Nothing
        Private Shared _interSemiBoldFamily As FontFamily = Nothing
        Private Shared _playfairFamily As FontFamily = Nothing

        Private Shared _fallbackRegularFamily As String = "Segoe UI"
        Private Shared _fallbackSemiboldFamily As String = "Segoe UI Semibold"
        Private Shared _fallbackSerifFamily As String = "Georgia"

        Private Shared Function IsDesignTime() As Boolean
            Return LicenseManager.UsageMode = LicenseUsageMode.Designtime
        End Function

        ''' <summary>
        ''' Loads bundled Inter (400/500/600/700) and Playfair Display Italic static TrueType files
        ''' into both PrivateFontCollection (GDI+) and process-private GDI (AddFontResourceEx FR_PRIVATE)
        ''' so every native WinForms control renders them without manual OS installation.
        ''' </summary>
        Public Shared Sub InitializeFonts()
            If _fontsInitialized Then
                Return
            End If

            SyncLock _fontSync
                If _fontsInitialized Then
                    Return
                End If

                ResolveFallbackFamilies()

                ' Keep Visual Studio Designer safe: never lock or register external TTFs at design time.
                If Not IsDesignTime() Then
                    LoadBundledFonts()
                    AddHandler Application.ApplicationExit, AddressOf OnApplicationExit
                End If

                _fontsInitialized = True
            End SyncLock
        End Sub

        Private Shared Sub ResolveFallbackFamilies()
            Dim hasSegoeUI As Boolean = False
            Dim hasSegoeUISemibold As Boolean = False
            Dim hasGeorgia As Boolean = False

            Try
                Using installed As New InstalledFontCollection()
                    For Each family As FontFamily In installed.Families
                        If String.Equals(family.Name, "Segoe UI", StringComparison.OrdinalIgnoreCase) Then
                            hasSegoeUI = True
                        ElseIf String.Equals(family.Name, "Segoe UI Semibold", StringComparison.OrdinalIgnoreCase) Then
                            hasSegoeUISemibold = True
                        ElseIf String.Equals(family.Name, "Georgia", StringComparison.OrdinalIgnoreCase) Then
                            hasGeorgia = True
                        End If
                    Next
                End Using
            Catch
                ' Keep safe defaults if font enumeration fails.
            End Try

            If hasSegoeUI Then
                _fallbackRegularFamily = "Segoe UI"
                _fallbackSemiboldFamily = If(hasSegoeUISemibold, "Segoe UI Semibold", "Segoe UI")
            Else
                _fallbackRegularFamily = "Arial"
                _fallbackSemiboldFamily = "Arial"
            End If

            _fallbackSerifFamily = If(hasGeorgia, "Georgia", _fallbackRegularFamily)
        End Sub

        Private Shared Sub LoadBundledFonts()
            Dim fontFiles As String() = {
                "Resources\Fonts\Inter-Regular.ttf",
                "Resources\Fonts\Inter-Medium.ttf",
                "Resources\Fonts\Inter-SemiBold.ttf",
                "Resources\Fonts\Inter-Bold.ttf",
                "Resources\Fonts\PlayfairDisplay-Italic.ttf"
            }

            Dim pfc As New PrivateFontCollection()
            Dim loadedAny As Boolean = False

            For Each relativePath As String In fontFiles
                Dim fullPath As String = ResolveAssetPath(relativePath, String.Empty)
                If String.IsNullOrEmpty(fullPath) OrElse Not File.Exists(fullPath) Then
                    Continue For
                End If

                Try
                    pfc.AddFontFile(fullPath)
                    loadedAny = True
                Catch
                    ' Ignore individual corrupted or unreadable font file and fall back cleanly.
                End Try

                Try
                    If AddFontResourceEx(fullPath, FR_PRIVATE, IntPtr.Zero) > 0 Then
                        _registeredGdiPaths.Add(fullPath)
                    End If
                Catch
                    ' GDI+ PrivateFontCollection remains available even if P/Invoke fails.
                End Try
            Next

            If Not loadedAny Then
                pfc.Dispose()
                Return
            End If

            _privateFonts = pfc
            For Each fam As FontFamily In _privateFonts.Families
                If String.Equals(fam.Name, "Inter", StringComparison.OrdinalIgnoreCase) Then
                    _interRegularFamily = fam
                ElseIf String.Equals(fam.Name, "Inter Medium", StringComparison.OrdinalIgnoreCase) Then
                    _interMediumFamily = fam
                ElseIf String.Equals(fam.Name, "Inter SemiBold", StringComparison.OrdinalIgnoreCase) Then
                    _interSemiBoldFamily = fam
                ElseIf String.Equals(fam.Name, "Playfair Display", StringComparison.OrdinalIgnoreCase) Then
                    _playfairFamily = fam
                End If
            Next
        End Sub

        Private Shared Sub OnApplicationExit(sender As Object, e As EventArgs)
            For Each path As String In _registeredGdiPaths
                Try
                    RemoveFontResourceEx(path, FR_PRIVATE, IntPtr.Zero)
                Catch
                    ' Ignore cleanup errors during process teardown.
                End Try
            Next
            _registeredGdiPaths.Clear()
        End Sub

        Public Shared ReadOnly Property PrimaryFontFamily As String
            Get
                InitializeFonts()
                Return If(_interRegularFamily IsNot Nothing, _interRegularFamily.Name, _fallbackRegularFamily)
            End Get
        End Property

        Public Shared ReadOnly Property TaglineFontFamily As String
            Get
                InitializeFonts()
                Return If(_playfairFamily IsNot Nothing, _playfairFamily.Name, _fallbackSerifFamily)
            End Get
        End Property

        Public Shared ReadOnly Property IsInterLoaded As Boolean
            Get
                InitializeFonts()
                Return _interRegularFamily IsNot Nothing
            End Get
        End Property

        Public Shared ReadOnly Property IsPlayfairLoaded As Boolean
            Get
                InitializeFonts()
                Return _playfairFamily IsNot Nothing
            End Get
        End Property

        ''' <summary>
        ''' Creates an Inter font at the requested editorial weight (400/500/600/700),
        ''' falling back seamlessly to Segoe UI if bundled fonts are unavailable.
        ''' </summary>
        Public Shared Function CreateWeightFont(sizePt As Single, weight As EditorialFontWeight) As Font
            InitializeFonts()

            Select Case weight
                Case EditorialFontWeight.Bold
                    If _interRegularFamily IsNot Nothing Then
                        Return New Font(_interRegularFamily, sizePt, FontStyle.Bold, GraphicsUnit.Point)
                    End If
                    Return New Font(_fallbackRegularFamily, sizePt, FontStyle.Bold, GraphicsUnit.Point)

                Case EditorialFontWeight.SemiBold
                    If _interSemiBoldFamily IsNot Nothing Then
                        Return New Font(_interSemiBoldFamily, sizePt, FontStyle.Regular, GraphicsUnit.Point)
                    End If
                    If String.Equals(_fallbackSemiboldFamily, _fallbackRegularFamily, StringComparison.OrdinalIgnoreCase) Then
                        Return New Font(_fallbackRegularFamily, sizePt, FontStyle.Bold, GraphicsUnit.Point)
                    End If
                    Return New Font(_fallbackSemiboldFamily, sizePt, FontStyle.Regular, GraphicsUnit.Point)

                Case EditorialFontWeight.Medium
                    If _interMediumFamily IsNot Nothing Then
                        Return New Font(_interMediumFamily, sizePt, FontStyle.Regular, GraphicsUnit.Point)
                    End If
                    Return New Font(_fallbackRegularFamily, sizePt, FontStyle.Regular, GraphicsUnit.Point)

                Case Else
                    If _interRegularFamily IsNot Nothing Then
                        Return New Font(_interRegularFamily, sizePt, FontStyle.Regular, GraphicsUnit.Point)
                    End If
                    Return New Font(_fallbackRegularFamily, sizePt, FontStyle.Regular, GraphicsUnit.Point)
            End Select
        End Function

        Public Shared Function CreateFont(sizePt As Single, Optional semibold As Boolean = False, Optional bold As Boolean = False) As Font
            If bold Then
                Return CreateWeightFont(sizePt, EditorialFontWeight.Bold)
            End If
            If semibold Then
                Return CreateWeightFont(sizePt, EditorialFontWeight.SemiBold)
            End If
            Return CreateWeightFont(sizePt, EditorialFontWeight.Regular)
        End Function

        Public Shared Function CreateMediumFont(sizePt As Single) As Font
            Return CreateWeightFont(sizePt, EditorialFontWeight.Medium)
        End Function

        ''' <summary>
        ''' Playfair Display Italic, reserved exclusively for the official cafe tagline:
        ''' "Thy Coffee Come, Thy Will Be Done."
        ''' </summary>
        Public Shared Function CreateTaglineFont(Optional sizePt As Single = 8.75F) As Font
            InitializeFonts()
            If _playfairFamily IsNot Nothing Then
                Return New Font(_playfairFamily, sizePt, FontStyle.Italic, GraphicsUnit.Point)
            End If
            Return New Font(_fallbackSerifFamily, sizePt, FontStyle.Italic, GraphicsUnit.Point)
        End Function

        Public Shared Function CreateBrandFont() As Font
            Return CreateWeightFont(13.0F, EditorialFontWeight.SemiBold)
        End Function

        Public Shared Function CreatePageTitleFont() As Font
            Return CreateWeightFont(15.0F, EditorialFontWeight.SemiBold)
        End Function

        Public Shared Function CreateSectionHeadingFont() As Font
            Return CreateWeightFont(11.0F, EditorialFontWeight.SemiBold)
        End Function

        Public Shared Function CreateBodyFont() As Font
            Return CreateWeightFont(9.25F, EditorialFontWeight.Regular)
        End Function

        Public Shared Function CreateBodyMediumFont() As Font
            Return CreateWeightFont(9.25F, EditorialFontWeight.Medium)
        End Function

        Public Shared Function CreateBodySemiboldFont() As Font
            Return CreateWeightFont(9.25F, EditorialFontWeight.SemiBold)
        End Function

        Public Shared Function CreateSecondaryFont() As Font
            Return CreateWeightFont(8.25F, EditorialFontWeight.Regular)
        End Function

        Public Shared Function CreateSmallMediumFont() As Font
            Return CreateWeightFont(8.25F, EditorialFontWeight.Medium)
        End Function

        Public Shared Function CreateSmallSemiboldFont() As Font
            Return CreateWeightFont(8.25F, EditorialFontWeight.SemiBold)
        End Function

        Public Shared Function CreateSummaryValueFont() As Font
            Return CreateWeightFont(19.0F, EditorialFontWeight.SemiBold)
        End Function

        Public Shared Function CreateLeadMetricFont() As Font
            Return CreateWeightFont(22.0F, EditorialFontWeight.Bold)
        End Function

        Public Shared Function CreateReceiptMonoFont(Optional sizePt As Single = 9.25F) As Font
            Return New Font("Consolas", sizePt, FontStyle.Regular, GraphicsUnit.Point)
        End Function

        ''' <summary>
        ''' Enables double buffering on Panel/FlowLayoutPanel/DataGridView to prevent flicker.
        ''' </summary>
        Public Shared Sub EnableDoubleBuffering(ctrl As Control)
            If ctrl Is Nothing Then
                Return
            End If
            Try
                Dim prop As PropertyInfo = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
                If prop IsNot Nothing Then
                    prop.SetValue(ctrl, True, Nothing)
                End If
            Catch
                ' Safe fallback when reflection is unavailable.
            End Try
        End Sub

        ''' <summary>
        ''' Centralizes consistent 4px rounded corner rendering for any native WinForms Button
        ''' without jagged Region clipping or duplicate Paint handlers.
        ''' </summary>
        Public Shared Sub ApplyRoundedButtonStyle(
            btn As Button,
            defaultFill As Color,
            hoverFill As Color,
            textColor As Color,
            Optional borderColor As Color? = Nothing,
            Optional hoverTextColor As Color? = Nothing,
            Optional hoverBorderColor As Color? = Nothing,
            Optional radius As Integer = ButtonCornerRadius)

            If btn Is Nothing Then
                Return
            End If

            Dim state As RoundedButtonState = _roundedButtons.GetOrCreateValue(btn)
            state.DefaultFill = defaultFill
            state.HoverFill = hoverFill
            state.TextColor = textColor
            state.HoverTextColor = If(hoverTextColor.HasValue, hoverTextColor.Value, textColor)
            state.BorderColor = borderColor
            state.HoverBorderColor = If(hoverBorderColor.HasValue, hoverBorderColor, borderColor)
            state.Radius = radius

            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent
            btn.BackColor = defaultFill
            btn.ForeColor = textColor
            btn.Cursor = Cursors.Hand
            btn.UseVisualStyleBackColor = False

            If Not state.HandlersWired Then
                state.HandlersWired = True
                AddHandler btn.MouseEnter, AddressOf OnRoundedButtonMouseEnter
                AddHandler btn.MouseLeave, AddressOf OnRoundedButtonMouseLeave
                AddHandler btn.Paint, AddressOf OnRoundedButtonPaint
            End If

            btn.Invalidate()
        End Sub

        Private Shared Sub OnRoundedButtonMouseEnter(sender As Object, e As EventArgs)
            Dim btn As Button = TryCast(sender, Button)
            Dim state As RoundedButtonState = Nothing
            If btn IsNot Nothing AndAlso _roundedButtons.TryGetValue(btn, state) Then
                state.IsHovered = True
                btn.Invalidate()
            End If
        End Sub

        Private Shared Sub OnRoundedButtonMouseLeave(sender As Object, e As EventArgs)
            Dim btn As Button = TryCast(sender, Button)
            Dim state As RoundedButtonState = Nothing
            If btn IsNot Nothing AndAlso _roundedButtons.TryGetValue(btn, state) Then
                state.IsHovered = False
                btn.Invalidate()
            End If
        End Sub

        Private Shared Sub OnRoundedButtonPaint(sender As Object, e As PaintEventArgs)
            Dim btn As Button = TryCast(sender, Button)
            Dim state As RoundedButtonState = Nothing
            If btn Is Nothing OrElse Not _roundedButtons.TryGetValue(btn, state) Then
                Return
            End If

            Dim g As Graphics = e.Graphics
            Dim parentBg As Color = If(btn.Parent IsNot Nothing, btn.Parent.BackColor, White)
            g.Clear(parentBg)

            Dim fillColor As Color
            Dim activeBorder As Color?
            Dim foreColor As Color

            If Not btn.Enabled Then
                fillColor = DisabledBackground
                activeBorder = If(state.BorderColor.HasValue, BorderGray, CType(Nothing, Color?))
                foreColor = DisabledText
            ElseIf state.IsHovered Then
                fillColor = state.HoverFill
                activeBorder = state.HoverBorderColor
                foreColor = state.HoverTextColor
            Else
                fillColor = state.DefaultFill
                activeBorder = state.BorderColor
                foreColor = state.TextColor
            End If

            DrawRoundedSurface(g, btn.ClientRectangle, state.Radius, fillColor, activeBorder, 1.0F)

            If Not String.IsNullOrEmpty(btn.Text) Then
                Dim textRect As New Rectangle(
                    btn.Padding.Left,
                    btn.Padding.Top,
                    Math.Max(1, btn.Width - btn.Padding.Horizontal),
                    Math.Max(1, btn.Height - btn.Padding.Vertical))
                TextRenderer.DrawText(
                    g,
                    btn.Text,
                    btn.Font,
                    textRect,
                    foreColor,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            End If
        End Sub

        ''' <summary>
        ''' Applies Primary Black 4px-rounded styling to the single primary action on a screen or dialog.
        ''' </summary>
        Public Shared Sub StylePrimaryButton(btn As Button)
            btn.Font = CreateWeightFont(9.25F, EditorialFontWeight.SemiBold)
            ApplyRoundedButtonStyle(btn, PrimaryBlack, SecondaryBlack, White)
        End Sub

        ''' <summary>
        ''' Applies quiet outlined 4px-rounded styling to secondary actions (Medium 500 weight, #F0F0F0 hover).
        ''' </summary>
        Public Shared Sub StyleSecondaryButton(btn As Button)
            btn.Font = CreateWeightFont(9.0F, EditorialFontWeight.Medium)
            ApplyRoundedButtonStyle(btn, White, InteractionGray, PrimaryBlack, borderColor:=BorderGray)
        End Sub

        ''' <summary>
        ''' Applies borderless 4px-rounded ghost styling to understated utility actions.
        ''' </summary>
        Public Shared Sub StyleGhostButton(btn As Button, Optional dangerHover As Boolean = False)
            btn.Font = CreateWeightFont(8.75F, EditorialFontWeight.Regular)
            Dim baseBg As Color = If(btn.Parent IsNot Nothing, btn.Parent.BackColor, White)
            ApplyRoundedButtonStyle(
                btn,
                baseBg,
                If(dangerHover, AccentRedSoft, InteractionGray),
                SecondaryText,
                hoverTextColor:=If(dangerHover, AccentRed, PrimaryBlack))
        End Sub

        ''' <summary>
        ''' Applies restrained Accent Red outlined 4px-rounded styling for destructive actions.
        ''' </summary>
        Public Shared Sub StyleDangerButton(btn As Button)
            btn.Font = CreateWeightFont(9.0F, EditorialFontWeight.Medium)
            ApplyRoundedButtonStyle(btn, White, AccentRedSoft, AccentRed, borderColor:=ColorTranslator.FromHtml("#F5B7C0"))
        End Sub

        ''' <summary>
        ''' Applies editorial styling to native Windows Forms DataGridView:
        ''' pure white rows, no zebra striping, quiet Inter Medium headers with hairline rule, soft selection.
        ''' </summary>
        Public Shared Sub StyleDataGridView(dgv As DataGridView)
            EnableDoubleBuffering(dgv)
            dgv.BackgroundColor = White
            dgv.BorderStyle = BorderStyle.None
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            dgv.GridColor = RowRuleGray
            dgv.EnableHeadersVisualStyles = False
            dgv.RowHeadersVisible = False
            dgv.AllowUserToAddRows = False
            dgv.AllowUserToDeleteRows = False
            dgv.AllowUserToResizeRows = False
            dgv.MultiSelect = False
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgv.ReadOnly = True
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            dgv.ColumnHeadersHeight = 38
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            dgv.ColumnHeadersDefaultCellStyle.BackColor = White
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = MutedText
            dgv.ColumnHeadersDefaultCellStyle.Font = CreateWeightFont(8.25F, EditorialFontWeight.Medium)
            dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(10, 0, 10, 0)
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = White
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = MutedText

            dgv.RowTemplate.Height = 42
            dgv.DefaultCellStyle.BackColor = White
            dgv.DefaultCellStyle.ForeColor = PrimaryBlack
            dgv.DefaultCellStyle.Font = CreateWeightFont(9.0F, EditorialFontWeight.Regular)
            dgv.DefaultCellStyle.Padding = New Padding(10, 0, 10, 0)
            dgv.DefaultCellStyle.SelectionBackColor = SelectedRowBackground
            dgv.DefaultCellStyle.SelectionForeColor = PrimaryBlack
            dgv.AlternatingRowsDefaultCellStyle.BackColor = White
        End Sub

        ''' <summary>
        ''' Draws a clean 1px border around a Panel with optional focused ink emphasis.
        ''' </summary>
        Public Shared Sub DrawHairlineBorder(g As Graphics, rect As Rectangle, Optional focused As Boolean = False)
            Dim borderColor As Color = If(focused, PrimaryBlack, ControlBorder)
            Using pen As New Pen(borderColor, 1.0F)
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1)
            End Using
        End Sub

        ''' <summary>
        ''' Builds a clean rounded rectangle path with subtle corner radius (0-4 px).
        ''' </summary>
        Public Shared Function CreateRoundedRectPath(rect As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            If radius <= 0 Then
                path.AddRectangle(rect)
                Return path
            End If

            Dim d As Integer = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height))
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function

        ''' <summary>
        ''' Paints a crisp anti-aliased rounded rectangle surface with an optional 1px border.
        ''' </summary>
        Public Shared Sub DrawRoundedSurface(
            g As Graphics,
            rect As Rectangle,
            radius As Integer,
            fillColor As Color,
            Optional borderColor As Color? = Nothing,
            Optional borderWidth As Single = 1.0F)

            Dim prevMode As SmoothingMode = g.SmoothingMode
            g.SmoothingMode = SmoothingMode.AntiAlias
            Try
                Dim drawRect As New Rectangle(rect.X, rect.Y, Math.Max(1, rect.Width - 1), Math.Max(1, rect.Height - 1))
                Using path As GraphicsPath = CreateRoundedRectPath(drawRect, radius)
                    Using fillBrush As New SolidBrush(fillColor)
                        g.FillPath(fillBrush, path)
                    End Using
                    If borderColor.HasValue Then
                        Using pen As New Pen(borderColor.Value, borderWidth)
                            g.DrawPath(pen, path)
                        End Using
                    End If
                End Using
            Finally
                g.SmoothingMode = prevMode
            End Try
        End Sub

        ''' <summary>
        ''' Resolves a relative product or branding asset path against startup directory,
        ''' assembly directory, or LocalAppData.
        ''' </summary>
        Public Shared Function ResolveAssetPath(storedPath As String, appDataRoot As String) As String
            If String.IsNullOrWhiteSpace(storedPath) Then
                Return String.Empty
            End If

            If Path.IsPathRooted(storedPath) Then
                Return If(File.Exists(storedPath), storedPath, String.Empty)
            End If

            Dim appDataCandidate As String = If(String.IsNullOrWhiteSpace(appDataRoot), String.Empty, Path.Combine(appDataRoot, storedPath))
            If appDataCandidate.Length > 0 AndAlso File.Exists(appDataCandidate) Then
                Return appDataCandidate
            End If

            Dim startupCandidate As String = Path.Combine(Application.StartupPath, storedPath)
            If File.Exists(startupCandidate) Then
                Return startupCandidate
            End If

            Dim asmDir As String = Path.GetDirectoryName(GetType(ThemeHelper).Assembly.Location)
            If Not String.IsNullOrEmpty(asmDir) Then
                Dim asmCandidate As String = Path.Combine(asmDir, storedPath)
                If File.Exists(asmCandidate) Then
                    Return asmCandidate
                End If
            End If

            Return String.Empty
        End Function

        ''' <summary>
        ''' Loads an image into memory without locking the underlying file on disk.
        ''' </summary>
        Public Shared Function LoadImageUnlocked(storedPath As String, appDataRoot As String) As Bitmap
            Dim fullPath As String = ResolveAssetPath(storedPath, appDataRoot)
            If String.IsNullOrEmpty(fullPath) Then
                Return Nothing
            End If

            Try
                Dim bytes As Byte() = File.ReadAllBytes(fullPath)
                Using ms As New MemoryStream(bytes)
                    Using tempImg As Image = Image.FromStream(ms)
                        Return New Bitmap(tempImg)
                    End Using
                End Using
            Catch
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Loads and tints a monochromatic icon PNG to the desired size and color.
        ''' </summary>
        Public Shared Function LoadTintedIcon(relativePath As String, sizePx As Integer, tintColor As Color) As Bitmap
            Using raw As Bitmap = LoadImageUnlocked(relativePath, String.Empty)
                If raw Is Nothing Then
                    Return Nothing
                End If

                Dim scaled As New Bitmap(sizePx, sizePx)
                Using g As Graphics = Graphics.FromImage(scaled)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.SmoothingMode = SmoothingMode.AntiAlias
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality
                    g.DrawImage(raw, 0, 0, sizePx, sizePx)
                End Using

                For y As Integer = 0 To scaled.Height - 1
                    For x As Integer = 0 To scaled.Width - 1
                        Dim px As Color = scaled.GetPixel(x, y)
                        If px.A > 0 Then
                            scaled.SetPixel(x, y, Color.FromArgb(px.A, tintColor.R, tintColor.G, tintColor.B))
                        End If
                    Next
                Next

                Return scaled
            End Using
        End Function

        ''' <summary>
        ''' Draws a clean minimalist category placeholder when a product image is missing or not provided.
        ''' </summary>
        Public Shared Function CreateCategoryPlaceholder(category As String, width As Integer, height As Integer) As Bitmap
            Dim w As Integer = Math.Max(48, width)
            Dim h As Integer = Math.Max(48, height)
            Dim bmp As New Bitmap(w, h)

            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                g.Clear(SurfaceBackground)

                Dim badgeText As String = "HB"
                Select Case If(category, String.Empty).Trim().ToLowerInvariant()
                    Case "coffee"
                        badgeText = "Coffee"
                    Case "non-coffee"
                        badgeText = "Beverage"
                    Case "pastries"
                        badgeText = "Pastry"
                    Case "food"
                        badgeText = "Food"
                End Select

                Dim circleSize As Integer = CInt(Math.Min(w, h) * 0.36)
                Dim cx As Integer = (w - circleSize) \ 2
                Dim cy As Integer = CInt((h - circleSize) * 0.38)

                Using circleBrush As New SolidBrush(White)
                    g.FillEllipse(circleBrush, cx, cy, circleSize, circleSize)
                End Using

                Using iconPen As New Pen(SecondaryText, 1.8F)
                    Dim cupW As Integer = CInt(circleSize * 0.42)
                    Dim cupH As Integer = CInt(circleSize * 0.42)
                    Dim cupX As Integer = cx + (circleSize - cupW) \ 2
                    Dim cupY As Integer = cy + (circleSize - cupH) \ 2
                    g.DrawRectangle(iconPen, cupX, cupY, cupW, cupH)
                    g.DrawArc(iconPen, cupX + cupW - 2, cupY + 3, 6, Math.Max(6, cupH - 6), -90, 180)
                End Using

                Using labelFont As Font = CreateFont(8.0F, semibold:=False)
                    Using textBrush As New SolidBrush(MutedText)
                        Dim sf As New StringFormat() With {
                            .Alignment = StringAlignment.Center,
                            .LineAlignment = StringAlignment.Center
                        }
                        g.DrawString(badgeText, labelFont, textBrush, New RectangleF(4, cy + circleSize + 6, w - 8, 18), sf)
                    End Using
                End Using
            End Using

            Return bmp
        End Function
    End Class
End Namespace
