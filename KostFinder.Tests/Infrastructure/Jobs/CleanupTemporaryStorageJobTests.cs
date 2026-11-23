using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Jobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Jobs;

[TestFixture]
public class CleanupTemporaryStorageJobTests
{
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private Mock<IImageReferenceRepository> _imageReferenceRepositoryMock = null!;
    private Mock<ILogger<CleanupTemporaryStorageJob>> _loggerMock = null!;
    private FileStorageOptions _options = null!;

    [SetUp]
    public void SetUp()
    {
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _imageReferenceRepositoryMock = new Mock<IImageReferenceRepository>();
        _loggerMock = new Mock<ILogger<CleanupTemporaryStorageJob>>();
        _options = new FileStorageOptions { TempFileRetentionHours = 48 };

        _imageReferenceRepositoryMock
            .Setup(r => r.GetAllReferencedImagePathsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupOrphanedPermanentFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(0));
    }

    [Test]
    public async Task ExecuteAsync_ServiceReturnsSuccess_DelegatesToServiceWithConfiguredRetention()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.Is<TimeSpan?>(t => t == TimeSpan.FromHours(48)),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(5));

        var job = CreateJob();

        // Act
        var deleted = await job.ExecuteAsync(CancellationToken.None);

        // Assert
        Assert.That(deleted, Is.EqualTo(5));
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    TimeSpan.FromHours(48),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_StoredRowsPointAtImages_PassesEveryReferencedPathToBothSweeps()
    {
        // Arrange
        string[] referenced =
        [
            "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
            "/images/reviews/6d9331d27ea9473f8851345239df45bb.webp"
        ];

        _imageReferenceRepositoryMock
            .Setup(r => r.GetAllReferencedImagePathsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(referenced);

        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(0));

        var job = CreateJob();

        // Act
        await job.ExecuteAsync(CancellationToken.None);

        // Assert
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupExpiredTempFilesAsync(
                    It.Is<IReadOnlyCollection<string>>(paths => paths.SequenceEqual(referenced)),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupOrphanedPermanentFilesAsync(
                    It.Is<IReadOnlyCollection<string>>(paths => paths.SequenceEqual(referenced)),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_TemporarySweepFails_ThrowsInvalidOperationException()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Failure("Disk error", ServiceErrorType.Validation));

        var job = CreateJob();

        // Act
        AsyncTestDelegate act = () => job.ExecuteAsync(CancellationToken.None);

        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Test]
    public async Task ExecuteAsync_PermanentSweepFails_ThrowsInvalidOperationException()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(0));

        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupOrphanedPermanentFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Failure("Disk error", ServiceErrorType.Validation));

        var job = CreateJob();

        // Act
        AsyncTestDelegate act = () => job.ExecuteAsync(CancellationToken.None);

        // Assert
        Assert.ThrowsAsync<InvalidOperationException>(act);
    }

    [Test]
    public async Task ExecuteAsync_ZeroOrNegativeRetention_FallsBackToDefaultRetentionHours()
    {
        // Arrange
        _options.TempFileRetentionHours = 0;
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    It.Is<TimeSpan?>(t =>
                        t == TimeSpan.FromHours(FileStorageOptions.Defaults.TempFileRetentionHours)
                    ),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(0));

        var job = CreateJob();

        // Act
        await job.ExecuteAsync(CancellationToken.None);

        // Assert
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<IReadOnlyCollection<string>>(),
                    TimeSpan.FromHours(FileStorageOptions.Defaults.TempFileRetentionHours),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    private CleanupTemporaryStorageJob CreateJob() =>
        new(
            _fileStorageServiceMock.Object,
            _imageReferenceRepositoryMock.Object,
            Options.Create(_options),
            _loggerMock.Object
        );
}
