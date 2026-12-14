Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Linq
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models

Namespace Services
    Public Class ProductDeleteResult
        Public Property Success As Boolean
        Public Property WasDeactivated As Boolean
        Public Property Message As String = String.Empty
    End Class

    Public Class ProductOperationResult
        Public Property Success As Boolean
        Public Property Product As Product
        Public Property Message As String = String.Empty
    End Class

    ''' <summary>
    ''' Encapsulates all product catalog queries, CRUD operations, and deletion/deactivation rules.
    ''' </summary>
    Public Class ProductService
        Private ReadOnly _dataService As DataService

        Public Sub New(dataService As DataService)
            If dataService Is Nothing Then
                Throw New ArgumentNullException("dataService")
            End If
            _dataService = dataService
        End Sub

        Public ReadOnly Property AppDataRoot As String
            Get
                Return _dataService.DataDirectory
            End Get
        End Property

        Public Function GetAllProducts() As List(Of Product)
            Dim list As New List(Of Product)()
            Dim table As DataTable = _dataService.CurrentDataSet.Tables(DataService.ProductsTable)
            For Each row As DataRow In table.Rows
                list.Add(MapRowToProduct(row))
            Next
            Return list.OrderBy(Function(p) p.ProductID, StringComparer.OrdinalIgnoreCase).ToList()
        End Function

        Public Function GetActiveProducts() As List(Of Product)
            Return GetAllProducts().Where(Function(p) p.IsActive).ToList()
        End Function

        Public Function GetProductById(productId As String) As Product
            If String.IsNullOrWhiteSpace(productId) Then
                Return Nothing
            End If
            Dim table As DataTable = _dataService.CurrentDataSet.Tables(DataService.ProductsTable)
            Dim row As DataRow = table.Rows.Find(productId.Trim())
            If row Is Nothing Then
                Return Nothing
            End If
            Return MapRowToProduct(row)
        End Function

        ''' <summary>
        ''' Searches products case-insensitively by partial ProductID, ProductName, or ProductDescription
        ''' and optional category.
        ''' </summary>
        Public Function SearchProducts(searchTerm As String, category As String, includeInactive As Boolean) As List(Of Product)
            Dim query As IEnumerable(Of Product) = If(includeInactive, GetAllProducts(), GetActiveProducts())

            Dim trimmedCategory As String = If(category, String.Empty).Trim()
            If trimmedCategory.Length > 0 AndAlso Not String.Equals(trimmedCategory, "All", StringComparison.OrdinalIgnoreCase) Then
                query = query.Where(Function(p) String.Equals(p.Category, trimmedCategory, StringComparison.OrdinalIgnoreCase))
            End If

            Dim trimmedTerm As String = If(searchTerm, String.Empty).Trim()
            If trimmedTerm.Length > 0 Then
                query = query.Where(
                    Function(p) p.ProductName.IndexOf(trimmedTerm, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                p.ProductDescription.IndexOf(trimmedTerm, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                p.ProductID.IndexOf(trimmedTerm, StringComparison.OrdinalIgnoreCase) >= 0)
            End If

            Return query.ToList()
        End Function

        Public Function CountLowStockActiveProducts() As Integer
            Return GetActiveProducts().Where(Function(p) p.StockQuantity <= 5).Count()
        End Function

        Public Function HasCompletedTransactions(productId As String) As Boolean
            Dim itemsTable As DataTable = _dataService.CurrentDataSet.Tables(DataService.TransactionItemsTable)
            For Each row As DataRow In itemsTable.Rows
                If String.Equals(Convert.ToString(row("ProductID"), CultureInfo.InvariantCulture), productId, StringComparison.OrdinalIgnoreCase) Then
                    Return True
                End If
            Next
            Return False
        End Function

        Public Function ImportImage(sourceFilePath As String) As String
            Return _dataService.ImportProductImage(sourceFilePath)
        End Function

        Public Function AddProduct(
            rawName As String,
            rawDescription As String,
            category As String,
            rawPrice As String,
            rawStock As String,
            imagePath As String,
            isActive As Boolean) As ProductOperationResult

            Dim parsedPrice As Decimal = 0D
            Dim parsedStock As Integer = 0
            Dim validation As ValidationResult = ValidationHelper.ValidateProductInput(
                rawName, rawDescription, category, rawPrice, rawStock, GetAllProducts(), Nothing, parsedPrice, parsedStock)

            If Not validation.IsValid Then
                Return New ProductOperationResult With {.Success = False, .Message = validation.Message}
            End If

            Try
                Dim candidate As DataSet = _dataService.CloneCurrentDataSet()
                Dim table As DataTable = candidate.Tables(DataService.ProductsTable)
                Dim newId As String = GenerateNextProductId(table)

                Dim newRow As DataRow = table.NewRow()
                newRow("ProductID") = newId
                newRow("ProductName") = rawName.Trim()
                newRow("ProductDescription") = If(rawDescription, String.Empty).Trim()
                newRow("Category") = NormalizeCategoryName(category)
                newRow("Price") = parsedPrice
                newRow("StockQuantity") = parsedStock
                newRow("ImagePath") = If(imagePath, String.Empty).Trim()
                newRow("IsActive") = isActive
                table.Rows.Add(newRow)

                _dataService.CommitCandidate(candidate)

                Return New ProductOperationResult With {
                    .Success = True,
                    .Product = GetProductById(newId),
                    .Message = "Product """ & rawName.Trim() & """ (" & newId & ") was added successfully."
                }
            Catch ex As Exception
                Return New ProductOperationResult With {
                    .Success = False,
                    .Message = "Unable to save the new product: " & ex.Message
                }
            End Try
        End Function

        Public Function UpdateProduct(
            productId As String,
            rawName As String,
            rawDescription As String,
            category As String,
            rawPrice As String,
            rawStock As String,
            imagePath As String,
            isActive As Boolean) As ProductOperationResult

            If String.IsNullOrWhiteSpace(productId) Then
                Return New ProductOperationResult With {.Success = False, .Message = "Please select a product to edit."}
            End If

            Dim parsedPrice As Decimal = 0D
            Dim parsedStock As Integer = 0
            Dim validation As ValidationResult = ValidationHelper.ValidateProductInput(
                rawName, rawDescription, category, rawPrice, rawStock, GetAllProducts(), productId.Trim(), parsedPrice, parsedStock)

            If Not validation.IsValid Then
                Return New ProductOperationResult With {.Success = False, .Message = validation.Message}
            End If

            Try
                Dim candidate As DataSet = _dataService.CloneCurrentDataSet()
                Dim table As DataTable = candidate.Tables(DataService.ProductsTable)
                Dim row As DataRow = table.Rows.Find(productId.Trim())

                If row Is Nothing Then
                    Return New ProductOperationResult With {.Success = False, .Message = "The selected product could not be found."}
                End If

                row("ProductName") = rawName.Trim()
                row("ProductDescription") = If(rawDescription, String.Empty).Trim()
                row("Category") = NormalizeCategoryName(category)
                row("Price") = parsedPrice
                row("StockQuantity") = parsedStock
                row("ImagePath") = If(imagePath, String.Empty).Trim()
                row("IsActive") = isActive

                _dataService.CommitCandidate(candidate)

                Return New ProductOperationResult With {
                    .Success = True,
                    .Product = GetProductById(productId.Trim()),
                    .Message = "Product """ & rawName.Trim() & """ was updated successfully."
                }
            Catch ex As Exception
                Return New ProductOperationResult With {
                    .Success = False,
                    .Message = "Unable to save product changes: " & ex.Message
                }
            End Try
        End Function

        ''' <summary>
        ''' Physically deletes products that have never been sold; deactivates products referenced
        ''' by completed transactions to protect sales history integrity.
        ''' </summary>
        Public Function DeleteOrDeactivateProduct(productId As String) As ProductDeleteResult
            If String.IsNullOrWhiteSpace(productId) Then
                Return New ProductDeleteResult With {.Success = False, .Message = "Please select a product to delete."}
            End If

            Try
                Dim candidate As DataSet = _dataService.CloneCurrentDataSet()
                Dim table As DataTable = candidate.Tables(DataService.ProductsTable)
                Dim row As DataRow = table.Rows.Find(productId.Trim())

                If row Is Nothing Then
                    Return New ProductDeleteResult With {.Success = False, .Message = "The selected product could not be found."}
                End If

                Dim productName As String = Convert.ToString(row("ProductName"), CultureInfo.InvariantCulture)
                Dim hasSales As Boolean = HasCompletedTransactions(productId.Trim())

                If hasSales Then
                    row("IsActive") = False
                    _dataService.CommitCandidate(candidate)
                    Return New ProductDeleteResult With {
                        .Success = True,
                        .WasDeactivated = True,
                        .Message = """" & productName & """ has past sales records and was deactivated instead of permanently deleted to preserve transaction history."
                    }
                Else
                    row.Delete()
                    table.AcceptChanges()
                    _dataService.CommitCandidate(candidate)
                    Return New ProductDeleteResult With {
                        .Success = True,
                        .WasDeactivated = False,
                        .Message = """" & productName & """ was permanently deleted."
                    }
                End If
            Catch ex As Exception
                Return New ProductDeleteResult With {
                    .Success = False,
                    .Message = "Unable to delete the selected product: " & ex.Message
                }
            End Try
        End Function

        Private Shared Function GenerateNextProductId(productsTable As DataTable) As String
            Dim maxNumber As Integer = 0
            For Each row As DataRow In productsTable.Rows
                Dim idText As String = Convert.ToString(row("ProductID"), CultureInfo.InvariantCulture)
                If idText.StartsWith("PRD-", StringComparison.OrdinalIgnoreCase) AndAlso idText.Length > 4 Then
                    Dim parsed As Integer = 0
                    If Integer.TryParse(idText.Substring(4), parsed) AndAlso parsed > maxNumber Then
                        maxNumber = parsed
                    End If
                End If
            Next

            Dim nextNum As Integer = maxNumber + 1
            Dim candidateId As String = "PRD-" & nextNum.ToString("D4", CultureInfo.InvariantCulture)
            While productsTable.Rows.Find(candidateId) IsNot Nothing
                nextNum += 1
                candidateId = "PRD-" & nextNum.ToString("D4", CultureInfo.InvariantCulture)
            End While
            Return candidateId
        End Function

        Private Shared Function NormalizeCategoryName(category As String) As String
            For Each validCat As String In Product.Categories
                If String.Equals(validCat, If(category, String.Empty).Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return validCat
                End If
            Next
            Return If(category, String.Empty).Trim()
        End Function

        Private Shared Function MapRowToProduct(row As DataRow) As Product
            Dim descVal As String = String.Empty
            If row.Table.Columns.Contains("ProductDescription") AndAlso Not row.IsNull("ProductDescription") Then
                descVal = Convert.ToString(row("ProductDescription"), CultureInfo.InvariantCulture)
            End If

            Return New Product With {
                .ProductID = Convert.ToString(row("ProductID"), CultureInfo.InvariantCulture),
                .ProductName = Convert.ToString(row("ProductName"), CultureInfo.InvariantCulture),
                .ProductDescription = descVal,
                .Category = Convert.ToString(row("Category"), CultureInfo.InvariantCulture),
                .Price = Decimal.Round(Convert.ToDecimal(row("Price"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero),
                .StockQuantity = Convert.ToInt32(row("StockQuantity"), CultureInfo.InvariantCulture),
                .ImagePath = If(row.IsNull("ImagePath"), String.Empty, Convert.ToString(row("ImagePath"), CultureInfo.InvariantCulture)),
                .IsActive = Convert.ToBoolean(row("IsActive"), CultureInfo.InvariantCulture)
            }
        End Function
    End Class
End Namespace
