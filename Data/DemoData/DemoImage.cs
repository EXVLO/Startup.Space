using SkiaSharp;
using StartupLab.Services.FileStorage;

namespace StartupLab.Data.DemoData;

/// <summary>
/// Draws placeholder pictures for the demo data: a colored gradient, a few soft shapes and a title or initials, as JPEG.
/// </summary>
public static class DemoImage
{
    private const int JpegQuality = 85;

    // Pairs of gradient colors: the site's purples plus a few accents, so the grid doesn't look like one color.
    private static readonly (SKColor From, SKColor To)[] Palettes =
    [
        (SKColor.Parse("#3e377a"), SKColor.Parse("#938ae5")),
        (SKColor.Parse("#4f469c"), SKColor.Parse("#cac6eb")),
        (SKColor.Parse("#1f5f5b"), SKColor.Parse("#6fc2b0")),
        (SKColor.Parse("#7a3e5d"), SKColor.Parse("#e59ab8")),
        (SKColor.Parse("#24466e"), SKColor.Parse("#7fb1e5")),
        (SKColor.Parse("#7a5a1f"), SKColor.Parse("#e5c27f")),
        (SKColor.Parse("#2e4a2b"), SKColor.Parse("#9fd08f")),
        (SKColor.Parse("#5a2e7a"), SKColor.Parse("#c08ae5"))
    ];

    /// <summary>
    /// Gets a cover as JPEG bytes. The same <paramref name="seed"/> always gives the same picture.
    /// </summary>
    public static byte[] Cover(string title, int seed) =>
        Draw(title, seed, CoverImage.Width, CoverImage.Height, 92);

    /// <summary>
    /// Gets a square 600x600 portrait placeholder with big initials, as JPEG bytes.
    /// </summary>
    public static byte[] Portrait(string initials, int seed) =>
        Draw(initials, seed, 600, 600, 220);

    private static byte[] Draw(string title, int seed, int width, int height, float fontSize)
    {
        var random = new Random(seed);
        var (from, to) = Palettes[random.Next(Palettes.Length)];
        var maxTextWidth = width - 160;

        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            using (var background = new SKPaint())
            {
                background.Shader = SKShader.CreateLinearGradient(
                    new SKPoint(0, 0),
                    new SKPoint(width, height),
                    [from, to],
                    SKShaderTileMode.Clamp);
                canvas.DrawRect(0, 0, width, height, background);
            }

            using (var shape = new SKPaint { IsAntialias = true })
            {
                for (var i = 0; i < 6; i++)
                {
                    shape.Color = SKColors.White.WithAlpha((byte)random.Next(14, 40));
                    var x = random.Next(0, width);
                    var y = random.Next(0, height);
                    var size = random.Next(80, 360);
                    if (random.Next(2) == 0)
                    {
                        canvas.DrawCircle(x, y, size / 2f, shape);
                    }
                    else
                    {
                        canvas.DrawRoundRect(new SKRect(x, y, x + size, y + size * 0.6f), 36, 36, shape);
                    }
                }
            }

            using var font = new SKFont(SKTypeface.FromFamilyName(null, SKFontStyle.Bold), fontSize);
            while (font.Size > 40 && font.MeasureText(title) > maxTextWidth)
            {
                font.Size -= 4;
            }

            using var text = new SKPaint { IsAntialias = true, Color = SKColors.White };
            canvas.DrawText(title, width / 2f, height / 2f + font.Size / 3, SKTextAlign.Center, font, text);
        }

        using var data = bitmap.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
        return data.ToArray();
    }
}
