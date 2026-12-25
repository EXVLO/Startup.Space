using StartupLab.Services.FileStorage;

namespace StartupLab.Services.Startups;

/// <summary>
/// Everything the create form sends for a new startup.
/// </summary>
/// <param name="Name">The startup's name. Required.</param>
/// <param name="Description">The description, or null.</param>
/// <param name="Role">The creator's role in the startup, for example CEO, or null.</param>
/// <param name="CategoryIds">The chosen categories. Inactive or missing ones are skipped.</param>
/// <param name="Cover">The cover photo, or null for none.</param>
/// <param name="Documents">Documents to upload. Empty for none.</param>
/// <param name="Links">Links as URL and optional title. Rows with a blank URL are skipped.</param>
/// <param name="LogoCrop">The part of the cover picture used for the round logo, or null for the middle square.</param>
public sealed record NewStartup(string Name, string? Description, string? Role, IReadOnlyCollection<int> CategoryIds, FileUpload? Cover, IReadOnlyList<FileUpload> Documents, IReadOnlyList<(string? Url, string? Title)> Links, ImageCrop? LogoCrop = null);
