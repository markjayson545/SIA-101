# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab5/Movie.cs`

**Before**

```csharp
        public DateTime ReleaseDate { get; set; }
```

**After**

```csharp
        public DateTime ReleaseDate { get; set; }

        [Range(0, 10)]
        public double Rating { get; set; }
```

## 2. `lab5/MovieInput.cs`

**Before**

```csharp
    [Required, DataType(DataType.Date)] DateTime ReleaseDate);
```

**After**

```csharp
    [Required, DataType(DataType.Date)] DateTime ReleaseDate,
    [Required, Range(0, 10)] double? Rating);
```

## 3. `lab5/Controllers/MoviesController.cs`

**Before**

```csharp
        movie.ReleaseDate = input.ReleaseDate.Date;
```

**After**

```csharp
        movie.ReleaseDate = input.ReleaseDate.Date;
        movie.Rating = input.Rating!.Value;
```

## 4. `lab5/restapiclientdemo/index.php`

**Before**

```php
            api($id > 0 ? 'PUT' : 'POST',
```

**After**

```php
            $rating = filter_var($_POST['rating'] ?? null, FILTER_VALIDATE_FLOAT);
            if ($rating === false || $rating < 0 || $rating > 10) {
                throw new RuntimeException('Enter a rating from 0 to 10.');
            }
            $data['rating'] = $rating;
            api($id > 0 ? 'PUT' : 'POST',
```

## 5. `lab5/restapiclientdemo/index.php`

**Before**

```php
        <div class="col-auto"><button name="action" value="save" class="btn btn-primary">Save</button></div>
```

**After**

```php
        <label class="col-md-3">Rating <input name="rating" type="number" min="0" max="10" step="0.1" class="form-control" value="<?= h($editor['rating'] ?? '') ?>" required></label>
        <div class="col-auto"><button name="action" value="save" class="btn btn-primary">Save</button></div>
```

## 6. `lab5/restapiclientdemo/index.php`

**Before**

```php
<th>Release date</th><th>Actions</th>
```

**After**

```php
<th>Release date</th><th>Rating</th><th>Actions</th>
```

## 7. `lab5/restapiclientdemo/index.php`

**Before**

```php
                    <td>
                        <a href="?edit=
```

**After**

```php
                    <td><?= h($movie['rating']) ?></td>
                    <td>
                        <a href="?edit=
```

## 8. `lab5/restapiclientdemo/index.php`

**Before**

```php
colspan="5">No movies found.
```

**After**

```php
colspan="6">No movies found.
```

## 9. `lab5/restapiclientdemo/api.php`

**Before**

```php
400 => 'Check the title, genre, and release date.',
```

**After**

```php
400 => 'Check the title, genre, release date, and rating.',
```
