using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Infrastructure.Services;
using KostFinder.Tests.Support;
using Microsoft.Extensions.Options;
using NUnit.Framework;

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
    public async Task SaveFileAsync_ValidJpegFile_SavesFileAndReturnsPublicUrl()
    {
        // Arrange
        var content = CreateJpeg();
        var request = CreateRequest(content, "photo.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        var savedPath = Path.Combine(_contentRoot, "Storage", "Images", "Kosts", result.FileName);
        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(savedPath), Is.True);
            Assert.That(result.Url, Is.EqualTo($"/images/Kosts/{result.FileName}"));
            Assert.That(result.SizeBytes, Is.EqualTo(content.Length));
            Assert.That(new FileInfo(savedPath).Length, Is.EqualTo(content.Length));
        });
    }

    [Test]
    public async Task SaveFileAsync_ValidPngFile_SavesWithPngExtension()
    {
        // Arrange
        var request = CreateRequest(CreatePng(), "photo.png", "image/png");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        Assert.That(result.FileName, Does.EndWith(".png"));
        Assert.That(result.Url, Does.EndWith(result.FileName));
    }

    [Test]
    public async Task SaveFileAsync_ValidWebpFile_SavesWithWebpExtension()
    {
        // Arrange
        var request = CreateRequest(CreateWebp(), "photo.webp", "image/webp");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        Assert.That(result.FileName, Does.EndWith(".webp"));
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
    public async Task SaveFileAsync_SpoofedImageContent_ThrowsExceptionAndLeavesNoFile()
    {
        // Arrange
        var fakeImage = System.Text.Encoding.UTF8.GetBytes("this is definitely not an image");
        var request = CreateRequest(fakeImage, "evil.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_EmptyFile_ThrowsException()
    {
        // Arrange
        var request = CreateRequest(Array.Empty<byte>(), "photo.jpg", "image/jpeg");

        // Act & Assert
        Assert.ThrowsAsync<UnsupportedFileTypeException>(() => _service.SaveFileAsync(request));
        Assert.That(GetStoredFiles("Kosts"), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_FileExceedsMaxSize_ThrowsExceptionAndLeavesNoFile()
    {
        // Arrange
        _options.MaxFileSizeBytes = 32;
        var request = CreateRequest(CreateJpeg(length: 64), "photo.jpg", "image/jpeg");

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
        var request = CreateRequest(CreateJpeg(length: 4096), "photo.jpg", "image/jpeg");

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

    private static byte[] CreateJpeg(int length = 64)
    {
        var buffer = new byte[length];
        buffer[0] = 0xFF;
        buffer[1] = 0xD8;
        buffer[2] = 0xFF;
        buffer[3] = 0xE0;
        return buffer;
    }

    private static byte[] CreatePng(int length = 64)
    {
        var buffer = new byte[length];
        byte[] signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        signature.CopyTo(buffer, 0);
        return buffer;
    }

    private static byte[] CreateWebp(int length = 64)
    {
        var buffer = new byte[length];
        "RIFF"u8.CopyTo(buffer.AsSpan(0));
        "WEBP"u8.CopyTo(buffer.AsSpan(8));
        return buffer;
    }
}
