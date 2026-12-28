# Invoicer - User Documentation

## 1. Introduction

Welcome to Invoicer! This application helps you create, manage, and track your invoices, your contacts (your own businesses and your customers), and your invoice numbering. This guide walks you through the main features and how to use them.

The button and page names below are those of the English version of the app.

## 2. Getting Started

### Accessing the Application
Open the Invoicer URL in your web browser, or start the [desktop app](../README.md#desktop-app).

### Main Layout
*   **Navigation Menu (Left):** Moves you between the main sections: Home, Invoices, Contacts, Numbering Schemes, Invoice Numbering, and Settings.
*   **Language Switch (Bottom Left):** Click **CS** or **EN** to use the app in Czech or English.
*   **Main Content Area (Right):** Shows the lists, forms, and details of the selected section.

**Home Screen**
When you first open Invoicer, you'll see the welcome screen. **New Invoice** and **New contact** take you straight to the matching form.

![home_page](../assets/home.png)

### Before Your First Invoice
1.  [Add a contact](#adding-a-contact) for your own business.
2.  Add a contact for your customer.
3.  [Create the invoice](#adding-a-new-invoice). A default numbering scheme is already set up; you can [change it](#5-invoice-numbers) at any time.

## 3. Managing Contacts

The **Contacts** section holds two kinds of contacts:

*   **My businesses:** the businesses you issue invoices from. They appear as the **Supplier** on an invoice.
*   **Customers:** the businesses or people you invoice. They appear as the **Customer** on an invoice.

### Viewing Contacts
1.  Click **Contacts** in the left navigation menu.
2.  The list shows each contact's name, bank account, and address, and a label saying whether it is a **Customer** or **My business**.
3.  Use **All**, **My businesses**, and **Customers** at the top to filter the list.
4.  Click a contact to see its full details on the right. Click it again to close them.

![contacts_page](../assets/entities_page.png)

### Adding a Contact
1.  On the **Contacts** page, click **Add contact** (top right).
2.  **(Optional - Czech businesses):** Enter the 8-digit company number (IČO) in the **Enter ICO...** field at the top and click **Fill In**. The name, ICO, VAT ID, and address are filled in from the public ARES register.
3.  Set the **Is this your customer?** switch: on for a customer, off for one of your own businesses.
4.  Fill in the details:
    *   **Basic details:** Name, ICO (company number, IČO), VAT ID (e.g. CZ12345678), Email Address, Phone Number
    *   **Register entry text:** printed under the invoice items
    *   **Address:** Street And Number, Zip Code, City, Country
    *   **Bank account:** Account Number, Bank Code, Bank Name, IBAN

    Fields marked **(optional)** can be left empty. If you fill in any part of the bank account, the account number, bank code, and bank name are all required. You can choose which fields are required in [Settings](#6-settings).
5.  Click **Create contact**.

![contact_form](../assets/entity_form.png)

### Editing a Contact
1.  On the **Contacts** page, click **Edit** on the contact.
2.  Make the changes and click **Save Changes**.

### Deleting a Contact
On the **Contacts** page, click **Delete** on the contact.

**Caution:** The contact is deleted right away, without asking for confirmation. A contact that is used on an invoice cannot be deleted.

## 4. Managing Invoices

### Viewing Invoices
1.  Click **Invoices** in the left navigation menu.
2.  The table shows the invoice number, customer and supplier (the customer is on top), due date, status, and total with VAT.
3.  Narrow the list down with:
    *   **Search invoices...:** searches the field selected in **Search in** (Invoice Number, Customer, or Supplier).
    *   **Supplier:** shown only when you have invoices from more than one of your businesses.
    *   **Status:** Pending, Paid, Overdue, Cancelled, or Draft.
4.  Below the table you can see how many invoices are shown and how much is unpaid (Pending and Overdue invoices).

To change an invoice's status, pick a new one in the **Status** column. It is saved right away.

![invoices_page](../assets/invoices_page.png)

### Adding a New Invoice
1.  On the **Invoices** page, click **New Invoice** (top right).
2.  **Invoice:**
    *   **Invoice Number:** Filled in from the supplier's numbering scheme once you select a supplier. Click **Customize** to type your own number, or **Use Default** to go back to the generated one.
    *   **Issue Date**, **Due Date**, **Date of Taxable Supply**
    *   **Currency** and **Status**
3.  **Parties:**
    *   **Supplier:** One of your businesses.
    *   **Customer:** The customer you are invoicing.
4.  **Payment and signature:** **Payment Method**, **Delivery Method** (both can be **None**), and **Signed by**.
5.  **Invoice Items:** Click **Add Item** for each line and fill in:
    *   **Description**, **Quantity**, and **Unit** (e.g. pcs, kg, hour)
    *   **Unit Price**, without VAT
    *   **VAT Rate**: 0, 12, or 21 %, or **Other** to type a different rate

    To remove a line, click the bin icon at its end. An invoice needs at least one item.
6.  Check the totals at the bottom and click **Create Invoice**.

**Missing customer?** Click the **+** button next to **Customer** to add one without leaving the form. The new customer appears in the list only after you open the invoice form again, so add it before filling in the rest.

![invoice_form](../assets/invoice_form.png)

### Invoice Actions
Each invoice has four icons in the **Actions** column. Hover over an icon to see its name.

*   **Edit** (pencil): Opens the invoice form. Make the changes and click **Save Changes**. The supplier of an existing invoice cannot be changed.
*   **Preview** (eye): Shows the invoice in a window.
*   **Export** (arrow down): Saves the invoice as a PDF in the language the app is currently set to. The browser asks for a file name first; the desktop app opens a save dialog.
*   **Delete** (bin): Deletes the invoice right away, without asking for confirmation.

## 5. Invoice Numbers

A numbering scheme says what your invoice numbers look like. You define schemes on the **Numbering Schemes** page and choose which of your businesses uses which scheme on the **Invoice Numbering** page.

### Defining Numbering Schemes
1.  Click **Numbering Schemes** in the left navigation menu. The page that opens is titled "Invoice Numbering".
2.  Each scheme is shown as the numbers it produces, with a label saying whether it is the default.

![numbering_schemes_page](../assets/numbering_schemes_page.png)

3.  To add a scheme, click **Add Numbering Scheme**.
4.  Set it up. The **Preview** at the top shows the resulting numbers as you go.
    *   **Prefix:** Text at the beginning of the number (e.g. "INV").
    *   **Separator:** Character between the parts of the number (e.g. "-"). Shown only when **Use Separator** is on.
    *   **Padding:** Number of digits of the sequence number (e.g. 3 gives 001, 002, ...).
    *   **Sequence Number Position:** **Start** (before the date) or **End** (after it).
    *   **Reset Frequency:** Whether the sequence starts again **Yearly** or **Monthly**.
    *   **Year Format:** **Four digits** (2026), **Two digits** (26), or **None**.
    *   **Use Separator:** Turns the separator on or off.
    *   **Include Month:** Adds the month to the number.
    *   **Set as Default:** New contacts use the default scheme.
5.  Click **Create Numbering Scheme**.

![numbering_scheme_form](../assets/numbering_scheme_form.png)

Use **Edit** and **Delete** next to a scheme to change or remove it. Deleting does not ask for confirmation. You cannot delete the default scheme, or one that is used by a contact or an invoice. To replace the default scheme, set another one as default.

### Assigning Schemes to My Businesses
1.  Click **Invoice Numbering** in the left navigation menu.
2.  You will see a list of your businesses. Customers are not listed, because invoice numbers follow the supplier.
3.  Select a scheme in the dropdown next to a business. The change is saved right away and applies to the invoices you create from then on.

![invoice_numbering_page](../assets/invoice_numbering_page.png)

## 6. Settings

The **Settings** page sets which contact fields must be filled in.

1.  Click **Settings** in the left navigation menu.
2.  Switch **Email address**, **Phone number**, **Bank account**, and **VAT ID** on (required) or off (optional). **Customers** and **My businesses** have separate switches. Changes are saved right away.

Name, ICO, and address are always required.

![settings_page](../assets/settings_page.png)
