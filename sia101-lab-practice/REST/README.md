# REST practice • Labs 5 and 6

## Baseline setup

From the repository root, open `lab5/Lab5.sln` or `lab6/Lab6.sln`. Alternatively run:

```powershell
cd lab5
dotnet restore
dotnet ef database update
dotnet run --launch-profile MovieApi
```

Install `dotnet-ef` only if missing: `dotnet tool install --global dotnet-ef --version 10.0.15`. Lab 5 uses `SecBMovieContext` and port 5005; Lab 6 uses `SecBMovieContextLab6` and port 5006. In Lab 6, run the same commands inside `lab6` instead. Swagger: `/swagger`; PHP: `http://localhost/SIA-101/lab5/restapiclientdemo/index.php` or the equivalent `lab6` path. For SQL Express, `appsettings.json` uses `Server=localhost\\SQLEXPRESS` in the JSON string. Lab 6 requires login and a bearer GUID for movie operations.

## Where to work

`Movie.cs` is the stored entity; `MovieInput.cs` accepts the JSON body; `MovieContext.cs` exposes DbSets; `Controllers/MoviesController.cs` exposes CRUD and copies input through `Apply()`; `Migrations/` stores schema changes; `Program.cs` registers services and middleware; `appsettings.json` configures the database; `restapiclientdemo/api.php` sends JSON over HTTP; `index.php` handles forms. Lab 6 adds `AuthController.cs`, `UserAccount.cs`, `ApiToken.cs`, and `Authentication/TokenAuthentication.cs`.

Flow: **PHP / Swagger → HTTP endpoint → controller → EF Core → SQL Server → JSON response.**

| Exercise | Target | Skill | Difficulty |
|---|---|---|---|
| [01 Filter and sort movies](01-filter-and-sort/README.md) | Lab 5 | LINQ query + PHP filter | Beginner |
| [02 New read endpoints](02-add-endpoints/README.md) | Lab 5 | Routes, count, year filter | Beginner |
| [03 Add Rating](03-add-rating/README.md) | Lab 5 | Model + request + migration + PHP | Advanced |
| [04 New Directors API](04-directors-crud/README.md) | Lab 5 | New table and complete CRUD | Advanced |
| [05 Expire bearer tokens](05-token-expiration/README.md) | Lab 6 | Authentication handler | Intermediate |

Practice the exercises independently. The Lab 5 and Lab 6 controllers are separate copies. If you manually port a Lab 5 feature to Lab 6, preserve `[Authorize]` and the PHP token argument; apply migrations in Lab 6's database separately.
