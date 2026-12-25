namespace StartupLab.Models.Entities;

/// <summary>
/// The profile photo of a user. A user has at most one.
/// </summary>
public class UserPhoto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    /// <summary>
    /// Key of the stored round photo: a 400x400 square shown in a circle (page headers).
    /// </summary>
    public string AddressKey { get; set; } = string.Empty;

    /// <summary>
    /// Key of the stored card photo: a 600x450 rectangle shown on person cards, or null for photos uploaded before
    /// cards had their own crop (the round photo is used then).
    /// </summary>
    public string? CardAddressKey { get; set; }

    public DateTime DateCreated { get; set; }

    public User User { get; set; } = null!;
}
