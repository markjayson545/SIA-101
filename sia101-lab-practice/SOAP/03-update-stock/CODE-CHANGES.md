# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab3/DataAccess.cs`

**Before**

```csharp
        public bool DeleteProduct(Guid token, int id)
```

**After**

```csharp
        public bool UpdateStock(Guid token, int id, int stock)
        {
            return WithToken(token,
                "UPDATE dbo.Products SET Stock = @stock WHERE ProductId = @id", command =>
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    command.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
                    return command.ExecuteNonQuery() == 1;
                });
        }

        public bool DeleteProduct(Guid token, int id)
```

## 2. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
        [WebMethod]
        public string Login(string username, string password)
```

**After**

```csharp
        [WebMethod]
        public void UpdateStock(int productId, int stock, string tokenid)
        {
            if (productId <= 0 || stock < 0)
                throw ClientFault("Invalid product ID or stock.");

            if (!dataAccess.UpdateStock(ParseToken(tokenid), productId, stock))
                throw ClientFault("Product not found.");
        }

        [WebMethod]
        public string Login(string username, string password)
```
