using StartupLab.Models.ViewModels.AboutUs;

namespace StartupLab.Services.Mentors.Interfaces;

/// <summary>
/// Mentors (active users with <c>IsMentor</c>) for About Us, the Team page and the Landing page's "Meet the Crew".
/// </summary>
public interface IMentorService
{
    /// <summary>
    /// Gets the About Us page data: the first mentors, sorted by name and surname, and whether there are more.
    /// </summary>
    Task<AboutUsViewModel> GetAboutUsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets up to 100 active mentors, sorted by name and surname. The list is empty when there are none.
    /// </summary>
    Task<IReadOnlyList<MentorCardViewModel>> GetMentorsAsync(CancellationToken cancellationToken);
}
