namespace StartupLab.Models.Entities;

/// <summary>
/// One short text on a page that an admin can change later, such as the home page title.
/// The key says where it is used, for example <c>hero.title</c>. Keys are listed in <c>LandingTextKeys</c>.
/// </summary>
public class SiteText
{
    public string Key { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public DateTime? DateModified { get; set; }
}
