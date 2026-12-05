namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One document of a startup, with the address to download it.
/// </summary>
public class StartupDocumentViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// The title given on upload, or the original file name.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Where the document is downloaded: <c>/Startups/{id}/Documents/{documentId}</c>.
    /// </summary>
    public string Url { get; init; } = string.Empty;
}
