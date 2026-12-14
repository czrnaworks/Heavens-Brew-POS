Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports HeavenBrewPOS.Helpers
Imports HeavenBrewPOS.Models
Imports HeavenBrewPOS.Services
Imports HeavenBrewPOS.Views

''' <summary>
''' Main application window providing an expanded editorial left sidebar navigation and hosting
''' all primary views while preserving unfinished orders across navigation.
''' </summary>
Public Class MainForm
    Private _dataService As DataService
    Private _productService As ProductService
    Private _transactionService As TransactionService
    Private _receiptService As ReceiptService
    Private ReadOnly _sharedCart As New List(Of CartItem)()

    Private _posView As POSView
    Private _productsView As ProductsView
    Private _transactionsView As TransactionsView
    Private _dashboardView As DashboardView
    Private _activeSection As AppSection = AppSection.PointOfSale
    Private _activeNavButton As Button = Nothing
    Private _hoveredNavButton As Button = Nothing
    Private _isExitHovered As Boolean = False
    Private _isExitConfirmed As Boolean = False
    Private _customDataDirectory As String = Nothing

    Private ReadOnly _navIconsActive As New Dictionary(Of Button, Bitmap)()
    Private ReadOnly _navIconsInactive As New Dictionary(Of Button, Bitmap)()
    Private _exitIconDefault As Bitmap
    Private _exitIconHover As Bitmap

    Public Sub New()
        InitializeComponent()
        If Not Me.DesignMode Then
            ApplyTheme()
        End If
    End Sub

    Public Sub New(customDataDirectory As String)
        Me.New()
        _customDataDirectory = customDataDirectory
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Me.DesignMode Then
            Return
        End If

        LoadBrandAndNavIcons()
        If Not InitializeServicesAndStorage() Then
            _isExitConfirmed = True
            Me.Close()
            Return
        End If

        InitializeViews()
        NavigateTo(AppSection.PointOfSale)
    End Sub

    Private Function InitializeServicesAndStorage() As Boolean
        _dataService = New DataService(_customDataDirectory)
        Dim loadResult As DataLoadResult = _dataService.InitializeStorage()

        Select Case loadResult.Status
            Case DataLoadStatus.LoadedExisting, DataLoadStatus.SeededNew
                ' Storage ready.
            Case DataLoadStatus.Corrupted
                If loadResult.CanRestoreBackup Then
                    Dim choice As DialogResult = MessageBox.Show(
                        Me,
                        loadResult.Message & Environment.NewLine & Environment.NewLine &
                        "Corrupted file: " & loadResult.CorruptedFilePath & Environment.NewLine &
                        "Valid backup found: " & loadResult.BackupFilePath & Environment.NewLine & Environment.NewLine &
                        "Restore from the last valid backup? Choosing No closes the app without modifying the file.",
                        "Data File Recovery",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning)

                    If choice = DialogResult.Yes Then
                        Try
                            _dataService.RestoreFromBackup()
                        Catch ex As Exception
                            MessageBox.Show(Me, "Backup restoration failed: " & ex.Message, "Recovery Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return False
                        End Try
                    Else
                        Return False
                    End If
                Else
                    MessageBox.Show(
                        Me,
                        loadResult.Message & Environment.NewLine & Environment.NewLine &
                        "The file was preserved untouched at:" & Environment.NewLine & loadResult.CorruptedFilePath,
                        "Corrupted Data File",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                    Return False
                End If

            Case Else
                MessageBox.Show(
                    Me,
                    loadResult.Message,
                    "Storage Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
                Return False
        End Select

        _productService = New ProductService(_dataService)
        _transactionService = New TransactionService(_dataService, _productService)
        _receiptService = New ReceiptService()
        Return True
    End Function

    Private Sub InitializeViews()
        _posView = New POSView() With {.Dock = DockStyle.Fill, .Visible = False}
        _productsView = New ProductsView() With {.Dock = DockStyle.Fill, .Visible = False}
        _transactionsView = New TransactionsView() With {.Dock = DockStyle.Fill, .Visible = False}
        _dashboardView = New DashboardView() With {.Dock = DockStyle.Fill, .Visible = False}

        _posView.Initialize(_productService, _transactionService, _receiptService, _sharedCart)
        _productsView.Initialize(_productService)
        _transactionsView.Initialize(_transactionService, _receiptService)
        _dashboardView.Initialize(_transactionService, _receiptService)

        AddHandler _posView.TransactionCompleted, AddressOf OnTransactionCompleted
        AddHandler _productsView.CatalogChanged, AddressOf OnCatalogChanged

        pnlContent.Controls.Add(_posView)
        pnlContent.Controls.Add(_productsView)
        pnlContent.Controls.Add(_transactionsView)
        pnlContent.Controls.Add(_dashboardView)
    End Sub

    Public Sub NavigateTo(section As AppSection)
        _activeSection = section
        Me.ActiveControl = Nothing

        If _posView IsNot Nothing Then _posView.Visible = (section = AppSection.PointOfSale)
        If _productsView IsNot Nothing Then _productsView.Visible = (section = AppSection.Products)
        If _transactionsView IsNot Nothing Then _transactionsView.Visible = (section = AppSection.Transactions)
        If _dashboardView IsNot Nothing Then _dashboardView.Visible = (section = AppSection.Dashboard)

        Select Case section
            Case AppSection.PointOfSale
                If _posView IsNot Nothing Then
                    _posView.BringToFront()
                    _posView.RefreshCatalog()
                    _posView.RefreshCartDisplay()
                End If
                UpdateNavigationStyles(btnNavPOS)

            Case AppSection.Products
                If _productsView IsNot Nothing Then
                    _productsView.BringToFront()
                    _productsView.RefreshProductsGrid()
                End If
                UpdateNavigationStyles(btnNavProducts)

            Case AppSection.Transactions
                If _transactionsView IsNot Nothing Then
                    _transactionsView.BringToFront()
                    _transactionsView.RefreshTransactions()
                End If
                UpdateNavigationStyles(btnNavTransactions)

            Case AppSection.Dashboard
                If _dashboardView IsNot Nothing Then
                    _dashboardView.BringToFront()
                    _dashboardView.RefreshDashboard()
                End If
                UpdateNavigationStyles(btnNavDashboard)
        End Select
    End Sub

    Private Sub OnTransactionCompleted(sender As Object, completedTxn As Transaction)
        If _productsView IsNot Nothing Then _productsView.RefreshProductsGrid()
        If _transactionsView IsNot Nothing Then _transactionsView.RefreshTransactions()
        If _dashboardView IsNot Nothing Then _dashboardView.RefreshDashboard()
    End Sub

    Private Sub OnCatalogChanged(sender As Object, e As EventArgs)
        If _transactionService IsNot Nothing AndAlso _sharedCart.Count > 0 Then
            Dim reconciliation As CartReconciliationResult = _transactionService.ReconcileCart(_sharedCart)
            If reconciliation.HasChanges Then
                MessageBox.Show(
                    Me,
                    "The active POS order was updated to reflect your product changes:" & Environment.NewLine & Environment.NewLine &
                    String.Join(Environment.NewLine, reconciliation.Notices),
                    "Active Order Reconciled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            End If
        End If

        If _posView IsNot Nothing Then
            _posView.RefreshCatalog()
            _posView.RefreshCartDisplay()
        End If
        If _dashboardView IsNot Nothing Then
            _dashboardView.RefreshDashboard()
        End If
    End Sub

    Private Sub ApplyTheme()
        Me.BackColor = ThemeHelper.White
        pnlNavBar.BackColor = ThemeHelper.White
        pnlContent.BackColor = ThemeHelper.White
        pnlActiveUnderline.Visible = False
        ThemeHelper.EnableDoubleBuffering(pnlNavBar)

        lblBrandName.Font = ThemeHelper.CreateWeightFont(12.25F, EditorialFontWeight.SemiBold)
        lblBrandName.ForeColor = ThemeHelper.PrimaryBlack
        ' Playfair Display Italic is reserved exclusively for the official cafe tagline
        lblBrandSub.Font = ThemeHelper.CreateTaglineFont(8.25F)
        lblBrandSub.ForeColor = ThemeHelper.SecondaryText

        Dim navButtons As Button() = {btnNavPOS, btnNavProducts, btnNavTransactions, btnNavDashboard}
        For Each btn As Button In navButtons
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = ThemeHelper.White
            btn.FlatAppearance.MouseDownBackColor = ThemeHelper.White
            btn.BackColor = ThemeHelper.White
            AddHandler btn.MouseEnter, AddressOf OnNavButtonMouseEnter
            AddHandler btn.MouseLeave, AddressOf OnNavButtonMouseLeave
            AddHandler btn.Paint, AddressOf OnNavButtonPaint
        Next

        btnNavExit.FlatStyle = FlatStyle.Flat
        btnNavExit.FlatAppearance.BorderSize = 0
        btnNavExit.FlatAppearance.MouseOverBackColor = ThemeHelper.White
        btnNavExit.FlatAppearance.MouseDownBackColor = ThemeHelper.White
        btnNavExit.BackColor = ThemeHelper.White
        btnNavExit.ForeColor = ThemeHelper.SecondaryText
        btnNavExit.Font = ThemeHelper.CreateWeightFont(9.25F, EditorialFontWeight.Regular)
        AddHandler btnNavExit.Paint, AddressOf OnExitButtonPaint

        toolTipNav.SetToolTip(btnNavPOS, "Point of Sale (F1)")
        toolTipNav.SetToolTip(btnNavProducts, "Product Management (F2)")
        toolTipNav.SetToolTip(btnNavTransactions, "Transaction History (F3)")
        toolTipNav.SetToolTip(btnNavDashboard, "Sales Dashboard (F4)")
        toolTipNav.SetToolTip(btnNavExit, "Exit Heaven's Brew POS")
    End Sub

    Private Sub UpdateNavigationStyles(activeButton As Button)
        _activeNavButton = activeButton
        Dim navButtons As Button() = {btnNavPOS, btnNavProducts, btnNavTransactions, btnNavDashboard}
        For Each btn As Button In navButtons
            Dim isActive As Boolean = (btn Is activeButton)
            btn.ForeColor = If(isActive, ThemeHelper.PrimaryBlack, ThemeHelper.SecondaryText)
            btn.Font = ThemeHelper.CreateWeightFont(9.25F, If(isActive, EditorialFontWeight.SemiBold, EditorialFontWeight.Regular))
            btn.Invalidate()
        Next
    End Sub

    Private Sub OnNavButtonMouseEnter(sender As Object, e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then
            Return
        End If
        _hoveredNavButton = btn
        btn.Invalidate()
    End Sub

    Private Sub OnNavButtonMouseLeave(sender As Object, e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then
            Return
        End If
        If _hoveredNavButton Is btn Then
            _hoveredNavButton = Nothing
        End If
        btn.Invalidate()
    End Sub

    ''' <summary>
    ''' Paints modern understated sidebar navigation items:
    ''' #F0F0F0 rounded 4px surface for selected/hover, #0F0E0E active/hover text and icon,
    ''' #4B4A4B default text and icon, and thin 3px #FE2E4B left accent on the active item.
    ''' </summary>
    Private Sub OnNavButtonPaint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then
            Return
        End If

        Dim isActive As Boolean = (btn Is _activeNavButton)
        Dim isHovered As Boolean = (btn Is _hoveredNavButton)
        Dim g As Graphics = e.Graphics
        g.Clear(ThemeHelper.White)

        If isActive OrElse isHovered Then
            ThemeHelper.DrawRoundedSurface(g, btn.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=ThemeHelper.InteractionGray)
        End If

        If isActive Then
            Dim indicatorRect As New Rectangle(1, 8, 3, btn.Height - 16)
            Using accentBrush As New SolidBrush(ThemeHelper.AccentRed)
                g.FillRectangle(accentBrush, indicatorRect)
            End Using
        End If

        Dim icon As Bitmap = Nothing
        If isActive OrElse isHovered Then
            _navIconsActive.TryGetValue(btn, icon)
        Else
            _navIconsInactive.TryGetValue(btn, icon)
        End If

        If icon IsNot Nothing Then
            Dim iconY As Integer = (btn.Height - icon.Height) \ 2
            g.DrawImage(icon, 16, iconY, icon.Width, icon.Height)
        End If

        Dim textColor As Color = If(isActive OrElse isHovered, ThemeHelper.PrimaryBlack, ThemeHelper.SecondaryText)
        Dim textRect As New Rectangle(42, 0, btn.Width - 48, btn.Height)
        TextRenderer.DrawText(
            g,
            btn.Text,
            btn.Font,
            textRect,
            textColor,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
    End Sub

    Private Sub OnExitButtonPaint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(ThemeHelper.White)

        If _isExitHovered Then
            ThemeHelper.DrawRoundedSurface(g, btnNavExit.ClientRectangle, radius:=ThemeHelper.ButtonCornerRadius, fillColor:=ThemeHelper.AccentRedSoft)
        End If

        Dim icon As Bitmap = If(_isExitHovered, _exitIconHover, _exitIconDefault)
        If icon IsNot Nothing Then
            Dim iconY As Integer = (btnNavExit.Height - icon.Height) \ 2
            g.DrawImage(icon, 16, iconY, icon.Width, icon.Height)
        End If

        Dim textColor As Color = If(_isExitHovered, ThemeHelper.AccentRed, ThemeHelper.SecondaryText)
        Dim textRect As New Rectangle(42, 0, btnNavExit.Width - 48, btnNavExit.Height)
        TextRenderer.DrawText(
            g,
            btnNavExit.Text,
            btnNavExit.Font,
            textRect,
            textColor,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Sub LoadBrandAndNavIcons()
        DisposeBrandAssets()

        Dim loaded As Bitmap = ThemeHelper.LoadImageUnlocked("Resources\Branding\heavens_brew_mark.png", String.Empty)
        If loaded IsNot Nothing Then
            picLogo.Image = loaded
        End If

        Try
            Dim iconPath As String = ThemeHelper.ResolveAssetPath("Resources\Branding\heavens_brew.ico", String.Empty)
            If Not String.IsNullOrEmpty(iconPath) Then
                Using icoStream As New System.IO.MemoryStream(System.IO.File.ReadAllBytes(iconPath))
                    Me.Icon = New Icon(icoStream)
                End Using
            End If
        Catch
            ' Keep default window icon if custom icon is unavailable.
        End Try

        Dim iconMap As New Dictionary(Of Button, String) From {
            {btnNavPOS, "Resources\Icons\pos.png"},
            {btnNavProducts, "Resources\Icons\products.png"},
            {btnNavTransactions, "Resources\Icons\transactions.png"},
            {btnNavDashboard, "Resources\Icons\dashboard.png"}
        }

        For Each pair As KeyValuePair(Of Button, String) In iconMap
            Dim activeBmp As Bitmap = ThemeHelper.LoadTintedIcon(pair.Value, 16, ThemeHelper.PrimaryBlack)
            Dim inactiveBmp As Bitmap = ThemeHelper.LoadTintedIcon(pair.Value, 16, ThemeHelper.SecondaryText)
            If activeBmp IsNot Nothing Then _navIconsActive(pair.Key) = activeBmp
            If inactiveBmp IsNot Nothing Then _navIconsInactive(pair.Key) = inactiveBmp
        Next

        _exitIconDefault = ThemeHelper.LoadTintedIcon("Resources\Icons\exit.png", 16, ThemeHelper.SecondaryText)
        _exitIconHover = ThemeHelper.LoadTintedIcon("Resources\Icons\exit.png", 16, ThemeHelper.AccentRed)
        btnNavExit.Invalidate()
    End Sub

    Private Sub DisposeBrandAssets()
        If picLogo IsNot Nothing AndAlso picLogo.Image IsNot Nothing Then
            Dim oldImg As Image = picLogo.Image
            picLogo.Image = Nothing
            oldImg.Dispose()
        End If

        For Each bmp As Bitmap In _navIconsActive.Values
            bmp.Dispose()
        Next
        _navIconsActive.Clear()

        For Each bmp As Bitmap In _navIconsInactive.Values
            bmp.Dispose()
        Next
        _navIconsInactive.Clear()

        If _exitIconDefault IsNot Nothing Then
            _exitIconDefault.Dispose()
            _exitIconDefault = Nothing
        End If
        If _exitIconHover IsNot Nothing Then
            _exitIconHover.Dispose()
            _exitIconHover = Nothing
        End If
    End Sub

    Private Sub btnNavExit_MouseEnter(sender As Object, e As EventArgs) Handles btnNavExit.MouseEnter
        _isExitHovered = True
        btnNavExit.Invalidate()
    End Sub

    Private Sub btnNavExit_MouseLeave(sender As Object, e As EventArgs) Handles btnNavExit.MouseLeave
        _isExitHovered = False
        btnNavExit.Invalidate()
    End Sub

    Private Sub MainForm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                NavigateTo(AppSection.PointOfSale)
                e.Handled = True
            Case Keys.F2
                NavigateTo(AppSection.Products)
                e.Handled = True
            Case Keys.F3
                NavigateTo(AppSection.Transactions)
                e.Handled = True
            Case Keys.F4
                NavigateTo(AppSection.Dashboard)
                e.Handled = True
        End Select
    End Sub

    Private Sub btnNavPOS_Click(sender As Object, e As EventArgs) Handles btnNavPOS.Click
        NavigateTo(AppSection.PointOfSale)
    End Sub

    Private Sub btnNavProducts_Click(sender As Object, e As EventArgs) Handles btnNavProducts.Click
        NavigateTo(AppSection.Products)
    End Sub

    Private Sub btnNavTransactions_Click(sender As Object, e As EventArgs) Handles btnNavTransactions.Click
        NavigateTo(AppSection.Transactions)
    End Sub

    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        NavigateTo(AppSection.Dashboard)
    End Sub

    Private Sub btnNavExit_Click(sender As Object, e As EventArgs) Handles btnNavExit.Click
        RequestExit()
    End Sub

    Private Sub RequestExit()
        Dim prompt As String = If(
            _sharedCart.Count > 0,
            "You have an unfinished order in the cart. Exit Heaven's Brew POS?",
            "Exit Heaven's Brew POS?")

        Dim confirm As DialogResult = MessageBox.Show(
            Me,
            prompt,
            "Exit Application",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)

        If confirm = DialogResult.Yes Then
            _isExitConfirmed = True
            Me.Close()
        End If
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If _isExitConfirmed OrElse e.CloseReason <> CloseReason.UserClosing Then
            Return
        End If

        If _sharedCart.Count > 0 Then
            Dim confirm As DialogResult = MessageBox.Show(
                Me,
                "You have an unfinished order in the cart. Exit Heaven's Brew POS?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)

            If confirm <> DialogResult.Yes Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub pnlNavBar_Paint(sender As Object, e As PaintEventArgs) Handles pnlNavBar.Paint
        ' Subtle 1px right border separating the expanded sidebar from the content workspace
        Using borderPen As New Pen(ThemeHelper.BorderGray, 1.0F)
            e.Graphics.DrawLine(borderPen, pnlNavBar.Width - 1, 0, pnlNavBar.Width - 1, pnlNavBar.Height)
        End Using

        ' Quiet horizontal hairlines framing the compact two-column brand lockup and bottom Exit footer
        Using rulePen As New Pen(ThemeHelper.RowRuleGray, 1.0F)
            e.Graphics.DrawLine(rulePen, 16, 88, pnlNavBar.Width - 16, 88)
            Dim footerRuleY As Integer = pnlNavBar.Height - 68
            If footerRuleY > 300 Then
                e.Graphics.DrawLine(rulePen, 16, footerRuleY, pnlNavBar.Width - 16, footerRuleY)
            End If
        End Using
    End Sub

    Private Sub pnlNavBar_SizeChanged(sender As Object, e As EventArgs) Handles pnlNavBar.SizeChanged
        pnlNavBar.Invalidate()
    End Sub
End Class
