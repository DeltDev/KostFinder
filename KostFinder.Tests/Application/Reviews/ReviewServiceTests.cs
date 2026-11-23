using FluentAssertions;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Services;
using KostFinder.Application.Validators.Reviews;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Reviews;

[TestFixture]
public class ReviewServiceTests
{
    [SetUp]
    public void SetUp()
    {
        _reviewRepositoryMock = new Mock<IReviewRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _currentUserServiceMock.SetupGet(service => service.IsAuthenticated).Returns(true);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns(AuthorId);
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _fileStorageServiceMock
            .Setup(storage => storage.ImageExistsAsync(
                "reviews",
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _fileStorageServiceMock
            .Setup(storage => storage.PromoteTempImagesAsync(
                "reviews",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, IReadOnlyList<ImagePathPairDto> pairs, CancellationToken _) =>
                ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(
                    pairs
                        .Select(pair => new ImagePathPairDto(
                            PromoteTestPath(pair.ImagePath),
                            PromoteTestPath(pair.ThumbnailPath)))
                        .ToList()));
        _reviewRepositoryMock
            .Setup(repository => repository.GetStillReferencedImagePathsAsync(
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<string>());
        _service = new ReviewService(
            _reviewRepositoryMock.Object,
            _fileStorageServiceMock.Object,
            new CreateReviewRequestDtoValidator(),
            new UpdateReviewRequestDtoValidator(),
            new ReviewQueryDtoValidator(),
            new KostReviewQueryDtoValidator(),
            _currentUserServiceMock.Object);
    }

    private Mock<IReviewRepository> _reviewRepositoryMock = null!;
    private ReviewService _service = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private static readonly Guid AuthorId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    private const string ValidHexId = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidImagePath = "/images/temp/reviews/" + ValidHexId + ".webp";
    private const string ValidThumbnailPath = "/images/temp/reviews/" + ValidHexId + "_thumb.webp";
    private const string SecondHexId = "1a2b3c4d5e6f4a7b8c9d0e1f2a3b4c5d";
    private const string SecondImagePath = "/images/temp/reviews/" + SecondHexId + ".webp";
    private const string SecondThumbnailPath = "/images/temp/reviews/" + SecondHexId + "_thumb.webp";
    private const string PermanentImagePath = "/images/reviews/" + ValidHexId + ".webp";
    private const string PermanentThumbnailPath = "/images/reviews/" + ValidHexId + "_thumb.webp";

    [Test]
    public async Task GetReviewsAsync_InvalidQuery_ReturnsValidationFailure()
    {
        // Arrange
        var query = new ReviewQueryDto { Rating = 6 };

        // Act
        var result = await _service.GetReviewsAsync(query);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _reviewRepositoryMock.Verify(
            repository => repository.GetPagedAsync(
                It.IsAny<ReviewQueryDto>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetReviewsAsync_QueryProvided_ReturnsRepositoryPage()
    {
        // Arrange
        var query = new ReviewQueryDto { SearchTerm = "melati", PageNumber = 2 };
        var page = CreatePage();
        _reviewRepositoryMock
            .Setup(repository => repository.GetPagedAsync(
                query,
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        // Act
        var result = await _service.GetReviewsAsync(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(page);
    }

    [Test]
    public async Task GetReviewsOwnedBySelfAsync_InvalidQuery_ReturnsValidationFailure()
    {
        // Arrange
        var query = new ReviewQueryDto { PageSize = 0 };

        // Act
        var result = await _service.GetReviewsOwnedBySelfAsync(AuthorId, query);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _reviewRepositoryMock.Verify(
            repository => repository.GetPagedSelfAsync(
                It.IsAny<Guid>(),
                It.IsAny<ReviewQueryDto>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetReviewsOwnedBySelfAsync_QueryProvided_ReturnsRepositoryPage()
    {
        // Arrange
        var query = new ReviewQueryDto { PageNumber = 2 };
        var page = CreatePage();
        _reviewRepositoryMock
            .Setup(repository => repository.GetPagedSelfAsync(
                AuthorId,
                query,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        // Act
        var result = await _service.GetReviewsOwnedBySelfAsync(AuthorId, query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(page);
    }

    [Test]
    public async Task GetKostReviewsAsync_PageSizeAboveFifty_ReturnsValidationFailure()
    {
        // Arrange
        var query = new KostReviewQueryDto { PageSize = 51 };

        // Act
        var result = await _service.GetKostReviewsAsync(Guid.NewGuid(), query);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _reviewRepositoryMock.Verify(
            repository => repository.KostExistsAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetKostReviewsAsync_KostExists_ReturnsRepositoryPage()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var query = new KostReviewQueryDto();
        var page = CreatePublicPage();
        _reviewRepositoryMock
            .Setup(repository => repository.KostExistsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostReviewsAsync(
                kostId,
                query,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        // Act
        var result = await _service.GetKostReviewsAsync(kostId, query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(page);
    }

    [Test]
    public async Task GetKostReviewsAsync_KostMissing_ReturnsNotFoundWithoutQueryingReviews()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.KostExistsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.GetKostReviewsAsync(kostId, new KostReviewQueryDto());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(kostId.ToString());

        _reviewRepositoryMock.Verify(
            repository => repository.GetKostReviewsAsync(
                It.IsAny<Guid>(),
                It.IsAny<KostReviewQueryDto>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteReviewAsync_ExistingReview_DeletesAndReturnsSuccess()
    {
        // Arrange
        var review = new Review { Id = Guid.NewGuid(), Comment = "Kamar bersih." };
        _reviewRepositoryMock
            .Setup(repository => repository.GetByIdAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.DeleteReviewAsync(review.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();

        _reviewRepositoryMock.Verify(
            repository => repository.DeleteAsync(review, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteReviewAsync_AuthorDeletesOwnReview_DeletesReview()
    {
        // Arrange
        var review = new Review { Id = Guid.NewGuid(), UserId = AuthorId, Comment = "Kamar bersih." };
        _reviewRepositoryMock
            .Setup(repository => repository.GetByIdAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.DeleteReviewAsync(review.Id, AuthorId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();

        _reviewRepositoryMock.Verify(
            repository => repository.DeleteAsync(review, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteReviewAsync_UserDeletesAnotherUsersReview_ReturnsForbidden()
    {
        // Arrange
        var review = new Review { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Comment = "Kamar bersih." };
        _reviewRepositoryMock
            .Setup(repository => repository.GetByIdAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.DeleteReviewAsync(review.Id, AuthorId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        result.Message.Should().Contain("Only the author can delete this review.");

        _reviewRepositoryMock.Verify(
            repository => repository.DeleteAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteReviewAsync_ReviewMissing_ReturnsNotFoundWithoutDeleting()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetByIdAsync(reviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Review?)null);

        // Act
        var result = await _service.DeleteReviewAsync(reviewId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(reviewId.ToString());

        _reviewRepositoryMock.Verify(
            repository => repository.DeleteAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_ValidRequest_PersistsReviewWithCaptionedImages()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        Review? persisted = null;
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .Callback<Review, CancellationToken>((review, _) => persisted = review)
            .ReturnsAsync(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new ReviewDto { Id = id, KostId = kostId, Rating = 5 });

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeTrue();
        persisted.Should().NotBeNull();
        persisted!.KostId.Should().Be(kostId);
        persisted.UserId.Should().Be(AuthorId);
        persisted.Rating.Should().Be(5);
        persisted.CleanlinessRating.Should().Be(4);
        persisted.SafetyRating.Should().Be(5);
        persisted.Comment.Should().Be("Kamar bersih dan tenang.");
        persisted.UpdatedAt.Should().BeNull();

        var image = persisted.Images.Should().ContainSingle().Subject;
        image.ReviewId.Should().Be(persisted.Id);
        image.ImagePath.Should().Be(PermanentImagePath);
        image.ThumbnailPath.Should().Be(PermanentThumbnailPath);
        image.Caption.Should().Be("Kamar tidur setelah dirapikan");

        // The upload is moved out of temp staging, so the temp cleanup can never delete a stored photo.
        _fileStorageServiceMock.Verify(
            storage => storage.PromoteTempImagesAsync(
                "reviews",
                It.Is<IReadOnlyList<ImagePathPairDto>>(pairs =>
                    pairs.Count == 1
                    && pairs[0].ImagePath == ValidImagePath
                    && pairs[0].ThumbnailPath == ValidThumbnailPath),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateReviewAsync_ValidRequest_ReturnsCreatedReview()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new ReviewDto
            {
                Id = id,
                KostId = kostId,
                UserId = AuthorId,
                UserName = "Normal User Demo",
                Rating = 5,
                Comment = "Kamar bersih dan tenang."
            });

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.KostId.Should().Be(kostId);
        result.Data.UserId.Should().Be(AuthorId);
        result.Data.Images.Should().BeEmpty();
    }

    [Test]
    public async Task CreateReviewAsync_CreatedReviewMissingAfterInsert_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReviewDto?)null);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be("The review was created but could not be read back.");
    }

    [Test]
    public async Task CreateReviewAsync_PromotionFails_ReturnsPromotionFailure()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _fileStorageServiceMock
            .Setup(storage => storage.PromoteTempImagesAsync(
                "reviews",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Storage is unavailable.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("Storage is unavailable.");
        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_InsertFailsAfterPromotion_RestoresPromotedImages()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(storage => storage.RestoreTempImagesAsync(
                "reviews",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(2));

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);

        // The insert lost, so nothing points at the promoted photos: they belong back in temp staging so the
        // caller can retry with the same uploads.
        restoredPaths.Should().BeEquivalentTo(
            PromoteTestPath(ValidImagePath),
            PromoteTestPath(ValidThumbnailPath));
    }

    [Test]
    public async Task CreateReviewAsync_InvalidRating_ReturnsValidationFailure()
    {
        // Arrange
        var request = CreateValidRequest(Guid.NewGuid()) with { Rating = 0 };

        // Act
        var result = await _service.CreateReviewAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_KostDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(kostId.ToString());

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_UnauthenticatedCaller_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserServiceMock.SetupGet(service => service.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns((Guid?)null);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(Guid.NewGuid()));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_ExistingIdempotencyKey_ReturnsStoredReviewWithoutInserting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var stored = new ReviewDto { Id = Guid.NewGuid(), KostId = kostId, Rating = 4 };
        _reviewRepositoryMock
            .Setup(repository => repository.GetByIdempotencyKeyAsync(
                AuthorId,
                "retry-key",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId), "retry-key");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(stored);

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_IdempotencyKeyRaceLost_ReturnsStoredReview()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var stored = new ReviewDto { Id = Guid.NewGuid(), KostId = kostId, Rating = 4 };
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .SetupSequence(repository => repository.GetByIdempotencyKeyAsync(
                AuthorId,
                "race-key",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReviewDto?)null)
            .ReturnsAsync(stored);
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId), "race-key");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(stored);
    }

    [Test]
    public async Task CreateReviewAsync_IdempotencyKeyRaceLostWithoutWinner_ReturnsConflict()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .SetupSequence(repository => repository.GetByIdempotencyKeyAsync(
                AuthorId,
                "race-key",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReviewDto?)null)
            .ReturnsAsync((ReviewDto?)null);
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId), "race-key");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("The review could not be created.");
    }

    [Test]
    public async Task CreateReviewAsync_RepositoryRejectsInsert_ReturnsConflict()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("The review could not be created.");
    }

    [Test]
    public async Task CreateReviewAsync_IdempotencyKeyTooLong_ReturnsValidationFailure()
    {
        // Arrange
        var request = CreateValidRequest(Guid.NewGuid());

        // Act
        var result = await _service.CreateReviewAsync(
            request,
            new string('k', 65));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
    }

    [Test]
    public async Task CreateReviewAsync_IdempotencyKeyProvided_PersistsTrimmedKey()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        Review? persisted = null;
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .Callback<Review, CancellationToken>((review, _) => persisted = review)
            .ReturnsAsync(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new ReviewDto { Id = id, KostId = kostId });

        // Act
        await _service.CreateReviewAsync(CreateValidRequest(kostId), "  submit-42  ");

        // Assert
        persisted.Should().NotBeNull();
        persisted!.IdempotencyKey.Should().Be("submit-42");
    }

    [Test]
    public async Task CreateReviewAsync_KostNotVisibleToCaller_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KostProperty
            {
                Id = kostId,
                Name = "Kost Private Salatiga",
                Status = PublicationStatus.Private
            });

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(kostId.ToString());

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_PrivateKostOwnedByCaller_PersistsReview()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.KostOwner))).Returns(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KostProperty
            {
                Id = kostId,
                OwnerId = AuthorId,
                Name = "Kost Private Salatiga",
                Status = PublicationStatus.Private
            });
        _reviewRepositoryMock
            .Setup(repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new ReviewDto { Id = id, KostId = kostId });

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Test]
    public async Task CreateReviewAsync_ImageNotStored_ReturnsValidationFailure()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _fileStorageServiceMock
            .Setup(storage => storage.ImageExistsAsync(
                "reviews",
                ValidHexId + ".webp",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain(ValidImagePath);

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateReviewAsync_ThumbnailNotStored_ReturnsValidationFailure()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetKostAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePublicKost(kostId));
        _fileStorageServiceMock
            .Setup(storage => storage.ImageExistsAsync(
                "reviews",
                ValidHexId + "_thumb.webp",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateReviewAsync(CreateValidRequest(kostId));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain(ValidThumbnailPath);

        _reviewRepositoryMock.Verify(
            repository => repository.TryAddAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static KostProperty CreatePublicKost(Guid kostId)
    {
        return new KostProperty
        {
            Id = kostId,
            Name = "Kost Melati Salatiga",
            Status = PublicationStatus.Public
        };
    }

    [Test]
    public async Task UpdateReviewAsync_ValidRequest_UpdatesFieldsAndCaptions()
    {
        // Arrange
        var review = new Review
        {
            Id = Guid.NewGuid(),
            KostId = Guid.NewGuid(),
            UserId = AuthorId,
            Rating = 3,
            Comment = "Kamar biasa saja.",
            CreatedAt = DateTime.UtcNow
        };
        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = ValidImagePath,
            ThumbnailPath = ValidThumbnailPath,
            Caption = "Caption lama"
        });

        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.UpdateAsync(review, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id, Rating = 5 });

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();
        review.Rating.Should().Be(5);
        review.CleanlinessRating.Should().Be(4);
        review.SafetyRating.Should().Be(5);
        review.Comment.Should().Be("Kamar bersih dan tenang.");
        review.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        review.Images.Should().ContainSingle()
            .Which.Caption.Should().Be("Kamar tidur setelah dirapikan");

        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(review, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateReviewAsync_ReviewEditedBefore_BumpsUpdatedAtToNow()
    {
        // Arrange
        var review = CreateStoredReview();
        var previousUpdatedAt = DateTime.UtcNow.AddDays(-2);
        review.UpdatedAt = previousUpdatedAt;
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id, Rating = 5, UpdatedAt = DateTime.UtcNow });

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();
        review.UpdatedAt.Should().NotBe(previousUpdatedAt);
        review.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.Data!.UpdatedAt.Should().NotBeNull();
    }

    [Test]
    public async Task UpdateReviewAsync_PhotoLeftOut_RemovesStoredPhoto()
    {
        // Arrange
        var review = CreateStoredReview();
        var keptImageId = review.Images.Single().Id;
        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = SecondImagePath,
            ThumbnailPath = SecondThumbnailPath,
            Caption = "Foto yang akan dihapus"
        });
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });

        // Act
        await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        review.Images.Should().ContainSingle()
            .Which.Id.Should().Be(keptImageId);
        review.Images.Single().ImagePath.Should().Be(ValidImagePath);
    }

    [Test]
    public async Task UpdateReviewAsync_NewPhoto_AddsPhoto()
    {
        // Arrange
        var review = CreateStoredReview();
        review.Images.Clear();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });

        // Act
        await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        var added = review.Images.Should().ContainSingle().Subject;
        added.ReviewId.Should().Be(review.Id);
        added.ImagePath.Should().Be(PermanentImagePath);
        added.ThumbnailPath.Should().Be(PermanentThumbnailPath);
        added.Id.Should().NotBe(Guid.Empty);
    }

    [Test]
    public async Task UpdateReviewAsync_PromotionFails_ReturnsPromotionFailure()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _fileStorageServiceMock
            .Setup(storage => storage.PromoteTempImagesAsync(
                "reviews",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Storage is unavailable.",
                ServiceErrorType.Conflict));
        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = "Caption lama"
                },
                new CreateReviewImageDto
                {
                    ImagePath = SecondImagePath,
                    ThumbnailPath = SecondThumbnailPath,
                    Caption = "Foto baru"
                }
            ]
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("Storage is unavailable.");
        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_StoredPhotoOnly_DoesNotPromoteAnyPhoto()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();

        _fileStorageServiceMock.Verify(
            storage => storage.PromoteTempImagesAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_NewPhoto_PromotesOnlyTheAddedPhoto()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });
        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = "Caption lama"
                },
                new CreateReviewImageDto
                {
                    ImagePath = SecondImagePath,
                    ThumbnailPath = SecondThumbnailPath,
                    Caption = "Foto baru"
                }
            ]
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        review.Images.Should().HaveCount(2);
        review.Images.Single(image => image.ImagePath == ValidImagePath).Caption.Should().Be("Caption lama");
        review.Images.Single(image => image.ImagePath == PromoteTestPath(SecondImagePath))
            .Caption.Should().Be("Foto baru");

        _fileStorageServiceMock.Verify(
            storage => storage.PromoteTempImagesAsync(
                "reviews",
                It.Is<IReadOnlyList<ImagePathPairDto>>(pairs =>
                    pairs.Count == 1
                    && pairs[0].ImagePath == SecondImagePath
                    && pairs[0].ThumbnailPath == SecondThumbnailPath),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateReviewAsync_UnauthenticatedCaller_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserServiceMock.SetupGet(service => service.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns((Guid?)null);

        // Act
        var result = await _service.UpdateReviewAsync(Guid.NewGuid(), CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        result.Message.Should().Be("Authentication is required to edit a review.");
        _reviewRepositoryMock.Verify(
            repository => repository.GetForUpdateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_NotAuthor_ReturnsForbidden()
    {
        // Arrange
        var review = CreateStoredReview();
        review.UserId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);

        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_ReviewMissing_ReturnsNotFound()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(reviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Review?)null);

        // Act
        var result = await _service.UpdateReviewAsync(reviewId, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(reviewId.ToString());
    }

    [Test]
    public async Task UpdateReviewAsync_UpdatedReviewMissingAfterUpdate_ReturnsNotFound()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.UpdateAsync(review, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReviewDto?)null);

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be("The review was updated but could not be read back.");
    }

    [Test]
    public async Task UpdateReviewAsync_ImageNotStored_ReturnsValidationFailure()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _fileStorageServiceMock
            .Setup(storage => storage.ImageExistsAsync(
                "reviews",
                SecondHexId + ".webp",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // The stored photo is kept as it is; only the newly attached photo has to be in storage.
        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = "Caption lama"
                },
                new CreateReviewImageDto
                {
                    ImagePath = SecondImagePath,
                    ThumbnailPath = SecondThumbnailPath,
                    Caption = "Foto baru"
                }
            ]
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain(SecondImagePath);

        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_NewPhotoWithPermanentThumbnail_ReturnsValidationFailure()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = SecondImagePath,
                    ThumbnailPath = PermanentThumbnailPath,
                    Caption = "Foto baru"
                }
            ]
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain(PermanentThumbnailPath);
        _fileStorageServiceMock.Verify(
            storage => storage.PromoteTempImagesAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_NewPhotoAlreadyPermanent_ReturnsValidationFailureWithoutPromoting()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // The second photo is a permanent file, e.g. one another review already stores. Only a fresh temp
        // upload may be attached, so the edit must not adopt that file by reference.
        const string permanentImagePath = "/images/reviews/" + SecondHexId + ".webp";
        const string permanentThumbnailPath = "/images/reviews/" + SecondHexId + "_thumb.webp";
        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = "Caption lama"
                },
                new CreateReviewImageDto
                {
                    ImagePath = permanentImagePath,
                    ThumbnailPath = permanentThumbnailPath,
                    Caption = "Foto milik review lain"
                }
            ]
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain(permanentImagePath);

        review.Images.Should().ContainSingle();
        _fileStorageServiceMock.Verify(
            storage => storage.PromoteTempImagesAsync(
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_SaveFailsAfterPromotion_RestoresPromotedFilesAndRethrows()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.UpdateAsync(review, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(storage => storage.RestoreTempImagesAsync(
                "reviews",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(2));

        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = "Caption lama"
                },
                new CreateReviewImageDto
                {
                    ImagePath = SecondImagePath,
                    ThumbnailPath = SecondThumbnailPath,
                    Caption = "Foto baru"
                }
            ]
        };

        // Act
        var act = () => _service.UpdateReviewAsync(review.Id, request);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        // The promoted photo goes back to temp staging, so retrying the same request finds its upload again.
        restoredPaths.Should().BeEquivalentTo(
            PromoteTestPath(SecondImagePath),
            PromoteTestPath(SecondThumbnailPath));
        _fileStorageServiceMock.Verify(
            storage => storage.DeleteStoredFilesAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_SaveFailsWithoutPromotedPhotos_DoesNotRestoreFiles()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.UpdateAsync(review, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        // Act
        var act = () => _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        _fileStorageServiceMock.Verify(
            storage => storage.RestoreTempImagesAsync(
                It.IsAny<string>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_StoredPhotoFileMissing_KeepsTheStoredPhoto()
    {
        // Arrange
        var review = CreateStoredReview();
        var storedImageId = review.Images.Single().Id;
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id, Rating = 5 });
        _fileStorageServiceMock
            .Setup(storage => storage.ImageExistsAsync(
                "reviews",
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act: the review keeps its stored photo even though its file is no longer in storage.
        var result = await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();
        var kept = review.Images.Should().ContainSingle().Subject;
        kept.Id.Should().Be(storedImageId);
        kept.ImagePath.Should().Be(ValidImagePath);
        kept.Caption.Should().Be("Kamar tidur setelah dirapikan");

        _reviewRepositoryMock.Verify(
            repository => repository.UpdateAsync(review, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateReviewAsync_DuplicatePhoto_ReturnsValidationFailure()
    {
        // Arrange
        var review = CreateStoredReview();
        var request = CreateValidUpdateRequest() with
        {
            Images =
            [
                new CreateReviewImageDto
                    { ImagePath = ValidImagePath, ThumbnailPath = ValidThumbnailPath, Caption = "Satu" },
                new CreateReviewImageDto
                    { ImagePath = ValidImagePath, ThumbnailPath = ValidThumbnailPath, Caption = "Dua" }
            ]
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);

        _reviewRepositoryMock.Verify(
            repository => repository.GetForUpdateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_MoreThanFivePhotos_ReturnsValidationFailure()
    {
        // Arrange
        var review = CreateStoredReview();
        var request = CreateValidUpdateRequest() with
        {
            Images = Enumerable
                .Range(0, CreateReviewRequestDtoValidator.MaxImages + 1)
                .Select(index => new CreateReviewImageDto
                {
                    ImagePath = CreateReviewImageDtoValidator.TempReviewImagesPrefix
                                + index.ToString("x32")
                                + ".webp",
                    ThumbnailPath = CreateReviewImageDtoValidator.TempReviewImagesPrefix
                                    + index.ToString("x32")
                                    + "_thumb.webp",
                    Caption = $"Foto {index}"
                })
                .ToList()
        };

        // Act
        var result = await _service.UpdateReviewAsync(review.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Validation failed.");
        result.Errors.Should().Contain("A review may carry at most 5 photos.");

        _reviewRepositoryMock.Verify(
            repository => repository.GetForUpdateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static string PromoteTestPath(string path)
    {
        return path.StartsWith(CreateReviewImageDtoValidator.TempReviewImagesPrefix, StringComparison.Ordinal)
            ? CreateReviewImageDtoValidator.PermanentReviewImagesPrefix
              + path[CreateReviewImageDtoValidator.TempReviewImagesPrefix.Length..]
            : path;
    }

    private static Review CreateStoredReview()
    {
        var review = new Review
        {
            Id = Guid.NewGuid(),
            KostId = Guid.NewGuid(),
            UserId = AuthorId,
            Rating = 3,
            Comment = "Kamar biasa saja.",
            CreatedAt = DateTime.UtcNow
        };

        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = ValidImagePath,
            ThumbnailPath = ValidThumbnailPath,
            Caption = "Caption lama"
        });

        return review;
    }

    private static UpdateReviewRequestDto CreateValidUpdateRequest()
    {
        return new UpdateReviewRequestDto
        {
            Rating = 5,
            CleanlinessRating = 4,
            SafetyRating = 5,
            Comment = " Kamar bersih dan tenang. ",
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = " Kamar tidur setelah dirapikan "
                }
            ]
        };
    }

    [Test]
    public async Task GetReviewAsync_ReviewExists_ReturnsReview()
    {
        // Arrange
        var review = new ReviewDto { Id = Guid.NewGuid(), KostId = Guid.NewGuid(), Rating = 5 };
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.GetReviewAsync(review.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(review);
    }

    [Test]
    public async Task GetReviewAsync_ReviewMissing_ReturnsNotFound()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(reviewId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReviewDto?)null);

        // Act
        var result = await _service.GetReviewAsync(reviewId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(reviewId.ToString());
    }

    [Test]
    public async Task GetReviewAsync_OwnerOwnsKost_ReturnsReview()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var review = new ReviewDto { Id = Guid.NewGuid(), KostOwnerId = ownerId };
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.GetReviewAsync(review.Id, ownerId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(review);
    }

    [Test]
    public async Task GetReviewAsync_OwnerDoesNotOwnKost_ReturnsNotFound()
    {
        // Arrange
        var review = new ReviewDto { Id = Guid.NewGuid(), KostOwnerId = Guid.NewGuid() };
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.GetReviewAsync(review.Id, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetReviewAsync_AuthorReadsOwnReview_ReturnsReview()
    {
        // Arrange
        var callerId = Guid.NewGuid();
        var review = new ReviewDto { Id = Guid.NewGuid(), UserId = callerId, KostOwnerId = Guid.NewGuid() };
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.GetReviewAsync(review.Id, callerId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(review);
    }

    [Test]
    public async Task GetReviewAsync_UserReadsAnotherUsersReview_ReturnsNotFound()
    {
        // Arrange
        var review = new ReviewDto { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), KostOwnerId = Guid.NewGuid() };
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);

        // Act
        var result = await _service.GetReviewAsync(review.Id, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateReviewAsync_PhotoLeftOut_DeletesItsStoredFiles()
    {
        // Arrange
        var review = CreateStoredReview();
        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = SecondImagePath,
            ThumbnailPath = SecondThumbnailPath,
            Caption = "Foto yang akan dihapus"
        });
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });

        IReadOnlyCollection<string>? deletedPaths = null;
        _fileStorageServiceMock
            .Setup(storage => storage.DeleteStoredFilesAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<string>, CancellationToken>((paths, _) => deletedPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(2));

        // Act
        await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        deletedPaths.Should().BeEquivalentTo(SecondImagePath, SecondThumbnailPath);
    }

    [Test]
    public async Task UpdateReviewAsync_PhotoStillReferencedByAnotherReview_KeepsItsStoredFiles()
    {
        // Arrange
        var review = CreateStoredReview();
        review.Images.Add(new ReviewImage
        {
            Id = Guid.NewGuid(),
            ReviewId = review.Id,
            ImagePath = SecondImagePath,
            ThumbnailPath = SecondThumbnailPath,
            Caption = "Foto yang akan dihapus"
        });
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });
        _reviewRepositoryMock
            .Setup(repository => repository.GetStillReferencedImagePathsAsync(
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<string> paths, CancellationToken _) => paths.ToList());

        // Act
        await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        _fileStorageServiceMock.Verify(
            storage => storage.DeleteStoredFilesAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateReviewAsync_NoPhotoRemoved_DoesNotDeleteStoredFiles()
    {
        // Arrange
        var review = CreateStoredReview();
        _reviewRepositoryMock
            .Setup(repository => repository.GetForUpdateAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(review);
        _reviewRepositoryMock
            .Setup(repository => repository.GetReviewDtoAsync(review.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReviewDto { Id = review.Id });

        // Act
        await _service.UpdateReviewAsync(review.Id, CreateValidUpdateRequest());

        // Assert
        _fileStorageServiceMock.Verify(
            storage => storage.DeleteStoredFilesAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static CreateReviewRequestDto CreateValidRequest(Guid kostId)
    {
        return new CreateReviewRequestDto
        {
            KostId = kostId,
            Rating = 5,
            CleanlinessRating = 4,
            SafetyRating = 5,
            Comment = " Kamar bersih dan tenang. ",
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = " Kamar tidur setelah dirapikan "
                }
            ]
        };
    }

    private static PagedResult<ReviewDto> CreatePage()
    {
        return new PagedResult<ReviewDto>
        {
            Items =
            [
                new ReviewDto
                {
                    Id = Guid.NewGuid(),
                    KostName = "Kost Melati Salatiga",
                    UserName = "Normal User Demo",
                    UserEmail = "user@kostfinder.com",
                    Rating = 5,
                    Comment = "Kamar bersih, air panas lancar."
                }
            ],
            PageNumber = 2,
            PageSize = 100,
            TotalCount = 6
        };
    }

    private static PagedResult<PublicReviewDto> CreatePublicPage()
    {
        return new PagedResult<PublicReviewDto>
        {
            Items =
            [
                new PublicReviewDto
                {
                    Id = Guid.NewGuid(),
                    UserName = "Normal User Demo",
                    Rating = 5,
                    Comment = "Kamar bersih, air panas lancar."
                }
            ],
            PageNumber = 1,
            PageSize = 100,
            TotalCount = 1
        };
    }
}