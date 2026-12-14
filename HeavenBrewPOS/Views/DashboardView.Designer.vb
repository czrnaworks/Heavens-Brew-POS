Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Public Class DashboardView
        Inherits System.Windows.Forms.UserControl

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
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
            Me.lblReportingDate = New System.Windows.Forms.Label()
            Me.btnRefresh = New System.Windows.Forms.Button()
            Me.tlpKpis = New System.Windows.Forms.TableLayoutPanel()
            Me.cardTotalSales = New HeavenBrewPOS.Controls.SummaryCard()
            Me.cardCompletedOrders = New HeavenBrewPOS.Controls.SummaryCard()
            Me.cardAvgOrder = New HeavenBrewPOS.Controls.SummaryCard()
            Me.cardLowStock = New HeavenBrewPOS.Controls.SummaryCard()
            Me.tlpDetails = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlBestSellersCard = New System.Windows.Forms.Panel()
            Me.pnlBestSellerChart = New System.Windows.Forms.Panel()
            Me.lblBestSellersTitle = New System.Windows.Forms.Label()
            Me.pnlRecentCard = New System.Windows.Forms.Panel()
            Me.lblEmptyRecent = New System.Windows.Forms.Label()
            Me.dgvRecentTransactions = New System.Windows.Forms.DataGridView()
            Me.lblRecentTitle = New System.Windows.Forms.Label()
            Me.pnlTopBar.SuspendLayout()
            Me.tlpKpis.SuspendLayout()
            Me.tlpDetails.SuspendLayout()
            Me.pnlBestSellersCard.SuspendLayout()
            Me.pnlRecentCard.SuspendLayout()
            CType(Me.dgvRecentTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlTopBar
            '
            Me.pnlTopBar.BackColor = System.Drawing.Color.White
            Me.pnlTopBar.Controls.Add(Me.btnRefresh)
            Me.pnlTopBar.Controls.Add(Me.lblReportingDate)
            Me.pnlTopBar.Controls.Add(Me.lblTitle)
            Me.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlTopBar.Location = New System.Drawing.Point(0, 0)
            Me.pnlTopBar.Name = "pnlTopBar"
            Me.pnlTopBar.Size = New System.Drawing.Size(1360, 60)
            Me.pnlTopBar.TabIndex = 0
            '
            'lblTitle
            '
            Me.lblTitle.AutoSize = True
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblTitle.Location = New System.Drawing.Point(24, 15)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(156, 28)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Sales Overview"
            '
            'lblReportingDate
            '
            Me.lblReportingDate.AutoSize = True
            Me.lblReportingDate.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblReportingDate.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblReportingDate.Location = New System.Drawing.Point(194, 22)
            Me.lblReportingDate.Name = "lblReportingDate"
            Me.lblReportingDate.Size = New System.Drawing.Size(180, 16)
            Me.lblReportingDate.TabIndex = 1
            Me.lblReportingDate.Text = "Today"
            '
            'btnRefresh
            '
            Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnRefresh.Location = New System.Drawing.Point(1240, 14)
            Me.btnRefresh.Name = "btnRefresh"
            Me.btnRefresh.Size = New System.Drawing.Size(96, 32)
            Me.btnRefresh.TabIndex = 2
            Me.btnRefresh.Text = "Refresh"
            '
            'tlpKpis
            '
            Me.tlpKpis.BackColor = System.Drawing.Color.White
            Me.tlpKpis.ColumnCount = 4
            Me.tlpKpis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.0F))
            Me.tlpKpis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.0F))
            Me.tlpKpis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0F))
            Me.tlpKpis.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.0F))
            Me.tlpKpis.Controls.Add(Me.cardTotalSales, 0, 0)
            Me.tlpKpis.Controls.Add(Me.cardCompletedOrders, 1, 0)
            Me.tlpKpis.Controls.Add(Me.cardAvgOrder, 2, 0)
            Me.tlpKpis.Controls.Add(Me.cardLowStock, 3, 0)
            Me.tlpKpis.Dock = System.Windows.Forms.DockStyle.Top
            Me.tlpKpis.Location = New System.Drawing.Point(0, 60)
            Me.tlpKpis.Name = "tlpKpis"
            Me.tlpKpis.Padding = New System.Windows.Forms.Padding(8, 2, 8, 2)
            Me.tlpKpis.RowCount = 1
            Me.tlpKpis.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
            Me.tlpKpis.Size = New System.Drawing.Size(1360, 118)
            Me.tlpKpis.TabIndex = 1
            '
            'cardTotalSales
            '
            Me.cardTotalSales.BackColor = System.Drawing.Color.White
            Me.cardTotalSales.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardTotalSales.Location = New System.Drawing.Point(8, 2)
            Me.cardTotalSales.Margin = New System.Windows.Forms.Padding(0)
            Me.cardTotalSales.Name = "cardTotalSales"
            Me.cardTotalSales.Size = New System.Drawing.Size(363, 114)
            Me.cardTotalSales.TabIndex = 0
            '
            'cardCompletedOrders
            '
            Me.cardCompletedOrders.BackColor = System.Drawing.Color.White
            Me.cardCompletedOrders.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardCompletedOrders.Location = New System.Drawing.Point(371, 2)
            Me.cardCompletedOrders.Margin = New System.Windows.Forms.Padding(0)
            Me.cardCompletedOrders.Name = "cardCompletedOrders"
            Me.cardCompletedOrders.Size = New System.Drawing.Size(323, 114)
            Me.cardCompletedOrders.TabIndex = 1
            '
            'cardAvgOrder
            '
            Me.cardAvgOrder.BackColor = System.Drawing.Color.White
            Me.cardAvgOrder.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardAvgOrder.Location = New System.Drawing.Point(694, 2)
            Me.cardAvgOrder.Margin = New System.Windows.Forms.Padding(0)
            Me.cardAvgOrder.Name = "cardAvgOrder"
            Me.cardAvgOrder.Size = New System.Drawing.Size(336, 114)
            Me.cardAvgOrder.TabIndex = 2
            '
            'cardLowStock
            '
            Me.cardLowStock.BackColor = System.Drawing.Color.White
            Me.cardLowStock.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardLowStock.Location = New System.Drawing.Point(1030, 2)
            Me.cardLowStock.Margin = New System.Windows.Forms.Padding(0)
            Me.cardLowStock.Name = "cardLowStock"
            Me.cardLowStock.Size = New System.Drawing.Size(322, 114)
            Me.cardLowStock.TabIndex = 3
            '
            'tlpDetails
            '
            Me.tlpDetails.BackColor = System.Drawing.Color.White
            Me.tlpDetails.ColumnCount = 2
            Me.tlpDetails.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.0F))
            Me.tlpDetails.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.0F))
            Me.tlpDetails.Controls.Add(Me.pnlBestSellersCard, 0, 0)
            Me.tlpDetails.Controls.Add(Me.pnlRecentCard, 1, 0)
            Me.tlpDetails.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpDetails.Location = New System.Drawing.Point(0, 178)
            Me.tlpDetails.Name = "tlpDetails"
            Me.tlpDetails.Padding = New System.Windows.Forms.Padding(8, 12, 8, 16)
            Me.tlpDetails.RowCount = 1
            Me.tlpDetails.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
            Me.tlpDetails.Size = New System.Drawing.Size(1360, 602)
            Me.tlpDetails.TabIndex = 2
            '
            'pnlBestSellersCard
            '
            Me.pnlBestSellersCard.BackColor = System.Drawing.Color.White
            Me.pnlBestSellersCard.Controls.Add(Me.pnlBestSellerChart)
            Me.pnlBestSellersCard.Controls.Add(Me.lblBestSellersTitle)
            Me.pnlBestSellersCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBestSellersCard.Location = New System.Drawing.Point(8, 12)
            Me.pnlBestSellersCard.Margin = New System.Windows.Forms.Padding(0)
            Me.pnlBestSellersCard.Name = "pnlBestSellersCard"
            Me.pnlBestSellersCard.Padding = New System.Windows.Forms.Padding(20, 12, 28, 16)
            Me.pnlBestSellersCard.Size = New System.Drawing.Size(564, 574)
            Me.pnlBestSellersCard.TabIndex = 0
            '
            'lblBestSellersTitle
            '
            Me.lblBestSellersTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblBestSellersTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblBestSellersTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblBestSellersTitle.Location = New System.Drawing.Point(20, 12)
            Me.lblBestSellersTitle.Name = "lblBestSellersTitle"
            Me.lblBestSellersTitle.Size = New System.Drawing.Size(516, 32)
            Me.lblBestSellersTitle.TabIndex = 0
            Me.lblBestSellersTitle.Text = "Best-Selling Products Today"
            '
            'pnlBestSellerChart
            '
            Me.pnlBestSellerChart.BackColor = System.Drawing.Color.White
            Me.pnlBestSellerChart.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlBestSellerChart.Location = New System.Drawing.Point(20, 44)
            Me.pnlBestSellerChart.Name = "pnlBestSellerChart"
            Me.pnlBestSellerChart.Size = New System.Drawing.Size(516, 514)
            Me.pnlBestSellerChart.TabIndex = 1
            '
            'pnlRecentCard
            '
            Me.pnlRecentCard.BackColor = System.Drawing.Color.White
            Me.pnlRecentCard.Controls.Add(Me.lblEmptyRecent)
            Me.pnlRecentCard.Controls.Add(Me.dgvRecentTransactions)
            Me.pnlRecentCard.Controls.Add(Me.lblRecentTitle)
            Me.pnlRecentCard.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlRecentCard.Location = New System.Drawing.Point(572, 12)
            Me.pnlRecentCard.Margin = New System.Windows.Forms.Padding(0)
            Me.pnlRecentCard.Name = "pnlRecentCard"
            Me.pnlRecentCard.Padding = New System.Windows.Forms.Padding(28, 12, 20, 16)
            Me.pnlRecentCard.Size = New System.Drawing.Size(780, 574)
            Me.pnlRecentCard.TabIndex = 1
            '
            'lblRecentTitle
            '
            Me.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblRecentTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(15, 14, 14)
            Me.lblRecentTitle.Location = New System.Drawing.Point(28, 12)
            Me.lblRecentTitle.Name = "lblRecentTitle"
            Me.lblRecentTitle.Size = New System.Drawing.Size(732, 32)
            Me.lblRecentTitle.TabIndex = 0
            Me.lblRecentTitle.Text = "Recent Transactions"
            '
            'dgvRecentTransactions
            '
            Me.dgvRecentTransactions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvRecentTransactions.Location = New System.Drawing.Point(28, 44)
            Me.dgvRecentTransactions.Name = "dgvRecentTransactions"
            Me.dgvRecentTransactions.Size = New System.Drawing.Size(732, 514)
            Me.dgvRecentTransactions.TabIndex = 1
            '
            'lblEmptyRecent
            '
            Me.lblEmptyRecent.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblEmptyRecent.BackColor = System.Drawing.Color.White
            Me.lblEmptyRecent.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblEmptyRecent.ForeColor = System.Drawing.Color.FromArgb(102, 100, 102)
            Me.lblEmptyRecent.Location = New System.Drawing.Point(32, 140)
            Me.lblEmptyRecent.Name = "lblEmptyRecent"
            Me.lblEmptyRecent.Size = New System.Drawing.Size(716, 44)
            Me.lblEmptyRecent.TabIndex = 2
            Me.lblEmptyRecent.Text = "No transactions recorded yet."
            Me.lblEmptyRecent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblEmptyRecent.Visible = False
            '
            'DashboardView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.White
            Me.Controls.Add(Me.tlpDetails)
            Me.Controls.Add(Me.tlpKpis)
            Me.Controls.Add(Me.pnlTopBar)
            Me.Name = "DashboardView"
            Me.Size = New System.Drawing.Size(1360, 780)
            Me.pnlTopBar.ResumeLayout(False)
            Me.pnlTopBar.PerformLayout()
            Me.tlpKpis.ResumeLayout(False)
            Me.tlpDetails.ResumeLayout(False)
            Me.pnlBestSellersCard.ResumeLayout(False)
            Me.pnlRecentCard.ResumeLayout(False)
            CType(Me.dgvRecentTransactions, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents lblReportingDate As System.Windows.Forms.Label
        Friend WithEvents btnRefresh As System.Windows.Forms.Button
        Friend WithEvents tlpKpis As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardTotalSales As HeavenBrewPOS.Controls.SummaryCard
        Friend WithEvents cardCompletedOrders As HeavenBrewPOS.Controls.SummaryCard
        Friend WithEvents cardAvgOrder As HeavenBrewPOS.Controls.SummaryCard
        Friend WithEvents cardLowStock As HeavenBrewPOS.Controls.SummaryCard
        Friend WithEvents tlpDetails As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlBestSellersCard As System.Windows.Forms.Panel
        Friend WithEvents lblBestSellersTitle As System.Windows.Forms.Label
        Friend WithEvents pnlBestSellerChart As System.Windows.Forms.Panel
        Friend WithEvents pnlRecentCard As System.Windows.Forms.Panel
        Friend WithEvents lblRecentTitle As System.Windows.Forms.Label
        Friend WithEvents dgvRecentTransactions As System.Windows.Forms.DataGridView
        Friend WithEvents lblEmptyRecent As System.Windows.Forms.Label
    End Class
End Namespace
