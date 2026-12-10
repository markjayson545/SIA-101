# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab5/Controllers/MoviesController.cs`

**Before**

```csharp
    [HttpGet]
    public async Task<ActionResult<List<Movie>>> GetMovies([FromQuery] string? title, CancellationToken cancellationToken)
    {
        var movies = database.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(title))
            movies = movies.Where(movie => movie.Title.Contains(title.Trim()));

        return await movies.OrderBy(movie => movie.Id).ToListAsync(cancellationToken);
    }
```

**After**

```csharp
    [HttpGet]
    public async Task<ActionResult<List<Movie>>> GetMovies(
        [FromQuery] string? title, [FromQuery] string? genre,
        [FromQuery] string? sort, CancellationToken cancellationToken)
    {
        var movies = database.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(title))
            movies = movies.Where(movie => movie.Title.Contains(title.Trim()));
        if (!string.IsNullOrWhiteSpace(genre))
            movies = movies.Where(movie => movie.Genre.Contains(genre.Trim()));

        var ordered = sort == "newest"
            ? movies.OrderByDescending(movie => movie.ReleaseDate).ThenBy(movie => movie.Id)
            : movies.OrderBy(movie => movie.Id);
        return await ordered.ToListAsync(cancellationToken);
    }
```

## 2. `lab5/restapiclientdemo/index.php`

**Before**

```php
$id = (int) ($_GET['edit'] ?? 0);
```

**After**

```php
$genre = trim((string) ($_GET['genre'] ?? ''));
$sort = ($_GET['sort'] ?? '') === 'newest' ? 'newest' : '';
$id = (int) ($_GET['edit'] ?? 0);
```

## 3. `lab5/restapiclientdemo/index.php`

**Before**

```php
    $movies = api('GET', '/api/Movies' . ($query === '' ? '' : '?' . http_build_query(['title' => $query])));
```

**After**

```php
    $movies = api('GET', '/api/Movies?' . http_build_query(['title' => $query, 'genre' => $genre, 'sort' => $sort]));
```

## 4. `lab5/restapiclientdemo/index.php`

**Before**

```php
        <div class="col-auto"><button class="btn btn-primary">Search</button></div>
```

**After**

```php
        <label class="col-md-3">Genre <input name="genre" class="form-control" value="<?= h($genre) ?>"></label>
        <label class="col-md-3">Sort
            <select name="sort" class="form-select">
                <option value="" <?= $sort === '' ? 'selected' : '' ?>>Default</option>
                <option value="newest" <?= $sort === 'newest' ? 'selected' : '' ?>>Newest first</option>
            </select>
        </label>
        <div class="col-auto"><button class="btn btn-primary">Search</button></div>
```

## 5. `lab5/restapiclientdemo/index.php`

**Before**

```php
&amp;q=<?= h(rawurlencode($query)) ?>
```

**After**

```php
&amp;q=<?= h(rawurlencode($query)) ?>&amp;genre=<?= h(rawurlencode($genre)) ?>&amp;sort=<?= h(rawurlencode($sort)) ?>
```
