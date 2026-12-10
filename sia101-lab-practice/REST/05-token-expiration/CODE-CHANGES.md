# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab6/Authentication/TokenAuthentication.cs`

**Before**

```csharp
        var active = await database.Tokens.AnyAsync(token => token.TokenId == tokenId && token.Status == ApiToken.LoggedIn,
            Context.RequestAborted);
```

**After**

```csharp
        var cutoff = DateTime.UtcNow.AddMinutes(-30);
        var active = await database.Tokens.AnyAsync(token => token.TokenId == tokenId &&
            token.Status == ApiToken.LoggedIn && token.CreatedAt >= cutoff,
            Context.RequestAborted);
```
