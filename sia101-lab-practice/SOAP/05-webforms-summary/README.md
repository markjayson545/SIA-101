# SOAP 05 — Add a Web Forms button that calls SOAP

**Instructor-style request:** Add a button to Lab 4 that shows the total inventory value.

## Work on it

1. In `lab4/SoapServer/IT4bSoapServer.asmx.cs`, add the protected calculation before Login. The separate Lab 4 server must expose the method even if you did a similar Lab 3 exercise.
2. In `lab4/WebFormsClient/ProductSoap.cs`, add the proxy method before GetAllProducts. `SoapDocumentMethod` maps the SOAP action; `Invoke()` calls it using the same method name and parameter order. The server returns decimal, so cast the first result to decimal.
3. In `Default.aspx`, add the button inside InventoryPanel, just before the Products heading. `runat="server"` enables ASP.NET handling, and `OnClick` links to the method below.
4. In `Default.aspx.cs`, add `ShowInventoryValue` before Search. It uses the existing `Token`, `Call()` error handling, and `Notice` output control; no new designer field is needed because the button is not accessed directly from C#.

## Test

Open `lab4/Lab4.sln` and run both projects, then open `http://localhost:5104/Default.aspx`. Sign in, add products priced 100 × stock 3 and 500 × stock 5, click **Show inventory value**. The notice should include 2800.00 from those two items (plus existing records). Edit stock and click again; the total should change. Logout should hide the button; a revoked token should be rejected by the service. Inspect the Lab 4 WSDL on port 5004 to verify the method exists.

**Remember:** Server operation → typed proxy → ASPX button → code-behind event handler. No PHP, SQL schema change or migration is required.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/05-webforms-summary" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/05-webforms-summary" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
