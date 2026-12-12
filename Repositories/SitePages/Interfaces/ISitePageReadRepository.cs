using StartupLab.Models.Entities;

namespace StartupLab.Repositories.SitePages.Interfaces;

/// <summary>
/// Reads pages whose text an admin edits. Results are not tracked, so changing them saves nothing.
/// </summary>
public interface ISitePageReadRepository
{
    /// <summary>
    /// Gets a page by its slug, or null if there isn't one.
    /// </summary>
    Task<SitePage?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
}
