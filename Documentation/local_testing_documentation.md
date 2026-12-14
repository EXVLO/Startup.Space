# Local Testing Documentation

> **Status:** Draft v0.4.
> How to run the site on your machine and try the pages that exist. Pre-push checks stay in [`development_workflow_documentation.md`](development_workflow_documentation.md).
> Related: [`structure_documentation.md`](structure_documentation.md), [`overview_documentation.md`](overview_documentation.md).

---

Commands are run from the project root (the folder with `Startup.Lab.csproj`). You need Docker and the .NET SDK.

The app reads the database from `appsettings.Development.json` when you start it with `dotnet run`. That file points at PostgreSQL on `localhost`, port `5432`, database `startup_lab`, user `postgres`, password `postgres`.

## 1. Start the database

Create the container once:

```bash
docker run -d --name startup-lab-postgres \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=startup_lab \
  -p 5432:5432 \
  postgres:16
```

After a reboot, or when the container is stopped, start the same one again:

```bash
docker start startup-lab-postgres
```

Check that it accepts connections:

```bash
docker exec startup-lab-postgres pg_isready -U postgres
```

The expected line is `/var/run/postgresql:5432 - accepting connections`.

If Register or Login fails with `Failed to connect to 127.0.0.1:5432` and `Connection refused`, the container is not running. Start it with the command above. The site process can stay running. Submit the form again.

## 2. Apply migrations

Run this the first time, and again after a new migration is added:

```bash
dotnet ef database update
```

Install the tool first if the command is missing: `dotnet tool install --global dotnet-ef`.

## 3. Run the site

```bash
dotnet run
```

Open `http://localhost:5226`. `dotnet run` uses the Development settings, including the connection string. Starting the app without that environment leaves the connection string empty and registration fails before it can reach PostgreSQL.

## 4. Uploaded files

Cover photos and documents are saved in `App_Data/uploads` inside the project folder. The folder is created on the first upload and is ignored by git. To start over, delete the folder together with the startups that use it (their rows still point to the files), or recreate the database.

## 5. Try the pages

| Page | Address | What to check |
|---|---|---|
| Home | `/` | Login and Register while signed out. Profile and Settings. Login and Register are hidden while signed in |
| Register | `/Register` | Name, optional surname, email, password, and repeat password. A new account is signed in and sent to Profile |
| Login | `/Login` | Email and password. A match is sent to Profile. A correct password for an inactive account stays on the page and offers Activate account |
| Profile | `/Profile` | Name, optional surname, photo address key, contacts, and experience. Signed-out visitors go to Login |
| Settings | `/Settings` | Deactivate, activate, or delete the signed-in account. Activate is shown only while the account is inactive. Delete signs you out and returns to Home. A leftover sign-in cookie for a deleted account is cleared and sent to Login |
| Logout | button in the top bar | Shown only while signed in. Returns to Home |

The password must be at least 6 characters and include an uppercase letter, a lowercase letter, a number, and a symbol. Example: `Test123!`.

A repeated password that does not match stays on the Register page with the message "The passwords do not match." The name, surname, and email stay filled in. Surname can be left empty.

An inactive account cannot sign in. Deactivate on Settings, then Activate on the same page to turn it back on. After logout, Login with the same email and password shows "This account is deactivated." and an Activate account button. Activating the user does not turn their startups back on.

## 6. First admin

Register an account, then put its email in user secrets and start the site again:

```bash
dotnet user-secrets set "Admin:BootstrapEmail" "you@example.com"
dotnet run
```

That account becomes an admin only when the database has no admin yet. Sign in and open `/Admin`. The Admin link is in the top bar. Later admins are added from `/Admin/Users`.

---

## Change Log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-11-21 | How to start the local PostgreSQL container, apply migrations, run the site, and try register, login, profile, and settings. | Aleksandre Nadirashvili |
| 0.2 | 2026-12-02 | Surname is optional. Signed-in visitors do not see Login and Register on the home page. A deactivated account can be activated from Settings, or from Login after logout. | Aleksandre Nadirashvili |
| 0.3 | 2026-12-05 | Uploaded cover photos and documents are stored in `App_Data/uploads`. | Nikoloz Khidasheli |
| 0.4 | 2026-12-09 | How to make the first admin with `Admin:BootstrapEmail`. | Aleksandre Nadirashvili |
