# Heaven's Brew POS — Code Explanation

This document explains how Heaven's Brew POS works under the hood in clear, beginner-friendly language so you can walk through the source code during your project demonstration.

---

## 1. How the application starts

1. In Visual Basic .NET Windows Forms, `My Project\Application.myapp` sets **MainForm** as the startup form (`Application.Designer.vb` calls `Me.MainForm = Global.HeavenBrewPOS.MainForm`).
2. When `MainForm` opens, its `MainForm_Load` event runs three steps:
   - `LoadBrandLogo()` loads `Resources\Branding\heavens_brew_mark.png` into the navigation bar logo.
   - `InitializeServicesAndStorage()` creates `DataService`, calls `InitializeStorage()` to load (or seed on first run) the XML data store, and constructs `ProductService`, `TransactionService`, and `ReceiptService`.
   - `InitializeViews()` creates one instance of each UserControl (`POSView`, `ProductsView`, `TransactionsView`, `DashboardView`), passes them the shared services and `_sharedCart`, adds them to `pnlContent`, and navigates directly to `AppSection.PointOfSale`.

Every Form and UserControl keeps its parameterless `Public Sub New()` constructor minimal (calling only `InitializeComponent()` and theme setup when not in `DesignMode`) so Visual Studio Windows Forms Designer can open every screen cleanly without accessing disk files.

---

## 2. How navigation works

Instead of opening a new window for every page, `MainForm` uses a single persistent window with:

- `pnlNavBar` docked to the top (brand mark, 4 section buttons, red `pnlActiveUnderline` indicator, and `Exit` button).
- `pnlContent` docked to fill the rest of the window.

When you click **Point of Sale**, **Products**, **Transactions**, or **Dashboard**, `MainForm.NavigateTo(section)` toggles `.Visible` on the four UserControls, calls `.BringToFront()` and `.Refresh...()` on the selected view, and moves the red underline `pnlActiveUnderline` directly under the active button. Because `MainForm` owns `_sharedCart As List(Of CartItem)` and keeps `POSView` alive in memory, unfinished orders are never lost while navigating.

---

## 3. How Add, Edit, Delete, Search, and Clear work

All five required CRUD functions live in `Views\ProductsView.vb` and delegate business logic to `Services\ProductService.vb`:

- **Add (`btnAddProduct_Click` -> `ProductService.AddProduct`):** Validates all editor fields via `ValidationHelper.ValidateProductInput`. If valid, clones the active `DataSet`, generates the next unique `PRD-xxxx` ID, inserts a new `DataRow` into the `Products` table, and commits atomically to XML.
- **Edit (`btnEditProduct_Click` -> `ProductService.UpdateProduct`):** Ensures a valid product row is selected (`_selectedProductId`), validates the updated fields (allowing the product to keep its own name while still blocking duplicates with other products in the same category), updates the cloned `DataRow`, and saves to XML.
- **Delete (`btnDeleteProduct_Click` -> `ProductService.DeleteOrDeactivateProduct`):** Confirms the action with the user, then calls `HasCompletedTransactions(productId)`. If no transaction references that product, it permanently deletes the row. If past transactions reference it, it sets `IsActive = False` instead so historical sales and receipts stay intact, and informs the user.
- **Search (`txtSearch_TextChanged` / `btnSearch_Click` -> `ProductService.SearchProducts`):** Filters products case-insensitively where `ProductName`, `ProductDescription`, or `ProductID` contains the search text and matches the selected category filter.
- **Clear (`btnClearForm_Click` / `btnClearFilters_Click` -> `ClearAllInputsAndFilters`):** Resets every textbox, combobox, image preview, grid selection, status banner, and search filter without modifying or deleting any saved records.

After every Add, Edit, or Delete, `ProductsView` raises `CatalogChanged`, which tells `MainForm` to reconcile any active POS cart items and refresh `POSView` and `DashboardView`.

---

## 4. How DataGridView is populated

`ProductsView`, `TransactionsView`, and `DashboardView` all use native Windows Forms `DataGridView` controls with `AutoGenerateColumns = False`:

1. `ConfigureGridColumns()` defines explicit `DataGridViewTextBoxColumn` entries (`ProductID`, `ProductName`, `Category`, `PriceFormatted`, `StockQuantity`, `AvailabilityText`, etc.) with clean widths and alignments.
2. Each `Refresh...()` method fetches typed model objects from a service, builds a lightweight `DataTable`, fills each row (formatting prices with `CurrencyHelper.FormatPeso`), and binds `dgv.DataSource = dt`.
3. In `ProductsView`, `dgvProducts_CellFormatting` colors `"Active"` green, `"Inactive"` red, and low-stock quantities (`<= 5`) red. `dgvProducts_SelectionChanged` reads the selected row's `ProductID` and loads that product into the right-hand editor panel.

---

## 5. How the XML data store works

`Services\DataService.vb` manages one strongly typed `DataSet` named `HeavenBrewData` with three related `DataTable`s:

1. **Products** (`ProductID` PK, `ProductName`, `ProductDescription`, `Category`, `Price` as `Decimal`, `StockQuantity` as `Integer`, `ImagePath`, `IsActive` as `Boolean`)
2. **Transactions** (`TransactionID` PK, `TransactionDate` as `DateTime`, `OrderType`, `TotalAmount`, `CashReceived`, `ChangeAmount`, `PaymentMethod`)
3. **TransactionItems** (`ItemID` PK, `TransactionID` FK, `ProductID` FK, `ProductName`, `UnitPrice`, `Quantity`, `LineTotal`)

Key reliability mechanisms inside `DataService`:

- **Explicit typed schema:** `CreateEmptySchema()` builds the exact column data types (`Decimal`, `Integer`, `Boolean`, `DateTime`) and `DataRelation`s in code using `CultureInfo.InvariantCulture` before calling `ReadXml`. This prevents financial amounts from losing precision across different regional Windows settings.
- **First-run seeding:** Runtime data lives at `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml`. Only when that file does not exist does `DataService` load `Data\SeedData.xml` (16 café products, 0 sales). Subsequent restarts load the existing file directly.
- **Atomic writes and backup:** `CommitCandidate(candidate)` writes to `HeavenBrewData.xml.tmp`, flushes to disk, reads `.tmp` back into a fresh `DataSet` to verify integrity, and uses `File.Replace` to swap it into `HeavenBrewData.xml` while rotating the prior good version to `HeavenBrewData.xml.bak`.
- **Corruption protection:** If an existing `HeavenBrewData.xml` is corrupted, `InitializeStorage()` returns `DataLoadStatus.Corrupted` without overwriting it. `MainForm` informs the user and offers to restore from `.bak` (while preserving a timestamped copy of the corrupted file).

---

## 6. How the cart calculates totals

- Every monetary value uses VB.NET's `Decimal` data type instead of `Double` to avoid binary floating-point rounding errors (such as `0.1 + 0.2 = 0.30000000000000004`).
- In `Models\CartItem.vb`, `LineTotal` computes `Decimal.Round(UnitPrice * CDec(Quantity), 2, MidpointRounding.AwayFromZero)`.
- In `Services\TransactionService.vb`, `CalculateCartTotal(cart)` sums each item's `LineTotal` and rounds to 2 decimal places, while `CalculateCartItemCount(cart)` sums `Quantity`.
- `Helpers\CurrencyHelper.FormatPeso(amount)` formats every displayed currency amount with the Philippine Peso symbol and two decimal places (`₱#,##0.00`).

---

## 7. How payment validation works

1. Clicking **Continue to Payment** in `POSView` first rejects an empty cart and runs `TransactionService.ReconcileCart(_cart)` so any catalog edits made since adding items are reflected before checkout.
2. In `Forms\PaymentForm.vb`, as the cashier types cash received (or clicks Quick Cash buttons), `ValidationHelper.ValidateCashPayment` checks:
   - The total is greater than zero.
   - The entered cash parses cleanly via `Decimal.TryParse` with at most two decimal places and is nonnegative.
   - Cash received is greater than or equal to the total due.
   - Change equals `Cash Received - Total Amount`.
3. Clicking **Complete Payment** sets a boolean lock `_isSubmitting = True` and disables the buttons until checkout finishes, preventing accidental double clicks from creating duplicate transactions.

---

## 8. How inventory quantities are deducted

Inventory is **never deducted** when adding items to the cart or while the payment modal is open. Deduction happens strictly inside `TransactionService.CompleteTransaction`:

1. The service calls `_dataService.CloneCurrentDataSet()` to create an isolated in-memory copy of the entire `DataSet`.
2. It verifies every cart item still exists, is active, matches the current catalog price, and has enough `StockQuantity`.
3. On the **cloned** `DataSet`, it adds the `Transactions` row, adds all `TransactionItems` rows (storing `ProductName` and `UnitPrice` snapshots so future product edits never alter historical receipts), and subtracts each purchased quantity from `Products.StockQuantity`.
4. It calls `_dataService.CommitCandidate(candidate)` to persist the entire clone atomically to XML.
5. Only if disk saving succeeds does `DataService` replace its live `_dataSet` with the saved clone. If disk persistence throws an error, the clone is discarded, live stock stays untouched, and the cashier's cart remains intact to retry.

---

## 9. How receipts are generated

`Services\ReceiptService.vb` handles all receipt operations:

- `FormatReceiptText(txn)` builds a fixed-width (`42`-character) monospaced café slip with centered Heaven's Brew branding, the academic mock-up notice, Transaction ID, formatted Date & Time, Order Type, itemized quantities/prices/totals, Total Amount, Cash Received, Change, Payment Method, and a thank-you footer.
- `SaveReceiptToFile(txn, filePath)` writes that exact text to a UTF-8 `.txt` file.
- `CreatePrintDocument(txn)` creates a native `System.Drawing.Printing.PrintDocument` whose `PrintPage` handler draws the receipt text using `Consolas`. `ReceiptForm` passes it to Windows' native `PrintDialog` inside a `Try...Catch` block so systems without a physical printer remain fully usable.

---

## 10. How sales dashboard values are calculated

`TransactionService.GetDashboardMetrics(DateTime.Today)` reads real persisted records from `Transactions`, `TransactionItems`, and `Products`:

- **Total Sales:** Sum of `TotalAmount` for transactions whose `TransactionDate.Date = DateTime.Today`.
- **Completed Orders:** Count of today's transactions.
- **Average Order Value:** If `CompletedOrders > 0`, `Decimal.Round(TotalSales / CDec(CompletedOrders), 2)`; otherwise `0D` (preventing division by zero).
- **Low-Stock Count:** Count of active products with `StockQuantity <= 5`.
- **Best Sellers:** Groups today's `TransactionItems` by product, sums `Quantity` and `LineTotal`, sorts descending by `QuantitySold`, and takes the top 6.
- `DashboardView` draws lightweight horizontal bars inside `pnlBestSellerChart_Paint` using `System.Drawing.Graphics` (no heavy charting library required), coloring the #1 seller in Accent Red (`#FE2E4B`) and remaining ranks in Primary Black (`#0F0E0E`).

---

## 11. How input validation and error handling work

- **Strict compilation:** Both `Option Strict On` and `Option Explicit On` are enabled project-wide so implicit type conversions and undeclared variables are caught at compile time.
- **Safe numeric parsing:** `ValidationHelper` and `CurrencyHelper` use `Decimal.TryParse` and `Integer.TryParse` everywhere instead of throwing conversion exceptions on invalid user input.
- **Targeted `Try...Catch`:** File I/O (`DataService`), image loading/import (`ThemeHelper`, `ProductsView`), receipt saving, and printing (`ReceiptForm`) all wrap external OS operations in `Try...Catch` blocks that display clear, actionable messages without empty catch blocks hiding failures.
- **Resource disposal:** Every custom control and view disposes old `Bitmap` images before assigning new ones and on control disposal, and `ThemeHelper.LoadImageUnlocked` reads images through a `MemoryStream` so Windows never locks image files on disk.
