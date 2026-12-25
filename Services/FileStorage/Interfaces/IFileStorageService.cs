namespace StartupLab.Services.FileStorage.Interfaces;

/// <summary>
/// Saves, reads and deletes uploaded files. An <c>address_key</c> in the database is the file's path inside the
/// storage folder, for example <c>startups/17/documents/3f2a....pdf</c> (team decision for Q-DATA-2).
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Saves the bytes under <paramref name="folder"/> with a new random name and returns the address key.
    /// </summary>
    Task<string> SaveAsync(byte[] content, string folder, string extension, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the stream under <paramref name="folder"/> with a new random name and returns the address key.
    /// </summary>
    Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken cancellationToken);

    /// <summary>
    /// Opens a stored file for reading, or returns null if the key is invalid or the file doesn't exist.
    /// </summary>
    Stream? OpenRead(string addressKey);

    /// <summary>
    /// Deletes a stored file. Does nothing if the key is invalid or the file doesn't exist.
    /// </summary>
    void Delete(string addressKey);

    /// <summary>
    /// Copies the file at <paramref name="sourcePath"/> to <paramref name="addressKey"/> unless a file is already there.
    /// Does nothing if the key is invalid.
    /// </summary>
    Task CopyIfMissingAsync(string addressKey, string sourcePath, CancellationToken cancellationToken);
}
