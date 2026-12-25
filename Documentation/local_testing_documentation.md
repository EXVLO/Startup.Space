# Local Testing Documentation

> **Status:** Draft v0.8.
> How to run the site on your machine and try the pages that exist. Pre-push checks stay in [`development_workflow_documentation.md`](development_workflow_documentation.md).
> Related: [`structure_documentation.md`](structure_documentation.md), [`overview_documentation.md`](overview_documentation.md).

---

Commands are run from the project root (the folder with `Startup.Lab.csproj`). You need Docker (or Homebrew for Mailpit) and the .NET SDK.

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

### Demo data

To see the pages full of content, start the site once with:

```bash
dotnet run -- --DemoData:Seed=true
```

This adds 40 made-up people (6 mentors, 2 investors, 3 archived), 40 startups with teams, categories, generated cover pictures and checklist progress (5 of them archived), and 18 news items with pictures and tags. People get generated profile photos, and each startup a logo and four gallery photos. Missing categories and tags are added. Highlighted startups, highlighted founders and the featured news are only set when none exist yet. Running it again while the demo data is there only adds pictures that are missing (profile photos, startup logos and four gallery photos per startup), so older demo data catches up with new picture features. It only works in Development.

Every demo account has an email at `demo.startuplab.dev` (for example `ada.lovelace@demo.startuplab.dev`) and the password `Demo-pass-1`; the login code arrives in Mailpit. To remove the demo people, their startups, the demo news and the pictures again:

```bash
dotnet run -- --DemoData:Remove=true
```

## 4. Uploaded files

Cover photos and documents are saved in `App_Data/uploads` inside the project folder. The folder is created on the first upload and is ignored by git. To start over, delete the folder together with the startups that use it (their rows still point to the files), or recreate the database.

## 5. Try the pages

| Page | Address | What to check |
|---|---|---|
| Home | `/` | The Landing page from the Figma design: icon sidebar on the left (a bar at the bottom on phones), the hero with the four shortcut cards in a column on the right, About, the four residency steps, Thalio and SabaiJob as highlighted startups, the About Us text (edited at `/Admin`) with a link to `/AboutUs`, and the purple footer. "Sign in / Join" goes to Login, or to Profile while signed in. All texts come from the `site_text` and `residency_step` tables |
| Register | `/Register` | Name, optional surname, email, password, repeat password, and a required "I agree to the Privacy Policy" box. A new account is not signed in: the page says to check your email, and Mailpit shows the confirmation link |
| Confirm email | link in the email | Confirms the address. Before that, Login says "Confirm your email first" and offers a new link |
| Login | `/Login` | Email and password. A match goes to `/Login/Code` and a 6-digit code arrives in Mailpit. A correct password for an inactive account stays on the page and offers Activate account |
| Continue with Google | button on Login and Register | Shown only when Google sign-in is set up (section 8). From Login, a new email goes to `/Login/Google/Register`, which asks "Create an account?" and needs the Privacy Policy box ticked; Cancel goes back to Login and saves nothing. From Register, the account is made right away. A new account needs no confirmation email and no code. An existing account with the same email gets Google linked and a "Google sign-in was added" email. Admins still get a code. Cancelling on Google's page returns to Login with a message |
| Login code | `/Login/Code` | Enter the code (5 minutes, works once). "Remember this device" skips the code in this browser for 30 days. "Send a new code" works once a minute. Five wrong codes pause the login for 5 minutes |
| Forgot password | `/ForgotPassword` (link on Login) | Always says "Check your email", even for an unknown email. A confirmed, active account gets a link that works for 10 minutes and once. After the new password is saved, a "password changed" email arrives and other devices are logged out within a minute |
| Profile | `/Profile` | Name, optional surname, photo address key, contacts, and experience. Signed-out visitors go to Login |
| Settings | `/Settings` | Deactivate, activate, or delete the signed-in account. Activate is shown only while the account is inactive. Delete signs you out and returns to Home. A leftover sign-in cookie for a deleted account is cleared and sent to Login |
| Logout | button in the top bar | Shown only while signed in. Returns to Home |

The password must be at least 6 characters and include an uppercase letter, a lowercase letter, a number, and a symbol. Example: `Test123!`.

A repeated password that does not match stays on the Register page with the message "The passwords do not match." The name, surname, and email stay filled in. Surname can be left empty.

An inactive account cannot sign in. Deactivate on Settings, then Activate on the same page to turn it back on. After logout, Login with the same email and password shows "This account is deactivated." and an Activate account button. Activating the user does not turn their startups back on.

## 6. Emails

The site sends email over SMTP. In Development it sends to Mailpit on `localhost:1025` (see `appsettings.Development.json`), which catches every email and shows it at `http://localhost:8025`. Nothing reaches a real inbox.

Start Mailpit once with Docker:

```bash
docker run -d --name startup-lab-mailpit -p 8025:8025 -p 1025:1025 axllent/mailpit
```

Or with Homebrew:

```bash
brew install mailpit
mailpit
```

After a reboot: `docker start startup-lab-mailpit`, or run `mailpit` again. If Mailpit isn't running, the pages still work but the email is lost and the site logs "Could not send the email".

### Real emails with Gmail

To get the emails in a real inbox, send them through a Gmail account:

1. Turn on 2-Step Verification for the Google account.
2. Create an App Password (Google Account → Security → App passwords). It is a 16-character password just for the site. Never use the normal Gmail password.
3. Save the settings in user secrets, so they never go into git:

```bash
dotnet user-secrets set "Email:FromAddress" "you@gmail.com"
dotnet user-secrets set "Email:Smtp:Host" "smtp.gmail.com"
dotnet user-secrets set "Email:Smtp:Port" "587"
dotnet user-secrets set "Email:Smtp:Security" "StartTls"
dotnet user-secrets set "Email:Smtp:Username" "you@gmail.com"
dotnet user-secrets set "Email:Smtp:Password" "the-app-password"
```

Gmail only sends from that address, about 500 emails a day, and some may land in spam. To go back to Mailpit, remove those settings again, for example `dotnet user-secrets remove "Email:Smtp:Host"` and the same for the other five. `dotnet user-secrets clear` also works but removes `Admin:BootstrapEmail` too.

On a server, the same settings go in environment variables, for example `Email__Smtp__Password`. `Email:LinkBaseUrl` must be the site's public address, because links in emails start with it. The site doesn't start while a required `Email` setting is missing.

## 7. First admin

Register an account, then put its email in user secrets and start the site again:

```bash
dotnet user-secrets set "Admin:BootstrapEmail" "you@example.com"
dotnet run
```

That account becomes an admin only when the database has no admin yet. Sign in and open `/Admin`. The Admin link is in the top bar. Later admins are added from `/Admin/Users`.

## 8. Google sign-in

The "Continue with Google" button only shows when the Google client ID and secret are set. To set them up:

1. Open `console.cloud.google.com` and create a project. The free trial and billing are not needed.
2. Open **Google Auth Platform** and click **Get started**: app name, support email, audience **External**, contact email.
3. Under **Audience → Test users**, add every Google account that will test. While the app is in "Testing", only these accounts can sign in.
4. Under **Clients → Create client**, pick **Web application** and add these **Authorized redirect URIs**:
   - `http://localhost:5226/signin-google`
   - `https://localhost:7211/signin-google` (for the `https` launch profile)
5. Save the client ID and secret in user secrets:

```bash
dotnet user-secrets set "Authentication:Google:ClientId" "the-client-id"
dotnet user-secrets set "Authentication:Google:ClientSecret" "the-client-secret"
```

Restart the site. Google sends the browser back to the same address and port the site was opened on, so that address must be in the list in step 4, or Google shows "redirect_uri_mismatch".

On a server, add `https://<your-domain>/signin-google` to the list and set `Authentication__Google__ClientId` and `Authentication__Google__ClientSecret` as environment variables. Before real users sign in, set the app to "In production" under **Audience**.

---

## Change Log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-11-21 | How to start the local PostgreSQL container, apply migrations, run the site, and try register, login, profile, and settings. | Aleksandre Nadirashvili |
| 0.2 | 2026-12-02 | Surname is optional. Signed-in visitors do not see Login and Register on the home page. A deactivated account can be activated from Settings, or from Login after logout. | Aleksandre Nadirashvili |
| 0.3 | 2026-12-05 | Uploaded cover photos and documents are stored in `App_Data/uploads`. | Nikoloz Khidasheli |
| 0.4 | 2026-12-09 | How to make the first admin with `Admin:BootstrapEmail`. | Aleksandre Nadirashvili |
| 0.5 | 2026-12-14 | Emails go to Mailpit locally, or to a Gmail inbox through user secrets. Register now confirms the email, login asks for an emailed code, and Forgot password sends a reset link. | Nikoloz Khidasheli |
| 0.6 | 2026-12-15 | Log in and register with Google, and how to set up the Google client (section 8). | Nikoloz Khidasheli |
| 0.7 | 2026-12-17 | The home page is the new Landing page. Its migration adds the page texts, the startups Thalio and SabaiJob, and the mentor Ivan Bilugan; their cover photos are copied into `App_Data/uploads/seed/` when the site starts. The section before the footer shows the About Us text. | Nikoloz Khidasheli |
| 0.8 | 2026-12-21 | Every page has the home page's sidebar, header band and footer. The top bar's links (My Startups, Profile, Settings, Admin, Logout) are in the sidebar when signed in; on phones the less used ones are in the footer. | Nikoloz Khidasheli |
