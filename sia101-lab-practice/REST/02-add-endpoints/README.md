# REST 02 — Add count and year endpoints

**Instructor-style request:** Create one endpoint returning the total number of movies and another returning movies released in a given year.

## Work on it

Add both methods in `lab5/Controllers/MoviesController.cs`, immediately before the existing `[HttpGet("{id:int}")]` endpoint. `[HttpGet("count")]` defines a new static route; `[HttpGet("year/{year:int}")]` defines a route parameter constrained to integers. `CountAsync()` translates to a database count. `Where(movie => movie.ReleaseDate.Year == year)` filters the stored dates. The `id:int` constraint on the existing by-ID route prevents `count` from being interpreted as an ID.

## Test in Swagger

| Request | Expected |
|---|---|
| GET /api/Movies/count | 200, integer count of all movies |
| GET /api/Movies/year/2014 | 200, matching list (possibly empty) |
| GET /api/Movies/year/0 | 400, invalid year |
| GET /api/Movies/year/abc | 404, route does not match |
| GET /api/Movies/1 | Original by-ID behavior |

If you want to call it from PHP, the existing Lab 5 `api()` helper can be used directly: The count endpoint's scalar JSON response is not suitable for that helper because it returns arrays only. For the year route, use `$movies = api('GET', '/api/Movies/year/2014');`. To use the count with the existing helper, return an object such as `new { count = ... }` from a different implementation or update the helper's return contract consistently. This example is API-only and tested through Swagger.

**Remember:** New endpoint, existing table → controller only. No migration.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/02-add-endpoints" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/02-add-endpoints" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
