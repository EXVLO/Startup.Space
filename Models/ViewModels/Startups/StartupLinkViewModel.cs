namespace StartupLab.Models.ViewModels.Startups;

/// <summary>
/// One link of a startup, such as its website.
/// </summary>
public class StartupLinkViewModel
{
    public int Id { get; init; }

    /// <summary>
    /// The address. Links added through the service are always http or https.
    /// </summary>
    public string Url { get; init; } = string.Empty;

    public string? Title { get; init; }

    public string? Description { get; init; }

    /// <summary>
    /// Position in the list. Lower numbers come first.
    /// </summary>
    public int DisplayOrder { get; init; }
}
