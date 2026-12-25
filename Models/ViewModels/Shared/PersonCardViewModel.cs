namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// A person card (founder, mentor or team member) in the home page's style: the photo or the initials, the name and a
/// short line.
/// </summary>
/// <param name="Description">The short line under the name, for example a bio or a role in a startup.</param>
/// <param name="Href">Where the card links to. Null links to the person's founder profile.</param>
/// <param name="IsSelected">True for the chosen card, for example the mentor whose booking form is open.</param>
/// <param name="HasPhoto">True when the person has a photo, shown from <c>/Founders/{id}/Card</c> instead of the initials.</param>
/// <param name="Badge">A tag next to the name besides Mentor, for example "Creator", or null.</param>
/// <param name="IsLink">False for a card that links nowhere, for example a team member whose profile isn't public.</param>
public sealed record PersonCardViewModel(int UserId, string Name, string? Surname, string? Description, bool IsMentor, string? Href = null, bool IsSelected = false, bool HasPhoto = false, string? Badge = null, bool IsLink = true)
{
    public string FullName => string.IsNullOrWhiteSpace(Surname) ? Name : $"{Name} {Surname}";

    /// <summary>
    /// The first letter of the first two words of the name, for example "IB" for "Ivan Bilugan".
    /// </summary>
    public string Initials => string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(w => char.ToUpperInvariant(w[0])));

    public string Url => Href ?? $"/Founders/{UserId}";
}
