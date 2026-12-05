namespace StartupLab.Services.FileStorage;

/// <summary>
/// A stored file ready to send to the browser.
/// </summary>
/// <param name="Content">The file's content. The caller disposes it.</param>
/// <param name="ContentType">The MIME type, for example <c>image/jpeg</c>.</param>
/// <param name="DownloadName">The file name for a download, or null to show the file in the browser.</param>
public sealed record StoredFile(Stream Content, string ContentType, string? DownloadName);
