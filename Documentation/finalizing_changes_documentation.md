# Finalizing Changes

> **Status:** Done, 2026-12-16.
> Related: [`overview_documentation.md`](overview_documentation.md), [`structure_documentation.md`](structure_documentation.md).

---

## To do

- [x] **Glossary in alphabetical order.** Entries are shown from A to Z by the term. The admin form no longer asks for a position number.

- [x] **Admin is a URL only.** The Admin button is gone from the top bar. Open `/Admin` directly. Each admin section has a **Go back** button to the dashboard.

- [x] **Rename the product to PurpleLab.** The name on the site (title, header, footer, Google sign-up, and the default About text) is PurpleLab. The project folder, `Startup.Lab.csproj`, and the GitHub repository are unchanged.

- [x] **One page for startups and founders, with two hero sections.** `/Community` shows up to five startups and up to five founders. An admin chooses them at `/Admin/Hero`. **Show all startups** opens `/Startups`. **Show all founders** opens `/Founders`.

- [ ] **A picture for each page's header.** For now every purple header band uses the home page's hero photo (`wwwroot/images/landing/hero-bangkok.jpg`), drawn in purple. Startup pages already use their own cover. Each section should get a photo that fits its name, for example: Startups (a team at work), Founders (people), News (an event), Toolkit (a desk with notes), Booking / Office Hours (a mentoring session), About Us (`campus.jpg`), Archive (shelves or boxes), Admin (no photo). A page sets `ViewData["BandImage"]` to its picture's address; the layout draws it in purple, so any colour photo works.

---

## Change log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-12-12 | First list: alphabetical glossary, admin by URL with a back button, PurpleLab name, and the combined startups and founders page. | Aleksandre Nadirashvili |
| 0.2 | 2026-12-16 | All four items are built. | Aleksandre Nadirashvili |
| 0.3 | 2026-12-24 | Open item: a fitting picture for each page's header (the hero photo is used everywhere for now). | Aleksandre Nadirashvili |
