using SkiaSharp;
using StartupLab.Services.FileStorage;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="PhotoImage"/> and <see cref="ImageCrop"/>.
/// </summary>
public class PhotoImageTest
{
    [Fact]
    public void ToSquareJpeg_CutsTheChosenSquare()
    {
        var upload = TestImages.Png("half.png", 800, 400);

        using var stream = upload.OpenReadStream();
        var square = PhotoImage.ToSquareJpeg(stream, new ImageCrop(0.5, 0, 0.5));

        Assert.NotNull(square);
        using var bitmap = SKBitmap.Decode(square);
        Assert.Equal(PhotoImage.SquareSize, bitmap.Width);
        var middle = bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2);
        Assert.True(middle.Blue > 200 && middle.Red < 60);
    }

    [Fact]
    public void ToCardJpeg_CutsA4By3PartFromTheChosenPlace()
    {
        var upload = TestImages.Png("half.png", 800, 400);

        using var stream = upload.OpenReadStream();
        var card = PhotoImage.ToCardJpeg(stream, new ImageCrop(0.6, 0.1, 0.3));

        Assert.NotNull(card);
        using var bitmap = SKBitmap.Decode(card);
        Assert.Equal((PhotoImage.CardWidth, PhotoImage.CardHeight), (bitmap.Width, bitmap.Height));
        var middle = bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2);
        Assert.True(middle.Blue > 200 && middle.Red < 60);
    }

    [Fact]
    public void ToGalleryJpeg_KeepsTheShapeAndCapsTheLongestSide()
    {
        var upload = TestImages.Png("wide.png", 3200, 800);

        using var stream = upload.OpenReadStream();
        var photo = PhotoImage.ToGalleryJpeg(stream);

        Assert.NotNull(photo);
        Assert.Equal((PhotoImage.MaxGallerySide, 400), TestImages.Size(photo));
    }

    [Fact]
    public void From_RejectsMissingOrOutOfRangeValues()
    {
        Assert.Null(ImageCrop.From(null, 0, 0.5));
        Assert.Null(ImageCrop.From(0, 0, 0));
        Assert.Null(ImageCrop.From(0, 0, 1.5));
        Assert.Null(ImageCrop.From(-0.1, 0, 0.5));
        Assert.Equal(new ImageCrop(0.1, 0.2, 0.3), ImageCrop.From(0.1, 0.2, 0.3));
    }
}
