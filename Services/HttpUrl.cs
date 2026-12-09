using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace StartupLab.Services;

/// <summary>
/// Checks web addresses and turns a YouTube or Vimeo link into an embed address.
/// </summary>
public static partial class HttpUrl
{
    /// <summary>
    /// Returns the trimmed address, or throws if it isn't an absolute http or https address.
    /// </summary>
    public static string Normalize(string url)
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

    /// <summary>
    /// Gets a YouTube or Vimeo embed address for the link, or null when it isn't one of those.
    /// </summary>
    public static string? EmbedUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return null;
        }

        var host = uri.Host;
        if (host.Equals("youtu.be", StringComparison.OrdinalIgnoreCase))
        {
            return Youtube(uri.AbsolutePath.Trim('/'));
        }

        if (IsHost(host, "youtube.com") || IsHost(host, "youtube-nocookie.com"))
        {
            if (uri.AbsolutePath.Equals("/watch", StringComparison.OrdinalIgnoreCase))
            {
                QueryHelpers.ParseQuery(uri.Query).TryGetValue("v", out var videoId);
                return Youtube(videoId.ToString());
            }

            var parts = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && (parts[0].Equals("embed", StringComparison.OrdinalIgnoreCase) || parts[0].Equals("shorts", StringComparison.OrdinalIgnoreCase)))
            {
                return Youtube(parts[1]);
            }
        }

        if (IsHost(host, "vimeo.com"))
        {
            return Vimeo(uri.AbsolutePath.Trim('/'));
        }

        if (IsHost(host, "player.vimeo.com"))
        {
            var parts = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts[0].Equals("video", StringComparison.OrdinalIgnoreCase))
            {
                return Vimeo(parts[1]);
            }
        }

        return null;
    }

    private static bool IsHost(string host, string name) =>
        host.Equals(name, StringComparison.OrdinalIgnoreCase) || host.EndsWith("." + name, StringComparison.OrdinalIgnoreCase);

    private static string? Youtube(string? id) =>
        id is not null && YoutubeId().IsMatch(id) ? $"https://www.youtube-nocookie.com/embed/{id}" : null;

    private static string? Vimeo(string? id) =>
        id is not null && VimeoId().IsMatch(id) ? $"https://player.vimeo.com/video/{id}" : null;

    [GeneratedRegex("^[A-Za-z0-9_-]{6,20}$")]
    private static partial Regex YoutubeId();

    [GeneratedRegex("^[0-9]{6,12}$")]
    private static partial Regex VimeoId();
}
