namespace StartupLab.Models.ViewModels.Landing;

/// <summary>
/// Everything the home page shows: its texts, the residency steps, the highlighted startups and the About Us introduction.
/// </summary>
public class LandingViewModel
{
    /// <summary>
    /// The page texts by key (see <c>LandingTextKeys</c>). Use <see cref="Text"/> to read one.
    /// </summary>
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();

    public IReadOnlyList<ResidencyStepViewModel> Steps { get; init; } = [];

    public IReadOnlyList<LandingStartupViewModel> Startups { get; init; } = [];

    /// <summary>
    /// The About Us page's title, as admins set it at /Admin.
    /// </summary>
    public string AboutUsTitle { get; init; } = string.Empty;

    /// <summary>
    /// The About Us page's text as cleaned HTML, safe to write without encoding. Empty when it has none.
    /// </summary>
    public string AboutUsHtml { get; init; } = string.Empty;

    /// <summary>
    /// The text for a key, or an empty string when it is missing.
    /// </summary>
    public string Text(string key) => Texts.TryGetValue(key, out var value) ? value : string.Empty;

    /// <summary>
    /// A text kept as one item per line, without empty lines.
    /// </summary>
    public IReadOnlyList<string> Lines(string key) =>
        Text(key).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
}

public class ResidencyStepViewModel
{
    public int Number { get; init; }

    public string DateLabel { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}

/// <summary>
/// A highlighted startup card on the home page.
/// </summary>
public class LandingStartupViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    /// <summary>
    /// The first active category, shown as the purple tag. Null for none.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// The green status tag, for example "Live". Null for none.
    /// </summary>
    public string? Status { get; init; }

    public bool HasCover { get; init; }
}
