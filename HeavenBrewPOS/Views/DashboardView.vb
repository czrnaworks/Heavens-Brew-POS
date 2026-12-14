Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Windows.Forms
Imports HeavenBrewPOS.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services

Namespace Views
    ''' <summary>
    ''' Editorial sales overview built on hairline-divided metrics, restrained 4px bar indicators,
    ''' and recent persisted transactions.
    ''' </summary>
    Public Class DashboardView
        Private _transactionService As TransactionService
        Private _receiptService As ReceiptService
        Private _currentBestSellers As List(Of BestSellerSummary) = New List(Of BestSellerSummary)()

        Public Sub New()
            InitializeComponent()
            If Not Me.DesignMode Then
                ThemeHelper.EnableDoubleBuffering(pnlBestSellerChart)
                ApplyTheme()
                ConfigureRecentGrid()
            End If
        End Sub

        Public Sub Initialize(transactionService As TransactionService, receiptService As ReceiptService)
            _transactionService = transactionService
            _receiptService = receiptService
            RefreshDashboard()
        End Sub

        Public Sub RefreshDashboard()
            If _transactionService Is Nothing Then
                Return
            End If

            Dim metrics As DashboardMetrics = _transactionService.GetDashboardMetrics(DateTime.Today)
            lblReportingDate.Text = "Today  ·  " & metrics.ReportingDate.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture)

            cardTotalSales.ShowRightDivider = True
            cardTotalSales.SetMetric(
                "Today's Total Sales",
                CurrencyHelper.FormatPeso(metrics.TotalSales),
                If(metrics.CompletedOrders = 0, "No sales recorded yet", "Gross revenue across today's orders"),
                highlightRed:=False,
                isLeadMetric:=True)

            cardCompletedOrders.ShowRightDivider = True
            cardCompletedOrders.SetMetric(
                "Completed Orders",
                metrics.CompletedOrders.ToString(CultureInfo.InvariantCulture),
                If(metrics.CompletedOrders = 1, "1 completed transaction", metrics.CompletedOrders.ToString() & " completed transactions"))

            cardAvgOrder.ShowRightDivider = True
            cardAvgOrder.SetMetric(
                "Average Order Value",
                CurrencyHelper.FormatPeso(metrics.AverageOrderValue),
                If(metrics.CompletedOrders = 0, "Waiting for first order", "Mean ticket value today"))

            cardLowStock.ShowRightDivider = False
            cardLowStock.SetMetric(
                "Low-Stock Products",
                metrics.LowStockCount.ToString(CultureInfo.InvariantCulture),
                "Active items at 5 units or fewer",
                highlightRed:=(metrics.LowStockCount > 0))

            _currentBestSellers = metrics.BestSellers
            pnlBestSellerChart.Invalidate()

            Dim dt As New DataTable()
            dt.Columns.Add("TransactionID", GetType(String))
            dt.Columns.Add("TimeFormatted", GetType(String))
            dt.Columns.Add("OrderType", GetType(String))
            dt.Columns.Add("ItemQty", GetType(Integer))
            dt.Columns.Add("TotalFormatted", GetType(String))

            For Each txn As Transaction In metrics.RecentTransactions
                dt.Rows.Add(
                    txn.TransactionID,
                    txn.TransactionDate.ToString("yyyy-MM-dd hh:mm tt", CultureInfo.InvariantCulture),
                    txn.OrderType,
                    txn.TotalItemQuantity,
                    CurrencyHelper.FormatPeso(txn.TotalAmount))
            Next

            dgvRecentTransactions.DataSource = dt
            lblEmptyRecent.Visible = (metrics.RecentTransactions.Count = 0)
            If lblEmptyRecent.Visible Then
                lblEmptyRecent.BringToFront()
            End If
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.White
            pnlTopBar.BackColor = ThemeHelper.White
            tlpKpis.BackColor = ThemeHelper.White
            tlpDetails.BackColor = ThemeHelper.White
            pnlBestSellersCard.BackColor = ThemeHelper.White
            pnlRecentCard.BackColor = ThemeHelper.White

            lblTitle.Font = ThemeHelper.CreatePageTitleFont()
            lblReportingDate.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Regular)
            lblReportingDate.ForeColor = ThemeHelper.MutedText
            lblBestSellersTitle.Font = ThemeHelper.CreateSectionHeadingFont()
            lblRecentTitle.Font = ThemeHelper.CreateSectionHeadingFont()
            lblEmptyRecent.Font = ThemeHelper.CreateWeightFont(9.0F, EditorialFontWeight.Regular)

            ThemeHelper.StyleSecondaryButton(btnRefresh)
            ThemeHelper.StyleDataGridView(dgvRecentTransactions)
        End Sub

        Private Sub ConfigureRecentGrid()
            dgvRecentTransactions.AutoGenerateColumns = False
            dgvRecentTransactions.Columns.Clear()

            dgvRecentTransactions.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colTxnId",
                .HeaderText = "Transaction ID",
                .DataPropertyName = "TransactionID",
                .FillWeight = 26
            })
            dgvRecentTransactions.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colTime",
                .HeaderText = "Date & Time",
                .DataPropertyName = "TimeFormatted",
                .FillWeight = 26
            })
            dgvRecentTransactions.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colOrderType",
                .HeaderText = "Order Type",
                .DataPropertyName = "OrderType",
                .MinimumWidth = 94,
                .FillWeight = 18
            })

            Dim qtyCol As New DataGridViewTextBoxColumn With {
                .Name = "colQty",
                .HeaderText = "Items",
                .DataPropertyName = "ItemQty",
                .FillWeight = 12
            }
            qtyCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            qtyCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvRecentTransactions.Columns.Add(qtyCol)

            Dim totalCol As New DataGridViewTextBoxColumn With {
                .Name = "colTotal",
                .HeaderText = "Total",
                .DataPropertyName = "TotalFormatted",
                .FillWeight = 20
            }
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            totalCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvRecentTransactions.Columns.Add(totalCol)
        End Sub

        ''' <summary>
        ''' Renders restrained 4px editorial horizontal bar indicators for today's best-selling items.
        ''' </summary>
        Private Sub pnlBestSellerChart_Paint(sender As Object, e As PaintEventArgs) Handles pnlBestSellerChart.Paint
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(ThemeHelper.White)

            If _currentBestSellers Is Nothing OrElse _currentBestSellers.Count = 0 Then
                Using emptyFont As Font = ThemeHelper.CreateBodyFont()
                    Using emptyBrush As New SolidBrush(ThemeHelper.MutedText)
                        Dim sf As New StringFormat() With {
                            .Alignment = StringAlignment.Center,
                            .LineAlignment = StringAlignment.Center
                        }
                        g.DrawString(
                            "No best-selling items yet today." & Environment.NewLine & "Completed orders appear here automatically.",
                            emptyFont,
                            emptyBrush,
                            New RectangleF(8, 36, pnlBestSellerChart.Width - 16, 84),
                            sf)
                    End Using
                End Using
                Return
            End If

            Dim maxQty As Integer = 1
            For Each item As BestSellerSummary In _currentBestSellers
                If item.QuantitySold > maxQty Then
                    maxQty = item.QuantitySold
                End If
            Next

            Dim topY As Integer = 12
            Dim rowHeight As Integer = 58
            Dim barWidthMax As Integer = Math.Max(120, pnlBestSellerChart.Width - 4)

            Using nameFont As Font = ThemeHelper.CreateWeightFont(9.25F, EditorialFontWeight.Medium),
                  metaFont As Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Regular),
                  primaryBrush As New SolidBrush(ThemeHelper.PrimaryBlack),
                  mutedBrush As New SolidBrush(ThemeHelper.MutedText),
                  trackBrush As New SolidBrush(ThemeHelper.RowRuleGray),
                  topBarBrush As New SolidBrush(ThemeHelper.AccentRed),
                  inkBarBrush As New SolidBrush(ThemeHelper.PrimaryBlack),
                  subtleBarBrush As New SolidBrush(ColorTranslator.FromHtml("#9E9C9E"))

                Dim rightAlign As New StringFormat() With {
                    .Alignment = StringAlignment.Far,
                    .LineAlignment = StringAlignment.Near
                }

                For idx As Integer = 0 To _currentBestSellers.Count - 1
                    Dim item As BestSellerSummary = _currentBestSellers(idx)
                    Dim y As Integer = topY + (idx * rowHeight)
                    If y + 40 > pnlBestSellerChart.Height Then
                        Exit For
                    End If

                    Dim rankLabel As String = (idx + 1).ToString() & ".  " & item.ProductName
                    Dim statLabel As String = item.QuantitySold.ToString() & " sold  ·  " & CurrencyHelper.FormatPeso(item.TotalRevenue)

                    g.DrawString(rankLabel, nameFont, primaryBrush, New RectangleF(0, y, barWidthMax * 0.62F, 22))
                    g.DrawString(statLabel, metaFont, mutedBrush, New RectangleF(0, y + 1, barWidthMax, 20), rightAlign)

                    Dim barY As Integer = y + 28
                    Dim barH As Integer = 4
                    g.FillRectangle(trackBrush, 0, barY, barWidthMax, barH)

                    Dim fillW As Integer = Math.Max(6, CInt(Math.Round((CDbl(item.QuantitySold) / CDbl(maxQty)) * barWidthMax)))
                    Dim barBrush As Brush = If(idx = 0, topBarBrush, If(idx <= 2, inkBarBrush, subtleBarBrush))
                    g.FillRectangle(barBrush, 0, barY, fillW, barH)
                Next
            End Using
        End Sub

        Private Sub pnlBestSellerChart_SizeChanged(sender As Object, e As EventArgs) Handles pnlBestSellerChart.SizeChanged
            pnlBestSellerChart.Invalidate()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            RefreshDashboard()
        End Sub

        Private Sub dgvRecentTransactions_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRecentTransactions.CellDoubleClick
            If e.RowIndex < 0 OrElse _transactionService Is Nothing OrElse _receiptService Is Nothing Then
                Return
            End If
            Dim idVal As Object = dgvRecentTransactions.Rows(e.RowIndex).Cells("colTxnId").Value
            If idVal Is Nothing Then
                Return
            End If
            Dim txn As Transaction = _transactionService.GetTransactionById(idVal.ToString())
            If txn IsNot Nothing Then
                Using modal As New ReceiptForm()
                    modal.LoadReceipt(_receiptService, txn)
                    modal.ShowDialog(Me.FindForm())
                End Using
            End If
        End Sub

        Private Sub pnlTopBar_Paint(sender As Object, e As PaintEventArgs) Handles pnlTopBar.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1)
            End Using
        End Sub

        Private Sub tlpKpis_Paint(sender As Object, e As PaintEventArgs) Handles tlpKpis.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, tlpKpis.Height - 1, tlpKpis.Width, tlpKpis.Height - 1)
            End Using
        End Sub

        Private Sub pnlBestSellersCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlBestSellersCard.Paint
            Using pen As New Pen(ThemeHelper.RowRuleGray, 1.0F)
                e.Graphics.DrawLine(pen, pnlBestSellersCard.Width - 1, 14, pnlBestSellersCard.Width - 1, pnlBestSellersCard.Height - 14)
            End Using
        End Sub

        Private Sub pnlRecentCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlRecentCard.Paint
            ' Pure open editorial layout without heavy boxed borders.
        End Sub
    End Class
End Namespace
