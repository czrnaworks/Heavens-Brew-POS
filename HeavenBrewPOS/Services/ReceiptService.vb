Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models

Namespace Services
    ''' <summary>
    ''' Formats cafe receipts, exports them as plain text files, and prepares native Windows print jobs.
    ''' </summary>
    Public Class ReceiptService
        Private Const LineWidth As Integer = 42

        ''' <summary>
        ''' Generates the formatted text receipt for preview, printing, and text file export.
        ''' </summary>
        Public Function FormatReceiptText(txn As Transaction) As String
            If txn Is Nothing Then
                Return String.Empty
            End If

            Dim sb As New StringBuilder()
            Dim divider As String = New String("-"c, LineWidth)
            Dim heavyDivider As String = New String("="c, LineWidth)

            sb.AppendLine(CenterText("HEAVEN'S BREW"))
            sb.AppendLine(CenterText("Thy Coffee Come, Thy Will Be Done."))
            sb.AppendLine(CenterText("Academic POS Mock-Up Receipt"))
            sb.AppendLine(CenterText("(Not an Official Tax Invoice)"))
            sb.AppendLine(heavyDivider)
            sb.AppendLine(FormatKeyValue("Transaction ID:", txn.TransactionID))
            sb.AppendLine(FormatKeyValue("Date & Time:", txn.TransactionDate.ToString("yyyy-MM-dd hh:mm tt", CultureInfo.InvariantCulture)))
            sb.AppendLine(FormatKeyValue("Order Type:", txn.OrderType))
            sb.AppendLine(FormatKeyValue("Payment:", txn.PaymentMethod))
            sb.AppendLine(divider)
            sb.AppendLine("ITEM                                 TOTAL")
            sb.AppendLine(divider)

            For Each item As TransactionItem In txn.Items
                Dim nameLine As String = TruncateText(item.ProductName, LineWidth)
                sb.AppendLine(nameLine)
                Dim qtyDetail As String = "  " & item.Quantity.ToString(CultureInfo.InvariantCulture) & " x " & CurrencyHelper.FormatReceiptAmount(item.UnitPrice)
                Dim lineTotalText As String = CurrencyHelper.FormatReceiptAmount(item.LineTotal)
                sb.AppendLine(FormatKeyValue(qtyDetail, lineTotalText))
            Next

            sb.AppendLine(divider)
            sb.AppendLine(FormatKeyValue("Total Items:", txn.TotalItemQuantity.ToString(CultureInfo.InvariantCulture)))
            sb.AppendLine(FormatKeyValue("TOTAL AMOUNT:", CurrencyHelper.FormatReceiptAmount(txn.TotalAmount)))
            sb.AppendLine(FormatKeyValue("Cash Received:", CurrencyHelper.FormatReceiptAmount(txn.CashReceived)))
            sb.AppendLine(FormatKeyValue("Change:", CurrencyHelper.FormatReceiptAmount(txn.ChangeAmount)))
            sb.AppendLine(heavyDivider)
            sb.AppendLine(CenterText("Thank you for visiting Heaven's Brew!"))
            sb.AppendLine(CenterText("Have a wonderful day."))
            sb.AppendLine(String.Empty)
            sb.AppendLine(CenterText("*** ACADEMIC MOCK-UP RECEIPT ONLY ***"))

            Return sb.ToString()
        End Function

        ''' <summary>
        ''' Saves a formatted receipt to a local UTF-8 text file.
        ''' </summary>
        Public Sub SaveReceiptToFile(txn As Transaction, filePath As String)
            If txn Is Nothing Then
                Throw New ArgumentNullException("txn")
            End If
            If String.IsNullOrWhiteSpace(filePath) Then
                Throw New ArgumentException("A valid file path is required.", "filePath")
            End If

            Dim content As String = FormatReceiptText(txn)
            File.WriteAllText(filePath, content, New UTF8Encoding(False))
        End Sub

        ''' <summary>
        ''' Creates a native Windows PrintDocument configured to render the receipt cleanly.
        ''' </summary>
        Public Function CreatePrintDocument(txn As Transaction) As PrintDocument
            Dim receiptText As String = FormatReceiptText(txn)
            Dim doc As New PrintDocument() With {
                .DocumentName = "HeavensBrew_Receipt_" & If(txn IsNot Nothing, txn.TransactionID, "Draft")
            }

            AddHandler doc.PrintPage,
                Sub(sender As Object, e As PrintPageEventArgs)
                    Using printFont As Font = ThemeHelper.CreateReceiptMonoFont(9.5F)
                        Dim leftMargin As Single = e.MarginBounds.Left
                        Dim topMargin As Single = e.MarginBounds.Top
                        e.Graphics.DrawString(receiptText, printFont, Brushes.Black, leftMargin, topMargin)
                        e.HasMorePages = False
                    End Using
                End Sub

            Return doc
        End Function

        Private Shared Function CenterText(text As String) As String
            If text.Length >= LineWidth Then
                Return text.Substring(0, LineWidth)
            End If
            Dim leftPad As Integer = (LineWidth - text.Length) \ 2
            Return New String(" "c, leftPad) & text
        End Function

        Private Shared Function FormatKeyValue(leftText As String, rightText As String) As String
            Dim spaces As Integer = LineWidth - leftText.Length - rightText.Length
            If spaces < 1 Then
                Dim maxLeft As Integer = Math.Max(1, LineWidth - rightText.Length - 1)
                Return TruncateText(leftText, maxLeft) & " " & rightText
            End If
            Return leftText & New String(" "c, spaces) & rightText
        End Function

        Private Shared Function TruncateText(text As String, maxLength As Integer) As String
            If String.IsNullOrEmpty(text) Then
                Return String.Empty
            End If
            If text.Length <= maxLength Then
                Return text
            End If
            Return text.Substring(0, Math.Max(1, maxLength - 3)) & "..."
        End Function
    End Class
End Namespace
