using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Repositories.SitePages.Interfaces;

namespace StartupLab.Repositories.SitePages;

/// <summary>
/// EF Core implementation of <see cref="ISitePageWriteRepository"/>.
/// </summary>
public class SitePageWriteRepository(ApplicationDbContext context) : ISitePageWriteRepository
{
    public async Task<bool> UpdateAsync(string slug, string title, string content, CancellationToken cancellationToken) =>
        await context.SitePages
            .Where(p => p.Slug == slug)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.Title, title)
                .SetProperty(p => p.Content, content)
                .SetProperty(p => p.DateModified, DateTime.UtcNow),
                cancellationToken) > 0;
}
