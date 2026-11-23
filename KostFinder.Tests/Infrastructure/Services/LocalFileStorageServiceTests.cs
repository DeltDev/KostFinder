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
        var savedPath = StorageDirectory("kosts", storedFile.FileName);
        var thumbnailPath = StorageDirectory("kosts", storedFile.ThumbnailFileName);
        var savedBytes = await File.ReadAllBytesAsync(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(savedPath), Is.True);
            Assert.That(storedFile.FileName, Does.EndWith(".webp"));
            Assert.That(storedFile.Url, Is.EqualTo($"/images/temp/kosts/{storedFile.FileName}"));
            Assert.That(storedFile.SizeBytes, Is.EqualTo(new FileInfo(savedPath).Length));
            Assert.That(Encoding.ASCII.GetString(savedBytes, 0, 4), Is.EqualTo("RIFF"));
            Assert.That(Encoding.ASCII.GetString(savedBytes, 8, 4), Is.EqualTo("WEBP"));
            Assert.That(storedFile.ThumbnailFileName, Does.EndWith("_thumb.webp"));
            Assert.That(
                storedFile.ThumbnailUrl,
                Is.EqualTo($"/images/temp/kosts/{storedFile.ThumbnailFileName}"));
            Assert.That(File.Exists(thumbnailPath), Is.True);
            Assert.That(storedFile.ThumbnailSizeBytes, Is.EqualTo(new FileInfo(thumbnailPath).Length));
        });
    }

    [Test]
    public async Task SaveFileAsync_LargeImage_GeneratesSmallerThumbnailWithSameAspectRatio()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(1600, 1200), "photo.jpg", "image/jpeg");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var thumbnailPath = StorageDirectory("kosts", storedFile.ThumbnailFileName);

        using var thumbnail = SKCodec.Create(thumbnailPath);

        Assert.Multiple(() =>
        {
            Assert.That(thumbnail, Is.Not.Null);
            Assert.That(thumbnail!.EncodedFormat, Is.EqualTo(SKEncodedImageFormat.Webp));
            Assert.That(thumbnail.Info.Width, Is.EqualTo(320));
            Assert.That(thumbnail.Info.Height, Is.EqualTo(240));
            Assert.That(storedFile.ThumbnailSizeBytes, Is.LessThan(storedFile.SizeBytes));
        });
    }

    [Test]
    public async Task SaveFileAsync_ImageSmallerThanThumbnailLimit_KeepsSourceDimensions()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(120, 90), "photo.jpg", "image/jpeg");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var thumbnailPath = StorageDirectory("kosts", storedFile.ThumbnailFileName);

        using var thumbnail = SKCodec.Create(thumbnailPath);

        Assert.Multiple(() =>
        {
            Assert.That(thumbnail, Is.Not.Null);
            Assert.That(thumbnail!.Info.Width, Is.EqualTo(120));
            Assert.That(thumbnail.Info.Height, Is.EqualTo(90));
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
        var savedBytes = await File.ReadAllBytesAsync(
            StorageDirectory("kosts", storedFile.FileName));
        Assert.Multiple(() =>
        {
            Assert.That(storedFile.FileName, Does.EndWith(".webp"));
            Assert.That(Encoding.ASCII.GetString(savedBytes, 8, 4), Is.EqualTo("WEBP"));
        });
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
        var savedPath = StorageDirectory("kosts", storedFile.FileName);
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
        var savedPath = StorageDirectory("kosts", storedFile.FileName);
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
        var fileNameWithoutExtension = storedFile.FileName.Split('.')[0];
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
            Assert.That(storedFile.Url, Is.EqualTo($"/images/temp/rooms/{storedFile.FileName}"));
            Assert.That(
                File.Exists(StorageDirectory("rooms", storedFile.FileName)),
                Is.True);
        });
    }

    [Test]
    public async Task SaveFileAsync_MissingTargetDirectory_CreatesDirectoryAndSaves()
    {
        // Arrange
        var categoryPath = StorageDirectory("kosts");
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
        Assert.That(Directory.Exists(StorageDirectory("Garages")), Is.False);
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
        var categoryPath = StorageDirectory("kosts");
        Assert.Multiple(() =>
        {
            Assert.That(storedFile.Url, Does.StartWith("/images/temp/kosts/"));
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
            Assert.That(GetStoredFiles("kosts"), Has.Length.EqualTo(4));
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

    [Test]
    public async Task GetImageAsync_StoredImage_ReturnsWebpBytes()
    {
        // Arrange
        var storedFile = AssertSuccess(
            await _service.SaveFileAsync(CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg")));
        var storedBytes = await File.ReadAllBytesAsync(
            StorageDirectory("kosts", storedFile.FileName));

        // Act
        var result = await _service.GetImageAsync("kosts", storedFile.FileName);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True, result.Message);
            Assert.That(result.Data, Is.Not.Null);
            Assert.That(result.Data!.ContentType, Is.EqualTo("image/webp"));
            Assert.That(result.Data.Content, Is.EqualTo(storedBytes));
            Assert.That(Encoding.ASCII.GetString(result.Data.Content, 8, 4), Is.EqualTo("WEBP"));
        });
    }

    [Test]
    public async Task GetImageAsync_StoredThumbnail_ReturnsThumbnailBytes()
    {
        // Arrange
        var storedFile = AssertSuccess(
            await _service.SaveFileAsync(CreateRequest(CreateJpeg(1600, 1200), "photo.jpg", "image/jpeg")));

        // Act
        var result = await _service.GetImageAsync("kosts", storedFile.ThumbnailFileName);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True, result.Message);
            Assert.That(result.Data!.Content, Has.Length.EqualTo((int)storedFile.ThumbnailSizeBytes));
        });
    }

    [Test]
    public async Task GetImageAsync_ImageNotStored_ReturnsFailure()
    {
        // Act
        var result = await _service.GetImageAsync("kosts", $"{Guid.NewGuid():N}.webp");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Data, Is.Null);
            Assert.That(result.Message, Does.Contain("not found"));
        });
    }

    [Test]
    public async Task GetImageAsync_FileNameContainsPathTraversal_ReturnsFailureWithoutReadingFiles()
    {
        // Act
        var result = await _service.GetImageAsync("kosts", "../../appsettings.webp");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Message, Does.Contain("not a valid image name"));
        });
    }

    [Test]
    public async Task GetImageAsync_UnsupportedCategory_ReturnsFailure()
    {
        // Act
        var result = await _service.GetImageAsync("avatars", $"{Guid.NewGuid():N}.webp");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Message, Does.Contain("Unsupported storage category"));
        });
    }

    [Test]
    public async Task GetImageAsync_StoredFileIsNotWebp_ReturnsFailure()
    {
        // Arrange
        var imageName = $"{Guid.NewGuid():N}.webp";
        var categoryPath = StorageDirectory("kosts");
        Directory.CreateDirectory(categoryPath);
        await File.WriteAllBytesAsync(Path.Combine(categoryPath, imageName), "not a webp"u8.ToArray());

        // Act
        var result = await _service.GetImageAsync("kosts", imageName);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Message, Does.Contain("not a readable WebP file"));
        });
    }

    private static T AssertSuccess<T>(ServiceResult<T> result)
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

    [Test]
    public async Task ReplaceFileAsync_StoredImage_OverwritesImageAndThumbnailKeepingTheirNames()
    {
        // Arrange
        var original = AssertSuccess(await _service.SaveFileAsync(
            CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "reviews")));
        var imagePath = StorageDirectory("reviews", original.FileName);
        var thumbnailPath = StorageDirectory("reviews", original.ThumbnailFileName);
        var imageBytesBefore = await File.ReadAllBytesAsync(imagePath);
        var thumbnailBytesBefore = await File.ReadAllBytesAsync(thumbnailPath);

        // Act
        var replaced = AssertSuccess(await _service.ReplaceFileAsync(
            CreateRequest(CreateNoisyJpeg(600, 600), "replacement.jpg", "image/jpeg", "reviews"),
            original.FileName));

        // Assert
        var imageBytesAfter = await File.ReadAllBytesAsync(imagePath);
        var thumbnailBytesAfter = await File.ReadAllBytesAsync(thumbnailPath);
        Assert.Multiple(() =>
        {
            Assert.That(replaced.FileName, Is.EqualTo(original.FileName));
            Assert.That(replaced.ThumbnailFileName, Is.EqualTo(original.ThumbnailFileName));
            Assert.That(replaced.Url, Is.EqualTo(original.Url));
            Assert.That(replaced.ThumbnailUrl, Is.EqualTo(original.ThumbnailUrl));
            Assert.That(imageBytesAfter, Is.Not.EqualTo(imageBytesBefore));
            Assert.That(thumbnailBytesAfter, Is.Not.EqualTo(thumbnailBytesBefore));
            Assert.That(replaced.SizeBytes, Is.EqualTo(new FileInfo(imagePath).Length));
            Assert.That(GetStoredFiles("reviews"), Has.Length.EqualTo(2));
            Assert.That(GetSpooledTempFiles(), Is.Empty);
        });
    }

    [Test]
    public async Task ReplaceFileAsync_ImageNotStored_ReturnsNotFound()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "reviews");

        // Act
        var result = await _service.ReplaceFileAsync(request, "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp");

        // Assert
        AssertFailure(result, "was not found");
        Assert.Multiple(() =>
        {
            Assert.That(result.ErrorType, Is.EqualTo(ServiceErrorType.NotFound));
            Assert.That(GetStoredFiles("reviews"), Is.Empty);
        });
    }

    [Test]
    public async Task ReplaceFileAsync_ThumbnailName_ReturnsValidationFailure()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "reviews");

        // Act
        var result = await _service.ReplaceFileAsync(
            request,
            "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp");

        // Assert
        AssertFailure(result, "not a valid image name");
    }

    [Test]
    public async Task ReplaceFileAsync_PublishesImageAndThumbnailAsOneStep()
    {
        // Arrange
        var original = AssertSuccess(await _service.SaveFileAsync(
            CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "reviews")));

        var gate = _service.PhotoGateFor("reviews", original.FileName);

        // Act: hold the gate the way a publish does, then ask for both files and a replacement.
        await gate.WaitAsync();
        Task<ServiceResult<StoredImageDto>> imageRead;
        Task<ServiceResult<StoredImageDto>> thumbnailRead;
        Task<ServiceResult<StoredFileDto>> replacement;
        try
        {
            imageRead = _service.GetImageAsync("reviews", original.FileName);
            thumbnailRead = _service.GetImageAsync("reviews", original.ThumbnailFileName);
            replacement = _service.ReplaceFileAsync(
                CreateRequest(CreateNoisyJpeg(600, 600), "replacement.jpg", "image/jpeg", "reviews"),
                original.FileName);

            await Task.Delay(250);

            Assert.Multiple(() =>
            {
                Assert.That(imageRead.IsCompleted, Is.False, "the image must not be served while the pair is being published");
                Assert.That(thumbnailRead.IsCompleted, Is.False, "the thumbnail must not be served while the pair is being published");
                Assert.That(replacement.IsCompleted, Is.False, "only one writer may publish this photo at a time");
            });
        }
        finally
        {
            gate.Release();
        }

        // Assert: both reads are released by the same gate, and the photo keeps its names.
        var image = AssertSuccess(await imageRead);
        var thumbnail = AssertSuccess(await thumbnailRead);
        var replaced = AssertSuccess(await replacement);
        Assert.Multiple(() =>
        {
            Assert.That(image.Content, Is.Not.Empty);
            Assert.That(thumbnail.Content, Is.Not.Empty);
            Assert.That(replaced.FileName, Is.EqualTo(original.FileName));
            Assert.That(replaced.ThumbnailFileName, Is.EqualTo(original.ThumbnailFileName));
            Assert.That(GetStoredFiles("reviews"), Has.Length.EqualTo(2));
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

    /// <summary>
    /// Absolute path of a stored image, which always sits under the temporary category folder.
    /// </summary>
    private string StorageDirectory(params string[] parts) =>
        Path.Combine([_contentRoot, "Storage", "Images", "temp", .. parts]);

    private string[] GetStoredFiles(string category)
    {
        var categoryPath = StorageDirectory(category);
        return Directory.Exists(categoryPath) ? Directory.GetFiles(categoryPath) : [];
    }

    private string[] GetSpooledTempFiles()
    {
        var tempPath = Path.Combine(_contentRoot, "Storage", "tmp");
        return Directory.Exists(tempPath) ? Directory.GetFiles(tempPath) : [];
    }

    [Test]
    public async Task SaveFileAsync_ValidJpegFile_RemovesSpooledTempFile()
    {
        // Arrange
        var request = CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        Assert.That(GetSpooledTempFiles(), Is.Empty);
    }

    [Test]
    public async Task SaveFileAsync_NonSeekableStream_SpoolsToTempFileAndConverts()
    {
        // Arrange
        var content = CreateJpeg();
        var request = new FileUploadRequest(
            new NonSeekableStream(content),
            "photo.jpg",
            "image/jpeg",
            "kosts");

        // Act
        var storedFile = AssertSuccess(await _service.SaveFileAsync(request));

        // Assert
        var savedPath = StorageDirectory("kosts", storedFile.FileName);
        using var codec = SKCodec.Create(savedPath);
        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(savedPath), Is.True);
            Assert.That(codec, Is.Not.Null);
            Assert.That(codec!.EncodedFormat, Is.EqualTo(SKEncodedImageFormat.Webp));
            Assert.That(GetSpooledTempFiles(), Is.Empty);
        });
    }

    [Test]
    public async Task SaveFileAsync_ContentIsNotAnImage_RemovesSpooledTempFileAndStoresNothing()
    {
        // Arrange
        var request = CreateRequest("not an image"u8.ToArray(), "evil.jpg", "image/jpeg");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "not a valid image");
        Assert.Multiple(() =>
        {
            Assert.That(GetSpooledTempFiles(), Is.Empty);
            Assert.That(GetStoredFiles("kosts"), Is.Empty);
        });
    }

    [Test]
    public async Task SaveFileAsync_NonSeekableStreamExceedsSizeLimit_RemovesSpooledTempFile()
    {
        // Arrange
        // A non-seekable stream cannot be size-checked up front, so the limit is hit while spooling.
        _options.MaxFileSizeBytes = 4096;
        var request = new FileUploadRequest(
            new NonSeekableStream(CreateNoisyJpeg(200, 200)),
            "big.jpg",
            "image/jpeg",
            "kosts");

        // Act
        var result = await _service.SaveFileAsync(request);

        // Assert
        AssertFailure(result, "exceeds the maximum allowed size");
        Assert.Multiple(() =>
        {
            Assert.That(GetSpooledTempFiles(), Is.Empty);
            Assert.That(GetStoredFiles("kosts"), Is.Empty);
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_ValidTempRoomImages_MovesImageAndThumbnailToPermanentDirectory()
    {
        // Arrange
        var storedFile = AssertSuccess(await _service.SaveFileAsync(
            new FileUploadRequest(new MemoryStream(CreateJpeg()), "room.jpg", "image/jpeg", "rooms")));
        var pairs = new[] { new ImagePathPairDto(storedFile.Url, storedFile.ThumbnailUrl) };

        // Act
        var result = await _service.PromoteTempImagesAsync("rooms", pairs);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        var promoted = result.Data!;
        var expectedImageUrl = $"/images/rooms/{storedFile.FileName}";
        var expectedThumbUrl = $"/images/rooms/{storedFile.ThumbnailFileName}";
        var tempDir = StorageDirectory("rooms");
        var permanentDir = Path.Combine(_contentRoot, "Storage", "Images", "rooms");

        Assert.Multiple(() =>
        {
            Assert.That(promoted, Has.Count.EqualTo(1));
            Assert.That(promoted[0].ImagePath, Is.EqualTo(expectedImageUrl));
            Assert.That(promoted[0].ThumbnailPath, Is.EqualTo(expectedThumbUrl));
            Assert.That(File.Exists(Path.Combine(tempDir, storedFile.FileName)), Is.False);
            Assert.That(File.Exists(Path.Combine(tempDir, storedFile.ThumbnailFileName)), Is.False);
            Assert.That(File.Exists(Path.Combine(permanentDir, storedFile.FileName)), Is.True);
            Assert.That(File.Exists(Path.Combine(permanentDir, storedFile.ThumbnailFileName)), Is.True);
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_ExistingPermanentAndDuplicateTempPaths_HandlesBothWithoutError()
    {
        // Arrange
        var storedFile = AssertSuccess(await _service.SaveFileAsync(
            new FileUploadRequest(new MemoryStream(CreateJpeg()), "room.jpg", "image/jpeg", "rooms")));
        const string existingHex = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
        var pairs = new[]
        {
            new ImagePathPairDto(storedFile.Url, storedFile.ThumbnailUrl),
            new ImagePathPairDto(storedFile.Url, storedFile.ThumbnailUrl),
            new ImagePathPairDto($"/images/Rooms/{existingHex}.webp", $"/images/Rooms/{existingHex}_thumb.webp")
        };

        // Act
        var result = await _service.PromoteTempImagesAsync("rooms", pairs);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        var promoted = result.Data!;
        Assert.Multiple(() =>
        {
            Assert.That(promoted, Has.Count.EqualTo(3));
            Assert.That(promoted[0].ImagePath, Is.EqualTo($"/images/rooms/{storedFile.FileName}"));
            Assert.That(promoted[1].ImagePath, Is.EqualTo($"/images/rooms/{storedFile.FileName}"));
            Assert.That(promoted[2].ImagePath, Is.EqualTo($"/images/rooms/{existingHex}.webp"));
            Assert.That(promoted[2].ThumbnailPath, Is.EqualTo($"/images/rooms/{existingHex}_thumb.webp"));
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_MissingTempThumbnail_ReturnsValidationFailureWithoutMovingEarlierFiles()
    {
        // Arrange
        var storedFile = AssertSuccess(await _service.SaveFileAsync(
            new FileUploadRequest(new MemoryStream(CreateJpeg()), "room.jpg", "image/jpeg", "rooms")));
        const string missingHex = "00000000000000000000000000000001";
        var pairs = new[]
        {
            new ImagePathPairDto(storedFile.Url, storedFile.ThumbnailUrl),
            new ImagePathPairDto($"/images/temp/rooms/{missingHex}.webp", $"/images/temp/rooms/{missingHex}_thumb.webp")
        };

        // Act
        var result = await _service.PromoteTempImagesAsync("rooms", pairs);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorType, Is.EqualTo(ServiceErrorType.Validation));
            Assert.That(File.Exists(StorageDirectory("rooms", storedFile.FileName)), Is.True);
            Assert.That(File.Exists(StorageDirectory("rooms", storedFile.ThumbnailFileName)), Is.True);
            Assert.That(Directory.Exists(Path.Combine(_contentRoot, "Storage", "Images", "rooms")), Is.False);
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_NonStrictFileName_ReturnsValidationFailure()
    {
        // Arrange
        var pairs = new[] { new ImagePathPairDto("/images/temp/rooms/sample.webp", "/images/temp/rooms/sample_thumb.webp") };

        // Act
        var result = await _service.PromoteTempImagesAsync("rooms", pairs);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorType, Is.EqualTo(ServiceErrorType.Validation));
        });
    }

    [Test]
    public async Task ImageExistsAsync_ExistingStoredFile_ReturnsTrue()
    {
        // Arrange
        var storedFile = AssertSuccess(await _service.SaveFileAsync(
            CreateRequest(CreateJpeg(), "photo.jpg", "image/jpeg", "kosts")));

        // Act
        var exists = await _service.ImageExistsAsync("kosts", storedFile.FileName);

        // Assert
        Assert.That(exists, Is.True);
    }

    [Test]
    public async Task ImageExistsAsync_MissingFile_ReturnsFalse()
    {
        // Act
        var exists = await _service.ImageExistsAsync("kosts", $"{Guid.NewGuid():N}.webp");

        // Assert
        Assert.That(exists, Is.False);
    }

    [Test]
    public async Task ImageExistsAsync_UnknownCategory_ReturnsFalse()
    {
        // Act
        var exists = await _service.ImageExistsAsync("unknown", $"{Guid.NewGuid():N}.webp");

        // Assert
        Assert.That(exists, Is.False);
    }

    [Test]
    public async Task ImageExistsAsync_NonStrictFileName_ReturnsFalse()
    {
        // Act
        var exists = await _service.ImageExistsAsync("kosts", "../secret.webp");

        // Assert
        Assert.That(exists, Is.False);
    }

    [Test]
    public void ImageExistsAsync_CancellationRequested_ThrowsWithoutCheckingFile()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        Assert.ThrowsAsync<OperationCanceledException>(
            () => _service.ImageExistsAsync("kosts", "photo.webp", cancellationTokenSource.Token));
    }

    [Test]
    public async Task PromoteTempImagesAsync_EmptyCollection_ReturnsEmptySuccess()
    {
        // Act
        var result = await _service.PromoteTempImagesAsync("rooms", []);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.Empty);
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_UnknownCategory_ReturnsValidationFailure()
    {
        // Act
        var result = await _service.PromoteTempImagesAsync("unknown", []);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorType, Is.EqualTo(ServiceErrorType.Validation));
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_ExternalHttpPaths_ReturnsPathsUnchanged()
    {
        // Arrange
        var pairs = new[]
        {
            new ImagePathPairDto(
                "https://cdn.example.com/kosts/photo.webp",
                "https://cdn.example.com/kosts/photo_thumb.webp")
        };

        // Act
        var result = await _service.PromoteTempImagesAsync("kosts", pairs);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data![0].ImagePath, Is.EqualTo(pairs[0].ImagePath));
            Assert.That(result.Data[0].ThumbnailPath, Is.EqualTo(pairs[0].ThumbnailPath));
        });
    }

    [Test]
    public async Task PromoteTempImagesAsync_MoveFails_RollsBackAlreadyMovedFiles()
    {
        // Arrange
        var firstFile = AssertSuccess(await _service.SaveFileAsync(
            CreateRequest(CreateJpeg(), "first.jpg", "image/jpeg", "rooms")));
        var secondFile = AssertSuccess(await _service.SaveFileAsync(
            CreateRequest(CreateJpeg(), "second.jpg", "image/jpeg", "rooms")));
        var pairs = new[]
        {
            new ImagePathPairDto(firstFile.Url, firstFile.ThumbnailUrl),
            new ImagePathPairDto(secondFile.Url, secondFile.ThumbnailUrl)
        };

        var permanentDirectory = Path.Combine(_contentRoot, "Storage", "Images", "rooms");
        Directory.CreateDirectory(permanentDirectory);
        var blockedDestination = Path.Combine(
            permanentDirectory,
            secondFile.ThumbnailFileName.ToLowerInvariant());
        Directory.CreateDirectory(blockedDestination);

        // Act
        var act = () => _service.PromoteTempImagesAsync("rooms", pairs);

        // Assert
        Assert.That(
            async () => await act(),
            Throws.InstanceOf<IOException>().Or.InstanceOf<UnauthorizedAccessException>());
        Assert.Multiple(() =>
        {
            Assert.That(File.Exists(StorageDirectory("rooms", firstFile.FileName)), Is.True);
            Assert.That(File.Exists(StorageDirectory("rooms", firstFile.ThumbnailFileName)), Is.True);
            Assert.That(File.Exists(StorageDirectory("rooms", secondFile.FileName)), Is.True);
            Assert.That(File.Exists(StorageDirectory("rooms", secondFile.ThumbnailFileName)), Is.True);
            Assert.That(Directory.Exists(blockedDestination), Is.True);
        });
    }

    [Test]
    public async Task RestoreTempImagesAsync_PromotedRoomImages_MovesThemBackToTempStaging()
    {
        // Arrange
        var storedFile = AssertSuccess(await _service.SaveFileAsync(
            new FileUploadRequest(new MemoryStream(CreateJpeg()), "room.jpg", "image/jpeg", "rooms")));
        var pairs = new[] { new ImagePathPairDto(storedFile.Url, storedFile.ThumbnailUrl) };
        var promoted = AssertSuccess(await _service.PromoteTempImagesAsync("rooms", pairs));
        var permanentDir = Path.Combine(_contentRoot, "Storage", "Images", "rooms");

        // Act
        var result = await _service.RestoreTempImagesAsync("rooms", promoted.SelectMany(pair => new[]
        {
            pair.ImagePath,
            pair.ThumbnailPath
        }));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.EqualTo(2));
            Assert.That(File.Exists(StorageDirectory("rooms", storedFile.FileName)), Is.True);
            Assert.That(File.Exists(StorageDirectory("rooms", storedFile.ThumbnailFileName)), Is.True);
            Assert.That(File.Exists(Path.Combine(permanentDir, storedFile.FileName)), Is.False);
            Assert.That(File.Exists(Path.Combine(permanentDir, storedFile.ThumbnailFileName)), Is.False);
        });
    }

    [Test]
    public async Task CleanupExpiredTempFilesAsync_ExpiredFilesPresent_DeletesExpiredFilesAndPreservesGitkeep()
    {
        // Arrange
        var kostsTempDir = StorageDirectory("kosts");
        Directory.CreateDirectory(kostsTempDir);

        var gitkeepPath = Path.Combine(kostsTempDir, ".gitkeep");
        await File.WriteAllTextAsync(gitkeepPath, string.Empty);

        var oldFilePath = Path.Combine(kostsTempDir, "old-image.webp");
        await File.WriteAllTextAsync(oldFilePath, "dummy");
        File.SetLastWriteTimeUtc(oldFilePath, DateTime.UtcNow.AddHours(-25));

        var newFilePath = Path.Combine(kostsTempDir, "new-image.webp");
        await File.WriteAllTextAsync(newFilePath, "dummy");
        File.SetLastWriteTimeUtc(newFilePath, DateTime.UtcNow.AddHours(-1));

        var spoolDir = Path.Combine(_contentRoot, "Storage", "tmp");
        Directory.CreateDirectory(spoolDir);
        var oldSpoolFile = Path.Combine(spoolDir, "old-upload.staging");
        await File.WriteAllTextAsync(oldSpoolFile, "dummy");
        File.SetLastWriteTimeUtc(oldSpoolFile, DateTime.UtcNow.AddHours(-30));

        // Act
        var result = await _service.CleanupExpiredTempFilesAsync([], TimeSpan.FromHours(24));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.EqualTo(2));
            Assert.That(File.Exists(gitkeepPath), Is.True, ".gitkeep must not be deleted");
            Assert.That(File.Exists(newFilePath), Is.True, "Recent file must not be deleted");
            Assert.That(File.Exists(oldFilePath), Is.False, "Expired temp file must be deleted");
            Assert.That(File.Exists(oldSpoolFile), Is.False, "Expired spool file must be deleted");
        });
    }

    [Test]
    public async Task CleanupExpiredTempFilesAsync_FilesWithinRetentionPeriod_RetainsAllFiles()
    {
        // Arrange
        var kostsTempDir = StorageDirectory("kosts");
        Directory.CreateDirectory(kostsTempDir);

        var recentFilePath = Path.Combine(kostsTempDir, "recent.webp");
        await File.WriteAllTextAsync(recentFilePath, "dummy");
        File.SetLastWriteTimeUtc(recentFilePath, DateTime.UtcNow.AddHours(-2));

        // Act
        var result = await _service.CleanupExpiredTempFilesAsync([], TimeSpan.FromHours(24));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.EqualTo(0));
            Assert.That(File.Exists(recentFilePath), Is.True);
        });
    }

    [Test]
    public async Task CleanupExpiredTempFilesAsync_FileStillReferencedByStoredRow_RetainsIt()
    {
        // Arrange
        var reviewsTempDir = StorageDirectory("reviews");
        Directory.CreateDirectory(reviewsTempDir);

        var referencedName = $"{Guid.NewGuid():N}.webp";
        var referencedPath = Path.Combine(reviewsTempDir, referencedName);
        await File.WriteAllTextAsync(referencedPath, "dummy");
        File.SetLastWriteTimeUtc(referencedPath, DateTime.UtcNow.AddHours(-48));

        var orphanPath = Path.Combine(reviewsTempDir, $"{Guid.NewGuid():N}.webp");
        await File.WriteAllTextAsync(orphanPath, "dummy");
        File.SetLastWriteTimeUtc(orphanPath, DateTime.UtcNow.AddHours(-48));

        // Act
        var result = await _service.CleanupExpiredTempFilesAsync(
            [$"/images/temp/reviews/{referencedName}"],
            TimeSpan.FromHours(24));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.EqualTo(1));
            Assert.That(File.Exists(referencedPath), Is.True, "a file a stored row points at must survive");
            Assert.That(File.Exists(orphanPath), Is.False);
        });
    }

    [Test]
    public async Task CleanupOrphanedPermanentFilesAsync_ExpiredFiles_DeletesOnlyUnreferencedOnes()
    {
        // Arrange
        var permanentDirectory = Path.Combine(_contentRoot, "Storage", "Images", "reviews");
        Directory.CreateDirectory(permanentDirectory);

        var referencedName = $"{Guid.NewGuid():N}.webp";
        var referencedPath = Path.Combine(permanentDirectory, referencedName);
        await File.WriteAllTextAsync(referencedPath, "dummy");
        File.SetLastWriteTimeUtc(referencedPath, DateTime.UtcNow.AddHours(-48));

        var orphanPath = Path.Combine(permanentDirectory, $"{Guid.NewGuid():N}.webp");
        await File.WriteAllTextAsync(orphanPath, "dummy");
        File.SetLastWriteTimeUtc(orphanPath, DateTime.UtcNow.AddHours(-48));

        var promotedPath = Path.Combine(permanentDirectory, $"{Guid.NewGuid():N}.webp");
        await File.WriteAllTextAsync(promotedPath, "dummy");

        // Act
        var result = await _service.CleanupOrphanedPermanentFilesAsync(
            [$"/images/reviews/{referencedName}"],
            TimeSpan.FromHours(24));

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Data, Is.EqualTo(1));
            Assert.That(File.Exists(referencedPath), Is.True, "a referenced photo must survive");
            Assert.That(File.Exists(orphanPath), Is.False, "an unreferenced, expired photo must go");
            Assert.That(File.Exists(promotedPath), Is.True, "a fresh promotion is inside the retention window");
        });
    }

    private sealed class NonSeekableStream(byte[] payload) : Stream
    {
        private readonly MemoryStream _inner = new(payload);

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            _inner.ReadAsync(buffer, cancellationToken);

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override void Flush() { }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _inner.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    private static byte[] CreateNoisyJpeg(int width, int height)
    {
        using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
        var random = new Random(42);

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                bitmap.SetPixel(x, y, new SKColor(
                    (byte)random.Next(256),
                    (byte)random.Next(256),
                    (byte)random.Next(256)));
            }
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 90)
                         ?? throw new InvalidOperationException("Could not encode the test image as JPEG.");

        return data.ToArray();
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
