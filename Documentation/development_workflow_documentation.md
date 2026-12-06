# Development Workflow Documentation

> **Status:** Draft v0.4.
> Commands to run before every push. They mirror the checks in `.github/workflows/build.yml`, so if they pass locally, they pass on GitHub.
> Related: [`overview_documentation.md`](overview_documentation.md), [`structure_documentation.md`](structure_documentation.md), [`coding_style_documentation.md`](coding_style_documentation.md), [`local_testing_documentation.md`](local_testing_documentation.md) (run the database and the site).

---

## 1. Prerequisites

| Tool | Version | Check with |
|---|---|---|
| .NET SDK | 10.x (same as CI) | `dotnet --version` |
| `dotnet-ef` (only after Entity Framework is added) | matching EF Core version | `dotnet ef --version` |

```bash
dotnet tool install --global dotnet-ef
```

All commands are run from the project root (the folder with `Startup.Lab.csproj`).

---

## 2. Pre-Push Checks

### 2.1 Restore and build (CI check: `Build`)

```bash
dotnet restore
dotnet build --no-restore --configuration Release
```

Must end with `Build succeeded`. Fix warnings as well as errors; they often point to real bugs such as possible `null` values.

### 2.2 Formatting (CI check: `Format`)

```bash
dotnet format Startup.Lab.csproj
dotnet format UnitTests/UnitTests.csproj
dotnet format Startup.Lab.csproj --verify-no-changes
dotnet format UnitTests/UnitTests.csproj --verify-no-changes
```

The first two commands fix formatting. The last two are exactly what CI runs: no output means it passed. Commit any files the first commands changed.

### 2.3 Vulnerable packages (CI check: `Vulnerable packages`)

```bash
dotnet list package --vulnerable --include-transitive
```

Passing output: `The given project 'Startup.Lab' has no vulnerable packages given the current sources.`

If a package is listed:

```bash
dotnet add package <PackageName> --version <safe-version>
```

For transitive (indirect) packages, update the direct package that depends on it, or pin the safe version with `dotnet add package`.

### 2.4 Entity Framework migrations (CI check: `EF migrations`)

Applies once Entity Framework Core is installed. Until then, CI skips this check.

After changing anything in `Models/Entities/` or `Data/`:

```bash
dotnet ef migrations add <DescriptiveName>
dotnet ef migrations has-pending-model-changes
```

The second command is exactly what CI runs. It fails if the model has changes without a migration.

Rules:
- Descriptive migration names, for example `AddBookingTable`, not `Update1`.
- Never edit or delete a migration that is already on `main`. Add a new one instead.
- Commit the generated files in `Data/Migrations/` together with the entity change.

### 2.5 Tests (CI check: `Test`)

Runs on every push, and on a pull request into `main`.

```bash
dotnet test UnitTests/UnitTests.csproj --configuration Release
```

Service tests live in `UnitTests/ServicesTest/`, one class per service (`FounderServiceTest` for `FounderService`). Repositories are replaced with substitutes, so the tests do not need PostgreSQL.

### 2.6 All checks in one command

Stops at the first failure.

```bash
dotnet restore Startup.Lab.csproj \
  && dotnet restore UnitTests/UnitTests.csproj \
  && dotnet build Startup.Lab.csproj --no-restore --configuration Release \
  && dotnet format Startup.Lab.csproj --verify-no-changes \
  && dotnet format UnitTests/UnitTests.csproj --verify-no-changes \
  && ! dotnet list Startup.Lab.csproj package --vulnerable --include-transitive | grep -q "has the following vulnerable packages" \
  && ! dotnet list UnitTests/UnitTests.csproj package --vulnerable --include-transitive | grep -q "has the following vulnerable packages" \
  && dotnet ef migrations has-pending-model-changes \
  && dotnet test UnitTests/UnitTests.csproj --configuration Release \
  && echo "All checks passed"
```

---

## 3. If a CI Check Fails

| Check | Fix |
|---|---|
| `Build` | Open the failed run in the **Actions** tab, fix the first error, re-run section 2.1. |
| `Format` | Run `dotnet format` and commit the changes. |
| `Vulnerable packages` | Find the listed package in the run log and update it (section 2.3). |
| `EF migrations` | Run `dotnet ef migrations add <Name>` and commit the migration files. |
| `Test` | Open the failed run in the **Actions** tab, fix the first failing test, re-run section 2.5. |
| `Analyze (csharp)` (CodeQL) | Open **Security and quality → Code scanning**, read the alert (for example SQL injection or XSS), fix the code. Runs only while the repository is public; skipped when private. |

Pushing new commits to the same branch re-runs the checks.

---

## Change Log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-10-18 | First version: pre-push checks, branch, commit, and pull request workflow. | Aleksandre Nadirashvili |
| 0.2 | 2026-10-18 | Removed branch, commit, and pull request sections. Kept only pre-push checks and CI fixes. | Aleksandre Nadirashvili |
| 0.3 | 2026-10-18 | Added CodeQL to the CI failure table. | Aleksandre Nadirashvili |
| 0.4 | 2026-10-24 | Project renamed from MentorBooking to Startup.Lab. | Aleksandre Nadirashvili |
| 0.5 | 2026-11-21 | Linked the local testing guide for the PostgreSQL container and the running site. | Aleksandre Nadirashvili |
| 0.6 | 2026-12-06 | Added the `Test` CI check. `dotnet test` runs `UnitTests` on every push and on a pull request into `main`. | Aleksandre Nadirashvili |
