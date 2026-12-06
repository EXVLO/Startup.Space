using StartupLab.Models.ViewModels.Founders;

namespace StartupLab.Services.Founders.Interfaces;

/// <summary>
/// The public founder pages. Every active user is a founder, mentors included (Q-FD-7).
/// </summary>
public interface IFounderService
{
    /// <summary>
    /// Gets one page of active founders, sorted by name and surname. <paramref name="search"/> matches part of the
    /// name, the surname or both. A page number outside the range shows the nearest page.
    /// </summary>
    Task<FounderListViewModel> GetFoundersPageAsync(string? search, int page, CancellationToken cancellationToken);

    /// <summary>
    /// Gets an active founder with their first startups, experience and, for signed-in viewers, contacts.
    /// Returns null if the user doesn't exist or is inactive.
    /// </summary>
    Task<FounderDetailsViewModel?> GetDetailsAsync(int userId, bool isViewerSignedIn, CancellationToken cancellationToken);
}
