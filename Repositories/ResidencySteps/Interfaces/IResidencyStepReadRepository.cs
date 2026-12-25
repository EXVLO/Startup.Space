using StartupLab.Models.Entities;

namespace StartupLab.Repositories.ResidencySteps.Interfaces;

/// <summary>
/// Reads the steps of "Your path into the residency".
/// </summary>
public interface IResidencyStepReadRepository
{
    /// <summary>
    /// Gets every step in display order.
    /// </summary>
    Task<IReadOnlyList<ResidencyStep>> GetAllAsync(CancellationToken cancellationToken);
}
