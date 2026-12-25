using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Startups.Interfaces;

namespace StartupLab.Repositories.Startups;

/// <summary>
/// EF Core implementation of <see cref="IStartupReadRepository"/>.
/// </summary>
public class StartupReadRepository(ApplicationDbContext context) : IStartupReadRepository
{
    // Npgsql sends ESCAPE '' when no escape character is given, so it has to be passed explicitly.
    private const string LikeEscapeCharacter = @"\";

    public async Task<Startup?> GetByIdAsync(int startupId, CancellationToken cancellationToken) =>
        await context.Startups
            .AsNoTracking()
            .SingleOrDefaultAsync(st => st.Id == startupId, cancellationToken);

    public async Task<Startup?> GetDetailsAsync(int startupId, CancellationToken cancellationToken) =>
        await context.Startups
            .AsNoTracking()
            .Include(st => st.UserStartups.Where(us => us.User.IsActive).OrderBy(us => us.UserId))
                .ThenInclude(us => us.User)
                    .ThenInclude(u => u.Photo)
            .Include(st => st.StartupCategories.OrderBy(sc => sc.CategoryId))
                .ThenInclude(sc => sc.Category)
            .Include(st => st.Photos.OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id))
            .Include(st => st.Videos.OrderBy(v => v.DisplayOrder).ThenBy(v => v.Id))
            .Include(st => st.Documents.OrderBy(d => d.DisplayOrder).ThenBy(d => d.Id))
            .Include(st => st.Links.OrderBy(l => l.DisplayOrder).ThenBy(l => l.Id))
            .AsSplitQuery()
            .SingleOrDefaultAsync(st => st.Id == startupId, cancellationToken);

    public async Task<IReadOnlyList<Startup>> GetStartupsAsync(bool isActive, string? search, int? categoryId, int? founderId, string? founderSearch, int skip, int take, CancellationToken cancellationToken) =>
        await WithCardData(Filter(isActive, search, categoryId, founderId, founderSearch))
            .OrderBy(st => st.Name)
            .ThenBy(st => st.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<int> CountStartupsAsync(bool isActive, string? search, int? categoryId, int? founderId, string? founderSearch, CancellationToken cancellationToken) =>
        await Filter(isActive, search, categoryId, founderId, founderSearch).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Startup>> GetByFounderAsync(int userId, int max, CancellationToken cancellationToken) =>
        await WithCardData(context.Startups.Where(st => st.UserStartups.Any(us => us.UserId == userId)))
            .OrderBy(st => st.Name)
            .ThenBy(st => st.Id)
            .Take(max)
            .ToListAsync(cancellationToken);

    public async Task<int> CountFoundersAsync(int startupId, CancellationToken cancellationToken) =>
        await context.UserStartups.CountAsync(us => us.StartupId == startupId, cancellationToken);

    public async Task<bool> IsFounderAsync(int startupId, int userId, CancellationToken cancellationToken) =>
        await context.UserStartups.AnyAsync(us => us.StartupId == startupId && us.UserId == userId && us.User.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Startup>> GetForAdminAsync(string? search, int skip, int take, CancellationToken cancellationToken) =>
        await WithCardData(Search(search))
            .OrderBy(st => st.Name)
            .ThenBy(st => st.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<int> CountForAdminAsync(string? search, CancellationToken cancellationToken) =>
        await Search(search).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Startup>> GetHighlightedAsync(int max, CancellationToken cancellationToken) =>
        await WithCardData(context.Startups.Where(st => st.IsActive && st.IsHighlighted))
            .OrderBy(st => st.Name)
            .ThenBy(st => st.Id)
            .Take(max)
            .ToListAsync(cancellationToken);

    private IQueryable<Startup> Search(string? search)
    {
        var query = context.Startups.AsQueryable();
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return query.Where(st => EF.Functions.ILike(st.Name, pattern, LikeEscapeCharacter));
    }

    private IQueryable<Startup> Filter(bool isActive, string? search, int? categoryId, int? founderId, string? founderSearch)
    {
        var query = context.Startups.Where(st => st.IsActive == isActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{EscapeLikePattern(search.Trim())}%";
            query = query.Where(st => EF.Functions.ILike(st.Name, pattern, LikeEscapeCharacter));
        }

        if (categoryId is not null)
        {
            query = query.Where(st => st.StartupCategories.Any(sc => sc.CategoryId == categoryId));
        }

        if (founderId is not null)
        {
            query = query.Where(st => st.UserStartups.Any(us => us.UserId == founderId));
        }

        if (!string.IsNullOrWhiteSpace(founderSearch))
        {
            var pattern = $"%{EscapeLikePattern(founderSearch.Trim())}%";
            query = query.Where(st => st.UserStartups.Any(us =>
                us.User.IsActive && us.User.IsUser
                && (EF.Functions.ILike(us.User.Name, pattern, LikeEscapeCharacter)
                    || (us.User.Surname != null && EF.Functions.ILike(us.User.Surname, pattern, LikeEscapeCharacter))
                    || (us.User.Surname != null && EF.Functions.ILike(us.User.Name + " " + us.User.Surname, pattern, LikeEscapeCharacter)))));
        }

        return query;
    }

    private static IQueryable<Startup> WithCardData(IQueryable<Startup> query) =>
        query
            .AsNoTracking()
            .Include(st => st.Photos.Where(p => p.IsPrimary))
            .Include(st => st.StartupCategories.OrderBy(sc => sc.CategoryId))
                .ThenInclude(sc => sc.Category)
            .Include(st => st.Creator)
            .AsSplitQuery();

    private static string EscapeLikePattern(string value) =>
        value
            .Replace(LikeEscapeCharacter, LikeEscapeCharacter + LikeEscapeCharacter)
            .Replace("%", LikeEscapeCharacter + "%")
            .Replace("_", LikeEscapeCharacter + "_");
}
