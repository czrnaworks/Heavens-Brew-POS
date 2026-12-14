Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Linq

Namespace Models
    ''' <summary>
    ''' Supported order service modes in the POS interface.
    ''' </summary>
    Public Enum OrderType
        DineIn
        Takeout
    End Enum

    ''' <summary>
    ''' Primary sections available in the main navigation bar.
    ''' </summary>
    Public Enum AppSection
        PointOfSale
        Products
        Transactions
        Dashboard
    End Enum

    ''' <summary>
    ''' Conversion helpers for OrderType display values stored in XML.
    ''' </summary>
    Public NotInheritable Class OrderTypeHelper
        Private Sub New()
        End Sub

        Public Shared Function ToDisplayString(value As OrderType) As String
            If value = OrderType.Takeout Then
                Return "Takeout"
            End If
            Return "Dine-in"
        End Function

        Public Shared Function FromString(value As String) As OrderType
            If String.Equals(If(value, String.Empty).Trim(), "Takeout", StringComparison.OrdinalIgnoreCase) Then
                Return OrderType.Takeout
            End If
            Return OrderType.DineIn
        End Function
    End Class

    ''' <summary>
    ''' Historical snapshot of one item purchased inside a completed transaction.
    ''' </summary>
    Public Class TransactionItem
        Public Property ItemID As String = String.Empty
        Public Property TransactionID As String = String.Empty
        Public Property ProductID As String = String.Empty
        Public Property ProductName As String = String.Empty
        Public Property UnitPrice As Decimal = 0D
        Public Property Quantity As Integer = 0
        Public Property LineTotal As Decimal = 0D
    End Class

    ''' <summary>
    ''' Completed café sale persisted in XML storage.
    ''' </summary>
    Public Class Transaction
        Public Property TransactionID As String = String.Empty
        Public Property TransactionDate As DateTime = DateTime.Now
        Public Property OrderType As String = "Dine-in"
        Public Property TotalAmount As Decimal = 0D
        Public Property CashReceived As Decimal = 0D
        Public Property ChangeAmount As Decimal = 0D
        Public Property PaymentMethod As String = "Cash"
        Public Property Items As List(Of TransactionItem) = New List(Of TransactionItem)()

        Public ReadOnly Property TotalItemQuantity As Integer
            Get
                If Items Is Nothing OrElse Items.Count = 0 Then
                    Return 0
                End If
                Return Items.Sum(Function(i) i.Quantity)
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Aggregated ranking entry for the sales dashboard best-sellers panel.
    ''' </summary>
    Public Class BestSellerSummary
        Public Property ProductID As String = String.Empty
        Public Property ProductName As String = String.Empty
        Public Property QuantitySold As Integer = 0
        Public Property TotalRevenue As Decimal = 0D
    End Class

    ''' <summary>
    ''' Calculated KPI snapshot displayed on DashboardView.
    ''' </summary>
    Public Class DashboardMetrics
        Public Property ReportingDate As DateTime = DateTime.Today
        Public Property TotalSales As Decimal = 0D
        Public Property CompletedOrders As Integer = 0
        Public Property AverageOrderValue As Decimal = 0D
        Public Property LowStockCount As Integer = 0
        Public Property BestSellers As List(Of BestSellerSummary) = New List(Of BestSellerSummary)()
        Public Property RecentTransactions As List(Of Transaction) = New List(Of Transaction)()
    End Class
End Namespace
