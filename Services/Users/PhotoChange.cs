namespace StartupLab.Services.Users;

/// <summary>
/// Result of setting a user's photo: whether it was saved, and the address keys of the replaced files (already deleted).
/// </summary>
public sealed record PhotoChange(bool Saved, IReadOnlyList<string> PreviousAddressKeys);
