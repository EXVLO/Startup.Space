namespace StartupLab.Services.Startups;

/// <summary>
/// Most parts one startup can have, so a single startup can't fill the storage (team decision).
/// Each limit is checked before adding, so two uploads at exactly the same moment can still go one over (known gap).
/// </summary>
public static class StartupLimits
{
    public const int MaxDocuments = 20;
    public const int MaxLinks = 20;
    public const int MaxMembers = 20;
    public const int MaxPhotos = 20;
    public const int MaxVideos = 5;

    /// <summary>
    /// How many links the create form offers. More can be added on the edit page.
    /// </summary>
    public const int LinksOnCreate = 3;
}
