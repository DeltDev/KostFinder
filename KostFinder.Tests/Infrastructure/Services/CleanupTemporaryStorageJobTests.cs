using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class CleanupTemporaryStorageJobTests
{
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private Mock<ILogger<CleanupTemporaryStorageJob>> _loggerMock = null!;
    private FileStorageOptions _options = null!;

    [SetUp]
    public void SetUp()
    {
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _loggerMock = new Mock<ILogger<CleanupTemporaryStorageJob>>();
        _options = new FileStorageOptions { TempFileRetentionHours = 48 };
    }

    [Test]
    public async Task ExecuteAsync_ServiceReturnsSuccess_DelegatesToServiceWithConfiguredRetention()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.Is<TimeSpan?>(t => t == TimeSpan.FromHours(48)),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(5));

        var job = new CleanupTemporaryStorageJob(
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object
        );

        // Act
        await job.ExecuteAsync(CancellationToken.None);

        // Assert
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupExpiredTempFilesAsync(
                    TimeSpan.FromHours(48),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_ServiceReturnsFailure_CompletesWithoutThrowing()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(It.IsAny<TimeSpan?>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(ServiceResult<int>.Failure("Disk error", ServiceErrorType.Validation));

        var job = new CleanupTemporaryStorageJob(
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object
        );

        // Act
        await job.ExecuteAsync(CancellationToken.None);

        // Assert
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupExpiredTempFilesAsync(
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Test]
    public async Task ExecuteAsync_ZeroOrNegativeRetention_FallsBackToDefaultRetentionHours()
    {
        // Arrange
        _options.TempFileRetentionHours = 0;
        _fileStorageServiceMock
            .Setup(s =>
                s.CleanupExpiredTempFilesAsync(
                    It.Is<TimeSpan?>(t =>
                        t == TimeSpan.FromHours(FileStorageOptions.DefaultTempFileRetentionHours)
                    ),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(ServiceResult<int>.Success(0));

        var job = new CleanupTemporaryStorageJob(
            _fileStorageServiceMock.Object,
            Options.Create(_options),
            _loggerMock.Object
        );

        // Act
        await job.ExecuteAsync(CancellationToken.None);

        // Assert
        _fileStorageServiceMock.Verify(
            s =>
                s.CleanupExpiredTempFilesAsync(
                    TimeSpan.FromHours(FileStorageOptions.DefaultTempFileRetentionHours),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }
}
