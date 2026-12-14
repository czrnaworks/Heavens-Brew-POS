Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports HeavenBrewPOS.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services

Namespace Views
    ''' <summary>
    ''' Read-only transaction history ledger with Transaction ID search, date filtering,
    ''' and receipt viewing/reprinting/saving.
    ''' </summary>
    Public Class TransactionsView
        Private _transactionService As TransactionService
        Private _receiptService As ReceiptService

        Public Sub New()
            InitializeComponent()
            If Not Me.DesignMode Then
                ApplyTheme()
                ConfigureGridColumns()
                dtpFilterDate.Value = DateTime.Today
            End If
        End Sub

        Public Sub Initialize(transactionService As TransactionService, receiptService As ReceiptService)
            _transactionService = transactionService
            _receiptService = receiptService
            RefreshTransactions()
        End Sub

        Public Sub RefreshTransactions()
            If _transactionService Is Nothing Then
                Return
            End If

            Dim records As List(Of Transaction) = _transactionService.SearchTransactions(
                txtSearchId.Text,
                chkFilterDate.Checked,
                dtpFilterDate.Value)

            Dim dt As New DataTable()
            dt.Columns.Add("TransactionID", GetType(String))
            dt.Columns.Add("DateFormatted", GetType(String))
            dt.Columns.Add("OrderType", GetType(String))
            dt.Columns.Add("ItemQty", GetType(Integer))
            dt.Columns.Add("TotalFormatted", GetType(String))
            dt.Columns.Add("CashFormatted", GetType(String))
            dt.Columns.Add("ChangeFormatted", GetType(String))
            dt.Columns.Add("PaymentMethod", GetType(String))

            For Each txn As Transaction In records
                dt.Rows.Add(
                    txn.TransactionID,
                    txn.TransactionDate.ToString("yyyy-MM-dd hh:mm tt", CultureInfo.InvariantCulture),
                    txn.OrderType,
                    txn.TotalItemQuantity,
                    CurrencyHelper.FormatPeso(txn.TotalAmount),
                    CurrencyHelper.FormatPeso(txn.CashReceived),
                    CurrencyHelper.FormatPeso(txn.ChangeAmount),
                    txn.PaymentMethod)
            Next

            dgvTransactions.DataSource = dt
            lblEmptyState.Visible = (records.Count = 0)
            If lblEmptyState.Visible Then
                lblEmptyState.BringToFront()
            End If
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.White
            pnlTopBar.BackColor = ThemeHelper.White
            pnlGridContainer.BackColor = ThemeHelper.White
            pnlGridCard.BackColor = ThemeHelper.White
            lblTitle.Font = ThemeHelper.CreatePageTitleFont()
            lblSearchCaption.Font = ThemeHelper.CreateWeightFont(8.25F, EditorialFontWeight.Regular)
            lblSearchCaption.ForeColor = ThemeHelper.MutedText
            txtSearchId.Font = ThemeHelper.CreateWeightFont(9.0F, EditorialFontWeight.Regular)
            chkFilterDate.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Regular)
            dtpFilterDate.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Regular)
            lblEmptyState.Font = ThemeHelper.CreateWeightFont(9.25F, EditorialFontWeight.Regular)

            ThemeHelper.StyleDataGridView(dgvTransactions)
            ThemeHelper.StyleGhostButton(btnClearFilters)
            ThemeHelper.StylePrimaryButton(btnViewReceipt)
            ThemeHelper.StyleSecondaryButton(btnSaveReceipt)

            txtSearchId.BorderStyle = BorderStyle.None
            AddHandler txtSearchId.Enter, Sub(s, ev) pnlTopBar.Invalidate()
            AddHandler txtSearchId.Leave, Sub(s, ev) pnlTopBar.Invalidate()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvTransactions.AutoGenerateColumns = False
            dgvTransactions.Columns.Clear()

            dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colTransactionID",
                .HeaderText = "Transaction ID",
                .DataPropertyName = "TransactionID",
                .FillWeight = 18
            })
            dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colDateTime",
                .HeaderText = "Date & Time",
                .DataPropertyName = "DateFormatted",
                .FillWeight = 17
            })
            dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colOrderType",
                .HeaderText = "Order Type",
                .DataPropertyName = "OrderType",
                .FillWeight = 11
            })

            Dim qtyCol As New DataGridViewTextBoxColumn With {
                .Name = "colItemQty",
                .HeaderText = "Item Qty",
                .DataPropertyName = "ItemQty",
                .FillWeight = 9
            }
            qtyCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            qtyCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvTransactions.Columns.Add(qtyCol)

            Dim totalCol As New DataGridViewTextBoxColumn With {
                .Name = "colTotal",
                .HeaderText = "Total Amount",
                .DataPropertyName = "TotalFormatted",
                .FillWeight = 12
            }
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            totalCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvTransactions.Columns.Add(totalCol)

            Dim cashCol As New DataGridViewTextBoxColumn With {
                .Name = "colCash",
                .HeaderText = "Cash Received",
                .DataPropertyName = "CashFormatted",
                .FillWeight = 12
            }
            cashCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            cashCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvTransactions.Columns.Add(cashCol)

            Dim changeCol As New DataGridViewTextBoxColumn With {
                .Name = "colChange",
                .HeaderText = "Change",
                .DataPropertyName = "ChangeFormatted",
                .FillWeight = 10
            }
            changeCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            changeCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvTransactions.Columns.Add(changeCol)

            Dim methodCol As New DataGridViewTextBoxColumn With {
                .Name = "colPaymentMethod",
                .HeaderText = "Payment Method",
                .DataPropertyName = "PaymentMethod",
                .MinimumWidth = 128,
                .FillWeight = 13
            }
            methodCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            methodCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvTransactions.Columns.Add(methodCol)
        End Sub

        Private Function GetSelectedTransaction() As Transaction
            If _transactionService Is Nothing OrElse dgvTransactions.SelectedRows.Count = 0 Then
                Return Nothing
            End If
            Dim idVal As Object = dgvTransactions.SelectedRows(0).Cells("colTransactionID").Value
            If idVal Is Nothing Then
                Return Nothing
            End If
            Return _transactionService.GetTransactionById(idVal.ToString())
        End Function

        Private Sub OpenSelectedReceipt()
            Dim txn As Transaction = GetSelectedTransaction()
            If txn Is Nothing Then
                MessageBox.Show(Me, "Please select a transaction from the list first.", "No Transaction Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using modal As New ReceiptForm()
                modal.LoadReceipt(_receiptService, txn)
                modal.ShowDialog(Me.FindForm())
            End Using
        End Sub

        Private Sub btnViewReceipt_Click(sender As Object, e As EventArgs) Handles btnViewReceipt.Click
            OpenSelectedReceipt()
        End Sub

        Private Sub dgvTransactions_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransactions.CellDoubleClick
            If e.RowIndex >= 0 Then
                OpenSelectedReceipt()
            End If
        End Sub

        Private Sub btnSaveReceipt_Click(sender As Object, e As EventArgs) Handles btnSaveReceipt.Click
            Dim txn As Transaction = GetSelectedTransaction()
            If txn Is Nothing Then
                MessageBox.Show(Me, "Please select a transaction from the list first.", "No Transaction Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Try
                Using sfd As New SaveFileDialog()
                    sfd.Title = "Save Receipt as Text File"
                    sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
                    sfd.DefaultExt = "txt"
                    sfd.FileName = "Receipt_" & txn.TransactionID & ".txt"

                    If sfd.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                        _receiptService.SaveReceiptToFile(txn, sfd.FileName)
                        MessageBox.Show(Me, "Receipt saved to:" & Environment.NewLine & sfd.FileName, "Receipt Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show(Me, "Unable to save receipt: " & ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtSearchId_TextChanged(sender As Object, e As EventArgs) Handles txtSearchId.TextChanged
            RefreshTransactions()
        End Sub

        Private Sub chkFilterDate_CheckedChanged(sender As Object, e As EventArgs) Handles chkFilterDate.CheckedChanged
            dtpFilterDate.Enabled = chkFilterDate.Checked
            RefreshTransactions()
        End Sub

        Private Sub dtpFilterDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpFilterDate.ValueChanged
            If chkFilterDate.Checked Then
                RefreshTransactions()
            End If
        End Sub

        Private Sub btnClearFilters_Click(sender As Object, e As EventArgs) Handles btnClearFilters.Click
            txtSearchId.Text = String.Empty
            chkFilterDate.Checked = False
            dtpFilterDate.Value = DateTime.Today
            RefreshTransactions()
        End Sub

        Private Sub pnlTopBar_Paint(sender As Object, e As PaintEventArgs) Handles pnlTopBar.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1)
            End Using
            Dim rect As New Rectangle(txtSearchId.Left - 5, txtSearchId.Top - 5, txtSearchId.Width + 10, txtSearchId.Height + 10)
            Using fillBrush As New SolidBrush(txtSearchId.BackColor)
                e.Graphics.FillRectangle(fillBrush, rect)
            End Using
            ThemeHelper.DrawHairlineBorder(e.Graphics, rect, focused:=txtSearchId.Focused)
        End Sub

        Private Sub pnlGridCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlGridCard.Paint
            ' Pure white open table canvas with hairline row rules.
        End Sub
    End Class
End Namespace
