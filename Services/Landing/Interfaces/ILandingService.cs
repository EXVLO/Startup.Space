using StartupLab.Models.ViewModels.Landing;

namespace StartupLab.Services.Landing.Interfaces;

/// <summary>
/// The home page content: texts and residency steps from the database, highlighted startups and the About Us introduction.
/// </summary>
public interface ILandingService
{
    /// <summary>
    /// Gets the home page. Shows at most <see cref="LandingService.MaxStartups"/> highlighted startups.
    /// </summary>
    Task<LandingViewModel> GetLandingAsync(CancellationToken cancellationToken);
}
