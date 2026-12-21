using StartupLab.Services.FileStorage.Interfaces;

namespace StartupLab.Services.FileStorage;

/// <summary>
/// Copies the files that seeded rows point to, such as the cover photos of the startups added by a migration, from
/// <c>Data/SeedFiles</c> into file storage. <c>Data/SeedFiles/startups/thalio.jpg</c> becomes the address key
/// <c>seed/startups/thalio.jpg</c>. Files already in storage are left alone, so an admin's replacement is kept.
/// </summary>
public static class SeedFiles
{
    public const string KeyPrefix = "seed";

    public static async Task CopyAsync(IFileStorageService storage, string contentRootPath, CancellationToken cancellationToken)
    {
        var folder = Path.Combine(contentRootPath, "Data", "SeedFiles");
        if (!Directory.Exists(folder))
        {
            return;
        }

        foreach (var path in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(folder, path).Replace(Path.DirectorySeparatorChar, '/');
            await storage.CopyIfMissingAsync($"{KeyPrefix}/{relative}", path, cancellationToken);
        }
    }
}
