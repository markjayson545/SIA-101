# SOAP 01 — Add calculation methods

**Instructor-style request:** Add a method to calculate rectangle area and another to convert Fahrenheit to Celsius. No database access or login is needed.

## Work on it

Open `lab3/IT4bSoapServer.asmx.cs`. Inside the existing `IT4bSoapServer` class, after `ComputeProduct` and before `Login`, add both methods from `CODE-CHANGES.md`. Do not create a second class. `[WebMethod]` exposes the methods; their arguments become SOAP parameters; the return value becomes a result element. `ClientFault()` is an existing helper for returning a SOAP fault to the caller. The calculations are deliberately public like the existing HelloWorld method.

Build Lab 3 and start IIS Express. Visit `http://localhost:5003/IT4bSoapServer.asmx`, choose a new method, and enter its arguments. If the ASMX test form is unavailable, use a SOAP client or the new PHP sample below.

## Test cases

| Method | Input | Expected |
|---|---|---|
| RectangleArea | width=5, height=4 | 20 |
| RectangleArea | width=-1, height=4 | SOAP fault |
| FahrenheitToCelsius | fahrenheit=212 | 100 |
| FahrenheitToCelsius | fahrenheit=32 | 0 |

The optional standalone `calculation-demo.php` uses the existing `productSoap()` helper. Open `http://localhost/SIA-101/lab3/calculation-demo.php`. You can also manually create it by copying the supplied new file. This is separate from the inventory UI.

**Remember:** For a calculation without storage, no SQL, model or migration is needed.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/01-add-calculations" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/01-add-calculations" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
