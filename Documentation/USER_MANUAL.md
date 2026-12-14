# Heaven's Brew POS — User Manual

*Thy coffee come, thy will be done.*

This guide explains how to operate every feature of **Heaven's Brew POS** during daily use or an academic demonstration.

---

## 1. Starting and navigating the application

1. Launch **Heaven's Brew POS** from Visual Studio (`F5`) or by opening `HeavenBrewPOS.exe`.
2. The application opens directly to the **Point of Sale** screen.
3. Use the top navigation bar to switch between sections at any time:
   - **Point of Sale:** Ring up customer orders and process payments.
   - **Products:** Add, edit, delete, search, and manage menu items and stock.
   - **Transactions:** View completed sales and open or save past receipts.
   - **Dashboard:** Review today's sales summary, low-stock alerts, and best-selling items.
   - **Exit:** Close the application safely.
4. A red underline marks the currently active section. Unfinished items in the Point of Sale cart stay preserved if you switch to another tab and come back.

---

## 2. Creating a customer order (Point of Sale)

1. **Browse or search the menu:**
   - Type a Filipino-inspired product name (such as `Puyat` or `Cookie Ko`), an original product description (such as `Americano`, `Latte`, or `Chicken Sandwich`), or a Product ID (such as `PRD-0001`) into the search box. Click `×` to clear the search text.
   - Click a category button (**All**, **Coffee**, **Non-coffee**, **Pastries**, or **Food**) to filter the catalog. Each button shows how many active items belong to that category.
2. **Add items to the order:**
   - Click the black **+** button (or click anywhere on an in-stock product card).
   - Clicking an item already in the cart increases its quantity by 1 instead of creating a duplicate row.
   - Out-of-stock products display **Out of stock** in red and cannot be added.
3. **Choose service type:**
   - Toggle between **Dine-in** and **Takeout** at the top of the **Order Detail** panel.
4. **Adjust quantities or remove items:**
   - Click **+** or **-** beside any item in the cart. Decreasing quantity from `1` to `0` removes the item.
   - Click **Remove** to delete a single line item immediately.
   - Click **Clear Order** to empty the entire cart (the app asks for confirmation when items are present).
   - Quantities cannot exceed available inventory stock. Stock is not deducted until payment completes.

---

## 3. Processing cash payment

1. Verify **Total Items**, **Subtotal**, and **Grand Total** at the bottom of the **Order Detail** panel.
2. Click **Continue to Payment** (an empty cart cannot proceed to payment).
3. In the **Cash Payment** modal:
   - Review the **Total Amount Due**.
   - Type the cash received from the customer, or click a Quick Cash button (**Exact**, **₱100**, **₱200**, **₱500**, or **₱1,000**).
   - Check the automatically calculated **Change** box. If the entered cash is invalid or less than the total, a red validation banner explains what needs correction.
4. Click **Complete Payment** to finalize the sale, deduct inventory, save the transaction to XML, clear the cart, and open the receipt preview.
5. Click **Cancel** at any time to close the modal without modifying inventory or transaction history.

---

## 4. Viewing, printing, and saving receipts

After payment succeeds, the **Receipt Preview** modal opens automatically.

- **Inspect the receipt:** Confirm the Heaven's Brew header, academic mock-up notice, Transaction ID, Date & Time, Order Type, itemized quantities and prices, Total Amount, Cash Received, and Change.
- **Print Receipt:** Click **Print Receipt** to open the standard Windows Print dialog. If no printer is installed, the application displays a helpful notice without crashing.
- **Save as Text:** Click **Save as Text**, choose a folder, and save the receipt as a `.txt` file (`Receipt_<TransactionID>.txt`).
- **Close:** Click **Close** to return to the Point of Sale screen, ready for the next customer.

---

## 5. Managing products

Switch to the **Products** tab to maintain the menu catalog.

### Searching and filtering products

- Enter any part of a **Product ID** or **Product Name** in the **Search** box and choose a category from the filter dropdown.
- Click **Search** (filtering also updates as you type) or click **Clear** to reset search filters and editor fields.

### Adding a new product

1. Click **Clear** so the Product ID field shows `(Auto-generated on Add)`.
2. Enter the **Product Name**, optional **Product Description**, select a **Category**, enter a positive **Price (PHP)** (up to two decimal places), and enter a nonnegative whole **Stock Quantity**.
3. Optionally click **Browse Image...** to attach a local PNG/JPG/BMP image (or leave blank to use the clean category placeholder).
4. Keep **Available for sale (Active)** checked if the item should appear in the POS catalog.
5. Click **Add**. A unique ID (`PRD-xxxx`) is generated and saved immediately.

### Editing an existing product

1. Click a row in the product table. Its details load into the **Product Details** panel on the right.
2. Update any field (Name, Category, Price, Stock, Image, or Active status).
3. Click **Edit** to save your changes.
4. If the edited product is currently inside an unfinished POS order, the system automatically reconciles the cart (updating price/name, clamping quantity to new stock, or removing deactivated items) and notifies you.

### Deleting or deactivating a product

1. Select a product in the table and click **Delete**.
2. Confirm the prompt:
   - If the product has **never been sold**, it is permanently deleted.
   - If the product appears in **past completed transactions**, it is **deactivated** (`Inactive`) instead of permanently deleted so historical receipts and sales totals remain accurate. A confirmation notice explains this clearly.

---

## 6. Reviewing transaction history

1. Switch to the **Transactions** tab. All completed sales appear newest-first in a read-only table showing Transaction ID, Date & Time, Order Type, Item Qty, Total Amount, Cash Received, Change, and Payment Method.
2. Filter records by typing a partial Transaction ID or by checking **Filter by date** and selecting a date. Click **Clear Filters** to show all records again.
3. Select a row and click **View Receipt** (or double-click the row) to open the receipt preview for reprinting or review.
4. Select a row and click **Save Receipt** to export that receipt directly to a `.txt` file.

---

## 7. Reading the sales dashboard

1. Switch to the **Dashboard** tab to inspect today's live metrics computed directly from saved transactions:
   - **Today's Total Sales:** Sum of completed order totals recorded today.
   - **Completed Orders:** Total number of transactions completed today.
   - **Average Order Value:** Today's Total Sales divided by Completed Orders (`₱0.00` when no orders exist).
   - **Low-Stock Products:** Count of active products with 5 or fewer units left (highlighted in red when greater than 0).
2. **Today's Best-Selling Products** ranks products by units sold today with horizontal bar indicators and revenue totals.
3. **Recent Transactions** displays the latest completed orders; double-click any row to open its receipt.
4. Click **Refresh** at any time to recompute all metrics.

---

## 8. Exiting the application

Click **Exit** in the top-right corner of the navigation bar (or close the window). If an unfinished order is still in the cart, Heaven's Brew POS prompts for confirmation before closing so orders are not lost accidentally.
