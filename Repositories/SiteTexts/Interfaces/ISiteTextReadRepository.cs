namespace StartupLab.Repositories.SiteTexts.Interfaces;

/// <summary>
/// Reads the short page texts in <c>site_text</c>.
/// </summary>
public interface ISiteTextReadRepository
{
    /// <summary>
    /// Gets the texts whose key starts with one of the prefixes, by key. Pass no prefixes to get all of them.
    /// </summary>
    Task<IReadOnlyDictionary<string, string>> GetAsync(IReadOnlyCollection<string> prefixes, CancellationToken cancellationToken);
}
