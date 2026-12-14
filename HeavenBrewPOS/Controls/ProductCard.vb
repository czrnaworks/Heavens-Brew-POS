Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models

Namespace Controls
    ''' <summary>
    ''' Image-first editorial product card inspired by minimalist specialty cafe self-ordering layouts.
    ''' </summary>
    Public Class ProductCard
        Private _product As Product
        Private _isHovered As Boolean = False
        Private _isAddHovered As Boolean = False

        Public Event AddToCartClicked(sender As Object, product As Product)

        Public Sub New()
            InitializeComponent()
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)
            If Not Me.DesignMode Then
                ApplyTheme()
                WireHoverEvents(Me)
            End If
        End Sub

        Public ReadOnly Property BoundProduct As Product
            Get
                Return _product
            End Get
        End Property

        Public Sub BindProduct(product As Product, appDataRoot As String)
            _product = product
            If product Is Nothing Then
                Return
            End If

            lblProductName.Text = product.ProductName
            lblDescription.Text = If(String.IsNullOrWhiteSpace(product.ProductDescription), String.Empty, product.ProductDescription)
            lblDescription.Visible = Not String.IsNullOrWhiteSpace(product.ProductDescription)
            lblPrice.Text = CurrencyHelper.FormatPeso(product.Price)

            ' Position description neatly beneath single-line or two-line product names
            Dim textWidth As Integer = Math.Max(120, Me.Width - 4)
            Dim measured As Size = TextRenderer.MeasureText(
                product.ProductName,
                lblProductName.Font,
                New Size(textWidth, 44),
                TextFormatFlags.WordBreak)

            If measured.Height > 20 Then
                lblProductName.Height = 36
                lblDescription.Top = 192
            Else
                lblProductName.Height = 20
                lblDescription.Top = 176
            End If

            If product.IsOutOfStock Then
                lblStockBadge.Text = "Sold out"
                lblStockBadge.Visible = True
                lblStockBadge.Left = Math.Max(8, pnlImageFrame.Width - lblStockBadge.Width - 8)
                lblStockBadge.BringToFront()

                btnAdd.Enabled = False
                btnAdd.Cursor = Cursors.No
                lblProductName.ForeColor = ThemeHelper.MutedText
                lblDescription.ForeColor = ThemeHelper.DisabledText
                lblPrice.ForeColor = ThemeHelper.MutedText
                Me.Cursor = Cursors.Default
                btnAdd.Invalidate()
            ElseIf product.IsLowStock Then
                lblStockBadge.Text = product.StockQuantity.ToString() & " left"
                lblStockBadge.Visible = True
                lblStockBadge.Left = Math.Max(8, pnlImageFrame.Width - lblStockBadge.Width - 8)
                lblStockBadge.BringToFront()

                btnAdd.Enabled = True
                btnAdd.Cursor = Cursors.Hand
                lblProductName.ForeColor = ThemeHelper.PrimaryBlack
                lblDescription.ForeColor = ThemeHelper.MutedText
                lblPrice.ForeColor = ThemeHelper.PrimaryBlack
                Me.Cursor = Cursors.Hand
                btnAdd.Invalidate()
            Else
                lblStockBadge.Visible = False
                btnAdd.Enabled = True
                btnAdd.Cursor = Cursors.Hand
                lblProductName.ForeColor = ThemeHelper.PrimaryBlack
                lblDescription.ForeColor = ThemeHelper.MutedText
                lblPrice.ForeColor = ThemeHelper.PrimaryBlack
                Me.Cursor = Cursors.Hand
                btnAdd.Invalidate()
            End If

            DisposeProductImage()
            Dim loaded As Bitmap = ThemeHelper.LoadImageUnlocked(product.ImagePath, appDataRoot)
            If loaded IsNot Nothing Then
                picProduct.Image = loaded
            Else
                picProduct.Image = ThemeHelper.CreateCategoryPlaceholder(product.Category, 180, 130)
            End If

            Me.Invalidate()
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.White
            pnlImageFrame.BackColor = ThemeHelper.SurfaceBackground
            picProduct.BackColor = ThemeHelper.SurfaceBackground
            lblProductName.Font = ThemeHelper.CreateWeightFont(9.25F, EditorialFontWeight.Medium)
            lblDescription.Font = ThemeHelper.CreateWeightFont(8.0F, EditorialFontWeight.Regular)
            lblDescription.ForeColor = ThemeHelper.MutedText
            lblPrice.Font = ThemeHelper.CreateWeightFont(9.5F, EditorialFontWeight.SemiBold)
            lblStockBadge.Font = ThemeHelper.CreateWeightFont(7.5F, EditorialFontWeight.Medium)
            lblStockBadge.BackColor = ThemeHelper.AccentRedSoft
            lblStockBadge.ForeColor = ThemeHelper.AccentRed
            btnAdd.Text = String.Empty
            btnAdd.AccessibleName = "Add to order"
            btnAdd.FlatStyle = FlatStyle.Flat
            btnAdd.FlatAppearance.BorderSize = 0
            btnAdd.FlatAppearance.MouseOverBackColor = ThemeHelper.White
            btnAdd.FlatAppearance.MouseDownBackColor = ThemeHelper.White
            btnAdd.BackColor = ThemeHelper.White
            btnAdd.Padding = Padding.Empty
            AddHandler btnAdd.MouseEnter, Sub(s, ev)
                                              _isAddHovered = True
                                              btnAdd.Invalidate()
                                          End Sub
            AddHandler btnAdd.MouseLeave, Sub(s, ev)
                                              _isAddHovered = False
                                              btnAdd.Invalidate()
                                          End Sub
            AddHandler btnAdd.Paint, AddressOf OnAddButtonPaint
        End Sub

        ''' <summary>
        ''' Paints a square 4px-rounded + button (#FFFFFF default, #F0F0F0 hover, #E8E8E8 1px border)
        ''' with geometrically centered #0F0E0E plus strokes for exact equal padding on all four sides.
        ''' </summary>
        Private Sub OnAddButtonPaint(sender As Object, e As PaintEventArgs)
            Dim g As Graphics = e.Graphics
            g.Clear(ThemeHelper.White)

            Dim fillColor As Color
            Dim iconColor As Color
            If Not btnAdd.Enabled Then
                fillColor = ThemeHelper.SurfaceBackground
                iconColor = ThemeHelper.DisabledText
            ElseIf _isAddHovered OrElse _isHovered Then
                fillColor = ThemeHelper.InteractionGray
                iconColor = ThemeHelper.PrimaryBlack
            Else
                fillColor = ThemeHelper.White
                iconColor = ThemeHelper.PrimaryBlack
            End If

            ThemeHelper.DrawRoundedSurface(g, btnAdd.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=fillColor, borderColor:=ThemeHelper.BorderGray, borderWidth:=1.0F)

            Dim cx As Single = (btnAdd.Width - 1) / 2.0F
            Dim cy As Single = (btnAdd.Height - 1) / 2.0F
            Dim halfArm As Single = 5.0F
            g.SmoothingMode = SmoothingMode.Default
            Using pen As New Pen(iconColor, 1.5F)
                g.DrawLine(pen, cx - halfArm, cy, cx + halfArm, cy)
                g.DrawLine(pen, cx, cy - halfArm, cx, cy + halfArm)
            End Using
        End Sub

        Private Sub WireHoverEvents(parent As Control)
            AddHandler parent.MouseEnter, AddressOf OnCardMouseEnter
            AddHandler parent.MouseLeave, AddressOf OnCardMouseLeave
            If parent IsNot btnAdd Then
                AddHandler parent.Click, AddressOf OnCardSurfaceClick
            End If
            For Each child As Control In parent.Controls
                WireHoverEvents(child)
            Next
        End Sub

        Private Sub OnCardMouseEnter(sender As Object, e As EventArgs)
            If _product IsNot Nothing AndAlso Not _product.IsOutOfStock Then
                If Not _isHovered Then
                    _isHovered = True
                    pnlImageFrame.BackColor = ThemeHelper.InteractionGray
                    picProduct.BackColor = ThemeHelper.InteractionGray
                    btnAdd.Invalidate()
                End If
            End If
        End Sub

        Private Sub OnCardMouseLeave(sender As Object, e As EventArgs)
            Dim pt As Point = Me.PointToClient(Cursor.Position)
            If Not Me.ClientRectangle.Contains(pt) Then
                _isHovered = False
                pnlImageFrame.BackColor = ThemeHelper.SurfaceBackground
                picProduct.BackColor = ThemeHelper.SurfaceBackground
                btnAdd.Invalidate()
            End If
        End Sub

        Private Sub OnCardSurfaceClick(sender As Object, e As EventArgs)
            If _product IsNot Nothing AndAlso Not _product.IsOutOfStock Then
                RaiseEvent AddToCartClicked(Me, _product)
            End If
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            If _product IsNot Nothing AndAlso Not _product.IsOutOfStock Then
                RaiseEvent AddToCartClicked(Me, _product)
            End If
        End Sub

        Private Sub ProductCard_SizeChanged(sender As Object, e As EventArgs) Handles Me.SizeChanged
            If lblStockBadge.Visible Then
                lblStockBadge.Left = Math.Max(8, pnlImageFrame.Width - lblStockBadge.Width - 8)
            End If
        End Sub

        Private Sub DisposeProductImage()
            If picProduct IsNot Nothing AndAlso picProduct.Image IsNot Nothing Then
                Dim oldImg As Image = picProduct.Image
                picProduct.Image = Nothing
                oldImg.Dispose()
            End If
        End Sub
    End Class
End Namespace
