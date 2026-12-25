namespace StartupLab.Services.FileStorage;

/// <summary>
/// Which uploads are allowed: file type, size and content (team decision for Q-SU-8).
/// The first bytes of the file are checked too, so a renamed file of another type is rejected.
/// </summary>
public static class UploadRules
{
    /// <summary>
    /// Largest cover photo, in bytes (5 MB).
    /// </summary>
    public const long MaxCoverBytes = 5 * 1024 * 1024;

    /// <summary>
    /// Largest document, in bytes (10 MB).
    /// </summary>
    public const long MaxDocumentBytes = 10 * 1024 * 1024;

    /// <summary>
    /// Largest video, in bytes (50 MB).
    /// </summary>
    public const long MaxVideoBytes = 50 * 1024 * 1024;

    /// <summary>
    /// File types allowed for cover photos, for the file picker.
    /// </summary>
    public const string CoverAccept = ".jpg,.jpeg,.png,.webp";

    /// <summary>
    /// File types allowed for documents, for the file picker.
    /// </summary>
    public const string DocumentAccept = ".pdf,.doc,.docx,.ppt,.pptx,.xls,.xlsx";

    /// <summary>
    /// File types allowed for videos, for the file picker. Browsers play both without plugins.
    /// </summary>
    public const string VideoAccept = ".mp4,.webm";

    private static readonly byte[] JpegStart = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngStart = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] PdfStart = "%PDF"u8.ToArray();
    private static readonly byte[] ZipStart = [0x50, 0x4B, 0x03, 0x04];
    private static readonly byte[] OldOfficeStart = [0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1];
    private static readonly byte[] WebmStart = [0x1A, 0x45, 0xDF, 0xA3];

    private static readonly Dictionary<string, string> DocumentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        [".ppt"] = "application/vnd.ms-powerpoint",
        [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        [".xls"] = "application/vnd.ms-excel",
        [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };

    /// <summary>
    /// Checks that the upload is a JPG, PNG or WebP image of at most 5 MB.
    /// </summary>
    public static bool IsAllowedCover(FileUpload upload)
    {
        if (upload.Length <= 0 || upload.Length > MaxCoverBytes)
        {
            return false;
        }

        var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
        var head = ReadHead(upload);
        return extension switch
        {
            ".jpg" or ".jpeg" => head.AsSpan().StartsWith(JpegStart),
            ".png" => head.AsSpan().StartsWith(PngStart),
            ".webp" => head.Length >= 12 && head.AsSpan(0, 4).SequenceEqual("RIFF"u8) && head.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    /// <summary>
    /// Checks that the upload is a PDF, Word, PowerPoint or Excel file of at most 10 MB.
    /// </summary>
    public static bool IsAllowedDocument(FileUpload upload)
    {
        if (upload.Length <= 0 || upload.Length > MaxDocumentBytes)
        {
            return false;
        }

        var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
        var head = ReadHead(upload).AsSpan();
        return extension switch
        {
            ".pdf" => head.StartsWith(PdfStart),
            ".docx" or ".pptx" or ".xlsx" => head.StartsWith(ZipStart),
            ".doc" or ".ppt" or ".xls" => head.StartsWith(OldOfficeStart),
            _ => false
        };
    }

    /// <summary>
    /// Checks that the upload is an MP4 or WebM video of at most 50 MB.
    /// </summary>
    public static bool IsAllowedVideo(FileUpload upload)
    {
        if (upload.Length <= 0 || upload.Length > MaxVideoBytes)
        {
            return false;
        }

        var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
        var head = ReadHead(upload);
        return extension switch
        {
            // An MP4 file starts with a box size, then "ftyp".
            ".mp4" => head.Length >= 8 && head.AsSpan(4, 4).SequenceEqual("ftyp"u8),
            ".webm" => head.AsSpan().StartsWith(WebmStart),
            _ => false
        };
    }

    /// <summary>
    /// Gets the lower-case extension of a document that passed <see cref="IsAllowedDocument"/>, for example <c>.pdf</c>.
    /// </summary>
    public static string DocumentExtension(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant();

    /// <summary>
    /// Gets the MIME type for a stored file's extension, or a generic type if it isn't a known document type.
    /// </summary>
    public static string ContentTypeFor(string addressKey)
    {
        var extension = Path.GetExtension(addressKey);
        if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            return "image/jpeg";
        }

        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            return "image/png";
        }

        if (extension.Equals(".webp", StringComparison.OrdinalIgnoreCase))
        {
            return "image/webp";
        }

        if (extension.Equals(".mp4", StringComparison.OrdinalIgnoreCase))
        {
            return "video/mp4";
        }

        if (extension.Equals(".webm", StringComparison.OrdinalIgnoreCase))
        {
            return "video/webm";
        }

        return DocumentTypes.TryGetValue(extension, out var type) ? type : "application/octet-stream";
    }

    private static byte[] ReadHead(FileUpload upload)
    {
        using var stream = upload.OpenReadStream();
        var buffer = new byte[12];
        var read = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        return buffer[..read];
    }
}
