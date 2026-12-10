# SOAP 03 — Update just one database field

**Instructor-style request:** Add a SOAP operation that changes only the stock of an existing product, without changing its name or price.

## Work on it

1. Add `UpdateStock` to `lab3/DataAccess.cs` before `DeleteProduct`. It reuses `WithToken`, supplies typed `@id` and `@stock` parameters, runs UPDATE, and reports whether one row matched.
2. Add the `UpdateStock` WebMethod to `lab3/IT4bSoapServer.asmx.cs` before Login. Validate input, parse the GUID, call the data access method, and return a SOAP fault when a row does not exist.
3. Rebuild. No new column or migration is needed. The existing PHP inventory will display the changed value on refresh.

## Test

Create a product through the PHP inventory and note its real ID. Obtain a GUID via Login. Invoke `UpdateStock` from the ASMX test page with that ID, stock=15, and the GUID. Confirm through the inventory UI and SSMS:

```sql
SELECT ProductId, Name, Price, Stock FROM dbo.Products;
```

Only stock should change. Try stock=-1, a nonexistent positive ID, and a revoked token; each should fail and not change data. This exercise changes the API only (no new UI button). The procedure is the same as adding another CRUD action later.

**Remember:** `ExecuteNonQuery()` returns the affected row count. `WHERE ProductId = @id` ensures the operation affects the selected record, not the entire table.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/03-update-stock" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/03-update-stock" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
