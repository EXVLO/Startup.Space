using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Repositories.SiteTexts.Interfaces;

namespace StartupLab.Repositories.SiteTexts;

/// <summary>
/// EF Core implementation of <see cref="ISiteTextReadRepository"/>.
/// </summary>
public class SiteTextReadRepository(ApplicationDbContext context) : ISiteTextReadRepository
{
    public async Task<IReadOnlyDictionary<string, string>> GetAsync(IReadOnlyCollection<string> prefixes, CancellationToken cancellationToken)
    {
        // The table is small (a few dozen rows), so it is read whole and filtered here.
        var texts = await context.SiteTexts
            .AsNoTracking()
            .ToDictionaryAsync(t => t.Key, t => t.Value, cancellationToken);
        return prefixes.Count == 0
            ? texts
            : texts.Where(t => prefixes.Any(p => t.Key.StartsWith(p, StringComparison.Ordinal))).ToDictionary();
    }
}
