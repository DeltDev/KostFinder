using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class KostsControllerTests
{
    private Mock<IKostService> _kostServiceMock = null!;
    private KostsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _kostServiceMock = new Mock<IKostService>();
        _controller = new KostsController(_kostServiceMock.Object);
    }

    [Test]
    public async Task GetAll_ValidQuery_ReturnsOkWithPagedResult()
    {
        // Arrange
        var query = new KostFilterQueryDto { SearchTerm = "Mawar", PageNumber = 1, PageSize = 10 };
        var pagedResult = new PagedResult<KostSummaryDto>
        {
            Items = [new KostSummaryDto { Id = Guid.NewGuid(), Name = "Kost Mawar" }],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1
        };

        _kostServiceMock
            .Setup(s => s.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<KostSummaryDto>>.Success(pagedResult));

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(pagedResult);
    }

    [Test]
    public async Task GetAll_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var query = new KostFilterQueryDto { PageNumber = 0 };
        _kostServiceMock
            .Setup(s => s.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<KostSummaryDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                ["Page number must be at least 1."]));

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task GetAll_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var query = new KostFilterQueryDto();
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<KostSummaryDto>>.Success(new PagedResult<KostSummaryDto>()));

        // Act
        await _controller.GetAll(query, token);

        // Assert
        _kostServiceMock.Verify(
            s => s.GetAllAsync(query, token),
            Times.Once);
    }

    [Test]
    public void GetAll_ActionIsDecorated_AllowsAnonymousAccess()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.GetAll));

        // Act
        var allowAnonymousAttribute = method?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        method.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public async Task GetFeatured_ServiceSuccess_ReturnsOkWithFeaturedKostsResponseDto()
    {
        // Arrange
        var response = new FeaturedKostsResponseDto
        {
            Offices =
            [
                new FeaturedOfficeGroupDto
                {
                    OfficeId = Guid.NewGuid(),
                    OfficeName = "PT. Formulatrix Indonesia Salatiga",
                    City = "Salatiga",
                    Kosts =
                    [
                        new FeaturedKostDto
                        {
                            Id = Guid.NewGuid(),
                            Name = "Kost Mawar",
                            Address = "Jl. Soekarno Hatta No.121",
                            DistanceToOfficeMeters = 450,
                            BasePriceMonthly = 1_500_000m,
                            AvailableRooms = 2,
                            Facilities = ["Wi-Fi"],
                            ContactNumber = "6281234567890"
                        }
                    ]
                }
            ]
        };

        _kostServiceMock
            .Setup(s => s.GetFeaturedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<FeaturedKostsResponseDto>.Success(response));

        // Act
        var result = await _controller.GetFeatured(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(response);
    }

    [Test]
    public async Task GetFeatured_ServiceFailure_ReturnsMappedErrorResult()
    {
        // Arrange
        _kostServiceMock
            .Setup(s => s.GetFeaturedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<FeaturedKostsResponseDto>.Failure(
                "Failed to load featured kosts.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetFeatured(CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Failed to load featured kosts.");
    }

    [Test]
    public async Task GetFeatured_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.GetFeaturedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<FeaturedKostsResponseDto>.Success(
                new FeaturedKostsResponseDto()));

        // Act
        await _controller.GetFeatured(token);

        // Assert
        _kostServiceMock.Verify(
            s => s.GetFeaturedAsync(token),
            Times.Once);
    }

    [Test]
    public void GetFeatured_ActionIsDecorated_AllowsAnonymousAccessOnFeaturedRoute()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.GetFeatured));

        // Act
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();
        var allowAnonymousAttribute = method?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("featured");
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public async Task GetById_ExistingKost_ReturnsOkWithKostDetailResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var responseDto = new KostDetailResponseDto { Id = kostId, Name = "Kost Mawar" };

        _kostServiceMock
            .Setup(s => s.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(responseDto));

        // Act
        var result = await _controller.GetById(kostId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task GetById_EmptyGuid_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _kostServiceMock
            .Setup(s => s.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetById(Guid.Empty, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost ID is required.");
    }

    [Test]
    public async Task GetById_NonExistentOrInaccessibleKost_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                $"Kost property '{kostId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.GetById(kostId, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be($"Kost property '{kostId}' was not found.");
    }

    [Test]
    public async Task GetById_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(new KostDetailResponseDto { Id = kostId }));

        // Act
        await _controller.GetById(kostId, token);

        // Assert
        _kostServiceMock.Verify(
            s => s.GetByIdAsync(kostId, token),
            Times.Once);
    }

    [Test]
    public void GetById_ActionIsDecorated_AllowsAnonymousAccess()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.GetById));

        // Act
        var allowAnonymousAttribute = method?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        method.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public async Task Create_ValidRequest_ReturnsCreatedWithKostDetailResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new CreateKostRequestDto { Name = "Kost Mawar" };
        var responseDto = new KostDetailResponseDto { Id = kostId, Name = "Kost Mawar" };

        _kostServiceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(responseDto, "Kost property created successfully."));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Location.Should().Be($"/api/kosts/{kostId}");
        createdResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task Create_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var request = new CreateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                ["Kost name is required."]));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task Create_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var request = new CreateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task Create_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var request = new CreateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Create_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var request = new CreateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Owner not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Owner not found.");
    }

    [Test]
    public void Create_ActionAuthorizationAttribute_AllowsKostOwnerHumanResourcesAndAdmin()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.Create));

        // Act
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task Update_ValidRequest_ReturnsOkWithKostDetailResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRequestDto { Name = "Kost Mawar Updated" };
        var responseDto = new KostDetailResponseDto { Id = kostId, Name = "Kost Mawar Updated" };

        _kostServiceMock
            .Setup(s => s.UpdateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(responseDto, "Kost property updated successfully."));

        // Act
        var result = await _controller.Update(kostId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task Update_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.UpdateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                ["Kost name is required."]));

        // Act
        var result = await _controller.Update(kostId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task Update_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.UpdateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Update(kostId, request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task Update_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.UpdateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Update(kostId, request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Update_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRequestDto();
        _kostServiceMock
            .Setup(s => s.UpdateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Kost not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Update(kostId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost not found.");
    }

    [Test]
    public async Task Update_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRequestDto();
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.UpdateAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(new KostDetailResponseDto { Id = kostId }));

        // Act
        await _controller.Update(kostId, request, token);

        // Assert
        _kostServiceMock.Verify(
            s => s.UpdateAsync(kostId, request, token),
            Times.Once);
    }

    [Test]
    public void Update_ActionAuthorizationAttribute_AllowsKostOwnerHumanResourcesAndAdmin()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.Update));

        // Act
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task UpdateStatus_ValidRequest_ReturnsOkWithKostDetailResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };
        var responseDto = new KostDetailResponseDto { Id = kostId, Status = PublicationStatus.Public };

        _kostServiceMock
            .Setup(s => s.UpdateStatusAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(
                responseDto,
                "Kost property status updated successfully."));

        // Act
        var result = await _controller.UpdateStatus(kostId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task UpdateStatus_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };
        _kostServiceMock
            .Setup(s => s.UpdateStatusAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Cannot publish a kost property without at least one room.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.UpdateStatus(kostId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Cannot publish a kost property without at least one room.");
    }

    [Test]
    public async Task UpdateStatus_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };
        _kostServiceMock
            .Setup(s => s.UpdateStatusAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.UpdateStatus(kostId, request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task UpdateStatus_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };
        _kostServiceMock
            .Setup(s => s.UpdateStatusAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.UpdateStatus(kostId, request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task UpdateStatus_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };
        _kostServiceMock
            .Setup(s => s.UpdateStatusAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Kost not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.UpdateStatus(kostId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost not found.");
    }

    [Test]
    public async Task UpdateStatus_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Private };
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.UpdateStatusAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(new KostDetailResponseDto { Id = kostId }));

        // Act
        await _controller.UpdateStatus(kostId, request, token);

        // Assert
        _kostServiceMock.Verify(
            s => s.UpdateStatusAsync(kostId, request, token),
            Times.Once);
    }

    [Test]
    public void UpdateStatus_HttpPatchAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.UpdateStatus));

        // Act
        var httpPatchAttribute = method?.GetCustomAttributes(typeof(HttpPatchAttribute), true)
            .Cast<HttpPatchAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpPatchAttribute.Should().NotBeNull();
        httpPatchAttribute!.Template.Should().Be("{id:guid}/status");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task AssignOwner_ValidRequest_ReturnsOkWithKostOwnerAssignmentResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var updatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var request = new AssignKostOwnerRequestDto(ownerId);
        var responseDto = new KostOwnerAssignmentResponseDto(
            kostId,
            ownerId,
            "Budi Owner",
            updatedAt);

        _kostServiceMock
            .Setup(s => s.AssignOwnerAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                ServiceResult<KostOwnerAssignmentResponseDto>.Success(
                    responseDto,
                    "Kost owner assigned successfully."));

        // Act
        var result = await _controller.AssignOwner(kostId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task AssignOwner_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new AssignKostOwnerRequestDto(Guid.Empty);
        _kostServiceMock
            .Setup(s => s.AssignOwnerAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                ["Owner ID must not be an empty GUID."]));

        // Act
        var result = await _controller.AssignOwner(kostId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task AssignOwner_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new AssignKostOwnerRequestDto(Guid.NewGuid());
        _kostServiceMock
            .Setup(s => s.AssignOwnerAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostOwnerAssignmentResponseDto>.Failure(
                "Kost not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.AssignOwner(kostId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost not found.");
    }

    [Test]
    public void AssignOwner_HttpPatchAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.AssignOwner));

        // Act
        var httpPatchAttribute = method?.GetCustomAttributes(typeof(HttpPatchAttribute), true)
            .Cast<HttpPatchAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpPatchAttribute.Should().NotBeNull();
        httpPatchAttribute!.Template.Should().Be("{id:guid}/owner");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task Delete_ValidRequest_ReturnsNoContent()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.DeleteAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "Kost property deleted successfully."));

        // Act
        var result = await _controller.Delete(kostId, CancellationToken.None);

        // Assert
        var noContent = result.Should().BeOfType<NoContentResult>().Subject;
        noContent.StatusCode.Should().Be(StatusCodes.Status204NoContent);
    }

    [Test]
    public async Task Delete_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _kostServiceMock
            .Setup(s => s.DeleteAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Kost ID is required.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.Delete(Guid.Empty, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost ID is required.");
    }

    [Test]
    public async Task Delete_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.DeleteAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.Delete(kostId, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task Delete_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.DeleteAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Delete(kostId, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task Delete_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.DeleteAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Kost not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Delete(kostId, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost not found.");
    }

    [Test]
    public async Task Delete_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.DeleteAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        await _controller.Delete(kostId, token);

        // Assert
        _kostServiceMock.Verify(
            s => s.DeleteAsync(kostId, token),
            Times.Once);
    }

    [Test]
    public void Delete_HttpDeleteAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.Delete));

        // Act
        var httpDeleteAttribute = method?.GetCustomAttributes(typeof(HttpDeleteAttribute), true)
            .Cast<HttpDeleteAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpDeleteAttribute.Should().NotBeNull();
        httpDeleteAttribute!.Template.Should().Be("{id:guid}");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task Restore_Success_ReturnsOkWithDetailDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var detailDto = new KostDetailResponseDto { Id = kostId, Name = "Kost Mawar" };
        _kostServiceMock
            .Setup(s => s.RestoreAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Success(detailDto, "Kost property restored successfully."));

        // Act
        var result = await _controller.Restore(kostId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(detailDto);
    }

    [Test]
    public async Task Restore_ServiceFailsNotFound_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.RestoreAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Kost property not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Restore(kostId, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost property not found.");
    }

    [Test]
    public async Task Restore_ServiceFailsConflict_ReturnsConflict()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.RestoreAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "Kost property is not deleted.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.Restore(kostId, CancellationToken.None);

        // Assert
        var conflict = result.Should().BeOfType<ObjectResult>().Subject;
        conflict.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflict.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost property is not deleted.");
    }

    [Test]
    public async Task Restore_ServiceFailsForbidden_ReturnsForbidden()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostServiceMock
            .Setup(s => s.RestoreAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostDetailResponseDto>.Failure(
                "You do not have permission to restore this kost property.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Restore(kostId, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("You do not have permission to restore this kost property.");
    }

    [Test]
    public void Restore_HttpPostAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.Restore));

        // Act
        var httpPostAttribute = method?.GetCustomAttributes(typeof(HttpPostAttribute), true)
            .Cast<HttpPostAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpPostAttribute.Should().NotBeNull();
        httpPostAttribute!.Template.Should().Be("{id:guid}/restore");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }

    [Test]
    public async Task GetManaged_ValidQuery_ReturnsOkWithPagedResult()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(SearchTerm: "Mawar", PageNumber: 1, PageSize: 10);
        var pagedResult = new PagedResult<ManagedKostItemDto>
        {
            Items =
            [
                new ManagedKostItemDto(
                    Guid.NewGuid(),
                    "Kost Mawar",
                    KostType.Female,
                    "Jl. Mawar",
                    -7.485552m,
                    110.218137m,
                    1000000m,
                    "/images/kosts/thumb.webp",
                    4,
                    2,
                    PublicationStatus.Private,
                    null,
                    null,
                    null,
                    string.Empty,
                    null,
                    DateTime.UtcNow,
                    null,
                    false
                )
            ],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1
        };

        _kostServiceMock
            .Setup(s => s.GetManagedAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<ManagedKostItemDto>>.Success(pagedResult));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(pagedResult);
    }

    [Test]
    public async Task GetManaged_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(PageNumber: 0);
        _kostServiceMock
            .Setup(s => s.GetManagedAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<ManagedKostItemDto>>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                ["Page number must be at least 1."]
            ));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task GetManaged_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto();
        _kostServiceMock
            .Setup(s => s.GetManagedAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<ManagedKostItemDto>>.Failure(
                "You do not have permission to view managed kost properties.",
                ServiceErrorType.Forbidden
            ));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("You do not have permission to view managed kost properties.");
    }

    [Test]
    public void GetManaged_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.GetManaged));

        // Act
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("manage");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
        );
    }

    [Test]
    public async Task GetManageSummary_ServiceSuccess_ReturnsOkWithSummaryDto()
    {
        // Arrange
        var expectedSummary = new ManageKostSummaryDto(
            TotalKosts: 5,
            PublicCount: 3,
            PrivateCount: 2,
            UnassignedCount: 2,
            TotalRooms: 10,
            AvailableRooms: 4
        );

        _kostServiceMock
            .Setup(s => s.GetManageSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ManageKostSummaryDto>.Success(expectedSummary));

        // Act
        var result = await _controller.GetManageSummary(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(expectedSummary);
    }

    [Test]
    public async Task GetManageSummary_ServiceFailure_ReturnsMappedErrorResult()
    {
        // Arrange
        _kostServiceMock
            .Setup(s => s.GetManageSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ManageKostSummaryDto>.Failure(
                "You do not have permission to view manage summary.",
                ServiceErrorType.Forbidden
            ));

        // Act
        var result = await _controller.GetManageSummary(CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("You do not have permission to view manage summary.");
    }

    [Test]
    public void GetManageSummary_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.GetManageSummary));

        // Act
        var httpGetAttribute = method?.GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("manage/summary");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)},{nameof(UserRole.KostOwner)}"
        );
    }

    [Test]
    public async Task UpdateHrRecommendation_ValidRequest_ReturnsOkWithKostRecommendationResponseDto()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };
        var responseDto = new KostRecommendationResponseDto
        {
            Id = kostId,
            IsRecommended = true,
            UpdatedByUserId = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow
        };

        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Success(
                responseDto,
                "Kost property recommendation updated successfully."));

        // Act
        var result = await _controller.UpdateHrRecommendation(kostId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeEquivalentTo(responseDto);
    }

    [Test]
    public async Task UpdateHrRecommendation_ValidationFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = null };
        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.UpdateHrRecommendation(kostId, request, CancellationToken.None);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task UpdateHrRecommendation_UnauthorizedFailure_ReturnsUnauthorizedWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };
        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Failure(
                "Authentication is required.",
                ServiceErrorType.Unauthorized));

        // Act
        var result = await _controller.UpdateHrRecommendation(kostId, request, CancellationToken.None);

        // Assert
        var unauthorized = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorized.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Authentication is required.");
    }

    [Test]
    public async Task UpdateHrRecommendation_ForbiddenFailure_Returns403WithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };
        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Failure(
                "Forbidden.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.UpdateHrRecommendation(kostId, request, CancellationToken.None);

        // Assert
        var forbidden = result.Should().BeOfType<ObjectResult>().Subject;
        forbidden.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        forbidden.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Forbidden.");
    }

    [Test]
    public async Task UpdateHrRecommendation_NotFoundFailure_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };
        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Failure(
                "Kost not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.UpdateHrRecommendation(kostId, request, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost not found.");
    }

    [Test]
    public async Task UpdateHrRecommendation_ConflictFailure_Returns409WithErrorResponse()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };
        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(kostId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Failure(
                "Kost property was modified by another user.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.UpdateHrRecommendation(kostId, request, CancellationToken.None);

        // Assert
        var conflict = result.Should().BeOfType<ObjectResult>().Subject;
        conflict.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflict.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Kost property was modified by another user.");
    }

    [Test]
    public async Task UpdateHrRecommendation_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = false };
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        _kostServiceMock
            .Setup(s => s.UpdateHrRecommendationAsync(
                kostId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<KostRecommendationResponseDto>.Success(
                new KostRecommendationResponseDto { Id = kostId }));

        // Act
        await _controller.UpdateHrRecommendation(kostId, request, token);

        // Assert
        _kostServiceMock.Verify(
            s => s.UpdateHrRecommendationAsync(kostId, request, token),
            Times.Once);
    }

    [Test]
    public void UpdateHrRecommendation_HttpPatchAndAuthorizeAttributes_RestrictToStaffRoles()
    {
        // Arrange
        var method = typeof(KostsController).GetMethod(nameof(KostsController.UpdateHrRecommendation));

        // Act
        var httpPatchAttribute = method?.GetCustomAttributes(typeof(HttpPatchAttribute), true)
            .Cast<HttpPatchAttribute>()
            .SingleOrDefault();
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        httpPatchAttribute.Should().NotBeNull();
        httpPatchAttribute!.Template.Should().Be("{id:guid}/recommendation");
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(
            $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}");
    }
}
