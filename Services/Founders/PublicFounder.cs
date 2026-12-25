using StartupLab.Models.Entities;

namespace StartupLab.Services.Founders;

/// <summary>
/// Who is shown as a founder on the public pages: active accounts marked as users, except the bootstrap admin.
/// </summary>
public static class PublicFounder
{
    /// <summary>
    /// True when the user's founder profile is public.
    /// </summary>
    public static bool IsPublic(User user, string? normalizedBootstrapEmail) =>
        user is { IsActive: true, IsUser: true }
        && (normalizedBootstrapEmail is null || user.NormalizedEmail != normalizedBootstrapEmail);
}
