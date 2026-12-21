using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.ResidencySteps.Interfaces;

namespace StartupLab.Repositories.ResidencySteps;

/// <summary>
/// EF Core implementation of <see cref="IResidencyStepReadRepository"/>.
/// </summary>
public class ResidencyStepReadRepository(ApplicationDbContext context) : IResidencyStepReadRepository
{
    public async Task<IReadOnlyList<ResidencyStep>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.ResidencySteps
            .AsNoTracking()
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.Id)
            .ToListAsync(cancellationToken);
}
