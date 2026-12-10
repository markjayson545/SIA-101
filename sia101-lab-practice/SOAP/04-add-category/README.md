# SOAP 04 — Add a Category field end to end

**Instructor-style request:** Add a required Category to every product and let users create, edit, and view it. This is the most important SOAP exercise because the change crosses every layer.

## Work on it in order

1. `lab3/setup.sql`: add Category to the CREATE TABLE and an idempotent ALTER for existing tables. The default `Uncategorized` keeps existing rows and older Lab 4 inserts valid. Execute the updated setup script in SSMS against the correct practice database (or run `sqlcmd` as shown in the SOAP overview). Do not delete tables or recreate your database.
2. `lab3/Product.cs`: add a string property so SOAP can serialize Category in responses.
3. `lab3/DataAccess.cs`: include Category in SELECT, map column index 4 in the reader, add Category to INSERT and UPDATE, and bind `@category` in the shared parameter helper. Preserve the existing search condition, token checks and ordering.
4. `lab3/IT4bSoapServer.asmx.cs`: extend AddProduct, UpdateProduct and ValidateProduct signatures and calls. Trim the category, reject an empty/long value, and return it on the Product model.
5. `lab3/index.php`: add the argument sent to the SOAP service, form input, table header and cell; update the empty-state colspan and safe fault message. The existing WSDL helper disables cache, so it should pick up the changed method signature after rebuilding.

Use `CODE-CHANGES.md` to see each exact edit. The optional helper changes files only: execute the SQL afterward, then rebuild Lab 3. Do not run the old unmodified server with the modified client or vice versa.

## Test

- Log in. Create a product named Mouse with price 250, stock 8, category Accessories. Verify the displayed category and `SELECT ProductId, Name, Category FROM dbo.Products;`.
- Edit it to category Peripherals. Confirm the same ID is retained.
- Directly call AddProduct through SOAP with a valid token but blank or >50-character category: expect a fault. The original price, stock, and token validation should still apply.
- Confirm a preexisting product shows Uncategorized. Delete your test product if desired.

## Lab 4 consideration

Lab 4 uses the same database but a separate service and typed proxy. This example intentionally updates Lab 3 only. Lab 4 can still use its original fields because the new column has a database default; it will not display/edit Category until you port the changes. To port: repeat model, DataAccess and ASMX edits under `lab4/SoapServer`; in `WebFormsClient/ProductSoap.cs` add Category to the client Product class and add category to AddProduct/UpdateProduct signatures and Invoke argument arrays in the same order as the server. Add a Category TextBox and table column in `Default.aspx`; in `Default.aspx.cs` declare the control, pass its value during Save, populate it in Edit, and reset it in ClearEditor. Rebuild both Lab 4 projects.

**Remember:** SQL column → model → SELECT/INSERT/UPDATE + parameter → method input/validation → client payload and UI.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/04-add-category" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/04-add-category" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
