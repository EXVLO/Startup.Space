using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.AboutUs;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.Mentors.Interfaces;

namespace StartupLab.Services.Mentors;

/// <summary>
/// Implementation of <see cref="IMentorService"/>.
/// </summary>
public class MentorService(IUserReadRepository userReadRepository) : IMentorService
{
    // The About Us wireframe shows three mentor cards.
    private const int AboutUsMentors = 3;
    private const int MaxMentors = 100;

    public async Task<AboutUsViewModel> GetAboutUsAsync(CancellationToken cancellationToken)
    {
        // One extra is loaded to know whether to show the link to the Team page.
        var mentors = await userReadRepository.GetMentorsAsync(AboutUsMentors + 1, cancellationToken);

        return new AboutUsViewModel
        {
            Mentors = mentors
                .Take(AboutUsMentors)
                .Select(ToCard)
                .ToList(),
            HasMoreMentors = mentors.Count > AboutUsMentors
        };
    }

    public async Task<IReadOnlyList<MentorCardViewModel>> GetMentorsAsync(CancellationToken cancellationToken)
    {
        var mentors = await userReadRepository.GetMentorsAsync(MaxMentors, cancellationToken);
        return mentors.Select(ToCard).ToList();
    }

    private static MentorCardViewModel ToCard(User user) =>
        new()
        {
            UserId = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Description = user.Description,
            PhotoAddressKey = user.Photo?.AddressKey
        };
}
