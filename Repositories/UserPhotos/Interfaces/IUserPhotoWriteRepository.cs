namespace StartupLab.Repositories.UserPhotos.Interfaces;

/// <summary>
/// Adds, replaces and deletes user photos. Each user has at most one photo, stored as a round and a card picture.
/// </summary>
public interface IUserPhotoWriteRepository
{
    /// <summary>
    /// Adds the user's photo, or replaces it if they already have one.
    /// </summary>
    /// <returns>The previous photo's address keys (round and card), or an empty list if the user had no photo.</returns>
    Task<IReadOnlyList<string>> SetByUserIdAsync(int userId, string addressKey, string cardAddressKey, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the user's photo.
    /// </summary>
    /// <returns>The removed photo's address keys (round and card), or an empty list if the user had no photo.</returns>
    Task<IReadOnlyList<string>> DeleteByUserIdAsync(int userId, CancellationToken cancellationToken);
}
