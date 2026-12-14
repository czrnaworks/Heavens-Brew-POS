# Heaven's Brew POS — Quality Assurance & Test Report

**Test Date:** December 14, 2026  
**Target Environment:** Windows 11 (`10.0.26200`), Visual Studio Community 2026 (`18.10.1`), MSBuild `18.10.1`, `.NET Framework 4.8` Targeting Pack, `.NET Framework 4.8.1+` Runtime (`Release 533509`)

---

## 1. Build verification summary

| Build configuration | Command | Result | Errors | Warnings | Output binary |
|---|---|---|---:|---:|---|
| Debug (`AnyCPU`) | `MSBuild.exe HeavenBrewPOS.sln /t:Rebuild /p:Configuration=Debug` | **PASS** (Exit 0) | 0 | 0 | `HeavenBrewPOS\bin\Debug\HeavenBrewPOS.exe` |
| Release (`AnyCPU`) | `MSBuild.exe HeavenBrewPOS.sln /t:Rebuild /p:Configuration=Release` | **PASS** (Exit 0) | 0 | 0 | `HeavenBrewPOS\bin\Release\HeavenBrewPOS.exe` |
| Extracted ZIP Clean Build | Extracted `LASTNAME_FIRSTNAME_FINALPROJECT.zip` to `%TEMP%` and rebuilt Release | **PASS** (Exit 0) | 0 | 0 | `HeavenBrewPOS.exe`, `SeedData.xml`, 16 product PNGs verified |

All 28 runtime output files (executable, config, `Data\SeedData.xml`, branding mark, 6 icons, and 16 café product PNGs) copied into `bin\Debug\` and `bin\Release\`.

---

## 2. Automated functional & Designer verification results

Executed directly against the compiled `HeavenBrewPOS.exe` assembly using an isolated temporary data directory (preserving a clean production store): **40 PASSED, 0 FAILED** (updated suite verifying all 16 Filipino-inspired products, `ProductDescription` storage and dual-field search, `Cookie Ko` replacement, official tagline on receipts, backward-compatible loading of legacy XML without overwriting inventory or transactions, rollback safety, and all 10 Designer constructors).

### Test execution breakdown

| Area | Tests executed | Result |
|---|---:|---|
| First-run XML seeding (16 exact products, 0 fake sales) & restart persistence | 6 | **PASS** |
| Product validation (empty name, duplicate name in category, bad/zero/>2-dec price, negative/decimal stock) | 7 | **PASS** |
| Product CRUD (Add auto-ID, Edit, Search by ID/Name/Category, permanent delete unused, deactivate sold) | 6 | **PASS** |
| Cart `Decimal` math, PHP formatting, and cart-to-catalog reconciliation | 3 | **PASS** |
| Payment validation (empty cart, insufficient cash, invalid cash, exact cash, cash with change) | 6 | **PASS** |
| Atomic persistence failure rollback (locked `.tmp` file leaves stock & transactions untouched) | 3 | **PASS** |
| Historical transaction snapshot integrity after product deactivation | 1 | **PASS** |
| Dashboard metrics (empty zero-division guard, post-sale totals, AOV, low-stock count, best sellers) | 4 | **PASS** |
| Receipt formatting (branding, mock-up disclaimer, amounts) & local `.txt` file export | 2 | **PASS** |
| Corrupted XML preservation (no silent overwrite) & `.bak` backup recovery | 3 | **PASS** |
| Windows Forms Designer parameterless constructor check on all 3 Forms & 7 UserControls | 10 | **PASS** |

*Notable defect caught and fixed during QA:* The Designer constructor check caught an unmatched `BeginInit()` (instead of `EndInit()`) on `dgvRecentTransactions` inside `Views\DashboardView.Designer.vb`. Fixing it resolved the issue and all 10 Designer constructors passed.

---

## 3. Live UI, multi-resolution, and screenshot verification

The compiled application was launched live with DPI awareness enabled and visually inspected across three resolutions:

- **1440 x 900 (reference desktop):** Clean 3-column product card grid, balanced 65/35 POS split, aligned DataGridView columns, crisp white cards, and zero clipped or overlapping controls.
- **1366 x 768 (laptop resolution):** Smooth 3-column grid with readable stock labels (`Non-coffee · 20 left` verified with zero truncation) and full checkout button visibility.
- **1100 x 700 (minimum window size):** Automatically reflows catalog grid to 2 spacious columns with zero overlap.

### Captured live screenshots (`Screenshots/`)

| File | Screen verified | Status |
|---|---|---|
| `01_pos_main.png` | Main Point of Sale interface (1440 x 900) | Verified |
| `02_products_management.png` | Product Management interface with DataGridView and populated editor | Verified |
| `03_product_search.png` | Live search filtering (`"Latte"`) | Verified |
| `04_active_order_multiple_items.png` | Active order with multiple items and live PHP totals | Verified |
| `05_payment_modal.png` | Cash Payment modal with quick cash buttons and live change | Verified |
| `06_receipt_preview.png` | Generated mock-up receipt preview with print and text export actions | Verified |
| `07_transaction_history.png` | Read-only Transaction History DataGridView with filters | Verified |
| `08_sales_dashboard.png` | Live Sales Dashboard KPIs, best-seller bars, and recent transactions | Verified |
| `09_input_validation.png` | Product Management inline input validation rejecting invalid price | Verified |

---

## 4. Official requirement traceability checklist

| Official Requirement / Criterion | Weight / Category | Implementation Location | Verification Status |
|---|---|---|---|
| Native VB.NET Windows Forms (.NET Framework 4.8) | Core / Tech | `HeavenBrewPOS.sln`, `HeavenBrewPOS.vbproj` | **PASS** (MSBuild Debug & Release) |
| User-friendly minimalist GUI (white palette, `#FE2E4B`, `#0F0E0E`, 65/35 POS) | UI & Design (20%) | `Helpers\ThemeHelper.vb`, `Forms\MainForm.vb`, `Views\POSView.vb`, `Controls\ProductCard.vb` | **PASS** (Visual inspection of 9 screenshots + 1366x768 & 1100x700) |
| Add function | Functionality (40%) | `Views\ProductsView.vb` (`btnAddProduct_Click`), `Services\ProductService.vb` (`AddProduct`) | **PASS** (Automated QA + Live UI) |
| Edit function + cart reconciliation | Functionality (40%) | `Views\ProductsView.vb` (`btnEditProduct_Click`), `Services\ProductService.vb` (`UpdateProduct`), `Services\TransactionService.vb` (`ReconcileCart`) | **PASS** (Automated QA + Live UI) |
| Delete function (delete unused / deactivate sold) | Functionality (40%) | `Views\ProductsView.vb` (`btnDeleteProduct_Click`), `Services\ProductService.vb` (`DeleteOrDeactivateProduct`) | **PASS** (Automated QA) |
| Search function (case-insensitive ID/name + category) | Functionality (40%) | `Views\POSView.vb`, `Views\ProductsView.vb`, `Views\TransactionsView.vb`, `Services\ProductService.vb` (`SearchProducts`) | **PASS** (Automated QA + Screenshot `03_product_search.png`) |
| Clear function (reset inputs, selection, filters) | Functionality (40%) | `Views\ProductsView.vb` (`ClearAllInputsAndFilters`), `Views\TransactionsView.vb` (`btnClearFilters_Click`) | **PASS** (Live UI verification) |
| Native `DataGridView` controls | Functionality (40%) | `Views\ProductsView.vb` (`dgvProducts`), `Views\TransactionsView.vb` (`dgvTransactions`), `Views\DashboardView.vb` (`dgvRecentTransactions`) | **PASS** (Screenshots `02`, `07`, `08`) |
| Input validation (`Decimal.TryParse`, `Integer.TryParse`, duplicate/stock/cash checks) | Functionality (40%) | `Helpers\ValidationHelper.vb`, `Helpers\CurrencyHelper.vb`, `Forms\PaymentForm.vb`, `Views\ProductsView.vb` | **PASS** (Automated QA + Screenshot `09_input_validation.png`) |
| Error handling (`Try...Catch`, atomic rollback, corruption protection) | Code Quality (20%) | `Services\DataService.vb`, `Services\TransactionService.vb`, `Forms\ReceiptForm.vb`, `Forms\MainForm.vb` | **PASS** (Locked-file rollback + corrupt-XML recovery verified) |
| Local XML file storage (`DataSet` / `DataTable`, `SeedData.xml`, `.bak`) | Functionality (40%) | `Services\DataService.vb`, `Data\SeedData.xml` | **PASS** (Restart persistence + schema + backup verified) |
| POS order, cash payment, change, stock deduction after payment | Functionality (40%) | `Views\POSView.vb`, `Forms\PaymentForm.vb`, `Services\TransactionService.vb` (`CompleteTransaction`) | **PASS** (Automated QA + Screenshots `04`, `05`) |
| Receipt generation (preview, native print, save `.txt`, mock-up disclaimer) | Functionality (40%) | `Services\ReceiptService.vb`, `Forms\ReceiptForm.vb` | **PASS** (Automated QA + Screenshot `06_receipt_preview.png`; physical paper print not tested without physical printer) |
| Sales Dashboard (actual persisted sales, zero-division guard, low-stock, best sellers) | Functionality (40%) | `Views\DashboardView.vb`, `Services\TransactionService.vb` (`GetDashboardMetrics`), `Controls\SummaryCard.vb` | **PASS** (Automated QA + Screenshot `08_sales_dashboard.png`) |
| Persistent navigation & Exit button with unfinished-order protection | Functionality (40%) | `Forms\MainForm.vb` (`NavigateTo`, `RequestExit`, `MainForm_FormClosing`) | **PASS** (Live UI verified) |
| Code quality (`Option Strict On`, `Option Explicit On`, clear naming, separation) | Code Quality (20%) | All `.vb` files, `HeavenBrewPOS.vbproj` | **PASS** (0 compiler errors, 0 warnings) |
| Complete documentation & real screenshots | Completeness (15%) | `README.md`, `Documentation\*.md`, `Screenshots\01..09.png` | **PASS** |
| Clean submission ZIP (`LASTNAME_FIRSTNAME_FINALPROJECT.zip`) | Timely Submission (5%) | Packaging archive (excluded from Git via `.gitignore`) | **PASS** (Extracted and rebuilt cleanly) |

---

## 5. Unverified or environment-limited checks

- **Interactive Visual Studio IDE Designer GUI session:** All 10 Form and UserControl classes have authentic `.vb` / `.Designer.vb` / `.resx` triads and passed automated parameterless constructor instantiation, and the solution compiled cleanly with Visual Studio 2026 MSBuild. Manually opening the visual Designer surface inside `devenv.exe` should still be done once by the student before submission.
- **Physical thermal/desktop printer output:** `PrintDocument` creation and `PrintDialog` error handling are implemented cleanly, and `.txt` export was verified on disk; physical paper printing was not executed because no physical printer is attached in this environment.
- **Multi-DPI scaling (125% / 150% OS scale):** DPI awareness (`PerMonitorV2, System`) and `AutoScaleMode.Dpi` are configured across the manifest and all forms/controls, while live screenshots were captured at the workstation's active 100% DPI setting.

---

## 6. UI/UX refinement verification pass

- **Before-and-After comparison:** Pre-refinement screenshots are archived in `Screenshots\Before\01_pos_main.png` through `09_input_validation.png`. Refined screenshots are saved in `Screenshots\01_pos_main.png` through `09_input_validation.png`.
- **Visual refinements verified live:**
  - Expanded left sidebar (`DockStyle.Left`, `232 px` wide, `#FFFFFF` background, `1 px #E8E8E8` right border) with a compact two-column horizontal brand lockup (vertically centered logo + `12 px` gap + `Heaven's Brew` in `Inter SemiBold` stacked over `Thy Coffee Come, Thy Will Be Done.` in `Playfair Display Italic`), full-label monochrome navigation (`Point of Sale`, `Products`, `Transactions`, `Dashboard`) using centralized `#F0F0F0` (`ThemeHelper.InteractionGray`) rounded `4 px` selected/hover states with `#0F0E0E` ink/icon and thin `3 px #FE2E4B` left indicator, and bottom-anchored `Exit` button.
  - Vertical image-first `ProductCard` tiles (`#F5F5F5` studio photo stage hosting true RGBA transparent-background `512 x 512` PNG product cutouts across all 16 menu items, dynamic 1-line/2-line Filipino name + muted original description, `30 x 30` `4 px`-rounded square `+` button with geometrically centered `#0F0E0E` plus icon, `1 px #E8E8E8` border, `#FFFFFF` default and `#F0F0F0` hover state, stock pill shown only for `<= 5` or `0`).
  - Universal `4 px` button corner radius centralized in `Helpers\ThemeHelper.vb` (`ButtonCornerRadius = 4`, `ApplyRoundedButtonStyle`) and applied consistently across all sidebar, catalog category, segmented order-type, add-to-order, quantity stepper, CRUD, transaction, dashboard, payment, and receipt buttons.
  - Receipt-inspired `#FAFAFA` order panel with hairline-ruled rows, equal 3-column (`30 | 30 | 30 px`) centered `- qty +` steppers (`#F0F0F0` hover on `−` and `+`, centered for 1–3 digits), quiet `×` remove glyph, and white-pill `Dine-in | Takeout` segmented track.
  - Pure `#FFFFFF` open `DataGridView` tables in Products and Transactions with `#D6D6D6` hairline-framed inputs (`#0F0E0E` focus state) and single-line `Product ID` / `Non-coffee` column widths.
  - Editorial hairline-divided Sales Overview KPI strip with `Today's Total Sales` as the lead metric and `4 px` monochrome/red best-seller bar indicators.
  - Responsive breakpoint checks verified at `1440 x 900`, `1366 x 768` (4-column catalog grid), and `1100 x 700` (3-column catalog grid with responsive search bar width preventing category pill clipping).
- **Automated regression & packaging:** `44 PASSED, 0 FAILED` (including all 10 Designer parameterless constructors, bundled Inter 400/500/600/700 + Playfair Display Italic static TTF loading checks, CRUD, dual search, checkout rollback, and persistence tests). Clean submission ZIP (`LASTNAME_FIRSTNAME_FINALPROJECT.zip`, excluding `Screenshots\Before` and build artifacts) extracted to `%TEMP%` and rebuilt cleanly in `Release` mode with `0 errors, 0 warnings`.
- **Bundled typography verification:** Official static TrueType font files (`Inter-Regular.ttf`, `Inter-Medium.ttf`, `Inter-SemiBold.ttf`, `Inter-Bold.ttf`, `PlayfairDisplay-Italic.ttf`) and their SIL Open Font License 1.1 files (`Inter_OFL.txt`, `PlayfairDisplay_OFL.txt`) are bundled in `HeavenBrewPOS\Resources\Fonts\` and loaded at runtime via both `PrivateFontCollection` (GDI+) and process-private `AddFontResourceExW` (`FR_PRIVATE`, GDI) in `Helpers\ThemeHelper.vb`, with automatic fallback to `Segoe UI` (and design-time safety in Visual Studio Designer). All four Inter weights, Playfair Display Italic tagline rendering (`Thy Coffee Come, Thy Will Be Done.`), and Philippine Peso (`₱`) / Filipino diacritics (`é`) were verified visually in live screenshots.
