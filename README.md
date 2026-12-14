<p align="left">
  <img src="HeavenBrewPOS/Resources/Branding/heavens_brew_mark.png" alt="Heaven's Brew logo" width="64" />
</p>

# Heaven's Brew

*Thy Coffee Come, Thy Will Be Done.*

A minimalist Filipino-inspired café Point of Sale (POS) desktop application built with **Visual Basic .NET (VB.NET)** and native **Windows Forms** on **.NET Framework 4.8**.

---

## Overview

Heaven's Brew is a standalone academic final project designed around a clean, predominantly white desktop layout (`#FFFFFF` / `#0F0E0E` / `#4B4A4B` / `#FE2E4B`), bundled editorial typography (`Inter` and `Playfair Display Italic`), transparent normalized product imagery, and reliable local XML persistence without external database servers or paid UI libraries.

---

## Screenshots

### Point of Sale
![Point of Sale](Screenshots/01_pos_main.png)

### Active Order and Quantity Controls
![Active Order](Screenshots/04_active_order_multiple_items.png)

### Product Management
![Product Management](Screenshots/02_products_management.png)

### Cash Payment and Receipt Preview
<p>
  <img src="Screenshots/05_payment_modal.png" alt="Cash Payment Modal" width="44%" />
  &nbsp;&nbsp;
  <img src="Screenshots/06_receipt_preview.png" alt="Receipt Preview" width="46%" />
</p>

### Transaction History
![Transaction History](Screenshots/07_transaction_history.png)

### Sales Dashboard
![Sales Dashboard](Screenshots/08_sales_dashboard.png)

---

## Main System Features

- **Point of Sale and order management:** Responsive image-first catalog with category filtering (`All`, `Coffee`, `Non-coffee`, `Pastries`, `Food`), live search, `Dine-in` / `Takeout` selection, centered 3-column quantity steppers, automatic `Decimal` subtotal/total calculation in Philippine Peso (`₱`), unfinished order preservation across navigation, and cart reconciliation when products change.
- **Filipino-inspired product catalog:** 16 preloaded café items featuring Filipino-inspired display names (`Amerikanong Puyat`, `Latte Na Naman`, `Latte de Leche`, `Karamelay`, `Vanillambing Please`, `Kapeng May Pa-Foam`, `Mochang Ina`, `Matcharap`, `Tsokolokohan`, `So Berry`, `Butter Pa Siya`, `Cookie Ko`, `Sino Man, Roll Lang`, `Muffinaasa`, `Hambog ng Sagpro Cheese`, `Manok Na May Side Chick`) paired with muted original descriptions and searchable by either field or product ID.
- **Product management and CRUD operations:** Native `DataGridView` paired with a live editor for `Add`, `Edit`, `Delete`, `Search`, and `Clear`, plus local image browsing and automatic deactivation of previously sold products to preserve historical integrity.
- **Inventory management:** Stock is checked before adding to the cart and again at checkout, and deducted only after payment succeeds and persists atomically.
- **Cash payment and change calculation:** Minimalist cash payment modal with quick cash shortcuts (`Exact`, `₱100`, `₱200`, `₱500`, `₱1,000`), live `Change = Cash Received - Total Amount` computation, duplicate-submission protection, and rollback if saving fails.
- **Receipt generation:** Formatted academic POS mock-up receipt displaying branding, official tagline, itemized quantities, prices, totals, payment method, native Windows printing (`PrintDocument` / `PrintDialog`), and `.txt` export.
- **Transaction history:** Read-only `DataGridView` of completed sales with Transaction ID search, date filtering, filter reset, receipt re-viewing, and text export.
- **Sales dashboard:** Live calculations from persisted sales for today's total sales, completed orders, average order value (guarded against division by zero), current low-stock count (`<= 5` units), ranked best-selling products with horizontal bar indicators, and recent transactions.
- **Persistent XML storage:** Single relational `DataSet` (`Products`, `Transactions`, `TransactionItems`) saved via temporary file write and atomic replacement with automatic `.bak` backup and corruption protection.
- **Input validation and error handling:** Centralized validation (`Decimal.TryParse`, `Integer.TryParse`, duplicate detection, nonnegative stock, positive two-decimal prices) and structured `Try...Catch` recovery without silent failures.
- **Minimalist desktop UI system:** Predominantly white interface, expanded left navigation sidebar with two-column branding and `#F0F0F0` / `#FE2E4B` active states, consistent `4 px` button corner radius via `ThemeHelper`, bundled `Inter` (400/500/600/700) + `Playfair Display Italic` static fonts, and normalized `512 x 512` transparent RGBA product PNGs.

---

## Technology Stack

- **Language:** Visual Basic .NET (`Option Strict On`, `Option Explicit On`)
- **UI Framework:** Native Windows Forms (`System.Windows.Forms`, `System.Drawing`)
- **Target Framework:** `.NET Framework 4.8`
- **Data Management:** `System.Data.DataSet` / `DataTable` persisted as XML
- **IDE / Build Tool:** Microsoft Visual Studio (MSBuild) with full `.vb`, `.Designer.vb`, and `.resx` Designer support

---

## Installation Requirements

- Windows 10 or Windows 11
- Microsoft Visual Studio (2022 or newer) with the **.NET desktop development** workload
- **.NET Framework 4.8 targeting pack** and **.NET Framework 4.8 SDK**

No external NuGet packages, database servers, cloud accounts, or manual font installations are required.

---

## Getting Started

### 1. Clone the repository

```powershell
git clone https://github.com/czrnaworks/Heavens-Brew-POS.git
cd Heavens-Brew-POS
```

### 2. Open in Microsoft Visual Studio

1. Open `HeavenBrewPOS.sln` in Microsoft Visual Studio.
2. Select **Debug** or **Release** configuration (`Any CPU`).
3. Build the solution (`Ctrl + Shift + B`) and run it (`F5`).

### 3. Build from the command line (optional)

```powershell
MSBuild.exe HeavenBrewPOS.sln /t:Rebuild /p:Configuration=Release
```

The compiled executable is output to `HeavenBrewPOS\bin\Release\HeavenBrewPOS.exe` alongside its copied `Data\SeedData.xml` and `Resources\` assets.

---

## Project Structure

```text
Heavens-Brew-POS/
├── .gitignore
├── HeavenBrewPOS.sln
├── README.md
├── HeavenBrewPOS/
│   ├── HeavenBrewPOS.vbproj
│   ├── App.config
│   ├── app.manifest
│   ├── Forms/
│   │   ├── MainForm.vb / .Designer.vb / .resx
│   │   ├── PaymentForm.vb / .Designer.vb / .resx
│   │   └── ReceiptForm.vb / .Designer.vb / .resx
│   ├── Views/
│   │   ├── POSView.vb / .Designer.vb / .resx
│   │   ├── ProductsView.vb / .Designer.vb / .resx
│   │   ├── TransactionsView.vb / .Designer.vb / .resx
│   │   └── DashboardView.vb / .Designer.vb / .resx
│   ├── Controls/
│   │   ├── ProductCard.vb / .Designer.vb / .resx
│   │   ├── CartItemControl.vb / .Designer.vb / .resx
│   │   └── SummaryCard.vb / .Designer.vb / .resx
│   ├── Models/
│   │   ├── Product.vb
│   │   ├── CartItem.vb
│   │   └── Transaction.vb
│   ├── Services/
│   │   ├── DataService.vb
│   │   ├── ProductService.vb
│   │   ├── TransactionService.vb
│   │   └── ReceiptService.vb
│   ├── Helpers/
│   │   ├── ThemeHelper.vb
│   │   ├── ValidationHelper.vb
│   │   └── CurrencyHelper.vb
│   ├── Data/
│   │   └── SeedData.xml
│   ├── Resources/
│   │   ├── Branding/
│   │   ├── Fonts/
│   │   ├── Icons/
│   │   └── Products/
│   └── My Project/
├── Documentation/
│   ├── IMPLEMENTATION_PLAN.md
│   ├── TASKS.md
│   ├── USER_MANUAL.md
│   ├── CODE_EXPLANATION.md
│   └── TEST_REPORT.md
└── Screenshots/
    └── 01_pos_main.png .. 09_input_validation.png
```

---

## Data Storage

- **Initial seed:** `HeavenBrewPOS\Data\SeedData.xml` is copied to the output directory and used only on the first run when no persisted data store exists. It contains the 16 initial menu products and zero completed transactions.
- **Runtime storage path:** `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml`
- **Backup file:** `%LOCALAPPDATA%\HeavensBrewPOS\HeavenBrewData.xml.bak`
- **Safe write behavior:** Every save writes to a temporary file first and replaces the main data file atomically while updating the `.bak` copy. Existing corrupted XML files are never silently overwritten with seed data; the user is prompted to restore from backup or inspect the file.

---

## Academic Requirement Compliance

| Requirement | Implementation |
|---|---|
| User-friendly native WinForms GUI | `MainForm`, `POSView`, `ProductsView`, `TransactionsView`, `DashboardView`, `PaymentForm`, `ReceiptForm` |
| Add, Edit, Delete, Search, Clear | `ProductsView` + `ProductService` |
| Native `DataGridView` controls | `ProductsView`, `TransactionsView`, `DashboardView` |
| Input validation | `ValidationHelper`, `CurrencyHelper`, `ProductsView`, `PaymentForm` |
| Error handling | `Try...Catch` across `DataService`, `TransactionService`, `ReceiptForm`, `MainForm` |
| Local persistent storage | XML `DataSet` (`Products`, `Transactions`, `TransactionItems`) in `DataService` |
| Exit button | Sidebar `Exit` button with unfinished-order confirmation in `MainForm` |

Detailed documentation is available in [USER_MANUAL.md](Documentation/USER_MANUAL.md), [CODE_EXPLANATION.md](Documentation/CODE_EXPLANATION.md), and [TEST_REPORT.md](Documentation/TEST_REPORT.md).

---

## Asset Attribution and Licenses

- **Inter (v4.1)** static TrueType font files (`Regular`, `Medium`, `SemiBold`, `Bold`): Licensed under the **SIL Open Font License 1.1** ([Inter_OFL.txt](HeavenBrewPOS/Resources/Fonts/Inter_OFL.txt)).
- **Playfair Display Italic** static TrueType font file: Licensed under the **SIL Open Font License 1.1** ([PlayfairDisplay_OFL.txt](HeavenBrewPOS/Resources/Fonts/PlayfairDisplay_OFL.txt)).
- **Branding, icons, and menu imagery:** Custom local assets bundled specifically for this academic project under `HeavenBrewPOS/Resources/`.
- **Source code:** No open-source license has been assigned to the VB.NET application source code; all rights remain with the repository owner unless a license is explicitly added.

---

## Known Limitations

- **Cash payments only:** Digital wallets, card terminals, and online payment gateways are intentionally out of scope.
- **Academic mock-up receipts:** Generated receipts are explicitly labeled as academic POS mock-ups and are not official tax invoices.
- **Single-workstation local storage:** Data is stored locally in `%LOCALAPPDATA%\HeavensBrewPOS\` and is not synchronized across multiple terminals.
- **Environment-bounded checks:** Physical thermal/desktop printer output and 125%/150% Windows DPI scaling were configured in code (`PrintDocument`, `PerMonitorV2`, `AutoScaleMode.Dpi`) rather than verified on a physical printer or scaled display.
