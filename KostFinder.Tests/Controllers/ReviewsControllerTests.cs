using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class ReviewsControllerTests
{
    private Mock<IReviewService> _reviewServiceMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private ReviewsController _controller = null!;

    private static readonly Guid OwnerId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [SetUp]
    public void SetUp()
    {
        _reviewServiceMock = new Mock<IReviewService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _currentUserServiceMock.Setup(service => service.IsInRole(It.IsAny<string>())).Returns(false);

        _controller = new ReviewsController(_reviewServiceMock.Object, _currentUserServiceMock.Object);
    }

    [Test]
    public async Task GetAllReviewsAsync_ServiceSucceeds_ReturnsOkWithPage()
    {
        // Arrange
        var page = CreatePage();
        _reviewServiceMock
            .Setup(service => service.GetReviewsAsync(
                It.IsAny<ReviewQueryDto>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<ReviewDto>>.Success(page));

        // Act
        var result = await _controller.GetAllReviewsAsync(new ReviewQueryDto(), CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(page);
    }

    [Test]
    public async Task GetAllReviewsAsync_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _reviewServiceMock
            .Setup(service => service.GetReviewsAsync(
                It.IsAny<ReviewQueryDto>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<ReviewDto>>.Failure("Reviews unavailable.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetAllReviewsAsync(new ReviewQueryDto(), CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Reviews unavailable.");
    }

    [Test]
    public async Task GetAllReviewsAsync_StaffCaller_DoesNotScopeQueryToAnOwner()
    {
        // Arrange
        ReviewQueryDto? capturedQuery = null;
        Guid? capturedOwnerId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.Admin))).Returns(true);
        _reviewServiceMock
            .Setup(service => service.GetReviewsAsync(
                It.IsAny<ReviewQueryDto>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<ReviewQueryDto, Guid?, CancellationToken>((query, ownerId, _) =>
            {
                capturedQuery = query;
                capturedOwnerId = ownerId;
            })
            .ReturnsAsync(ServiceResult<PagedResult<ReviewDto>>.Success(CreatePage()));

        // Act
        await _controller.GetAllReviewsAsync(
            new ReviewQueryDto { SearchTerm = "melati", PageNumber = 2 },
            CancellationToken.None);

        // Assert
        capturedQuery.Should().NotBeNull();
        capturedOwnerId.Should().BeNull();
        capturedQuery!.SearchTerm.Should().Be("melati");
        capturedQuery.PageNumber.Should().Be(2);
    }

    [Test]
    public async Task GetAllReviewsAsync_KostOwnerCaller_ScopesQueryToOwnedKosts()
    {
        // Arrange
        ReviewQueryDto? capturedQuery = null;
        Guid? capturedOwnerId = null;
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.KostOwner))).Returns(true);
        _currentUserServiceMock.Setup(service => service.UserId).Returns(OwnerId);
        _reviewServiceMock
            .Setup(service => service.GetReviewsAsync(
                It.IsAny<ReviewQueryDto>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<ReviewQueryDto, Guid?, CancellationToken>((query, ownerId, _) =>
            {
                capturedQuery = query;
                capturedOwnerId = ownerId;
            })
            .ReturnsAsync(ServiceResult<PagedResult<ReviewDto>>.Success(CreatePage()));

        // Act
        await _controller.GetAllReviewsAsync(
            new ReviewQueryDto { Rating = 4, MaxRating = 5, PageNumber = 1 },
            CancellationToken.None);

        // Assert
        capturedQuery.Should().NotBeNull();
        capturedOwnerId.Should().Be(OwnerId);
        capturedQuery!.Rating.Should().Be(4);
        capturedQuery.MaxRating.Should().Be(5);
    }

    [Test]
    public async Task GetReviewsByKostIdAsync_ReviewsExist_ReturnsOkWithPage()
    {
        // Arrange
        var page = CreatePublicPage();
        _reviewServiceMock
            .Setup(service => service.GetKostReviewsAsync(
                It.IsAny<Guid>(),
                It.IsAny<KostReviewQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<PublicReviewDto>>.Success(page));

        // Act
        var result = await _controller.GetReviewsByKostIdAsync(
            Guid.NewGuid(),
            new KostReviewQueryDto(),
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(page);
    }

    [Test]
    public async Task GetReviewsByKostIdAsync_KostNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _reviewServiceMock
            .Setup(service => service.GetKostReviewsAsync(
                kostId,
                It.IsAny<KostReviewQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<PublicReviewDto>>.Failure(
                $"Kost with id '{kostId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.GetReviewsByKostIdAsync(
            kostId,
            new KostReviewQueryDto(),
            CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Contain(kostId.ToString());
    }

    [Test]
    public async Task DeleteReviewAsync_ReviewExists_ReturnsNoContent()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.UserId).Returns(OwnerId);
        _reviewServiceMock
            .Setup(service => service.DeleteReviewAsync(
                reviewId,
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        var result = await _controller.DeleteReviewAsync(reviewId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Test]
    public async Task DeleteReviewAsync_ReviewNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.UserId).Returns(OwnerId);
        _reviewServiceMock
            .Setup(service => service.DeleteReviewAsync(
                reviewId,
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                $"Review with id '{reviewId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.DeleteReviewAsync(reviewId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Contain(reviewId.ToString());
    }

    [Test]
    public void ReviewsController_RouteIsSet_ServesApiReviews()
    {
        // Arrange
        var routeAttribute = typeof(ReviewsController)
            .GetCustomAttributes(typeof(RouteAttribute), true)
            .Cast<RouteAttribute>()
            .SingleOrDefault();

        // Act
        var route = routeAttribute?.Template;

        // Assert
        route.Should().Be("api/[controller]");
    }

    [Test]
    public void GetAllReviewsAsync_ActionIsDecorated_RestrictsRolesToReviewReaders()
    {
        // Arrange
        var action = typeof(ReviewsController)
            .GetMethod(nameof(ReviewsController.GetAllReviewsAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("KostOwner,HumanResources,Admin");
    }

    [Test]
    public void GetReviewsByKostIdAsync_ActionIsDecorated_AllowsAnonymousAccess()
    {
        // Arrange
        var action = typeof(ReviewsController)
            .GetMethod(nameof(ReviewsController.GetReviewsByKostIdAsync));

        // Act
        var allowAnonymousAttribute = action?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);
        var httpGetAttribute = action?
            .GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
        httpGetAttribute!.Template.Should().Be("kost/{kostId:guid}");
    }

    [Test]
    public async Task DeleteReviewAsync_UserCaller_PassesTheCallerIdToTheService()
    {
        // Arrange
        Guid? capturedCallerId = null;
        _currentUserServiceMock.Setup(service => service.UserId).Returns(OwnerId);
        _reviewServiceMock
            .Setup(service => service.DeleteReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, Guid?, CancellationToken>((_, callerId, _) => capturedCallerId = callerId)
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        var result = await _controller.DeleteReviewAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        capturedCallerId.Should().Be(OwnerId);
    }

    [Test]
    public async Task DeleteReviewAsync_StaffCaller_DoesNotScopeTheDeletionToTheCaller()
    {
        // Arrange
        Guid? capturedCallerId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.Admin))).Returns(true);
        _currentUserServiceMock.Setup(service => service.UserId).Returns(OwnerId);
        _reviewServiceMock
            .Setup(service => service.DeleteReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, Guid?, CancellationToken>((_, callerId, _) => capturedCallerId = callerId)
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        await _controller.DeleteReviewAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        capturedCallerId.Should().BeNull();
    }

    [Test]
    public async Task DeleteReviewAsync_NonStaffCallerWithoutUserId_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserServiceMock.Setup(service => service.UserId).Returns((Guid?)null);

        // Act
        var result = await _controller.DeleteReviewAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorizedResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required to delete a review.");

        _reviewServiceMock.Verify(
            service => service.DeleteReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public void DeleteReviewAsync_ActionIsDecorated_AllowsReviewAuthorsAndManagement()
    {
        // Arrange
        var action = typeof(ReviewsController)
            .GetMethod(nameof(ReviewsController.DeleteReviewAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        var httpDeleteAttribute = action?
            .GetCustomAttributes(typeof(HttpDeleteAttribute), true)
            .Cast<HttpDeleteAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("User,HumanResources,Admin");
        httpDeleteAttribute!.Template.Should().Be("{id:guid}");
    }

    [Test]
    public async Task CreateReviewAsync_ServiceSucceeds_ReturnsCreatedWithReview()
    {
        // Arrange
        var review = new ReviewDto
        {
            Id = Guid.NewGuid(),
            KostId = Guid.NewGuid(),
            Rating = 5,
            Comment = "Kamar bersih dan tenang."
        };
        _reviewServiceMock
            .Setup(service => service.CreateReviewAsync(
                It.IsAny<CreateReviewRequestDto>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<string?>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(review));

        // Act
        var result = await _controller.CreateReviewAsync(
            new CreateReviewRequestDto { KostId = review.KostId, Rating = 5 },
            CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Value.Should().BeSameAs(review);
        createdResult.Location.Should().Be($"/api/reviews/kost/{review.KostId}");
    }

    [Test]
    public async Task CreateReviewAsync_InvalidRequest_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _reviewServiceMock
            .Setup(service => service.CreateReviewAsync(
                It.IsAny<CreateReviewRequestDto>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<string?>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Failure("Validation failed.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.CreateReviewAsync(
            new CreateReviewRequestDto(),
            CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task CreateReviewAsync_KostNotFound_ReturnsNotFound()
    {
        // Arrange
        _reviewServiceMock
            .Setup(service => service.CreateReviewAsync(
                It.IsAny<CreateReviewRequestDto>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<string?>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Failure("Kost was not found.", ServiceErrorType.NotFound));

        // Act
        var result = await _controller.CreateReviewAsync(
            new CreateReviewRequestDto { KostId = Guid.NewGuid(), Rating = 5 },
            CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }

    [Test]
    public void CreateReviewAsync_ActionIsDecorated_AllowsReviewAuthorsOnly()
    {
        // Arrange
        var action = typeof(ReviewsController)
            .GetMethod(nameof(ReviewsController.CreateReviewAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        var httpPostAttribute = action?
            .GetCustomAttributes(typeof(HttpPostAttribute), true)
            .Cast<HttpPostAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("User,HumanResources,Admin");
        httpPostAttribute.Should().NotBeNull();
        httpPostAttribute!.Template.Should().BeNull();
    }

    [Test]
    public async Task CreateReviewAsync_IdempotencyKeyProvided_ForwardsKeyToService()
    {
        // Arrange
        string? forwardedKey = null;
        _reviewServiceMock
            .Setup(service => service.CreateReviewAsync(
                It.IsAny<CreateReviewRequestDto>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<string?>()))
            .Callback<CreateReviewRequestDto, CancellationToken, string?>(
                (_, _, key) => forwardedKey = key)
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(new ReviewDto()));

        // Act
        await _controller.CreateReviewAsync(
            new CreateReviewRequestDto { KostId = Guid.NewGuid(), Rating = 5 },
            CancellationToken.None,
            "submit-42");

        // Assert
        forwardedKey.Should().Be("submit-42");
    }


    [Test]
    public async Task UpdateReviewAsync_ServiceSucceeds_ReturnsOkWithReview()
    {
        // Arrange
        var updatedAt = new DateTime(2026, 11, 20, 8, 30, 0, DateTimeKind.Utc);
        var review = new ReviewDto
        {
            Id = Guid.NewGuid(),
            Rating = 4,
            Comment = "Kamar bersih.",
            UpdatedAt = updatedAt
        };
        _reviewServiceMock
            .Setup(service => service.UpdateReviewAsync(
                review.Id,
                It.IsAny<UpdateReviewRequestDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(review));

        // Act
        var result = await _controller.UpdateReviewAsync(
            review.Id,
            new UpdateReviewRequestDto { Rating = 4 },
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(review);
        okResult.Value.Should().BeOfType<ReviewDto>()
            .Which.UpdatedAt.Should().Be(updatedAt);
    }

    [Test]
    public async Task UpdateReviewAsync_NotAuthor_ReturnsForbidden()
    {
        // Arrange
        _reviewServiceMock
            .Setup(service => service.UpdateReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<UpdateReviewRequestDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Failure(
                "Only the author can edit this review.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.UpdateReviewAsync(
            Guid.NewGuid(),
            new UpdateReviewRequestDto { Rating = 4 },
            CancellationToken.None);

        // Assert
        var forbiddenResult = result.Should().BeOfType<ObjectResult>().Subject;
        forbiddenResult.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
    }

    [Test]
    public void UpdateReviewAsync_ActionIsDecorated_AllowsReviewAuthorsOnly()
    {
        // Arrange
        var action = typeof(ReviewsController)
            .GetMethod(nameof(ReviewsController.UpdateReviewAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        var httpPutAttribute = action?
            .GetCustomAttributes(typeof(HttpPutAttribute), true)
            .Cast<HttpPutAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("User,HumanResources,Admin");
        httpPutAttribute.Should().NotBeNull();
        httpPutAttribute!.Template.Should().Be("{id:guid}");
    }

    [Test]
    public async Task GetReviewByIdAsync_ServiceSucceeds_ReturnsOkWithReview()
    {
        // Arrange
        var review = new ReviewDto { Id = Guid.NewGuid(), KostId = Guid.NewGuid(), Rating = 5 };
        _reviewServiceMock
            .Setup(service => service.GetReviewAsync(
                review.Id,
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(review));

        // Act
        var result = await _controller.GetReviewByIdAsync(review.Id, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(review);
    }

    [Test]
    public async Task GetReviewByIdAsync_ReviewMissing_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        _reviewServiceMock
            .Setup(service => service.GetReviewAsync(
                reviewId,
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ReviewDto>.Failure(
                $"Review with id '{reviewId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.GetReviewByIdAsync(reviewId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Contain(reviewId.ToString());
    }

    [Test]
    public async Task GetReviewByIdAsync_StaffCaller_DoesNotScopeQueryToAnOwner()
    {
        // Arrange
        Guid? capturedOwnerId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.Admin))).Returns(true);
        _reviewServiceMock
            .Setup(service => service.GetReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, Guid?, CancellationToken>((_, ownerId, _) => capturedOwnerId = ownerId)
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(new ReviewDto()));

        // Act
        await _controller.GetReviewByIdAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        capturedOwnerId.Should().BeNull();
    }

    [Test]
    public async Task GetReviewByIdAsync_KostOwnerCaller_ScopesQueryToOwnedKosts()
    {
        // Arrange
        Guid? capturedOwnerId = null;
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.KostOwner))).Returns(true);
        _currentUserServiceMock.Setup(service => service.UserId).Returns(OwnerId);
        _reviewServiceMock
            .Setup(service => service.GetReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, Guid?, CancellationToken>((_, ownerId, _) => capturedOwnerId = ownerId)
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(new ReviewDto()));

        // Act
        await _controller.GetReviewByIdAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        capturedOwnerId.Should().Be(OwnerId);
    }

    [Test]
    public async Task GetReviewByIdAsync_UserCaller_ScopesQueryToTheCaller()
    {
        // Arrange
        Guid? capturedCallerId = null;
        var callerId = Guid.NewGuid();
        _currentUserServiceMock.Setup(service => service.IsInRole(nameof(UserRole.User))).Returns(true);
        _currentUserServiceMock.Setup(service => service.UserId).Returns(callerId);
        _reviewServiceMock
            .Setup(service => service.GetReviewAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, Guid?, CancellationToken>((_, id, _) => capturedCallerId = id)
            .ReturnsAsync(ServiceResult<ReviewDto>.Success(new ReviewDto()));

        // Act
        await _controller.GetReviewByIdAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        capturedCallerId.Should().Be(callerId);
    }

    [Test]
    public void GetReviewByIdAsync_ActionIsDecorated_RestrictsRolesToReviewReaders()
    {
        // Arrange
        var action = typeof(ReviewsController)
            .GetMethod(nameof(ReviewsController.GetReviewByIdAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        var httpGetAttribute = action?
            .GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("User,KostOwner,HumanResources,Admin");
        httpGetAttribute!.Template.Should().Be("{id:guid}");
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
                    KostId = Guid.NewGuid(),
                    KostName = "Kost Melati Salatiga",
                    UserId = Guid.NewGuid(),
                    UserName = "Normal User Demo",
                    UserEmail = "user@kostfinder.com",
                    Rating = 5,
                    CleanlinessRating = 5,
                    SafetyRating = 4,
                    Comment = "Kamar bersih, air panas lancar.",
                    CreatedAt = new DateTime(2026, 11, 13, 2, 59, 31, DateTimeKind.Utc)
                }
            ],
            PageNumber = 1,
            PageSize = 5,
            TotalCount = 1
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
                    CleanlinessRating = 5,
                    SafetyRating = 4,
                    Comment = "Kamar bersih, air panas lancar.",
                    CreatedAt = new DateTime(2026, 11, 13, 2, 59, 31, DateTimeKind.Utc)
                }
            ],
            PageNumber = 1,
            PageSize = 5,
            TotalCount = 1
        };
    }
}
