using StartupLab.Models.Entities;
using StartupLab.Models.ViewModels.Toolkit;
using StartupLab.Repositories.ToolkitDocuments.Interfaces;
using StartupLab.Repositories.ToolkitGlossaries.Interfaces;
using StartupLab.Repositories.ToolkitVideos.Interfaces;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Toolkit.Interfaces;

namespace StartupLab.Services.Toolkit;

/// <summary>
/// Implementation of <see cref="IToolkitService"/>.
/// </summary>
public class ToolkitService(IToolkitVideoReadRepository videoReadRepository, IToolkitVideoWriteRepository videoWriteRepository, IToolkitDocumentReadRepository documentReadRepository, IToolkitDocumentWriteRepository documentWriteRepository, IToolkitGlossaryReadRepository glossaryReadRepository, IToolkitGlossaryWriteRepository glossaryWriteRepository, IFileStorageService fileStorage) : IToolkitService
{
    private const int MaxVideos = 50;
    private const int MaxDocuments = 50;
    private const int MaxGlossaryEntries = 200;

    public async Task<ToolkitVideosViewModel> GetVideosAsync(CancellationToken cancellationToken)
    {
        var videos = await videoReadRepository.GetVideosAsync(MaxVideos, cancellationToken);
        return new ToolkitVideosViewModel { Videos = videos.Select(ToItem).ToList() };
    }

    public async Task<ToolkitVideoItemViewModel?> GetVideoAsync(int toolkitVideoId, CancellationToken cancellationToken)
    {
        var video = await videoReadRepository.GetByIdAsync(toolkitVideoId, cancellationToken);
        return video is null ? null : ToItem(video);
    }

    public async Task<ToolkitVideoItemViewModel> CreateVideoAsync(string addressKey, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(addressKey);

        var video = await videoWriteRepository.CreateAsync(addressKey.Trim(), Clean(title), Clean(description), displayOrder, cancellationToken);
        return ToItem(video);
    }

    public async Task<bool> UpdateVideoAsync(int toolkitVideoId, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await videoWriteRepository.UpdateAsync(toolkitVideoId, Clean(title), Clean(description), displayOrder, cancellationToken);

    public async Task<bool> DeleteVideoAsync(int toolkitVideoId, CancellationToken cancellationToken)
    {
        var addressKey = await videoWriteRepository.DeleteAsync(toolkitVideoId, cancellationToken);
        if (addressKey is null)
        {
            return false;
        }

        fileStorage.Delete(addressKey);
        return true;
    }

    public async Task<ToolkitDocumentsViewModel> GetDocumentsAsync(CancellationToken cancellationToken)
    {
        var documents = await documentReadRepository.GetDocumentsAsync(MaxDocuments, cancellationToken);
        return new ToolkitDocumentsViewModel { Documents = documents.Select(ToItem).ToList() };
    }

    public async Task<ToolkitDocumentItemViewModel?> GetDocumentAsync(int toolkitDocumentId, CancellationToken cancellationToken)
    {
        var document = await documentReadRepository.GetByIdAsync(toolkitDocumentId, cancellationToken);
        return document is null ? null : ToItem(document);
    }

    public async Task<ToolkitDocumentItemViewModel> CreateDocumentAsync(string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken)
    {
        var document = await documentWriteRepository.CreateAsync(CheckUrl(url), Clean(title), Clean(description), displayOrder, cancellationToken);
        return ToItem(document);
    }

    public async Task<bool> UpdateDocumentAsync(int toolkitDocumentId, string url, string? title, string? description, int displayOrder, CancellationToken cancellationToken) =>
        await documentWriteRepository.UpdateAsync(toolkitDocumentId, CheckUrl(url), Clean(title), Clean(description), displayOrder, cancellationToken);

    public async Task<bool> DeleteDocumentAsync(int toolkitDocumentId, CancellationToken cancellationToken) =>
        await documentWriteRepository.DeleteAsync(toolkitDocumentId, cancellationToken);

    public async Task<ToolkitGlossaryViewModel> GetGlossaryAsync(CancellationToken cancellationToken)
    {
        var entries = await glossaryReadRepository.GetEntriesAsync(MaxGlossaryEntries, cancellationToken);
        return new ToolkitGlossaryViewModel { Entries = entries.Select(ToItem).ToList() };
    }

    public async Task<ToolkitGlossaryEntryViewModel?> GetGlossaryEntryAsync(int toolkitGlossaryId, CancellationToken cancellationToken)
    {
        var entry = await glossaryReadRepository.GetByIdAsync(toolkitGlossaryId, cancellationToken);
        return entry is null ? null : ToItem(entry);
    }

    public async Task<ToolkitGlossaryEntryViewModel> CreateGlossaryEntryAsync(string term, string definition, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition);

        var entry = await glossaryWriteRepository.CreateAsync(term.Trim(), definition.Trim(), displayOrder, cancellationToken);
        return ToItem(entry);
    }

    public async Task<bool> UpdateGlossaryEntryAsync(int toolkitGlossaryId, string term, string definition, int displayOrder, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition);

        return await glossaryWriteRepository.UpdateAsync(toolkitGlossaryId, term.Trim(), definition.Trim(), displayOrder, cancellationToken);
    }

    public async Task<bool> DeleteGlossaryEntryAsync(int toolkitGlossaryId, CancellationToken cancellationToken) =>
        await glossaryWriteRepository.DeleteAsync(toolkitGlossaryId, cancellationToken);

    /// <summary>
    /// Trims a text value and turns a blank one into null.
    /// </summary>
    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>
    /// Returns the trimmed URL, or throws if it isn't an absolute http or https address.
    /// </summary>
    private static string CheckUrl(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        // Only http and https are allowed, so a "javascript:" link can't end up in a page.
        var trimmed = url.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("The URL must be an absolute http or https address.", nameof(url));
        }

        return trimmed;
    }

    private static ToolkitVideoItemViewModel ToItem(ToolkitVideo video) =>
        new()
        {
            Id = video.Id,
            AddressKey = video.AddressKey,
            Title = video.Title,
            Description = video.Description,
            DisplayOrder = video.DisplayOrder
        };

    private static ToolkitDocumentItemViewModel ToItem(ToolkitDocument document) =>
        new()
        {
            Id = document.Id,
            Url = document.Url,
            Title = document.Title,
            Description = document.Description,
            DisplayOrder = document.DisplayOrder
        };

    private static ToolkitGlossaryEntryViewModel ToItem(ToolkitGlossary entry) =>
        new()
        {
            Id = entry.Id,
            Term = entry.Term,
            Definition = entry.Definition,
            DisplayOrder = entry.DisplayOrder
        };
}
