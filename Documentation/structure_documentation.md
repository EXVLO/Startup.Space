# Project Structure Documentation

> **Status:** Draft v0.48. This is the planned structure. Built so far: the admin area (`Controllers/Admin/` at `/Admin`, `Services/Admin/`, `Services/SitePages/`, `Services/Markdown/`), the test project (`UnitTests/`, service tests in `UnitTests/ServicesTest/`), the data model (`Models/Entities/`, `Data/`), the repository groups, `Services/Users/` (`IUserService`), `Services/Account/` (`IAccountService`), `Services/Email/` (`IEmailSender`, `IEmailQueue`), `Controllers/Home/` (the Landing page at `/`, `Services/Landing/`), `Controllers/Account/` (`/Login`, `/Login/Code`, `/Login/Google`, `/Login/Google/Register`, `/Register`, `/Logout`, `/ConfirmEmail`, `/ForgotPassword`, `/ResetPassword`), `Controllers/Users/` (`/Profile`, `/Settings`), `Services/Toolkit/` (`IToolkitService`), `Services/ToolkitChecklists/` (`IToolkitChecklistService`), `Services/Categories/` (`ICategoryService`), `Services/NewsItems/` (`INewsService`), `Controllers/News/` (`/News`), `Services/Startups/` (`IStartupService`), `Controllers/Startups/` (`/Startups`, `/Startups/{id}`), `Services/Founders/` (`IFounderService`), `Controllers/Founders/` (`/Founders`, `/Founders/{id}`), `Controllers/MyStartups/` (`/MyStartups`, `/MyStartups/New`, `/MyStartups/{id}/Edit`), `Services/StartupChecklists/` (`IStartupChecklistService`), `Services/FileStorage/` (`IFileStorageService`), `Services/Mentors/` (`IMentorService`), `Controllers/AboutUs/` (`/AboutUs`, `/AboutUs/Team`), `Services/Archive/` (`IArchiveService`), `Controllers/Archive/` (`/Archive`), `Controllers/Toolkit/` (`/Toolkit`, `/Toolkit/Videos`, `/Toolkit/Documents`, `/Toolkit/Glossary`, `/Toolkit/Pathway`), `Controllers/Booking/` (`/Booking`), `Services/Community/` (`IHeroService`, `/Community` and `/Admin/Hero`), and dependency injection (`Extensions/`). Everything else is still planned.
> Requirements, data model, and open questions live in [`overview_documentation.md`](overview_documentation.md). Question IDs (for example Q-BOOK-3) refer to the Open Questions section there.
> How code is written (comments, naming, spacing) is in [`coding_style_documentation.md`](coding_style_documentation.md).
> How to run the database and try the pages is in [`local_testing_documentation.md`](local_testing_documentation.md).

---

The layer order follows Section 3.1 of the overview: **Controller -> Service -> Repository -> EF Core (DbContext) -> PostgreSQL**, with Razor views rendered by controllers.

## 1. Conventions

- **Namespaces start with `StartupLab`** and follow the folder (`StartupLab.Services.Users`, `StartupLab.Models.Entities`). Don't use `Startup.Lab`: a root namespace named `Startup` hides the `Startup` entity class (error CS0118).
- **One class or interface per file.** The file name matches the type name (`UserService.cs` contains `UserService`).
- **One folder per group** in `Controllers/`, `Services/`, and `Repositories/`. The folder is plural when the singular name would hide an entity (`Users/`, not `User/`, same rule as `NewsItems/`).
- **Interfaces in an `Interfaces/` subfolder** of that service or repository group. Each implementation has its own interface (`IUserService` / `UserService`). Controllers have no interfaces.
- **Controllers depend only on service interfaces.** Services depend only on repository interfaces. Repositories are the only layer that uses the `DbContext`.
- **Entities (database tables) and ViewModels (page data) are separate.** Views never receive entities directly.
- **One folder per entity group in `Repositories/`.** Join tables stay with their main entity (`Startups/` also handles `UserStartup` and `StartupCategory`). Child tables that a user adds, changes and deletes on their own, such as photos, contacts and links, get their own group (`UserPhotos/`, `StartupLinks/`), so each repository stays small.
- **Each group has a read repository and a write repository** (`UserReadRepository` / `UserWriteRepository`), each with its own interface in the group's `Interfaces/` subfolder. Read repositories only run no-tracking queries. A service depends only on the side it needs, so read-only services never see write methods.
- **A group folder must not have the same name as an entity.** A folder named `News` creates the namespace `StartupLab.Repositories.News`, which hides the `News` entity (error CS0118, same as `Startup` above). The News group therefore uses `NewsItems/`.
- **Dependency injection:** every interface/implementation pair is registered in `AddApplicationServices` in `Extensions/ServiceCollectionExtensions.cs`, and `Program.cs` calls it after registering the database. Everything is registered as scoped, because repositories use the scoped `DbContext`.

## 2. Folder tree

Items marked **(pending)** depend on an open question and may change or be removed.

```
Startup.Lab/
├── Startup.Lab.csproj               # RootNamespace = StartupLab
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
│
├── Controllers/                     # one folder per area, same as Repositories/; no Interfaces/ folder
│   ├── Home/                        # / (Landing), /PP (Privacy and Policy)
│   │   └── HomeController.cs
│   ├── Account/                     # /Login, /Login/Code, /Register, /Logout, /ConfirmEmail, /ForgotPassword, /ResetPassword
│   │   ├── AccountController.cs     # register, login with the emailed code, logout, activate
│   │   ├── EmailConfirmationController.cs  # the link from the register email, and asking for a new one
│   │   └── PasswordResetController.cs      # forgot password and the reset link
│   ├── Users/                       # /Profile, /Settings (not "User/")
│   │   ├── CurrentUser.cs           # signed-in user id from the authentication cookie
│   │   ├── ProfileController.cs
│   │   └── SettingsController.cs
│   ├── Startups/                    # /Startups, /Startups/{id}
│   │   └── StartupsController.cs
│   ├── Founders/                    # /Founders, /Founders/{id}
│   │   └── FoundersController.cs
│   ├── News/                        # /News (folder name is the page, the entity stays NewsItems in repositories)
│   │   └── NewsController.cs
│   ├── AboutUs/                     # /AboutUs, /AboutUs/Team
│   │   └── AboutUsController.cs
│   ├── MyStartups/                  # /MyStartups, /MyStartups/New, /MyStartups/{id}/Edit (info, cover, documents, links, team), archive (uses StartupService)
│   │   └── MyStartupsController.cs
│   ├── Booking/                     # /Booking
│   │   └── BookingController.cs
│   ├── Community/                   # /Community: up to five highlighted startups and five highlighted founders
│   │   └── CommunityController.cs
│   ├── Admin/                       # /Admin: users, startups, news, toolkit, both checklists, categories, tags, pages, community hero
│   ├── Archive/                     # /Archive (Startups and Founders tabs)
│   │   └── ArchiveController.cs
│   └── Toolkit/                     # /Toolkit, /Toolkit/Videos, /Toolkit/Documents, /Toolkit/Glossary, /Toolkit/Pathway (the general checklist); /Toolkit/Checklist redirects there; login required
│       └── ToolkitController.cs
│
├── Models/
│   ├── Entities/                    # one class per database table (Section 6)
│   │   ├── User.cs                  # includes IsMentor, IsInvestor, IsAdmin (no IsFounder)
│   │   ├── UserPhoto.cs
│   │   ├── UserContact.cs
│   │   ├── UserExperience.cs
│   │   ├── Startup.cs
│   │   ├── StartupPhoto.cs
│   │   ├── StartupVideo.cs
│   │   ├── StartupDocument.cs
│   │   ├── StartupLink.cs
│   │   ├── StartupChecklist.cs      # one shared list for every startup
│   │   ├── StartupChecklistProgress.cs  # join table (startup progress)
│   │   ├── Category.cs
│   │   ├── StartupCategory.cs       # join table
│   │   ├── Tag.cs
│   │   ├── NewsTag.cs               # join table
│   │   ├── UserStartup.cs           # join table; Role is the person's role in that startup
│   │   ├── News.cs
│   │   ├── NewsPhoto.cs
│   │   ├── NewsVideo.cs
│   │   ├── ToolkitVideo.cs
│   │   ├── ToolkitDocument.cs
│   │   ├── ToolkitGlossary.cs
│   │   ├── ToolkitChecklist.cs
│   │   ├── ToolkitChecklistProgress.cs  # join table (user progress)
│   │   └── Booking.cs               # one user and one mentor; status, start, end, duration, meeting place
│   │
│   └── ViewModels/                  # data passed to Razor views, grouped by page
│       ├── ErrorViewModel.cs        # already exists in Models/, will be moved here
│       ├── Account/
│       │   ├── LoginViewModel.cs
│       │   ├── LoginCodeViewModel.cs
│       │   ├── RegisterViewModel.cs
│       │   ├── ForgotPasswordViewModel.cs
│       │   ├── ResetPasswordViewModel.cs
│       │   └── AccountMessageViewModel.cs  # short pages like "Check your email"
│       ├── Home/
│       │   └── LandingViewModel.cs
│       ├── Startups/
│       │   ├── StartupListViewModel.cs
│       │   ├── StartupCardViewModel.cs
│       │   ├── StartupDetailsViewModel.cs
│       │   ├── StartupFounderViewModel.cs   # one founder in "Who did it"
│       │   ├── StartupMediaItemViewModel.cs # one photo, video or document
│       │   ├── StartupLinkViewModel.cs
│       │   ├── StartupDocumentViewModel.cs  # title and download address
│       │   ├── StartupCreateViewModel.cs    # create form on My Startups (files are sent next to it)
│       │   ├── StartupEditViewModel.cs      # edit page: info, cover, documents, links, team
│       │   ├── StartupFormViewModel.cs      # name, description and categories (the Info section)
│       │   ├── StartupChecklistViewModel.cs # startup checklist with this startup's progress (section of /Startups/{id}, team only)
│       │   └── StartupChecklistItemViewModel.cs
│       ├── MyStartups/
│       │   └── MyStartupsViewModel.cs       # own startup cards, search, category filter (Q-SU-14)
│       ├── Founders/
│       │   ├── FounderListViewModel.cs
│       │   ├── FounderCardViewModel.cs
│       │   ├── FounderDetailsViewModel.cs
│       │   └── FounderExperienceViewModel.cs
│       ├── News/
│       │   ├── NewsListViewModel.cs
│       │   ├── NewsCardViewModel.cs
│       │   ├── NewsDetailsViewModel.cs      # one news item with photos, videos and tags (for editing)
│       │   └── NewsMediaItemViewModel.cs    # one photo or video
│       ├── AboutUs/
│       │   ├── AboutUsViewModel.cs
│       │   └── MentorCardViewModel.cs       # also used by Landing "Meet the Crew"
│       ├── Booking/
│       │   ├── BookingViewModel.cs
│       │   └── MentorBookingViewModel.cs    # mentor booking page (pending: Q-BOOK-14)
│       ├── Admin/
│       │   └── UserRoleViewModel.cs         # list users, toggle mentor role (pending: Q-ROLE-4)
│       ├── Categories/
│       │   ├── CategoryItemViewModel.cs
│       │   └── TagItemViewModel.cs
│       ├── Archive/
│       │   ├── ArchiveViewModel.cs
│       │   ├── ArchiveTab.cs                # Startups or Founders
│       │   └── ArchivedFounderViewModel.cs  # name and surname only
│       ├── Toolkit/
│       │   ├── ToolkitViewModel.cs
│       │   ├── ToolkitVideosViewModel.cs
│       │   ├── ToolkitVideoItemViewModel.cs
│       │   ├── ToolkitPathwayViewModel.cs
│       │   ├── ToolkitDocumentsViewModel.cs
│       │   ├── ToolkitDocumentItemViewModel.cs
│       │   ├── ToolkitGlossaryViewModel.cs
│       │   ├── ToolkitGlossaryEntryViewModel.cs
│       │   ├── ToolkitChecklistViewModel.cs
│       │   └── ToolkitChecklistItemViewModel.cs
│       ├── Profile/
│       │   └── ProfileViewModel.cs
│       ├── Settings/
│       │   └── SettingsViewModel.cs
│       └── Shared/
│           └── PagedResultViewModel.cs      # pagination (Section 3.3 "Pagination and limits")
│
├── Services/                        # one folder per area, same as Repositories/; Interfaces/ inside the group
│   ├── Users/                       # profile, photo, contacts, experience, deactivate and hard delete (not "User/")
│   │   ├── Interfaces/
│   │   │   └── IUserService.cs
│   │   ├── PhotoChange.cs           # result of setting a photo: saved or not, and the previous address key
│   │   └── UserService.cs
│   ├── Account/                     # register, login with an emailed code or Google, logout, email confirmation, password reset
│   │   ├── Interfaces/
│   │   │   └── IAccountService.cs
│   │   ├── AccountResult.cs         # success, or messages safe to show on the form; also "needs the code" or "confirm your email"
│   │   ├── AccountService.cs
│   │   ├── EmailCodeTokenProvider.cs         # 6-digit login codes: 5 minutes, used once, only a hash is stored
│   │   └── EmailConfirmationTokenProvider.cs # confirmation links that work for 24 hours
│   ├── Email/                       # sending email over SMTP (MailKit), in the background
│   │   ├── Interfaces/
│   │   │   ├── IEmailSender.cs
│   │   │   └── IEmailQueue.cs
│   │   ├── AccountEmails.cs         # the texts of the account emails, including "Google sign-in was added"
│   │   ├── EmailBackgroundService.cs  # sends queued emails one by one
│   │   ├── EmailMessage.cs
│   │   ├── EmailOptions.cs          # the "Email" settings: from address, link address, SMTP server
│   │   ├── EmailQueue.cs
│   │   └── SmtpEmailSender.cs
│   ├── Startups/                    # list, details, My Startups; member/creator/admin-checked changes
│   │   ├── Interfaces/
│   │   │   └── IStartupService.cs
│   │   ├── NewStartup.cs            # everything the create form sends
│   │   ├── StartupChange.cs         # result of a change: saved, not found, not allowed, or what was wrong
│   │   ├── StartupCreateResult.cs   # new startup id, or the message to show
│   │   ├── StartupLimits.cs         # 20 documents, 20 links, 20 team members per startup
│   │   ├── StartupRoles.cs          # suggested roles (CEO, CTO, ...) and the 50-character limit
│   │   └── StartupService.cs
│   ├── Founders/                    # founder list and details (active accounts marked as users; PublicFounder decides who is shown)
│   │   ├── Interfaces/
│   │   │   └── IFounderService.cs
│   │   └── FounderService.cs
│   ├── NewsItems/                   # news list, featured item, tags, photos and videos (not "News/", same reason as the repository group)
│   │   ├── Interfaces/
│   │   │   └── INewsService.cs
│   │   └── NewsService.cs
│   ├── Mentors/                     # mentors for About Us, Team and (later) Landing "Meet the Crew"
│   │   ├── Interfaces/
│   │   │   └── IMentorService.cs
│   │   └── MentorService.cs
│   ├── Admin/                       # who is an admin, user roles, activate, deactivate and delete; the first admin comes from Admin:BootstrapEmail
│   ├── Categories/                  # startup categories and news tags; no controller of its own
│   │   ├── Interfaces/
│   │   │   └── ICategoryService.cs
│   │   └── CategoryService.cs
│   ├── Toolkit/                     # videos (links), documents (links), glossary (Markdown)
│   │   ├── Interfaces/
│   │   │   └── IToolkitService.cs
│   │   └── ToolkitService.cs
│   ├── ToolkitChecklists/           # founder checklist and each user's progress
│   │   ├── Interfaces/
│   │   │   └── IToolkitChecklistService.cs
│   │   └── ToolkitChecklistService.cs
│   ├── StartupChecklists/           # startup checklist and each startup's progress; founders and admins only
│   │   ├── Interfaces/
│   │   │   └── IStartupChecklistService.cs
│   │   └── StartupChecklistService.cs
│   ├── Bookings/                    # request, accept, decline, cancel, and move a session; page is /Booking
│   ├── Community/                   # the /Community heroes; an admin chooses them at /Admin/Hero
│   │   ├── Interfaces/
│   │   │   └── IHeroService.cs
│   │   └── HeroService.cs
│   ├── Landing/                     # the Landing page at /: texts and steps from the database, highlighted startups, About Us text
│   │   ├── Interfaces/
│   │   │   └── ILandingService.cs
│   │   ├── LandingService.cs
│   │   └── LandingTextKeys.cs       # the keys of the page texts in site_text
│   ├── Archive/                     # inactive startups, and inactive founders by name only
│   │   ├── Interfaces/
│   │   │   └── IArchiveService.cs
│   │   └── ArchiveService.cs
│   ├── FileStorage/                 # uploaded files in App_Data/uploads (outside wwwroot); address_key is the path inside it
│   ├── SitePages/                   # Privacy Policy and FAQ (Markdown stored in site_page)
│   └── Markdown/                    # turns Markdown into HTML and removes scripts, javascript links and event attributes
│       ├── Interfaces/
│       │   └── IFileStorageService.cs
│       ├── CoverImage.cs            # crop to 16:9, resize to 1200x675 JPEG (SkiaSharp); rejects images over 40 megapixels
│       ├── FileStorageService.cs
│       ├── FileUpload.cs            # an upload without IFormFile, so services don't depend on ASP.NET Core forms
│       ├── StoredFile.cs            # a file to send to the browser
│       └── UploadRules.cs           # allowed types and sizes, checked by extension and the file's first bytes
│
├── Repositories/                    # one folder per entity group; every group has the same four files as Users/
│   ├── Users/                       # User, UserExperience (mentors are users with IsMentor); soft (DeactivateAsync) and hard (DeleteAsync) delete; both deactivate startups left with no active founders
│   │   ├── Interfaces/
│   │   │   ├── IUserReadRepository.cs
│   │   │   └── IUserWriteRepository.cs
│   │   ├── UserReadRepository.cs
│   │   └── UserWriteRepository.cs
│   ├── UserPhotos/                  # UserPhoto (one photo per user; set returns the old address_key so the file can be deleted)
│   │   ├── Interfaces/
│   │   │   ├── IUserPhotoReadRepository.cs
│   │   │   └── IUserPhotoWriteRepository.cs
│   │   ├── UserPhotoReadRepository.cs
│   │   └── UserPhotoWriteRepository.cs
│   ├── UserContacts/                # UserContact (a user can have many; every change is checked against the owner)
│   │   ├── Interfaces/
│   │   │   ├── IUserContactReadRepository.cs
│   │   │   └── IUserContactWriteRepository.cs
│   │   ├── UserContactReadRepository.cs
│   │   └── UserContactWriteRepository.cs
│   ├── Startups/                    # Startup, UserStartup (founders and their role), StartupCategory; list search and filters, IsFounderAsync for permission checks, soft and hard delete
│   │   ├── Interfaces/
│   │   │   ├── IStartupReadRepository.cs
│   │   │   └── IStartupWriteRepository.cs
│   │   ├── StartupFounderRemoval.cs # shared by Startups/ and Users/: a startup left with no active founders becomes inactive (overview §7.4)
│   │   ├── StartupReadRepository.cs
│   │   └── StartupWriteRepository.cs
│   ├── StartupPhotos/               # StartupPhoto (many per startup, at most one primary; delete returns the address_key)
│   │   ├── Interfaces/
│   │   │   ├── IStartupPhotoReadRepository.cs
│   │   │   └── IStartupPhotoWriteRepository.cs
│   │   ├── StartupPhotoReadRepository.cs
│   │   └── StartupPhotoWriteRepository.cs
│   ├── StartupVideos/               # StartupVideo (delete returns the address_key)
│   │   ├── Interfaces/
│   │   │   ├── IStartupVideoReadRepository.cs
│   │   │   └── IStartupVideoWriteRepository.cs
│   │   ├── StartupVideoReadRepository.cs
│   │   └── StartupVideoWriteRepository.cs
│   ├── StartupDocuments/            # StartupDocument (delete returns the address_key)
│   │   ├── Interfaces/
│   │   │   ├── IStartupDocumentReadRepository.cs
│   │   │   └── IStartupDocumentWriteRepository.cs
│   │   ├── StartupDocumentReadRepository.cs
│   │   └── StartupDocumentWriteRepository.cs
│   ├── StartupLinks/                # StartupLink (URLs, no stored file)
│   │   ├── Interfaces/
│   │   │   ├── IStartupLinkReadRepository.cs
│   │   │   └── IStartupLinkWriteRepository.cs
│   │   ├── StartupLinkReadRepository.cs
│   │   └── StartupLinkWriteRepository.cs
│   ├── NewsItems/                   # News, NewsTag (not "News/", see Conventions); hard delete only; SetPrimaryAsync makes one item featured
│   │   ├── Interfaces/
│   │   │   ├── INewsReadRepository.cs
│   │   │   └── INewsWriteRepository.cs
│   │   ├── NewsReadRepository.cs
│   │   └── NewsWriteRepository.cs
│   ├── NewsPhotos/                  # NewsPhoto (many per news item, at most one primary; delete returns the address_key)
│   │   ├── Interfaces/
│   │   │   ├── INewsPhotoReadRepository.cs
│   │   │   └── INewsPhotoWriteRepository.cs
│   │   ├── NewsPhotoReadRepository.cs
│   │   └── NewsPhotoWriteRepository.cs
│   ├── NewsVideos/                  # NewsVideo (many per news item, at most one primary; delete returns the address_key)
│   │   ├── Interfaces/
│   │   │   ├── INewsVideoReadRepository.cs
│   │   │   └── INewsVideoWriteRepository.cs
│   │   ├── NewsVideoReadRepository.cs
│   │   └── NewsVideoWriteRepository.cs
│   ├── Categories/                  # Category (not "Category/", see Conventions); soft delete only. Startup links stay in Startups/
│   │   ├── Interfaces/
│   │   │   ├── ICategoryReadRepository.cs
│   │   │   └── ICategoryWriteRepository.cs
│   │   ├── CategoryReadRepository.cs
│   │   └── CategoryWriteRepository.cs
│   ├── Tags/                        # Tag (not "Tag/", see Conventions); soft delete only. News links stay in NewsItems/
│   │   ├── Interfaces/
│   │   │   ├── ITagReadRepository.cs
│   │   │   └── ITagWriteRepository.cs
│   │   ├── TagReadRepository.cs
│   │   └── TagWriteRepository.cs
│   ├── ToolkitVideos/               # ToolkitVideo; hard delete only (no is_active); delete returns the address_key
│   │   ├── Interfaces/
│   │   │   ├── IToolkitVideoReadRepository.cs
│   │   │   └── IToolkitVideoWriteRepository.cs
│   │   ├── ToolkitVideoReadRepository.cs
│   │   └── ToolkitVideoWriteRepository.cs
│   ├── ToolkitDocuments/            # ToolkitDocument (links, no stored file); hard delete only (no is_active)
│   │   ├── Interfaces/
│   │   │   ├── IToolkitDocumentReadRepository.cs
│   │   │   └── IToolkitDocumentWriteRepository.cs
│   │   ├── ToolkitDocumentReadRepository.cs
│   │   └── ToolkitDocumentWriteRepository.cs
│   ├── ToolkitGlossaries/           # ToolkitGlossary (term and definition); hard delete only (no is_active)
│   │   ├── Interfaces/
│   │   │   ├── IToolkitGlossaryReadRepository.cs
│   │   │   └── IToolkitGlossaryWriteRepository.cs
│   │   ├── ToolkitGlossaryReadRepository.cs
│   │   └── ToolkitGlossaryWriteRepository.cs
│   ├── ToolkitChecklists/           # ToolkitChecklist, ToolkitChecklistProgress (per user; a missing progress row means not done)
│   │   ├── Interfaces/
│   │   │   ├── IToolkitChecklistReadRepository.cs
│   │   │   └── IToolkitChecklistWriteRepository.cs
│   │   ├── ToolkitChecklistReadRepository.cs
│   │   └── ToolkitChecklistWriteRepository.cs
│   ├── StartupChecklists/           # StartupChecklist, StartupChecklistProgress (per startup; a missing progress row means not done)
│   │   ├── Interfaces/
│   │   │   ├── IStartupChecklistReadRepository.cs
│   │   │   └── IStartupChecklistWriteRepository.cs
│   │   ├── StartupChecklistReadRepository.cs
│   │   └── StartupChecklistWriteRepository.cs
│   └── Bookings/                    # Booking: one user and one mentor; hard delete is not used (status changes instead)
│
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/              # EF Core Fluent API: keys, required fields, unique values, indexes
│   │   ├── UserConfiguration.cs
│   │   ├── StartupConfiguration.cs
│   │   └── ...                      # one file per entity
│   └── Migrations/                  # generated by EF Core, never edited by hand
│
├── Extensions/
│   └── ServiceCollectionExtensions.cs   # AddApplicationServices: registers all services and repositories for DI
│
├── Views/
│   ├── Shared/                      # _Layout (sidebar, header band, footer), _Rail, _StartupCard, _PersonCard, _LinkTile, _Checklist, Error;
│   │                                #   Components/SiteFooter and AdminLink (the sidebar's Admin item)
│   ├── Home/                        # Index (Landing), Privacy
│   ├── Account/                     # Login, LoginCode, Register, Message (short pages like "Check your email")
│   ├── PasswordReset/               # ForgotPassword, ResetPassword
│   ├── Startups/                    # Index, Details
│   ├── Founders/                    # Index, Details
│   ├── News/                        # Index, _NewsCard
│   ├── AboutUs/                     # Index, Team, _MentorCard (shared card partial)
│   ├── Profile/                     # Index
│   ├── MyStartups/                  # Index, New, Edit
│   ├── Settings/                    # Index
│   ├── Booking/                     # Index, Mentor (pending: Q-BOOK-14)
│   ├── Admin/                       # Users (give mentor role) (pending: Q-ROLE-4)
│   ├── Archive/                     # Index
│   └── Toolkit/                     # Index, Videos, Pathway, Checklist, Documents, Glossary
│
└── wwwroot/                         # css (site.css: the shared look; landing.css: the home page), js, images, lib
```

## 3. What each service is responsible for

| Service | Responsibility | Uses repositories |
|---|---|---|
| `AccountService` | Register, login, and logout. Lives in `Services/Account/`. Uses ASP.NET Core Identity (`UserManager`, `SignInManager`) because the password is not a column on `User`. Email must be unique. An inactive user cannot sign in. Register emails a confirmation link and login waits for it (Q-AUTH-6). Every login needs a 6-digit code sent by email, unless the browser was remembered (Q-AUTH-9). Forgot password emails a 10-minute reset link and never shows whether an email has an account (Q-AUTH-7). "Continue with Google" links to or creates the account with the same email; admins still need the code (Q-AUTH-10) | Identity, `IEmailQueue` |
| `SmtpEmailSender` / `EmailBackgroundService` | Send email over SMTP with MailKit. Lives in `Services/Email/`. Services add emails to `IEmailQueue` and return at once; the background service sends them. The settings are the `Email` section, checked when the site starts. Passwords go in user secrets or environment variables | `EmailOptions` |
| `UserService` | Profile data, photos, contacts, experience, and deactivating or deleting the account. Lives in `Services/Users/`. `Controllers/Users/ProfileController` (`/Profile`) and `SettingsController` (`/Settings`) are the callers. The signed-in user comes from `CurrentUser`, which reads the id set by `AccountService`. Password and email changes stay open (Q-PR-3) | `IUserReadRepository`, `IUserWriteRepository`, `IUserPhotoWriteRepository`, `IUserContactWriteRepository` |
| `StartupService` | Startup list (search, filters, pagination), details with cover photo and document downloads, My Startups (list, create, edit page). Lives in `Services/Startups/`; `StartupsController` (`/Startups`, `/Startups/{id}`, `/Startups/{id}/Cover`, `/Startups/{id}/Documents/{documentId}`) and `MyStartupsController` are the callers. Content (info, categories, cover, documents, links) can be changed by any active team member or an admin; the team, roles, archiving and the creator role only by the creator or an admin (overview §7.4). Every change returns a `StartupChange`. Create checks every file and link before saving anything. Only admins hard delete; deleted files are removed from storage. 12 startups per page until Q-SU-12 is answered | `IStartupReadRepository`, `IStartupWriteRepository`, `IStartupPhotoReadRepository`, `IStartupPhotoWriteRepository`, `IStartupDocumentReadRepository`, `IStartupDocumentWriteRepository`, `IStartupLinkWriteRepository`, `ICategoryReadRepository`, `IUserReadRepository`, `IFileStorageService` |
| `FounderService` | Founder list and details. Lives in `Services/Founders/`; `Controllers/Founders/FoundersController` (`/Founders`, `/Founders/{id}`) is the caller. Lists public founders (`PublicFounder`: active accounts marked as users, mentors too, Q-FD-7, never the `Admin:BootstrapEmail` account) with a name search (Q-FD-5), 12 per page. Details show the first 3 active startups as startup cards and always a link to all of them at `/Startups?founderId=`, experience, and contacts for signed-in viewers only (Q-FD-6). Anyone who isn't a public founder returns 404 | `IUserReadRepository`, `IStartupReadRepository` |
| `NewsService` | News list (pagination, tag filter), featured news (`is_primary`), create/edit/delete, photos and videos. News is only hard deleted (no `is_active`). Lives in `Services/NewsItems/`; `Controllers/News/NewsController` (`/News`) is the caller. 12 items per page until Q-NEWS-6 is answered; the featured item shows on the first page without a tag filter. Only active tags can be used as filters or added to news. Create, edit and delete have no page yet (Q-NEWS-3, Q-ROLE-4) | `INewsReadRepository`, `INewsWriteRepository`, `INewsPhotoWriteRepository`, `INewsVideoWriteRepository`, `ITagReadRepository` |
| `MentorService` | Mentors (users with `IsMentor`) for About Us, Landing "Meet the Crew", and the booking page. Lives in `Services/Mentors/`; `Controllers/AboutUs/AboutUsController` (`/AboutUs`, `/AboutUs/Team`) is the caller. About Us shows the first 3 mentors (the wireframe), the Team page up to 100. Only active mentors are shown. Landing and Booking don't use it yet | `IUserReadRepository` |
| `AdminService` | Checks the admin role on every `/Admin` request. Gives or removes mentor, investor and admin roles, and activates, deactivates or permanently deletes a user. Also marks an account as a user, which decides whether it is shown as a founder. An admin can't remove their own admin role or delete themselves, the last active admin can't be removed, and the `Admin:BootstrapEmail` account can't be deactivated or deleted by any admin. Also lists every startup for the admin page. The first admin is the account in `Admin:BootstrapEmail`, and only when no admin exists yet | `IUserReadRepository`, `IUserWriteRepository`, `IStartupReadRepository`, `IFileStorageService` |
| `SitePageService` | Privacy Policy (`/PP`) and FAQ (`/FAQ`). An admin edits the Markdown at `/Admin/Pages` | `ISitePageReadRepository`, `ISitePageWriteRepository`, `IMarkdownRenderer` |
| `MarkdownRenderer` | Turns Markdown into HTML and removes script tags, javascript links and event attributes. Glossary definitions, news descriptions and the site pages use it | none |
| `CategoryService` | Categories (Startups) and tags (News): lists for filters (up to 200, sorted by title), and create, edit, deactivate and activate. Lives in `Services/Categories/`. It has no controller of its own: the Startups and News pages use the lists as filters, and managing them waits for the admin area (Q-ROLE-4). Assigning them to a startup or a news item stays in those repositories | `ICategoryReadRepository`, `ICategoryWriteRepository`, `ITagReadRepository`, `ITagWriteRepository` |
| `ToolkitService` | Toolkit videos, documents (links), glossary, pathways; create, edit and delete for videos, documents and glossary entries. They have no `is_active`, so they are only hard deleted. Lives in `Services/Toolkit/`; `Controllers/Toolkit/ToolkitController` is the caller. Lists are capped (50 videos, 50 documents, 200 glossary entries), and document URLs must be http or https. Pathways wait for Q-TK-1 | `IToolkitVideoReadRepository`, `IToolkitVideoWriteRepository`, `IToolkitDocumentReadRepository`, `IToolkitDocumentWriteRepository`, `IToolkitGlossaryReadRepository`, `IToolkitGlossaryWriteRepository` |
| `ToolkitChecklistService` | Founder checklist in the Toolkit and each user's progress. Lives in `Services/ToolkitChecklists/`; `Controllers/Toolkit/ToolkitController` (`/Toolkit/Checklist`) is the caller. Signed-in users see the items and mark them done or not done (the whole Toolkit needs login, Q-ROLE-6). Inactive items are hidden and can't be marked. Adding and changing items has no page yet (Q-ROLE-4). Whether mentors may use it is still open (Q-TK-6) | `IToolkitChecklistReadRepository`, `IToolkitChecklistWriteRepository` |
| `StartupChecklistService` | Startup checklist and each startup's progress. Lives in `Services/StartupChecklists/`; `Controllers/Startups/StartupsController` is the caller: the checklist is a section of the startup page (`/Startups/{id}`, POST `/Startups/{id}/Checklist`), shown only to the team and admins. Only the startup's active founders and admins see and mark it, and the progress is not public (team decision for Q-SU-16). Inactive items are hidden and can't be marked. Adding and changing items has no page yet (Q-ROLE-4); the caller must check the admin flag | `IStartupChecklistReadRepository`, `IStartupChecklistWriteRepository`, `IStartupReadRepository`, `IUserReadRepository` |
| `BookingService` | A user requests a session with an active mentor. The mentor accepts (duration 15–180 minutes, optional meeting link or room), declines, cancels a confirmed session, or changes the start and duration. The user who asked can cancel a request or a confirmed session. Confirmed sessions cannot overlap. The page is `/Booking` | `IBookingReadRepository`, `IBookingWriteRepository`, `IUserReadRepository` |
| `HeroService` | The community page. Up to five active startups and five active founders, chosen by an admin at `/Admin/Hero` and shown at `/Community` | `IStartupReadRepository`, `IStartupWriteRepository`, `IUserReadRepository`, `IUserWriteRepository` |
| `ArchiveService` | Inactive startups and founders. Lives in `Services/Archive/`; `Controllers/Archive/ArchiveController` (`/Archive`, `?tab=founders`) is the caller. Two tabs with total counts, a name search and 12 per page. Archived startups link to their details page, which shows an Archived note. Archived founders are listed by name only, with no profile link (team decision for Q-AR-1) | `IStartupReadRepository`, `IUserReadRepository` |
| `FileStorageService` | Saving, reading and deleting uploaded files. Lives in `Services/FileStorage/`. Files go to `App_Data/uploads` (or `FileStorage:RootPath`), outside `wwwroot`, so they are only served through controllers that check the database row. Only generated paths are accepted, so a stored key can't point outside the folder. `StartupService`, `NewsService` and `ToolkitService` delete files when their rows are deleted | none (local disk) |

## 4. Not in the structure yet

- **Investors:** `User.IsInvestor` exists (with `SetInvestorAsync` / `GetInvestorsAsync` in `Repositories/Users/`). No other investor files until Q-INV-1 is answered.
- **Admin area:** built at `/Admin` (Q-ROLE-4). There is no Admin button in the top bar; open `/Admin` directly. Each admin section has a Go back button.
- **Booking page:** built at `/Booking` for the signed-in user and, when they are a mentor, the sessions with them.
- **Founder Pathways:** the pathway is the general toolkit checklist at `/Toolkit/Pathway` (Q-TK-1). [`pathway_backend_plan.md`](pathway_backend_plan.md) is the earlier proposal and was not built. Requirements (Q-TK-2) still have no table.
- **Test project:** `UnitTests/` covers the services (`UnitTests/ServicesTest/FounderServiceTest` and one class per service). Other layers, when tested, go in `UnitTests/` under their own folder. CI runs `dotnet test` on every push.

---

## Change Log

| Version | Date | Change | Author |
|---|---|---|---|
| 0.1 | 2026-10-17 | Moved out of `overview_documentation.md` (was Section 9). | Aleksandre Nadirashvili |
| 0.2 | 2026-10-20 | Linked the Founder Pathways backend plan from Section 4. | Nikoloz Khidasheli |
| 0.3 | 2026-10-23 | Followed the new role model (overview Section 7.1). Removed `CrewMember`/`CrewMemberPhoto` entities and their service and repository. Added the `UserExperience` entity, `MentorService`, `AdminService`, `AdminController`, and the mentor booking page (pending). | Aleksandre Nadirashvili |
| 0.4 | 2026-10-24 | Synced with the updated Excel. Added the `Tag` and `NewsTag` entities. Added `MyStartupsController`, its view and view model (route `/MyStartups`), moved out of Profile. | Aleksandre Nadirashvili |
| 0.5 | 2026-10-24 | Project renamed from MentorBooking to Startup.Lab. Root folder and project file are `Startup.Lab`; C# namespaces start with `StartupLab` (see Conventions). | Aleksandre Nadirashvili |
| 0.6 | 2026-10-27 | Repositories split into one folder per entity group, each with a read and a write repository (Conventions, folder tree, service table). Added the first group, `Repositories/Users/`. The News group folder is `NewsItems/` to avoid hiding the `News` entity. | Aleksandre Nadirashvili |
| 0.7 | 2026-10-28 | Added the `Repositories/UserPhotos/` group; photo methods moved out of `Users/`. Dependency injection now lives in `AddApplicationServices` (`Extensions/ServiceCollectionExtensions.cs`), called from `Program.cs`. Status updated to list what is built. Linked the new `coding_style_documentation.md`. | Aleksandre Nadirashvili |
| 0.8 | 2026-10-28 | Added the `Repositories/UserContacts/` group; contact methods moved out of `Users/`. | Aleksandre Nadirashvili |
| 0.9 | 2026-11-05 | Followed overview v0.8. `UserChecklist` renamed to `ToolkitChecklistProgress`. Added `IsInvestor`, the `StartupChecklist` and `StartupChecklistProgress` entities, and the `Repositories/ToolkitChecklists/` and `Repositories/StartupChecklists/` groups (one per checklist, named after its tables). The planned checklist service and view model are split the same way. Added the Toolkit Checklist, Documents and Glossary pages (planned). `_Layout` uses a sidebar instead of the header. | Aleksandre Nadirashvili |
| 0.10 | 2026-11-08 | Added the `Repositories/Startups/` group (startups, founders, categories) and separate `StartupPhotos/`, `StartupVideos/`, `StartupDocuments/` and `StartupLinks/` groups, following `UserPhotos/` and `UserContacts/`. Conventions explain when a child table gets its own group. `StartupService` lists the new repositories. Followed overview v0.9: users and startups have both soft delete (`DeactivateAsync` / `ActivateAsync`) and hard delete (`DeleteAsync`); which one the services use is Q-DATA-9. Checklist items are only soft deleted, tables without `is_active` only hard deleted. Removing a founder or deleting a user makes startups left with no active founders inactive (`StartupFounderRemoval`). Highlighted startups are planned for later. | Aleksandre Nadirashvili |
| 0.11 | 2026-11-12 | Added the `Repositories/NewsItems/` group (news items and their tags). News has no `is_active`, so it is only hard deleted. `SetPrimaryAsync` makes one news item the featured item. | Aleksandre Nadirashvili |
| 0.12 | 2026-11-12 | Added the `Repositories/NewsPhotos/` group. A news item can have many photos, and at most one is primary. | Aleksandre Nadirashvili |
| 0.13 | 2026-11-12 | Added the `Repositories/NewsVideos/` group. A news item can have many videos, and at most one is primary. | Aleksandre Nadirashvili |
| 0.14 | 2026-11-13 | Added the `Repositories/Categories/` group. The folder is plural so it does not hide the `Category` entity. Categories are only soft deleted. | Aleksandre Nadirashvili |
| 0.15 | 2026-11-13 | Added the `Repositories/Tags/` group. The folder is plural so it does not hide the `Tag` entity. Tags are only soft deleted. Assigning a tag to a news item stays in `NewsItems/`. | Aleksandre Nadirashvili |
| 0.16 | 2026-11-16 | Added the `Repositories/ToolkitVideos/`, `Repositories/ToolkitDocuments/` and `Repositories/ToolkitGlossaries/` groups instead of one planned `Toolkit/` group, one per page like the News groups. None of the three tables has `is_active`, so they are only hard deleted; deleting a video returns its `address_key`. `ToolkitService` lists the new repositories. | Nikoloz Khidasheli |
| 0.17 | 2026-11-21 | Added `UserService` with `ProfileController` (`/Profile`) and `SettingsController` (`/Settings`). Profile edits name, photo, contacts and experience. Settings deactivates or hard-deletes the account. Both require a signed-in user id, which login does not set yet. | Aleksandre Nadirashvili |
| 0.18 | 2026-11-21 | Controllers and services use one folder per area, the same way repositories do. Built groups are `Controllers/Home/`, `Controllers/Account/`, `Controllers/Users/`, and `Services/Users/` with its own `Interfaces/` folder. A group folder is plural when the singular name would hide an entity. | Aleksandre Nadirashvili |
| 0.19 | 2026-11-21 | Added `Services/Account/` and connected `/Register`, `/Login`, and `/Logout`. Identity stores the password and sets the sign-in cookie that `CurrentUser` reads. A new account is signed in and sent to `/Profile`. | Aleksandre Nadirashvili |
| 0.20 | 2026-11-21 | Linked the local testing guide, which covers the PostgreSQL container, migrations, and trying the pages. | Aleksandre Nadirashvili |
| 0.21 | 2026-11-25 | `UserStartup` stores each person's role in that startup (`Role`). Creating a startup, adding a founder, and changing that role go through `IStartupWriteRepository`. | Aleksandre Nadirashvili |
| 0.22 | 2026-12-02 | `User.Surname` is optional. Settings can activate a deactivated account, and Login offers the same after logout when the password is correct. The home page hides Login and Register while someone is signed in. | Aleksandre Nadirashvili |
| 0.23 | 2026-12-01 | Added `Services/Toolkit/` (`IToolkitService`) and `Controllers/Toolkit/` with `/Toolkit`, `/Toolkit/Videos`, `/Toolkit/Documents` and `/Toolkit/Glossary`, their view models (a page model plus one item model per list) and views. Create, edit and delete are in the service but have no controller actions until the admin area is decided (Q-ROLE-4). Deleted video files stay in storage until `FileStorageService` exists (Q-DATA-2). Pathway and Checklist pages come with their own features. | Nikoloz Khidasheli |
| 0.24 | 2026-12-01 | Added `Services/ToolkitChecklists/` (`IToolkitChecklistService`) and the `/Toolkit/Checklist` page in `ToolkitController`. Visitors see the active items and a link to log in. Signed-in users see their progress and mark items done or not done (POST to the same address). Inactive items are hidden and can't be marked. Adding and changing items is in the service but has no page until the admin area is decided (Q-ROLE-4). | Nikoloz Khidasheli |
| 0.25 | 2026-12-01 | Added `Services/Categories/` (`ICategoryService`) for startup categories and news tags, with `CategoryItemViewModel` and `TagItemViewModel` in `Models/ViewModels/Categories/`. Lists return up to 200 active or inactive items sorted by title; titles are trimmed and can't be blank. No controller: the lists are used by the Startups and News pages, and managing them waits for the admin area (Q-ROLE-4). | Nikoloz Khidasheli |
| 0.26 | 2026-12-01 | Added `Services/NewsItems/` (`INewsService`) and `Controllers/News/` with `/News`: the featured item, 12 news per page (newest first) and a tag filter (`?tagId=`, `?page=`). A missing or inactive tag shows all news, and a page out of range shows the nearest page. The service also creates, edits and deletes news, its photos, videos and tags; those have no page until Q-NEWS-3 and Q-ROLE-4 are answered. Deleted files stay in storage until `FileStorageService` exists (Q-DATA-2). `NewsService` doesn't need the photo and video read repositories, because the news details already include them. | Nikoloz Khidasheli |
| 0.27 | 2026-12-01 | Added `Services/Startups/` (`IStartupService`, `StartupChange`) and `Controllers/Startups/` with `/Startups` (search by name, category filter, founder filter through `?founderId=`, 12 per page) and `/Startups/{id}` (founders, info, documents, links, photos and videos; inactive startups show an Archived note). Every change method checks that the user is an active founder or an admin; only admins hard delete (overview notes). `StartupService` also reads users, to check the admin flag and name the founder filter. Create and edit have no page until Q-PR-2 is answered. Contact Info on the details page waits for Q-SU-6. | Nikoloz Khidasheli |
| 0.28 | 2026-12-01 | Added `Services/Founders/` (`IFounderService`) and `Controllers/Founders/` with `/Founders` (active users, name search, 12 per page) and `/Founders/{id}` (info, first 3 active startups and a "More startups by this founder" link, experience, contacts). Until the open questions are answered: mentors are listed too (Q-FD-7), the search matches name and surname (Q-FD-5), contacts are shown only to signed-in users (Q-FD-6), and inactive users are not shown. `IUserReadRepository.GetUsersAsync` and `CountUsersAsync` take an optional name search, the same way the startup search works. | Nikoloz Khidasheli |
| 0.29 | 2026-12-01 | Added `Controllers/MyStartups/` with `/MyStartups` (the signed-in user's startups, active and archived, with search and a category filter), `/MyStartups/New`, `/MyStartups/{id}/Edit`, and POST `/MyStartups/{id}/Archive` and `/Reactivate`. Team decision for Q-PR-2: startups are created and edited here (name, description, categories). Until Q-SU-14 and Q-SU-15 are answered, the filter uses categories and archived startups are shown with a badge. Photos, videos, documents and links have no form until file storage is decided (Q-DATA-2). `StartupService` gained `GetMyStartupsAsync` and `GetFormAsync`; `StartupFormViewModel` checks the name (required, at most 100 characters) and description (at most 2000). The startup details page links to the edit form for founders and admins. | Nikoloz Khidasheli |
| 0.30 | 2026-12-01 | Added `Services/Mentors/` (`IMentorService`) and `Controllers/AboutUs/` with `/AboutUs` (info text and the first 3 mentors, with a link to the Team page) and `/AboutUs/Team` ("Team & Mentors": up to 100 mentors). Mentor cards link to `/Founders/{id}`. `MentorCardViewModel` is ready for the Landing page's "Meet the Crew", which isn't connected yet. | Nikoloz Khidasheli |
| 0.31 | 2026-12-01 | Added `Services/Archive/` (`IArchiveService`) and `Controllers/Archive/` with `/Archive`: a Startups tab (inactive startups as cards, linking to their details page) and a Founders tab (`?tab=founders`, inactive users by name only). Both tabs show their total, have a name search and 12 items per page. | Nikoloz Khidasheli |
| 0.32 | 2026-12-01 | Added `Services/StartupChecklists/` (`IStartupChecklistService`) and the startup checklist page `/MyStartups/{id}/Checklist` (POST to the same address marks an item done or not done), linked from each card on My Startups. Team decision for Q-SU-16: any active co-founder and admins see and mark it, and progress is private. `StartupChecklistService` also reads users, to check the admin flag. Dates on the News and checklist pages are formatted with the invariant culture, so a machine set to the Thai Buddhist calendar shows 2026, not 2569. | Nikoloz Khidasheli |
| 0.33 | 2026-12-03 | The layout's top bar links every section: Home, Startups, Founders, News, Toolkit (signed in only), About Us and Archive. My Startups, Profile and Settings show only when signed in, Login and Register only when signed out. The home page lists the same sections. Team decision for Q-ROLE-6: `ToolkitController` sends visitors who aren't signed in to `/Login` before any Toolkit page runs. | Nikoloz Khidasheli |
| 0.34 | 2026-12-05 | PR #16 review. Added `Services/FileStorage/` (`IFileStorageService`, `UploadRules`, `CoverImage` with SkiaSharp) and `startup.creator_id`. `StartupService` was reworked: create with role, categories, cover, documents and up to 3 links; an edit page with sections that save on their own (info, cover photo, documents, links, team and roles, checklist); add members by email, set roles, leave, transfer the creator role. The separate `/MyStartups/{id}/Checklist` page is gone (it's a section of Edit now). The startup page shows the cover, then Info, Team ("User - Role", Creator badge), Photos and videos, Documents, Links. `IUserReadRepository.GetByEmailAsync` finds team members. Uploaded files are not committed (`App_Data/` in `.gitignore`). | Nikoloz Khidasheli |
| 0.35 | 2026-12-05 | The startup checklist moved from the edit page to the startup page: `StartupsController` shows it at the bottom of `/Startups/{id}` for team members and admins only, and POST `/Startups/{id}/Checklist` ticks an item. `MyStartupsController` no longer uses `StartupChecklistService`. | Nikoloz Khidasheli |
| 0.36 | 2026-12-05 | Review follow-ups. `CoverImage` reads the image size from the file header and rejects anything over 40 megapixels before decoding (a small file can hold a huge image), decodes JPEG and WebP at a reduced size, and only copies the image when it needs rotating. If creating a startup fails after its row is saved, the half-made startup and its files are deleted; a file whose database row fails is deleted too, and `FileStorageService` removes half-written files. Team members with an inactive account now count toward the 20-member limit (`IStartupReadRepository.CountFoundersAsync`). Known gap: two uploads at exactly the same moment can still go one over a limit. The cover on the startup page is a 280 px high banner. | Nikoloz Khidasheli |
| 0.37 | 2026-12-06 | Added `UnitTests/` with one test class per service under `UnitTests/ServicesTest/`. The CI `Test` check runs them on every push. | Aleksandre Nadirashvili |
| 0.38 | 2026-12-09 | Added the admin area (`/Admin`), site pages for the Privacy Policy and FAQ, and Markdown rendering. Toolkit and news videos are links. `/Toolkit/Pathway` is the general checklist. | Aleksandre Nadirashvili |
| 0.39 | 2026-12-14 | Added password reset, email confirmation and two-factor login with an emailed code. New `Services/Email/` (SMTP with MailKit, a background queue, the account email texts), two token providers in `Services/Account/`, and `EmailConfirmationController` and `PasswordResetController` next to `AccountController`. A migration marks existing accounts as confirmed and turns on two-factor login for them. | Nikoloz Khidasheli |
| 0.40 | 2026-12-15 | Added log in and register with Google (`Microsoft.AspNetCore.Authentication.Google`): `AccountService.SignInWithGoogleAsync`, the routes `/Login/Google`, `/Login/Google/Callback`, `/Login/Google/Register` (asks "Create an account?" with a Privacy Policy checkbox when Google is used from Login with a new email) and `/Login/Google/Cancel`, and the shared `Views/Account/_GoogleButton.cshtml`. It's switched on only when `Authentication:Google:ClientId` and `ClientSecret` are set. No migration: Identity's `AspNetUserLogins` table already exists. | Nikoloz Khidasheli |
| 0.41 | 2026-12-16 | Added `Services/Bookings/` (`IBookingService`), `Repositories/Bookings/`, and the `/Booking` page. A booking is one user and one mentor. The service requests, accepts, declines, cancels, and moves it. | Aleksandre Nadirashvili |
| 0.42 | 2026-12-16 | Public name is PurpleLab. Glossary is A–Z. `/Community` shows up to five startups and five founders chosen at `/Admin/Hero` (`is_highlighted`). `/Booking` is the booking page. The Admin button is gone from the top bar. | Aleksandre Nadirashvili |
| 0.43 | 2026-12-17 | Built the Landing page (`/`) from the Figma design, with its own frame (`Views/Home/Index.cshtml` uses no layout, styles in `wwwroot/css/landing.css`, images and the icon sprite in `wwwroot/images/landing/`). Added `Services/Landing/` (`ILandingService`), `Repositories/SiteTexts/` and `Repositories/ResidencySteps/`, and the `SiteText` and `ResidencyStep` entities. `Data/SeedFiles/` holds files that seeded rows point to (the Thalio and SabaiJob covers); `SeedFiles` copies them into file storage at startup. "Meet the Crew" was then replaced by the About Us introduction (`LandingService` reads it through `ISitePageService`), and the hero's shortcut cards moved into a column on the right; the migration `UpdateLandingAboutUs` changes the section's texts. | Nikoloz Khidasheli |
| 0.44 | 2026-12-21 | Every page uses the home page's look. `_Layout` now draws the icon sidebar (`_Rail`, with My Startups, Profile, Settings, Admin and Logout when signed in), a purple header band with the page title (pages set `ViewData["Eyebrow"]`, `["Lead"]`, `["Heading"]` and `["Width"]`) and the footer (`SiteFooter` view component, texts from `site_text`). The home page uses the same layout with `ViewData["Bare"]`. The shared styles moved to `wwwroot/css/site.css`, which also restyles Bootstrap; `landing.css` keeps only the home page's sections. New shared partials: `_StartupCard`, `_PersonCard` (with `PersonCardViewModel`) and `_LinkTile` (with `LinkTileViewModel`). The old top bar and `_Layout.cshtml.css` are gone. | Nikoloz Khidasheli |
| 0.45 | 2026-12-24 | `User.IsUser` (migration `AddUserIsUser`, true by default; existing admin-only accounts with no startup are unmarked). `/Founders`, `/Founders/{id}`, the community founders and the hero choices show only public founders (`Services/Founders/PublicFounder.cs`), never the bootstrap admin; the admin Users page has a User toggle. `AdminOptions` (`Admin` settings) is injected where the bootstrap admin matters; that account can't be deactivated or deleted. Startup cards say "View startup" and name the creator (`Services/Startups/StartupCards.cs` builds every card). `_Layout` has a `HeadingAside` section beside the band title (Edit startup, Mentor tag). `_Checklist` (with `ChecklistViewModel`) draws the startup checklist and the pathway with a progress bar. `/Booking` starts with mentor cards (`?mentorId=` opens the form). News cards use the startup card's shape, with photos at `/News/{id}/Photos/{photoId}`. Shared spacing variables (`--lp-space-*`) in `site.css`. | Aleksandre Nadirashvili |
| 0.46 | 2026-12-24 | Photos are uploaded, never typed as address keys. Profile photos (`IUserService.UploadPhotoAsync`, served at `/Profile/Photo` and, for public founders, `/Founders/{id}/Photo`) and startup logos are 400x400 squares the user chooses in a round cropper (`_PhotoCrop` with `PhotoCropViewModel`, `wwwroot/js/photo-crop.js`; the server cuts it with `Services/FileStorage/PhotoImage.cs` from an `ImageCrop`). One cover upload saves the 16:9 cover and the logo (a non-primary photo titled "Logo", `/Startups/{id}/Logo`). Startups have up to 20 gallery photos (`/MyStartups/{id}/Photos`, shown at `/Startups/{id}/Photos/{photoId}`). `_Layout` draws the band over a purple-tinted picture (the hero photo, or `ViewData["BandImage"]`) and has a `HeadingMedia` section for the round logo or profile photo; startup pages use their cover behind the name. Person cards show the photo when there is one. | Aleksandre Nadirashvili |
| 0.47 | 2026-12-24 | The startup page starts like a store page: a big viewer for the cover, gallery photos and videos with a scrollable strip of thumbnails (`wwwroot/js/media-viewer.js`), and a card on the right with the cover, name, description, creator, team size, date and categories. The team is shown as person cards (photo, full name, role, Creator tag). Startups can upload up to 5 videos (MP4 or WebM, 50 MB; `/MyStartups/{id}/Videos`, played from `/Startups/{id}/Videos/{videoId}`). Profile photos are saved twice: a round 400x400 crop for headers and a 4:3 600x450 crop for person cards (`user_photo.card_address_key`, migration `AddUserPhotoCard`; `/Founders/{id}/Card`, `/Profile/Photo?card=true`); `_PhotoCrop` shows one frame per shape (`PhotoCropFrame`). The profile page is two columns: a summary on the left, sections on the right. Header bands show more of their picture: it sits on the right at a smaller size and fades into the purple. | Aleksandre Nadirashvili |
| 0.48 | 2026-12-25 | The sidebar has one Community item for `/Community` (highlighted startups and founders, each with a Show all button) instead of Startups and Founders; it stays lit on `/Startups` and `/Founders`, which are kept as the full lists ("All startups", "All founders") with a link back. The startup list also searches by founder name (`?founder=`, `IStartupReadRepository` `founderSearch`). Whole startup cards open the startup, on the home page too. Settings has a summary, account details, shortcuts, a password section and a danger zone with confirmations. | Aleksandre Nadirashvili |
