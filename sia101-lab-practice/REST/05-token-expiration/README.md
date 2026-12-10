# REST 05 — Expire tokens after 30 minutes

**Instructor-style request:** Reject bearer tokens 30 minutes after login, even if their stored status is still Logged In.

## Work on it

Open `lab6/Authentication/TokenAuthentication.cs`. Replace the existing `AnyAsync` token check with the new version in CODE-CHANGES. It requires a matching GUID, Logged In status, and a CreatedAt timestamp at or after the UTC cutoff. Existing `CreatedAt` is already stored, so no new migration is needed. All `[Authorize]` endpoints use this handler; do not remove that attribute or alter login behavior.

This is absolute expiration, not sliding expiration. It does not change the stored status to Logged Out; it makes old tokens fail authentication. A new login generates a new GUID. Existing logout still revokes active tokens.

## Test without waiting 30 minutes

1. Start Lab 6; use Swagger at `http://localhost:5006/swagger`.
2. POST `/api/auth/login` with local demo username and password. Copy the actual token into Authorize. GET `/api/Movies` should return 200.
3. In SSMS, use the **Lab 6 practice database only**. Substitute your actual token below; do not run a broad update.

   ```sql
   USE SecBMovieContextLab6;
   DECLARE @token uniqueidentifier = 'REPLACE-WITH-YOUR-RETURNED-GUID';
   UPDATE dbo.Tokens
   SET CreatedAt = DATEADD(MINUTE, -31, SYSUTCDATETIME())
   WHERE TokenId = @token;
   ```

   Replace the quoted placeholder with a valid GUID before executing; adjust the database name if configured differently.
4. Retry GET with the same token: expect 401 Unauthorized. Login again and use the new GUID: expect 200. Call POST `/api/auth/logout`; expect 204; retry GET using that revoked GUID: expect 401.

**Remember:** The header carries the token, the authentication handler checks it, and `[Authorize]` enforces successful authentication. This repository uses opaque GUIDs, not JWTs.

## Apply the reference changes (optional)

From the practice-pack root, run:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/05-token-expiration" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "REST/05-token-expiration" --apply
```

Use the actual location of your practice repository. The helper checks exact source anchors first and will refuse mismatched files. It does not run SQL, migrations, or start servers. Follow the manual setup and testing steps above after applying.

## Exact code changes

`changes.json` is the machine-readable manifest. `CODE-CHANGES.md` shows each insertion/replacement in order. These are **edits to the existing project**, not standalone projects.
