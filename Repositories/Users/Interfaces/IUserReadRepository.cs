using StartupLab.Models.Entities;

namespace StartupLab.Repositories.Users.Interfaces;

/// <summary>
/// Reads users from the database. Results are not tracked, so changing them saves nothing.
/// </summary>
public interface IUserReadRepository
{
    /// <summary>
    /// Gets a user by id, or null if not found.
    /// </summary>
    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a user by email, ignoring case, or null if not found.
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a user with their photo, contacts and experiences, or null if not found.
    /// </summary>
    Task<User?> GetProfileAsync(int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of active or inactive users with their photo, sorted by name and surname.
    /// <paramref name="search"/> matches part of the name, the surname or both, ignoring case. A null search is not applied.
    /// </summary>
    Task<IReadOnlyList<User>> GetUsersAsync(bool isActive, string? search, int skip, int take, CancellationToken cancellationToken);

    /// <summary>
    /// Counts the users that <see cref="GetUsersAsync"/> would return with the same filters. Used for paging.
    /// </summary>
    Task<int> CountUsersAsync(bool isActive, string? search, CancellationToken cancellationToken);

    /// <summary>
    /// Gets up to <paramref name="max"/> active mentors with their photo, sorted by name and surname.
    /// </summary>
    Task<IReadOnlyList<User>> GetMentorsAsync(int max, CancellationToken cancellationToken);

    /// <summary>
    /// Gets up to <paramref name="max"/> active investors with their photo, sorted by name and surname.
    /// </summary>
    Task<IReadOnlyList<User>> GetInvestorsAsync(int max, CancellationToken cancellationToken);

    /// <summary>
    /// Gets up to <paramref name="max"/> active highlighted users with their photo, sorted by name and surname.
    /// </summary>
    Task<IReadOnlyList<User>> GetHighlightedAsync(int max, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of users, active and inactive, sorted by name and surname.
    /// <paramref name="search"/> matches part of the name, the surname, both, or the email, ignoring case.
    /// </summary>
    Task<IReadOnlyList<User>> GetForAdminAsync(string? search, int skip, int take, CancellationToken cancellationToken);

    /// <summary>
    /// Counts the users that <see cref="GetForAdminAsync"/> would return with the same search.
    /// </summary>
    Task<int> CountForAdminAsync(string? search, CancellationToken cancellationToken);

    /// <summary>
    /// Counts users who have the admin role, active or not.
    /// </summary>
    Task<int> CountAdminsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Counts active users who have the admin role.
    /// </summary>
    Task<int> CountActiveAdminsAsync(CancellationToken cancellationToken);
}
