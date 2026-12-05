using System.Text.RegularExpressions;
using StartupLab.Services.FileStorage.Interfaces;

namespace StartupLab.Services.FileStorage;

/// <summary>
/// Implementation of <see cref="IFileStorageService"/> that keeps files in a local folder outside <c>wwwroot</c>,
/// so they are only reachable through the app. The folder is <c>FileStorage:RootPath</c> in the settings,
/// or <c>App_Data/uploads</c> in the project folder.
/// </summary>
public partial class FileStorageService : IFileStorageService
{
    private readonly string root;

    public FileStorageService(IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = configuration["FileStorage:RootPath"];
        root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(environment.ContentRootPath, "App_Data", "uploads")
            : Path.Combine(environment.ContentRootPath, configured));
    }

    public async Task<string> SaveAsync(byte[] content, string folder, string extension, CancellationToken cancellationToken)
    {
        var (addressKey, path) = NewLocation(folder, extension);
        await File.WriteAllBytesAsync(path, content, cancellationToken);
        return addressKey;
    }

    public async Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken cancellationToken)
    {
        var (addressKey, path) = NewLocation(folder, extension);
        await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        await content.CopyToAsync(file, cancellationToken);
        return addressKey;
    }

    public Stream? OpenRead(string addressKey)
    {
        var path = Resolve(addressKey);
        return path is not null && File.Exists(path) ? File.OpenRead(path) : null;
    }

    public void Delete(string addressKey)
    {
        var path = Resolve(addressKey);
        if (path is not null && File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private (string AddressKey, string Path) NewLocation(string folder, string extension)
    {
        var addressKey = $"{folder.Trim('/')}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var path = Resolve(addressKey) ?? throw new ArgumentException("The folder or extension isn't a safe file path.", nameof(folder));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        return (addressKey, path);
    }

    /// <summary>
    /// Gets the full path for an address key, or null if the key could point outside the storage folder.
    /// </summary>
    // Only plain names are allowed, so a key like "../appsettings.json" from a bad database row can't read other files.
    private string? Resolve(string addressKey)
    {
        if (string.IsNullOrWhiteSpace(addressKey) || !SafeKey().IsMatch(addressKey) || addressKey.Contains(".."))
        {
            return null;
        }

        var path = Path.GetFullPath(Path.Combine(root, addressKey));
        return path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? path : null;
    }

    [GeneratedRegex("^[a-z0-9]+(/[a-z0-9]+)*/[a-z0-9]+\\.[a-z0-9]+$")]
    private static partial Regex SafeKey();
}
