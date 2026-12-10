# Exam quick reference

| Instructor asks | SOAP | REST |
|---|---|---|
| New calculation | `[WebMethod]` in ASMX class | `[HttpGet("name")]` in controller |
| Filter by existing field | SQL WHERE or existing protected read + FindAll | LINQ Where, query parameters |
| Change stored field | ALTER TABLE → model → SQL mapping and parameters → method → client | Entity → request model → Apply → migration → client |
| New table | CREATE TABLE, model, DataAccess, WebMethods | Entity, DbSet, controller, migration |
| Change authentication | Login/Logout, WithToken | AuthController, TokenAuthentication |
| Add button | PHP form or ASPX + code-behind + proxy | PHP form and api() |

## Baseline addresses

| Lab | Backend | Client | Database |
|---|---|---|---|
| 3 | `http://localhost:5003/IT4bSoapServer.asmx?WSDL` | `http://localhost/SIA-101/lab3/index.php` | BSoapDB |
| 4 | `http://localhost:5004/IT4bSoapServer.asmx?WSDL` | `http://localhost:5104/Default.aspx` | BSoapDB |
| 5 | `http://localhost:5005/swagger` | `http://localhost/SIA-101/lab5/restapiclientdemo/index.php` | SecBMovieContext |
| 6 | `http://localhost:5006/swagger` | `http://localhost/SIA-101/lab6/restapiclientdemo/index.php` | SecBMovieContextLab6 |

## Troubleshooting

- C# compile error: check placement inside existing class, matching signatures and namespaces.
- SOAP missing method: rebuild server; refresh WSDL; update typed proxy or PHP parameter names.
- REST 404/405: route and HTTP verb; 400: request validation; 401: token; 201: created; 204: successful update/delete.
- SQL invalid column/table: confirm SQL or migration applied to correct database. Check connection string in Web.config or appsettings.json.
- PHP cannot reach backend: verify server is running on correct port; extensions enabled; PHP helper URL matches server.
- Don't edit generated `bin`, `obj`, `.vs`, or hand-edit migrations when you can generate a new migration.

## Practice without reading the answers

1. Choose a task from a track README and write the file changes yourself.
2. Compile, test the happy path and an invalid input.
3. Compare with CODE-CHANGES.md. Be ready to explain every changed file.
4. For field additions, test create, read, update and the existing features. For authentication, test valid, missing and revoked tokens.
