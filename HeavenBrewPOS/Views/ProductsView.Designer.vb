Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class ProductsView
        Inherits System.Windows.Forms.UserControl

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing Then
                    DisposePreviewImage()
                    If components IsNot Nothing Then
                        components.Dispose()
                    End If
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlTopBar = New System.Windows.Forms.Panel()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.lblSearchCaption = New System.Windows.Forms.Label()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.cmbCategoryFilter = New System.Windows.Forms.ComboBox()
            Me.btnSearch = New System.Windows.Forms.Button()
            Me.btnClearFilters = New System.Windows.Forms.Button()
            Me.tlpBody = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlGridCard = New System.Windows.Forms.Panel()
            Me.dgvProducts = New System.Windows.Forms.DataGridView()
            Me.pnlEditorCard = New System.Windows.Forms.Panel()
            Me.lblEditorTitle = New System.Windows.Forms.Label()
            Me.lblProductId = New System.Windows.Forms.Label()
            Me.txtProductId = New System.Windows.Forms.TextBox()
            Me.lblProductName = New System.Windows.Forms.Label()
            Me.txtProductName = New System.Windows.Forms.TextBox()
            Me.lblProductDescription = New System.Windows.Forms.Label()
            Me.txtProductDescription = New System.Windows.Forms.TextBox()
            Me.lblCategory = New System.Windows.Forms.Label()
            Me.cmbCategory = New System.Windows.Forms.ComboBox()
            Me.lblPrice = New System.Windows.Forms.Label()
            Me.txtPrice = New System.Windows.Forms.TextBox()
            Me.lblStock = New System.Windows.Forms.Label()
            Me.txtStock = New System.Windows.Forms.TextBox()
            Me.lblImage = New System.Windows.Forms.Label()
            Me.pnlPreviewHost = New System.Windows.Forms.Panel()
            Me.picPreview = New System.Windows.Forms.PictureBox()
            Me.txtImagePath = New System.Windows.Forms.TextBox()
            Me.btnBrowseImage = New System.Windows.Forms.Button()
            Me.btnClearImage = New System.Windows.Forms.Button()
            Me.chkIsActive = New System.Windows.Forms.CheckBox()
            Me.lblStatus = New System.Windows.Forms.Label()
            Me.tlpActionButtons = New System.Windows.Forms.TableLayoutPanel()
            Me.btnAddProduct = New System.Windows.Forms.Button()
            Me.btnEditProduct = New System.Windows.Forms.Button()
            Me.btnDeleteProduct = New System.Windows.Forms.Button()
            Me.btnClearForm = New System.Windows.Forms.Button()
            Me.pnlTopBar.SuspendLayout()
            Me.tlpBody.SuspendLayout()
            Me.pnlGridCard.SuspendLayout()
            CType(Me.dgvProducts, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlEditorCard.SuspendLayout()
            Me.pnlPreviewHost.SuspendLayout()
            CType(Me.picPreview, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tlpActionButtons.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlTopBar
            '
            Me.pnlTopBar.BackColor = System.Drawing.Color.White
            Me.pnlTopBar.Controls.Add(Me.btnClearFilters)
            Me.pnlTopBar.Controls.Add(Me.btnSearch)
            Me.pnlTopBar.Controls.Add(Me.cmbCategoryFilter)
            Me.pnlTopBar.Controls.Add(Me.txtSearch)
            Me.pnlTopBar.Controls.Add(Me.lblSearchCaption)
            Me.pnlTopBar.Controls.Add(Me.lblTitle)
            Me.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlTopBar.Location = New System.Drawing.Point(0, 0)
            Me.pnlTopBar.Name = "pnlTopBar"
            Me.pnlTopBar.Size = New System.Drawing.Size(1360, 62)
            Me.pnlTopBar.TabIndex = 0
            '
            'lblTitle
            '
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTitle.Location = New System.Drawing.Point(24, 15)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(260, 32)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Products"
            '
            'lblSearchCaption
            '
            Me.lblSearchCaption.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblSearchCaption.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSearchCaption.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblSearchCaption.Location = New System.Drawing.Point(754, 22)
            Me.lblSearchCaption.Name = "lblSearchCaption"
            Me.lblSearchCaption.Size = New System.Drawing.Size(48, 18)
            Me.lblSearchCaption.TabIndex = 1
            Me.lblSearchCaption.Text = "Search"
            '
            'txtSearch
            '
            Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtSearch.Location = New System.Drawing.Point(812, 20)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(196, 22)
            Me.txtSearch.TabIndex = 2
            '
            'cmbCategoryFilter
            '
            Me.cmbCategoryFilter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbCategoryFilter.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.cmbCategoryFilter.Location = New System.Drawing.Point(1020, 17)
            Me.cmbCategoryFilter.Name = "cmbCategoryFilter"
            Me.cmbCategoryFilter.Size = New System.Drawing.Size(124, 29)
            Me.cmbCategoryFilter.TabIndex = 3
            '
            'btnSearch
            '
            Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnSearch.Location = New System.Drawing.Point(1152, 15)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(92, 32)
            Me.btnSearch.TabIndex = 4
            Me.btnSearch.Text = "Search"
            '
            'btnClearFilters
            '
            Me.btnClearFilters.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnClearFilters.Location = New System.Drawing.Point(1252, 15)
            Me.btnClearFilters.Name = "btnClearFilters"
            Me.btnClearFilters.Size = New System.Drawing.Size(86, 32)
            Me.btnClearFilters.TabIndex = 5
            Me.btnClearFilters.Text = "Clear"
            '
            'tlpBody
            '
            Me.tlpBody.BackColor = System.Drawing.Color.White
            Me.tlpBody.ColumnCount = 2
            Me.tlpBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.0F))
            Me.tlpBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.0F))
            Me.tlpBody.Controls.Add(Me.pnlGridCard, 0, 0)
            Me.tlpBody.Controls.Add(Me.pnlEditorCard, 1, 0)
            Me.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpBody.Location = New System.Drawing.Point(0, 62)
            Me.tlpBody.Margin = New System.Windows.Forms.Padding(0)
            Me.tlpBody.Name = "tlpBody"
            Me.tlpBody.RowCount = 1
            Me.tlpBody.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
            Me.tlpBody.Size = New System.Drawing.Size(1360, 718)
            Me.tlpBody.TabIndex = 1
            '
            'pnlGridCard
            '
            Me.pnlGridCard.BackColor = System.Drawing.Color.White
            Me.pnlGridCard.Controls.Add(Me.dgvProducts)
            Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlGridCard.Location = New System.Drawing.Point(0, 0)
            Me.pnlGridCard.Margin = New System.Windows.Forms.Padding(0)
            Me.pnlGridCard.Name = "pnlGridCard"
            Me.pnlGridCard.Padding = New System.Windows.Forms.Padding(18, 8, 18, 16)
            Me.pnlGridCard.Size = New System.Drawing.Size(884, 718)
            Me.pnlGridCard.TabIndex = 0
            '
            'dgvProducts
            '
            Me.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvProducts.Location = New System.Drawing.Point(18, 8)
            Me.dgvProducts.Name = "dgvProducts"
            Me.dgvProducts.Size = New System.Drawing.Size(848, 694)
            Me.dgvProducts.TabIndex = 0
            '
            'pnlEditorCard
            '
            Me.pnlEditorCard.AutoScroll = True
            Me.pnlEditorCard.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.pnlEditorCard.Controls.Add(Me.tlpActionButtons)
            Me.pnlEditorCard.Controls.Add(Me.lblStatus)
            Me.pnlEditorCard.Controls.Add(Me.chkIsActive)
            Me.pnlEditorCard.Controls.Add(Me.btnClearImage)
            Me.pnlEditorCard.Controls.Add(Me.btnBrowseImage)
            Me.pnlEditorCard.Controls.Add(Me.txtImagePath)
            Me.pnlEditorCard.Controls.Add(Me.pnlPreviewHost)
            Me.pnlEditorCard.Controls.Add(Me.lblImage)
            Me.pnlEditorCard.Controls.Add(Me.txtStock)
            Me.pnlEditorCard.Controls.Add(Me.lblStock)
            Me.pnlEditorCard.Controls.Add(Me.txtPrice)
            Me.pnlEditorCard.Controls.Add(Me.lblPrice)
            Me.pnlEditorCard.Controls.Add(Me.cmbCategory)
            Me.pnlEditorCard.Controls.Add(Me.lblCategory)
            Me.pnlEditorCard.Controls.Add(Me.txtProductDescription)
            Me.pnlEditorCard.Controls.Add(Me.lblProductDescription)
            Me.pnlEditorCard.Controls.Add(Me.txtProductName)
            Me.pnlEditorCard.Controls.Add(Me.lblProductName)
            Me.pnlEditorCard.Controls.Add(Me.txtProductId)
            Me.pnlEditorCard.Controls.Add(Me.lblProductId)
            Me.pnlEditorCard.Controls.Add(Me.lblEditorTitle)
            Me.pnlEditorCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlEditorCard.Location = New System.Drawing.Point(884, 0)
            Me.pnlEditorCard.Margin = New System.Windows.Forms.Padding(0)
            Me.pnlEditorCard.Name = "pnlEditorCard"
            Me.pnlEditorCard.Padding = New System.Windows.Forms.Padding(24, 16, 24, 20)
            Me.pnlEditorCard.Size = New System.Drawing.Size(476, 718)
            Me.pnlEditorCard.TabIndex = 1
            '
            'lblEditorTitle
            '
            Me.lblEditorTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblEditorTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblEditorTitle.Location = New System.Drawing.Point(24, 18)
            Me.lblEditorTitle.Name = "lblEditorTitle"
            Me.lblEditorTitle.Size = New System.Drawing.Size(260, 24)
            Me.lblEditorTitle.TabIndex = 0
            Me.lblEditorTitle.Text = "Product Details"
            '
            'lblProductId
            '
            Me.lblProductId.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblProductId.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblProductId.Location = New System.Drawing.Point(24, 50)
            Me.lblProductId.Name = "lblProductId"
            Me.lblProductId.Size = New System.Drawing.Size(180, 15)
            Me.lblProductId.TabIndex = 1
            Me.lblProductId.Text = "Product ID"
            '
            'txtProductId
            '
            Me.txtProductId.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtProductId.BackColor = System.Drawing.Color.FromArgb(242, 242, 242)
            Me.txtProductId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtProductId.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtProductId.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.txtProductId.Location = New System.Drawing.Point(29, 75)
            Me.txtProductId.Name = "txtProductId"
            Me.txtProductId.ReadOnly = True
            Me.txtProductId.Size = New System.Drawing.Size(418, 22)
            Me.txtProductId.TabIndex = 2
            Me.txtProductId.TabStop = False
            '
            'lblProductName
            '
            Me.lblProductName.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblProductName.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblProductName.Location = New System.Drawing.Point(24, 110)
            Me.lblProductName.Name = "lblProductName"
            Me.lblProductName.Size = New System.Drawing.Size(180, 15)
            Me.lblProductName.TabIndex = 3
            Me.lblProductName.Text = "Product Name"
            '
            'txtProductName
            '
            Me.txtProductName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtProductName.BackColor = System.Drawing.Color.White
            Me.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtProductName.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtProductName.Location = New System.Drawing.Point(29, 135)
            Me.txtProductName.Name = "txtProductName"
            Me.txtProductName.Size = New System.Drawing.Size(418, 22)
            Me.txtProductName.TabIndex = 4
            '
            'lblProductDescription
            '
            Me.lblProductDescription.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblProductDescription.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblProductDescription.Location = New System.Drawing.Point(24, 170)
            Me.lblProductDescription.Name = "lblProductDescription"
            Me.lblProductDescription.Size = New System.Drawing.Size(220, 15)
            Me.lblProductDescription.TabIndex = 5
            Me.lblProductDescription.Text = "Product Description"
            '
            'txtProductDescription
            '
            Me.txtProductDescription.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtProductDescription.BackColor = System.Drawing.Color.White
            Me.txtProductDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtProductDescription.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtProductDescription.Location = New System.Drawing.Point(29, 195)
            Me.txtProductDescription.Name = "txtProductDescription"
            Me.txtProductDescription.Size = New System.Drawing.Size(418, 22)
            Me.txtProductDescription.TabIndex = 6
            '
            'lblCategory
            '
            Me.lblCategory.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblCategory.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblCategory.Location = New System.Drawing.Point(24, 232)
            Me.lblCategory.Name = "lblCategory"
            Me.lblCategory.Size = New System.Drawing.Size(180, 15)
            Me.lblCategory.TabIndex = 7
            Me.lblCategory.Text = "Category"
            '
            'cmbCategory
            '
            Me.cmbCategory.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbCategory.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.cmbCategory.Location = New System.Drawing.Point(24, 252)
            Me.cmbCategory.Name = "cmbCategory"
            Me.cmbCategory.Size = New System.Drawing.Size(428, 29)
            Me.cmbCategory.TabIndex = 8
            '
            'lblPrice
            '
            Me.lblPrice.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblPrice.Location = New System.Drawing.Point(24, 292)
            Me.lblPrice.Name = "lblPrice"
            Me.lblPrice.Size = New System.Drawing.Size(180, 15)
            Me.lblPrice.TabIndex = 9
            Me.lblPrice.Text = "Price (PHP)"
            '
            'txtPrice
            '
            Me.txtPrice.BackColor = System.Drawing.Color.White
            Me.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtPrice.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtPrice.Location = New System.Drawing.Point(29, 317)
            Me.txtPrice.Name = "txtPrice"
            Me.txtPrice.Size = New System.Drawing.Size(196, 22)
            Me.txtPrice.TabIndex = 10
            '
            'lblStock
            '
            Me.lblStock.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblStock.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblStock.Location = New System.Drawing.Point(242, 292)
            Me.lblStock.Name = "lblStock"
            Me.lblStock.Size = New System.Drawing.Size(180, 15)
            Me.lblStock.TabIndex = 11
            Me.lblStock.Text = "Stock Quantity"
            '
            'txtStock
            '
            Me.txtStock.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtStock.BackColor = System.Drawing.Color.White
            Me.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtStock.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtStock.Location = New System.Drawing.Point(247, 317)
            Me.txtStock.Name = "txtStock"
            Me.txtStock.Size = New System.Drawing.Size(200, 22)
            Me.txtStock.TabIndex = 12
            '
            'lblImage
            '
            Me.lblImage.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblImage.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblImage.Location = New System.Drawing.Point(24, 356)
            Me.lblImage.Name = "lblImage"
            Me.lblImage.Size = New System.Drawing.Size(180, 15)
            Me.lblImage.TabIndex = 13
            Me.lblImage.Text = "Product Image"
            '
            'pnlPreviewHost
            '
            Me.pnlPreviewHost.BackColor = System.Drawing.Color.White
            Me.pnlPreviewHost.Controls.Add(Me.picPreview)
            Me.pnlPreviewHost.Location = New System.Drawing.Point(24, 378)
            Me.pnlPreviewHost.Name = "pnlPreviewHost"
            Me.pnlPreviewHost.Padding = New System.Windows.Forms.Padding(4)
            Me.pnlPreviewHost.Size = New System.Drawing.Size(72, 72)
            Me.pnlPreviewHost.TabIndex = 14
            '
            'picPreview
            '
            Me.picPreview.BackColor = System.Drawing.Color.White
            Me.picPreview.Dock = System.Windows.Forms.DockStyle.Fill
            Me.picPreview.Location = New System.Drawing.Point(4, 4)
            Me.picPreview.Name = "picPreview"
            Me.picPreview.Size = New System.Drawing.Size(64, 64)
            Me.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.picPreview.TabIndex = 0
            Me.picPreview.TabStop = False
            '
            'txtImagePath
            '
            Me.txtImagePath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtImagePath.BackColor = System.Drawing.Color.FromArgb(242, 242, 242)
            Me.txtImagePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.txtImagePath.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtImagePath.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.txtImagePath.Location = New System.Drawing.Point(113, 383)
            Me.txtImagePath.Name = "txtImagePath"
            Me.txtImagePath.ReadOnly = True
            Me.txtImagePath.Size = New System.Drawing.Size(334, 20)
            Me.txtImagePath.TabIndex = 15
            Me.txtImagePath.TabStop = False
            '
            'btnBrowseImage
            '
            Me.btnBrowseImage.Location = New System.Drawing.Point(108, 414)
            Me.btnBrowseImage.Name = "btnBrowseImage"
            Me.btnBrowseImage.Size = New System.Drawing.Size(124, 32)
            Me.btnBrowseImage.TabIndex = 16
            Me.btnBrowseImage.Text = "Browse Image..."
            '
            'btnClearImage
            '
            Me.btnClearImage.Location = New System.Drawing.Point(240, 414)
            Me.btnClearImage.Name = "btnClearImage"
            Me.btnClearImage.Size = New System.Drawing.Size(96, 32)
            Me.btnClearImage.TabIndex = 17
            Me.btnClearImage.Text = "Remove"
            '
            'chkIsActive
            '
            Me.chkIsActive.AutoSize = True
            Me.chkIsActive.Checked = True
            Me.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkIsActive.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.chkIsActive.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.chkIsActive.Location = New System.Drawing.Point(24, 466)
            Me.chkIsActive.Name = "chkIsActive"
            Me.chkIsActive.Size = New System.Drawing.Size(184, 22)
            Me.chkIsActive.TabIndex = 18
            Me.chkIsActive.Text = "Available for sale (Active)"
            Me.chkIsActive.UseVisualStyleBackColor = True
            '
            'lblStatus
            '
            Me.lblStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblStatus.Font = New System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblStatus.Location = New System.Drawing.Point(24, 498)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Padding = New System.Windows.Forms.Padding(10, 6, 10, 6)
            Me.lblStatus.Size = New System.Drawing.Size(428, 44)
            Me.lblStatus.TabIndex = 19
            Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblStatus.Visible = False
            '
            'tlpActionButtons
            '
            Me.tlpActionButtons.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.tlpActionButtons.ColumnCount = 2
            Me.tlpActionButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
            Me.tlpActionButtons.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
            Me.tlpActionButtons.Controls.Add(Me.btnAddProduct, 0, 0)
            Me.tlpActionButtons.Controls.Add(Me.btnEditProduct, 1, 0)
            Me.tlpActionButtons.Controls.Add(Me.btnDeleteProduct, 0, 1)
            Me.tlpActionButtons.Controls.Add(Me.btnClearForm, 1, 1)
            Me.tlpActionButtons.Location = New System.Drawing.Point(24, 554)
            Me.tlpActionButtons.Name = "tlpActionButtons"
            Me.tlpActionButtons.RowCount = 2
            Me.tlpActionButtons.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
            Me.tlpActionButtons.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
            Me.tlpActionButtons.Size = New System.Drawing.Size(428, 86)
            Me.tlpActionButtons.TabIndex = 20
            '
            'btnAddProduct
            '
            Me.btnAddProduct.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnAddProduct.Location = New System.Drawing.Point(0, 0)
            Me.btnAddProduct.Margin = New System.Windows.Forms.Padding(0, 0, 6, 8)
            Me.btnAddProduct.Name = "btnAddProduct"
            Me.btnAddProduct.Size = New System.Drawing.Size(208, 35)
            Me.btnAddProduct.TabIndex = 0
            Me.btnAddProduct.Text = "Add"
            '
            'btnEditProduct
            '
            Me.btnEditProduct.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnEditProduct.Location = New System.Drawing.Point(220, 0)
            Me.btnEditProduct.Margin = New System.Windows.Forms.Padding(6, 0, 0, 8)
            Me.btnEditProduct.Name = "btnEditProduct"
            Me.btnEditProduct.Size = New System.Drawing.Size(208, 35)
            Me.btnEditProduct.TabIndex = 1
            Me.btnEditProduct.Text = "Edit"
            '
            'btnDeleteProduct
            '
            Me.btnDeleteProduct.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnDeleteProduct.Location = New System.Drawing.Point(0, 43)
            Me.btnDeleteProduct.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.btnDeleteProduct.Name = "btnDeleteProduct"
            Me.btnDeleteProduct.Size = New System.Drawing.Size(208, 43)
            Me.btnDeleteProduct.TabIndex = 2
            Me.btnDeleteProduct.Text = "Delete"
            '
            'btnClearForm
            '
            Me.btnClearForm.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnClearForm.Location = New System.Drawing.Point(220, 43)
            Me.btnClearForm.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
            Me.btnClearForm.Name = "btnClearForm"
            Me.btnClearForm.Size = New System.Drawing.Size(208, 43)
            Me.btnClearForm.TabIndex = 3
            Me.btnClearForm.Text = "Clear"
            '
            'ProductsView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.Controls.Add(Me.tlpBody)
            Me.Controls.Add(Me.pnlTopBar)
            Me.Name = "ProductsView"
            Me.Size = New System.Drawing.Size(1360, 780)
            Me.pnlTopBar.ResumeLayout(False)
            Me.pnlTopBar.PerformLayout()
            Me.tlpBody.ResumeLayout(False)
            Me.pnlGridCard.ResumeLayout(False)
            CType(Me.dgvProducts, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlEditorCard.ResumeLayout(False)
            Me.pnlEditorCard.PerformLayout()
            Me.pnlPreviewHost.ResumeLayout(False)
            CType(Me.picPreview, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tlpActionButtons.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblSearchCaption As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents cmbCategoryFilter As System.Windows.Forms.ComboBox
        Friend WithEvents btnSearch As System.Windows.Forms.Button
        Friend WithEvents btnClearFilters As System.Windows.Forms.Button
        Friend WithEvents tlpBody As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlGridCard As System.Windows.Forms.Panel
        Friend WithEvents dgvProducts As System.Windows.Forms.DataGridView
        Friend WithEvents pnlEditorCard As System.Windows.Forms.Panel
        Friend WithEvents lblEditorTitle As System.Windows.Forms.Label
        Friend WithEvents lblProductId As System.Windows.Forms.Label
        Friend WithEvents txtProductId As System.Windows.Forms.TextBox
        Friend WithEvents lblProductName As System.Windows.Forms.Label
        Friend WithEvents txtProductName As System.Windows.Forms.TextBox
        Friend WithEvents lblProductDescription As System.Windows.Forms.Label
        Friend WithEvents txtProductDescription As System.Windows.Forms.TextBox
        Friend WithEvents lblCategory As System.Windows.Forms.Label
        Friend WithEvents cmbCategory As System.Windows.Forms.ComboBox
        Friend WithEvents lblPrice As System.Windows.Forms.Label
        Friend WithEvents txtPrice As System.Windows.Forms.TextBox
        Friend WithEvents lblStock As System.Windows.Forms.Label
        Friend WithEvents txtStock As System.Windows.Forms.TextBox
        Friend WithEvents lblImage As System.Windows.Forms.Label
        Friend WithEvents pnlPreviewHost As System.Windows.Forms.Panel
        Friend WithEvents picPreview As System.Windows.Forms.PictureBox
        Friend WithEvents txtImagePath As System.Windows.Forms.TextBox
        Friend WithEvents btnBrowseImage As System.Windows.Forms.Button
        Friend WithEvents btnClearImage As System.Windows.Forms.Button
        Friend WithEvents chkIsActive As System.Windows.Forms.CheckBox
        Friend WithEvents lblStatus As System.Windows.Forms.Label
        Friend WithEvents tlpActionButtons As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents btnAddProduct As System.Windows.Forms.Button
        Friend WithEvents btnEditProduct As System.Windows.Forms.Button
        Friend WithEvents btnDeleteProduct As System.Windows.Forms.Button
        Friend WithEvents btnClearForm As System.Windows.Forms.Button
    End Class
End Namespace
