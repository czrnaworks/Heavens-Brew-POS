Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services

Namespace Forms
    ''' <summary>
    ''' Displays a formatted cafe receipt preview with native Windows printing and text export.
    ''' </summary>
    Public Class ReceiptForm
        Private _receiptService As ReceiptService
        Private _transaction As Transaction

        Public Sub New()
            InitializeComponent()
            If Not Me.DesignMode Then
                ApplyTheme()
            End If
        End Sub

        Public Sub LoadReceipt(receiptService As ReceiptService, txn As Transaction)
            _receiptService = receiptService
            _transaction = txn

            If txn IsNot Nothing AndAlso receiptService IsNot Nothing Then
                lblTitle.Text = "Receipt  ·  " & txn.TransactionID
                txtReceipt.Text = receiptService.FormatReceiptText(txn)
                txtReceipt.SelectionStart = 0
                txtReceipt.SelectionLength = 0
            End If
        End Sub

        Private Sub ApplyTheme()
            Me.BackColor = ThemeHelper.SubtlePanel
            pnlHeader.BackColor = ThemeHelper.White
            pnlPaperHost.BackColor = ThemeHelper.SubtlePanel
            pnlPaper.BackColor = ThemeHelper.White
            pnlFooter.BackColor = ThemeHelper.White
            lblTitle.Font = ThemeHelper.CreateWeightFont(12.5F, EditorialFontWeight.SemiBold)
            ' Playfair Display Italic is reserved exclusively for the official cafe tagline
            lblSubtitle.Text = "Thy Coffee Come, Thy Will Be Done."
            lblSubtitle.Font = ThemeHelper.CreateTaglineFont(8.75F)
            lblSubtitle.ForeColor = ThemeHelper.SecondaryText
            txtReceipt.Font = ThemeHelper.CreateReceiptMonoFont(9.25F)

            ThemeHelper.StylePrimaryButton(btnPrint)
            ThemeHelper.StyleSecondaryButton(btnSaveText)
            ThemeHelper.StyleSecondaryButton(btnClose)
        End Sub

        Private Sub pnlPaper_Paint(sender As Object, e As PaintEventArgs) Handles pnlPaper.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawRectangle(pen, 0, 0, pnlPaper.Width - 1, pnlPaper.Height - 1)
            End Using
        End Sub

        Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
            End Using
        End Sub

        Private Sub pnlFooter_Paint(sender As Object, e As PaintEventArgs) Handles pnlFooter.Paint
            Using pen As New Pen(ThemeHelper.BorderGray, 1.0F)
                e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0)
            End Using
        End Sub

        Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
            If _receiptService Is Nothing OrElse _transaction Is Nothing Then
                Return
            End If

            Try
                Using doc As PrintDocument = _receiptService.CreatePrintDocument(_transaction)
                    Using dlg As New PrintDialog()
                        dlg.Document = doc
                        dlg.UseEXDialog = True
                        If dlg.ShowDialog(Me) = DialogResult.OK Then
                            doc.Print()
                        End If
                    End Using
                End Using
            Catch ex As InvalidPrinterException
                MessageBox.Show(
                    Me,
                    "No printer is currently configured on this computer. You can use 'Save as Text' to store a copy of the receipt.",
                    "Printer Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show(
                    Me,
                    "Unable to print the receipt: " & ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub btnSaveText_Click(sender As Object, e As EventArgs) Handles btnSaveText.Click
            If _receiptService Is Nothing OrElse _transaction Is Nothing Then
                Return
            End If

            Try
                Using sfd As New SaveFileDialog()
                    sfd.Title = "Save Receipt as Text File"
                    sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
                    sfd.DefaultExt = "txt"
                    sfd.FileName = "Receipt_" & _transaction.TransactionID & ".txt"

                    If sfd.ShowDialog(Me) = DialogResult.OK Then
                        _receiptService.SaveReceiptToFile(_transaction, sfd.FileName)
                        MessageBox.Show(
                            Me,
                            "Receipt saved to:" & Environment.NewLine & sfd.FileName,
                            "Receipt Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show(
                    Me,
                    "Unable to save the receipt file: " & ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub ReceiptForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            btnClose.Focus()
        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Me.Close()
        End Sub
    End Class
End Namespace
