using SkiaSharp;

namespace StartupLab.Services.FileStorage;

/// <summary>
/// Turns uploaded pictures into the stored formats besides the cover: a square for round photos (profile photo,
/// startup logo), a 4:3 card photo, and a resized gallery photo. All are saved as JPEG.
/// </summary>
public static class PhotoImage
{
    /// <summary>
    /// Width and height of a round photo, in pixels.
    /// </summary>
    public const int SquareSize = 400;

    /// <summary>
    /// Longest side of a gallery photo, in pixels.
    /// </summary>
    public const int MaxGallerySide = 1600;

    private const int JpegQuality = 85;

    /// <summary>
    /// Width of a card photo (person cards), in pixels. Cards show photos at 4:3.
    /// </summary>
    public const int CardWidth = 600;

    /// <summary>
    /// Height of a card photo, in pixels.
    /// </summary>
    public const int CardHeight = 450;

    /// <summary>
    /// Gets the chosen square of the picture as a 400x400 JPEG, or the middle square when <paramref name="crop"/> is null.
    /// Returns null if the file can't be read as an image or is larger than <see cref="CoverImage.MaxPixels"/>.
    /// </summary>
    public static byte[]? ToSquareJpeg(Stream source, ImageCrop? crop) =>
        ToCroppedJpeg(source, crop, SquareSize, SquareSize);

    /// <summary>
    /// Gets the chosen 4:3 part of the picture as a 600x450 JPEG for person cards, or the middle part when
    /// <paramref name="crop"/> is null. Returns null the same way as <see cref="ToSquareJpeg"/>.
    /// </summary>
    public static byte[]? ToCardJpeg(Stream source, ImageCrop? crop) =>
        ToCroppedJpeg(source, crop, CardWidth, CardHeight);

    private static byte[]? ToCroppedJpeg(Stream source, ImageCrop? crop, int width, int height)
    {
        using var upright = DecodeUpright(source, MaxGallerySide);
        if (upright is null)
        {
            return null;
        }

        var area = CropArea(crop, upright.Width, upright.Height, (float)width / height);

        using var result = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(result))
        {
            canvas.Clear(SKColors.White);
            using var image = SKImage.FromBitmap(upright);
            canvas.DrawImage(image, area, new SKRect(0, 0, width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));
        }

        using var data = result.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
        return data?.ToArray();
    }

    /// <summary>
    /// Gets the picture as a JPEG whose longest side is at most 1600 pixels, or null if it can't be read as an image
    /// or is larger than <see cref="CoverImage.MaxPixels"/>.
    /// </summary>
    public static byte[]? ToGalleryJpeg(Stream source)
    {
        using var upright = DecodeUpright(source, MaxGallerySide);
        if (upright is null)
        {
            return null;
        }

        var scale = Math.Min(1f, (float)MaxGallerySide / Math.Max(upright.Width, upright.Height));
        var width = Math.Max(1, (int)(upright.Width * scale));
        var height = Math.Max(1, (int)(upright.Height * scale));

        using var result = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(result))
        {
            canvas.Clear(SKColors.White);
            using var image = SKImage.FromBitmap(upright);
            canvas.DrawImage(image, new SKRect(0, 0, width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));
        }

        using var data = result.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
        return data?.ToArray();
    }

    /// <summary>
    /// The crop in pixels with the given width-to-height <paramref name="aspect"/>, kept inside the picture.
    /// Without a crop, the largest such area in the middle.
    /// </summary>
    private static SKRect CropArea(ImageCrop? crop, int width, int height, float aspect)
    {
        var maxWidth = Math.Min(width, height * aspect);
        var areaWidth = crop is null ? maxWidth : (float)Math.Clamp(crop.Size * width, 1, maxWidth);
        var areaHeight = areaWidth / aspect;
        var left = crop is null ? (width - areaWidth) / 2 : (float)Math.Clamp(crop.X * width, 0, width - areaWidth);
        var top = crop is null ? (height - areaHeight) / 2 : (float)Math.Clamp(crop.Y * height, 0, height - areaHeight);
        return SKRect.Create(left, top, areaWidth, areaHeight);
    }

    /// <summary>
    /// Decodes the picture the right way up. JPEG and WebP decode smaller directly when the shorter side is well above
    /// <paramref name="shortSide"/>; other formats decode at full size (they are under <see cref="CoverImage.MaxPixels"/>).
    /// </summary>
    private static SKBitmap? DecodeUpright(Stream source, int shortSide)
    {
        using var codec = SKCodec.Create(source);
        if (codec is null || codec.Info.Width <= 0 || (long)codec.Info.Width * codec.Info.Height > CoverImage.MaxPixels)
        {
            return null;
        }

        var scale = Math.Min(1f, (float)shortSide / Math.Min(codec.Info.Width, codec.Info.Height));
        var size = scale < 1f ? codec.GetScaledDimensions(scale) : codec.Info.Size;
        var target = new SKImageInfo(size.Width, size.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bitmap = new SKBitmap(target);
        if (codec.GetPixels(target, bitmap.GetPixels()) is not (SKCodecResult.Success or SKCodecResult.IncompleteInput))
        {
            bitmap.Dispose();
            return null;
        }

        if (codec.EncodedOrigin == SKEncodedOrigin.TopLeft)
        {
            return bitmap;
        }

        var rotated = CoverImage.Rotate(bitmap, codec.EncodedOrigin);
        bitmap.Dispose();
        return rotated;
    }
}
