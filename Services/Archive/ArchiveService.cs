using Microsoft.Extensions.Options;
using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Archive;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.Archive.Interfaces;
using StartupLab.Services.Startups;

namespace StartupLab.Services.Archive;

/// <summary>
/// Implementation of <see cref="IArchiveService"/>.
/// </summary>
public class ArchiveService(IStartupReadRepository startupReadRepository, IUserReadRepository userReadRepository, IOptions<AdminOptions> adminOptions) : IArchiveService
{
    private const int PageSize = 12;
    private const int MaxSearchLength = 100;

    private readonly string? bootstrapEmail = adminOptions.Value.NormalizedBootstrapEmail;

    public async Task<ArchiveViewModel> GetArchiveAsync(ArchiveTab tab, string? search, int page, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (search?.Length > MaxSearchLength)
        {
            search = search[..MaxSearchLength];
        }

        var startupCount = await startupReadRepository.CountStartupsAsync(false, null, null, null, null, cancellationToken);
        var founderCount = await userReadRepository.CountUsersAsync(false, null, cancellationToken);

        var matching = tab == ArchiveTab.Startups
            ? await startupReadRepository.CountStartupsAsync(false, search, null, null, null, cancellationToken)
            : await userReadRepository.CountUsersAsync(false, search, cancellationToken);
        var totalPages = Math.Max(1, (matching + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, totalPages);
        var skip = (page - 1) * PageSize;

        IReadOnlyList<StartupCardViewModel> startups = [];
        IReadOnlyList<ArchivedFounderViewModel> founders = [];
        if (tab == ArchiveTab.Startups)
        {
            var rows = await startupReadRepository.GetStartupsAsync(false, search, null, null, null, skip, PageSize, cancellationToken);
            startups = rows.Select(ToCard).ToList();
        }
        else
        {
            var rows = await userReadRepository.GetUsersAsync(false, search, skip, PageSize, cancellationToken);
            founders = rows
                .Select(u => new ArchivedFounderViewModel { Name = u.Name, Surname = u.Surname })
                .ToList();
        }

        return new ArchiveViewModel
        {
            Tab = tab,
            Startups = startups,
            Founders = founders,
            StartupCount = startupCount,
            FounderCount = founderCount,
            Search = search,
            Page = page,
            TotalPages = totalPages
        };
    }

    private StartupCardViewModel ToCard(Startup startup) =>
        StartupCards.ToCard(startup, bootstrapEmail);
}
