using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class FacilityControllerTests
{
    private Mock<IFacilityService> _facilityServiceMock = null!;
    private Mock<IValidator<CreateFacilityDto>> _createFacilityValidatorMock = null!;
    private Mock<IValidator<UpdateFacilityDto>> _updateFacilityValidatorMock = null!;
    private FacilityController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _facilityServiceMock = new Mock<IFacilityService>();
        _createFacilityValidatorMock = new Mock<IValidator<CreateFacilityDto>>();
        _updateFacilityValidatorMock = new Mock<IValidator<UpdateFacilityDto>>();
        _updateFacilityValidatorMock
            .Setup(validator => validator.ValidateAsync(
                It.IsAny<UpdateFacilityDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _createFacilityValidatorMock
            .Setup(validator => validator.ValidateAsync(
                It.IsAny<CreateFacilityDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _controller = new FacilityController(
            _facilityServiceMock.Object,
            _createFacilityValidatorMock.Object,
            _updateFacilityValidatorMock.Object);
    }

    [Test]
    public async Task GetAllWithoutPaginationAsync_ServiceSucceeds_ReturnsOkWithFacilitiesList()
    {
        // Arrange
        IReadOnlyList<FacilityDto> facilities =
        [
            new FacilityDto { Id = 1, Name = "AC", IconName = "air-vent", FacilityCategory = "Room" },
            new FacilityDto { Id = 2, Name = "Wi-Fi", IconName = "wifi", FacilityCategory = "Shared" }
        ];

        _facilityServiceMock
            .Setup(service => service.GetAllFacilitiesAsync(
                It.Is<IReadOnlyList<FacilityCategory>>(c => c.Count == 2),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityDto>>.Success(facilities));

        // Act
        var result = await _controller.GetAllWithoutPaginationAsync([FacilityCategory.Room, FacilityCategory.Shared], CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(facilities);
    }

    [Test]
    public async Task GetAllWithoutPaginationAsync_NoCategoriesProvided_CallsServiceWithNullCategories()
    {
        // Arrange
        IReadOnlyList<FacilityDto> facilities = [];

        _facilityServiceMock
            .Setup(service => service.GetAllFacilitiesAsync(
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityDto>>.Success(facilities));

        // Act
        var result = await _controller.GetAllWithoutPaginationAsync(null, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(facilities);
    }

    [Test]
    public async Task GetAllWithoutPaginationAsync_EmptyCategoriesList_CallsServiceWithNullCategories()
    {
        // Arrange
        IReadOnlyList<FacilityDto> facilities = [];

        _facilityServiceMock
            .Setup(service => service.GetAllFacilitiesAsync(
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityDto>>.Success(facilities));

        // Act
        var result = await _controller.GetAllWithoutPaginationAsync([], CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(facilities);
    }

    [Test]
    public async Task GetAllWithoutPaginationAsync_ServiceFails_ReturnsBadRequest()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.GetAllFacilitiesAsync(
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<FacilityDto>>.Failure("Database error", ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetAllWithoutPaginationAsync(null, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Test]
    public async Task GetAllFacilitiesAsync_ServiceSucceeds_ReturnsOkWithPage()
    {
        // Arrange
        var page = CreatePage();
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<FacilityDto>>.Success(page));

        // Act
        var result = await _controller.GetAllFacilitiesAsync(new FacilityQueryDto(), CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(page);
    }

    [Test]
    public async Task GetAllFacilitiesAsync_NoFacilitiesMatch_ReturnsOkWithEmptyItems()
    {
        // Arrange
        var page = new PagedResult<FacilityDto> { PageNumber = 1, PageSize = 5, TotalCount = 0 };
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<FacilityDto>>.Success(page));

        // Act
        var result = await _controller.GetAllFacilitiesAsync(
            new FacilityQueryDto { SearchTerm = "kolam" },
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeOfType<PagedResult<FacilityDto>>()
            .Which.Items.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllFacilitiesAsync_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<FacilityDto>>.Failure("Facilities unavailable.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetAllFacilitiesAsync(new FacilityQueryDto(), CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Facilities unavailable.");
    }

    [Test]
    public async Task GetAllFacilitiesAsync_QueryProvided_PassesQueryAndTokenToService()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var query = new FacilityQueryDto
        {
            SearchTerm = "ac",
            Category = FacilityCategory.Room,
            PageNumber = 2
        };

        _facilityServiceMock
            .Setup(service => service.GetFacilitiesAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<PagedResult<FacilityDto>>.Success(CreatePage()));

        // Act
        await _controller.GetAllFacilitiesAsync(query, cancellationTokenSource.Token);

        // Assert
        _facilityServiceMock.Verify(
            service => service.GetFacilitiesAsync(query, cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void GetAllFacilitiesAsync_ActionIsDecorated_AllowsAnonymousAccess()
    {
        // Arrange
        var action = typeof(FacilityController)
            .GetMethod(nameof(FacilityController.GetAllFacilitiesAsync));

        // Act
        var allowAnonymousAttribute = action?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        action.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public void FacilityController_RouteIsSet_ServesApiFacilities()
    {
        // Arrange
        var routeAttribute = typeof(FacilityController)
            .GetCustomAttributes(typeof(RouteAttribute), true)
            .Cast<RouteAttribute>()
            .SingleOrDefault();

        // Act
        var route = routeAttribute?.Template;

        // Assert
        route.Should().Be("api/facilities");
    }

    [Test]
    public async Task CreateFacilityAsync_ValidRequest_ReturnsCreatedWithFacilityAndLocation()
    {
        // Arrange
        var request = CreateFacilityRequest();
        var createdFacility = new CreateFacilityDtoResponse { Id = 21, Name = "Mesin Cuci", FacilityCategory = "Shared", IconName = "washing-machine" };

        _facilityServiceMock
            .Setup(service => service.CreateFacilityAsync(It.IsAny<CreateFacilityDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<CreateFacilityDtoResponse>.Success(createdFacility));

        // Act
        var result = await _controller.CreateFacilityAsync(request, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Location.Should().Be("/api/facilities/21");
        createdResult.Value.Should().BeSameAs(createdFacility);
    }

    [Test]
    public async Task CreateFacilityAsync_InvalidRequest_ReturnsValidationProblemWithoutCallingService()
    {
        // Arrange
        var request = CreateFacilityRequest();
        var validationResult = new ValidationResult(
            [new ValidationFailure(nameof(CreateFacilityDto.Name), "Facility name is required.")]);

        _createFacilityValidatorMock
            .Setup(validator => validator.ValidateAsync(It.IsAny<CreateFacilityDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(validationResult);

        // Act
        var result = await _controller.CreateFacilityAsync(request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ValidationProblemDetails>()
            .Which.Errors.Should().ContainKey(nameof(CreateFacilityDto.Name));

        _facilityServiceMock.Verify(
            service => service.CreateFacilityAsync(It.IsAny<CreateFacilityDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateFacilityAsync_DuplicateName_ReturnsConflict()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.CreateFacilityAsync(It.IsAny<CreateFacilityDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<CreateFacilityDtoResponse>.Failure(
                "A facility named 'AC' already exists.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.CreateFacilityAsync(CreateFacilityRequest(), CancellationToken.None);

        // Assert
        var conflictResult = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflictResult.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflictResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("A facility named 'AC' already exists.");
    }

    [Test]
    public async Task CreateFacilityAsync_ServiceFailsWithValidationError_ReturnsBadRequest()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.CreateFacilityAsync(It.IsAny<CreateFacilityDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<CreateFacilityDtoResponse>.Failure("Facility could not be saved.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.CreateFacilityAsync(CreateFacilityRequest(), CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Facility could not be saved.");
    }

    [Test]
    public async Task CreateFacilityAsync_CancellationTokenProvided_PassesTokenToValidatorAndService()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        _facilityServiceMock
            .Setup(service => service.CreateFacilityAsync(It.IsAny<CreateFacilityDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<CreateFacilityDtoResponse>.Success(new CreateFacilityDtoResponse { Id = 1 }));

        // Act
        await _controller.CreateFacilityAsync(CreateFacilityRequest(), cancellationTokenSource.Token);

        // Assert
        _facilityServiceMock.Verify(
            service => service.CreateFacilityAsync(
                It.IsAny<CreateFacilityDto>(),
                cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void CreateFacilityAsync_ActionIsDecorated_RestrictsRolesToManagement()
    {
        // Arrange
        var action = typeof(FacilityController)
            .GetMethod(nameof(FacilityController.CreateFacilityAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("HumanResources,Admin");
    }

    [Test]
    public void CreateFacilityAsync_ActionIsMapped_AcceptsJsonPost()
    {
        // Arrange
        var action = typeof(FacilityController)
            .GetMethod(nameof(FacilityController.CreateFacilityAsync));

        // Act
        var httpPostAttribute = action?
            .GetCustomAttributes(typeof(HttpPostAttribute), true)
            .Cast<HttpPostAttribute>()
            .SingleOrDefault();

        var consumesAttribute = action?
            .GetCustomAttributes(typeof(ConsumesAttribute), true)
            .Cast<ConsumesAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        httpPostAttribute.Should().NotBeNull();
        consumesAttribute.Should().NotBeNull();
        consumesAttribute!.ContentTypes.Should().Contain("application/json");
    }


    [Test]
    public async Task UpdateFacilityAsync_ValidRequest_ReturnsOkWithUpdatedFacility()
    {
        // Arrange
        var request = UpdateFacilityRequest();
        var updatedFacility = new UpdateFacilityDtoResponse
        {
            Id = 21,
            Name = "Mesin Cuci",
            FacilityCategory = "Shared",
            IconName = "washing-machine"
        };

        _facilityServiceMock
            .Setup(service => service.UpdateFacilityAsync(
                21,
                It.IsAny<UpdateFacilityDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<UpdateFacilityDtoResponse>.Success(updatedFacility));

        // Act
        var result = await _controller.UpdateFacilityAsync(21, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(updatedFacility);
    }

    [Test]
    public async Task UpdateFacilityAsync_FacilityNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.UpdateFacilityAsync(
                99,
                It.IsAny<UpdateFacilityDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<UpdateFacilityDtoResponse>.Failure(
                "Facility with id '99' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.UpdateFacilityAsync(99, UpdateFacilityRequest(), CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Contain("99");
    }

    [Test]
    public async Task UpdateFacilityAsync_InvalidRequest_ReturnsValidationProblemWithoutCallingService()
    {
        // Arrange
        var validationResult = new ValidationResult(
            [new ValidationFailure(nameof(UpdateFacilityDto.Name), "Facility name is required.")]);

        _updateFacilityValidatorMock
            .Setup(validator => validator.ValidateAsync(
                It.IsAny<UpdateFacilityDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(validationResult);

        // Act
        var result = await _controller.UpdateFacilityAsync(21, UpdateFacilityRequest(), CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ValidationProblemDetails>()
            .Which.Errors.Should().ContainKey(nameof(UpdateFacilityDto.Name));

        _facilityServiceMock.Verify(
            service => service.UpdateFacilityAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateFacilityDto>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateFacilityAsync_CancellationTokenProvided_PassesTokenToValidatorAndService()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        _facilityServiceMock
            .Setup(service => service.UpdateFacilityAsync(
                It.IsAny<int>(),
                It.IsAny<UpdateFacilityDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<UpdateFacilityDtoResponse>.Success(
                new UpdateFacilityDtoResponse { Id = 21 }));

        // Act
        await _controller.UpdateFacilityAsync(21, UpdateFacilityRequest(), cancellationTokenSource.Token);

        // Assert
        _updateFacilityValidatorMock.Verify(
            validator => validator.ValidateAsync(
                It.IsAny<UpdateFacilityDto>(),
                cancellationTokenSource.Token),
            Times.Once);
        _facilityServiceMock.Verify(
            service => service.UpdateFacilityAsync(
                21,
                It.IsAny<UpdateFacilityDto>(),
                cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public async Task DeleteFacilityAsync_FacilityExists_ReturnsNoContent()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.DeleteFacilityAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        var result = await _controller.DeleteFacilityAsync(21, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Test]
    public async Task DeleteFacilityAsync_FacilityNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.DeleteFacilityAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Facility with id '99' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.DeleteFacilityAsync(99, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Contain("99");
    }

    [Test]
    public async Task DeleteFacilityAsync_FacilityStillReferenced_ReturnsConflict()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.DeleteFacilityAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Facility with id '21' is still referenced.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.DeleteFacilityAsync(21, CancellationToken.None);

        // Assert
        var conflictResult = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflictResult.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflictResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Contain("still referenced");
    }

    [Test]
    public async Task DeleteFacilityAsync_ServiceFailsWithValidationError_ReturnsBadRequest()
    {
        // Arrange
        _facilityServiceMock
            .Setup(service => service.DeleteFacilityAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure("Facility could not be deleted.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.DeleteFacilityAsync(21, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Facility could not be deleted.");
    }

    [Test]
    public async Task DeleteFacilityAsync_CancellationTokenProvided_PassesTokenToService()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        _facilityServiceMock
            .Setup(service => service.DeleteFacilityAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        // Act
        await _controller.DeleteFacilityAsync(21, cancellationTokenSource.Token);

        // Assert
        _facilityServiceMock.Verify(
            service => service.DeleteFacilityAsync(21, cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void DeleteFacilityAsync_ActionIsDecorated_RestrictsRolesToManagement()
    {
        // Arrange
        var action = typeof(FacilityController)
            .GetMethod(nameof(FacilityController.DeleteFacilityAsync));

        // Act
        var authorizeAttribute = action?
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("HumanResources,Admin");
    }

    [Test]
    public void DeleteFacilityAsync_ActionIsMapped_AcceptsDeleteByRouteIdWithoutJsonBody()
    {
        // Arrange
        var action = typeof(FacilityController)
            .GetMethod(nameof(FacilityController.DeleteFacilityAsync));

        // Act
        var httpDeleteAttribute = action?
            .GetCustomAttributes(typeof(HttpDeleteAttribute), true)
            .Cast<HttpDeleteAttribute>()
            .SingleOrDefault();

        var consumesAttribute = action?
            .GetCustomAttributes(typeof(ConsumesAttribute), true)
            .Cast<ConsumesAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        httpDeleteAttribute.Should().NotBeNull();
        httpDeleteAttribute!.Template.Should().Be("{id:int}");
        consumesAttribute.Should().BeNull("a DELETE request has no body, so it must not require a JSON content type");
    }

    private static UpdateFacilityDto UpdateFacilityRequest()
    {
        return new UpdateFacilityDto
        {
            Name = "Mesin Cuci",
            IconName = "washing-machine",
            FacilityCategory = FacilityCategory.Shared
        };
    }
    private static CreateFacilityDto CreateFacilityRequest()
    {
        return new CreateFacilityDto
        {
            Name = "Mesin Cuci",
            IconName = "washing-machine",
            FacilityCategory = FacilityCategory.Shared
        };
    }

    private static PagedResult<FacilityDto> CreatePage()
    {
        return new PagedResult<FacilityDto>
        {
            Items =
            [
                new FacilityDto
                {
                    Id = 1,
                    Name = "AC",
                    IconName = "air-vent",
                    FacilityCategory = "Room"
                },
                new FacilityDto
                {
                    Id = 3,
                    Name = "Wi-Fi",
                    IconName = "wifi",
                    FacilityCategory = "Shared"
                }
            ],
            PageNumber = 1,
            PageSize = 5,
            TotalCount = 2
        };
    }
}
