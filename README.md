# SIA-101 Labs 3–6

Work in this order: **Lab 3 → Lab 4 → Lab 5 → Lab 6**. Follow one example from start to finish before moving to the next lab.

| Lab | Visual Studio solution | Run locally | SQL Server database |
| --- | --- | --- | --- |
| 3 · Product inventory with SOAP and PHP | [Lab3.sln](lab3/Lab3.sln) | [PHP inventory](http://localhost/SIA-101/lab3/index.php) · [SOAP contract](http://localhost:5003/IT4bSoapServer.asmx?WSDL) | `BSoapDB` |
| 4 · Same product service, new Web Forms client | [Lab4.sln](lab4/Lab4.sln) | [Web Forms inventory](http://localhost:5104/Default.aspx) · [SOAP contract](http://localhost:5004/IT4bSoapServer.asmx?WSDL) | `BSoapDB` |
| 5 · Movie inventory with REST and PHP | [Lab5.sln](lab5/Lab5.sln) | [PHP movies](http://localhost/SIA-101/lab5/restapiclientdemo/index.php) · [Swagger](http://localhost:5005/swagger) | `SecBMovieContext` |
| 6 · Same movie API, now with sign-in | [Lab6.sln](lab6/Lab6.sln) | [PHP movies](http://localhost/SIA-101/lab6/restapiclientdemo/index.php) · [Swagger](http://localhost:5006/swagger) | `SecBMovieContextLab6` |

## Before you start

1. Install Visual Studio with **ASP.NET and web development**. Labs 3–4 use IIS Express and the **.NET Framework 4.8 targeting pack**. Labs 5–6 use **.NET 10**.
2. Start SQL Server. This project uses `localhost` with Windows authentication. For SQL Server Express, replace the server name with `localhost\SQLEXPRESS` in `Web.config` or `localhost\\SQLEXPRESS` in `appsettings.json`.
3. Put `SIA-101` under XAMPP's `htdocs` directory. Enable these extensions in `C:\xampp\php\php.ini` and restart Apache:

   ```ini
   extension=soap
   extension=curl
   ```

4. Open the matching `.sln` in Visual Studio, select **Build Solution**, then start the required project or launch profile. Visual Studio runs the C# apps; XAMPP serves the PHP pages.

Use **`labdemo` / `LabDemo!2026`** for Labs 3, 4, and 6. The database setup provisions that local demo account. Lab 5 has no login.

## Lab 3 — Build a product inventory with SOAP and PHP

**Goal:** Sign in, add a product named **USB Cable**, then find it, edit it, and delete it. This follows the same data through **PHP → SOAP service → SQL Server**.

### Set up the database and service

Run [setup.sql](lab3/setup.sql) in SSMS or run this from the repository root:

```powershell
sqlcmd -S localhost -E -C -b -i lab3\setup.sql
```

The script creates `Products`, `Users`, and `Tokens`, adds the `Users.DateCreated` column missing from the starter SQL if needed, and inserts the demo account with a salted password hash. [Web.config](lab3/Web.config) gives the service its `ProductDB` connection string.

To recreate the C# project manually, create an **ASP.NET Web Application (.NET Framework)** targeting 4.8. Keep the supplied `Product`, `User`, and `Token` models. Add the [.asmx host file](lab3/IT4bSoapServer.asmx), its [service class](lab3/IT4bSoapServer.asmx.cs), and [DataAccess.cs](lab3/DataAccess.cs). The `.asmx` file connects the web URL to the C# class:

```aspx
<%@ WebService Language="C#" CodeBehind="IT4bSoapServer.asmx.cs" Class="IT4BSoapServer.IT4bSoapServer" %>
```

### Example: Add the product

When you sign in, the service looks up the user, verifies the password hash, and inserts a token with status `Logged In`. [The PHP page](lab3/index.php) keeps the returned GUID in its server-side session. Its [SOAP helper](lab3/getallproducts.php) loads the WSDL, which describes the operations and their parameters.

When you click **Save**, PHP lets the ID decide whether to create or edit. The shared arguments already contain the product fields and the session token:

```php
if ($args['productId'] === 0) {
    unset($args['productId']);
    productSoap()->AddProduct($args);
} else {
    productSoap()->UpdateProduct($args);
}
```

On the C# side, `[WebMethod]` makes `AddProduct` callable over SOAP. The method parses the token, validates the name, price, and stock, then passes a `Product` to the SQL layer:

```csharp
[WebMethod]
public int AddProduct(string name, decimal price, int stock, string tokenid)
{
    return dataAccess.AddProduct(ParseToken(tokenid), ValidateProduct(0, name, price, stock));
}
```

In [DataAccess.cs](lab3/DataAccess.cs), the database operation uses placeholders for the form values. `WithToken` checks that the GUID is active in the same transaction as the insert. `OUTPUT inserted.ProductId` returns the new ID assigned by SQL Server:

```csharp
public int AddProduct(Guid token, Product product)
{
    return WithToken(token,
        "INSERT dbo.Products (Name, Price, Stock) OUTPUT inserted.ProductId VALUES (@name, @price, @stock)", command =>
        {
            SetProductFields(command, product);
            return (int)command.ExecuteScalar();
        });
}
```

### Find, change, and remove it

- **Search** submits a name to `SearchProducts`. An empty search uses `GetAllProducts`; both use the same SQL read path.
- **Edit → Save** sends the existing ID to `UpdateProduct`. **Delete** sends that ID to `DeleteProduct`. Both operations check whether a row matched.
- **Log out** calls the SOAP service to mark the current GUID `Logged Out`, then clears the local session. The same token can no longer read or change products.

Start `SoapServer` on port `5003`, open the PHP page, and try the steps above. Inspect `dbo.Products` in SSMS after adding, editing, and deleting the cable. Inspect `dbo.Tokens` after logout. [products.css](lab3/products.css) styles the shared inventory layout.

## Lab 4 — Use Web Forms with the same SOAP service

**Goal:** Perform the same **USB Cable** workflow through an `.aspx` page. The database and SOAP methods stay the same.

Copy the completed Lab 3 server into [`lab4/SoapServer`](lab4/SoapServer). Set the copied project's URL to port `5004` and keep its database as `BSoapDB`. Create a .NET Framework 4.8 Web Forms project alongside it, using port `5104`. The [client configuration](lab4/WebFormsClient/Web.config) points to the copied `.asmx` endpoint.

### Example: Look up a product from the Web Forms page

[ProductSoap.cs](lab4/WebFormsClient/ProductSoap.cs) is the C# equivalent of the PHP SOAP helper. The attribute matches the WSDL's operation, and the proxy turns the reply into `Product[]` for the page:

```csharp
[SoapDocumentMethod(Contract + "SearchProducts", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
public Product[] SearchProducts(string name, string tokenid) =>
    (Product[])Invoke(nameof(SearchProducts), new object[] { name, tokenid })[0];
```

[Default.aspx.cs](lab4/WebFormsClient/Default.aspx.cs) reads the search term from Web Forms view state and the GUID from ASP.NET session. The search handler saves the filter; the page calls this method when it refreshes the table:

```csharp
private Product[] ReadProducts(ProductSoap soap)
{
    var query = ViewState["query"] as string;
    return (string.IsNullOrEmpty(query) ? soap.GetAllProducts(Token) : soap.SearchProducts(query, Token)) ?? Array.Empty<Product>();
}
```

[Default.aspx](lab4/WebFormsClient/Default.aspx) repeats its row template for each returned product. In the excerpt below, the edit link carries the current row's ID to `RowCommand`; the delete button uses the same pattern. `<%#: ... %>` HTML-encodes the displayed data.

```aspx
<asp:Repeater ID="Rows" runat="server" OnItemCommand="RowCommand">
    <ItemTemplate>
        <tr>
            <td><%#: Eval("ProductId") %></td>
            <td><%#: Eval("Name") %></td>
            <td>
                <asp:LinkButton runat="server" Text="Edit" CommandName="Edit"
                    CommandArgument='<%# Eval("ProductId") %>' />
            </td>
        </tr>
    </ItemTemplate>
</asp:Repeater>
```

The page class also handles sign-in and logout, validates price and stock before saving, and calls the matching proxy methods for create, update, and delete. The copied stylesheet adds styling for the submit inputs generated by Web Forms.

Start the **Lab 4 SOAP and Web Forms** [launch profile](lab4/Lab4.slnLaunch). If it isn't listed, set `SoapServer` and `WebFormsClient` as multiple startup projects. Open `Default.aspx`, sign in, and repeat the Lab 3 inventory test. Both clients should see changes written to `BSoapDB`.

## Lab 5 — Build a movie inventory with REST and PHP

**Goal:** Add **Arrival** through Swagger, then find and edit the same movie through PHP. The data now travels as **JSON over HTTP**, and **EF Core** writes it to SQL Server.

Create an **ASP.NET Core Web API** project targeting .NET 10 if rebuilding manually. Bring in the provided [Movie](lab5/Movie.cs), [MovieContext](lab5/MovieContext.cs), and [Program](lab5/Program.cs). Install the EF Core SQL Server, EF Core Design, and Swashbuckle packages from [MovieApi.csproj](lab5/MovieApi.csproj). The startup registers the database context, controllers, and development Swagger UI. [MovieInput.cs](lab5/MovieInput.cs) defines the validated input fields; SQL Server, rather than the request, assigns the ID.

From the repository root, run the following. Install `dotnet-ef` only once. If starting from the original materials without the generated migration, first run `dotnet ef migrations add CreateMovies` inside `lab5`.

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
Set-Location .\lab5
dotnet ef database update
```

### Example: Create and find Arrival

Start the `MovieApi` launch profile on port `5005`. In Swagger, open `POST /api/Movies` and enter:

```json
{
  "title": "Arrival",
  "genre": "Science fiction",
  "releaseDate": "2016-11-11"
}
```

The [movies controller](lab5/Controllers/MoviesController.cs) copies those fields into a movie, saves it through EF Core, then returns `201 Created` with a `Location` URL for the new ID:

```csharp
[HttpPost]
public async Task<ActionResult<Movie>> Create(MovieInput input, CancellationToken cancellationToken)
{
    if (input.ReleaseDate == DateTime.MinValue)
        return BadRequest("Enter a release date.");

    var movie = new Movie();
    Apply(input, movie);
    database.Movies.Add(movie);
    await database.SaveChangesAsync(cancellationToken);
    return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
}
```

Try these operations on the new record. Substitute the returned ID for `<id>`:

```http
GET /api/Movies
GET /api/Movies?title=Arrival
GET /api/Movies/<id>
PUT /api/Movies/<id>
DELETE /api/Movies/<id>
```

Send the movie JSON again with the changed fields for `PUT`. Successful edits and deletes return `204`; looking up a deleted or unknown ID returns `404`.

### Send the same requests from PHP

The starter had separate cURL files and conflicting hard-coded ports. [api.php](lab5/restapiclientdemo/api.php) now manages the API URL, verb, JSON, and errors in one place. [index.php](lab5/restapiclientdemo/index.php) calls that helper for each action. For example, the movie editor sends the same payload to either the collection or an existing ID:

```php
$data = ['title' => $_POST['title'] ?? '', 'genre' => $_POST['genre'] ?? '',
    'releaseDate' => $_POST['releaseDate'] ?? ''];
api($id > 0 ? 'PUT' : 'POST', $id > 0 ? '/api/Movies/' . $id : '/api/Movies', $data);
```

Open the PHP client and search for `Arrival`. **Edit** first calls the by-ID `GET` to fill the form; **Save** then sends `PUT`. Confirm the updated record in `dbo.Movies`. The reused Bootstrap stylesheet handles the forms and table without the starter's browser-side AJAX calls.

## Lab 6 — Add authentication to the copied movie API

**Goal:** Open the movies inventory only after signing in, then prove that logout invalidates the same GUID.

Copy the finished Lab 5 API, initial migration, and PHP client into `lab6`. Keep the movie routes and fields. Set the [connection string](lab6/appsettings.json) to `SecBMovieContextLab6` and the [launch profile](lab6/Properties/launchSettings.json) to port `5006`. The copy can now evolve without changing Lab 5.

### Add users and tokens

[MovieContext.cs](lab6/MovieContext.cs) adds two EF Core tables:

```csharp
public DbSet<UserAccount> Users { get; set; } = null!;
public DbSet<ApiToken> Tokens { get; set; } = null!;
```

[UserAccount.cs](lab6/UserAccount.cs) stores unique usernames and password hashes. [ApiToken.cs](lab6/ApiToken.cs) associates each GUID with its owner, status, and timestamps. The [new migration](lab6/Migrations/20261208075538_AddUsersAndTokens.cs) creates those tables and seeds the demo user without altering the existing `Movies` table.

From the repository root:

```powershell
Set-Location .\lab6
dotnet ef database update
```

For a manual rebuild from your Lab 5 copy, run `dotnet ef migrations add AddUsersAndTokens` before applying the update.

### Example: Sign in and reuse the GUID

In [AuthController.cs](lab6/Controllers/AuthController.cs), login reads the account and verifies its stored hash before inserting a new token:

```csharp
[HttpPost("login")]
public async Task<ActionResult<LoginResult>> Login(LoginRequest input, CancellationToken cancellationToken)
{
    var username = input.Username.Trim();
    var user = await database.Users.AsNoTracking().SingleOrDefaultAsync(item => item.Username == username, cancellationToken);
    if (user is null || passwords.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        return Unauthorized();

    var token = new ApiToken { TokenId = Guid.NewGuid(), UserId = user.UserId, CreatedAt = DateTime.UtcNow };
    database.Tokens.Add(token);
    await database.SaveChangesAsync(cancellationToken);
    return new LoginResult(token.TokenId, user.Username);
}
```

[Program.cs](lab6/Program.cs) registers bearer authentication and runs it before authorization. `[Authorize]` on the [movies controller](lab6/Controllers/MoviesController.cs) applies to the whole controller, including search and lookup. The [token handler](lab6/Authentication/TokenAuthentication.cs) first parses the GUID from the header, then checks the database:

```csharp
var active = await database.Tokens.AnyAsync(token => token.TokenId == tokenId && token.Status == ApiToken.LoggedIn,
    Context.RequestAborted);
if (!active)
    return AuthenticateResult.Fail("Inactive bearer token.");
```

[The Swagger filter](lab6/Authentication/TokenSecurityOperation.cs) marks protected operations so **Authorize** can attach the header. The [PHP page](lab6/restapiclientdemo/index.php) stores the GUID in its server-side session and shows the movie forms after sign-in. The [PHP request helper](lab6/restapiclientdemo/api.php) attaches that GUID whenever it calls a protected endpoint:

```php
$headers = ['Accept: application/json'];
if ($token !== null) {
    $headers[] = 'Authorization: Bearer ' . $token;
}
```

### Prove that logout works

1. In Swagger, run `GET /api/Movies` before authenticating. Expect `401 Unauthorized`.
2. Run `POST /api/auth/login` with the following body. Copy the returned GUID into Swagger's **Authorize** field:

   ```json
   {
     "username": "labdemo",
     "password": "LabDemo!2026"
   }
   ```

3. Retry `GET /api/Movies` and perform a CRUD operation. The GUID is sent as `Authorization: Bearer <guid>`.
4. Run `POST /api/auth/logout`. It sets that token's status to `Logged Out` and records `RevokedAt`. Retry the GET without changing Swagger's token. The same GUID now returns `401`.
5. Repeat sign-in, movie CRUD, and logout through PHP. After logout, you should see the sign-in form again.

## Troubleshooting

- **PHP reports `Class "SoapClient" not found`:** enable `extension=soap` in XAMPP's active `php.ini` and restart Apache. For a standalone local check, run `C:\xampp\php\php.exe -d extension=soap -S localhost:8083 -t lab3` from the repository root and open `http://localhost:8083/index.php`.
- **PHP cannot reach the API:** confirm the matching C# project is running at the expected port. Overrides: `LAB3_SOAP_WSDL`, `LAB5_API_URL`, or `LAB6_API_URL`. The Lab 4 client reads `ProductSoapUrl` from `Web.config`.
- **SQL Server reports a missing table:** apply the matching SQL setup script or EF migration, and verify the connection points to the right database.

<details>
<summary>IIS Express reports <code>redirection.config</code> or <code>The data is invalid</code></summary>

If your Documents folder is redirected to OneDrive, make its `IISExpress\config` directory available offline. Alternatively, build the solution first and run this from the repository root to use a local IIS Express configuration. For Lab 4, use `lab4\SoapServer`/`5004` in one terminal and `lab4\WebFormsClient`/`5104` in another.

```powershell
$project = 'lab3'
$port = 5003
$iis = 'C:\Program Files\IIS Express'
$localHome = Join-Path $env:LOCALAPPDATA "SIA101-IIS-$port"
$config = Join-Path $localHome 'config'
New-Item -ItemType Directory -Force $config | Out-Null
Copy-Item "$iis\config\templates\PersonalWebServer\*.config" $config -Force
$appHost = Join-Path $config 'applicationhost.config'
$xml = [xml](Get-Content $appHost -Raw)
$site = $xml.configuration.'system.applicationHost'.sites.site
$site.application.virtualDirectory.physicalPath = (Resolve-Path $project).Path
$site.bindings.binding.bindingInformation = ":${port}:localhost"
$xml.Save($appHost)
& "$iis\iisexpress.exe" "/userhome:$localHome" "/config:$appHost" /site:WebSite1 /systray:false
```

</details>
