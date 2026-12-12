using StartupLab.Models.ViewModels.SitePages;
using StartupLab.Repositories.SitePages.Interfaces;
using StartupLab.Services.Markdown.Interfaces;
using StartupLab.Services.SitePages.Interfaces;

namespace StartupLab.Services.SitePages;

/// <summary>
/// Implementation of <see cref="ISitePageService"/>.
/// </summary>
public class SitePageService(ISitePageReadRepository pageReadRepository, ISitePageWriteRepository pageWriteRepository, IMarkdownRenderer markdown) : ISitePageService
{
    public const int MaxTitleLength = 200;

    public async Task<SitePageViewModel?> GetAsync(string slug, CancellationToken cancellationToken)
    {
        var page = await pageReadRepository.GetBySlugAsync(slug, cancellationToken);
        return page is null ? null : ToView(page.Slug, page.Title, page.Content);
    }

    public async Task<bool> UpdateAsync(string slug, string title, string content, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        title = title.Trim();
        if (title.Length > MaxTitleLength)
        {
            throw new ArgumentException($"The title can be at most {MaxTitleLength} characters.", nameof(title));
        }

        return await pageWriteRepository.UpdateAsync(slug, title, content ?? string.Empty, cancellationToken);
    }

    /// <summary>
    /// Builds the view model, including the HTML for the Markdown.
    /// </summary>
    public SitePageViewModel ToView(string slug, string title, string content) =>
        new()
        {
            Slug = slug,
            Title = title,
            Content = content,
            ContentHtml = markdown.ToHtml(content)
        };
}
