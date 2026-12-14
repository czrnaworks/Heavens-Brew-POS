Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class POSView
        Inherits System.Windows.Forms.UserControl

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing Then
                    DisposeSearchIcon()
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
            Me.tlpRoot = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlCatalogSide = New System.Windows.Forms.Panel()
            Me.lblEmptyCatalog = New System.Windows.Forms.Label()
            Me.flpProducts = New System.Windows.Forms.FlowLayoutPanel()
            Me.pnlCatalogHeader = New System.Windows.Forms.Panel()
            Me.flpCategories = New System.Windows.Forms.FlowLayoutPanel()
            Me.pnlSearchBox = New System.Windows.Forms.Panel()
            Me.picSearchIcon = New System.Windows.Forms.PictureBox()
            Me.btnClearSearch = New System.Windows.Forms.Button()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.pnlOrderSide = New System.Windows.Forms.Panel()
            Me.lblEmptyCart = New System.Windows.Forms.Label()
            Me.flpCartItems = New System.Windows.Forms.FlowLayoutPanel()
            Me.pnlOrderFooter = New System.Windows.Forms.Panel()
            Me.btnContinuePayment = New System.Windows.Forms.Button()
            Me.lblGrandTotalValue = New System.Windows.Forms.Label()
            Me.lblGrandTotalCaption = New System.Windows.Forms.Label()
            Me.pnlTotalDivider = New System.Windows.Forms.Panel()
            Me.lblSubtotalValue = New System.Windows.Forms.Label()
            Me.lblSubtotalCaption = New System.Windows.Forms.Label()
            Me.lblTotalItemsValue = New System.Windows.Forms.Label()
            Me.lblTotalItemsCaption = New System.Windows.Forms.Label()
            Me.pnlOrderHeader = New System.Windows.Forms.Panel()
            Me.pnlOrderTypeTrack = New System.Windows.Forms.Panel()
            Me.tlpOrderType = New System.Windows.Forms.TableLayoutPanel()
            Me.btnDineIn = New System.Windows.Forms.Button()
            Me.btnTakeout = New System.Windows.Forms.Button()
            Me.btnClearOrder = New System.Windows.Forms.Button()
            Me.lblOrderId = New System.Windows.Forms.Label()
            Me.lblOrderTitle = New System.Windows.Forms.Label()
            Me.tlpRoot.SuspendLayout()
            Me.pnlCatalogSide.SuspendLayout()
            Me.pnlCatalogHeader.SuspendLayout()
            Me.pnlSearchBox.SuspendLayout()
            CType(Me.picSearchIcon, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlOrderSide.SuspendLayout()
            Me.pnlOrderFooter.SuspendLayout()
            Me.pnlOrderHeader.SuspendLayout()
            Me.pnlOrderTypeTrack.SuspendLayout()
            Me.tlpOrderType.SuspendLayout()
            Me.SuspendLayout()
            '
            'tlpRoot
            '
            Me.tlpRoot.ColumnCount = 2
            Me.tlpRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.0F))
            Me.tlpRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.0F))
            Me.tlpRoot.Controls.Add(Me.pnlCatalogSide, 0, 0)
            Me.tlpRoot.Controls.Add(Me.pnlOrderSide, 1, 0)
            Me.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpRoot.Location = New System.Drawing.Point(0, 0)
            Me.tlpRoot.Margin = New System.Windows.Forms.Padding(0)
            Me.tlpRoot.Name = "tlpRoot"
            Me.tlpRoot.RowCount = 1
            Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
            Me.tlpRoot.Size = New System.Drawing.Size(1360, 780)
            Me.tlpRoot.TabIndex = 0
            '
            'pnlCatalogSide
            '
            Me.pnlCatalogSide.BackColor = System.Drawing.Color.White
            Me.pnlCatalogSide.Controls.Add(Me.lblEmptyCatalog)
            Me.pnlCatalogSide.Controls.Add(Me.flpProducts)
            Me.pnlCatalogSide.Controls.Add(Me.pnlCatalogHeader)
            Me.pnlCatalogSide.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlCatalogSide.Location = New System.Drawing.Point(0, 0)
            Me.pnlCatalogSide.Margin = New System.Windows.Forms.Padding(0)
            Me.pnlCatalogSide.Name = "pnlCatalogSide"
            Me.pnlCatalogSide.Size = New System.Drawing.Size(924, 780)
            Me.pnlCatalogSide.TabIndex = 0
            '
            'pnlCatalogHeader
            '
            Me.pnlCatalogHeader.BackColor = System.Drawing.Color.White
            Me.pnlCatalogHeader.Controls.Add(Me.pnlSearchBox)
            Me.pnlCatalogHeader.Controls.Add(Me.flpCategories)
            Me.pnlCatalogHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlCatalogHeader.Location = New System.Drawing.Point(0, 0)
            Me.pnlCatalogHeader.Name = "pnlCatalogHeader"
            Me.pnlCatalogHeader.Size = New System.Drawing.Size(924, 62)
            Me.pnlCatalogHeader.TabIndex = 0
            '
            'flpCategories
            '
            Me.flpCategories.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.flpCategories.BackColor = System.Drawing.Color.White
            Me.flpCategories.Location = New System.Drawing.Point(24, 15)
            Me.flpCategories.Name = "flpCategories"
            Me.flpCategories.Size = New System.Drawing.Size(580, 34)
            Me.flpCategories.TabIndex = 0
            Me.flpCategories.WrapContents = False
            '
            'pnlSearchBox
            '
            Me.pnlSearchBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlSearchBox.BackColor = System.Drawing.Color.FromArgb(247, 247, 247)
            Me.pnlSearchBox.Controls.Add(Me.btnClearSearch)
            Me.pnlSearchBox.Controls.Add(Me.txtSearch)
            Me.pnlSearchBox.Controls.Add(Me.picSearchIcon)
            Me.pnlSearchBox.Location = New System.Drawing.Point(620, 14)
            Me.pnlSearchBox.Name = "pnlSearchBox"
            Me.pnlSearchBox.Size = New System.Drawing.Size(280, 34)
            Me.pnlSearchBox.TabIndex = 1
            '
            'picSearchIcon
            '
            Me.picSearchIcon.BackColor = System.Drawing.Color.FromArgb(247, 247, 247)
            Me.picSearchIcon.Location = New System.Drawing.Point(10, 10)
            Me.picSearchIcon.Name = "picSearchIcon"
            Me.picSearchIcon.Size = New System.Drawing.Size(14, 14)
            Me.picSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.picSearchIcon.TabIndex = 0
            Me.picSearchIcon.TabStop = False
            '
            'txtSearch
            '
            Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSearch.BackColor = System.Drawing.Color.FromArgb(247, 247, 247)
            Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.txtSearch.Location = New System.Drawing.Point(32, 8)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(216, 18)
            Me.txtSearch.TabIndex = 1
            '
            'btnClearSearch
            '
            Me.btnClearSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnClearSearch.BackColor = System.Drawing.Color.FromArgb(247, 247, 247)
            Me.btnClearSearch.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnClearSearch.FlatAppearance.BorderSize = 0
            Me.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnClearSearch.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.btnClearSearch.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.btnClearSearch.Location = New System.Drawing.Point(250, 4)
            Me.btnClearSearch.Name = "btnClearSearch"
            Me.btnClearSearch.Size = New System.Drawing.Size(26, 26)
            Me.btnClearSearch.TabIndex = 2
            Me.btnClearSearch.Text = "×"
            Me.btnClearSearch.Visible = False
            '
            'flpProducts
            '
            Me.flpProducts.AutoScroll = True
            Me.flpProducts.BackColor = System.Drawing.Color.White
            Me.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpProducts.Location = New System.Drawing.Point(0, 62)
            Me.flpProducts.Name = "flpProducts"
            Me.flpProducts.Padding = New System.Windows.Forms.Padding(24, 6, 8, 20)
            Me.flpProducts.Size = New System.Drawing.Size(924, 718)
            Me.flpProducts.TabIndex = 1
            '
            'lblEmptyCatalog
            '
            Me.lblEmptyCatalog.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblEmptyCatalog.BackColor = System.Drawing.Color.White
            Me.lblEmptyCatalog.Font = New System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblEmptyCatalog.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblEmptyCatalog.Location = New System.Drawing.Point(24, 160)
            Me.lblEmptyCatalog.Name = "lblEmptyCatalog"
            Me.lblEmptyCatalog.Size = New System.Drawing.Size(876, 48)
            Me.lblEmptyCatalog.TabIndex = 2
            Me.lblEmptyCatalog.Text = "No active menu items match this search."
            Me.lblEmptyCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblEmptyCatalog.Visible = False
            '
            'pnlOrderSide
            '
            Me.pnlOrderSide.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.pnlOrderSide.Controls.Add(Me.lblEmptyCart)
            Me.pnlOrderSide.Controls.Add(Me.flpCartItems)
            Me.pnlOrderSide.Controls.Add(Me.pnlOrderFooter)
            Me.pnlOrderSide.Controls.Add(Me.pnlOrderHeader)
            Me.pnlOrderSide.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlOrderSide.Location = New System.Drawing.Point(924, 0)
            Me.pnlOrderSide.Margin = New System.Windows.Forms.Padding(0)
            Me.pnlOrderSide.Name = "pnlOrderSide"
            Me.pnlOrderSide.Padding = New System.Windows.Forms.Padding(1, 0, 0, 0)
            Me.pnlOrderSide.Size = New System.Drawing.Size(436, 780)
            Me.pnlOrderSide.TabIndex = 1
            '
            'pnlOrderHeader
            '
            Me.pnlOrderHeader.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.pnlOrderHeader.Controls.Add(Me.pnlOrderTypeTrack)
            Me.pnlOrderHeader.Controls.Add(Me.btnClearOrder)
            Me.pnlOrderHeader.Controls.Add(Me.lblOrderId)
            Me.pnlOrderHeader.Controls.Add(Me.lblOrderTitle)
            Me.pnlOrderHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlOrderHeader.Location = New System.Drawing.Point(1, 0)
            Me.pnlOrderHeader.Name = "pnlOrderHeader"
            Me.pnlOrderHeader.Size = New System.Drawing.Size(435, 100)
            Me.pnlOrderHeader.TabIndex = 0
            '
            'lblOrderTitle
            '
            Me.lblOrderTitle.AutoSize = True
            Me.lblOrderTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblOrderTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblOrderTitle.Location = New System.Drawing.Point(20, 15)
            Me.lblOrderTitle.Name = "lblOrderTitle"
            Me.lblOrderTitle.Size = New System.Drawing.Size(58, 21)
            Me.lblOrderTitle.TabIndex = 0
            Me.lblOrderTitle.Text = "Order"
            '
            'lblOrderId
            '
            Me.lblOrderId.AutoSize = True
            Me.lblOrderId.Font = New System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblOrderId.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblOrderId.Location = New System.Drawing.Point(82, 18)
            Me.lblOrderId.Name = "lblOrderId"
            Me.lblOrderId.Size = New System.Drawing.Size(58, 15)
            Me.lblOrderId.TabIndex = 1
            Me.lblOrderId.Text = "#HB-001"
            '
            'btnClearOrder
            '
            Me.btnClearOrder.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnClearOrder.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.btnClearOrder.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnClearOrder.FlatAppearance.BorderSize = 0
            Me.btnClearOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnClearOrder.Font = New System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.btnClearOrder.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.btnClearOrder.Location = New System.Drawing.Point(340, 12)
            Me.btnClearOrder.Name = "btnClearOrder"
            Me.btnClearOrder.Size = New System.Drawing.Size(76, 26)
            Me.btnClearOrder.TabIndex = 2
            Me.btnClearOrder.Text = "Clear"
            Me.btnClearOrder.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.btnClearOrder.UseVisualStyleBackColor = False
            '
            'pnlOrderTypeTrack
            '
            Me.pnlOrderTypeTrack.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlOrderTypeTrack.BackColor = System.Drawing.Color.FromArgb(238, 238, 238)
            Me.pnlOrderTypeTrack.Controls.Add(Me.tlpOrderType)
            Me.pnlOrderTypeTrack.Location = New System.Drawing.Point(20, 50)
            Me.pnlOrderTypeTrack.Name = "pnlOrderTypeTrack"
            Me.pnlOrderTypeTrack.Padding = New System.Windows.Forms.Padding(3)
            Me.pnlOrderTypeTrack.Size = New System.Drawing.Size(395, 36)
            Me.pnlOrderTypeTrack.TabIndex = 3
            '
            'tlpOrderType
            '
            Me.tlpOrderType.BackColor = System.Drawing.Color.FromArgb(238, 238, 238)
            Me.tlpOrderType.ColumnCount = 2
            Me.tlpOrderType.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
            Me.tlpOrderType.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
            Me.tlpOrderType.Controls.Add(Me.btnDineIn, 0, 0)
            Me.tlpOrderType.Controls.Add(Me.btnTakeout, 1, 0)
            Me.tlpOrderType.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpOrderType.Location = New System.Drawing.Point(3, 3)
            Me.tlpOrderType.Name = "tlpOrderType"
            Me.tlpOrderType.RowCount = 1
            Me.tlpOrderType.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
            Me.tlpOrderType.Size = New System.Drawing.Size(389, 30)
            Me.tlpOrderType.TabIndex = 0
            '
            'btnDineIn
            '
            Me.btnDineIn.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnDineIn.Location = New System.Drawing.Point(0, 0)
            Me.btnDineIn.Margin = New System.Windows.Forms.Padding(0, 0, 2, 0)
            Me.btnDineIn.Name = "btnDineIn"
            Me.btnDineIn.Size = New System.Drawing.Size(192, 30)
            Me.btnDineIn.TabIndex = 0
            Me.btnDineIn.Text = "Dine-in"
            '
            'btnTakeout
            '
            Me.btnTakeout.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnTakeout.Location = New System.Drawing.Point(196, 0)
            Me.btnTakeout.Margin = New System.Windows.Forms.Padding(2, 0, 0, 0)
            Me.btnTakeout.Name = "btnTakeout"
            Me.btnTakeout.Size = New System.Drawing.Size(193, 30)
            Me.btnTakeout.TabIndex = 1
            Me.btnTakeout.Text = "Takeout"
            '
            'flpCartItems
            '
            Me.flpCartItems.AutoScroll = True
            Me.flpCartItems.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.flpCartItems.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpCartItems.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
            Me.flpCartItems.Location = New System.Drawing.Point(1, 100)
            Me.flpCartItems.Name = "flpCartItems"
            Me.flpCartItems.Padding = New System.Windows.Forms.Padding(16, 4, 16, 8)
            Me.flpCartItems.Size = New System.Drawing.Size(435, 502)
            Me.flpCartItems.TabIndex = 1
            Me.flpCartItems.WrapContents = False
            '
            'lblEmptyCart
            '
            Me.lblEmptyCart.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblEmptyCart.BackColor = System.Drawing.Color.FromArgb(250, 250, 250)
            Me.lblEmptyCart.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblEmptyCart.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblEmptyCart.Location = New System.Drawing.Point(24, 240)
            Me.lblEmptyCart.Name = "lblEmptyCart"
            Me.lblEmptyCart.Size = New System.Drawing.Size(388, 52)
            Me.lblEmptyCart.TabIndex = 3
            Me.lblEmptyCart.Text = "No items in order" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Select any item from the menu to add it."
            Me.lblEmptyCart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'pnlOrderFooter
            '
            Me.pnlOrderFooter.BackColor = System.Drawing.Color.White
            Me.pnlOrderFooter.Controls.Add(Me.btnContinuePayment)
            Me.pnlOrderFooter.Controls.Add(Me.lblGrandTotalValue)
            Me.pnlOrderFooter.Controls.Add(Me.lblGrandTotalCaption)
            Me.pnlOrderFooter.Controls.Add(Me.pnlTotalDivider)
            Me.pnlOrderFooter.Controls.Add(Me.lblSubtotalValue)
            Me.pnlOrderFooter.Controls.Add(Me.lblSubtotalCaption)
            Me.pnlOrderFooter.Controls.Add(Me.lblTotalItemsValue)
            Me.pnlOrderFooter.Controls.Add(Me.lblTotalItemsCaption)
            Me.pnlOrderFooter.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.pnlOrderFooter.Location = New System.Drawing.Point(1, 602)
            Me.pnlOrderFooter.Name = "pnlOrderFooter"
            Me.pnlOrderFooter.Size = New System.Drawing.Size(435, 178)
            Me.pnlOrderFooter.TabIndex = 2
            '
            'lblTotalItemsCaption
            '
            Me.lblTotalItemsCaption.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTotalItemsCaption.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblTotalItemsCaption.Location = New System.Drawing.Point(20, 14)
            Me.lblTotalItemsCaption.Name = "lblTotalItemsCaption"
            Me.lblTotalItemsCaption.Size = New System.Drawing.Size(140, 20)
            Me.lblTotalItemsCaption.TabIndex = 0
            Me.lblTotalItemsCaption.Text = "Items"
            '
            'lblTotalItemsValue
            '
            Me.lblTotalItemsValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTotalItemsValue.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTotalItemsValue.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTotalItemsValue.Location = New System.Drawing.Point(275, 14)
            Me.lblTotalItemsValue.Name = "lblTotalItemsValue"
            Me.lblTotalItemsValue.Size = New System.Drawing.Size(140, 20)
            Me.lblTotalItemsValue.TabIndex = 1
            Me.lblTotalItemsValue.Text = "0"
            Me.lblTotalItemsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'lblSubtotalCaption
            '
            Me.lblSubtotalCaption.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSubtotalCaption.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblSubtotalCaption.Location = New System.Drawing.Point(20, 38)
            Me.lblSubtotalCaption.Name = "lblSubtotalCaption"
            Me.lblSubtotalCaption.Size = New System.Drawing.Size(140, 20)
            Me.lblSubtotalCaption.TabIndex = 2
            Me.lblSubtotalCaption.Text = "Subtotal"
            '
            'lblSubtotalValue
            '
            Me.lblSubtotalValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblSubtotalValue.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSubtotalValue.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblSubtotalValue.Location = New System.Drawing.Point(275, 38)
            Me.lblSubtotalValue.Name = "lblSubtotalValue"
            Me.lblSubtotalValue.Size = New System.Drawing.Size(140, 20)
            Me.lblSubtotalValue.TabIndex = 3
            Me.lblSubtotalValue.Text = "₱0.00"
            Me.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'pnlTotalDivider
            '
            Me.pnlTotalDivider.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.pnlTotalDivider.BackColor = System.Drawing.Color.FromArgb(234, 234, 234)
            Me.pnlTotalDivider.Location = New System.Drawing.Point(20, 66)
            Me.pnlTotalDivider.Name = "pnlTotalDivider"
            Me.pnlTotalDivider.Size = New System.Drawing.Size(395, 1)
            Me.pnlTotalDivider.TabIndex = 4
            '
            'lblGrandTotalCaption
            '
            Me.lblGrandTotalCaption.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblGrandTotalCaption.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblGrandTotalCaption.Location = New System.Drawing.Point(20, 78)
            Me.lblGrandTotalCaption.Name = "lblGrandTotalCaption"
            Me.lblGrandTotalCaption.Size = New System.Drawing.Size(150, 28)
            Me.lblGrandTotalCaption.TabIndex = 5
            Me.lblGrandTotalCaption.Text = "Total"
            '
            'lblGrandTotalValue
            '
            Me.lblGrandTotalValue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblGrandTotalValue.Font = New System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblGrandTotalValue.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblGrandTotalValue.Location = New System.Drawing.Point(215, 74)
            Me.lblGrandTotalValue.Name = "lblGrandTotalValue"
            Me.lblGrandTotalValue.Size = New System.Drawing.Size(200, 32)
            Me.lblGrandTotalValue.TabIndex = 6
            Me.lblGrandTotalValue.Text = "₱0.00"
            Me.lblGrandTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'btnContinuePayment
            '
            Me.btnContinuePayment.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnContinuePayment.Location = New System.Drawing.Point(20, 118)
            Me.btnContinuePayment.Name = "btnContinuePayment"
            Me.btnContinuePayment.Size = New System.Drawing.Size(395, 44)
            Me.btnContinuePayment.TabIndex = 7
            Me.btnContinuePayment.Text = "Continue to Payment"
            '
            'POSView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.Controls.Add(Me.tlpRoot)
            Me.Name = "POSView"
            Me.Size = New System.Drawing.Size(1360, 780)
            Me.tlpRoot.ResumeLayout(False)
            Me.pnlCatalogSide.ResumeLayout(False)
            Me.pnlCatalogHeader.ResumeLayout(False)
            Me.pnlSearchBox.ResumeLayout(False)
            Me.pnlSearchBox.PerformLayout()
            CType(Me.picSearchIcon, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlOrderSide.ResumeLayout(False)
            Me.pnlOrderFooter.ResumeLayout(False)
            Me.pnlOrderHeader.ResumeLayout(False)
            Me.pnlOrderHeader.PerformLayout()
            Me.pnlOrderTypeTrack.ResumeLayout(False)
            Me.tlpOrderType.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents tlpRoot As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlCatalogSide As System.Windows.Forms.Panel
        Friend WithEvents pnlCatalogHeader As System.Windows.Forms.Panel
        Friend WithEvents flpCategories As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents pnlSearchBox As System.Windows.Forms.Panel
        Friend WithEvents picSearchIcon As System.Windows.Forms.PictureBox
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents btnClearSearch As System.Windows.Forms.Button
        Friend WithEvents flpProducts As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblEmptyCatalog As System.Windows.Forms.Label
        Friend WithEvents pnlOrderSide As System.Windows.Forms.Panel
        Friend WithEvents pnlOrderHeader As System.Windows.Forms.Panel
        Friend WithEvents lblOrderTitle As System.Windows.Forms.Label
        Friend WithEvents lblOrderId As System.Windows.Forms.Label
        Friend WithEvents btnClearOrder As System.Windows.Forms.Button
        Friend WithEvents pnlOrderTypeTrack As System.Windows.Forms.Panel
        Friend WithEvents tlpOrderType As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents btnDineIn As System.Windows.Forms.Button
        Friend WithEvents btnTakeout As System.Windows.Forms.Button
        Friend WithEvents flpCartItems As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblEmptyCart As System.Windows.Forms.Label
        Friend WithEvents pnlOrderFooter As System.Windows.Forms.Panel
        Friend WithEvents lblTotalItemsCaption As System.Windows.Forms.Label
        Friend WithEvents lblTotalItemsValue As System.Windows.Forms.Label
        Friend WithEvents lblSubtotalCaption As System.Windows.Forms.Label
        Friend WithEvents lblSubtotalValue As System.Windows.Forms.Label
        Friend WithEvents pnlTotalDivider As System.Windows.Forms.Panel
        Friend WithEvents lblGrandTotalCaption As System.Windows.Forms.Label
        Friend WithEvents lblGrandTotalValue As System.Windows.Forms.Label
        Friend WithEvents btnContinuePayment As System.Windows.Forms.Button
    End Class
End Namespace
