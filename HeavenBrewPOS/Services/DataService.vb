Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports System.Xml

Namespace Services
    Public Enum DataLoadStatus
        LoadedExisting
        SeededNew
        Corrupted
        StorageError
    End Enum

    Public Class DataLoadResult
        Public Property Status As DataLoadStatus
        Public Property Message As String = String.Empty
        Public Property CanRestoreBackup As Boolean = False
        Public Property CorruptedFilePath As String = String.Empty
        Public Property BackupFilePath As String = String.Empty
    End Class

    ''' <summary>
    ''' Manages the HeavenBrewData DataSet and safe atomic XML persistence.
    ''' </summary>
    Public Class DataService
        Public Const ProductsTable As String = "Products"
        Public Const TransactionsTable As String = "Transactions"
        Public Const TransactionItemsTable As String = "TransactionItems"

        Private _dataSet As DataSet

        Public ReadOnly Property DataDirectory As String
        Public ReadOnly Property DataFilePath As String
        Public ReadOnly Property BackupFilePath As String
        Public ReadOnly Property TempFilePath As String
        Public ReadOnly Property ImagesDirectory As String
        Public ReadOnly Property SeedFilePath As String

        Public ReadOnly Property CurrentDataSet As DataSet
            Get
                Return _dataSet
            End Get
        End Property

        Public Sub New(Optional customDataDirectory As String = Nothing, Optional customSeedFilePath As String = Nothing)
            If String.IsNullOrWhiteSpace(customDataDirectory) Then
                DataDirectory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "HeavensBrewPOS")
            Else
                DataDirectory = customDataDirectory
            End If

            DataFilePath = Path.Combine(DataDirectory, "HeavenBrewData.xml")
            BackupFilePath = Path.Combine(DataDirectory, "HeavenBrewData.xml.bak")
            TempFilePath = Path.Combine(DataDirectory, "HeavenBrewData.xml.tmp")
            ImagesDirectory = Path.Combine(DataDirectory, "Images")

            If String.IsNullOrWhiteSpace(customSeedFilePath) Then
                SeedFilePath = Path.Combine(Application.StartupPath, "Data", "SeedData.xml")
            Else
                SeedFilePath = customSeedFilePath
            End If

            _dataSet = CreateEmptySchema()
        End Sub

        ''' <summary>
        ''' Defines the strongly typed DataSet schema (Products, Transactions, TransactionItems)
        ''' and relationships so Decimal and DateTime types stay consistent across locales.
        ''' </summary>
        Public Shared Function CreateEmptySchema() As DataSet
            Dim ds As New DataSet("HeavenBrewData") With {
                .Locale = CultureInfo.InvariantCulture
            }

            ' 1. Products table
            Dim products As New DataTable(ProductsTable) With {.Locale = CultureInfo.InvariantCulture}
            Dim colProdId As New DataColumn("ProductID", GetType(String)) With {.AllowDBNull = False}
            products.Columns.Add(colProdId)
            products.Columns.Add(New DataColumn("ProductName", GetType(String)) With {.AllowDBNull = False})
            products.Columns.Add(New DataColumn("ProductDescription", GetType(String)) With {.AllowDBNull = True, .DefaultValue = String.Empty})
            products.Columns.Add(New DataColumn("Category", GetType(String)) With {.AllowDBNull = False})
            products.Columns.Add(New DataColumn("Price", GetType(Decimal)) With {.AllowDBNull = False})
            products.Columns.Add(New DataColumn("StockQuantity", GetType(Integer)) With {.AllowDBNull = False})
            products.Columns.Add(New DataColumn("ImagePath", GetType(String)) With {.AllowDBNull = True, .DefaultValue = String.Empty})
            products.Columns.Add(New DataColumn("IsActive", GetType(Boolean)) With {.AllowDBNull = False, .DefaultValue = True})
            products.PrimaryKey = New DataColumn() {colProdId}
            ds.Tables.Add(products)

            ' 2. Transactions table
            Dim txns As New DataTable(TransactionsTable) With {.Locale = CultureInfo.InvariantCulture}
            Dim colTxnId As New DataColumn("TransactionID", GetType(String)) With {.AllowDBNull = False}
            txns.Columns.Add(colTxnId)
            txns.Columns.Add(New DataColumn("TransactionDate", GetType(DateTime)) With {.AllowDBNull = False})
            txns.Columns.Add(New DataColumn("OrderType", GetType(String)) With {.AllowDBNull = False})
            txns.Columns.Add(New DataColumn("TotalAmount", GetType(Decimal)) With {.AllowDBNull = False})
            txns.Columns.Add(New DataColumn("CashReceived", GetType(Decimal)) With {.AllowDBNull = False})
            txns.Columns.Add(New DataColumn("ChangeAmount", GetType(Decimal)) With {.AllowDBNull = False})
            txns.Columns.Add(New DataColumn("PaymentMethod", GetType(String)) With {.AllowDBNull = False})
            txns.PrimaryKey = New DataColumn() {colTxnId}
            ds.Tables.Add(txns)

            ' 3. TransactionItems table
            Dim items As New DataTable(TransactionItemsTable) With {.Locale = CultureInfo.InvariantCulture}
            Dim colItemId As New DataColumn("ItemID", GetType(String)) With {.AllowDBNull = False}
            items.Columns.Add(colItemId)
            items.Columns.Add(New DataColumn("TransactionID", GetType(String)) With {.AllowDBNull = False})
            items.Columns.Add(New DataColumn("ProductID", GetType(String)) With {.AllowDBNull = False})
            items.Columns.Add(New DataColumn("ProductName", GetType(String)) With {.AllowDBNull = False})
            items.Columns.Add(New DataColumn("UnitPrice", GetType(Decimal)) With {.AllowDBNull = False})
            items.Columns.Add(New DataColumn("Quantity", GetType(Integer)) With {.AllowDBNull = False})
            items.Columns.Add(New DataColumn("LineTotal", GetType(Decimal)) With {.AllowDBNull = False})
            items.PrimaryKey = New DataColumn() {colItemId}
            ds.Tables.Add(items)

            ' Foreign key relationships
            ds.Relations.Add(New DataRelation(
                "FK_TransactionItems_Transactions",
                txns.Columns("TransactionID"),
                items.Columns("TransactionID"),
                True))

            ds.Relations.Add(New DataRelation(
                "FK_TransactionItems_Products",
                products.Columns("ProductID"),
                items.Columns("ProductID"),
                True))

            Return ds
        End Function

        ''' <summary>
        ''' Loads existing XML storage or seeds on first run.
        ''' Never silently overwrites a corrupted existing data file with sample records.
        ''' </summary>
        Public Function InitializeStorage() As DataLoadResult
            Try
                Directory.CreateDirectory(DataDirectory)
                Directory.CreateDirectory(ImagesDirectory)
            Catch ex As Exception
                Return New DataLoadResult With {
                    .Status = DataLoadStatus.StorageError,
                    .Message = "Unable to prepare the local data directory (" & DataDirectory & "): " & ex.Message
                }
            End Try

            If Not File.Exists(DataFilePath) Then
                Try
                    Dim seeded As DataSet = LoadSeedData()
                    CommitCandidate(seeded)
                    Return New DataLoadResult With {
                        .Status = DataLoadStatus.SeededNew,
                        .Message = "Initialized new local data store from SeedData.xml."
                    }
                Catch ex As Exception
                    Return New DataLoadResult With {
                        .Status = DataLoadStatus.StorageError,
                        .Message = "Failed to initialize data store from SeedData.xml: " & ex.Message
                    }
                End Try
            End If

            ' Existing data file found: validate without overwriting on failure.
            Try
                Dim loaded As DataSet = LoadDataSetFromFile(DataFilePath)
                _dataSet = loaded
                Return New DataLoadResult With {
                    .Status = DataLoadStatus.LoadedExisting,
                    .Message = "Loaded existing data store."
                }
            Catch ex As Exception
                Dim canRestore As Boolean = False
                If File.Exists(BackupFilePath) Then
                    Try
                        Dim backupCheck As DataSet = LoadDataSetFromFile(BackupFilePath)
                        canRestore = (backupCheck IsNot Nothing)
                    Catch
                        canRestore = False
                    End Try
                End If

                Return New DataLoadResult With {
                    .Status = DataLoadStatus.Corrupted,
                    .Message = "The existing data file could not be read and was preserved without overwriting: " & ex.Message,
                    .CanRestoreBackup = canRestore,
                    .CorruptedFilePath = DataFilePath,
                    .BackupFilePath = BackupFilePath
                }
            End Try
        End Function

        ''' <summary>
        ''' Restores the last valid backup after preserving a timestamped copy of the corrupted file.
        ''' </summary>
        Public Function RestoreFromBackup() As Boolean
            If Not File.Exists(BackupFilePath) Then
                Return False
            End If

            Dim backupData As DataSet = LoadDataSetFromFile(BackupFilePath)
            If File.Exists(DataFilePath) Then
                Dim quarantinePath As String = Path.Combine(
                    DataDirectory,
                    "HeavenBrewData.corrupted." & DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) & ".xml")
                File.Copy(DataFilePath, quarantinePath, True)
            End If

            CommitCandidate(backupData)
            Return True
        End Function

        ''' <summary>
        ''' Returns a deep copy of the active DataSet so multi-step mutations can be staged
        ''' and discarded safely if disk persistence fails.
        ''' </summary>
        Public Function CloneCurrentDataSet() As DataSet
            Dim copy As DataSet = CreateEmptySchema()
            copy.EnforceConstraints = False
            For Each srcTable As DataTable In _dataSet.Tables
                Dim dstTable As DataTable = copy.Tables(srcTable.TableName)
                For Each row As DataRow In srcTable.Rows
                    dstTable.ImportRow(row)
                Next
            Next
            copy.EnforceConstraints = True
            copy.AcceptChanges()
            Return copy
        End Function

        ''' <summary>
        ''' Writes candidate DataSet to a temporary file, verifies readback, and swaps it atomically
        ''' while maintaining a backup of the previous valid data file.
        ''' </summary>
        Public Sub CommitCandidate(candidate As DataSet)
            If candidate Is Nothing Then
                Throw New ArgumentNullException("candidate")
            End If

            Directory.CreateDirectory(DataDirectory)

            ' Write UTF-8 XML to temp file first.
            Using fs As New FileStream(TempFilePath, FileMode.Create, FileAccess.Write, FileShare.None)
                Using xw As XmlWriter = XmlWriter.Create(fs, New XmlWriterSettings With {
                    .Indent = True,
                    .Encoding = New System.Text.UTF8Encoding(False)
                })
                    candidate.WriteXml(xw, XmlWriteMode.IgnoreSchema)
                End Using
                fs.Flush(True)
            End Using

            ' Read back the temp file to confirm integrity before touching the live store.
            Dim verified As DataSet = LoadDataSetFromFile(TempFilePath)

            If File.Exists(DataFilePath) Then
                File.Replace(TempFilePath, DataFilePath, BackupFilePath, True)
            Else
                File.Move(TempFilePath, DataFilePath)
                File.Copy(DataFilePath, BackupFilePath, True)
            End If

            _dataSet = verified
        End Sub

        ''' <summary>
        ''' Copies a user-selected product image into LocalAppData\HeavensBrewPOS\Images
        ''' and returns the relative path for XML storage.
        ''' </summary>
        Public Function ImportProductImage(sourceFilePath As String) As String
            If String.IsNullOrWhiteSpace(sourceFilePath) OrElse Not File.Exists(sourceFilePath) Then
                Throw New FileNotFoundException("Selected image file was not found.", sourceFilePath)
            End If

            ' Verify the file is a valid image before copying.
            Dim bytes As Byte() = File.ReadAllBytes(sourceFilePath)
            Using ms As New MemoryStream(bytes)
                Using testImg As Image = Image.FromStream(ms)
                    If testImg.Width <= 0 OrElse testImg.Height <= 0 Then
                        Throw New InvalidDataException("The selected file is not a valid image.")
                    End If
                End Using
            End Using

            Directory.CreateDirectory(ImagesDirectory)
            Dim ext As String = Path.GetExtension(sourceFilePath).ToLowerInvariant()
            If ext <> ".png" AndAlso ext <> ".jpg" AndAlso ext <> ".jpeg" AndAlso ext <> ".bmp" Then
                ext = ".png"
            End If

            Dim fileName As String = "product_" & Guid.NewGuid().ToString("N") & ext
            Dim destination As String = Path.Combine(ImagesDirectory, fileName)
            File.WriteAllBytes(destination, bytes)
            Return Path.Combine("Images", fileName)
        End Function

        Private Function LoadSeedData() As DataSet
            If File.Exists(SeedFilePath) Then
                Return LoadDataSetFromFile(SeedFilePath)
            End If

            Dim asmDir As String = Path.GetDirectoryName(GetType(DataService).Assembly.Location)
            If Not String.IsNullOrEmpty(asmDir) Then
                Dim asmSeed As String = Path.Combine(asmDir, "Data", "SeedData.xml")
                If File.Exists(asmSeed) Then
                    Return LoadDataSetFromFile(asmSeed)
                End If
            End If

            ' Fallback check when running from a nested bin\Debug or bin\Release path
            Dim fallbackSeed As String = Path.GetFullPath(Path.Combine(Application.StartupPath, "..\..\Data\SeedData.xml"))
            If File.Exists(fallbackSeed) Then
                Return LoadDataSetFromFile(fallbackSeed)
            End If

            Throw New FileNotFoundException("SeedData.xml was not found at " & SeedFilePath)
        End Function

        Private Function LoadDataSetFromFile(filePath As String) As DataSet
            Dim ds As DataSet = CreateEmptySchema()
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                ds.ReadXml(fs, XmlReadMode.IgnoreSchema)
            End Using

            ' Validate that monetary values remain rounded to 2 decimal places.
            For Each row As DataRow In ds.Tables(ProductsTable).Rows
                row("Price") = Decimal.Round(Convert.ToDecimal(row("Price"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
            Next
            For Each row As DataRow In ds.Tables(TransactionsTable).Rows
                row("TotalAmount") = Decimal.Round(Convert.ToDecimal(row("TotalAmount"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
                row("CashReceived") = Decimal.Round(Convert.ToDecimal(row("CashReceived"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
                row("ChangeAmount") = Decimal.Round(Convert.ToDecimal(row("ChangeAmount"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
            Next
            For Each row As DataRow In ds.Tables(TransactionItemsTable).Rows
                row("UnitPrice") = Decimal.Round(Convert.ToDecimal(row("UnitPrice"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
                row("LineTotal") = Decimal.Round(Convert.ToDecimal(row("LineTotal"), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero)
            Next

            ds.AcceptChanges()
            Return ds
        End Function
    End Class
End Namespace
