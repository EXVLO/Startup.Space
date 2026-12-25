# Project Overview Documentation

> **Status:** Draft v0.25, written from the updated `HSS PRoject 1.xlsx` (2026-10-24) plus team decisions made after the first version.
> Where a team decision changes the Excel, the text says so and links to [Section 7.1, Role model](#71-role-model-team-decision-v05). Everything else comes from the Excel. Anything unclear, missing, or contradictory is listed in [Section 11, Open Questions](#11-open-questions) and will be answered later, when each feature is built.
> **Current goal:** set up the layers and folder/file structure only (see `structure_documentation.md`). No business logic yet, and no code has been written from this document.

---

## 1. Source

| Item | Value |
|---|---|
| Source file | `Documentation/HSS PRoject 1.xlsx` |
| Sheets in file | 17 |
| Sheet names | Pages, Sheet23, Tables, Routes, Register - Login Page, Founders Toolkit Page, Landing Page, Startups List Page, My Startups Page, Founders List Page, Startup Detail Page, Founders Details Page, News Page, Booking Page, Archive -- inactive, About Us Page, Privacy and Policy Page |
| Removed in the 2026-10-24 version | **Extra Info - Devs** (deleted) and **Black Sheet** (now an empty sheet named "Sheet23"). Sections 3 and 4 keep their content from the earlier version (Q-GEN-10). |
| Added in the 2026-10-24 version | **My Startups Page** |

---

## 2. Project Summary (as described so far)

A website where **students who have their own startups (founders)** can upload their startups so other people can see them. The platform also has extra services, including **booking sessions with crew members / mentors** for advice, a **Founders Toolkit** (pathways, video tutorials, documents, glossary, checklist), and a **News feed**.

There is one kind of account: **User**. Every user is treated as a founder. An admin can give any user the **mentor** role (see Section 7.1).

- Public name: **PurpleLab** (page title, header, footer, and the default About text). It was called MentorBooking until 2026-10-24, then Startup.Lab. The folder, project file, and GitHub repository stay Startup.Lab / `EXVLO/Startup.Space`.
- Domain in the Routes sheet: **`incubation.harbour.space`**
- Project folder and file: `Startup.Lab/`, `Startup.Lab.csproj`. The C# root namespace is `StartupLab`, because a namespace named `Startup` would hide the `Startup` entity class.
- GitHub repository: `EXVLO/Startup.Space`

---

## 3. Technical Stack and Architecture (sheet "Extra Info - Devs")

> This sheet is not in the 2026-10-24 Excel. The content below is from the earlier version and still applies until Q-GEN-10 says otherwise.

| Area | Specified |
|---|---|
| Language | C# |
| Framework | ASP.NET, **.NET 9.0** |
| Project structure | Back end and front end in **one project** |
| UI pattern | **MVC structure / Razor views** |
| Front-end | JS, CSS, HTML |
| Database | **PostgreSQL** |
| ORM | Entity Framework (EF) |
| Architecture | **Layered architecture** |

### 3.1 Layer flow (left to right, exactly as listed)

```
Routing -> Controller -> Services -> Repositories -> EF -> DB (PostgreSQL)
                                                          -> Razor views
```

> Note: the existing `Startup.Lab.csproj` targets **`net10.0`**, but the Excel says **.NET 9.0**. See question Q-TECH-1.

### 3.2 Explicit technical requirements

- No N+1 queries
- Secure authentication and authorization
- API rate limiting

### 3.3 "Requirements to consider" (copied from the sheet)

**Security and access**
- **Authentication:** How users sign in, sign out, and recover accounts. Prefer ASP.NET Core Identity or a trusted identity provider over custom password handling.
- **Authorization:** Check permissions on the server for every protected action, not only by hiding buttons in the UI. Use roles or policies where appropriate.
- **Input validation:** Validate on the server, even if you also validate in the browser.
- **CSRF protection:** Use antiforgery tokens for cookie-authenticated form submissions.
- **Output encoding:** Do not render user-provided content as trusted HTML (XSS risk).
- **Secrets management:** Keep passwords, API keys, and connection strings out of source control.
- **Dependency updates:** Keep .NET and third-party packages patched.
- **Transport security:** HTTPS, secure cookie settings, sensible security headers.

**Data and performance**
- **Avoid N+1 queries:** Use proper EF Core loading/projection patterns. Check the generated SQL.
- **Database constraints:** Enforce required fields, unique values, and relationships in the DB too.
- **Pagination and limits:** Do not return unbounded lists.
- **Indexes:** Add them based on real query patterns.
- **Caching:** Define what can be cached and for how long. Never cache user-specific or sensitive responses by accident.
- **Rate limiting:** Especially on sign-in, account recovery, and expensive or abuse-prone operations.

**Reliability and user experience**
- **Error handling:** Show understandable messages. Keep exception details out of public responses.
- **Logging and monitoring:** Never log passwords, tokens, or unnecessary personal data. Track health and latency.
- **Backups and recovery:** Define how often the DB is backed up and how restores are done and tested.
- **Accessibility:** Keyboard navigation, visible focus, labels, contrast, semantic HTML. Target: WCAG 2.2 AA.
- **Responsive design:** Specify the supported screen sizes, browsers, and devices.
- **Localization and time zones:** Decide on languages, currencies, and date/time formats.

**Delivery and maintenance**
- **Environments:** Separate dev, test, and prod settings.
- **Testing:** Unit tests (business rules), integration tests (DB/API), end-to-end tests (critical journeys).
- **Deployment and migrations:** A repeatable deployment process and safe schema changes.
- **Retention and privacy:** Decide what personal data is collected, why, who can access it, and when it is deleted.
- **Documentation:** Setup instructions, design decisions, operational procedures.

**Questions still open in the sheet itself**
- What are the expected traffic and response-time targets?
- Which pages or endpoints need rate limits?

---

## 4. Feature Map (sheet "Black Sheet")

> In the 2026-10-24 Excel this sheet is empty and renamed "Sheet23". The map below is from the earlier version (Q-GEN-10).

| Main page | Detail / sub pages |
|---|---|
| Founders List | |
| Startups List | |
| Founder Profile | |
| Startup Details | |
| Archive | Archive - Startups, Archive - Founders |
| Website Introduction / Landing Page | |
| Founders Toolkit | Checklist / Documents / requirements, Video Tutorials, Glossary |
| Update feed | |
| Session Booking | Booking with Investor, Booking with Crew team (Tutorials) |
| Login / Sign in page | |
| Privacy and Policy Page | |
| Crew | |
| Investors **(Optional)** | |

---

## 5. Pages

### 5.1 Page list and status (sheet "Pages")

| # | Page | Status in sheet | Sub-items listed next to it |
|---|---|---|---|
| 1 | Login/Register Page | Done | |
| 2 | Landing Page | Done | |
| 3 | Startups List Page | Done | |
| 4 | Founders List Page | Done | |
| 5 | Startup Details Page | Done | |
| 6 | Founders Details Page | Done | |
| 7 | Booking Page / With Crew Members | Done | |
| 8 | News Feed Page | Done | |
| 9 | Founders Toolkit Page | Done | Video Tutorials Page (Udemy), Founder Pathways Page |
| 10 | About Us Page | Done | Team & Mentors |
| 11 | Privacy and Policy Page | Done | |
| 12 | Profile | *(no status)* | |
| 13 | Settings | *(no status)* | |
| 14 | My Startups | *(no status)* | Listed as "my startups" under Profile/Settings. Has its own wireframe sheet and route since 2026-10-24 |

> "Done" is copied from the sheet. What it means is question Q-GEN-3.

### 5.2 Routes (sheet "Routes")

Base domain: `incubation.harbour.space`

| # | Route | Page |
|---|---|---|
| 1 | `/` | Landing Page |
| 2 | `/Login` | Login |
| 3 | `/Register` | Register |
| 4 | `/Startups` | Startup List |
| 5 | `/Startups/{id}` | Startup Details |
| 6 | `/Founders` | Founder List |
| 7 | `/Founders/{id}` | Founder Details |
| 8 | `/News` | News |
| 9 | `/AboutUs` | About Us |
| 10 | `/AboutUs/Team` | About Us / Team & Mentors |
| 11 | `/Profile` | Profile |
| 12 | `/Settings` | Settings |
| 13 | `/Booking` | Booking |
| 14 | `/Archive` | Archive |
| 15 | `/PP` | Privacy and Policy |
| 16 | `/Toolkit` | Founders Toolkit |
| 17 | `/Toolkit/Videos` | Toolkit / Video Tutorials |
| 18 | `/Toolkit/Pathway` | Toolkit / Pathway |
| 19 | `/MyStartups` | My Startups |
| 20 | `/Toolkit/Checklist` | Toolkit / Checklist (team decision, v0.8) |
| 21 | `/Toolkit/Documents` | Toolkit / Documents (team decision, v0.8) |
| 22 | `/Toolkit/Glossary` | Toolkit / Glossary (team decision, v0.8) |
| 23 | `/FAQ` | FAQ (team decision, 2026-12-09). The text is edited by an admin. |

### 5.3 Common layout

Every wireframe sheet except Register/Login and Privacy and Policy shows the same frame: **Header** (4 items), **Nav Bar**, page content, **Footer** (4 items). The header, nav bar, and footer items are only drawn as "…" placeholders.

**Team decision (v0.8):** the site uses a **sidebar** instead of the header and nav bar. The footer stays. ~~Register/Login and Privacy and Policy still don't use the common frame.~~ **Built (v0.25):** every page, Register/Login and Privacy included, has the home page's icon sidebar, a purple header band with the page title, and the purple footer. Signed in, the sidebar also has My Startups, Profile, Settings, Admin (admins only) and Logout. The sidebar links to the main pages, and the Toolkit entry links to its sub-pages (Pathway, Videos, Checklist, Documents, Glossary).

### 5.4 Page-by-page details (from wireframe sheets)

Access labels are copied exactly as written in cell A1/A2 of each sheet.

#### Register / Login Page (Access: Public)
- **Login form:** Email, Password (with a note "Tvali", Georgian for "eye", which may mean a show/hide password toggle; see Q-AUTH-2), Login button
- Links: **Forgot Password**, **Create Account**
- **Register form:** Name, Surname, Email, Password (note "tvali"), Repeat password
- ~~Questions on the register form: "Are you a founder" (note: "found") and "Are you a mentor"~~. **Removed (v0.5):** registration no longer asks about roles. Every new account is a normal user, and only an admin can give the mentor role (Section 7.1). The 2026-10-24 sheet still shows both questions, with a new note under them: **"normal user no founder no mentor"**.

#### Landing Page (Access: Public)
**Built (v0.24)** from the Figma design "Landing — Option C · Icon Rail + Photo Hero". It has its own frame: a narrow icon sidebar instead of the top bar, and a purple footer. The other pages keep the top bar for now. The page says **Startup.Lab** (the program's name), even though the rest of the site says PurpleLab (Q-GEN-1).
Sections in order:
1. **Hero:** "From University to Unicorn" over a Bangkok photo, Join the program and Explore startups buttons, and four shortcut cards (Startups, Office Hours, Founders Toolkit, Updates) in a column on the right, beside the headline (team decision 2026-12-21; the design has them in a row along the bottom)
2. **About Startup.Lab**, with five mission tags
3. **Residency & Journey:** the four steps of the first cohort, with dates
4. **Highlighted startups**, with a link "More about startups" to the Startups List Page: the two oldest startups an admin highlighted (`startup.is_highlighted`, chosen at `/Admin/Hero`), then a "Your startup could be next" card. Each card shows the first category and `startup.status_label` (for example "Live")
5. **About Us** (team decision 2026-12-21, in place of the design's "Meet the Crew", since there is only one crew member so far): the About Us page's title and text, which admins edit at `/Admin`, with a "More about us" link to `/AboutUs`
6. **Footer** with links to the other pages

Every text on the page is in the database (`site_text` and `residency_step`, Section 6.11), so it can change without a code change. Screens for admins to edit them are a later PR. The design's font Apercu Pro is paid, so Manrope stands in for it.

#### Startups List Page (Access: Public)
- Grid of startup cards (wireframe shows 7: Startup 1 to 7)
- **Search bar**
- **Filter by founders, filter by tags**

#### Founders List Page (Access: Public)
- Grid of founder cards (wireframe shows 7: Founder 1 to 7)
- **Search bar**
- Since v0.5, "founder" means any user, because there is no separate founder flag any more (Section 7.1). Whether mentors also appear here is Q-FD-7.

#### Startup Details Page (Access: Public)
Sections in order:
1. **"Who did it" (User)**: the founder(s) of the startup
2. **Info**
3. **Documents**
4. **Contact Info**
5. **Website Link** ("whatever it is")
6. **Photos/Videos**

#### Founders Details Page (Access: Public)
- **Founder photo** and **Info about founder**
- **Founder's startups** (wireframe shows 3 cards) plus **"More startups by this founder"**. Clicking it opens the Startups List already filtered by this founder's name.
- **Contact Info**

#### News Page (Access: Public)
- A **thumbnail** / featured area at the top. The earlier Tables sheet had a note "main news". The 2026-10-24 version replaced it with a `News.is_primary` column, which probably marks this featured item (Q-NEWS-2).
- A grid of News items
- **Paginated**
- **Filter by tags:** since 2026-10-24, tags are stored in the `Tag` table and linked through `News_Tag` (Sections 6.6 and 6.7)

#### Booking Page (Access: user only)
- Title: "Booking Crew Page"
- **Book with crew member / mentors**
- **Calendar**
- **Session Guidelines**
- Note in cell C1: only **founders** may use booking (cell C1 is a crude note, roughly "if not a founder, no access"). Since v0.5 every user is a founder, so **any logged-in user** can use this page (Section 7.1).
- The people being booked are **mentors** (users with `is_mentor = true`). The Excel calls them crew members.
- **Mentor booking page (WIP, v0.5):** mentors get access to a separate booking page. Its content and route are not decided yet (Q-BOOK-14).
- Crew member (mentor) availability states shown in the wireframe:

| State | Label | Extra text |
|---|---|---|
| 1 | inactive / active | |
| 2 | busy / available | "busy until …" / "available until …" |
| 3 | contact crew | |

#### Founders Toolkit Page (Access: "public/user required")
- Sub-navigation: **Founder Pathways**, **Video Tutorials**, **View Your Checklist Page**
- Note: **"mentor cannot checklist"** (mentors cannot use the checklist). Since a mentor is now also a normal user, this rule needs re-confirming (Q-TK-6).
- Content sections: **Founder Pathways**, **Requirements**, **Documents**, **Glossary**
- Pages sheet: Video Tutorials are labelled **"(Udemy)"**
- **Team decision (v0.8):** Checklist, Documents, and Glossary are separate sub-pages (`/Toolkit/Checklist`, `/Toolkit/Documents`, `/Toolkit/Glossary`), not sections of `/Toolkit`. Documents are **links** (`Toolkit Document.url`), not uploaded files. The toolkit checklist stays the **general** founder checklist, with progress per user. Each startup's progress is a separate checklist (`Startup Checklist`, Section 6.2), not part of the Toolkit.

#### About Us Page (Access: Public)
- **Info about this website and crews**
- Crew Member cards (wireframe shows 3)
- Route `/AboutUs/Team` shows "Team & Mentors"
- Since v0.5 the crew/mentor cards come from users with `is_mentor = true`, because the `Crew Member` table has been removed (Section 6.5).

#### Archive (Access: Public)
- Sheet name: "Archive -- inactive". The sheet is otherwise empty.
- The Black Sheet splits it into **Archive - Startups** and **Archive - Founders**

#### Privacy and Policy Page (Access: Public)
- Title only. No content specified.

#### My Startups Page (Access: "private/user"; added 2026-10-24)
- Route: `/MyStartups`
- Title: "My Startups Page"
- Grid of the logged-in user's startup cards (wireframe shows 7: Startup 1 to 7)
- **Search bar**
- **Filter by tags.** Startups have `Category`, not `Tag`; see Q-SU-14.
- Creating and editing startups is not shown on the wireframe (Q-PR-2).

#### Profile and Settings
- Listed in the Pages sheet and in Routes (`/Profile`, `/Settings`).
- The "profile" sub-item was removed from the Pages sheet on 2026-10-24. "my startups" is now its own page (above).
- No wireframe sheet exists for either page.

---

## 6. Data Model (sheet "Tables")

Columns are copied exactly from the 2026-10-24 Excel. That version already includes the role model changes (Section 7.1). **PK** = primary key, **FK** = foreign key, **nullable** = optional. Unmarked columns are assumed **not nullable** because the sheet only marks nullable ones; confirm in Q-DATA-1.

### 6.1 User group

**User**
| # | Column | Notes |
|---|---|---|
| 1 | user_id | PK |
| 2 | name | |
| 3 | surname | nullable. **Changed v0.11.** Optional on register and on the profile. |
| 4 | email | |
| 5 | date_created | |
| 6 | date_modified | nullable |
| 7 | description | nullable |
| 8 | is_mentor | default `false`. **Added v0.5.** Only an admin can change it. |
| 9 | is_admin | |
| 10 | is_active | |
| 11 | is_investor | default `false`. **Added v0.8.** Only an admin can change it, like `is_mentor`. |

> **Removed v0.5:** `is_founder`. Every user is a founder, so the flag is not needed.
> **Removed 2026-10-24:** `startup_count`. The count comes from `User_Startup`. In the sheet the row numbers skip from 7 to 9 where it used to be.

**User Photo**
| # | Column | Notes |
|---|---|---|
| 1 | user_photo_id | PK |
| 2 | user_id | FK to User |
| 3 | address_key | |
| 4 | date_created | |

**User Contact**
| # | Column | Notes |
|---|---|---|
| 1 | user_contact_id | PK |
| 2 | user_id | FK to User |
| 3 | contact_info | |
| 4 | date_created | |
| 5 | date_modified | nullable |

**User Experience** (**added v0.5**; replaces the "experience" note above the removed `Crew Member` table)
| # | Column | Notes |
|---|---|---|
| 1 | user_exp_id | PK |
| 2 | user_id | FK to User |
| 3 | title | nullable |
| 4 | description | nullable |
| 5 | date_created | |
| 6 | date_modified | |

One user can have many experience entries. Any user can add them, not only mentors. `date_modified` is not marked nullable here, unlike on most other tables (Q-DATA-6).

### 6.2 Startup group

**Startup**
| # | Column | Notes |
|---|---|---|
| 1 | startup_id | PK |
| 2 | name | |
| 3 | description | nullable |
| 4 | date_created | |
| 5 | date_modified | nullable |
| 6 | is_active | |
| 7 | creator_id | FK to User, nullable. **Added 2026-12-05:** the user who created the startup or received the creator role (Section 7.4). Set to null if that user is deleted. |

**Startup Photo**
| # | Column | Notes |
|---|---|---|
| 1 | startup_photo_id | PK |
| 2 | startup_id | FK to Startup |
| 3 | address_key | |
| 4 | title | nullable |
| 5 | description | nullable |
| 6 | display_order | |
| 7 | is_primary | The startup's cover photo (team decision, 2026-12-05): at most one, shown as a banner on the startup page. |
| 8 | date_created | |

**Startup Video**
| # | Column | Notes |
|---|---|---|
| 1 | startup_video_id | PK |
| 2 | startup_id | FK to Startup |
| 3 | address_key | |
| 4 | title | nullable |
| 5 | description | nullable |
| 6 | display_order | |
| 7 | date_created | |

**Startup Document**
| # | Column | Notes |
|---|---|---|
| 1 | startup_document_id | PK |
| 2 | startup_id | FK to Startup |
| 3 | address_key | |
| 4 | title | nullable |
| 5 | description | nullable |
| 6 | display_order | |
| 7 | date_created | |

**Startup Link**
| # | Column | Notes |
|---|---|---|
| 1 | startup_link_id | PK |
| 2 | startup_id | FK to Startup |
| 3 | link | |
| 4 | title | nullable |
| 5 | description | nullable |
| 6 | display_order | |
| 7 | date_created | |

**Startup Checklist** (**added v0.8**; one shared list of items for every startup)
| # | Column | Notes |
|---|---|---|
| 1 | startup_checklist_id | PK |
| 2 | label | |
| 3 | display_order | |
| 4 | is_active | |

Items are not copied onto each startup. Each startup's progress is stored in `Startup_Checklist_Progress` (Section 6.7).

### 6.3 Toolkit group

**Toolkit Video**
| # | Column | Notes |
|---|---|---|
| 1 | toolkit_video_id | PK |
| 2 | address_key | |
| 3 | title | nullable |
| 4 | description | nullable |
| 5 | display_order | |
| 6 | date_created | |

**Toolkit Document**
| # | Column | Notes |
|---|---|---|
| 1 | toolkit_document_id | PK |
| 2 | url | link to the document. Was `address_key` before v0.8: toolkit documents are links, not stored files. |
| 3 | title | nullable |
| 4 | description | nullable |
| 5 | display_order | |
| 6 | date_created | |

**Toolkit Glossary**
| # | Column | Notes |
|---|---|---|
| 1 | toolkit_glossary_id | PK |
| 2 | term | |
| 3 | definition | |
| 4 | display_order | |
| 5 | date_created | |
| 6 | date_modified | nullable (marked on 2026-10-24) |

> **Removed v0.8:** `address_key`. A glossary entry is a term and its definition only.

**Toolkit Checklist**
| # | Column | Notes |
|---|---|---|
| 1 | toolkit_checklist_id | PK |
| 2 | label | |
| 3 | display_order | |
| 4 | is_active | |

### 6.4 News group

**News**
| # | Column | Notes |
|---|---|---|
| 1 | news_id | PK |
| 2 | title | |
| 3 | description | nullable |
| 4 | date_created | |
| 5 | date_modified | nullable |
| 6 | is_primary | Was `is_active` before 2026-10-24. Probably marks the featured "main news" item (Q-NEWS-2, Q-NEWS-7). |

**News Photo**
| # | Column | Notes |
|---|---|---|
| 1 | news_photo_id | PK |
| 2 | news_id | FK to News |
| 3 | title | nullable |
| 4 | description | nullable |
| 5 | address_key | |
| 6 | display_order | |
| 7 | is_primary | |
| 8 | date_created | |

**News Video**
| # | Column | Notes |
|---|---|---|
| 1 | news_video_id | PK |
| 2 | news_id | FK to News |
| 3 | title | nullable |
| 4 | description | nullable |
| 5 | address_key | |
| 6 | display_order | |
| 7 | is_primary | |
| 8 | date_created | |

### 6.5 Crew group (removed in v0.5)

The Excel had a **Crew Member** table (`member_id`, name, surname, email, dates, description, is_active) and a **Crew Member Photo** table, with the notes **"mentor"**, **"links"**, **"experience"** written above them. Both tables are **removed**. Mentors are now normal users with `User.is_mentor = true` (Section 7.1):

| Old Crew Member data | Where it lives now |
|---|---|
| name, surname, email, description, dates, is_active | the same columns on `User` |
| "mentor" note | `User.is_mentor` |
| "experience" note | `User Experience` table (many per user) |
| photos (Crew Member Photo) | `User Photo` |
| "links" note | not decided; `User Contact` may cover it (Q-CREW-3) |

### 6.6 Category and Tag group

**Category** (used by Startups)
| # | Column | Notes |
|---|---|---|
| 1 | category_id | PK |
| 2 | title | |
| 3 | description | nullable |
| 4 | date_created | |
| 5 | date_modified | nullable (marked on 2026-10-24) |
| 6 | is_active | |

**Tag** (added 2026-10-24; used by News through `News_Tag`)
| # | Column | Notes |
|---|---|---|
| 1 | tag_id | PK |
| 2 | title | |
| 3 | description | nullable |
| 4 | date_created | |
| 5 | date_modified | nullable |
| 6 | is_active | |

### 6.7 Pivot (join) tables

**Startup_Category** (many-to-many: Startup and Category)
| # | Column | Notes |
|---|---|---|
| 1 | startup_id | FK to Startup |
| 2 | category_id | FK to Category |

**News_Tag** (many-to-many: News and Tag; added 2026-10-24)
| # | Column | Notes |
|---|---|---|
| 1 | news_id | FK to News |
| 2 | tag_id | FK to Tag |

**Toolkit_Checklist_Progress** (many-to-many: User and Toolkit Checklist, with progress; called `User_Checklist` before v0.8)
| # | Column | Notes |
|---|---|---|
| 1 | user_id | FK to User |
| 2 | toolkit_checklist_id | FK to Toolkit Checklist |
| 3 | is_completed | |
| 4 | date_completed | |

**Startup_Checklist_Progress** (many-to-many: Startup and Startup Checklist, with progress; **added v0.8**)
| # | Column | Notes |
|---|---|---|
| 1 | startup_id | FK to Startup |
| 2 | startup_checklist_id | FK to Startup Checklist |
| 3 | is_completed | |
| 4 | date_completed | nullable |

In both progress tables the primary key is the two foreign keys together. A missing row means the item is not done, so no rows are added when a user or startup is created.

**User_Startup** (many-to-many: User and Startup)
| # | Column | Notes |
|---|---|---|
| 1 | user_id | FK to User. Part of the primary key. |
| 2 | startup_id | FK to Startup. Part of the primary key. |
| 3 | role | nullable. **Added v0.10.** The person's role in this startup, for example founder, CEO, or CTO. This is not an account role (Section 7.1). |

### 6.8 Relationships (directly from the FKs)

```
User            1 ── * User Photo
User            1 ── * User Contact
User            1 ── * User Experience
User            * ── * Startup            (via User_Startup)
User            * ── * Toolkit Checklist  (via Toolkit_Checklist_Progress)
Startup         1 ── * Startup Photo / Startup Video / Startup Document / Startup Link
Startup         * ── * Startup Checklist  (via Startup_Checklist_Progress)
Startup         * ── * Category           (via Startup_Category)
News            1 ── * News Photo / News Video
News            * ── * Tag                (via News_Tag)
User (booker)   1 ── * Booking
User (mentor)   1 ── * Booking
```

Toolkit Video, Toolkit Document, and Toolkit Glossary have no foreign keys.

### 6.9 Things the pages need that have no table yet

These are listed as facts. They are **not** design decisions. Each one is linked to a question.

- ~~**Booking / appointments / mentor availability.**~~ **Resolved (2026-12-16):** see the `Booking` table in Section 6.10. A time is taken when a confirmed booking overlaps it. Mentors do not set weekly hours yet.
- **Investors.** In the Black Sheet as "(Optional)" with "Booking with Investor". Since v0.8 an investor is a user with `User.is_investor = true`, but there is still no booking data for investors (Q-INV-1).
- **Tags for Startups.** News now has `Tag` / `News_Tag` (added 2026-10-24). The Startups List and My Startups pages also say "filter by tags", but startups only link to `Category` (Q-DATA-4, Q-SU-14).
- ~~**Highlighted startups (planned, v0.9).**~~ **Done (v0.23–v0.24):** `startup.is_highlighted` marks them, and the Landing page shows them (Q-SU-9).
- **Founder Pathways / Requirements.** Toolkit page sections without tables (Q-TK-2).
- **Password / authentication data.** The User table has no password or auth fields (Q-AUTH-1).
- ~~**Mentor flag.**~~ **Resolved v0.5:** `User.is_mentor` added.

### 6.10 Booking

One session between one user and one mentor. The same pair can book again at a different time. Added 2026-12-16.

**Booking**
| # | Column | Notes |
|---|---|---|
| 1 | booking_id | PK |
| 2 | user_id | FK to User. The person who asked for the session. |
| 3 | mentor_id | FK to User. Must be an active user with `is_mentor = true`. Not the same person as `user_id`. |
| 4 | topic | Required. At most 200 characters. |
| 5 | description | nullable. At most 2000 characters. |
| 6 | start_at | When the session starts, stored in UTC. |
| 7 | end_at | nullable. `start_at` plus `duration_minutes`. Empty until the mentor sets the duration. |
| 8 | duration_minutes | nullable. The mentor chooses it: 15 to 180 minutes. |
| 9 | status | `requested`, `confirmed`, `declined`, or `cancelled`. |
| 10 | meeting_place | nullable. A meeting link or a room. The mentor sets it. No Zoom or Teams account is connected. |
| 11 | decline_reason | nullable. |
| 12 | date_created | |
| 13 | date_modified | nullable |

A new booking is `requested`. The mentor accepts it (`confirmed`, and sets the duration), declines it, or, after accepting, cancels it or moves the start and the duration. The user who asked can cancel a request or a confirmed session. A confirmed session cannot overlap another confirmed session for the same user or the same mentor.

### 6.11 Landing page content

The texts of the Landing page, so they can change without a code change. Added 2026-12-17. Admin screens to edit them come later.

**Site Text**
| # | Column | Notes |
|---|---|---|
| 1 | text_key | PK. Where the text is used, for example `hero.title` or `about.pills`. The keys are listed in `Services/Landing/LandingTextKeys.cs`. |
| 2 | value | Required. A list (such as the About tags) has one item per line. The hero and About photos are stored as paths here too. |
| 3 | date_modified | nullable |

**Residency Step** (the "Your path into the residency" timeline)
| # | Column | Notes |
|---|---|---|
| 1 | residency_step_id | PK |
| 2 | display_order | Lower numbers come first. |
| 3 | date_label | Required. The date as shown, for example "Nov 17 – Dec 7". At most 40 characters. |
| 4 | title | Required. At most 100 characters. |
| 5 | description | Required. At most 500 characters. |

Also added for the Landing page: `startup.status_label` (nullable, at most 40 characters, for example "Live" or "Cohort 1"). `user.email` is now nullable, for people shown on the site who have no account yet; they can't log in until an email is set.

---

## 7. Roles and Access

### 7.1 Role model (team decision, v0.5)

This replaces the founder/mentor/crew split from the Excel.

| Role | How it is stored | What it can do |
|---|---|---|
| Visitor | not logged in | Public pages only |
| User (= founder) | a row in `User` | Everything a logged-in user can do: profile, own startups, toolkit, booking a mentor, etc. There is no separate founder flag. |
| Mentor | `User.is_mentor = true` | Everything a user can do, plus access to the separate **mentor booking page** (WIP, Q-BOOK-14). Shown as crew/mentors on About Us and Landing. |
| Investor | `User.is_investor = true` (**added v0.8**) | Everything a user can do. What else investors can do (be booked, view startups) is still open (Q-INV-1). |
| Admin | `User.is_admin = true` | Can give the mentor and investor roles to **any** account, and edit or delete **any** startup (Section 7.4). Other admin abilities: Q-ROLE-4. |

Flow:

1. Someone registers. Registration does not ask about roles, so they become a normal user (founder).
2. The user uses the site normally.
3. Later, an admin can set `is_mentor = true` on that account. Users can't do this themselves.
4. As a mentor, the account can also open the mentor booking page.

Consequences:

- `User.is_founder` is removed, `User.is_mentor` is added, and a new `User Experience` table is added (Section 6.1).
- The `Crew Member` and `Crew Member Photo` tables are removed (Section 6.5).
- The register form no longer asks "Are you a founder" / "Are you a mentor" (Section 5.4).

The 2026-10-24 Excel matches this for the data model: `is_mentor` replaces `is_founder`, Crew Member is marked "Deleted", and `User Experience` is added.

### 7.2 Roles as written in the Excel (historical)

Kept for reference. Section 7.1 replaces the founder, mentor, and crew rows.

| Role (as named in the Excel) | Where it appears |
|---|---|
| Public / anonymous visitor | Most pages are labelled "Public" |
| User (logged in) | Booking "user only", Toolkit "public/user required" |
| Founder | `User.is_founder`, register "Are you a founder", Booking note |
| Mentor | Register "Are you a mentor", "mentor cannot checklist", "Team & Mentors", "Book with crew member / mentors" |
| Crew member | `Crew Member` table, "Meet the Crew", "Booking with Crew team" |
| Admin | `User.is_admin` |
| Investor (optional) | Black Sheet only |

### 7.3 Page access

| Page | Access label in sheet |
|---|---|
| Register / Login | Public |
| Landing | Public |
| Startups List | Public |
| Founders List | Public |
| Startup Details | Public |
| Founders Details | Public |
| News | Public |
| About Us | Public |
| Archive | Public |
| Privacy and Policy | Public |
| Founders Toolkit | public/user required. **Team decision (2026-12-03): login required** (Q-ROLE-6) |
| Booking | user only (founders only, per note). Since v0.5: any logged-in user |
| Mentor booking page | *(not in the sheet; v0.5)* Mentors only. WIP |
| My Startups | private/user (added 2026-10-24) |
| Profile | *(not specified)* |
| Settings | *(not specified)* |

### 7.4 Startup ownership and deletion (team decision, v0.9)

- **Who can change a startup:** any of its active founders (users linked through `User_Startup`) and any admin. They can edit it and delete it. Nobody else can.
- **Creator (team decision, 2026-12-05):** every startup has one creator (`startup.creator_id`), at first the user who created it. Only the creator and admins:
  - add team members (by account email) and remove them, and set each member's role (`User_Startup.role`, for example CEO or CTO; suggested roles or any text up to 50 characters),
  - archive and reactivate the startup,
  - give the creator role to another active team member, who then has these rights instead. The old creator stays on the team with their role.
- Every other team member edits the content (name, description, categories, cover photo, documents, links), ticks the startup checklist on the startup page, and can leave the startup. The creator can't leave or be removed until they give the creator role to someone else.
- Hard delete of a startup is for admins only.
- **Two kinds of delete:**
  - **Soft delete** sets `is_active = false` and keeps the row and its data. Only tables with `is_active` have it.
  - **Hard delete** removes the row for good, together with everything that belongs to it.
- **Which table has which:**
  - **User and Startup: both.** Soft delete can be undone (activate again); hard delete can't. Which one the website uses is decided later in the services (Q-DATA-9).
  - **Other tables with `is_active`** (Category, Tag, Toolkit Checklist, Startup Checklist): soft delete only.
  - **Tables without `is_active`** (photos, videos, documents, links, User Contact, User Experience, and join rows such as `User_Startup` and `Startup_Category`): hard delete only.
- A soft-deleted startup moves to the Archive. A soft-deleted user (founder) stays in the database with `is_active = false`.
- **A startup with no active founders becomes inactive.** Whenever a founder goes, either removed from one startup or because their user is deleted (soft or hard), every startup they founded is checked. A startup with no active founders left gets `is_active = false` and moves to the Archive. A startup that still has other active founders only loses that founder and stays as it was.
- Inactive founders are not shown on the startup's page and can't change it. An inactive user can't be added as a founder.
- Nothing becomes active again on its own. Reactivating a user does not reactivate their startups; a founder or an admin has to do that.

---

## 8. Inconsistencies Found Between Sheets

1. **.NET version:** the Excel says .NET 9.0, but the project targets `net10.0`.
2. **Archive:** in the Black Sheet and Routes, but **not** in the Pages sheet.
3. **Investors / Booking with Investor:** in the Black Sheet only. Not in Pages or Routes. **Partly resolved v0.8:** `User.is_investor` added; investor booking is still open.
4. **Toolkit sub-pages:** **Resolved v0.8:** the sub-pages are Pathway, Videos, Checklist, Documents, and Glossary (Section 5.2). Before that: the Black Sheet has *Checklist / Documents / requirements, Video Tutorials, Glossary*. The Pages sheet has *Video Tutorials, Founder Pathways*. Routes only has `/Toolkit/Videos` and `/Toolkit/Pathway`. The Toolkit wireframe has *Founder Pathways, Video Tutorials, View Your Checklist Page* plus sections *Requirements, Documents, Glossary*.
5. **"Update feed" vs "News Feed" vs "News":** possibly the same feature under three names.
6. **"Founder Profile" vs "Founders Details Page":** possibly the same page.
7. ~~**"Crew" vs "Mentors" vs "Team & Mentors"**~~ **Resolved v0.5:** all are users with `is_mentor = true`.
8. ~~**Mentor role**~~ **Resolved v0.5:** stored as `User.is_mentor` and set by an admin. The Crew Member table is removed.
9. **Booking page:** it is listed as "Booking Page / With Crew Members" in Pages, but the Black Sheet also has "Booking with Crew team (Tutorials)" and "Booking with Investor".
10. ~~**`startup_count` on User**~~ **Resolved 2026-10-24:** the column was removed.
11. **Startup "Contact Info" section:** there is no startup contact table, only `User Contact`.
12. ~~**`Toolkit Glossary.address_key`**~~ **Resolved v0.8:** the column was removed.
13. ~~**Toolkit Glossary and Category `date_modified`**~~ **Resolved 2026-10-24:** both are now marked nullable. `User Experience.date_modified` is the only `date_modified` still not marked nullable.
14. **News `is_active` removed (2026-10-24):** News now has `is_primary` in that place. Every other main table (User, Startup, Category, Tag) has `is_active`, so news can no longer be hidden or soft-deleted (Q-NEWS-7).
15. **Register sheet (2026-10-24):** it still shows "Are you a founder" / "Are you a mentor", but the new note "normal user no founder no mentor" and the Tables sheet say there are no role questions.
16. **"Filter by tags" for startups:** shown on Startups List and My Startups, but `Tag` is only linked to News. Startups use `Category`.
17. **Missing sheets (2026-10-24):** "Extra Info - Devs" was deleted and "Black Sheet" is empty ("Sheet23"). Sections 3 and 4 still rely on their earlier content.

---

## 9. Project Structure

Moved to [`structure_documentation.md`](structure_documentation.md).

---

## 10. Change Log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-10-17 | First draft from `HSS PRoject 1.xlsx`. Open questions listed. | Aleksandre Nadirashvili |
| 0.2 | 2026-10-17 | Added Section 9, Project Structure (layers, folders, files). Open questions moved to the end, to be answered per feature. | Aleksandre Nadirashvili |
| 0.3 | 2026-10-17 | Project structure moved to `structure_documentation.md`. | Aleksandre Nadirashvili |
| 0.4 | 2026-10-17 | Added Author column to the change log. | Aleksandre Nadirashvili |
| 0.5 | 2026-10-23 | New role model (Section 7.1): one kind of account (User = founder), admin-assigned mentor role. Removed `User.is_founder` and the Crew Member / Crew Member Photo tables. Added `User.is_mentor` and the `User Experience` table. Removed role questions from registration. Added the mentor booking page (WIP). Updated the affected pages, inconsistencies, and open questions. | Aleksandre Nadirashvili |
| 0.6 | 2026-10-24 | Synced with the updated Excel (2026-10-24). Removed `User.startup_count`. Changed `News.is_active` to `is_primary`. Added the `Tag` and `News_Tag` tables. Marked as nullable: Toolkit Glossary and Category `date_modified`, and User Experience `title`/`description`. Added the My Startups page and the `/MyStartups` route. Noted the deleted "Extra Info - Devs" sheet and the emptied "Black Sheet". Updated inconsistencies and open questions. | Aleksandre Nadirashvili |
| 0.7 | 2026-10-24 | Project renamed from MentorBooking to Startup.Lab (Q-GEN-1). | Aleksandre Nadirashvili |
| 0.8 | 2026-11-05 | Added `User.is_investor` and the investor role. Renamed `User_Checklist` to `Toolkit_Checklist_Progress`. Added `Startup Checklist` and `Startup_Checklist_Progress`. Toolkit Document `address_key` became `url` (links, not files). Removed Toolkit Glossary `address_key`. Added routes `/Toolkit/Checklist`, `/Toolkit/Documents`, `/Toolkit/Glossary`. The common layout uses a sidebar instead of the header. Updated inconsistencies and open questions. | Aleksandre Nadirashvili |
| 0.9 | 2026-11-08 | Added Section 7.4: any founder or an admin can edit and delete a startup. Users and startups can be soft or hard deleted (which one the website uses is Q-DATA-9). Other tables with `is_active` are only soft deleted, the rest only hard deleted. A startup left with no active founders becomes inactive. Highlighted startups are skipped for now; a `Highlighted Startup` table is planned (Section 6.9). Answered Q-SU-4 and Q-DATA-5; partly answered Q-ROLE-4, Q-SU-9 and Q-AR-1; added Q-DATA-9. | Aleksandre Nadirashvili |
| 0.10 | 2026-11-25 | Added nullable `role` on `User_Startup`: the person's role in that startup (for example founder, CEO, or CTO). It is separate from the account roles in Section 7.1. | Aleksandre Nadirashvili |
| 0.11 | 2026-12-02 | `User.surname` is optional. A blank surname is stored as null. | Aleksandre Nadirashvili |
| 0.12 | 2026-12-01 | Answered Q-PR-2: startups are created and edited on My Startups (`/MyStartups/New`, `/MyStartups/{id}/Edit`). | Nikoloz Khidasheli |
| 0.13 | 2026-12-01 | Answered Q-AR-1 for founders (inactive users are archived, shown by name only) and Q-AR-2 (`/Archive` has Startups and Founders tabs). | Nikoloz Khidasheli |
| 0.14 | 2026-12-01 | Answered Q-SU-16: the startup checklist is on `/MyStartups/{id}/Checklist`, private to the startup's founders and admins, and any co-founder can mark items. | Nikoloz Khidasheli |
| 0.15 | 2026-12-03 | Answered Q-ROLE-6 (and the open part of Q-TK-4): every Toolkit page needs login. | Nikoloz Khidasheli |
| 0.16 | 2026-12-05 | PR review: added `startup.creator_id` and the creator rules (Section 7.4); `startup_photo.is_primary` is the cover photo. Answered Q-SU-2 and Q-DATA-2, partly answered Q-SU-8 (file types, sizes and limits). | Nikoloz Khidasheli |
| 0.17 | 2026-12-05 | Q-SU-16: the startup checklist moved from the edit page to the startup page (`/Startups/{id}`), still visible and tickable only by the team and admins. | Nikoloz Khidasheli |
| 0.18 | 2026-12-05 | Q-SU-8: cover photos are also limited to 40 megapixels. | Nikoloz Khidasheli |
| 0.19 | 2026-12-09 | Admin area at `/Admin`: users, startups, news, toolkit, both checklists, categories, tags, Privacy Policy and FAQ. The pathway is the general toolkit checklist. Toolkit and news videos are links. Answered Q-ROLE-4, Q-TK-1, Q-TK-3, Q-TK-9, Q-NEWS-3 and Q-PRIV-1. Added `/FAQ`. | Aleksandre Nadirashvili |
| 0.20 | 2026-12-14 | Answered Q-AUTH-6 (email confirmation) and Q-AUTH-7 (forgot password and how email is sent), added Q-AUTH-9 (two-factor login with an emailed code, required for everyone), and partly answered Q-TECH-6 (rate limits on the account forms). | Nikoloz Khidasheli |
| 0.21 | 2026-12-15 | Added and answered Q-AUTH-10 (log in and register with Google). | Nikoloz Khidasheli |
| 0.22 | 2026-12-16 | Added the `Booking` table (Section 6.10) and `BookingService`. A user requests a mentor; the mentor accepts (and sets the duration and meeting place), declines, cancels, or moves the session. Answered Q-BOOK-3, Q-BOOK-4, Q-BOOK-6, Q-BOOK-7, Q-BOOK-8, and Q-BOOK-15, and partly answered Q-BOOK-12 and Q-BOOK-14. | Aleksandre Nadirashvili |
| 0.23 | 2026-12-16 | The public name is PurpleLab (Q-GEN-1). Code, the project file, and the GitHub repository stay Startup.Lab. | Aleksandre Nadirashvili |
| 0.24 | 2026-12-17 | Built the Landing page from the Figma design. Added the `site_text` and `residency_step` tables (Section 6.11) with the page's texts, `startup.status_label`, and seeded the startups Thalio and SabaiJob (no founders yet) and the mentor Ivan Bilugan (no email yet). `user.email` may be null. Answered Q-CREW-5. Later the same PR (2026-12-21) moved the hero shortcut cards into a column on the right and replaced "Meet the Crew" with the About Us introduction. | Nikoloz Khidasheli |
| 0.25 | 2026-12-21 | Every page uses the home page's look (Section 5): icon sidebar, purple header band, Bootstrap restyled to the design's colors, font and rounded cards. The site name is Startup.Lab again (Q-GEN-1). | Nikoloz Khidasheli |

---

## 11. Open Questions

These don't block the folder structure. They will be answered when each feature is built. Answer format: "Q-GEN-1: …".

### 11.1 General / product
- ~~**Q-GEN-1:** What is the official product name?~~ **Answered (2026-12-16):** PurpleLab on the site. The code and repository stay Startup.Lab. **Changed (2026-12-21):** the site says Startup.Lab everywhere, to match the Figma design.
- **Q-GEN-2:** Is this for Harbour.Space (domain `incubation.harbour.space`)? Who is the organization behind it?
- **Q-GEN-3:** What does "Done" in the Pages sheet mean: wireframe designed, requirements final, or something else?
- **Q-GEN-4:** Are Profile, Settings, and My Startups in scope for the first version? They have no status.
- **Q-GEN-5:** Is there an MVP / first-release scope, and what's in it? Is anything "optional" besides Investors?
- **Q-GEN-6:** Are there designs (Figma etc.) beyond the Excel wireframes, or does the Excel define the layout?
- **Q-GEN-7:** What goes in the Header (4 items), Nav Bar, and Footer (4 items)? **Partly answered (v0.8):** a sidebar replaces the header and nav bar (Section 5.3). Footer content is still open.
- **Q-GEN-8:** What text/content goes in "About Startup.Lab", "Residency & Journey", About Us, and Privacy Policy? Will you provide it, or should it be placeholder text?
- **Q-GEN-9:** What does "Residency & Journey" mean for this program?
- **Q-GEN-10:** In the 2026-10-24 Excel, the "Extra Info - Devs" sheet is deleted and the "Black Sheet" is empty ("Sheet23"). Was that intended? Does their earlier content (tech stack, layers, requirements, feature map) still apply?

### 11.2 Tech
- **Q-TECH-1:** .NET 9.0 (Excel) or .NET 10 (current project)?
- **Q-TECH-2:** Where will it be hosted, and where will the PostgreSQL database run?
- **Q-TECH-3:** Should ASP.NET Core Identity be used for authentication (the Excel recommends "Identity or a trusted provider")? Is any external login wanted (Google, university SSO)?
- **Q-TECH-4:** Is there a front-end CSS framework preference (Bootstrap is in the template, Tailwind, none)?
- **Q-TECH-5:** Are expected traffic and response-time targets known? (This question is open in the sheet.)
- **Q-TECH-6:** Which endpoints need rate limits, and with what limits? (Also open in the sheet.) **Partly answered (2026-12-14):** the account forms are limited per IP address. Forms that send an email (register, forgot password, new confirmation link, new login code) allow 10 tries per 15 minutes; login, the login code and the reset form allow 30. The same kind of email goes to one account at most once a minute.
- **Q-TECH-7:** Which testing level is required now: unit, integration, end-to-end?
- **Q-TECH-8:** Supported browsers/devices? Must it be mobile-responsive?
- **Q-TECH-9:** Languages: English only? Any time zone requirement for bookings?

### 11.3 Authentication and registration
- **Q-AUTH-1:** The User table has no password/security fields. Should Identity's own tables hold them, with `User` as a profile table linked to them?
- **Q-AUTH-2:** Does "Tvali" next to the password fields mean a show/hide-password ("eye") toggle?
- ~~**Q-AUTH-3:** What does "found" next to "Are you a founder" mean?~~ **Obsolete (v0.5):** the question was removed from registration.
- ~~**Q-AUTH-4:** Can a user be both a founder and a mentor?~~ **Answered (v0.5):** yes. Every user is a founder, and a mentor is a user with `is_mentor = true`.
- ~~**Q-AUTH-5:** If someone ticks "Are you a mentor", are they a mentor immediately, or does an admin have to approve them?~~ **Answered (v0.5):** there is no checkbox; only an admin can give the mentor role.
- ~~**Q-AUTH-6:** Is email confirmation required at registration?~~ **Answered (2026-12-14):** yes. Register emails a link that works for 24 hours, and login waits until the email is confirmed. Accounts made before this count as confirmed.
- ~~**Q-AUTH-7:** How should Forgot Password work (email reset link)? Which email service should send it?~~ **Answered (2026-12-14):** `/ForgotPassword` emails a reset link that works for 10 minutes and only once. The page gives the same answer whether or not the email has an account. Deactivated accounts get no link. A reset logs out every device within a minute and emails a "password changed" notice. Email is sent over SMTP: Mailpit locally, the team's Gmail for testing, and a mail provider with our own domain later.
- **Q-AUTH-9 (answered 2026-12-14):** Two-factor login is required for every account, admins included. After the password, the site emails a 6-digit code that works for 5 minutes and only once. "Remember this device" skips the code in that browser for 30 days, until the password is reset. Five wrong codes pause the login for 5 minutes. Change password on Settings and a lockout for wrong passwords are separate work (Q-PR-3).
- **Q-AUTH-10 (answered 2026-12-15):** Users can log in and register with "Continue with Google", and any Google account works. Only an email that Google has checked is used. The first Google login links to the account with the same email and emails a "Google sign-in was added" notice. If that account never confirmed its email, the Google user takes it over and its password is removed. Without a matching account, the Login page first asks "Create an account?" and the user must tick "I agree to the Privacy Policy"; from the Register page the account is made right away, and a note under the button says that continuing means agreeing to the Privacy Policy. The email-and-password Register form has the same required Privacy Policy box. A new account has the email already confirmed and the name from Google. Normal users skip the emailed code after Google; admins still need it, unless the device was remembered. Deactivated accounts can't log in with Google. A Google-only user can set a password with Forgot password. Unlinking Google from Settings is later work (Q-PR-3).
- **Q-AUTH-8:** Can anyone register, or only students/people with a specific email domain?

### 11.4 Roles and permissions
- ~~**Q-ROLE-1:** Please confirm the full list of roles.~~ **Answered (v0.5):** visitor, user (= founder), mentor, admin. Investor added in v0.8 (`User.is_investor`); what investors can do is Q-INV-1.
- ~~**Q-ROLE-2:** How is "mentor" stored?~~ **Answered (v0.5):** `User.is_mentor`.
- ~~**Q-ROLE-3:** Are crew members/mentors users who log in, or only admin-managed profiles?~~ **Answered (v0.5):** they are users who log in. The `Crew Member` table is removed.
- ~~**Q-ROLE-4:** What can an admin do besides giving the mentor role (decided in v0.5)? Is an admin panel needed (manage users, startups, news, toolkit, categories), and what is its route? It isn't in the pages list.~~ **Answered (2026-12-09):** `/Admin`. An active admin can give or remove the mentor, investor and admin roles, deactivate, reactivate or permanently delete a user (not themselves, and not the last active admin), and manage startups the same way a creator can, including the permanent delete. They also add and edit news (including the featured item, tags, photos and video links), toolkit videos, documents and glossary, both checklists, categories, tags, the Privacy Policy and the FAQ. The first admin is the account named in `Admin:BootstrapEmail`, and only when no admin exists yet.
- ~~**Q-ROLE-5:** What can a logged-in non-founder, non-mentor user do?~~ **Obsolete (v0.5):** every user is a founder.
- ~~**Q-ROLE-6:** "public/user required" on the Toolkit: which parts are public and which need login?~~ **Answered (2026-12-03):** the whole Toolkit needs login. Visitors are sent to `/Login`, and the Toolkit link is shown only to signed-in users.
- **Q-ROLE-7:** Can an admin remove the mentor role again? If so, what happens to that mentor's existing bookings?
- **Q-ROLE-8:** Can an admin give or remove the admin role, or is `is_admin` set only directly in the database?

### 11.5 Startups
- ~~**Q-SU-1:** Who can create a startup? Only users with `is_founder`?~~ **Answered (v0.5):** any user (there is no `is_founder` any more).
- ~~**Q-SU-2:** Can a startup have multiple founders (`User_Startup` suggests yes)? How are co-founders added: invitation, search, approval?~~ **Answered (2026-12-05):** yes. The creator adds them by their account email, with a role (Section 7.4).
- **Q-SU-3:** Does an admin need to approve a startup before it is public?
- ~~**Q-SU-4:** Who can edit or delete a startup: any co-founder, only the creator, an admin?~~ **Answered (v0.9):** any of its founders and any admin (Section 7.4).
- **Q-SU-5:** What fields go in the "Info" section beyond name and description (stage, year, industry, team size, etc.)?
- **Q-SU-6:** Where does the startup's "Contact Info" come from: the founders' User Contact, or a separate startup contact?
- **Q-SU-7:** "Website Link whatever it is": is that a single main link or multiple links (the `Startup Link` table allows many)?
- **Q-SU-8:** What are the allowed file types and size limits for photos, videos, and documents? Are videos uploaded files or links (YouTube, etc.)? **Partly answered (2026-12-05):** cover photo: JPG, PNG or WebP up to 5 MB and 40 megapixels, cropped to 16:9 and resized to 1200 x 675 JPEG. Documents: PDF, Word, PowerPoint or Excel up to 10 MB, checked by extension and file content, downloadable by everyone. At most 20 documents, 20 links and 20 team members per startup. Other photos and videos are still open.
- **Q-SU-9:** What makes a startup "Highlighted" on the Landing page? There is no field for it. **Partly answered (v0.9):** skipped for now. Later a `Highlighted Startup` table will list the startup ids to highlight (Section 6.9). Who manages that list is still open.
- **Q-SU-10:** What does "Filter by founders" look like: a dropdown, multi-select, or search?
- **Q-SU-11:** What does the search bar search: name, description, founder, categories?
- **Q-SU-12:** How many startups per page? Should the list be paginated?
- ~~**Q-SU-13:** What should happen to `startup_count`?~~ **Answered (2026-10-24):** removed from User. Calculate it from `User_Startup`.
- **Q-SU-14:** "Filter by tags" on Startups List and My Startups: should it use `Category`, or should startups also link to `Tag` (e.g. a `Startup_Tag` table)?
- **Q-SU-15:** My Startups page: does the search bar search only the user's own startups? Are inactive (`is_active = false`) startups shown there?
- ~~**Q-SU-16:** Startup checklist (added v0.8): which page shows it (Startup Details, My Startups, or both), and is progress public? Can any co-founder mark items, or only some?~~ **Answered (2026-12-01, changed 2026-12-05):** it's a section of the startup page (`/Startups/{id}`), shown only to the startup's active team members and admins, and any of them can tick items. Other visitors don't see it, so progress stays private.

### 11.6 Founders
- ~~**Q-FD-1:** Is the Founders List only users with `is_founder = true`?~~ **Answered (v0.5):** `is_founder` is removed; the list shows users (see Q-FD-7 for mentors).
- **Q-FD-2:** What "Info about founder" is shown beyond name, surname, and description (university, program, year, skills)?
- **Q-FD-3:** What is `contact_info` in User Contact: free text, or typed (email, phone, LinkedIn, etc.)? Can there be many per user?
- **Q-FD-4:** Can a user have multiple photos (the table allows it), or only one profile photo?
- **Q-FD-5:** What does the founder search bar search?
- **Q-FD-6:** Should founders' email/contact be visible to the public or only to logged-in users?
- **Q-FD-7:** Do mentors also appear in the Founders List, or only in the crew/mentor sections? Should users with no startups appear?
- **Q-FD-8:** Are `User Experience` entries shown on the Founder Details page for every user, or only for mentors? In what order (there is no `display_order`)?

### 11.7 Archive
- **Q-AR-1:** What puts a startup/founder in the Archive: `is_active = false`? Graduated? Manual action by an admin? **Partly answered (v0.9):** a startup goes to the Archive when it has `is_active = false`. That happens when a founder or an admin soft deletes it, or automatically when it has no active founders left (Section 7.4). **Answered for founders (2026-12-01):** an inactive user (`is_active = false`) is in the Archive, shown by name only with no link to their profile.
- ~~**Q-AR-2:** What does the Archive page look like? The sheet is empty. Is it the same as the lists, with tabs for Startups and Founders?~~ **Answered (2026-12-01):** yes, `/Archive` has a Startups tab and a Founders tab (`?tab=founders`), each with a search.
- **Q-AR-3:** Are archived startups/founders still visible on their detail pages?

### 11.8 News / Update feed
- **Q-NEWS-1:** Are "Update feed", "News Feed", and "News" the same feature?
- **Q-NEWS-2:** Is "main news" / "thumbnail" a featured top news item chosen with `News.is_primary` (added 2026-10-24)? Can only one news item be primary at a time?
- ~~**Q-NEWS-3:** Who creates news: admins only, or founders too (startup updates)?~~ **Answered (2026-12-09):** admins only, at `/Admin/News`. They can add, edit and delete items, choose the featured item, set tags, upload photos and add video links. The description is Markdown.
- ~~**Q-NEWS-4:** "Filter by tags" for news: what tags?~~ **Answered (2026-10-24):** a separate `Tag` table, linked through `News_Tag`.
- **Q-NEWS-5:** Is there a news detail page (`/News/{id}`)? It isn't in Routes.
- **Q-NEWS-6:** Page size for news pagination?
- **Q-NEWS-7:** `News.is_active` was replaced by `is_primary` on 2026-10-24. Was removing `is_active` intended? Without it, how is a news item hidden or archived?

### 11.9 Booking
- ~~**Q-BOOK-1:** Please confirm: only founders can book?~~ **Answered (v0.5):** every user is a founder, so any logged-in user can book. Visitors are sent to login.
- **Q-BOOK-2:** Who can be booked? **Partly answered (v0.5):** mentors (`is_mentor = true`), who are the same people as crew. Investors are still open (Q-INV-1).
- ~~**Q-BOOK-3:** There is no booking table. What data does a booking need (who, with whom, date/time, duration, topic/notes, status)?~~ **Answered (2026-12-16):** the `Booking` table (Section 6.10): one user, one mentor, topic, description, start, end, duration, status (`requested`, `confirmed`, `declined`, `cancelled`), meeting place, and an optional decline reason.
- ~~**Q-BOOK-4:** How is availability defined? Does each mentor set time slots, working hours, or something else?~~ **Answered for now (2026-12-16):** a time is free when no confirmed booking overlaps it. Mentors do not publish weekly hours yet.
- **Q-BOOK-5:** What do the states mean exactly: inactive/active, busy/available ("busy until …", "available until …"), and "contact crew"?
- ~~**Q-BOOK-6:** Do bookings need approval from the mentor, or are they confirmed instantly?~~ **Answered (2026-12-16):** the mentor has to accept. A new booking is `requested`.
- ~~**Q-BOOK-7:** Can bookings be cancelled or rescheduled, and by whom?~~ **Answered (2026-12-16):** the mentor can decline a request, cancel a confirmed session, and change its start and duration. The user who asked can cancel a request or a confirmed session. Declined and cancelled bookings stay as they are.
- ~~**Q-BOOK-8:** Are sessions online or in person? Should a meeting link or location be stored?~~ **Answered (2026-12-16):** `meeting_place` is text. The mentor puts a link (Zoom, Teams, or anything else) or a room. The site does not create the meeting.
- **Q-BOOK-9:** Should emails or notifications be sent on booking, cancellation, or reminders?
- **Q-BOOK-10:** Should calendar sync (Google/Outlook) be supported?
- **Q-BOOK-11:** What text goes in "Session Guidelines"?
- **Q-BOOK-12:** Limits: maximum bookings per founder per week, session length, how far in advance? **Partly answered (2026-12-16):** a session is 15 to 180 minutes. No weekly cap yet. The start has to be in the future.
- **Q-BOOK-13:** "Booking with Crew team (Tutorials)": what does "Tutorials" mean here?
- **Q-BOOK-14:** Mentor booking page (WIP): what does it show (incoming bookings, availability settings, accept/decline), and what is its route? **Partly answered (2026-12-16):** the service can list a mentor's bookings and accept, decline, cancel, and move them. The page and its route are not built yet.
- ~~**Q-BOOK-15:** Can a mentor book a session with another mentor?~~ **Answered (2026-12-16):** yes, with a different mentor. A user cannot book themselves.

### 11.10 Founders Toolkit
- ~~**Q-TK-1:** What is a "Founder Pathway": steps, stages, text content? Who manages it?~~ **Answered (2026-12-09):** the pathway is the general toolkit checklist. `/Toolkit/Pathway` shows it (and `/Toolkit/Checklist` redirects there). Each signed-in user has their own progress. An admin adds, edits, reorders and hides the items at `/Admin/Checklists/Pathway`. It is not the startup checklist.
- **Q-TK-2:** What are "Requirements": content pages, checklist items, documents? There is no table for them.
- ~~**Q-TK-3:** Video Tutorials "(Udemy)": are they embedded Udemy links, uploaded videos, or both? What does `address_key` hold for them?~~ **Answered (2026-12-09):** they are links. `toolkit_video.address_key` was renamed to `url`. YouTube and Vimeo links are embedded; any other http or https link is shown as a link. News videos are links the same way.
- **Q-TK-4:** Are Toolkit Documents downloadable files? Public or login-only? **Partly answered (v0.8):** they are links (`toolkit_document.url`) on their own page, `/Toolkit/Documents`. Login-only, like the rest of the Toolkit (Q-ROLE-6).
- ~~**Q-TK-5:** Glossary: why does it have `address_key`? Is it meant to be removed?~~ **Answered (v0.8):** removed.
- **Q-TK-6:** Checklist: it is per user (`Toolkit_Checklist_Progress`). The Excel says "mentor cannot checklist", but since v0.5 a mentor is also a normal user (founder). Does that rule still apply, and what happens to checklist progress when a user becomes a mentor? Are checklist items the same for everyone?
- **Q-TK-7:** Can a checklist item be un-completed?
- ~~**Q-TK-8:** Is there a separate checklist page route ("View Your Checklist Page")? It isn't in Routes.~~ **Answered (v0.8):** yes, `/Toolkit/Checklist`.
- ~~**Q-TK-9:** Who manages toolkit content: admins only?~~ **Answered (2026-12-09):** yes. Admins edit videos, documents and the glossary at `/Admin/Toolkit`. Glossary definitions are Markdown.

### 11.11 Crew / Mentors / About Us
- ~~**Q-CREW-1:** Are "Crew", "Team", and "Mentors" the same people?~~ **Answered (v0.5):** yes, users with `is_mentor = true`.
- **Q-CREW-2:** Is `/AboutUs/Team` a separate page, or a section of `/AboutUs`?
- **Q-CREW-3:** **Partly answered (v0.5):** "mentor" became `User.is_mentor`, and "experience" became the `User Experience` table. Still open: does "links" need its own field, or is `User Contact` enough?
- ~~**Q-CREW-4:** Should crew members have contact info or links like users do?~~ **Answered (v0.5):** mentors are users, so they have `User Contact` and `User Photo`.
- ~~**Q-CREW-5:** Which mentors appear in "Meet the Crew" on the Landing page: all, or selected ones?~~ **Answered (2026-12-17):** the first four mentors by name. **Changed (2026-12-21):** the Landing page has no "Meet the Crew" section for now; mentors are on About Us and the Team page. Ivan Bilugan (Incubation Lead) was added as a mentor without an email; an email can be set later, and he can't log in until then.

### 11.12 Investors (Optional)
- **Q-INV-1:** Are Investors in scope now or later? If in scope: are they users or admin-managed profiles, and what can they do (view startups, be booked)? **Partly answered (v0.8):** investors are users with `is_investor = true`, set by an admin. What they can do, including booking, is still open.

### 11.13 Profile and Settings
- **Q-PR-1:** What is on the Profile page: edit own info/photo/contacts/experience? ("my startups" is a separate page since 2026-10-24.)
- ~~**Q-PR-2:** Are startups created and edited from the My Startups page (`/MyStartups`)? The wireframe only shows the list.~~ **Answered (2026-12-01):** yes. `/MyStartups/New` creates a startup and `/MyStartups/{id}/Edit` edits its name, description and categories.
- **Q-PR-3:** What is on the Settings page: change password, email, delete account, notifications?
- **Q-PR-4:** Do mentors manage availability and bookings from the mentor booking page (Q-BOOK-14) or from Profile?

### 11.14 Data model
- **Q-DATA-1:** Are all columns not marked "nullable" required?
- ~~**Q-DATA-2:** What exactly is `address_key`: a file path, a cloud storage key (S3/Azure Blob), or a URL? Where will files be stored?~~ **Answered (2026-12-05):** files are stored in a local folder outside `wwwroot` (`App_Data/uploads`, or `FileStorage:RootPath` in the settings) and served by the app. `address_key` is the file's path inside that folder, for example `startups/21/documents/<random>.pdf`. Cloud storage can replace it later behind `FileStorageService`.
- **Q-DATA-3:** Should `email` be unique on User? (The Crew Member table was removed in v0.5.)
- **Q-DATA-4:** "Tags" vs "Category". **Partly answered (2026-10-24):** they are separate tables. `Tag` is for News and `Category` is for Startups. Startup tags are still open (Q-SU-14).
- ~~**Q-DATA-5:** Should deletes be soft (via `is_active`) or hard? Tables like Startup Photo have no `is_active`.~~ **Answered (v0.9):** users and startups support both. Other tables with `is_active` are only soft deleted, and tables without it are only hard deleted (Section 7.4).
- **Q-DATA-6:** **Mostly answered (2026-10-24):** Toolkit Glossary and Category `date_modified` are nullable, and User Experience `title`/`description` are nullable. Still open: should `User Experience.date_modified` be nullable like everywhere else?
- **Q-DATA-7:** Primary key type: int auto-increment or GUID?
- **Q-DATA-8:** Do you want the database naming in snake_case, as in the sheet (`user_id`), in PostgreSQL?
- **Q-DATA-9:** (added v0.9) When a user or a startup is deleted on the website, is it a soft delete (can be restored) or a hard delete (gone for good)? Both exist in the repositories (Section 7.4). Can admins choose, for example soft for founders and hard for admins?

### 11.15 Privacy and data
- ~~**Q-PRIV-1:** Who writes the Privacy Policy text?~~ **Answered (2026-12-09):** an admin, at `/Admin/Pages/privacy`. The FAQ (`/FAQ`, edited at `/Admin/Pages/faq`) works the same way. Both are Markdown.
- **Q-PRIV-2:** Is there any data retention rule (e.g. delete inactive accounts after X)?
- **Q-PRIV-3:** Can users delete their account and data?


## additional info (new updates)
currently we have left these repos:
- ToolkitVideo
- ToolkitDocument
- ToolkitGlossary

and these are what we need to change (only in documentation for now):
If user gets deleted (hard soft) we make startups which has only founder that user inactive (update is_active in startup table to false)
this does not mean that startups wont be displayed in the list. The only thing change is UI side. It should display if its active or inactive. 
add FAQ page as well: incubation.harbour.space/FAQ
glossary should also be in separate page from toolkit so another new route is being added: incubation.harbour.space/Toolkit/Glossary
we still should have hard delete for startups (only admin can access)
