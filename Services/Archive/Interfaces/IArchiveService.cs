using StartupLab.Models.ViewModels.Archive;

namespace StartupLab.Services.Archive.Interfaces;

/// <summary>
/// The public Archive: inactive startups and inactive founders (names only).
/// </summary>
public interface IArchiveService
{
    /// <summary>
    /// Gets one page of the chosen tab, with the total counts of both tabs. <paramref name="search"/> matches part of
    /// the startup name, or the founder's name, surname or both. A page number outside the range shows the nearest page.
    /// </summary>
    Task<ArchiveViewModel> GetArchiveAsync(ArchiveTab tab, string? search, int page, CancellationToken cancellationToken);
}
