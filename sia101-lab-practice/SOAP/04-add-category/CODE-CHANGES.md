# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab3/setup.sql`

**Before**

```sql
        Stock int NOT NULL CHECK (Stock >= 0)
    );
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
```

**After**

```sql
        Stock int NOT NULL CHECK (Stock >= 0),
        Category nvarchar(50) NOT NULL CONSTRAINT DF_Products_Category DEFAULT N'Uncategorized'
    );
IF COL_LENGTH(N'dbo.Products', N'Category') IS NULL
    ALTER TABLE dbo.Products ADD Category nvarchar(50) NOT NULL CONSTRAINT DF_Products_Category DEFAULT N'Uncategorized';
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
```

## 2. `lab3/Product.cs`

**Before**

```csharp
        public int Stock { get; set; }
```

**After**

```csharp
        public int Stock { get; set; }
        public string Category { get; set; }
```

## 3. `lab3/DataAccess.cs`

**Before**

```csharp
SELECT ProductId, Name, Price, Stock FROM dbo.Products
```

**After**

```csharp
SELECT ProductId, Name, Price, Stock, Category FROM dbo.Products
```

## 4. `lab3/DataAccess.cs`

**Before**

```csharp
                                Stock = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
```

**After**

```csharp
                                Stock = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                Category = reader.GetString(4)
```

## 5. `lab3/DataAccess.cs`

**Before**

```csharp
INSERT dbo.Products (Name, Price, Stock) OUTPUT inserted.ProductId VALUES (@name, @price, @stock)
```

**After**

```csharp
INSERT dbo.Products (Name, Price, Stock, Category) OUTPUT inserted.ProductId VALUES (@name, @price, @stock, @category)
```

## 6. `lab3/DataAccess.cs`

**Before**

```csharp
UPDATE dbo.Products SET Name = @name, Price = @price, Stock = @stock WHERE ProductId = @id
```

**After**

```csharp
UPDATE dbo.Products SET Name = @name, Price = @price, Stock = @stock, Category = @category WHERE ProductId = @id
```

## 7. `lab3/DataAccess.cs`

**Before**

```csharp
            command.Parameters.Add("@stock", SqlDbType.Int).Value = product.Stock;
```

**After**

```csharp
            command.Parameters.Add("@stock", SqlDbType.Int).Value = product.Stock;
            command.Parameters.Add("@category", SqlDbType.NVarChar, 50).Value = product.Category;
```

## 8. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
public int AddProduct(string name, decimal price, int stock, string tokenid)
```

**After**

```csharp
public int AddProduct(string name, decimal price, int stock, string category, string tokenid)
```

## 9. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
ValidateProduct(0, name, price, stock)
```

**After**

```csharp
ValidateProduct(0, name, price, stock, category)
```

## 10. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
public void UpdateProduct(int productId, string name, decimal price, int stock, string tokenid)
```

**After**

```csharp
public void UpdateProduct(int productId, string name, decimal price, int stock, string category, string tokenid)
```

## 11. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
ValidateProduct(productId, name, price, stock)
```

**After**

```csharp
ValidateProduct(productId, name, price, stock, category)
```

## 12. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
private static Product ValidateProduct(int id, string name, decimal price, int stock)
```

**After**

```csharp
private static Product ValidateProduct(int id, string name, decimal price, int stock, string category)
```

## 13. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
            return new Product { ProductId = id, Name = name, Price = price, Stock = stock };
```

**After**

```csharp
            category = category?.Trim();
            if (string.IsNullOrWhiteSpace(category) || category.Length > 50)
                throw ClientFault("Invalid category.");

            return new Product { ProductId = id, Name = name, Price = price, Stock = stock, Category = category };
```

## 14. `lab3/index.php`

**Before**

```php
'Search text must be 50 characters or fewer.', 'Enter a product name']
```

**After**

```php
'Search text must be 50 characters or fewer.', 'Enter a product name', 'Invalid category.']
```

## 15. `lab3/index.php`

**Before**

```php
                    $args += ['name' => $_POST['name'] ?? '', 'price' => $price, 'stock' => $stock];
```

**After**

```php
                    $args += ['name' => $_POST['name'] ?? '', 'price' => $price, 'stock' => $stock,
                        'category' => $_POST['category'] ?? ''];
```

## 16. `lab3/index.php`

**Before**

```php
            <button name="action" value="save">Save</button>
```

**After**

```php
            <label>Category <input name="category" maxlength="50" value="<?= h($edit->Category ?? 'Uncategorized') ?>" required></label>
            <button name="action" value="save">Save</button>
```

## 17. `lab3/index.php`

**Before**

```php
<th>Stock</th><th>Actions</th>
```

**After**

```php
<th>Stock</th><th>Category</th><th>Actions</th>
```

## 18. `lab3/index.php`

**Before**

```php
                        <td class="actions">
```

**After**

```php
                        <td><?= h($product->Category) ?></td>
                        <td class="actions">
```

## 19. `lab3/index.php`

**Before**

```php
colspan="5">No products found.
```

**After**

```php
colspan="6">No products found.
```
