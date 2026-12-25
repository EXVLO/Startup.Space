using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using SkiaSharp;
using StartupLab.Services.FileStorage;

namespace StartupLab.UnitTests.ServicesTest;

/// <summary>
/// Tests for <see cref="FileStorageService"/>, <see cref="SeedFiles"/>, <see cref="UploadRules"/> and <see cref="CoverImage"/>.
/// </summary>
public sealed class FileStorageServiceTest : IDisposable
{
    private readonly string contentRoot = Directory.CreateTempSubdirectory("startup-lab-files").FullName;
    private readonly FileStorageService service;

    public FileStorageServiceTest()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["FileStorage:RootPath"] = "store" })
            .Build();
        var environment = Substitute.For<IHostEnvironment>();
        environment.ContentRootPath.Returns(contentRoot);
        service = new FileStorageService(configuration, environment);
    }

    [Fact]
    public async Task Save_OpenReadAndDelete_RoundTripAFile()
    {
        var key = await service.SaveAsync("hello"u8.ToArray(), "startups/4/documents", ".pdf", CancellationToken.None);

        Assert.Matches(@"^startups/4/documents/[a-z0-9]+\.pdf$", key);
        using (var stream = service.OpenRead(key))
        {
            Assert.NotNull(stream);
            using var reader = new StreamReader(stream);
            Assert.Equal("hello", await reader.ReadToEndAsync());
        }

        service.Delete(key);
        Assert.Null(service.OpenRead(key));
    }

    [Fact]
    public void OpenReadAndDelete_IgnoreAKeyThatLeavesTheStorageFolder()
    {
        Assert.Null(service.OpenRead("../appsettings.json"));
        Assert.Null(service.OpenRead("Startups/4/Cover.JPG"));
        service.Delete("../appsettings.json");
    }

    [Fact]
    public void UploadRules_AcceptsAJpegCoverAndRejectsARenamedTextFile()
    {
        var jpeg = new FileUpload("photo.JPG", 4, () => new MemoryStream([0xFF, 0xD8, 0xFF, 0x00]));
        var text = new FileUpload("photo.jpg", 5, () => new MemoryStream("hello"u8.ToArray()));
        var empty = new FileUpload("photo.jpg", 0, () => new MemoryStream());

        Assert.True(UploadRules.IsAllowedCover(jpeg));
        Assert.False(UploadRules.IsAllowedCover(text));
        Assert.False(UploadRules.IsAllowedCover(empty));
    }

    [Fact]
    public void UploadRules_AcceptsAPdfAndADocxAndRejectsAnUnknownType()
    {
        var pdf = new FileUpload("deck.PDF", 8, () => new MemoryStream("%PDF-1.4"u8.ToArray()));
        var docx = new FileUpload("deck.docx", 4, () => new MemoryStream([0x50, 0x4B, 0x03, 0x04]));
        var exe = new FileUpload("deck.exe", 4, () => new MemoryStream([0x50, 0x4B, 0x03, 0x04]));

        Assert.True(UploadRules.IsAllowedDocument(pdf));
        Assert.True(UploadRules.IsAllowedDocument(docx));
        Assert.False(UploadRules.IsAllowedDocument(exe));
        Assert.Equal(".pdf", UploadRules.DocumentExtension("Deck.PDF"));
        Assert.Equal("image/jpeg", UploadRules.ContentTypeFor("startups/4/cover/a.jpg"));
        Assert.Equal("application/pdf", UploadRules.ContentTypeFor("startups/4/documents/a.pdf"));
        Assert.Equal("application/octet-stream", UploadRules.ContentTypeFor("startups/4/documents/a.bin"));
    }

    [Fact]
    public void CoverImage_TurnsAPhotoIntoA1200By675Jpeg()
    {
        using var bitmap = new SKBitmap(200, 100);
        bitmap.Erase(SKColors.Blue);
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Jpeg, 90);
        using var source = new MemoryStream(encoded.ToArray());

        var cover = CoverImage.ToCoverJpeg(source);

        Assert.NotNull(cover);
        Assert.Equal(0xFF, cover[0]);
        Assert.Equal(0xD8, cover[1]);
        using var result = SKBitmap.Decode(cover);
        Assert.Equal(CoverImage.Width, result.Width);
        Assert.Equal(CoverImage.Height, result.Height);
    }

    [Fact]
    public void CoverImage_ReturnsNullForBytesThatAreNotAnImage()
    {
        using var source = new MemoryStream("not an image"u8.ToArray());

        Assert.Null(CoverImage.ToCoverJpeg(source));
    }

    [Fact]
    public async Task CopyIfMissing_CopiesOnceAndKeepsAReplacedFile()
    {
        var source = Path.Combine(contentRoot, "source.jpg");
        await File.WriteAllTextAsync(source, "seed");

        await service.CopyIfMissingAsync("seed/startups/thalio.jpg", source, CancellationToken.None);
        await File.WriteAllTextAsync(Path.Combine(contentRoot, "store", "seed", "startups", "thalio.jpg"), "replaced");
        await service.CopyIfMissingAsync("seed/startups/thalio.jpg", source, CancellationToken.None);

        using var reader = new StreamReader(service.OpenRead("seed/startups/thalio.jpg")!);
        Assert.Equal("replaced", await reader.ReadToEndAsync());
    }

    [Fact]
    public async Task CopyIfMissing_IgnoresAnUnsafeKey()
    {
        var source = Path.Combine(contentRoot, "source.jpg");
        await File.WriteAllTextAsync(source, "seed");

        await service.CopyIfMissingAsync("../outside.jpg", source, CancellationToken.None);

        Assert.False(File.Exists(Path.Combine(contentRoot, "outside.jpg")));
    }

    [Fact]
    public async Task SeedFiles_CopiesEachFileUnderTheSeedPrefix()
    {
        var folder = Path.Combine(contentRoot, "Data", "SeedFiles", "startups");
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder, "sabaijob.jpg"), "cover");

        await SeedFiles.CopyAsync(service, contentRoot, CancellationToken.None);

        using var stream = service.OpenRead("seed/startups/sabaijob.jpg");
        Assert.NotNull(stream);
    }

    public void Dispose()
    {
        Directory.Delete(contentRoot, recursive: true);
    }
}
