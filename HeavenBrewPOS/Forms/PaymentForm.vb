Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services

Namespace Forms
    ''' <summary>
    ''' Minimalist Cash Payment modal with live change calculation, quick cash presets,
    ''' strict validation, and duplicate-submit protection.
    ''' </summary>
    Public Class PaymentForm
        Private _transactionService As TransactionService
        Private _cart As List(Of CartItem)
        Private _orderType As OrderType = OrderType.DineIn
        Private _totalDue As Decimal = 0D
        Private _isSubmitting As Boolean = False
        Private _cashFocused As Boolean = False

        Public Property CompletedTransaction As Transaction

        Public Sub New()
            InitializeComponent()
            If Not Me.DesignMode Then
                ApplyTheme()
            End If
        End Sub

        Public Sub InitializePayment(transactionService As TransactionService, cart As List(Of CartItem), orderType As OrderType)
            _transactionService = transactionService
            _cart = cart
            _orderType = orderType
            _totalDue = TransactionService.CalculateCartTotal(cart)

            Dim itemCount As Integer = TransactionService.CalculateCartItemCount(cart)
            lblOrderMeta.Text = OrderTypeHelper.ToDisplayString(orderType) & "  ·  " & itemCount.ToString() & If(itemCount = 1, " item", " items")
            lblTotalDue.Text = CurrencyHelper.FormatPeso(_totalDue)
            txtCashReceived.Text = String.Empty
            lblChangeValue.Text = CurrencyHelper.FormatPeso(0D)
            lblChangeValue.ForeColor = ThemeHelper.PrimaryBlack
            HideError()
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.White
            lblTitle.Font = ThemeHelper.CreatePageTitleFont()
            lblOrderMeta.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Regular)
            lblOrderMeta.ForeColor = ThemeHelper.MutedText
            pnlAmountDue.BackColor = ThemeHelper.SurfaceBackground
            lblDueCaption.Font = ThemeHelper.CreateWeightFont(8.25F, EditorialFontWeight.Regular)
            lblPaymentMethod.Font = ThemeHelper.CreateWeightFont(8.25F, EditorialFontWeight.Regular)
            lblTotalDue.Font = ThemeHelper.CreateLeadMetricFont()
            lblCashCaption.Font = ThemeHelper.CreateWeightFont(8.75F, EditorialFontWeight.Medium)
            txtCashReceived.Font = ThemeHelper.CreateWeightFont(13.0F, EditorialFontWeight.Medium)
            lblChangeCaption.Font = ThemeHelper.CreateWeightFont(9.5F, EditorialFontWeight.Regular)
            lblChangeValue.Font = ThemeHelper.CreateWeightFont(15.5F, EditorialFontWeight.Bold)
            lblValidationError.Font = ThemeHelper.CreateWeightFont(8.5F, EditorialFontWeight.Medium)

            ThemeHelper.StyleSecondaryButton(btnQuickExact)
            ThemeHelper.StyleSecondaryButton(btnQuick100)
            ThemeHelper.StyleSecondaryButton(btnQuick200)
            ThemeHelper.StyleSecondaryButton(btnQuick500)
            ThemeHelper.StyleSecondaryButton(btnQuick1000)
            ThemeHelper.StyleSecondaryButton(btnCancel)
            ThemeHelper.StylePrimaryButton(btnCompletePayment)
        End Sub

        Private Sub txtCashReceived_Enter(sender As Object, e As EventArgs) Handles txtCashReceived.Enter
            _cashFocused = True
            pnlCashFrame.Invalidate()
        End Sub

        Private Sub txtCashReceived_Leave(sender As Object, e As EventArgs) Handles txtCashReceived.Leave
            _cashFocused = False
            pnlCashFrame.Invalidate()
        End Sub

        Private Sub pnlCashFrame_Paint(sender As Object, e As PaintEventArgs) Handles pnlCashFrame.Paint
            ThemeHelper.DrawHairlineBorder(e.Graphics, pnlCashFrame.ClientRectangle, focused:=_cashFocused)
        End Sub

        Private Sub pnlChange_Paint(sender As Object, e As PaintEventArgs) Handles pnlChange.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, 0, pnlChange.Width, 0)
                e.Graphics.DrawLine(pen, 0, pnlChange.Height - 1, pnlChange.Width, pnlChange.Height - 1)
            End Using
        End Sub

        Private Sub PaymentForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            txtCashReceived.Focus()
        End Sub

        Private Sub txtCashReceived_TextChanged(sender As Object, e As EventArgs) Handles txtCashReceived.TextChanged
            UpdateLiveChangePreview()
        End Sub

        Private Sub UpdateLiveChangePreview()
            If String.IsNullOrWhiteSpace(txtCashReceived.Text) Then
                lblChangeValue.Text = CurrencyHelper.FormatPeso(0D)
                lblChangeValue.ForeColor = ThemeHelper.SecondaryText
                HideError()
                Return
            End If

            Dim cash As Decimal = 0D
            Dim change As Decimal = 0D
            Dim check As ValidationResult = ValidationHelper.ValidateCashPayment(_totalDue, txtCashReceived.Text, cash, change)
            If check.IsValid Then
                lblChangeValue.Text = CurrencyHelper.FormatPeso(change)
                lblChangeValue.ForeColor = ThemeHelper.SuccessGreen
                HideError()
            Else
                lblChangeValue.Text = CurrencyHelper.FormatPeso(0D)
                lblChangeValue.ForeColor = ThemeHelper.AccentRed
                ShowError(check.Message)
            End If
        End Sub

        Private Sub SetQuickCash(amount As Decimal)
            txtCashReceived.Text = Decimal.Round(amount, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture)
            txtCashReceived.SelectionStart = txtCashReceived.Text.Length
            txtCashReceived.Focus()
        End Sub

        Private Sub btnQuickExact_Click(sender As Object, e As EventArgs) Handles btnQuickExact.Click
            SetQuickCash(_totalDue)
        End Sub

        Private Sub btnQuick100_Click(sender As Object, e As EventArgs) Handles btnQuick100.Click
            SetQuickCash(100D)
        End Sub

        Private Sub btnQuick200_Click(sender As Object, e As EventArgs) Handles btnQuick200.Click
            SetQuickCash(200D)
        End Sub

        Private Sub btnQuick500_Click(sender As Object, e As EventArgs) Handles btnQuick500.Click
            SetQuickCash(500D)
        End Sub

        Private Sub btnQuick1000_Click(sender As Object, e As EventArgs) Handles btnQuick1000.Click
            SetQuickCash(1000D)
        End Sub

        Private Sub btnCompletePayment_Click(sender As Object, e As EventArgs) Handles btnCompletePayment.Click
            If _isSubmitting Then
                Return
            End If

            If _transactionService Is Nothing Then
                ShowError("Payment service is unavailable.")
                Return
            End If

            _isSubmitting = True
            btnCompletePayment.Enabled = False
            btnCancel.Enabled = False

            Try
                Dim result As CheckoutResult = _transactionService.CompleteTransaction(_cart, _orderType, txtCashReceived.Text)
                If result.Success Then
                    CompletedTransaction = result.Transaction
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                Else
                    ShowError(result.Message)
                    txtCashReceived.Focus()
                    txtCashReceived.SelectAll()
                End If
            Catch ex As Exception
                ShowError("Unexpected error while completing payment: " & ex.Message)
            Finally
                If Not Me.IsDisposed AndAlso Me.DialogResult <> DialogResult.OK Then
                    _isSubmitting = False
                    btnCompletePayment.Enabled = True
                    btnCancel.Enabled = True
                End If
            End Try
        End Sub

        Private Sub ShowError(message As String)
            lblValidationError.Text = message
            lblValidationError.Visible = True
        End Sub

        Private Sub HideError()
            lblValidationError.Text = String.Empty
            lblValidationError.Visible = False
        End Sub
    End Class
End Namespace
