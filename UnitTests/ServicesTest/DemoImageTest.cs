using SkiaSharp;
using StartupLab.Data.DemoData;
using StartupLab.Services.FileStorage;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="DemoImage"/>.
/// </summary>
public class DemoImageTest
{
    [Fact]
    public void Cover_IsACoverSizedJpegAndTheSameForTheSameSeed()
    {
        var first = DemoImage.Cover("GreenRoute", 7);
        var second = DemoImage.Cover("GreenRoute", 7);

        using var codec = SKCodec.Create(new MemoryStream(first));
        Assert.Equal(SKEncodedImageFormat.Jpeg, codec.EncodedFormat);
        Assert.Equal(CoverImage.Width, codec.Info.Width);
        Assert.Equal(CoverImage.Height, codec.Info.Height);
        Assert.Equal(first, second);
    }
}
