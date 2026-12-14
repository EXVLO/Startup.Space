namespace StartupLab.Repositories.SitePages.Interfaces;

/// <summary>
/// Changes the text of a page an admin edits.
/// </summary>
public interface ISitePageWriteRepository
{
    /// <summary>
    /// Changes a page's title and Markdown content. Returns false if the slug doesn't exist.
    /// </summary>
    Task<bool> UpdateAsync(string slug, string title, string content, CancellationToken cancellationToken);
}
