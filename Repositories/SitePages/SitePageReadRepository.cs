using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.SitePages.Interfaces;

namespace StartupLab.Repositories.SitePages;

/// <summary>
/// EF Core implementation of <see cref="ISitePageReadRepository"/>.
/// </summary>
public class SitePageReadRepository(ApplicationDbContext context) : ISitePageReadRepository
{
    public async Task<SitePage?> GetBySlugAsync(string slug, CancellationToken cancellationToken) =>
        await context.SitePages
            .AsNoTracking()
            .SingleOrDefaultAsync(p => p.Slug == slug, cancellationToken);
}
