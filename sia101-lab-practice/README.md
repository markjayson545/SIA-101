# SIA-101 • Continue from your existing project

Practice pack for Labs 3–6, based on `markjayson545/SIA-101`, branch `master`, inspected December 10, 2026. These are example modifications, not an official exam or a replacement repository. Work from your completed lab code rather than starting another application.

## Pick a track

- [SOAP — Labs 3 and 4](SOAP/README.md)
- [REST — Labs 5 and 6](REST/README.md)

Each exercise is self-contained relative to the original lab. It has a `README.md` (what, why, where, tests), `CODE-CHANGES.md` (exact before/after source), and `changes.json` (optional automated application). Some include a complete new source file under `new-files/`.

## Start safely on Windows

1. Install Visual Studio with ASP.NET and web development, .NET Framework 4.8 targeting pack, .NET 10 SDK, SQL Server/SSMS, XAMPP and Git. Enable `soap` and `curl` in XAMPP's `php.ini`; restart Apache. The optional helper requires Python 3.9+ (`py --version`).
2. If you already have SIA-101, use that copy after saving your work. Otherwise clone the private repository with your authenticated GitHub account into `C:\xampp\htdocs`:

   ```powershell
   cd C:\xampp\htdocs
   git clone https://github.com/markjayson545/SIA-101.git
   cd SIA-101
   git status
   git switch -c practice/soap-01
   ```

3. Open the matching solution and ensure it works before making changes. Keep the practice pack separate from the project, for example `C:\Users\YourName\Downloads\sia101-lab-practice`.
4. Choose an exercise. Read the README, try the modification yourself, then compare to `CODE-CHANGES.md`. To apply all source edits instead, use the optional helper from the pack root. Do not do both (that would duplicate the edit).
5. Build and test. Database work is separate from Git: run only the SQL/migration specified by the exercise. Never run destructive resets against a database you need.

## One exercise per branch (recommended)

Create branches from the original clean baseline to avoid mixing exercises. For example, after completing SOAP 01, commit your practice edits if you want to keep them, then return to the baseline before the next exercise:

```powershell
git status
git add lab3
git commit -m "Practice SOAP 01"
git switch master
git switch -c practice/soap-02
```

If your original completed work lives on another branch, use that branch instead of `master`. Do not switch branches with unsaved work. Git branches do not isolate SQL Server databases. For schema-changing exercises, use a disposable practice database or retain the added columns/tables and use migration history consistently. Do not drop a database with real lab work in it.

## Optional exact-edit helper

From this pack's root:

```powershell
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/01-add-calculations" --check
py apply_example.py "C:\xampp\htdocs\SIA-101" "SOAP/01-add-calculations" --apply
```

`--check` never writes. `--apply` first validates every edit, then writes changed source files and creates requested new files. It refuses ambiguous/missing anchors and existing new files. It does not touch Git history, run SQL, install packages, or launch applications. Review `git diff` afterward; use the manual instructions if your version differs. This is for practice before the exam, not a tool you need to memorize.

## Testing order

Backend first (ASMX/WSDL or Swagger), then the PHP or Web Forms client, then verify the database and edge cases. The original repository's README supplies the baseline setup. The demo account in Labs 3/4/6 is `labdemo` / `LabDemo!2026` (local lab only). Do not reuse that password elsewhere.

Source: https://github.com/markjayson545/SIA-101 (private, accessible to its owner). Reference changes are proposed and not compiled or integration-tested against Windows, SQL Server, or IIS Express in this environment. The optional helper and manifests are validated locally; generated database migrations must be created and reviewed in your own project.
