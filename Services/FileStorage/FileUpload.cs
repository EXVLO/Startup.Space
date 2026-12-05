namespace StartupLab.Services.FileStorage;

/// <summary>
/// A file someone uploaded, without tying services to ASP.NET Core's <c>IFormFile</c>.
/// </summary>
/// <param name="FileName">The name the file had on the user's computer, for example <c>pitch-deck.pdf</c>.</param>
/// <param name="Length">Size in bytes.</param>
/// <param name="OpenReadStream">Opens the file's content for reading.</param>
public sealed record FileUpload(string FileName, long Length, Func<Stream> OpenReadStream);
