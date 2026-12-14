Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Linq
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models

Namespace Services
    Public Class CartReconciliationResult
        Public Property HasChanges As Boolean
        Public Property Notices As List(Of String) = New List(Of String)()
    End Class

    Public Class CheckoutResult
        Public Property Success As Boolean
        Public Property Transaction As Transaction
        Public Property Message As String = String.Empty
    End Class

    ''' <summary>
    ''' Manages cart calculations, cart-to-catalog reconciliation, atomic checkout,
    ''' transaction history queries, and dashboard KPI computations.
    ''' </summary>
    Public Class TransactionService
        Private ReadOnly _dataService As DataService
        Private ReadOnly _productService As ProductService

        Public Sub New(dataService As DataService, productService As ProductService)
            If dataService Is Nothing Then
                Throw New ArgumentNullException("dataService")
            End If
            If productService Is Nothing Then
                Throw New ArgumentNullException("productService")
            End If
            _dataService = dataService
            _productService = productService
        End Sub

        ''' <summary>
        ''' Calculates the total item count across all active cart rows.
        ''' </summary>
        Public Shared Function CalculateCartItemCount(cart As IEnumerable(Of CartItem)) As Integer
            If cart Is Nothing Then
                Return 0
            End If
            Return cart.Sum(Function(c) c.Quantity)
        End Function

        ''' <summary>
        ''' Calculates the exact Decimal grand total for the active cart.
        ''' </summary>
        Public Shared Function CalculateCartTotal(cart As IEnumerable(Of CartItem)) As Decimal
            If cart Is Nothing Then
                Return 0D
            End If
            Dim total As Decimal = 0D
            For Each item As CartItem In cart
                total += item.LineTotal
            Next
            Return Decimal.Round(total, 2, MidpointRounding.AwayFromZero)
        End Function

        ''' <summary>
        ''' Reconciles active cart items against the latest persisted catalog after product edits or deletions.
        ''' </summary>
        Public Function ReconcileCart(cart As List(Of CartItem)) As CartReconciliationResult
            Dim result As New CartReconciliationResult()
            If cart Is Nothing OrElse cart.Count = 0 Then
                Return result
            End If

            For i As Integer = cart.Count - 1 To 0 Step -1
                Dim item As CartItem = cart(i)
                Dim latest As Product = _productService.GetProductById(item.ProductID)

                If latest Is Nothing OrElse Not latest.IsActive Then
                    result.Notices.Add(item.ProductName & " was removed from the order because it is no longer available.")
                    cart.RemoveAt(i)
                    result.HasChanges = True
                    Continue For
                End If

                If latest.StockQuantity <= 0 Then
                    result.Notices.Add(latest.ProductName & " was removed from the order because it is now out of stock.")
                    cart.RemoveAt(i)
                    result.HasChanges = True
                    Continue For
                End If

                If item.Quantity > latest.StockQuantity Then
                    result.Notices.Add(latest.ProductName & " quantity was reduced from " & item.Quantity.ToString() & " to " & latest.StockQuantity.ToString() & " due to updated stock.")
                    item.Quantity = latest.StockQuantity
                    result.HasChanges = True
                End If

                If item.UnitPrice <> latest.Price Then
                    result.Notices.Add(latest.ProductName & " price was updated from " & CurrencyHelper.FormatPeso(item.UnitPrice) & " to " & CurrencyHelper.FormatPeso(latest.Price) & ".")
                    item.UnitPrice = latest.Price
                    result.HasChanges = True
                End If

                If Not String.Equals(item.ProductName, latest.ProductName, StringComparison.Ordinal) Then
                    item.ProductName = latest.ProductName
                    result.HasChanges = True
                End If

                item.Category = latest.Category
                item.ImagePath = latest.ImagePath
                item.AvailableStock = latest.StockQuantity
            Next

            Return result
        End Function

        ''' <summary>
        ''' Validates the cart and cash payment, creates transaction and item records, deducts stock,
        ''' and commits all changes atomically. Any disk error leaves live stock and history unchanged.
        ''' </summary>
        Public Function CompleteTransaction(
            cart As List(Of CartItem),
            orderType As OrderType,
            rawCashInput As String,
            Optional transactionTimestamp As DateTime? = Nothing) As CheckoutResult

            If cart Is Nothing OrElse cart.Count = 0 Then
                Return New CheckoutResult With {.Success = False, .Message = "Your order is empty. Add at least one item before payment."}
            End If

            ' Verify every cart item against live catalog before persisting.
            Dim candidate As DataSet = _dataService.CloneCurrentDataSet()
            Dim productsTable As DataTable = candidate.Tables(DataService.ProductsTable)
            Dim txnsTable As DataTable = candidate.Tables(DataService.TransactionsTable)
            Dim itemsTable As DataTable = candidate.Tables(DataService.TransactionItemsTable)

            Dim computedTotal As Decimal = 0D
            For Each item As CartItem In cart
                If item.Quantity <= 0 Then
                    Return New CheckoutResult With {.Success = False, .Message = "Invalid item quantity detected for " & item.ProductName & "."}
                End If

                Dim prodRow As DataRow = productsTable.Rows.Find(item.ProductID)
                If prodRow Is Nothing Then
                    Return New CheckoutResult With {.Success = False, .Message = item.ProductName & " no longer exists in the catalog."}
                End If

                Dim isActive As Boolean = Convert.ToBoolean(prodRow("IsActive"), CultureInfo.InvariantCulture)
                If Not isActive Then
                    Return New CheckoutResult With {.Success = False, .Message = item.ProductName & " is currently inactive and cannot be purchased."}
                End If

                Dim currentStock As Integer = Convert.ToInt32(prodRow("StockQuantity"), CultureInfo.InvariantCulture)
                If item.Quantity > currentStock Then
                    Return New CheckoutResult With {
                        .Success = False,
                        .Message = "Insufficient stock for " & item.ProductName & ". Available: " & currentStock.ToString() & ", Requested: " & item.Quantity.ToString() & "."
                    }
                End If

                Dim currentPrice As Decimal = Decimal.Round(Convert.ToDecimal(prodRow("Price"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
                If currentPrice <> item.UnitPrice Then
                    Return New CheckoutResult With {
                        .Success = False,
                        .Message = "The price of " & item.ProductName & " changed to " & CurrencyHelper.FormatPeso(currentPrice) & ". Please review the updated order total before paying."
                    }
                End If

                computedTotal += Decimal.Round(currentPrice * CDec(item.Quantity), 2, MidpointRounding.AwayFromZero)
            Next

            computedTotal = Decimal.Round(computedTotal, 2, MidpointRounding.AwayFromZero)

            Dim cashReceived As Decimal = 0D
            Dim changeAmount As Decimal = 0D
            Dim cashCheck As ValidationResult = ValidationHelper.ValidateCashPayment(computedTotal, rawCashInput, cashReceived, changeAmount)
            If Not cashCheck.IsValid Then
                Return New CheckoutResult With {.Success = False, .Message = cashCheck.Message}
            End If

            Try
                Dim nowStamp As DateTime = If(transactionTimestamp.HasValue, transactionTimestamp.Value, DateTime.Now)
                Dim txnId As String = GenerateNextTransactionId(txnsTable, nowStamp)
                Dim orderTypeText As String = OrderTypeHelper.ToDisplayString(orderType)

                ' 1. Insert Transaction header
                Dim txnRow As DataRow = txnsTable.NewRow()
                txnRow("TransactionID") = txnId
                txnRow("TransactionDate") = nowStamp
                txnRow("OrderType") = orderTypeText
                txnRow("TotalAmount") = computedTotal
                txnRow("CashReceived") = cashReceived
                txnRow("ChangeAmount") = changeAmount
                txnRow("PaymentMethod") = "Cash"
                txnsTable.Rows.Add(txnRow)

                ' 2. Insert TransactionItems snapshots and deduct stock on cloned DataSet
                Dim nextItemSeq As Integer = GetMaxItemSequence(itemsTable)
                For Each item As CartItem In cart
                    nextItemSeq += 1
                    Dim prodRow As DataRow = productsTable.Rows.Find(item.ProductID)
                    Dim latestName As String = Convert.ToString(prodRow("ProductName"), CultureInfo.InvariantCulture)
                    Dim unitPrice As Decimal = Decimal.Round(Convert.ToDecimal(prodRow("Price"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
                    Dim lineTotal As Decimal = Decimal.Round(unitPrice * CDec(item.Quantity), 2, MidpointRounding.AwayFromZero)

                    Dim itemRow As DataRow = itemsTable.NewRow()
                    itemRow("ItemID") = "ITM-" & nextItemSeq.ToString("D6", CultureInfo.InvariantCulture)
                    itemRow("TransactionID") = txnId
                    itemRow("ProductID") = item.ProductID
                    itemRow("ProductName") = latestName
                    itemRow("UnitPrice") = unitPrice
                    itemRow("Quantity") = item.Quantity
                    itemRow("LineTotal") = lineTotal
                    itemsTable.Rows.Add(itemRow)

                    Dim updatedStock As Integer = Convert.ToInt32(prodRow("StockQuantity"), CultureInfo.InvariantCulture) - item.Quantity
                    prodRow("StockQuantity") = updatedStock
                Next

                ' 3. Commit transaction + stock deduction atomically to XML
                _dataService.CommitCandidate(candidate)

                Dim savedTxn As Transaction = GetTransactionById(txnId)
                Return New CheckoutResult With {
                    .Success = True,
                    .Transaction = savedTxn,
                    .Message = "Payment completed successfully."
                }
            Catch ex As Exception
                Return New CheckoutResult With {
                    .Success = False,
                    .Message = "Unable to save the transaction. No stock was deducted and your current order was preserved. Details: " & ex.Message
                }
            End Try
        End Function

        Public Function GetAllTransactions() As List(Of Transaction)
            Dim txnsTable As DataTable = _dataService.CurrentDataSet.Tables(DataService.TransactionsTable)
            Dim itemsTable As DataTable = _dataService.CurrentDataSet.Tables(DataService.TransactionItemsTable)

            Dim itemsByTxn As New Dictionary(Of String, List(Of TransactionItem))(StringComparer.OrdinalIgnoreCase)
            For Each itemRow As DataRow In itemsTable.Rows
                Dim item As TransactionItem = MapRowToTransactionItem(itemRow)
                If Not itemsByTxn.ContainsKey(item.TransactionID) Then
                    itemsByTxn(item.TransactionID) = New List(Of TransactionItem)()
                End If
                itemsByTxn(item.TransactionID).Add(item)
            Next

            Dim result As New List(Of Transaction)()
            For Each txnRow As DataRow In txnsTable.Rows
                Dim txn As Transaction = MapRowToTransaction(txnRow)
                If itemsByTxn.ContainsKey(txn.TransactionID) Then
                    txn.Items = itemsByTxn(txn.TransactionID)
                End If
                result.Add(txn)
            Next

            Return result.OrderByDescending(Function(t) t.TransactionDate).ThenByDescending(Function(t) t.TransactionID, StringComparer.OrdinalIgnoreCase).ToList()
        End Function

        Public Function GetTransactionById(transactionId As String) As Transaction
            If String.IsNullOrWhiteSpace(transactionId) Then
                Return Nothing
            End If
            Return GetAllTransactions().FirstOrDefault(Function(t) String.Equals(t.TransactionID, transactionId.Trim(), StringComparison.OrdinalIgnoreCase))
        End Function

        Public Function SearchTransactions(transactionIdFilter As String, filterByDate As Boolean, targetDate As DateTime) As List(Of Transaction)
            Dim query As IEnumerable(Of Transaction) = GetAllTransactions()

            Dim trimmedId As String = If(transactionIdFilter, String.Empty).Trim()
            If trimmedId.Length > 0 Then
                query = query.Where(Function(t) t.TransactionID.IndexOf(trimmedId, StringComparison.OrdinalIgnoreCase) >= 0)
            End If

            If filterByDate Then
                Dim dayStart As DateTime = targetDate.Date
                Dim dayEnd As DateTime = dayStart.AddDays(1)
                query = query.Where(Function(t) t.TransactionDate >= dayStart AndAlso t.TransactionDate < dayEnd)
            End If

            Return query.ToList()
        End Function

        ''' <summary>
        ''' Computes sales dashboard KPIs for the specified date (defaults to today) with safe zero-division guards.
        ''' </summary>
        Public Function GetDashboardMetrics(Optional reportingDate As DateTime? = Nothing) As DashboardMetrics
            Dim targetDay As DateTime = If(reportingDate.HasValue, reportingDate.Value.Date, DateTime.Today)
            Dim allTxns As List(Of Transaction) = GetAllTransactions()
            Dim dayTxns As List(Of Transaction) = allTxns.Where(Function(t) t.TransactionDate.Date = targetDay).ToList()

            Dim totalSales As Decimal = 0D
            For Each t As Transaction In dayTxns
                totalSales += t.TotalAmount
            Next
            totalSales = Decimal.Round(totalSales, 2, MidpointRounding.AwayFromZero)

            Dim completedCount As Integer = dayTxns.Count
            Dim avgOrder As Decimal = If(completedCount > 0, Decimal.Round(totalSales / CDec(completedCount), 2, MidpointRounding.AwayFromZero), 0D)

            Dim bestSellerMap As New Dictionary(Of String, BestSellerSummary)(StringComparer.OrdinalIgnoreCase)
            For Each t As Transaction In dayTxns
                For Each item As TransactionItem In t.Items
                    Dim key As String = item.ProductID & "|" & item.ProductName
                    If Not bestSellerMap.ContainsKey(key) Then
                        bestSellerMap(key) = New BestSellerSummary With {
                            .ProductID = item.ProductID,
                            .ProductName = item.ProductName,
                            .QuantitySold = 0,
                            .TotalRevenue = 0D
                        }
                    End If
                    bestSellerMap(key).QuantitySold += item.Quantity
                    bestSellerMap(key).TotalRevenue = Decimal.Round(bestSellerMap(key).TotalRevenue + item.LineTotal, 2, MidpointRounding.AwayFromZero)
                Next
            Next

            Dim topSellers As List(Of BestSellerSummary) = bestSellerMap.Values _
                .OrderByDescending(Function(b) b.QuantitySold) _
                .ThenByDescending(Function(b) b.TotalRevenue) _
                .Take(6) _
                .ToList()

            Return New DashboardMetrics With {
                .ReportingDate = targetDay,
                .TotalSales = totalSales,
                .CompletedOrders = completedCount,
                .AverageOrderValue = avgOrder,
                .LowStockCount = _productService.CountLowStockActiveProducts(),
                .BestSellers = topSellers,
                .RecentTransactions = allTxns.Take(10).ToList()
            }
        End Function

        Private Shared Function GenerateNextTransactionId(txnsTable As DataTable, stamp As DateTime) As String
            Dim prefix As String = "TXN-" & stamp.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & "-"
            Dim maxSeq As Integer = 0

            For Each row As DataRow In txnsTable.Rows
                Dim idText As String = Convert.ToString(row("TransactionID"), CultureInfo.InvariantCulture)
                If idText.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) Then
                    Dim seqPart As String = idText.Substring(prefix.Length)
                    Dim parsed As Integer = 0
                    If Integer.TryParse(seqPart, parsed) AndAlso parsed > maxSeq Then
                        maxSeq = parsed
                    End If
                End If
            Next

            Dim nextSeq As Integer = maxSeq + 1
            Dim candidate As String = prefix & nextSeq.ToString("D4", CultureInfo.InvariantCulture)
            While txnsTable.Rows.Find(candidate) IsNot Nothing
                nextSeq += 1
                candidate = prefix & nextSeq.ToString("D4", CultureInfo.InvariantCulture)
            End While
            Return candidate
        End Function

        Private Shared Function GetMaxItemSequence(itemsTable As DataTable) As Integer
            Dim maxSeq As Integer = 0
            For Each row As DataRow In itemsTable.Rows
                Dim idText As String = Convert.ToString(row("ItemID"), CultureInfo.InvariantCulture)
                If idText.StartsWith("ITM-", StringComparison.OrdinalIgnoreCase) AndAlso idText.Length > 4 Then
                    Dim parsed As Integer = 0
                    If Integer.TryParse(idText.Substring(4), parsed) AndAlso parsed > maxSeq Then
                        maxSeq = parsed
                    End If
                End If
            Next
            Return maxSeq
        End Function

        Private Shared Function MapRowToTransaction(row As DataRow) As Transaction
            Return New Transaction With {
                .TransactionID = Convert.ToString(row("TransactionID"), CultureInfo.InvariantCulture),
                .TransactionDate = Convert.ToDateTime(row("TransactionDate"), CultureInfo.InvariantCulture),
                .OrderType = Convert.ToString(row("OrderType"), CultureInfo.InvariantCulture),
                .TotalAmount = Decimal.Round(Convert.ToDecimal(row("TotalAmount"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero),
                .CashReceived = Decimal.Round(Convert.ToDecimal(row("CashReceived"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero),
                .ChangeAmount = Decimal.Round(Convert.ToDecimal(row("ChangeAmount"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero),
                .PaymentMethod = Convert.ToString(row("PaymentMethod"), CultureInfo.InvariantCulture)
            }
        End Function

        Private Shared Function MapRowToTransactionItem(row As DataRow) As TransactionItem
            Return New TransactionItem With {
                .ItemID = Convert.ToString(row("ItemID"), CultureInfo.InvariantCulture),
                .TransactionID = Convert.ToString(row("TransactionID"), CultureInfo.InvariantCulture),
                .ProductID = Convert.ToString(row("ProductID"), CultureInfo.InvariantCulture),
                .ProductName = Convert.ToString(row("ProductName"), CultureInfo.InvariantCulture),
                .UnitPrice = Decimal.Round(Convert.ToDecimal(row("UnitPrice"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero),
                .Quantity = Convert.ToInt32(row("Quantity"), CultureInfo.InvariantCulture),
                .LineTotal = Decimal.Round(Convert.ToDecimal(row("LineTotal"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
            }
        End Function
    End Class
End Namespace
