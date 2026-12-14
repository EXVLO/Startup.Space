using StartupLab.Models.Entities;

namespace StartupLab.Repositories.ToolkitVideos.Interfaces;

/// <summary>
/// Adds, changes and deletes toolkit videos. They have no <c>is_active</c>, so they are only hard deleted.
/// A video is a link, not a stored file.
/// </summary>
public interface IToolkitVideoWriteRepository
{
    /// <summary>
    /// Adds a toolkit video and returns it with its new id.
    /// </summary>
    Task<ToolkitVideo> CreateAsync(string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a video's link, title, description and position. Returns false if the video doesn't exist.
    /// </summary>
    Task<bool> UpdateAsync(int toolkitVideoId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a toolkit video. Returns false if the video doesn't exist.
    /// </summary>
    Task<bool> DeleteAsync(int toolkitVideoId, CancellationToken cancellationToken);
}
