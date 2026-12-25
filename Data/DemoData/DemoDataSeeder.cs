using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StartupLab.Models.Entities;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Startups;

namespace StartupLab.Data.DemoData;

/// <summary>
/// Fills a local database with made-up founders, mentors, startups and news, with generated pictures, so the pages can be
/// seen with a lot of content. Development only: run with <c>dotnet run -- --DemoData:Seed=true</c>, and remove it again
/// with <c>dotnet run -- --DemoData:Remove=true</c>. Demo accounts use emails at <see cref="EmailDomain"/>.
/// </summary>
public static class DemoDataSeeder
{
    public const string EmailDomain = "demo.startuplab.dev";

    /// <summary>
    /// The password of every demo account. Logging in still needs the emailed code, which Mailpit shows.
    /// </summary>
    public const string Password = "Demo-pass-1";

    private const int Seed = 2026;

    private static readonly string[] FirstNames =
    [
        "Ada", "Nino", "Giorgi", "Mariam", "Luka", "Ana", "David", "Salome", "Irakli", "Tamar",
        "Ivan", "Sofia", "Levan", "Elene", "Nika", "Keti", "Sandro", "Natia", "Beka", "Lika",
        "Somchai", "Ploy", "Arun", "Mali", "Kenji", "Hana", "Omar", "Leila", "Mateo", "Clara",
        "Noah", "Emma", "Liam", "Mia", "Lucas", "Zoe", "Ethan", "Nora", "Felix", "Iris"
    ];

    private static readonly string[] Surnames =
    [
        "Lovelace", "Beridze", "Kapanadze", "Gelashvili", "Maisuradze", "Lomidze", "Tsiklauri", "Javakhishvili", "Abashidze", "Chkheidze",
        "Bilugan", "Petrova", "Kvaratskhelia", "Dolidze", "Gogoladze", "Mchedlishvili", "Japaridze", "Khutsishvili", "Nozadze", "Shengelia",
        "Srisuk", "Chaiyaporn", "Wongsa", "Rattanakorn", "Tanaka", "Sato", "Haddad", "Nasser", "Ruiz", "Moreau",
        "Fischer", "Larsen", "O'Brien", "Kowalski", "Silva", "Novak", "Bauer", "Lindqvist", "Costa", "Varga"
    ];

    private static readonly string[] PersonLines =
    [
        "Product builder, ex-fintech.", "Engineer who likes shipping on Fridays.", "Designer focused on onboarding flows.",
        "Second-time founder.", "Growth and partnerships.", "Data scientist turned founder.", "Ops lead, loves spreadsheets.",
        "Mobile developer.", "Teacher building tools for classrooms.", "Climate tech researcher.", "Marketing and community.",
        "Full-stack developer.", "Doctor working on patient apps.", "Sales and customer success.", "Student founder."
    ];

    private static readonly string[] MentorLines =
    [
        "Angel investor and former CTO.", "Go-to-market coach for B2B SaaS.", "Ran product at a unicorn.",
        "Fundraising and pitch decks.", "UX research lead.", "Legal and company setup."
    ];

    private static readonly string[] CategoryTitles =
    [
        "Fintech", "Edtech", "Healthtech", "Climate", "AI", "E-commerce", "Mobility", "Food", "SaaS", "Social impact"
    ];

    private static readonly string[] TagTitles = ["Events", "Cohort", "Funding", "Workshops", "Community", "Partners"];

    private static readonly string[] StatusLabels = ["Live", "Beta", "Cohort 3", "Pre-seed", "Pilot"];

    private static readonly string[] Roles = ["CEO", "CTO", "COO", "CPO", "Designer", "Developer", "Marketing", "Sales"];

    private static readonly (string Name, string Description)[] Startups =
    [
        ("Remedi", "Reminders and refill tracking for people on long-term medication."),
        ("PayPlate", "Split restaurant bills at the table with one QR code."),
        ("Lingo Loop", "Short daily language lessons built from the news you read."),
        ("GreenRoute", "Delivery routes that cut fuel use for small courier companies."),
        ("Shelfie", "Inventory counts for corner shops using a phone camera."),
        ("Tutorly", "Matches students with tutors who passed the same exams."),
        ("CarbonLens", "Carbon reports for small manufacturers, straight from their invoices."),
        ("MealMap", "Weekly meal plans built from what is already in your fridge."),
        ("HireNest", "A job board for first-time workers, with no CV needed."),
        ("Clinicly", "Online booking and waiting lists for small clinics."),
        ("Voltshare", "Shared EV chargers for apartment buildings."),
        ("LedgerLite", "Bookkeeping for freelancers who hate bookkeeping."),
        ("FarmLink", "Farmers sell straight to restaurants, with next-day pickup."),
        ("StudySprint", "Focus timers and study groups for university students."),
        ("Ridewise", "Carpools for commuters who work in the same district."),
        ("SafeNest", "Home safety checks for elderly people living alone."),
        ("Promptly", "AI drafts for customer support replies, checked by humans."),
        ("Thread & Co", "A marketplace for local tailors and repair shops."),
        ("AquaSense", "Leak sensors and alerts for small hotels."),
        ("CodeCamp Kids", "After-school coding clubs with ready-made lesson plans."),
        ("RentEase", "Rent payments and receipts for small landlords."),
        ("PetPal", "Vet check-ups and reminders for pet owners."),
        ("SolarStep", "Rooftop solar quotes in five minutes."),
        ("Pantry", "Group buying for families in the same neighborhood."),
        ("Mindful Minutes", "Five-minute breathing breaks for office teams."),
        ("TripTally", "Shared travel budgets for groups of friends."),
        ("QueueLess", "Virtual queues for government offices."),
        ("SkillSwap", "Trade skills with neighbors instead of paying."),
        ("ByteBooks", "Coding books that run the examples in your browser."),
        ("FreshCrate", "Ugly vegetables delivered at half the price."),
        ("SignFlow", "Contract signing for small agencies."),
        ("WellNest", "Mental health check-ins for remote teams."),
        ("BuildBoard", "Progress photos and approvals for building sites."),
        ("Scout AI", "Finds grant calls that fit your startup."),
        ("CityCycle", "Bike repair on the street, booked by app."),
        ("NoteNest", "Shared lecture notes, checked by teaching assistants."),
        ("Medly", "Translates hospital letters into plain language."),
        ("Loopware", "Rent-to-own laptops for students."),
        ("HarvestHub", "Weather alerts and crop tips for small farms."),
        ("Kindred", "Volunteer shifts matched to your free hours.")
    ];

    private static readonly (string Title, string Text)[] NewsItems =
    [
        ("Cohort 3 demo day is coming", "Twelve teams will pitch to investors and mentors. **Seats are limited**, so register early."),
        ("Welcome to our new mentors", "Six new mentors joined the program this month, from fintech, health and climate."),
        ("Pitch deck workshop recap", "Slides, notes and the recording from last week's workshop on pitch decks."),
        ("Remedi raises a pre-seed round", "Congratulations to the Remedi team on closing their first round."),
        ("Office hours are now bookable online", "Book a session with any mentor from the Booking page."),
        ("Founder breakfast in March", "Coffee, pastries and a short talk on hiring your first engineer."),
        ("New partner: CloudCredits", "Every team in the program now gets free cloud credits for a year."),
        ("How we choose the next cohort", "What we look for in applications, and what to avoid."),
        ("Hackathon results", "Forty-two participants, nine projects and three winners."),
        ("Community call: fundraising Q&A", "Bring your questions about SAFEs, valuations and investor updates."),
        ("Design sprint week", "Five days, five teams, and a lot of sticky notes."),
        ("GreenRoute wins the climate award", "Their routes saved over 30 tonnes of CO2 last year."),
        ("Toolkit update: new templates", "New templates for budgets, hiring plans and customer interviews."),
        ("Investor speed dating", "Ten minutes with each investor, eight investors in one evening."),
        ("Alumni stories: one year later", "Where last year's teams are now, in their own words."),
        ("Legal clinic for founders", "Free short sessions on company setup and contracts."),
        ("Summer program applications open", "Apply by the end of the month to join the summer program."),
        ("Thank you for a great year", "A look back at the year: cohorts, events and the people who made it happen.")
    ];

    /// <summary>
    /// Adds the demo data, unless it is already there.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var storage = services.GetRequiredService<IFileStorageService>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoDataSeeder));

        var domain = "@" + EmailDomain.ToUpperInvariant();
        if (await context.Users.AnyAsync(u => u.NormalizedEmail != null && u.NormalizedEmail.EndsWith(domain), cancellationToken))
        {
            var added = await AddPicturesAsync(context, storage, cancellationToken);
            logger.LogInformation("Demo data is already there; added {Count} missing pictures. Remove it with --DemoData:Remove=true.", added);
            return;
        }

        var random = new Random(Seed);
        var now = DateTime.UtcNow;

        var users = await AddUsersAsync(context, userManager, random, now, cancellationToken);
        var categories = await EnsureAsync(context.Categories, CategoryTitles, c => c.Title, t => new Category { Title = t, DateCreated = now }, context, cancellationToken);
        var tags = await EnsureAsync(context.Tags, TagTitles, t => t.Title, t => new Tag { Title = t, DateCreated = now }, context, cancellationToken);
        await AddStartupsAsync(context, storage, users, categories, random, now, cancellationToken);
        await AddNewsAsync(context, storage, tags, random, now, cancellationToken);
        await AddPicturesAsync(context, storage, cancellationToken);

        logger.LogInformation("Added demo data: {Users} people, {Startups} startups, {News} news items. Password for every demo account: {Password}",
            users.Count, Startups.Length, NewsItems.Length, Password);
    }

    /// <summary>
    /// Deletes the demo accounts and their photos, the startups they created, the demo news and their stored pictures.
    /// Categories and tags stay, because real startups and news may use them.
    /// </summary>
    public static async Task RemoveAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var storage = services.GetRequiredService<IFileStorageService>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoDataSeeder));

        var domain = "@" + EmailDomain.ToUpperInvariant();
        var userIds = await context.Users
            .Where(u => u.NormalizedEmail != null && u.NormalizedEmail.EndsWith(domain))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);
        var newsTitles = NewsItems.Select(n => n.Title).ToList();

        var photoKeys = await context.StartupPhotos
            .Where(p => p.Startup.CreatorId != null && userIds.Contains(p.Startup.CreatorId.Value))
            .Select(p => p.AddressKey)
            .ToListAsync(cancellationToken);
        var userPhotos = await context.UserPhotos
            .Where(p => userIds.Contains(p.UserId))
            .Select(p => new { p.AddressKey, p.CardAddressKey })
            .ToListAsync(cancellationToken);
        photoKeys.AddRange(userPhotos.Select(p => p.AddressKey));
        photoKeys.AddRange(userPhotos.Where(p => p.CardAddressKey != null).Select(p => p.CardAddressKey!));
        photoKeys.AddRange(await context.NewsPhotos
            .Where(p => newsTitles.Contains(p.News.Title))
            .Select(p => p.AddressKey)
            .ToListAsync(cancellationToken));

        var startups = await context.Startups
            .Where(st => st.CreatorId != null && userIds.Contains(st.CreatorId.Value))
            .ExecuteDeleteAsync(cancellationToken);
        var news = await context.News
            .Where(n => newsTitles.Contains(n.Title))
            .ExecuteDeleteAsync(cancellationToken);
        var people = await context.Users
            .Where(u => userIds.Contains(u.Id))
            .ExecuteDeleteAsync(cancellationToken);

        foreach (var key in photoKeys)
        {
            storage.Delete(key);
        }

        logger.LogInformation("Removed demo data: {Users} people, {Startups} startups, {News} news items.", people, startups, news);
    }

    /// <summary>
    /// Gives demo people without a photo a round and a card picture, and demo startups without gallery photos four
    /// photos and a logo cut from the cover. Returns how many pictures were added.
    /// </summary>
    private static async Task<int> AddPicturesAsync(ApplicationDbContext context, IFileStorageService storage, CancellationToken cancellationToken)
    {
        var domain = "@" + EmailDomain.ToUpperInvariant();
        var now = DateTime.UtcNow;
        var added = 0;

        var people = await context.Users
            .Where(u => u.NormalizedEmail != null && u.NormalizedEmail.EndsWith(domain) && u.Photo == null)
            .OrderBy(u => u.Id)
            .ToListAsync(cancellationToken);
        foreach (var person in people)
        {
            var initials = $"{person.Name[0]}{person.Surname?[0]}".ToUpperInvariant();
            var portrait = DemoImage.Portrait(initials, Seed + person.Id);
            var round = await storage.SaveAsync(Crop(portrait, PhotoImage.ToSquareJpeg), $"users/{person.Id}/photo", ".jpg", cancellationToken);
            var card = await storage.SaveAsync(Crop(portrait, PhotoImage.ToCardJpeg), $"users/{person.Id}/photo", ".jpg", cancellationToken);
            context.UserPhotos.Add(new UserPhoto { UserId = person.Id, AddressKey = round, CardAddressKey = card, DateCreated = now });
            added += 2;
        }

        var startups = await context.Startups
            .Include(st => st.Photos)
            .Where(st => st.Creator != null && st.Creator.NormalizedEmail != null && st.Creator.NormalizedEmail.EndsWith(domain))
            .Where(st => !st.Photos.Any(p => !p.IsPrimary && p.Title == null))
            .OrderBy(st => st.Id)
            .ToListAsync(cancellationToken);
        foreach (var startup in startups)
        {
            var cover = startup.Photos.FirstOrDefault(p => p.IsPrimary);
            if (cover is not null && !startup.Photos.Any(p => p.Title == StartupService.LogoTitle))
            {
                var coverBytes = DemoImage.Cover(startup.Name, Seed + startup.Id);
                var logo = await storage.SaveAsync(Crop(coverBytes, PhotoImage.ToSquareJpeg), $"startups/{startup.Id}/logo", ".jpg", cancellationToken);
                context.StartupPhotos.Add(new StartupPhoto { StartupId = startup.Id, AddressKey = logo, Title = StartupService.LogoTitle, DateCreated = now });
                added++;
            }

            for (var i = 1; i <= 4; i++)
            {
                var photo = DemoImage.Cover($"{startup.Name} · {i}", Seed * 7 + startup.Id * 10 + i);
                var key = await storage.SaveAsync(photo, $"startups/{startup.Id}/photos", ".jpg", cancellationToken);
                context.StartupPhotos.Add(new StartupPhoto { StartupId = startup.Id, AddressKey = key, DisplayOrder = i, DateCreated = now });
                added++;
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        return added;
    }

    private static byte[] Crop(byte[] picture, Func<Stream, ImageCrop?, byte[]?> crop)
    {
        using var stream = new MemoryStream(picture);
        return crop(stream, null) ?? throw new InvalidOperationException("A generated demo picture could not be read.");
    }

    private static async Task<List<User>> AddUsersAsync(ApplicationDbContext context, UserManager<User> userManager, Random random, DateTime now, CancellationToken cancellationToken)
    {
        var users = new List<User>();
        for (var i = 0; i < FirstNames.Length; i++)
        {
            var isMentor = i < MentorLines.Length;
            var email = $"{FirstNames[i].ToLowerInvariant()}.{Surnames[i].Replace("'", "").ToLowerInvariant()}@{EmailDomain}";
            var user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                TwoFactorEnabled = true,
                Name = FirstNames[i],
                Surname = Surnames[i],
                Description = isMentor ? MentorLines[i] : PersonLines[random.Next(PersonLines.Length)],
                DateCreated = now.AddDays(-random.Next(30, 400)),
                IsMentor = isMentor,
                IsInvestor = i is 0 or 3,
                // The last three are archived founders.
                IsActive = i < FirstNames.Length - 3,
                Experiences =
                [
                    new UserExperience { Title = "Founder", Description = "Started a small company and ran it for two years.", DateCreated = now, DateModified = now },
                    new UserExperience { Title = "Product lead", Description = "Led a team of five on a mobile app.", DateCreated = now, DateModified = now }
                ]
            };

            var result = await userManager.CreateAsync(user, Password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Could not add the demo user {email}: {string.Join(" ", result.Errors.Select(e => e.Description))}");
            }

            users.Add(user);
        }

        if (!await context.Users.AnyAsync(u => u.IsHighlighted, cancellationToken))
        {
            foreach (var user in users.Where(u => u.IsActive).Skip(2).Take(5))
            {
                user.IsHighlighted = true;
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        return users;
    }

    /// <summary>
    /// Finds the categories or tags with these titles, adding the ones that are missing.
    /// </summary>
    private static async Task<List<T>> EnsureAsync<T>(DbSet<T> set, string[] titles, Func<T, string> titleOf, Func<string, T> create, ApplicationDbContext context, CancellationToken cancellationToken)
        where T : class
    {
        var existing = await set.ToListAsync(cancellationToken);
        var result = new List<T>();
        foreach (var title in titles)
        {
            var match = existing.FirstOrDefault(e => string.Equals(titleOf(e), title, StringComparison.OrdinalIgnoreCase));
            if (match is null)
            {
                match = create(title);
                set.Add(match);
            }

            result.Add(match);
        }

        await context.SaveChangesAsync(cancellationToken);
        return result;
    }

    private static async Task AddStartupsAsync(ApplicationDbContext context, IFileStorageService storage, List<User> users, List<Category> categories, Random random, DateTime now, CancellationToken cancellationToken)
    {
        var founders = users.Where(u => u.IsActive && !u.IsMentor).ToList();
        var highlight = !await context.Startups.AnyAsync(st => st.IsHighlighted, cancellationToken);
        var checklist = await context.StartupChecklists
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToListAsync(cancellationToken);

        var startups = new List<Startup>();
        for (var i = 0; i < Startups.Length; i++)
        {
            var creator = founders[i % founders.Count];
            var team = founders
                .Where(u => u.Id != creator.Id)
                .OrderBy(_ => random.Next())
                .Take(random.Next(0, 4))
                .Prepend(creator)
                .ToList();
            var roles = Roles.OrderBy(_ => random.Next()).ToList();

            var startup = new Startup
            {
                Name = Startups[i].Name,
                Description = Startups[i].Description,
                DateCreated = now.AddDays(-random.Next(10, 300)),
                // Five archived startups, so the Archive page has content too.
                IsActive = i % 8 != 7,
                IsHighlighted = highlight && i < 5,
                StatusLabel = random.Next(3) == 0 ? StatusLabels[random.Next(StatusLabels.Length)] : null,
                CreatorId = creator.Id,
                UserStartups = team.Select((u, n) => new UserStartup { UserId = u.Id, Role = n == 0 ? "CEO" : roles[n] }).ToList(),
                StartupCategories = categories
                    .OrderBy(_ => random.Next())
                    .Take(random.Next(1, 3))
                    .Select(c => new StartupCategory { CategoryId = c.Id })
                    .ToList(),
                ChecklistProgress = checklist
                    .Take(random.Next(0, checklist.Count + 1))
                    .Select(c => new StartupChecklistProgress { StartupChecklistId = c.Id, IsCompleted = true, DateCompleted = now.AddDays(-random.Next(1, 90)) })
                    .ToList()
            };
            startups.Add(startup);
            context.Startups.Add(startup);
        }

        await context.SaveChangesAsync(cancellationToken);

        // Most startups get a cover; a few keep the letter placeholder, the way real data would look.
        foreach (var startup in startups.Where((_, i) => i % 6 != 5))
        {
            var key = await storage.SaveAsync(DemoImage.Cover(startup.Name, Seed + startup.Id), $"startups/{startup.Id}/cover", ".jpg", cancellationToken);
            context.StartupPhotos.Add(new StartupPhoto { StartupId = startup.Id, AddressKey = key, Title = "Cover", IsPrimary = true, DateCreated = now });
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task AddNewsAsync(ApplicationDbContext context, IFileStorageService storage, List<Tag> tags, Random random, DateTime now, CancellationToken cancellationToken)
    {
        var hasFeatured = await context.News.AnyAsync(n => n.IsPrimary, cancellationToken);

        var news = new List<News>();
        for (var i = 0; i < NewsItems.Length; i++)
        {
            var item = new News
            {
                Title = NewsItems[i].Title,
                Description = NewsItems[i].Text + "\n\nMore details will follow in the community channel. Questions? Ask any mentor during office hours.",
                DateCreated = now.AddDays(-i * 12 - random.Next(0, 6)),
                IsPrimary = !hasFeatured && i == 0,
                NewsTags = tags
                    .OrderBy(_ => random.Next())
                    .Take(random.Next(1, 3))
                    .Select(t => new NewsTag { TagId = t.Id })
                    .ToList()
            };
            news.Add(item);
            context.News.Add(item);
        }

        await context.SaveChangesAsync(cancellationToken);

        foreach (var item in news.Where((_, i) => i % 4 != 3))
        {
            var key = await storage.SaveAsync(DemoImage.Cover(item.Title, Seed * 3 + item.Id), $"news/{item.Id}/photos", ".jpg", cancellationToken);
            context.NewsPhotos.Add(new NewsPhoto { NewsId = item.Id, AddressKey = key, Title = item.Title, IsPrimary = true, DateCreated = now });
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
