namespace StartupLab.Services.Startups;

/// <summary>
/// Roles a person can have in a startup. The form suggests these, and any other text up to
/// <see cref="MaxLength"/> characters is allowed too (team decision).
/// </summary>
public static class StartupRoles
{
    public const int MaxLength = 50;

    /// <summary>
    /// The suggested roles, in the order the form shows them.
    /// </summary>
    public static readonly IReadOnlyList<string> Suggestions = ["CEO", "CTO", "CFO", "COO", "CMO", "Founder", "Co-founder", "Developer", "Designer"];
}
