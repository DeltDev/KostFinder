using FluentAssertions;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Services;
using Moq;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class ReviewServiceTests
{
    private Mock<IReviewRepository> _reviewRepositoryMock = null!;
    private ReviewService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _reviewRepositoryMock = new Mock<IReviewRepository>();
        _service = new ReviewService(_reviewRepositoryMock.Object);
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
            PageSize = ReviewQueryDto.PageSize,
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
            PageSize = ReviewQueryDto.PageSize,
            TotalCount = 1
        };
    }
}
