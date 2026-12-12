# Finalizing Changes

> **Status:** Draft v0.1. Not started. These are the remaining product changes. They are written down here so they can be built later. Nothing in this list is implemented yet.
> Related: [`overview_documentation.md`](overview_documentation.md), [`structure_documentation.md`](structure_documentation.md).

---

## To do

- [ ] **Glossary in alphabetical order.** Show glossary entries from A to Z by the term. Remove the extra number that sets their position (`display_order`). Admins should not have to type an order when they add or edit an entry.

- [ ] **Admin is a URL only.** Take the Admin button out of the top bar. An admin still opens the area by going to `/Admin` directly. On every editable admin section, add a **Go back** button that returns to the admin dashboard (`/Admin`).

- [ ] **Rename the product to PurpleLab.** The name shown on the site is PurpleLab, not Startup.Lab. This is the public name (title, header, footer, and the About text). The code folders and the GitHub repository stay as they are until a later decision.

- [ ] **One page for startups and founders, with two hero sections.** Replace the separate entry points with one page that has two sections:
  - **Hero startups:** up to 5 startups. An admin chooses which ones appear here.
  - **Hero founders:** up to 5 founders, chosen the same way as the hero startups.
  - A **Show all startups** button opens the current Startups list (`/Startups`).
  - A **Show all founders** button opens the current Founders list (`/Founders`).
  - Those two list pages stay as they are. Only the front page that introduces them changes.

---

## Change log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-12-12 | First list: alphabetical glossary, admin by URL with a back button, PurpleLab name, and the combined startups and founders page. | Aleksandre Nadirashvili |
