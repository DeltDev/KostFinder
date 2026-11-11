using System.Text;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Infrastructure.Services;
using KostFinder.Tests.Support;
using Microsoft.Extensions.Options;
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
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "kosts", storedFile.FileName);
        var savedBytes = await File.ReadAllBytesAsync(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(savedPath), Is.True);
            Assert.That(storedFile.FileName, Does.EndWith(".webp"));
            Assert.That(storedFile.Url, Is.EqualTo($"/images/kosts/{storedFile.FileName}"));
            Assert.That(storedFile.SizeBytes, Is.EqualTo(new FileInfo(savedPath).Length));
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
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(storedFile.FileName, Does.EndWith(".webp"));
            Assert.That(storedFile.Url, Does.EndWith(storedFile.FileName));
        });
    }

    [Test]
    public async Task SaveFileAsync_ValidWebpFile_ReencodesAsWebp()
    {
        // Arrange
        var request = CreateRequest(CreateWebp(), "photo.webp", "image/webp");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        Assert.That(storedFile.FileName, Does.EndWith(".webp"));
    }

    [Test]
    public async Task SaveFileAsync_ImageLargerThanMaxDimension_DownscalesStoredImage()
    {
        // Arrange
        _options.MaxImageDimension = 40;
        var request = CreateRequest(CreateJpeg(width: 200, height: 100), "photo.jpg", "image/jpeg");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "kosts", storedFile.FileName);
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
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "kosts", storedFile.FileName);
        using var codec = SKCodec.Create(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(codec, Is.Not.Null);
            Assert.That(codec.Info.Width, Is.EqualTo(64));
            Assert.That(codec.Info.Height, Is.EqualTo(48));
        });
    }

    [Test]
    public async Task SaveFileAsync_SourceDimensionsExceedLimit_ReturnsFailureAndLeavesNoFile()
    {
        // Arrange
        _options.MaxSourceDimension = 100;
        var request = CreateRequest(CreateJpeg(width: 200, height: 100), "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "dimensions exceed");
        Assert.That(GetStoredFiles("kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_OriginalFileNameProvided_GeneratesGuidFileName()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "my holiday photo!!!.jpg", "image/jpeg");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(storedFile.FileName);
        Assert.Multiple(() =>
        {
            Assert.That(Guid.TryParseExact(fileNameWithoutExtension, "N", out _), Is.True);
            Assert.That(storedFile.FileName, Does.Not.Contain("holiday"));
        });
    }

    [Test]
    public async Task SaveFileAsync_RoomsCategory_SavesUnderRoomsFolder()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "room.jpg", "image/jpeg", "rooms");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        Assert.Multiple(() =>
        {
            // Assert
            Assert.That(storedFile.Url, Is.EqualTo($"/images/rooms/{storedFile.FileName}"));
            Assert.That(
                File.Exists(Path.Combine(_contentRoot, "Storage", "Images", "rooms", storedFile.FileName)),
                Is.True);
        });
    }

    [Test]
    public async Task SaveFileAsync_MissingTargetDirectory_CreatesDirectoryAndSaves()
    {
        // Arrange
        var categoryPath = Path.Combine(_contentRoot, "Storage", "Images", "kosts");
        Assert.That(Directory.Exists(categoryPath), Is.False);

        // Act
        var storedFile = AssertSuccess(
            await _service.SaveFileAsync(CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg")));

        // Assert
        Assert.That(File.Exists(Path.Combine(categoryPath, storedFile.FileName)), Is.True);
    }

    [Test]
    public async Task SaveFileAsync_UnknownCategory_ReturnsFailure()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "Garages");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "Unsupported storage category");
        Assert.That(Directory.Exists(Path.Combine(_contentRoot, "Storage", "Images", "Garages")), Is.False);
    }

    [Test]
    public async Task SaveFileAsync_UnsupportedExtension_ReturnsFailure()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "animation.gif", "image/gif");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "is not allowed");
    }

    [Test]
    public async Task SaveFileAsync_UnsupportedContentTypeWithoutExtension_ReturnsFailure()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo", "image/gif");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "must have a .jpg");
    }

    [Test]
    public async Task SaveFileAsync_ExtensionDoesNotMatchContentType_ReturnsFailure()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.png", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "does not match the declared content type");
    }

    [Test]
    public async Task SaveFileAsync_ContentDoesNotMatchDeclaredFormat_ReturnsFailureAndLeavesNoFile()
    {
        // Arrange
        var request = CreateRequest(CreatePng(), "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "is not a valid JPEG image");
        Assert.That(GetStoredFiles("kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_SpoofedImageContent_ReturnsFailureAndLeavesNoFile()
    {
        // Arrange
        var fakeImage = "this is definitely not an image"u8.ToArray();
        var request = CreateRequest(fakeImage, "evil.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "is not a valid image");
        Assert.That(GetStoredFiles("kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_EmptyFile_ReturnsFailure()
    {
        // Arrange
        var request = CreateRequest([], "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "The uploaded file is empty.");
        Assert.That(GetStoredFiles("kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_FileExceedsMaxSize_ReturnsFailureAndLeavesNoFile()
    {
        // Arrange
        _options.MaxFileSizeBytes = 32;
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "exceeds the maximum allowed size of 32 bytes");
        Assert.That(GetStoredFiles("kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_FileNameContainsPathTraversal_StaysInsideStorageRoot()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "../../../evil.jpg", "image/jpeg");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var categoryPath = Path.Combine(_contentRoot, "Storage", "Images", "kosts");
        Assert.Multiple(() =>
        {
            Assert.That(storedFile.Url, Does.StartWith("/images/kosts/"));
            Assert.That(File.Exists(Path.Combine(categoryPath, storedFile.FileName)), Is.True);
            Assert.That(File.Exists(Path.Combine(_contentRoot, "evil.jpg")), Is.False);
        });
    }

    [Test]
    public async Task SaveFileAsync_SameFileSavedTwice_ProducesDistinctFiles()
    {
        // Arrange
        var content = CreateJpeg();

        // Act
        var first = AssertSuccess(await _service.SaveFileAsync(CreateRequest(content, "photo.jpg", "image/jpeg")));
        var second = AssertSuccess(await _service.SaveFileAsync(CreateRequest(content, "photo.jpg", "image/jpeg")));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(second.FileName, Is.Not.EqualTo(first.FileName));
            Assert.That(GetStoredFiles("kosts"), Has.Length.EqualTo(2));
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
        Assert.That(GetStoredFiles("kosts"), Is.Empty);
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

    private static StoredFileDto AssertSuccess(ServiceResult<StoredFileDto> result)
    {
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True, result.Message);
            Assert.That(result.Data, Is.Not.Null);
        });

        return result.Data!;
    }

    private static void AssertFailure(ServiceResult<StoredFileDto> result, string expectedMessagePart)
    {
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Data, Is.Null);
            Assert.That(result.Message, Does.Contain(expectedMessagePart));
            Assert.That(result.Errors, Is.Not.Empty);
        });
    }

    private static FileUploadRequest CreateRequest(
        byte[] content,
        string fileName,
        string contentType,
        string category = "kosts")
    {
        return new FileUploadRequest(new MemoryStream(content), fileName, contentType, category);
    }

    private string[] GetStoredFiles(string category)
    {
        var categoryPath = Path.Combine(_contentRoot, "Storage", "Images", category);
        return Directory.Exists(categoryPath) ? Directory.GetFiles(categoryPath) : [];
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
