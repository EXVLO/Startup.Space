using SkiaSharp;

namespace StartupLab.Services.FileStorage;

/// <summary>
/// Turns an uploaded photo into a startup cover: center-cropped to 16:9 and resized to 1200x675, saved as JPEG
/// (team decision: covers have one fixed format).
/// </summary>
public static class CoverImage
{
    public const int Width = 1200;
    public const int Height = 675;

    private const int JpegQuality = 85;

    /// <summary>
    /// Largest image accepted, in pixels (40 megapixels, more than any phone camera).
    /// </summary>
    // A small file can hold a huge image (a 5 MB PNG can be 30000x30000), which takes gigabytes to decode.
    // The size is read from the file header, so a too-big image is rejected before any memory is used.
    public const long MaxPixels = 40_000_000;

    /// <summary>
    /// True when the stream is an image of at most <see cref="MaxPixels"/>.
    /// </summary>
    public static bool IsWithinPixelLimit(Stream source)
    {
        using var codec = SKCodec.Create(source);
        return codec is not null && codec.Info.Width > 0 && (long)codec.Info.Width * codec.Info.Height <= MaxPixels;
    }

    /// <summary>
    /// Gets the cover as JPEG bytes, or null if the file can't be read as an image or is larger than <see cref="MaxPixels"/>.
    /// </summary>
    public static byte[]? ToCoverJpeg(Stream source)
    {
        using var codec = SKCodec.Create(source);
        if (codec is null || (long)codec.Info.Width * codec.Info.Height > MaxPixels)
        {
            return null;
        }

        using var decoded = DecodeSmall(codec);
        if (decoded is null)
        {
            return null;
        }

        // Phone photos are often stored sideways with an orientation flag, so the flag is applied first.
        using var rotated = codec.EncodedOrigin == SKEncodedOrigin.TopLeft ? null : Rotate(decoded, codec.EncodedOrigin);
        var upright = rotated ?? decoded;

        var crop = CenterCrop(upright.Width, upright.Height);
        using var result = new SKBitmap(Width, Height);
        using (var canvas = new SKCanvas(result))
        {
            canvas.Clear(SKColors.White);
            using var image = SKImage.FromBitmap(upright);
            canvas.DrawImage(image, crop, new SKRect(0, 0, Width, Height), new SKSamplingOptions(SKCubicResampler.Mitchell));
        }

        using var data = result.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
        return data?.ToArray();
    }

    /// <summary>
    /// The largest 16:9 area in the middle of an image of the given size.
    /// </summary>
    private static SKRect CenterCrop(int width, int height)
    {
        var target = (float)Width / Height;
        if ((float)width / height > target)
        {
            var cropWidth = height * target;
            var left = (width - cropWidth) / 2;
            return new SKRect(left, 0, left + cropWidth, height);
        }

        var cropHeight = width / target;
        var top = (height - cropHeight) / 2;
        return new SKRect(0, top, width, top + cropHeight);
    }

    /// <summary>
    /// Decodes the image at the smallest size the format supports that still gives a sharp 1200x675 cover.
    /// JPEG and WebP can decode smaller directly; other formats decode at full size (they are under <see cref="MaxPixels"/>).
    /// </summary>
    private static SKBitmap? DecodeSmall(SKCodec codec)
    {
        var info = codec.Info;
        var sideways = codec.EncodedOrigin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var uprightWidth = sideways ? info.Height : info.Width;
        var uprightHeight = sideways ? info.Width : info.Height;

        // The 16:9 crop must still be at least 1200 wide after scaling.
        var cropWidth = Math.Min(uprightWidth, uprightHeight * (float)Width / Height);
        var scale = Math.Min(1f, Width / cropWidth);

        var size = scale < 1f ? codec.GetScaledDimensions(scale) : info.Size;
        var target = new SKImageInfo(size.Width, size.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bitmap = new SKBitmap(target);
        if (codec.GetPixels(target, bitmap.GetPixels()) is SKCodecResult.Success or SKCodecResult.IncompleteInput)
        {
            return bitmap;
        }

        bitmap.Dispose();
        return null;
    }

    /// <summary>
    /// Turns a picture stored sideways or upside down the right way up, following its orientation flag.
    /// </summary>
    internal static SKBitmap Rotate(SKBitmap bitmap, SKEncodedOrigin origin)
    {
        var swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var rotated = new SKBitmap(swap ? bitmap.Height : bitmap.Width, swap ? bitmap.Width : bitmap.Height);
        using var canvas = new SKCanvas(rotated);
        canvas.SetMatrix(OrientationMatrix(origin, bitmap.Width, bitmap.Height));
        using var image = SKImage.FromBitmap(bitmap);
        canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
        return rotated;
    }

    private static SKMatrix OrientationMatrix(SKEncodedOrigin origin, int width, int height) =>
        origin switch
        {
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, width, 0, 1, 0, 0, 0, 1),
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, width, 0, -1, height, 0, 0, 1),
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, height, 0, 0, 1),
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, height, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, height, -1, 0, width, 0, 0, 1),
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, width, 0, 0, 1),
            _ => SKMatrix.Identity
        };
}
