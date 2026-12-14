Option Strict On
Option Explicit On

Namespace Models
    ''' <summary>
    ''' Represents a single menu item sold at Heaven's Brew.
    ''' </summary>
    Public Class Product
        Public Shared ReadOnly Categories As String() = {"Coffee", "Non-coffee", "Pastries", "Food"}
        Public Shared ReadOnly FilterCategories As String() = {"All", "Coffee", "Non-coffee", "Pastries", "Food"}

        Public Property ProductID As String = String.Empty
        Public Property ProductName As String = String.Empty
        Public Property ProductDescription As String = String.Empty
        Public Property Category As String = String.Empty
        Public Property Price As Decimal = 0D
        Public Property StockQuantity As Integer = 0
        Public Property ImagePath As String = String.Empty
        Public Property IsActive As Boolean = True

        Public ReadOnly Property AvailabilityText As String
            Get
                Return If(IsActive, "Active", "Inactive")
            End Get
        End Property

        Public ReadOnly Property IsOutOfStock As Boolean
            Get
                Return StockQuantity <= 0
            End Get
        End Property

        Public ReadOnly Property IsLowStock As Boolean
            Get
                Return IsActive AndAlso StockQuantity > 0 AndAlso StockQuantity <= 5
            End Get
        End Property

        Public Function Clone() As Product
            Return New Product With {
                .ProductID = Me.ProductID,
                .ProductName = Me.ProductName,
                .ProductDescription = Me.ProductDescription,
                .Category = Me.Category,
                .Price = Me.Price,
                .StockQuantity = Me.StockQuantity,
                .ImagePath = Me.ImagePath,
                .IsActive = Me.IsActive
            }
        End Function
    End Class
End Namespace
