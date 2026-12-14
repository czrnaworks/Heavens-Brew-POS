# Heaven's Brew POS implementation plan

## 1. Environment verification summary

The workspace and local toolchain were verified directly on this machine before planning.

| Component | Verified status | Measured path or value |
|---|---|---|
| Workspace root | Ready | Project root directory (`Heavens-Brew-POS`) |
| Visual Studio | Installed | Visual Studio Community 2026 (`18.10.1+12210.168`), `.NET desktop development` workload installed |
| MSBuild | Installed | `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe` |
| VB.NET compiler | Installed | `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\vbc.exe` |
| .NET Framework 4.8 targeting pack | Installed | `C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\` (`System.Windows.Forms.dll`, `Microsoft.VisualBasic.dll` verified) |
| .NET Framework runtime | Installed | Release DWORD `533509` (.NET Framework 4.8.1+, compatible with `v4.8` apps) |
| Installed fonts | Checked | `Helvetica` is not installed locally. `Segoe UI`, `Segoe UI Semibold`, and `Arial` are installed |
| Local displays | Checked | Two `1920 x 1080` displays (`1920 x 1032` working area), sufficient for testing `1440 x 900`, `1366 x 768`, and `1100 x 700` |

### Reference materials note

Two reference images were attached in the request: the square-card POS dashboard layout and the typography and color palette sheet. The separate academic requirements image mentioned in section 1 of the brief was not attached. This plan covers every grading criterion, mandatory feature, deadline, and packaging rule written in sections 17 through 20 of the brief. If the missing rubric image includes additional requirements, share it before implementation begins.

### Target framework and project format decision

The solution will target **.NET Framework 4.8** using a standard Visual Studio classic `.vbproj` (`ToolsVersion="15.0"`, `TargetFrameworkVersion=v4.8`) with `Option Strict On` and `Option Explicit On`. This format opens directly in Visual Studio 2019, 2022, and 2026 with full native Windows Forms Designer support and zero third-party packages.

---

## 2. System architecture

Heaven's Brew POS follows a straightforward four-layer desktop architecture that separates forms, reusable UI controls, business services, and XML persistence without unnecessary abstractions.

```mermaid
flowchart TD
    MainForm["MainForm (Navigation Shell + Shared State)"] --> POSView["POSView (Catalog + Cart)"]
    MainForm --> ProductsView["ProductsView (CRUD + DataGridView)"]
    MainForm --> TransactionsView["TransactionsView (History + Filter)"]
    MainForm --> DashboardView["DashboardView (KPIs + Top Sellers)"]

    POSView --> ProductCard["ProductCard"]
    POSView --> CartItemControl["CartItemControl"]
    POSView --> PaymentForm["PaymentForm (Modal)"]
    PaymentForm --> ReceiptForm["ReceiptForm (Modal)"]
    TransactionsView --> ReceiptForm
    DashboardView --> SummaryCard["SummaryCard"]

    POSView --> ProductService["ProductService"]
    POSView --> TransactionService["TransactionService"]
    ProductsView --> ProductService
    TransactionsView --> TransactionService
    TransactionsView --> ReceiptService["ReceiptService"]
    DashboardView --> TransactionService
    DashboardView --> ProductService
    PaymentForm --> TransactionService
    ReceiptForm --> ReceiptService

    ProductService --> DataService["DataService (DataSet + Atomic XML)"]
    TransactionService --> DataService
    DataService --> LocalXml["%LOCALAPPDATA%\\HeavensBrewPOS\\HeavenBrewData.xml"]
    DataService --> SeedXml["Data\\SeedData.xml (First-Run Seed)"]
```

### Design principles applied

- **Domain modeling:** Typed classes (`Product`, `CartItem`, `Transaction`, `TransactionItem`) and explicit enums (`OrderType`, `AppSection`) hold state instead of loose strings or parallel arrays.
- **Boundary discipline:** User input parsing (`Decimal.TryParse`, `Integer.TryParse`) and validation rules live in `ValidationHelper.vb` and service classes. File I/O, temp-file atomic swaps, and corruption recovery live exclusively in `DataService.vb`. Forms and UserControls stay focused on rendering and event wiring.
- **Simplicity:** No dependency injection containers, no ORM, no external NuGet packages, and no unnecessary interface hierarchies. A student can read `MainForm.vb` down to `DataService.vb` in minutes.
- **Designer safety:** Every Form and UserControl exposes a public parameterless constructor `Public Sub New()` that runs `InitializeComponent()` only, while runtime data loading and service injection happen in an explicit `Initialize(...)` method guarded by `DesignMode`.

---

## 3. Project structure

```text
HeavenBrewPOS/
├── HeavenBrewPOS.sln
├── HeavenBrewPOS/
│   ├── HeavenBrewPOS.vbproj
│   ├── App.config
│   ├── app.manifest
│   ├── Forms/
│   │   ├── MainForm.vb (+ .Designer.vb, .resx)
│   │   ├── PaymentForm.vb (+ .Designer.vb, .resx)
│   │   └── ReceiptForm.vb (+ .Designer.vb, .resx)
│   ├── Views/
│   │   ├── POSView.vb (+ .Designer.vb, .resx)
│   │   ├── ProductsView.vb (+ .Designer.vb, .resx)
│   │   ├── TransactionsView.vb (+ .Designer.vb, .resx)
│   │   └── DashboardView.vb (+ .Designer.vb, .resx)
│   ├── Controls/
│   │   ├── ProductCard.vb (+ .Designer.vb, .resx)
│   │   ├── CartItemControl.vb (+ .Designer.vb, .resx)
│   │   └── SummaryCard.vb (+ .Designer.vb, .resx)
│   ├── Models/
│   │   ├── Product.vb
│   │   ├── CartItem.vb
│   │   └── Transaction.vb (includes TransactionItem and OrderType)
│   ├── Services/
│   │   ├── DataService.vb
│   │   ├── ProductService.vb
│   │   ├── TransactionService.vb
│   │   └── ReceiptService.vb
│   ├── Helpers/
│   │   ├── ThemeHelper.vb
│   │   ├── ValidationHelper.vb
│   │   └── CurrencyHelper.vb
│   ├── Resources/
│   │   ├── Branding/ (heavens_brew_mark.png)
│   │   ├── Icons/ (monochromatic navigation and action icons)
│   │   └── Products/ (16 consistent neutral-background café product PNGs)
│   ├── Data/
│   │   └── SeedData.xml
│   └── My Project/
│       ├── AssemblyInfo.vb
│       ├── Application.myapp
│       ├── Application.Designer.vb
│       ├── Resources.resx
│       ├── Resources.Designer.vb
│       ├── Settings.settings
│       └── Settings.Designer.vb
├── Screenshots/
├── Documentation/
│   ├── IMPLEMENTATION_PLAN.md
│   ├── TASKS.md
│   ├── USER_MANUAL.md
│   ├── CODE_EXPLANATION.md
│   └── TEST_REPORT.md
└── README.md
```

---

## 4. Data model and XML persistence

### DataSet schema (`HeavenBrewData`)

`DataService.vb` defines the typed `DataSet` schema in code before reading XML so column types (`Decimal`, `Integer`, `Boolean`, `DateTime`) stay invariant across locales and never degrade to strings.

```mermaid
erDiagram
    Products ||--o{ TransactionItems : "referenced by"
    Transactions ||--|{ TransactionItems : "contains"

    Products {
        string ProductID PK
        string ProductName
        string Category
        decimal Price
        int StockQuantity
        string ImagePath
        bool IsActive
    }

    Transactions {
        string TransactionID PK
        datetime TransactionDate
        string OrderType
        decimal TotalAmount
        decimal CashReceived
        decimal ChangeAmount
        string PaymentMethod
    }

    TransactionItems {
        string ItemID PK
        string TransactionID FK
        string ProductID FK
        string ProductName
        decimal UnitPrice
        int Quantity
        decimal LineTotal
    }
```

### Identifier conventions

- `ProductID`: `PRD-0001`, `PRD-0002`, sequential based on the highest existing numeric suffix.
- `TransactionID`: `TXN-YYYYMMDD-0001`, sequential per day with collision check.
- `ItemID`: `ITM-000001`, sequential across all transaction items.

### Storage locations and safe write strategy

- **Runtime data file:** `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml`
- **Last valid backup:** `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml.bak`
- **Atomic staging file:** `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml.tmp`
- **User-added product images:** `%LOCALAPPDATA%\HeavensBrewPOS\Images\` (copied on upload so moving the original file never breaks the menu). Bundled seed images resolve relative to `Application.StartupPath\Resources\Products\`.
- **Seed file:** `Data\SeedData.xml` (copied to output directory as `Content` / `PreserveNewest`), preloaded with the 16 sample café products and zero completed sales transactions.

### Startup and failure behavior

1. **First launch:** If `HeavenBrewData.xml` does not exist, `DataService` loads `Data\SeedData.xml`, validates all 16 rows, and writes `HeavenBrewData.xml`.
2. **Normal launch:** If `HeavenBrewData.xml` exists and loads cleanly, `DataService` uses it without re-seeding.
3. **Corrupted file handling:** If `HeavenBrewData.xml` exists but fails XML or schema validation, `DataService` never overwrites it with seed data. It preserves the corrupted file, checks for a valid `.bak` file, and prompts the user to restore from backup or exit so the file can be inspected.
4. **Atomic persistence:** `SaveDataSet(ds)` writes to `.tmp`, verifies the `.tmp` file parses back into a fresh `DataSet`, then replaces `HeavenBrewData.xml` while rotating the previous good file to `.bak` via `File.Replace` (or `File.Move` on first save).
5. **Transactional checkout:** `TransactionService.CompleteTransaction` clones the active `DataSet`, inserts the `Transaction` and `TransactionItems` rows, deducts `StockQuantity`, and saves the clone via `DataService`. Only after disk persistence succeeds does the service swap the updated `DataSet` into live memory. Any write error leaves inventory, history, and the active cart untouched.

### Image memory and locking safety

A helper in `ThemeHelper.vb` loads images by reading file bytes into a `MemoryStream` and constructing an unlinked `Bitmap`. Windows never locks image files on disk, and controls dispose previous `Image` references when refreshed or disposed. If an image file is missing or invalid, a clean vector-drawn category placeholder renders instead.

---

## 5. Branding, typography, and UI layout

### Design tokens (`ThemeHelper.vb`)

| Token | Hex value | Role |
|---|---|---|
| `AccentRed` | `#FE2E4B` | Active nav underline, active badges, destructive actions, out-of-stock/error accents |
| `PrimaryBlack` | `#0F0E0E` | Primary action buttons (`+`, `Continue to Payment`, `Complete Payment`, `Add`), primary text |
| `SecondaryBlack` | `#161316` | Primary button hover state, dark accents |
| `SecondaryText` | `#4B4A4B` | Inactive navigation items, labels, secondary metadata |
| `White` | `#FFFFFF` | Cards, panels, navigation bar, modals, DataGridView rows |
| `SurfaceBackground` | `#F5F5F5` | Main content canvas, input backgrounds, image frames |
| `BorderGray` | `#E8E8E8` | Hairline 1px borders and dividers |
| `HoverBackground` | `#F0F0F0` | Subtle hover highlight on tabs, filter buttons, and secondary buttons |

### Typography fallback

`ThemeHelper.vb` inspects `InstalledFontCollection` once at startup. If `Helvetica` is installed, it uses `Helvetica`. Otherwise, it uses `Segoe UI` (with `Segoe UI Semibold` for medium/semibold hierarchy) and falls back to `Arial` if needed.

| Role | Size (pt) | Weight |
|---|---|---|
| Application branding | 20 | Semibold |
| Page titles | 18 | Semibold |
| Section headings | 13 | Semibold |
| Body text | 10 | Regular |
| Secondary labels | 9 | Regular |
| Summary KPI values | 24 | Bold |

### Spacing and corner rules

- Spacing grid: `4, 8, 12, 16, 24, 32 px`.
- Corner radii: `0 to 4 px` (crisp square-type cards with `1px #E8E8E8` borders, no heavy drop shadows, no gradients).
- Target default window size: `1440 x 900`, minimum size `1100 x 700`, verified usable at `1366 x 768` and standard Windows DPI scaling (`AutoScaleMode.Dpi` + DPI-aware manifest).

### Screen layouts

#### 1. Main shell and Point of Sale view (`MainForm` + `POSView`)

```text
+---------------------------------------------------------------------------------------------------+
| [Logo] Heaven's Brew      Point of Sale   Products   Transactions   Dashboard              [Exit] |
|                           ============= (3px #FE2E4B active underline)                            |
+-----------------------------------------------------------------+---------------------------------+
| POINT OF SALE (65% width, #F5F5F5 canvas)                       | ORDER DETAIL (35%, #FFFFFF)     |
|                                                                 |                                 |
| [ Search products... ]   [All 16] [Coffee 7] [Non-coffee 3] ... | Current Order     [Clear Order] |
|                                                                 | [ Dine-in ] [ Takeout ]         |
| +-------------------+ +-------------------+ +-----------------+ | ------------------------------- |
| | Coffee            | | Coffee            | | Coffee          | | [img] Americano        P190.00|
| | Americano    [img]| | Cafe Latte   [img]| | Spanish    [img]| |       P95.00  [-] 2 [+]   [x] |
| |                   | |                   | | Latte           | |                                 |
| | (+)       P95.00  | | (+)      P120.00  | | (+)     P145.00 | | [img] Butter Croissant  P85.00|
| +-------------------+ +-------------------+ +-----------------+ |       P85.00  [-] 1 [+]   [x] |
|                                                                 |                                 |
| (Scrollable 2-3 column responsive ProductCard FlowLayoutPanel)  | (Scrollable CartItemControl)    |
|                                                                 | ------------------------------- |
|                                                                 | Total Items                  3  |
|                                                                 | Subtotal               P275.00  |
|                                                                 | Grand Total            P275.00  |
|                                                                 |                                 |
|                                                                 | [ Continue to Payment  P275.00 ]|
+-----------------------------------------------------------------+---------------------------------+
```

#### 2. Product management (`ProductsView`)

- **Top bar:** Page title, live search box (matches Product ID or Name, case-insensitive), Category filter dropdown, explicit **Search** and **Clear** buttons.
- **Left/Main (~62%):** Styled native `DataGridView` (`dgvProducts`) displaying `Product ID`, `Product Name`, `Category`, `Price`, `Stock Quantity`, and `Availability` (`Active` / `Inactive`). Full-row select, read-only cells, clean white/light alternating rows, `#E8E8E8` grid lines.
- **Right (~38%):** Product Details Editor card containing read-only `Product ID`, `Product Name`, `Category`, `Price (PHP)`, `Stock Quantity`, `Product Image` preview with `Browse...` and `Remove` buttons, `Available (Active)` checkbox, inline validation status label, and explicit **Add**, **Edit**, **Delete**, and **Clear** buttons.
- **Cart reconciliation:** Saving edits or deleting/deactivating a product fires an event to `MainForm`, which reconciles active cart items (updating price/name, clamping quantity to remaining stock, or removing inactive/zero-stock items) and notifies the cashier.

#### 3. Payment modal (`PaymentForm`)

- Fixed clean modal (`460 x 520`), centered over `MainForm`.
- Displays Total Amount Due (`₱#,##0.00`), Cash Received numeric input, Quick Cash buttons (`Exact`, `₱100`, `₱200`, `₱500`, `₱1,000`), automatically calculated Change (or red shortfall message), Payment Method label (`Cash`), inline error banner, and **Complete Payment** (black primary button, locked during submission to prevent duplicates) + **Cancel** button.

#### 4. Receipt preview modal (`ReceiptForm`)

- Clean monospace receipt sheet styled like a real café slip: Heaven's Brew title, mock-up academic POS receipt notice, Transaction ID, Date/Time, Order Type (`Dine-in` or `Takeout`), dashed dividers, itemized lines (`Name`, `Qty x Unit Price`, `Line Total`), Grand Total, Cash Received, Change, Payment Method (`Cash`), and thank-you message.
- Bottom action bar: **Print Receipt** (`PrintDocument` + `PrintDialog`), **Save as Text** (`SaveFileDialog` writing UTF-8 `.txt`), and **Close**.

#### 5. Transaction history (`TransactionsView`)

- **Top bar:** Search by Transaction ID, Date filter (`DateTimePicker` with checkbox toggle to filter by specific date or show all dates), **Clear Filters**, **View Receipt**, and **Save Receipt** buttons.
- **Main area:** Read-only `DataGridView` (`dgvTransactions`) with all 8 columns: `Transaction ID`, `Date & Time`, `Order Type`, `Item Qty`, `Total Amount`, `Cash Received`, `Change`, `Payment Method`. Double-clicking a row opens `ReceiptForm`.

#### 6. Sales dashboard (`DashboardView`)

- **Top bar:** Page title (`Sales Dashboard`) + reporting date label (`Today: <Date>`).
- **KPI row (4 equal `SummaryCard` controls):**
  1. Today's Total Sales (`₱#,##0.00`)
  2. Today's Completed Transactions (integer count)
  3. Today's Average Order Value (`₱#,##0.00`, safely `₱0.00` when 0 orders)
  4. Current Low-Stock Products (active products with `StockQuantity <= 5`, accented red when `> 0`)
- **Bottom 2-column grid:**
  - Left: **Today's Best-Selling Products** rendered cleanly using native `System.Drawing` horizontal progress bars showing rank, product name, units sold, and revenue (with empty-state message when zero sales exist).
  - Right: **Recent Transactions** read-only `DataGridView` showing the latest completed orders (with empty-state message when zero sales exist).

---

## 6. Application workflows

1. **Startup:** `Program` / `MainForm_Load` initializes `DataService` (loading or seeding XML), instantiates `ProductService`, `TransactionService`, and `ReceiptService`, creates the shared cart collection, mounts all 4 views lazily or upfront inside `pnlContent`, and activates `POSView`.
2. **Order & checkout:** Cashier filters or searches products, clicks `+` on cards to build the cart, adjusts quantities or switches between `Dine-in` and `Takeout`, clicks `Continue to Payment`, enters cash or picks a quick-cash amount, confirms payment, commits transaction + stock deduction atomically, views/prints/saves the receipt, and returns to an empty cart with refreshed stock, history, and dashboard metrics.
3. **Catalog maintenance:** Staff switches to `Products` (preserving any unfinished cart), adds/edits/deletes/searches products, and triggers automatic catalog refresh and cart reconciliation.
4. **Safe exit:** Clicking `Exit` in the navigation bar or closing the window prompts for confirmation if an unfinished order is in the cart, then cleanly disposes resources and exits.

---

## 7. Technical risks and mitigations

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| **Visual Studio Designer fails to open UserControls/Forms** if constructors access files or services at design time | Medium | High | Keep parameterless constructors strictly limited to `InitializeComponent()`. Run data/service wiring inside explicit `Initialize(...)` methods and guard runtime code with `DesignMode`. |
| **Helvetica font not installed** on this machine or evaluator PCs | High (confirmed) | Low | Detect `Helvetica` dynamically in `ThemeHelper.vb`; fall back cleanly to `Segoe UI` / `Segoe UI Semibold` / `Arial`. |
| **Locale mismatch on XML `Decimal` or `DateTime` parsing** | Medium | High | Define strict typed `DataTable` columns in code before loading XML and use `CultureInfo.InvariantCulture` where formatting strings. |
| **File lock on product images** preventing edits or cleanup | Medium | Medium | Load every `Image` into an unlinked memory `Bitmap` and close the `FileStream` immediately. Dispose old bitmaps before replacing. |
| **Corrupted XML data file overwritten silently** | Low | High | Never overwrite an existing unreadable `HeavenBrewData.xml` with `SeedData.xml`. Preserve it, verify `.bak`, and let the user decide. |
| **Partial write during checkout** leaving stock deducted without a transaction record (or vice versa) | Low | High | Mutate a cloned `DataSet`, write to `.tmp`, validate readback, swap via `File.Replace`, and only then update in-memory state. |
| **Layout clipping at `1366 x 768` or 125% DPI scaling** | Medium | Medium | Use `TableLayoutPanel`, `FlowLayoutPanel`, `Dock`, `Anchor`, DPI manifest, and test live at `1440 x 900`, `1366 x 768`, and `1100 x 700`. |
| **Missing third reference image (official rubric)** | Confirmed | Medium | Confirm with the user whether sections 17 through 20 of the brief already contain all official rubric requirements before coding. |

---

## 8. Execution phases

1. **Phase 1: Project scaffold and visual assets** — Create `HeavenBrewPOS.sln`, classic `.vbproj` (`.NET Framework 4.8`), `My Project` files, `app.manifest`, `SeedData.xml`, and clean local product/branding PNG assets. Verify clean MSBuild compilation.
2. **Phase 2: Models, helpers, and core services** — Implement `Product`, `CartItem`, `Transaction`, `ThemeHelper`, `CurrencyHelper`, `ValidationHelper`, `DataService`, `ProductService`, `TransactionService`, and `ReceiptService`. Verify all business rules and edge cases with an automated test harness against an isolated temp directory.
3. **Phase 3: Main shell, custom controls, and POS view** — Build `MainForm`, `ProductCard`, `CartItemControl`, `SummaryCard`, and `POSView` with full Designer files, matching the layout and color system.
4. **Phase 4: Payment modal, receipt preview, and CRUD/history/dashboard views** — Build `PaymentForm`, `ReceiptForm`, `ProductsView`, `TransactionsView`, and `DashboardView`, plus cart reconciliation and printing/text export.
5. **Phase 5: Runtime QA, UI verification, and screenshots** — Run clean Debug and Release builds, execute every test scenario in `TASKS.md`, verify `1440 x 900`, `1366 x 768`, and `1100 x 700` layouts, and capture all 9 real screenshots into `Screenshots/`.
6. **Phase 6: Documentation and submission packaging** — Write `README.md`, `USER_MANUAL.md`, `CODE_EXPLANATION.md`, and `TEST_REPORT.md` (with requirement traceability), strip temporary build caches, create `LASTNAME_FIRSTNAME_FINALPROJECT.zip`, and verify the archive by extracting and building it in a clean temporary folder.
