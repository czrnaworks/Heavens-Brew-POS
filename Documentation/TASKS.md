# Heaven's Brew POS development tasks and QA checklist

## Phase 1: Project scaffold and visual assets

- [x] Create `HeavenBrewPOS.sln` and `HeavenBrewPOS/HeavenBrewPOS.vbproj` targeting `.NET Framework 4.8` with `Option Strict On` and `Option Explicit On`.
- [x] Create `My Project` metadata files (`AssemblyInfo.vb`, `Application.myapp`, `Application.Designer.vb`, `Resources.resx`, `Resources.Designer.vb`, `Settings.settings`, `Settings.Designer.vb`), `App.config`, and DPI-aware `app.manifest`.
- [x] Create `Data/SeedData.xml` containing the exact 16 initial café products with zero sales transactions.
- [x] Create consistent local branding mark (`Resources/Branding/`), lightweight monochromatic icons (`Resources/Icons/`), and 16 consistent neutral-background product images (`Resources/Products/`).
- [x] Verify the scaffold compiles cleanly with `MSBuild.exe` (0 errors, 0 warnings).

---

## Phase 2: Models, helpers, and core services

- [x] Implement `Models/Product.vb`, `Models/CartItem.vb`, and `Models/Transaction.vb` (`OrderType`, `AppSection`, `Transaction`, `TransactionItem`, `BestSellerSummary`, `DashboardMetrics`).
- [x] Implement `Helpers/ThemeHelper.vb` (exact color palette, Helvetica/Segoe UI/Arial font fallback, spacing constants, button/grid styling helpers, non-locking image loader, category placeholder renderer).
- [x] Implement `Helpers/CurrencyHelper.vb` (`Decimal` PHP formatting `₱#,##0.00` and parsing helpers).
- [x] Implement `Helpers/ValidationHelper.vb` (product fields, duplicate name check, numeric price <= 2 decimal places, nonnegative integer stock, cash input validation).
- [x] Implement `Services/DataService.vb` (typed `DataSet` schema with `Products`, `Transactions`, `TransactionItems` and relations, first-launch seeding from `SeedData.xml`, `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml` storage, atomic `.tmp` + `.bak` save strategy, corruption preservation and recovery).
- [x] Implement `Services/ProductService.vb` (get active/all, search by ID/name + category, add with auto `PRD-xxxx` ID, edit, physical delete for unused products, soft deactivate for previously sold products, low-stock count).
- [x] Implement `Services/TransactionService.vb` (cart reconciliation, atomic checkout on cloned `DataSet`, `TXN-YYYYMMDD-xxxx` ID generation, stock deduction only on successful persistence, transaction search/date filter, today's dashboard metrics and top sellers).
- [x] Implement `Services/ReceiptService.vb` (plain-text receipt formatting with mock-up academic notice, `.txt` export, native `PrintDocument` rendering).
- [x] Run automated logic verification against an isolated temporary directory covering all CRUD, validation, cart, payment, rollback, persistence, and dashboard math rules (51/51 passed).

---

## Phase 3: Main shell, custom controls, and POS view

- [x] Build `Forms/MainForm.vb` (+ `.Designer.vb`, `.resx`) with persistent horizontal navigation bar (logo, wordmark, `Point of Sale`, `Products`, `Transactions`, `Dashboard`, `Exit`), active `#FE2E4B` underline, shared cart preservation across view switches, and exit confirmation when cart is non-empty.
- [x] Build `Controls/ProductCard.vb` (+ `.Designer.vb`, `.resx`) matching the square-card reference layout (category/stock status, product name, PHP price, black `+` button on left; neutral-framed image on right).
- [x] Build `Controls/CartItemControl.vb` (+ `.Designer.vb`, `.resx`) with thumbnail, product name, unit price, `- qty +` buttons, remove button, and right-aligned line total.
- [x] Build `Controls/SummaryCard.vb` (+ `.Designer.vb`, `.resx`) for dashboard KPI tiles.
- [x] Build `Views/POSView.vb` (+ `.Designer.vb`, `.resx`) with 65/35 split, live search, category filter buttons with live counts (`All`, `Coffee`, `Non-coffee`, `Pastries`, `Food`), responsive scrollable `ProductCard` grid, `Dine-in`/`Takeout` toggle, `Clear Order` with confirmation, live totals, and `Continue to Payment` CTA.
- [x] Build and verify `MainForm` and `POSView` launch cleanly at `1440 x 900`, `1366 x 768`, and `1100 x 700`.

---

## Phase 4: Modals and remaining application views

- [x] Build `Forms/PaymentForm.vb` (+ `.Designer.vb`, `.resx`) with Total Due, Cash Received input, Quick Cash buttons (`Exact`, `₱100`, `₱200`, `₱500`, `₱1,000`), live Change computation, validation messages, duplicate-submit guard, `Complete Payment`, and `Cancel`.
- [x] Build `Forms/ReceiptForm.vb` (+ `.Designer.vb`, `.resx`) with monospace preview, academic mock-up disclaimer, `Print Receipt` (`PrintDocument` + `PrintDialog`), `Save as Text`, and `Close`.
- [x] Build `Views/ProductsView.vb` (+ `.Designer.vb`, `.resx`) with native `DataGridView`, search/category filters, product details editor (read-only `ProductID`, Name, Category, Price, Stock, Image browse/preview, Active checkbox), explicitly labeled `Add`, `Edit`, `Delete`, `Search`, and `Clear` buttons, deactivation notice for sold items, and live cart reconciliation.
- [x] Build `Views/TransactionsView.vb` (+ `.Designer.vb`, `.resx`) with read-only `DataGridView` (8 required columns), Transaction ID search, date filter, `Clear Filters`, `View Receipt`, and `Save Receipt`.
- [x] Build `Views/DashboardView.vb` (+ `.Designer.vb`, `.resx`) with 4 `SummaryCard` KPIs, lightweight custom-drawn horizontal bar chart for Today's Best-Selling Products, Recent Transactions `DataGridView`, division-by-zero protection, and empty-state labels.
- [x] Build cleanly with zero errors and zero warnings.

---

## Phase 5: Mandatory quality assurance and screenshots

- [x] Product management automated & live UI checks (Add, Edit, Delete unused, Deactivate sold, Search, Clear, all validation rejections, restart persistence).
- [x] POS functionality checks (search, category filters, cart add/increment/decrement/remove/clear, stock caps, empty-cart guard, unfinished-order preservation across navigation).
- [x] Payment & receipt checks (exact cash, cash with change, insufficient/invalid rejection, cancel safety, stock deduction after payment, duplicate-submit guard, locked-file rollback, `.txt` receipt export).
- [x] Dashboard & interface checks (empty zero-division guard, live post-sale KPIs, `1440 x 900`, `1366 x 768`, `1100 x 700`, Designer parameterless constructors across all 10 UI classes).
- [x] Capture all 9 live screenshots in `Screenshots/` (`01_pos_main.png` through `09_input_validation.png`).

---

## Phase 6: Documentation and submission packaging

- [x] Write `README.md`.
- [x] Write `Documentation/USER_MANUAL.md`.
- [x] Write `Documentation/CODE_EXPLANATION.md`.
- [x] Write `Documentation/TEST_REPORT.md` with executed test evidence and requirement traceability checklist.
- [x] Clean build caches (`bin/`, `obj/`, `.vs/`) from the packaged copy and create `LASTNAME_FIRSTNAME_FINALPROJECT.zip`.
- [x] Extract `LASTNAME_FIRSTNAME_FINALPROJECT.zip` into a clean temporary directory and verify it builds with `MSBuild.exe` with 0 errors and 0 warnings.
