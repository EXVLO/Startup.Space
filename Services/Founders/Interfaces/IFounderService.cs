using StartupLab.Models.ViewModels.Founders;
using StartupLab.Services.FileStorage;

namespace StartupLab.Services.Founders.Interfaces;

/// <summary>
/// The public founder pages. Founders are active accounts marked as users, mentors included (Q-FD-7).
/// The bootstrap admin is never shown.
/// </summary>
public interface IFounderService
{
    /// <summary>
    /// Gets one page of public founders, sorted by name and surname. <paramref name="search"/> matches part of the
    /// name, the surname or both. A page number outside the range shows the nearest page.
    /// </summary>
    Task<FounderListViewModel> GetFoundersPageAsync(string? search, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a public founder with their first startups, experience and, for signed-in viewers, contacts.
    /// Returns null if the user doesn't exist or their profile isn't public (see <see cref="PublicFounder"/>).
    /// </summary>
    Task<FounderDetailsViewModel?> GetDetailsAsync(int userId, bool isViewerSignedIn, CancellationToken cancellationToken);

    /// <summary>
    /// Opens a public founder's round photo, or their card photo when <paramref name="card"/> is true (the round one if
    /// there is no card photo). Returns null if they have no photo or their profile isn't public.
    /// </summary>
    Task<StoredFile?> GetPhotoAsync(int userId, bool card, CancellationToken cancellationToken);
}
