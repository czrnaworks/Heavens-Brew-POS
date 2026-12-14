Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports HeavenBrewPOS.Controls
Imports HeavenBrewPOS.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services

Namespace Views
    ''' <summary>
    ''' Primary Point of Sale workspace combining an image-first white menu catalog
    ''' with a receipt-inspired customer order panel.
    ''' </summary>
    Public Class POSView
        Private Const SearchPlaceholder As String = "Search menu..."

        Private _productService As ProductService
        Private _transactionService As TransactionService
        Private _receiptService As ReceiptService
        Private _cart As List(Of CartItem)
        Private _selectedCategory As String = "All"
        Private _orderType As OrderType = OrderType.DineIn
        Private _orderSequence As Integer = 1
        Private _isShowingPlaceholder As Boolean = True
        Private _searchFocused As Boolean = False
        Private _searchIcon As Bitmap
        Private ReadOnly _categoryButtons As New Dictionary(Of String, Button)(StringComparer.OrdinalIgnoreCase)

        Public Event TransactionCompleted(sender As Object, completedTxn As Transaction)

        Public Sub New()
            InitializeComponent()
            If Not Me.DesignMode Then
                ThemeHelper.EnableDoubleBuffering(flpProducts)
                ThemeHelper.EnableDoubleBuffering(flpCartItems)
                ApplyTheme()
                LoadSearchIcon()
                SetSearchPlaceholder()
                BuildCategoryButtons()
                UpdateOrderTypeButtons()
            End If
        End Sub

        Public ReadOnly Property CurrentOrderType As OrderType
            Get
                Return _orderType
            End Get
        End Property

        Public Sub Initialize(
            productService As ProductService,
            transactionService As TransactionService,
            receiptService As ReceiptService,
            sharedCart As List(Of CartItem))

            _productService = productService
            _transactionService = transactionService
            _receiptService = receiptService
            _cart = sharedCart

            UpdateOrderLabel()
            RefreshCatalog()
            RefreshCartDisplay()
        End Sub

        Public Sub RefreshCatalog()
            If _productService Is Nothing Then
                Return
            End If

            UpdateCategoryCounts()

            Dim searchTerm As String = If(_isShowingPlaceholder, String.Empty, txtSearch.Text.Trim())
            Dim products As List(Of Product) = _productService.SearchProducts(searchTerm, _selectedCategory, includeInactive:=False)

            flpProducts.SuspendLayout()
            ClearProductCards()

            Dim cardWidth As Integer = CalculateCardWidth()
            For Each prod As Product In products
                Dim card As New ProductCard() With {
                    .Width = cardWidth,
                    .Height = 246
                }
                card.BindProduct(prod, _productService.AppDataRoot)
                AddHandler card.AddToCartClicked, AddressOf OnProductCardAddClicked
                flpProducts.Controls.Add(card)
            Next

            flpProducts.ResumeLayout(True)
            lblEmptyCatalog.Visible = (products.Count = 0)
            If lblEmptyCatalog.Visible Then
                lblEmptyCatalog.BringToFront()
            End If
        End Sub

        Public Sub RefreshCartDisplay()
            If _cart Is Nothing Then
                Return
            End If

            flpCartItems.SuspendLayout()
            ClearCartItemControls()

            Dim rowWidth As Integer = Math.Max(260, flpCartItems.ClientSize.Width - flpCartItems.Padding.Horizontal - 4)
            Dim appDataRoot As String = If(_productService IsNot Nothing, _productService.AppDataRoot, String.Empty)

            For Each item As CartItem In _cart
                Dim ctrl As New CartItemControl() With {
                    .Width = rowWidth,
                    .Height = 68
                }
                ctrl.BindCartItem(item, appDataRoot)
                AddHandler ctrl.IncreaseClicked, AddressOf OnCartIncreaseClicked
                AddHandler ctrl.DecreaseClicked, AddressOf OnCartDecreaseClicked
                AddHandler ctrl.RemoveClicked, AddressOf OnCartRemoveClicked
                flpCartItems.Controls.Add(ctrl)
            Next

            flpCartItems.ResumeLayout(True)
            lblEmptyCart.Visible = (_cart.Count = 0)
            If lblEmptyCart.Visible Then
                lblEmptyCart.BringToFront()
            End If

            Dim totalItems As Integer = TransactionService.CalculateCartItemCount(_cart)
            Dim grandTotal As Decimal = TransactionService.CalculateCartTotal(_cart)

            lblTotalItemsValue.Text = totalItems.ToString()
            lblSubtotalValue.Text = CurrencyHelper.FormatPeso(grandTotal)
            lblGrandTotalValue.Text = CurrencyHelper.FormatPeso(grandTotal)

            btnClearOrder.Visible = (_cart.Count > 0)
            If _cart.Count > 0 Then
                btnContinuePayment.Text = "Continue to Payment   ·   " & CurrencyHelper.FormatPeso(grandTotal)
                ThemeHelper.ApplyRoundedButtonStyle(btnContinuePayment, ThemeHelper.PrimaryBlack, ThemeHelper.SecondaryBlack, ThemeHelper.White)
            Else
                btnContinuePayment.Text = "Continue to Payment"
                ThemeHelper.ApplyRoundedButtonStyle(btnContinuePayment, ThemeHelper.SecondaryBlack, ThemeHelper.SecondaryBlack, ThemeHelper.White)
            End If
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.White
            pnlCatalogSide.BackColor = ThemeHelper.White
            pnlCatalogHeader.BackColor = ThemeHelper.White
            flpCategories.BackColor = ThemeHelper.White
            flpProducts.BackColor = ThemeHelper.White
            pnlSearchBox.BackColor = ThemeHelper.SurfaceBackground
            txtSearch.BackColor = ThemeHelper.SurfaceBackground
            picSearchIcon.BackColor = ThemeHelper.SurfaceBackground
            btnClearSearch.BackColor = ThemeHelper.SurfaceBackground

            pnlOrderSide.BackColor = ThemeHelper.SubtlePanel
            pnlOrderHeader.BackColor = ThemeHelper.SubtlePanel
            flpCartItems.BackColor = ThemeHelper.SubtlePanel
            lblEmptyCart.BackColor = ThemeHelper.SubtlePanel
            pnlOrderFooter.BackColor = ThemeHelper.White

            txtSearch.Font = ThemeHelper.CreateWeightFont(9.0F, EditorialFontWeight.Regular)
            btnClearSearch.Font = ThemeHelper.CreateWeightFont(9.5F, EditorialFontWeight.Regular)
            lblEmptyCatalog.Font = ThemeHelper.CreateWeightFont(9.25F, EditorialFontWeight.Regular)
            lblEmptyCart.Font = ThemeHelper.CreateWeightFont(9.0F, EditorialFontWeight.Regular)

            lblOrderTitle.Font = ThemeHelper.CreateSectionHeadingFont()
            lblOrderId.Font = ThemeHelper.CreateWeightFont(8.25F, EditorialFontWeight.Regular)
            lblOrderId.ForeColor = ThemeHelper.MutedText
            lblTotalItemsCaption.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Regular)
            lblTotalItemsCaption.ForeColor = ThemeHelper.MutedText
            lblTotalItemsValue.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Medium)
            lblSubtotalCaption.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Regular)
            lblSubtotalCaption.ForeColor = ThemeHelper.MutedText
            lblSubtotalValue.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Medium)
            lblGrandTotalCaption.Font = ThemeHelper.CreateWeightFont(10.5F, EditorialFontWeight.SemiBold)
            lblGrandTotalValue.Font = ThemeHelper.CreateWeightFont(14.5F, EditorialFontWeight.Bold)

            btnClearOrder.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Regular)
            ThemeHelper.ApplyRoundedButtonStyle(
                btnClearOrder,
                ThemeHelper.SubtlePanel,
                ThemeHelper.AccentRedSoft,
                ThemeHelper.MutedText,
                hoverTextColor:=ThemeHelper.AccentRed)

            ThemeHelper.ApplyRoundedButtonStyle(
                btnClearSearch,
                ThemeHelper.SurfaceBackground,
                ThemeHelper.InteractionGray,
                ThemeHelper.MutedText,
                hoverTextColor:=ThemeHelper.PrimaryBlack)

            ThemeHelper.StylePrimaryButton(btnContinuePayment)
        End Sub

        Private Sub LoadSearchIcon()
            DisposeSearchIcon()
            _searchIcon = ThemeHelper.LoadTintedIcon("Resources\Icons\search.png", 14, ThemeHelper.MutedText)
            If _searchIcon IsNot Nothing Then
                picSearchIcon.Image = _searchIcon
            End If
        End Sub

        Private Sub DisposeSearchIcon()
            If picSearchIcon IsNot Nothing Then
                picSearchIcon.Image = Nothing
            End If
            If _searchIcon IsNot Nothing Then
                _searchIcon.Dispose()
                _searchIcon = Nothing
            End If
        End Sub

        Private Sub BuildCategoryButtons()
            flpCategories.Controls.Clear()
            _categoryButtons.Clear()

            For Each cat As String In Product.FilterCategories
                Dim btn As New Button() With {
                    .Text = cat,
                    .Tag = cat,
                    .AutoSize = True,
                    .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    .MinimumSize = New Size(58, 32),
                    .Padding = New Padding(8, 0, 8, 0),
                    .Margin = New Padding(0, 0, 5, 0),
                    .FlatStyle = FlatStyle.Flat,
                    .Cursor = Cursors.Hand,
                    .Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Regular)
                }
                btn.FlatAppearance.BorderSize = 0
                AddHandler btn.Click, AddressOf OnCategoryButtonClick
                _categoryButtons(cat) = btn
                flpCategories.Controls.Add(btn)
            Next

            UpdateCategoryButtonStyles()
        End Sub

        Private Sub UpdateCategoryCounts()
            If _productService Is Nothing Then
                Return
            End If

            Dim activeProducts As List(Of Product) = _productService.GetActiveProducts()
            For Each pair As KeyValuePair(Of String, Button) In _categoryButtons
                Dim cat As String = pair.Key
                Dim count As Integer = If(
                    String.Equals(cat, "All", StringComparison.OrdinalIgnoreCase),
                    activeProducts.Count,
                    activeProducts.Where(Function(p) String.Equals(p.Category, cat, StringComparison.OrdinalIgnoreCase)).Count())
                pair.Value.Text = cat & "  " & count.ToString()
            Next
        End Sub

        Private Sub UpdateCategoryButtonStyles()
            For Each pair As KeyValuePair(Of String, Button) In _categoryButtons
                Dim isSelected As Boolean = String.Equals(pair.Key, _selectedCategory, StringComparison.OrdinalIgnoreCase)
                Dim btn As Button = pair.Value
                If isSelected Then
                    btn.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Medium)
                    ThemeHelper.ApplyRoundedButtonStyle(
                        btn,
                        ThemeHelper.PrimaryBlack,
                        ThemeHelper.SecondaryBlack,
                        ThemeHelper.White)
                Else
                    btn.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Regular)
                    ThemeHelper.ApplyRoundedButtonStyle(
                        btn,
                        ThemeHelper.SurfaceBackground,
                        ThemeHelper.InteractionGray,
                        ThemeHelper.SecondaryText,
                        hoverTextColor:=ThemeHelper.PrimaryBlack)
                End If
            Next
        End Sub

        Private Sub UpdateOrderTypeButtons()
            StyleSegmentButton(btnDineIn, _orderType = OrderType.DineIn)
            StyleSegmentButton(btnTakeout, _orderType = OrderType.Takeout)
        End Sub

        Private Shared Sub StyleSegmentButton(btn As Button, isSelected As Boolean)
            btn.Font = ThemeHelper.CreateWeightFont(8.75F, If(isSelected, EditorialFontWeight.Medium, EditorialFontWeight.Regular))
            If isSelected Then
                ThemeHelper.ApplyRoundedButtonStyle(
                    btn,
                    ThemeHelper.White,
                    ThemeHelper.White,
                    ThemeHelper.PrimaryBlack)
            Else
                Dim trackGray As Color = ColorTranslator.FromHtml("#EEEEEE")
                ThemeHelper.ApplyRoundedButtonStyle(
                    btn,
                    trackGray,
                    ThemeHelper.InteractionGray,
                    ThemeHelper.MutedText,
                    hoverTextColor:=ThemeHelper.PrimaryBlack)
            End If
        End Sub

        Private Sub UpdateOrderLabel()
            lblOrderId.Text = "#HB-" & _orderSequence.ToString("D3")
        End Sub

        Private Function CalculateCardWidth() As Integer
            Dim available As Integer = flpProducts.ClientSize.Width - flpProducts.Padding.Horizontal - 4
            If available <= 0 Then
                Return 208
            End If

            ' 4 columns on ultra-wide/maximized (>=900px), 3 columns on desktop (1366-1440px), 2 columns on compact (1100px)
            Dim columns As Integer = 4
            If available < 900 Then
                columns = 3
            End If
            If available < 620 Then
                columns = 2
            End If

            Dim gapTotal As Integer = columns * 16
            Dim computed As Integer = (available - gapTotal) \ columns
            Return Math.Max(192, Math.Min(244, computed))
        End Function

        Private Sub ClearProductCards()
            While flpProducts.Controls.Count > 0
                Dim ctrl As Control = flpProducts.Controls(0)
                flpProducts.Controls.RemoveAt(0)
                ctrl.Dispose()
            End While
        End Sub

        Private Sub ClearCartItemControls()
            While flpCartItems.Controls.Count > 0
                Dim ctrl As Control = flpCartItems.Controls(0)
                flpCartItems.Controls.RemoveAt(0)
                ctrl.Dispose()
            End While
        End Sub

        Private Sub OnCategoryButtonClick(sender As Object, e As EventArgs)
            Dim btn As Button = TryCast(sender, Button)
            If btn Is Nothing OrElse btn.Tag Is Nothing Then
                Return
            End If
            _selectedCategory = btn.Tag.ToString()
            UpdateCategoryButtonStyles()
            RefreshCatalog()
        End Sub

        Private Sub OnProductCardAddClicked(sender As Object, product As Product)
            If product Is Nothing OrElse _cart Is Nothing OrElse _productService Is Nothing Then
                Return
            End If

            Dim latest As Product = _productService.GetProductById(product.ProductID)
            If latest Is Nothing OrElse Not latest.IsActive OrElse latest.StockQuantity <= 0 Then
                MessageBox.Show(Me, product.ProductName & " is currently out of stock or unavailable.", "Item Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information)
                RefreshCatalog()
                Return
            End If

            Dim existing As CartItem = _cart.FirstOrDefault(Function(c) String.Equals(c.ProductID, latest.ProductID, StringComparison.OrdinalIgnoreCase))
            If existing IsNot Nothing Then
                If existing.Quantity >= latest.StockQuantity Then
                    MessageBox.Show(
                        Me,
                        "Cannot add more of " & latest.ProductName & ". Available stock is " & latest.StockQuantity.ToString() & ".",
                        "Stock Limit Reached",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)
                    Return
                End If
                existing.Quantity += 1
                existing.AvailableStock = latest.StockQuantity
                existing.UnitPrice = latest.Price
            Else
                _cart.Add(New CartItem With {
                    .ProductID = latest.ProductID,
                    .ProductName = latest.ProductName,
                    .Category = latest.Category,
                    .UnitPrice = latest.Price,
                    .Quantity = 1,
                    .AvailableStock = latest.StockQuantity,
                    .ImagePath = latest.ImagePath
                })
            End If

            RefreshCartDisplay()
        End Sub

        Private Sub OnCartIncreaseClicked(sender As Object, productId As String)
            If _cart Is Nothing OrElse _productService Is Nothing Then
                Return
            End If

            Dim item As CartItem = _cart.FirstOrDefault(Function(c) String.Equals(c.ProductID, productId, StringComparison.OrdinalIgnoreCase))
            If item Is Nothing Then
                Return
            End If

            Dim latest As Product = _productService.GetProductById(productId)
            Dim maxStock As Integer = If(latest IsNot Nothing AndAlso latest.IsActive, latest.StockQuantity, 0)
            item.AvailableStock = maxStock

            If item.Quantity >= maxStock Then
                MessageBox.Show(
                    Me,
                    "Maximum available stock (" & maxStock.ToString() & ") reached for " & item.ProductName & ".",
                    "Stock Limit Reached",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
                RefreshCartDisplay()
                Return
            End If

            item.Quantity += 1
            RefreshCartDisplay()
        End Sub

        Private Sub OnCartDecreaseClicked(sender As Object, productId As String)
            If _cart Is Nothing Then
                Return
            End If

            Dim item As CartItem = _cart.FirstOrDefault(Function(c) String.Equals(c.ProductID, productId, StringComparison.OrdinalIgnoreCase))
            If item Is Nothing Then
                Return
            End If

            If item.Quantity <= 1 Then
                _cart.Remove(item)
            Else
                item.Quantity -= 1
            End If
            RefreshCartDisplay()
        End Sub

        Private Sub OnCartRemoveClicked(sender As Object, productId As String)
            If _cart Is Nothing Then
                Return
            End If

            Dim item As CartItem = _cart.FirstOrDefault(Function(c) String.Equals(c.ProductID, productId, StringComparison.OrdinalIgnoreCase))
            If item IsNot Nothing Then
                _cart.Remove(item)
                RefreshCartDisplay()
            End If
        End Sub

        Private Sub btnDineIn_Click(sender As Object, e As EventArgs) Handles btnDineIn.Click
            _orderType = OrderType.DineIn
            UpdateOrderTypeButtons()
        End Sub

        Private Sub btnTakeout_Click(sender As Object, e As EventArgs) Handles btnTakeout.Click
            _orderType = OrderType.Takeout
            UpdateOrderTypeButtons()
        End Sub

        Private Sub btnClearOrder_Click(sender As Object, e As EventArgs) Handles btnClearOrder.Click
            If _cart Is Nothing OrElse _cart.Count = 0 Then
                Return
            End If

            Dim confirm As DialogResult = MessageBox.Show(
                Me,
                "Clear all items from the current order?",
                "Clear Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)

            If confirm = DialogResult.Yes Then
                _cart.Clear()
                RefreshCartDisplay()
            End If
        End Sub

        Private Sub btnContinuePayment_Click(sender As Object, e As EventArgs) Handles btnContinuePayment.Click
            If _cart Is Nothing OrElse _cart.Count = 0 Then
                MessageBox.Show(
                    Me,
                    "Add at least one item to the order before proceeding to payment.",
                    "Empty Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
                Return
            End If

            If _transactionService Is Nothing OrElse _receiptService Is Nothing Then
                Return
            End If

            Dim reconciliation As CartReconciliationResult = _transactionService.ReconcileCart(_cart)
            If reconciliation.HasChanges Then
                RefreshCatalog()
                RefreshCartDisplay()
                MessageBox.Show(
                    Me,
                    "Your current order was updated to match recent catalog changes:" & Environment.NewLine & Environment.NewLine &
                    String.Join(Environment.NewLine, reconciliation.Notices),
                    "Order Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

                If _cart.Count = 0 Then
                    Return
                End If
            End If

            Using payModal As New PaymentForm()
                payModal.InitializePayment(_transactionService, _cart, _orderType)
                If payModal.ShowDialog(Me.FindForm()) = DialogResult.OK AndAlso payModal.CompletedTransaction IsNot Nothing Then
                    Dim completed As Transaction = payModal.CompletedTransaction
                    _cart.Clear()
                    _orderSequence += 1
                    UpdateOrderLabel()
                    RefreshCatalog()
                    RefreshCartDisplay()

                    RaiseEvent TransactionCompleted(Me, completed)

                    Using receiptModal As New ReceiptForm()
                        receiptModal.LoadReceipt(_receiptService, completed)
                        receiptModal.ShowDialog(Me.FindForm())
                    End Using
                End If
            End Using
        End Sub

        Private Sub SetSearchPlaceholder()
            _isShowingPlaceholder = True
            txtSearch.Text = SearchPlaceholder
            txtSearch.ForeColor = ThemeHelper.MutedText
            btnClearSearch.Visible = False
        End Sub

        Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
            _searchFocused = True
            pnlSearchBox.Invalidate()
            If _isShowingPlaceholder Then
                _isShowingPlaceholder = False
                txtSearch.Text = String.Empty
                txtSearch.ForeColor = ThemeHelper.PrimaryBlack
            End If
        End Sub

        Private Sub txtSearch_Leave(sender As Object, e As EventArgs) Handles txtSearch.Leave
            _searchFocused = False
            pnlSearchBox.Invalidate()
            If String.IsNullOrWhiteSpace(txtSearch.Text) Then
                SetSearchPlaceholder()
            End If
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            If _isShowingPlaceholder Then
                Return
            End If
            btnClearSearch.Visible = txtSearch.Text.Length > 0
            RefreshCatalog()
        End Sub

        Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) Handles btnClearSearch.Click
            _isShowingPlaceholder = False
            txtSearch.Text = String.Empty
            txtSearch.Focus()
            RefreshCatalog()
        End Sub

        Private Sub pnlSearchBox_Paint(sender As Object, e As PaintEventArgs) Handles pnlSearchBox.Paint
            If _searchFocused Then
                ThemeHelper.DrawHairlineBorder(e.Graphics, pnlSearchBox.ClientRectangle, focused:=True)
            Else
                Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlSearchBox.Width - 1, pnlSearchBox.Height - 1)
                End Using
            End If
        End Sub

        Private Sub pnlCatalogHeader_SizeChanged(sender As Object, e As EventArgs) Handles pnlCatalogHeader.SizeChanged
            If Me.DesignMode Then
                Return
            End If

            If pnlCatalogHeader.Width < 660 Then
                If pnlCatalogHeader.Height <> 98 Then
                    pnlCatalogHeader.Height = 98
                End If
                flpCategories.Location = New Point(24, 14)
                flpCategories.Width = Math.Max(300, pnlCatalogHeader.Width - 48)
                pnlSearchBox.Location = New Point(24, 54)
                pnlSearchBox.Width = Math.Max(200, pnlCatalogHeader.Width - 48)
            Else
                If pnlCatalogHeader.Height <> 62 Then
                    pnlCatalogHeader.Height = 62
                End If
                Dim searchWidth As Integer = If(pnlCatalogHeader.Width >= 780, 232, 196)
                pnlSearchBox.Width = searchWidth
                pnlSearchBox.Location = New Point(pnlCatalogHeader.Width - searchWidth - 24, 14)
                flpCategories.Location = New Point(24, 15)
                flpCategories.Width = Math.Max(320, pnlSearchBox.Left - flpCategories.Left - 10)
            End If
        End Sub

        Private Sub flpProducts_SizeChanged(sender As Object, e As EventArgs) Handles flpProducts.SizeChanged
            If Me.DesignMode OrElse flpProducts.Controls.Count = 0 Then
                Return
            End If
            Dim newWidth As Integer = CalculateCardWidth()
            flpProducts.SuspendLayout()
            For Each ctrl As Control In flpProducts.Controls
                ctrl.Width = newWidth
            Next
            flpProducts.ResumeLayout(True)
        End Sub

        Private Sub flpCartItems_SizeChanged(sender As Object, e As EventArgs) Handles flpCartItems.SizeChanged
            If Me.DesignMode OrElse flpCartItems.Controls.Count = 0 Then
                Return
            End If
            Dim newWidth As Integer = Math.Max(260, flpCartItems.ClientSize.Width - flpCartItems.Padding.Horizontal - 4)
            flpCartItems.SuspendLayout()
            For Each ctrl As Control In flpCartItems.Controls
                ctrl.Width = newWidth
            Next
            flpCartItems.ResumeLayout(True)
        End Sub

        Private Sub pnlOrderSide_Paint(sender As Object, e As PaintEventArgs) Handles pnlOrderSide.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, 0, 0, pnlOrderSide.Height)
            End Using
        End Sub

        Private Sub pnlOrderHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlOrderHeader.Paint
            Using pen As New Pen(ThemeHelper.RowRuleGray, 1.0F)
                e.Graphics.DrawLine(pen, 20, pnlOrderHeader.Height - 1, pnlOrderHeader.Width - 20, pnlOrderHeader.Height - 1)
            End Using
        End Sub

        Private Sub pnlOrderTypeTrack_Paint(sender As Object, e As PaintEventArgs) Handles pnlOrderTypeTrack.Paint
            e.Graphics.Clear(ThemeHelper.SubtlePanel)
            ThemeHelper.DrawRoundedSurface(e.Graphics, pnlOrderTypeTrack.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=ColorTranslator.FromHtml("#EEEEEE"))
        End Sub

        Private Sub pnlOrderFooter_Paint(sender As Object, e As PaintEventArgs) Handles pnlOrderFooter.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, 0, pnlOrderFooter.Width, 0)
            End Using
        End Sub
    End Class
End Namespace
