using System.Text;
using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Infrastructure.Services;
using KostFinder.Tests.Support;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using SkiaSharp;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class LocalFileStorageServiceTests
{
    private const long DefaultMaxFileSizeBytes = 5 * 1024 * 1024;

    private string _contentRoot = null!;
    private FileStorageOptions _options = null!;
    private LocalFileStorageService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _contentRoot = Path.Combine(Path.GetTempPath(), "kostfinder-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_contentRoot);

        _options = new FileStorageOptions { MaxFileSizeBytes = DefaultMaxFileSizeBytes };
        _service = new LocalFileStorageService(Options.Create(_options), new FakeHostEnvironment(_contentRoot));
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_contentRoot))
        {
            Directory.Delete(_contentRoot, recursive: true);
        }
    }

    [Test]
    public async Task SaveFileAsync_ValidJpegFile_ConvertsToWebpAndReturnsPublicUrl()
    {
        // Arrange
        var content = CreateJpeg();
        var request = CreateRequest(content, "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "Kosts", result.FileName);
        var savedBytes = await File.ReadAllBytesAsync(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(savedPath), Is.True);
            Assert.That(result.FileName, Does.EndWith(".webp"));
            Assert.That(result.Url, Is.EqualTo($"/images/Kosts/{result.FileName}"));
            Assert.That(result.SizeBytes, Is.EqualTo(new FileInfo(savedPath).Length));
            Assert.That(Encoding.ASCII.GetString(savedBytes, 0, 4), Is.EqualTo("RIFF"));
            Assert.That(Encoding.ASCII.GetString(savedBytes, 8, 4), Is.EqualTo("WEBP"));
        });
    }

    [Test]
    public async Task SaveFileAsync_ValidPngFile_ConvertsToWebp()
    {
        // Arrange
        var request = CreateRequest(CreatePng(), "photo.png", "image/png");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.FileName, Does.EndWith(".webp"));
            Assert.That(result.Url, Does.EndWith(result.FileName));
        });
    }

    [Test]
    public async Task SaveFileAsync_ValidWebpFile_ReencodesAsWebp()
    {
        // Arrange
        var request = CreateRequest(CreateWebp(), "photo.webp", "image/webp");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        Assert.That(result.FileName, Does.EndWith(".webp"));
    }

    [Test]
    public async Task SaveFileAsync_ImageLargerThanMaxDimension_DownscalesStoredImage()
    {
        // Arrange
        _options.MaxImageDimension = 40;
        var request = CreateRequest(CreateJpeg(width: 200, height: 100), "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "Kosts", result.FileName);
        using var codec = SKCodec.Create(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(codec, Is.Not.Null);
            Assert.That(codec.Info.Width, Is.EqualTo(40));
            Assert.That(codec.Info.Height, Is.EqualTo(20));
        });
    }

    [Test]
    public async Task SaveFileAsync_ImageSmallerThanMaxDimension_KeepsOriginalDimensions()
    {
        // Arrange
        _options.MaxImageDimension = 1920;
        var request = CreateRequest(CreatePng(width: 64, height: 48), "photo.png", "image/png");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "Kosts", result.FileName);
        using var codec = SKCodec.Create(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(codec, Is.Not.Null);
            Assert.That(codec.Info.Width, Is.EqualTo(64));
            Assert.That(codec.Info.Height, Is.EqualTo(48));
        });
    }

    [Test]
    public void SaveFileAsync_SourceDimensionsExceedLimit_ThrowsExceptionAndLeavesNoFile()
    {
        // Arrange
        _options.MaxSourceDimension = 100;
        var request = CreateRequest(CreateJpeg(width: 200, height: 100), "photo.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_OriginalFileNameProvided_GeneratesGuidFileName()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "my holiday photo!!!.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(result.FileName);
        Assert.Multiple(() =>
        {
            Assert.That(Guid.TryParseExact(fileNameWithoutExtension, "N", out _), Is.True);
            Assert.That(result.FileName, Does.Not.Contain("holiday"));
        });
    }

    [Test]
    public async Task SaveFileAsync_RoomsCategory_SavesUnderRoomsFolder()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "room.jpg", "image/jpeg", "Rooms");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        Assert.That(result.Url, Is.EqualTo($"/images/Rooms/{result.FileName}"));
        Assert.That(File.Exists(Path.Combine(_contentRoot, "Storage", "Images", "Rooms", result.FileName)), Is.True);
    }

    [Test]
    public async Task SaveFileAsync_MissingTargetDirectory_CreatesDirectoryAndSaves()
    {
        // Arrange
        var categoryPath = Path.Combine(_contentRoot, "Storage", "Images", "Kosts");
        Assert.That(Directory.Exists(categoryPath), Is.False);

        // Act
        var result = await _service.SaveFileAsync(CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg"));

        // Assert
        Assert.That(File.Exists(Path.Combine(categoryPath, result.FileName)), Is.True);
    }

    [Test]
    public void SaveFileAsync_UnknownCategory_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "Garages");

        // Act & Assert
        Assert.ThrowsAsync<InvalidStorageCategoryException>(() => _service.SaveFileAsync(request));
        Assert.That(Directory.Exists(Path.Combine(_contentRoot, "Storage", "Images", "Garages")), Is.False);
    }

    [Test]
    public void SaveFileAsync_UnsupportedExtension_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "animation.gif", "image/gif");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
    }

    [Test]
    public void SaveFileAsync_UnsupportedContentTypeWithoutExtension_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo", "image/gif");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
    }

    [Test]
    public void SaveFileAsync_ExtensionDoesNotMatchContentType_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.png", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
    }

    [Test]
    public void SaveFileAsync_ContentDoesNotMatchDeclaredFormat_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(CreatePng(), "photo.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public void SaveFileAsync_SpoofedImageContent_ThrowsExceptionAndLeavesNoFile()
    {
        // Arrange
        var fakeImage = Encoding.UTF8.GetBytes("this is definitely not an image");
        var request = CreateRequest(fakeImage, "evil.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public void SaveFileAsync_EmptyFile_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(Array.Empty<byte>(), "photo.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public void SaveFileAsync_FileExceedsMaxSize_ThrowsExceptionAndLeavesNoFile()
    {
        // Arrange
        _options.MaxFileSizeBytes = 32;
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<FileSizeExceededException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_FileNameContainsPathTraversal_StaysInsideStorageRoot()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "../../../evil.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        var categoryPath = Path.Combine(_contentRoot, "Storage", "Images", "Kosts");
        Assert.Multiple(() =>
        {
            Assert.That(result.Url, Does.StartWith("/images/Kosts/"));
            Assert.That(File.Exists(Path.Combine(categoryPath, result.FileName)), Is.True);
            Assert.That(File.Exists(Path.Combine(_contentRoot, "evil.jpg")), Is.False);
        });
    }

    [Test]
    public async Task SaveFileAsync_SameFileSavedTwice_ProducesDistinctFiles()
    {
        // Arrange
        var content = CreateJpeg();

        // Act
        var first = await _service.SaveFileAsync(CreateRequest(content, "photo.jpg", "image/jpeg"));
        var second = await _service.SaveFileAsync(CreateRequest(content, "photo.jpg", "image/jpeg"));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(second.FileName, Is.Not.EqualTo(first.FileName));
            Assert.That(GetStoredFiles("Kosts"), Has.Length.EqualTo(2));
        });
    }

    [Test]
    public void SaveFileAsync_CancellationRequested_ThrowsWithoutLeavingFile()
    {
        // Arrange
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act & Assert
        Assert.CatchAsync<OperationCanceledException>(
            () => _service.SaveFileAsync(request, cancellationSource.Token));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_ValidFile_DoesNotDisposeInputStream()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        await _service.SaveFileAsync(request);

        // Assert
        Assert.That(request.Content.CanRead, Is.True);
    }

    private static FileUploadRequest CreateRequest(
        byte[] content,
        string fileName,
        string contentType,
        string category = "Kosts")
    {
        return new FileUploadRequest(new MemoryStream(content), fileName, contentType, category);
    }

    private string[] GetStoredFiles(string category)
    {
        var categoryPath = Path.Combine(_contentRoot, "Storage", "Images", category);
        return Directory.Exists(categoryPath) ? Directory.GetFiles(categoryPath) : Array.Empty<string>();
    }

    private static byte[] CreateJpeg(int width = 32, int height = 24)
    {
        return CreateImage(SKEncodedImageFormat.Jpeg, width, height);
    }

    private static byte[] CreatePng(int width = 32, int height = 24)
    {
        return CreateImage(SKEncodedImageFormat.Png, width, height);
    }

    private static byte[] CreateWebp(int width = 32, int height = 24)
    {
        return CreateImage(SKEncodedImageFormat.Webp, width, height);
    }

    private static byte[] CreateImage(SKEncodedImageFormat format, int width, int height)
    {
        using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));

        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.CornflowerBlue);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(format, 90)
                         ?? throw new InvalidOperationException(
                             $"Could not encode the test image as {format}.");

        return data.ToArray();
    }
}
