using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.Users.Interfaces;

namespace StartupLab.Repositories.Users;

/// <summary>
/// EF Core implementation of <see cref="IUserReadRepository"/>.
/// </summary>
public class UserReadRepository(ApplicationDbContext context) : IUserReadRepository
{
    // Npgsql sends ESCAPE '' when no escape character is given, so it has to be passed explicitly.
    private const string LikeEscapeCharacter = @"\";

    public async Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);

    // Identity stores NormalizedEmail in upper case, and the column has a unique index.
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.NormalizedEmail == email.Trim().ToUpperInvariant(), cancellationToken);

    public async Task<User?> GetProfileAsync(int userId, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .Include(u => u.Photo)
            .Include(u => u.Contacts.OrderBy(c => c.Id))
            .Include(u => u.Experiences.OrderBy(e => e.Id))
            .AsSplitQuery()
            .SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<IReadOnlyList<User>> GetUsersAsync(bool isActive, string? search, int skip, int take, CancellationToken cancellationToken) =>
        await Filter(isActive, search)
            .AsNoTracking()
            .Include(u => u.Photo)
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Surname)
            .ThenBy(u => u.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<int> CountUsersAsync(bool isActive, string? search, CancellationToken cancellationToken) =>
        await Filter(isActive, search).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetFoundersAsync(string? search, string? hiddenNormalizedEmail, int skip, int take, CancellationToken cancellationToken) =>
        await MatchName(PublicFounders(hiddenNormalizedEmail), search)
            .AsNoTracking()
            .Include(u => u.Photo)
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Surname)
            .ThenBy(u => u.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<int> CountFoundersAsync(string? search, string? hiddenNormalizedEmail, CancellationToken cancellationToken) =>
        await MatchName(PublicFounders(hiddenNormalizedEmail), search).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetMentorsAsync(int max, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .Include(u => u.Photo)
            .Where(u => u.IsActive && u.IsMentor)
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Surname)
            .ThenBy(u => u.Id)
            .Take(max)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetInvestorsAsync(int max, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .Include(u => u.Photo)
            .Where(u => u.IsActive && u.IsInvestor)
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Surname)
            .ThenBy(u => u.Id)
            .Take(max)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetHighlightedAsync(int max, string? hiddenNormalizedEmail, CancellationToken cancellationToken) =>
        await PublicFounders(hiddenNormalizedEmail)
            .AsNoTracking()
            .Include(u => u.Photo)
            .Where(u => u.IsHighlighted)
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Surname)
            .ThenBy(u => u.Id)
            .Take(max)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetForAdminAsync(string? search, int skip, int take, CancellationToken cancellationToken) =>
        await Search(search)
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Surname)
            .ThenBy(u => u.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<int> CountForAdminAsync(string? search, CancellationToken cancellationToken) =>
        await Search(search).CountAsync(cancellationToken);

    public async Task<int> CountAdminsAsync(CancellationToken cancellationToken) =>
        await context.Users.CountAsync(u => u.IsAdmin, cancellationToken);

    public async Task<int> CountActiveAdminsAsync(CancellationToken cancellationToken) =>
        await context.Users.CountAsync(u => u.IsAdmin && u.IsActive, cancellationToken);

    private IQueryable<User> Search(string? search)
    {
        var query = context.Users.AsQueryable();
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return query.Where(u =>
            EF.Functions.ILike(u.Name, pattern, LikeEscapeCharacter)
            || (u.Surname != null && EF.Functions.ILike(u.Surname, pattern, LikeEscapeCharacter))
            || (u.Surname != null && EF.Functions.ILike(u.Name + " " + u.Surname, pattern, LikeEscapeCharacter))
            || (u.Email != null && EF.Functions.ILike(u.Email, pattern, LikeEscapeCharacter)));
    }

    private IQueryable<User> Filter(bool isActive, string? search) =>
        MatchName(context.Users.Where(u => u.IsActive == isActive), search);

    private IQueryable<User> PublicFounders(string? hiddenNormalizedEmail) =>
        context.Users.Where(u => u.IsActive && u.IsUser && (hiddenNormalizedEmail == null || u.NormalizedEmail != hiddenNormalizedEmail));

    private static IQueryable<User> MatchName(IQueryable<User> query, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return query.Where(u =>
            EF.Functions.ILike(u.Name, pattern, LikeEscapeCharacter)
            || (u.Surname != null && EF.Functions.ILike(u.Surname, pattern, LikeEscapeCharacter))
            || (u.Surname != null && EF.Functions.ILike(u.Name + " " + u.Surname, pattern, LikeEscapeCharacter)));
    }

    private static string EscapeLikePattern(string value) =>
        value
            .Replace(LikeEscapeCharacter, LikeEscapeCharacter + LikeEscapeCharacter)
            .Replace("%", LikeEscapeCharacter + "%")
            .Replace("_", LikeEscapeCharacter + "_");
}
