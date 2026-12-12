using StartupLab.Models.ViewModels.SitePages;

namespace StartupLab.Services.SitePages.Interfaces;

/// <summary>
/// The Privacy Policy and FAQ pages. An admin edits the Markdown; the site shows the cleaned HTML.
/// </summary>
public interface ISitePageService
{
    /// <summary>
    /// Gets a page by its slug, or null if there isn't one.
    /// </summary>
    Task<SitePageViewModel?> GetAsync(string slug, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a page's title and Markdown content. Returns false if the slug doesn't exist.
    /// </summary>
    Task<bool> UpdateAsync(string slug, string title, string content, CancellationToken cancellationToken);
}
