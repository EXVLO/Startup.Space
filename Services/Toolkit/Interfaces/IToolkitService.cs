using StartupLab.Models.ViewModels.Toolkit;

namespace StartupLab.Services.Toolkit.Interfaces;

/// <summary>
/// Founders Toolkit videos (links), documents (links) and glossary. They have no <c>is_active</c>, so they are only hard deleted.
/// Pathways are not here yet: they have no table (Q-TK-1).
/// </summary>
public interface IToolkitService
{
    /// <summary>
    /// Gets the toolkit videos in display order. The list is empty when there are none.
    /// </summary>
    Task<ToolkitVideosViewModel> GetVideosAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a toolkit video by id, or null if not found.
    /// </summary>
    Task<ToolkitVideoItemViewModel?> GetVideoAsync(int toolkitVideoId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a toolkit video and returns it with its new id. The URL must be an http or https address.
    /// </summary>
    Task<ToolkitVideoItemViewModel> CreateVideoAsync(string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a video's link, title, description and position. The URL must be an http or https address.
    /// Returns false if the video doesn't exist.
    /// </summary>
    Task<bool> UpdateVideoAsync(int toolkitVideoId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a toolkit video. Returns false if the video doesn't exist.
    /// </summary>
    Task<bool> DeleteVideoAsync(int toolkitVideoId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the toolkit documents in display order. The list is empty when there are none.
    /// </summary>
    Task<ToolkitDocumentsViewModel> GetDocumentsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a toolkit document by id, or null if not found.
    /// </summary>
    Task<ToolkitDocumentItemViewModel?> GetDocumentAsync(int toolkitDocumentId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a toolkit document and returns it with its new id. The URL must be an http or https address.
    /// </summary>
    Task<ToolkitDocumentItemViewModel> CreateDocumentAsync(string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes a document's URL, title, description and position. The URL must be an http or https address.
    /// Returns false if the document doesn't exist.
    /// </summary>
    Task<bool> UpdateDocumentAsync(int toolkitDocumentId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a toolkit document. Returns false if the document doesn't exist.
    /// </summary>
    Task<bool> DeleteDocumentAsync(int toolkitDocumentId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the glossary entries in display order. The list is empty when there are none.
    /// </summary>
    Task<ToolkitGlossaryViewModel> GetGlossaryAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a glossary entry by id, or null if not found.
    /// </summary>
    Task<ToolkitGlossaryEntryViewModel?> GetGlossaryEntryAsync(int toolkitGlossaryId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a glossary entry and returns it with its new id.
    /// </summary>
    Task<ToolkitGlossaryEntryViewModel> CreateGlossaryEntryAsync(string term, string definition, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Changes an entry's term, definition and position. Returns false if the entry doesn't exist.
    /// </summary>
    Task<bool> UpdateGlossaryEntryAsync(int toolkitGlossaryId, string term, string definition, int displayOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a glossary entry. Returns false if the entry doesn't exist.
    /// </summary>
    Task<bool> DeleteGlossaryEntryAsync(int toolkitGlossaryId, CancellationToken cancellationToken);
}
