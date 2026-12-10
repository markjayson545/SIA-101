# REST 03 — Add a Rating field end to end

**Instructor-style request:** Store a rating from 0 to 10 for each movie. Make it required when creating or updating a movie, and show it in the PHP inventory.

## Work on it

1. `lab5/Movie.cs`: add a `double Rating` property. The range annotation documents the valid range, but it does not by itself enforce a SQL check constraint.
2. `MovieInput.cs`: add nullable double Rating with `[Required, Range(0,10)]`. Nullable input distinguishes a missing rating from an intentional zero. `[ApiController]` rejects missing/out-of-range inputs before the action runs.
3. `MoviesController.cs`: add the assignment in the shared `Apply()` method so POST and PUT both save Rating. Existing `MovieContext` already has Movies, so no new DbSet is required.
4. `restapiclientdemo/index.php`: add rating input, validate PHP input, include rating in `$data`, add table header/cell and adjust colspan. Update `api.php`'s validation message.
5. Inside `lab5`, generate and apply a migration (after making the above source edits):

   ```powershell
   dotnet build
   dotnet ef migrations add AddMovieRating
   dotnet ef database update
   ```

Review the generated migration: existing rows normally get a default numeric value of 0 from the new non-nullable column. Do not create another migration of the same name if it already exists. Use a practice database to avoid altering a baseline needed later.

## Test in Swagger

```json
{
  "title": "Interstellar",
  "genre": "Science Fiction",
  "releaseDate": "2014-11-07",
  "rating": 8.7
}
```

POST /api/Movies should return 201 including rating; GET should show it; PUT on the returned ID with rating=9 should return 204. Missing rating, rating=null, rating=11 or rating=-1 should return 400. Rating=0 should be accepted. Verify in SQL Server:

```sql
SELECT Id, Title, Rating FROM dbo.Movies;
```

Open the PHP page, create/edit a movie, and check the new column. If the column is missing, verify the migration was applied to the database named in `appsettings.json`.

**Remember:** Model → input model → shared mapping → migration → client JSON and UI. A property change alone does not update the database.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/03-add-rating" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/03-add-rating" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
