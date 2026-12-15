namespace StartupLab.Models.ViewModels.Account;

/// <summary>
/// The "Continue with Google" button. Show is false when Google sign-in is not set up.
/// FromRegister makes a new account without asking, because the user is already registering.
/// </summary>
public sealed record GoogleButtonViewModel(bool Show, bool FromRegister);
