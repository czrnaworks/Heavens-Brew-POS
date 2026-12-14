Option Strict On
Option Explicit On

Namespace Models
    ''' <summary>
    ''' Represents one line item in the cashier's active customer order.
    ''' </summary>
    Public Class CartItem
        Public Property ProductID As String = String.Empty
        Public Property ProductName As String = String.Empty
        Public Property Category As String = String.Empty
        Public Property UnitPrice As Decimal = 0D
        Public Property Quantity As Integer = 1
        Public Property AvailableStock As Integer = 0
        Public Property ImagePath As String = String.Empty

        ''' <summary>
        ''' Computed subtotal for this cart line using exact Decimal rounding.
        ''' </summary>
        Public ReadOnly Property LineTotal As Decimal
            Get
                Return Decimal.Round(UnitPrice * CDec(Quantity), 2, MidpointRounding.AwayFromZero)
            End Get
        End Property
    End Class
End Namespace
