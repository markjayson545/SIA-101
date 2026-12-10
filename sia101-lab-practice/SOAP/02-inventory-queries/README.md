# SOAP 02 — Add protected inventory queries

**Instructor-style request:** Create an operation that returns products with stock at or below a given number and one that computes total inventory value.

## Work on it

Add the two methods inside `lab3/IT4bSoapServer.asmx.cs`, before `Login`. Reuse `GetAllProducts(tokenid)`: it calls SearchProducts and DataAccess, where `WithToken()` checks the GUID. `List<T>.FindAll()` returns only items matching a predicate; `foreach` totals price × stock. No database schema or data access changes are needed for this small lab. For a production-sized inventory, SQL-side filtering/aggregation is preferable.

## Test

Start Lab 3. Sign in through the PHP UI and create two practice products: Cable (price 100, stock 3), Keyboard (price 500, stock 5). Use Login in ASMX to obtain a token, then call `GetLowStockProducts` with `maximumStock=3` and the token. Cable should appear; Keyboard should not. `GetInventoryValue` should include 2,800 from these two products; other existing records also contribute. Negative maximumStock should fail; a missing/invalid/logged-out token should not return protected inventory data.

The new `inventory-queries-demo.php` is a separate PHP page. Sign in to the original Lab 3 PHP UI first, then open `http://localhost/SIA-101/lab3/inventory-queries-demo.php?max=3`. It uses the same session name and existing token. Logout through the original UI, then revisit the page to verify it does not display protected data.

**Remember:** Existing protected read methods are useful building blocks; do not bypass authentication just to make a new method work.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/02-inventory-queries" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/02-inventory-queries" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
