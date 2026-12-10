# SOAP practice • Labs 3 and 4

## Baseline setup

- Lab 3: open `lab3/Lab3.sln`; start SOAP server on `http://localhost:5003/IT4bSoapServer.asmx`.
- Lab 4: open `lab4/Lab4.sln`; run both SOAP server (5004) and Web Forms client (5104) using the solution launch profile or multiple startup projects.
- Execute `lab3/setup.sql` in SSMS or from the repository root: `sqlcmd -S localhost -E -C -b -i lab3\setup.sql`. Both labs share `BSoapDB` unless you configure a different practice database.
- PHP client: `http://localhost/SIA-101/lab3/index.php`; Web Forms: `http://localhost:5104/Default.aspx`.
- WSDL: append `?WSDL` to the service URL. Test public simple methods on the ASMX test page; for protected operations first call Login and copy the returned GUID as `tokenid`. Use the local demo credentials in the root README.

## Where to work

`Product.cs` defines fields; `DataAccess.cs` runs parameterized SQL; `IT4bSoapServer.asmx.cs` exposes methods with `[WebMethod]`; `Web.config` connects to SQL Server; `setup.sql` defines schema. `getallproducts.php` connects through SoapClient; `index.php` handles form actions. In Lab 4, the corresponding server is a separate copy under `lab4/SoapServer`; `WebFormsClient/ProductSoap.cs` is its typed proxy, `Default.aspx` is the UI and `Default.aspx.cs` is its event logic.

Flow: **PHP or Web Forms → SOAP method → DataAccess → SQL Server → SOAP response → client.**

| Exercise | Target | Skill | Difficulty |
|---|---|---|---|
| [01 Add calculations](01-add-calculations/README.md) | Lab 3 | Add public WebMethods | Beginner |
| [02 Low stock and inventory value](02-inventory-queries/README.md) | Lab 3 | Protected reads and calculation | Beginner |
| [03 Change stock directly](03-update-stock/README.md) | Lab 3 | Parameterized SQL update | Intermediate |
| [04 Add Category](04-add-category/README.md) | Lab 3 | Full-stack schema/property change | Advanced |
| [05 Add a Web Forms button](05-webforms-summary/README.md) | Lab 4 | SOAP proxy + page events | Intermediate |

Exercises are independent. The Category exercise changes the shared database, so use a practice database when possible. Always rebuild the SOAP service after changing C#.
