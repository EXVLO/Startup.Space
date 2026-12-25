using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Categories;
using StartupLab.Models.ViewModels.Startups;
using StartupLab.Services.Founders;

namespace StartupLab.Services.Startups;

/// <summary>
/// Turns a startup loaded with its card data (primary photo, categories, creator) into a startup card.
/// </summary>
public static class StartupCards
{
    /// <summary>
    /// Makes the card. The creator's name links to their profile only when <see cref="PublicFounder"/> allows it.
    /// </summary>
    public static StartupCardViewModel ToCard(Startup startup, string? normalizedBootstrapEmail) =>
        new()
        {
            Id = startup.Id,
            Name = startup.Name,
            Description = startup.Description,
            IsActive = startup.IsActive,
            PrimaryPhotoAddressKey = startup.Photos.FirstOrDefault(p => p.IsPrimary)?.AddressKey,
            Categories = startup.StartupCategories
                .Where(sc => sc.Category.IsActive)
                .Select(sc => new CategoryItemViewModel { Id = sc.Category.Id, Title = sc.Category.Title, Description = sc.Category.Description, IsActive = sc.Category.IsActive })
                .ToList(),
            CreatorId = startup.Creator?.Id,
            CreatorName = startup.Creator is null ? null : FullName(startup.Creator),
            IsCreatorPublic = startup.Creator is not null && PublicFounder.IsPublic(startup.Creator, normalizedBootstrapEmail)
        };

    private static string FullName(User user) =>
        string.IsNullOrWhiteSpace(user.Surname) ? user.Name : $"{user.Name} {user.Surname}";
}
