using SkiaSharp;
using StartupLab.Services.FileStorage;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Small pictures made in memory for the upload tests.
/// </summary>
public static class TestImages
{
    /// <summary>
    /// Makes a PNG upload of the given size: red on the left half, blue on the right half.
    /// </summary>
    public static FileUpload Png(string fileName, int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            using var red = new SKPaint { Color = SKColors.Red };
            using var blue = new SKPaint { Color = SKColors.Blue };
            canvas.DrawRect(0, 0, width / 2f, height, red);
            canvas.DrawRect(width / 2f, 0, width / 2f, height, blue);
        }

        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        var bytes = data.ToArray();
        return new FileUpload(fileName, bytes.Length, () => new MemoryStream(bytes));
    }

    /// <summary>
    /// Reads the width and height of an encoded picture.
    /// </summary>
    public static (int Width, int Height) Size(byte[] image)
    {
        using var codec = SKCodec.Create(new MemoryStream(image));
        return (codec.Info.Width, codec.Info.Height);
    }
}
