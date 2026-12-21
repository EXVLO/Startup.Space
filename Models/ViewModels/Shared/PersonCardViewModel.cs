namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// A person card (founder or mentor) in the home page's style: initials in place of a photo, the name and a short line.
/// </summary>
public sealed record PersonCardViewModel(int UserId, string Name, string? Surname, string? Description, bool IsMentor)
{
    public string FullName => string.IsNullOrWhiteSpace(Surname) ? Name : $"{Name} {Surname}";

    /// <summary>
    /// The first letter of the first two words of the name, for example "IB" for "Ivan Bilugan".
    /// </summary>
    public string Initials => string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(w => char.ToUpperInvariant(w[0])));
}
