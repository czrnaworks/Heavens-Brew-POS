Option Strict On
Option Explicit On

Imports System.Globalization

Namespace Helpers
    ''' <summary>
    ''' Handles Philippine Peso (PHP) formatting and Decimal parsing consistently across locales.
    ''' </summary>
    Public NotInheritable Class CurrencyHelper
        Private Sub New()
        End Sub

        Public Const PesoSymbol As String = "₱"

        ''' <summary>
        ''' Formats a Decimal monetary value as Philippine Peso with two decimal places.
        ''' </summary>
        Public Shared Function FormatPeso(amount As Decimal) As String
            Dim rounded As Decimal = Decimal.Round(amount, 2, MidpointRounding.AwayFromZero)
            If rounded < 0D Then
                Return "-" & PesoSymbol & Math.Abs(rounded).ToString("#,##0.00", CultureInfo.InvariantCulture)
            End If
            Return PesoSymbol & rounded.ToString("#,##0.00", CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Formats a Decimal amount for plain-text receipts using PHP prefix for universal font safety.
        ''' </summary>
        Public Shared Function FormatReceiptAmount(amount As Decimal) As String
            Dim rounded As Decimal = Decimal.Round(amount, 2, MidpointRounding.AwayFromZero)
            Return "PHP " & rounded.ToString("#,##0.00", CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Parses user-entered currency text into a Decimal without throwing exceptions.
        ''' </summary>
        Public Shared Function TryParsePeso(rawText As String, ByRef parsedAmount As Decimal) As Boolean
            parsedAmount = 0D
            If String.IsNullOrWhiteSpace(rawText) Then
                Return False
            End If

            Dim cleaned As String = rawText.Trim()
            cleaned = cleaned.Replace(PesoSymbol, String.Empty)
            cleaned = cleaned.Replace("PHP", String.Empty)
            cleaned = cleaned.Replace("php", String.Empty)
            cleaned = cleaned.Replace(",", String.Empty)
            cleaned = cleaned.Trim()

            If cleaned.Length = 0 Then
                Return False
            End If

            Return Decimal.TryParse(
                cleaned,
                NumberStyles.AllowLeadingSign Or NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                parsedAmount)
        End Function

        ''' <summary>
        ''' Verifies that a Decimal value has no more than two fractional decimal places.
        ''' </summary>
        Public Shared Function HasAtMostTwoDecimals(value As Decimal) As Boolean
            Return Decimal.Round(value, 2, MidpointRounding.AwayFromZero) = value
        End Function
    End Class
End Namespace
