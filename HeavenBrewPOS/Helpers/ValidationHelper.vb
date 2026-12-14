Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Linq
Imports HeavenBrewPOS.Models

Namespace Helpers
    ''' <summary>
    ''' Standardized outcome returned by input validation methods.
    ''' </summary>
    Public Class ValidationResult
        Public Property IsValid As Boolean
        Public Property Message As String = String.Empty

        Public Shared Function Ok() As ValidationResult
            Return New ValidationResult With {.IsValid = True, .Message = String.Empty}
        End Function

        Public Shared Function Fail(message As String) As ValidationResult
            Return New ValidationResult With {.IsValid = False, .Message = message}
        End Function
    End Class

    ''' <summary>
    ''' Centralizes product, stock, and cash payment validation rules.
    ''' </summary>
    Public NotInheritable Class ValidationHelper
        Private Sub New()
        End Sub

        Public Const MaxProductNameLength As Integer = 80
        Public Const MaxProductDescriptionLength As Integer = 120
        Public Const MaxPriceValue As Decimal = 999999.99D
        Public Const MaxStockValue As Integer = 999999

        ''' <summary>
        ''' Validates all fields submitted from the Product Management editor.
        ''' </summary>
        Public Shared Function ValidateProductInput(
            rawName As String,
            rawDescription As String,
            category As String,
            rawPrice As String,
            rawStock As String,
            existingProducts As IEnumerable(Of Product),
            editingProductId As String,
            ByRef parsedPrice As Decimal,
            ByRef parsedStock As Integer) As ValidationResult

            parsedPrice = 0D
            parsedStock = 0

            Dim trimmedName As String = If(rawName, String.Empty).Trim()
            If trimmedName.Length = 0 Then
                Return ValidationResult.Fail("Product name is required.")
            End If
            If trimmedName.Length > MaxProductNameLength Then
                Return ValidationResult.Fail("Product name cannot exceed " & MaxProductNameLength.ToString() & " characters.")
            End If

            Dim trimmedDescription As String = If(rawDescription, String.Empty).Trim()
            If trimmedDescription.Length > MaxProductDescriptionLength Then
                Return ValidationResult.Fail("Product description cannot exceed " & MaxProductDescriptionLength.ToString() & " characters.")
            End If

            Dim trimmedCategory As String = If(category, String.Empty).Trim()
            If trimmedCategory.Length = 0 OrElse Not Product.Categories.Any(Function(c) String.Equals(c, trimmedCategory, StringComparison.OrdinalIgnoreCase)) Then
                Return ValidationResult.Fail("Please select a valid category (Coffee, Non-coffee, Pastries, or Food).")
            End If

            If Not CurrencyHelper.TryParsePeso(rawPrice, parsedPrice) Then
                Return ValidationResult.Fail("Price must be a valid number (for example, 120.00).")
            End If
            If parsedPrice <= 0D Then
                Return ValidationResult.Fail("Price must be greater than zero.")
            End If
            If parsedPrice > MaxPriceValue Then
                Return ValidationResult.Fail("Price exceeds the maximum allowed amount.")
            End If
            If Not CurrencyHelper.HasAtMostTwoDecimals(parsedPrice) Then
                Return ValidationResult.Fail("Price can have at most two decimal places.")
            End If
            parsedPrice = Decimal.Round(parsedPrice, 2, MidpointRounding.AwayFromZero)

            Dim trimmedStock As String = If(rawStock, String.Empty).Trim()
            If Not Integer.TryParse(trimmedStock, parsedStock) Then
                Return ValidationResult.Fail("Stock quantity must be a whole number (0 or greater).")
            End If
            If parsedStock < 0 Then
                Return ValidationResult.Fail("Stock quantity cannot be negative.")
            End If
            If parsedStock > MaxStockValue Then
                Return ValidationResult.Fail("Stock quantity exceeds the maximum allowed value.")
            End If

            If existingProducts IsNot Nothing Then
                Dim duplicate As Boolean = existingProducts.Any(
                    Function(p) String.Equals(p.ProductName.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase) AndAlso
                                String.Equals(p.Category.Trim(), trimmedCategory, StringComparison.OrdinalIgnoreCase) AndAlso
                                Not String.Equals(p.ProductID, If(editingProductId, String.Empty), StringComparison.OrdinalIgnoreCase))
                If duplicate Then
                    Return ValidationResult.Fail("A product named """ & trimmedName & """ already exists in the " & trimmedCategory & " category.")
                End If
            End If

            Return ValidationResult.Ok()
        End Function

        ''' <summary>
        ''' Validates cash received against the order total and computes exact change.
        ''' </summary>
        Public Shared Function ValidateCashPayment(
            totalAmount As Decimal,
            rawCash As String,
            ByRef parsedCash As Decimal,
            ByRef changeAmount As Decimal) As ValidationResult

            parsedCash = 0D
            changeAmount = 0D

            If totalAmount <= 0D Then
                Return ValidationResult.Fail("Cannot process payment for an empty order.")
            End If

            If Not CurrencyHelper.TryParsePeso(rawCash, parsedCash) Then
                Return ValidationResult.Fail("Please enter a valid cash amount.")
            End If
            If parsedCash < 0D Then
                Return ValidationResult.Fail("Cash received cannot be negative.")
            End If
            If Not CurrencyHelper.HasAtMostTwoDecimals(parsedCash) Then
                Return ValidationResult.Fail("Cash received can have at most two decimal places.")
            End If
            If parsedCash < totalAmount Then
                Dim shortage As Decimal = Decimal.Round(totalAmount - parsedCash, 2, MidpointRounding.AwayFromZero)
                Return ValidationResult.Fail("Insufficient cash received. Short by " & CurrencyHelper.FormatPeso(shortage) & ".")
            End If

            parsedCash = Decimal.Round(parsedCash, 2, MidpointRounding.AwayFromZero)
            changeAmount = Decimal.Round(parsedCash - totalAmount, 2, MidpointRounding.AwayFromZero)
            Return ValidationResult.Ok()
        End Function
    End Class
End Namespace
