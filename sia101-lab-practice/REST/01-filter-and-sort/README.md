# REST 01 — Add genre filtering and sorting

**Instructor-style request:** Extend the movie list to filter by genre and optionally sort newest release date first. Keep the existing title search.

## Work on it

Replace the GET collection method in `lab5/Controllers/MoviesController.cs` with the version in CODE-CHANGES. `[FromQuery]` reads URL parameters; `Where` adds a condition without executing the query; `OrderByDescending` sorts latest release dates first; `ThenBy` gives deterministic order when dates match; `ToListAsync` executes the final query. Do not add a second identical `[HttpGet]` because the route would be ambiguous.

In `lab5/restapiclientdemo/index.php`, read genre/sort from `$_GET`, pass them with `http_build_query()`, add form controls, and preserve filters in the Edit link. No model or migration changes because Genre and ReleaseDate already exist.

## Test

Start Lab 5 and create movies with distinct genres and release dates in Swagger. Try:

```http
GET /api/Movies?genre=Action
GET /api/Movies?title=Avengers&genre=Action
GET /api/Movies?genre=Action&sort=newest
GET /api/Movies?genre=nonexistent
```

Expect 200 and matching movies (empty array for no match). Unknown sort values fall back to ID order. Open the PHP inventory, choose Genre and Newest first, and click Search. Edit a returned item; the filter should remain in the edit URL. Existing title search still works. After Save the original redirect clears the search, as it did before.

**Remember:** Existing fields → change the query and client parameters; no migration needed.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/01-filter-and-sort" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/01-filter-and-sort" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
