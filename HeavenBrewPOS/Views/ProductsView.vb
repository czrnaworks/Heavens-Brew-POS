Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services

Namespace Views
    ''' <summary>
    ''' Product catalog management interface with native DataGridView, CRUD editor,
    ''' search/category filtering, input validation, and safe delete/deactivate handling.
    ''' </summary>
    Public Class ProductsView
        Private _productService As ProductService
        Private _selectedProductId As String = String.Empty
        Private _suppressSelectionEvent As Boolean = False

        Public Event CatalogChanged(sender As Object, e As EventArgs)

        Public Sub New()
            InitializeComponent()
            If Not Me.DesignMode Then
                ApplyTheme()
                PopulateDropdowns()
                ConfigureGridColumns()
                ResetEditorOnly()
            End If
        End Sub

        Public Sub Initialize(productService As ProductService)
            _productService = productService
            RefreshProductsGrid()
        End Sub

        Public Sub RefreshProductsGrid()
            If _productService Is Nothing Then
                Return
            End If

            Dim searchTerm As String = txtSearch.Text.Trim()
            Dim categoryFilter As String = If(cmbCategoryFilter.SelectedItem IsNot Nothing, cmbCategoryFilter.SelectedItem.ToString(), "All")
            Dim products As List(Of Product) = _productService.SearchProducts(searchTerm, categoryFilter, includeInactive:=True)

            Dim dt As New DataTable()
            dt.Columns.Add("ProductID", GetType(String))
            dt.Columns.Add("ProductName", GetType(String))
            dt.Columns.Add("ProductDescription", GetType(String))
            dt.Columns.Add("Category", GetType(String))
            dt.Columns.Add("PriceFormatted", GetType(String))
            dt.Columns.Add("StockQuantity", GetType(Integer))
            dt.Columns.Add("AvailabilityText", GetType(String))

            For Each p As Product In products
                dt.Rows.Add(
                    p.ProductID,
                    p.ProductName,
                    p.ProductDescription,
                    p.Category,
                    CurrencyHelper.FormatPeso(p.Price),
                    p.StockQuantity,
                    p.AvailabilityText)
            Next

            _suppressSelectionEvent = True
            Try
                dgvProducts.DataSource = dt
                dgvProducts.ClearSelection()

                If Not String.IsNullOrEmpty(_selectedProductId) Then
                    For Each row As DataGridViewRow In dgvProducts.Rows
                        If String.Equals(Convert.ToString(row.Cells("colProductID").Value), _selectedProductId, StringComparison.OrdinalIgnoreCase) Then
                            row.Selected = True
                            Exit For
                        End If
                    Next
                End If
            Finally
                _suppressSelectionEvent = False
            End Try
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.White
            pnlTopBar.BackColor = ThemeHelper.White
            tlpBody.BackColor = ThemeHelper.White
            pnlGridCard.BackColor = ThemeHelper.White
            pnlEditorCard.BackColor = ThemeHelper.SubtlePanel

            lblTitle.Font = ThemeHelper.CreatePageTitleFont()
            lblEditorTitle.Font = ThemeHelper.CreateSectionHeadingFont()

            Dim captionFont As Font = ThemeHelper.CreateWeightFont(8.0F, EditorialFontWeight.Regular)
            For Each lbl As Label In New Label() {lblSearchCaption, lblProductId, lblProductName, lblProductDescription, lblCategory, lblPrice, lblStock, lblImage}
                lbl.Font = captionFont
                lbl.ForeColor = ThemeHelper.MutedText
            Next

            Dim inputFont As Font = ThemeHelper.CreateWeightFont(9.0F, EditorialFontWeight.Regular)
            For Each ctrl As Control In New Control() {txtSearch, cmbCategoryFilter, txtProductId, txtProductName, txtProductDescription, cmbCategory, txtPrice, txtStock}
                ctrl.Font = inputFont
            Next
            txtImagePath.Font = ThemeHelper.CreateWeightFont(8.25F, EditorialFontWeight.Regular)
            chkIsActive.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Medium)
            lblStatus.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Medium)

            ThemeHelper.StyleDataGridView(dgvProducts)
            ThemeHelper.StylePrimaryButton(btnSearch)
            ThemeHelper.StyleSecondaryButton(btnClearFilters)
            ThemeHelper.StyleSecondaryButton(btnBrowseImage)
            ThemeHelper.StyleSecondaryButton(btnClearImage)
            ThemeHelper.StylePrimaryButton(btnAddProduct)
            ThemeHelper.StyleSecondaryButton(btnEditProduct)
            ThemeHelper.StyleDangerButton(btnDeleteProduct)
            ThemeHelper.StyleSecondaryButton(btnClearForm)

            ' Use subtle hairline borders painted by parent container instead of harsh WinForms black FixedSingle boxes
            Dim framedInputs As TextBox() = {txtSearch, txtProductId, txtProductName, txtProductDescription, txtPrice, txtStock, txtImagePath}
            For Each tb As TextBox In framedInputs
                tb.BorderStyle = BorderStyle.None
                AddHandler tb.Enter, AddressOf OnEditorInputFocusChanged
                AddHandler tb.Leave, AddressOf OnEditorInputFocusChanged
            Next
        End Sub

        Private Sub OnEditorInputFocusChanged(sender As Object, e As EventArgs)
            pnlTopBar.Invalidate()
            pnlEditorCard.Invalidate()
        End Sub

        Private Sub PopulateDropdowns()
            cmbCategoryFilter.Items.Clear()
            For Each cat As String In Product.FilterCategories
                cmbCategoryFilter.Items.Add(cat)
            Next
            cmbCategoryFilter.SelectedIndex = 0

            cmbCategory.Items.Clear()
            For Each cat As String In Product.Categories
                cmbCategory.Items.Add(cat)
            Next
            cmbCategory.SelectedIndex = 0
        End Sub

        Private Sub ConfigureGridColumns()
            dgvProducts.AutoGenerateColumns = False
            dgvProducts.Columns.Clear()

            dgvProducts.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colProductID",
                .HeaderText = "Product ID",
                .DataPropertyName = "ProductID",
                .MinimumWidth = 104,
                .FillWeight = 13
            })
            dgvProducts.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colProductName",
                .HeaderText = "Product Name",
                .DataPropertyName = "ProductName",
                .FillWeight = 26
            })
            dgvProducts.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colProductDescription",
                .HeaderText = "Description",
                .DataPropertyName = "ProductDescription",
                .FillWeight = 23
            })
            dgvProducts.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colCategory",
                .HeaderText = "Category",
                .DataPropertyName = "Category",
                .MinimumWidth = 92,
                .FillWeight = 12
            })
            Dim priceCol As New DataGridViewTextBoxColumn With {
                .Name = "colPrice",
                .HeaderText = "Price",
                .DataPropertyName = "PriceFormatted",
                .MinimumWidth = 76,
                .FillWeight = 10
            }
            priceCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            priceCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvProducts.Columns.Add(priceCol)

            Dim stockCol As New DataGridViewTextBoxColumn With {
                .Name = "colStock",
                .HeaderText = "Stock",
                .DataPropertyName = "StockQuantity",
                .MinimumWidth = 54,
                .FillWeight = 7
            }
            stockCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            stockCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvProducts.Columns.Add(stockCol)

            Dim availCol As New DataGridViewTextBoxColumn With {
                .Name = "colAvailability",
                .HeaderText = "Status",
                .DataPropertyName = "AvailabilityText",
                .MinimumWidth = 68,
                .FillWeight = 9
            }
            availCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            availCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvProducts.Columns.Add(availCol)
        End Sub

        Private Sub dgvProducts_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvProducts.CellFormatting
            If e.RowIndex < 0 OrElse e.Value Is Nothing Then
                Return
            End If

            If dgvProducts.Columns(e.ColumnIndex).Name = "colAvailability" Then
                Dim statusText As String = e.Value.ToString()
                If String.Equals(statusText, "Active", StringComparison.OrdinalIgnoreCase) Then
                    e.CellStyle.ForeColor = ThemeHelper.SuccessGreen
                Else
                    e.CellStyle.ForeColor = ThemeHelper.AccentRed
                End If
                e.CellStyle.Font = ThemeHelper.CreateSmallSemiboldFont()
            ElseIf dgvProducts.Columns(e.ColumnIndex).Name = "colStock" Then
                Dim qty As Integer = 0
                If Integer.TryParse(e.Value.ToString(), qty) AndAlso qty <= 5 Then
                    e.CellStyle.ForeColor = ThemeHelper.AccentRed
                    e.CellStyle.Font = ThemeHelper.CreateBodySemiboldFont()
                End If
            End If
        End Sub

        Private Sub dgvProducts_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProducts.SelectionChanged
            If _suppressSelectionEvent OrElse _productService Is Nothing Then
                Return
            End If
            If dgvProducts.SelectedRows.Count = 0 Then
                Return
            End If

            Dim idVal As Object = dgvProducts.SelectedRows(0).Cells("colProductID").Value
            If idVal Is Nothing Then
                Return
            End If

            Dim prod As Product = _productService.GetProductById(idVal.ToString())
            If prod IsNot Nothing Then
                PopulateEditor(prod)
                HideStatus()
            End If
        End Sub

        Private Sub PopulateEditor(prod As Product)
            _selectedProductId = prod.ProductID
            txtProductId.Text = prod.ProductID
            txtProductName.Text = prod.ProductName
            txtProductDescription.Text = prod.ProductDescription

            Dim catIndex As Integer = cmbCategory.Items.IndexOf(prod.Category)
            cmbCategory.SelectedIndex = If(catIndex >= 0, catIndex, 0)

            txtPrice.Text = prod.Price.ToString("0.00", CultureInfo.InvariantCulture)
            txtStock.Text = prod.StockQuantity.ToString(CultureInfo.InvariantCulture)
            txtImagePath.Text = prod.ImagePath
            chkIsActive.Checked = prod.IsActive
            UpdateImagePreview(prod.ImagePath, prod.Category)
        End Sub

        Private Sub UpdateImagePreview(imagePath As String, category As String)
            DisposePreviewImage()
            Dim appRoot As String = If(_productService IsNot Nothing, _productService.AppDataRoot, String.Empty)
            Dim loaded As Bitmap = ThemeHelper.LoadImageUnlocked(imagePath, appRoot)
            If loaded IsNot Nothing Then
                picPreview.Image = loaded
            Else
                picPreview.Image = ThemeHelper.CreateCategoryPlaceholder(category, 70, 70)
            End If
        End Sub

        Private Sub ResetEditorOnly()
            _selectedProductId = String.Empty
            txtProductId.Text = "(Auto-generated on Add)"
            txtProductName.Text = String.Empty
            txtProductDescription.Text = String.Empty
            If cmbCategory.Items.Count > 0 Then
                cmbCategory.SelectedIndex = 0
            End If
            txtPrice.Text = String.Empty
            txtStock.Text = String.Empty
            txtImagePath.Text = String.Empty
            chkIsActive.Checked = True
            UpdateImagePreview(String.Empty, "Coffee")
            HideStatus()
        End Sub

        ''' <summary>
        ''' Resets all editor inputs, selected records, validation messages, and search filters.
        ''' </summary>
        Public Sub ClearAllInputsAndFilters()
            txtSearch.Text = String.Empty
            If cmbCategoryFilter.Items.Count > 0 Then
                cmbCategoryFilter.SelectedIndex = 0
            End If
            ResetEditorOnly()
            RefreshProductsGrid()
            _suppressSelectionEvent = True
            Try
                dgvProducts.ClearSelection()
            Finally
                _suppressSelectionEvent = False
            End Try
        End Sub

        Private Sub btnAddProduct_Click(sender As Object, e As EventArgs) Handles btnAddProduct.Click
            If _productService Is Nothing Then
                Return
            End If

            Dim selectedCategory As String = If(cmbCategory.SelectedItem IsNot Nothing, cmbCategory.SelectedItem.ToString(), String.Empty)
            Dim result As ProductOperationResult = _productService.AddProduct(
                txtProductName.Text,
                txtProductDescription.Text,
                selectedCategory,
                txtPrice.Text,
                txtStock.Text,
                txtImagePath.Text,
                chkIsActive.Checked)

            If Not result.Success Then
                ShowStatus(result.Message, isError:=True)
                Return
            End If

            _selectedProductId = If(result.Product IsNot Nothing, result.Product.ProductID, String.Empty)
            RefreshProductsGrid()
            If result.Product IsNot Nothing Then
                PopulateEditor(result.Product)
            End If
            ShowStatus(result.Message, isError:=False)
            RaiseEvent CatalogChanged(Me, EventArgs.Empty)
        End Sub

        Private Sub btnEditProduct_Click(sender As Object, e As EventArgs) Handles btnEditProduct.Click
            If _productService Is Nothing Then
                Return
            End If

            If String.IsNullOrWhiteSpace(_selectedProductId) Then
                ShowStatus("Select an existing product from the table before clicking Edit.", isError:=True)
                Return
            End If

            Dim selectedCategory As String = If(cmbCategory.SelectedItem IsNot Nothing, cmbCategory.SelectedItem.ToString(), String.Empty)
            Dim result As ProductOperationResult = _productService.UpdateProduct(
                _selectedProductId,
                txtProductName.Text,
                txtProductDescription.Text,
                selectedCategory,
                txtPrice.Text,
                txtStock.Text,
                txtImagePath.Text,
                chkIsActive.Checked)

            If Not result.Success Then
                ShowStatus(result.Message, isError:=True)
                Return
            End If

            RefreshProductsGrid()
            If result.Product IsNot Nothing Then
                PopulateEditor(result.Product)
            End If
            ShowStatus(result.Message, isError:=False)
            RaiseEvent CatalogChanged(Me, EventArgs.Empty)
        End Sub

        Private Sub btnDeleteProduct_Click(sender As Object, e As EventArgs) Handles btnDeleteProduct.Click
            If _productService Is Nothing Then
                Return
            End If

            If String.IsNullOrWhiteSpace(_selectedProductId) Then
                ShowStatus("Select a product from the table before clicking Delete.", isError:=True)
                Return
            End If

            Dim existing As Product = _productService.GetProductById(_selectedProductId)
            If existing Is Nothing Then
                ShowStatus("The selected product no longer exists.", isError:=True)
                RefreshProductsGrid()
                Return
            End If

            Dim hasSales As Boolean = _productService.HasCompletedTransactions(existing.ProductID)
            Dim promptText As String = If(
                hasSales,
                """" & existing.ProductName & """ is referenced by past completed transactions." & Environment.NewLine & Environment.NewLine &
                "Deleting it will deactivate the product instead of permanently removing it so sales history remains accurate. Proceed?",
                "Permanently delete """ & existing.ProductName & """ (" & existing.ProductID & ")?")

            Dim confirm As DialogResult = MessageBox.Show(
                Me,
                promptText,
                If(hasSales, "Deactivate Product", "Delete Product"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)

            If confirm <> DialogResult.Yes Then
                Return
            End If

            Dim result As ProductDeleteResult = _productService.DeleteOrDeactivateProduct(existing.ProductID)
            If Not result.Success Then
                ShowStatus(result.Message, isError:=True)
                Return
            End If

            If result.WasDeactivated Then
                Dim updated As Product = _productService.GetProductById(existing.ProductID)
                RefreshProductsGrid()
                If updated IsNot Nothing Then
                    PopulateEditor(updated)
                End If
                ShowStatus(result.Message, isError:=False)
                MessageBox.Show(Me, result.Message, "Product Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ResetEditorOnly()
                RefreshProductsGrid()
                ShowStatus(result.Message, isError:=False)
            End If

            RaiseEvent CatalogChanged(Me, EventArgs.Empty)
        End Sub

        Private Sub btnClearForm_Click(sender As Object, e As EventArgs) Handles btnClearForm.Click
            ClearAllInputsAndFilters()
        End Sub

        Private Sub btnClearFilters_Click(sender As Object, e As EventArgs) Handles btnClearFilters.Click
            ClearAllInputsAndFilters()
        End Sub

        Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
            RefreshProductsGrid()
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            RefreshProductsGrid()
        End Sub

        Private Sub cmbCategoryFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategoryFilter.SelectedIndexChanged
            RefreshProductsGrid()
        End Sub

        Private Sub btnBrowseImage_Click(sender As Object, e As EventArgs) Handles btnBrowseImage.Click
            If _productService Is Nothing Then
                Return
            End If

            Try
                Using ofd As New OpenFileDialog()
                    ofd.Title = "Select Product Image"
                    ofd.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
                    ofd.CheckFileExists = True

                    If ofd.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                        Dim importedRelativePath As String = _productService.ImportImage(ofd.FileName)
                        txtImagePath.Text = importedRelativePath
                        Dim cat As String = If(cmbCategory.SelectedItem IsNot Nothing, cmbCategory.SelectedItem.ToString(), "Coffee")
                        UpdateImagePreview(importedRelativePath, cat)
                        HideStatus()
                    End If
                End Using
            Catch ex As Exception
                ShowStatus("Invalid or unreadable image file: " & ex.Message, isError:=True)
            End Try
        End Sub

        Private Sub btnClearImage_Click(sender As Object, e As EventArgs) Handles btnClearImage.Click
            txtImagePath.Text = String.Empty
            Dim cat As String = If(cmbCategory.SelectedItem IsNot Nothing, cmbCategory.SelectedItem.ToString(), "Coffee")
            UpdateImagePreview(String.Empty, cat)
        End Sub

        Private Sub ShowStatus(message As String, isError As Boolean)
            lblStatus.Text = message
            lblStatus.BackColor = If(isError, ThemeHelper.AccentRedSoft, ThemeHelper.SuccessSoft)
            lblStatus.ForeColor = If(isError, ThemeHelper.AccentRed, ThemeHelper.SuccessGreen)
            lblStatus.Visible = True
        End Sub

        Private Sub HideStatus()
            lblStatus.Text = String.Empty
            lblStatus.Visible = False
        End Sub

        Private Sub pnlTopBar_Paint(sender As Object, e As PaintEventArgs) Handles pnlTopBar.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1)
            End Using
            DrawTextBoxFrame(e.Graphics, txtSearch)
        End Sub

        Private Sub pnlGridCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlGridCard.Paint
            ' Pure open white surface; separator is drawn on the inspector edge.
        End Sub

        Private Sub pnlEditorCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlEditorCard.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, 0, 0, pnlEditorCard.Height)
            End Using
            For Each tb As TextBox In New TextBox() {txtProductId, txtProductName, txtProductDescription, txtPrice, txtStock, txtImagePath}
                DrawTextBoxFrame(e.Graphics, tb)
            Next
        End Sub

        Private Sub pnlEditorCard_SizeChanged(sender As Object, e As EventArgs) Handles pnlEditorCard.SizeChanged
            If Me.DesignMode Then
                Return
            End If
            Dim innerWidth As Integer = pnlEditorCard.ClientSize.Width - 48
            If innerWidth < 240 Then
                Return
            End If
            Dim gap As Integer = 12
            Dim halfFrameWidth As Integer = (innerWidth - gap) \ 2
            ' Each painted frame extends 5px on left and right of its borderless TextBox
            txtPrice.Left = 29
            txtPrice.Width = Math.Max(80, halfFrameWidth - 10)
            Dim stockFrameLeft As Integer = 24 + halfFrameWidth + gap
            lblStock.Left = stockFrameLeft
            txtStock.Left = stockFrameLeft + 5
            txtStock.Width = Math.Max(80, (24 + innerWidth) - stockFrameLeft - 10)
            pnlEditorCard.Invalidate()
        End Sub

        Private Shared Sub DrawTextBoxFrame(g As Graphics, tb As TextBox)
            If tb Is Nothing OrElse Not tb.Visible Then
                Return
            End If
            Dim rect As New Rectangle(tb.Left - 5, tb.Top - 5, tb.Width + 10, tb.Height + 10)
            Using fillBrush As New SolidBrush(tb.BackColor)
                g.FillRectangle(fillBrush, rect)
            End Using
            ThemeHelper.DrawHairlineBorder(g, rect, focused:=tb.Focused)
        End Sub

        Private Sub pnlPreviewHost_Paint(sender As Object, e As PaintEventArgs) Handles pnlPreviewHost.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawRectangle(pen, 0, 0, pnlPreviewHost.Width - 1, pnlPreviewHost.Height - 1)
            End Using
        End Sub

        Private Sub DisposePreviewImage()
            If picPreview IsNot Nothing AndAlso picPreview.Image IsNot Nothing Then
                Dim oldImg As Image = picPreview.Image
                picPreview.Image = Nothing
                oldImg.Dispose()
            End If
        End Sub
    End Class
End Namespace
