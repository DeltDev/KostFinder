using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Services;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Reviews;

[TestFixture]
public class ReviewImageServiceTests
{
    private Mock<IReviewImageRepository> _reviewImageRepositoryMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private ReviewImageService _service = null!;

    private static readonly Guid CurrentUserId = Guid.NewGuid();
    private static readonly Guid ReviewId = Guid.NewGuid();
    private static readonly ImagePathPairDto TempPaths = new(
        "/images/temp/reviews/photo.webp",
        "/images/temp/reviews/photo_thumb.webp");

    [SetUp]
    public void SetUp()
    {
        _reviewImageRepositoryMock = new Mock<IReviewImageRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _service = new ReviewImageService(
            _reviewImageRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _fileStorageServiceMock.Object);

        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(true);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns(CurrentUserId);
        _currentUserServiceMock.Setup(s => s.IsInRole(It.IsAny<string>())).Returns(false);

        _reviewImageRepositoryMock
            .Setup(r => r.GetReviewAsync(ReviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Review { Id = ReviewId, UserId = CurrentUserId, Rating = 5 });

        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "reviews",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(
                [new ImagePathPairDto("/images/reviews/photo.webp", "/images/reviews/photo_thumb.webp")]));
    }

    private void VerifyRepositoryAdd(Times times) =>
        _reviewImageRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<ReviewImage>(), It.IsAny<CancellationToken>()),
            times);

    [Test]
    public async Task AttachAsync_AuthorAttachesPhoto_InsertsReviewImageWithPromotedPaths()
    {
        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, "  Kamar mandi bersih  ");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.ReviewId.Should().Be(ReviewId);
        result.Data.ImagePath.Should().Be("/images/reviews/photo.webp");
        result.Data.ThumbnailPath.Should().Be("/images/reviews/photo_thumb.webp");
        result.Data.Caption.Should().Be("Kamar mandi bersih");

        _reviewImageRepositoryMock.Verify(
            r => r.AddAsync(
                It.Is<ReviewImage>(image =>
                    image.ReviewId == ReviewId
                    && image.ImagePath == "/images/reviews/photo.webp"
                    && image.ThumbnailPath == "/images/reviews/photo_thumb.webp"
                    && image.Caption == "Kamar mandi bersih"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task AttachAsync_NoCaption_StoresEmptyCaption()
    {
        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Caption.Should().BeEmpty();
    }

    [Test]
    public async Task AttachAsync_AnonymousCaller_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns((Guid?)null);

        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        VerifyRepositoryAdd(Times.Never());
    }

    [Test]
    public async Task AttachAsync_OtherUsersReview_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        _reviewImageRepositoryMock
            .Setup(r => r.GetReviewAsync(ReviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Review { Id = ReviewId, UserId = Guid.NewGuid(), Rating = 4 });

        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        VerifyRepositoryAdd(Times.Never());
    }

    [TestCase("HumanResources")]
    [TestCase("Admin")]
    public async Task AttachAsync_PrivilegedCallerOnForeignReview_AttachesImage(string role)
    {
        // Arrange
        _reviewImageRepositoryMock
            .Setup(r => r.GetReviewAsync(ReviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Review { Id = ReviewId, UserId = Guid.NewGuid(), Rating = 4 });
        _currentUserServiceMock.Setup(s => s.IsInRole(role)).Returns(true);

        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        VerifyRepositoryAdd(Times.Once());
    }

    [Test]
    public async Task AttachAsync_UnknownReview_ReturnsNotFoundWithoutPersisting()
    {
        // Arrange
        _reviewImageRepositoryMock
            .Setup(r => r.GetReviewAsync(ReviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Review?)null);

        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        VerifyRepositoryAdd(Times.Never());
    }

    [Test]
    public async Task AttachAsync_CaptionLongerThan255Characters_ReturnsValidationFailure()
    {
        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, new string('a', 256));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        VerifyRepositoryAdd(Times.Never());
    }

    [Test]
    public async Task AttachAsync_PromotionFails_ReturnsFailureWithoutPersisting()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Image path '/images/temp/reviews/photo.webp' is not a valid path."));

        // Act
        var result = await _service.AttachAsync(ReviewId, TempPaths, null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Contain("is not a valid path");
        VerifyRepositoryAdd(Times.Never());
    }
}
