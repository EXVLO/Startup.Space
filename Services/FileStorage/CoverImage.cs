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
    /// Gets the cover as JPEG bytes, or null if the file can't be read as an image.
    /// </summary>
    public static byte[]? ToCoverJpeg(Stream source)
    {
        using var codec = SKCodec.Create(source);
        if (codec is null)
        {
            return null;
        }

        using var decoded = SKBitmap.Decode(codec);
        if (decoded is null)
        {
            return null;
        }

        // Phone photos are often stored sideways with an orientation flag, so the flag is applied first.
        using var upright = ApplyOrientation(decoded, codec.EncodedOrigin);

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

    private static SKBitmap ApplyOrientation(SKBitmap bitmap, SKEncodedOrigin origin)
    {
        if (origin == SKEncodedOrigin.TopLeft)
        {
            return bitmap.Copy();
        }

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
