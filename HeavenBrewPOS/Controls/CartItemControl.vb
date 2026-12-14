Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models

Namespace Controls
    ''' <summary>
    ''' Compact receipt-style order line with a 3-column centered quantity stepper and subtle remove action.
    ''' </summary>
    Public Class CartItemControl
        Private _productId As String = String.Empty
        Private _isDecreaseHovered As Boolean = False
        Private _isIncreaseHovered As Boolean = False

        Public Event IncreaseClicked(sender As Object, productId As String)
        Public Event DecreaseClicked(sender As Object, productId As String)
        Public Event RemoveClicked(sender As Object, productId As String)

        Public Sub New()
            InitializeComponent()
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)
            If Not Me.DesignMode Then
                ApplyTheme()
            End If
        End Sub

        Public ReadOnly Property ProductID As String
            Get
                Return _productId
            End Get
        End Property

        Public Sub BindCartItem(item As CartItem, appDataRoot As String)
            If item Is Nothing Then
                Return
            End If

            _productId = item.ProductID
            lblName.Text = item.ProductName
            lblUnitPrice.Text = CurrencyHelper.FormatPeso(item.UnitPrice) & " each"
            lblQuantity.Text = item.Quantity.ToString()
            lblLineTotal.Text = CurrencyHelper.FormatPeso(item.LineTotal)

            Dim canIncrease As Boolean = item.Quantity < item.AvailableStock
            btnIncrease.Enabled = canIncrease
            btnIncrease.ForeColor = If(canIncrease, ThemeHelper.PrimaryBlack, ThemeHelper.DisabledText)
            btnIncrease.Cursor = If(canIncrease, Cursors.Hand, Cursors.No)
            btnIncrease.Invalidate()

            DisposeThumbnail()
            Dim loaded As Bitmap = ThemeHelper.LoadImageUnlocked(item.ImagePath, appDataRoot)
            If loaded IsNot Nothing Then
                picThumb.Image = loaded
            Else
                picThumb.Image = ThemeHelper.CreateCategoryPlaceholder(item.Category, 40, 40)
            End If
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.SubtlePanel
            pnlThumb.BackColor = ThemeHelper.White
            picThumb.BackColor = ThemeHelper.White
            pnlStepper.BackColor = ThemeHelper.SubtlePanel
            tlpStepper.BackColor = ThemeHelper.White

            lblName.Font = ThemeHelper.CreateWeightFont(9.0F, EditorialFontWeight.Medium)
            lblUnitPrice.Font = ThemeHelper.CreateWeightFont(8.0F, EditorialFontWeight.Regular)
            lblUnitPrice.ForeColor = ThemeHelper.MutedText
            lblLineTotal.Font = ThemeHelper.CreateWeightFont(9.25F, EditorialFontWeight.SemiBold)
            lblQuantity.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Medium)
            lblQuantity.BackColor = ThemeHelper.White
            lblQuantity.ForeColor = ThemeHelper.PrimaryBlack
            lblQuantity.Padding = Padding.Empty
            lblQuantity.Margin = Padding.Empty
            lblQuantity.TextAlign = ContentAlignment.MiddleCenter

            ConfigureStepperButton(btnDecrease, "Decrease quantity")
            ConfigureStepperButton(btnIncrease, "Increase quantity")

            AddHandler btnDecrease.MouseEnter, Sub(s, ev)
                                                   _isDecreaseHovered = True
                                                   btnDecrease.Invalidate()
                                               End Sub
            AddHandler btnDecrease.MouseLeave, Sub(s, ev)
                                                   _isDecreaseHovered = False
                                                   btnDecrease.Invalidate()
                                               End Sub
            AddHandler btnDecrease.Paint, AddressOf OnDecreaseButtonPaint

            AddHandler btnIncrease.MouseEnter, Sub(s, ev)
                                                   _isIncreaseHovered = True
                                                   btnIncrease.Invalidate()
                                               End Sub
            AddHandler btnIncrease.MouseLeave, Sub(s, ev)
                                                   _isIncreaseHovered = False
                                                   btnIncrease.Invalidate()
                                               End Sub
            AddHandler btnIncrease.Paint, AddressOf OnIncreaseButtonPaint

            btnRemove.Font = ThemeHelper.CreateWeightFont(9.5F, EditorialFontWeight.Regular)
            ThemeHelper.ApplyRoundedButtonStyle(
                btnRemove,
                ThemeHelper.SubtlePanel,
                ThemeHelper.AccentRedSoft,
                ThemeHelper.MutedText,
                hoverTextColor:=ThemeHelper.AccentRed)
        End Sub

        Private Shared Sub ConfigureStepperButton(btn As Button, accessibleName As String)
            btn.Text = String.Empty
            btn.AccessibleName = accessibleName
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = ThemeHelper.InteractionGray
            btn.FlatAppearance.MouseDownBackColor = ThemeHelper.InteractionGray
            btn.BackColor = ThemeHelper.White
            btn.Padding = Padding.Empty
            btn.Margin = Padding.Empty
        End Sub

        Private Sub OnDecreaseButtonPaint(sender As Object, e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.Clear(ThemeHelper.White)
            If _isDecreaseHovered Then
                ThemeHelper.DrawRoundedSurface(g, btnDecrease.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=ThemeHelper.InteractionGray)
            End If

            Dim cx As Single = (btnDecrease.Width - 1) / 2.0F
            Dim cy As Single = (btnDecrease.Height - 1) / 2.0F
            Dim halfArm As Single = 4.0F
            g.SmoothingMode = SmoothingMode.Default
            Using pen As New Pen(ThemeHelper.PrimaryBlack, 1.4F)
                g.DrawLine(pen, cx - halfArm, cy, cx + halfArm, cy)
            End Using

            ' Subtle inner divider separating minus button from centered quantity value
            Using divPen As New Pen(ThemeHelper.BorderGray, 1.0F)
                g.DrawLine(divPen, btnDecrease.Width - 1, 4, btnDecrease.Width - 1, btnDecrease.Height - 5)
            End Using
        End Sub

        Private Sub OnIncreaseButtonPaint(sender As Object, e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.Clear(ThemeHelper.White)
            If btnIncrease.Enabled AndAlso _isIncreaseHovered Then
                ThemeHelper.DrawRoundedSurface(g, btnIncrease.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=ThemeHelper.InteractionGray)
            End If

            Dim iconColor As Color = If(btnIncrease.Enabled, ThemeHelper.PrimaryBlack, ThemeHelper.DisabledText)
            Dim cx As Single = (btnIncrease.Width - 1) / 2.0F
            Dim cy As Single = (btnIncrease.Height - 1) / 2.0F
            Dim halfArm As Single = 4.0F
            g.SmoothingMode = SmoothingMode.Default
            Using pen As New Pen(iconColor, 1.4F)
                g.DrawLine(pen, cx - halfArm, cy, cx + halfArm, cy)
                g.DrawLine(pen, cx, cy - halfArm, cx, cy + halfArm)
            End Using

            ' Subtle inner divider separating centered quantity value from plus button
            Using divPen As New Pen(ThemeHelper.BorderGray, 1.0F)
                g.DrawLine(divPen, 0, 4, 0, btnIncrease.Height - 5)
            End Using
        End Sub

        Private Sub pnlStepper_Paint(sender As Object, e As PaintEventArgs) Handles pnlStepper.Paint
            ThemeHelper.DrawRoundedSurface(e.Graphics, pnlStepper.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=ThemeHelper.White, borderColor:=ThemeHelper.BorderGray, borderWidth:=1.0F)
        End Sub

        Private Sub btnIncrease_Click(sender As Object, e As EventArgs) Handles btnIncrease.Click
            If Not String.IsNullOrEmpty(_productId) Then
                RaiseEvent IncreaseClicked(Me, _productId)
            End If
        End Sub

        Private Sub btnDecrease_Click(sender As Object, e As EventArgs) Handles btnDecrease.Click
            If Not String.IsNullOrEmpty(_productId) Then
                RaiseEvent DecreaseClicked(Me, _productId)
            End If
        End Sub

        Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
            If Not String.IsNullOrEmpty(_productId) Then
                RaiseEvent RemoveClicked(Me, _productId)
            End If
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using pen As New Pen(ThemeHelper.RowRuleGray, 1.0F)
                e.Graphics.DrawLine(pen, 4, Me.Height - 1, Me.Width - 4, Me.Height - 1)
            End Using
        End Sub

        Private Sub DisposeThumbnail()
            If picThumb IsNot Nothing AndAlso picThumb.Image IsNot Nothing Then
                Dim oldImg As Image = picThumb.Image
                picThumb.Image = Nothing
                oldImg.Dispose()
            End If
        End Sub
    End Class
End Namespace
