namespace StartupLab.Services.Startups;

/// <summary>
/// Result of creating a startup: its id, or what was wrong with the form.
/// </summary>
/// <param name="StartupId">The new startup's id, or null if nothing was created.</param>
/// <param name="Error">What to fix, safe to show on the form, or null when it worked.</param>
public sealed record StartupCreateResult(int? StartupId, string? Error);
