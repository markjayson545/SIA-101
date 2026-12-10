# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab5/Controllers/MoviesController.cs`

**Before**

```csharp
    [HttpGet("{id:int}")]
```

**After**

```csharp
    [HttpGet("count")]
    public async Task<ActionResult<int>> GetMovieCount(CancellationToken cancellationToken)
    {
        return await database.Movies.CountAsync(cancellationToken);
    }

    [HttpGet("year/{year:int}")]
    public async Task<ActionResult<List<Movie>>> GetMoviesByYear(int year, CancellationToken cancellationToken)
    {
        if (year < 1 || year > 9999)
            return BadRequest("Enter a valid year.");

        return await database.Movies.AsNoTracking()
            .Where(movie => movie.ReleaseDate.Year == year)
            .OrderBy(movie => movie.Id)
            .ToListAsync(cancellationToken);
    }

    [HttpGet("{id:int}")]
```
