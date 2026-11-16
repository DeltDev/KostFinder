using System.Reflection;
using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class OfficesControllerTests
{
    private Mock<IOfficeService> _officeServiceMock = null!;
    private OfficesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _officeServiceMock = new Mock<IOfficeService>();
        _controller = new OfficesController(_officeServiceMock.Object);
    }

    [Test]
    public void GetAll_DecoratedWithAllowAnonymousAttribute_AllowsAnonymousAccess()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.GetAll));

        // Act
        var allowAnonymousAttribute = method?.GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        method.Should().NotBeNull();
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public void GetManaged_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.GetManaged));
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
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public void GetSummary_HttpGetAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.GetSummary));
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
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public void Create_HttpPostAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.Create));
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public void Update_HttpPutAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.Update));
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public void Delete_HttpDeleteAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.Delete));
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public void Restore_HttpPostAndAuthorizeAttributes_MatchExpectedRouteAndRoles()
    {
        // Arrange
        var method = typeof(OfficesController).GetMethod(nameof(OfficesController.Restore));
        var authorizeAttribute = method?.GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        // Assert
        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public async Task GetAll_ServiceSucceeds_ReturnsOkWithActiveOffices()
    {
        // Arrange
        var offices = new List<OfficeResponseDto>
        {
            new(
                Guid.NewGuid(),
                "PT. Formulatrix Indonesia Salatiga",
                "Jl. Soekarno Hatta No.121",
                "Salatiga",
                -7.366327m,
                110.514347m,
                true,
                DateTime.UtcNow,
                null)
        };

        _officeServiceMock
            .Setup(s => s.GetActiveOfficesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(offices);
    }

    [Test]
    public async Task GetAll_NoActiveOfficesExist_ReturnsOkWithEmptyList()
    {
        // Arrange
        var offices = Array.Empty<OfficeResponseDto>();
        _officeServiceMock
            .Setup(s => s.GetActiveOfficesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeAssignableTo<IReadOnlyList<OfficeResponseDto>>()
            .Which.Should().BeEmpty();
    }

    [Test]
    public async Task GetAll_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _officeServiceMock
            .Setup(s => s.GetActiveOfficesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Failure("Failed to retrieve active offices.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetAll(CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Failed to retrieve active offices.");
    }

    [Test]
    public async Task GetManaged_ServiceSucceeds_ReturnsOkWithOffices()
    {
        // Arrange
        var offices = new List<OfficeResponseDto>
        {
            new(
                Guid.NewGuid(),
                "PT. Formulatrix Indonesia Salatiga",
                "Jl. Soekarno Hatta No.121",
                "Salatiga",
                -7.366327m,
                110.514347m,
                true,
                DateTime.UtcNow,
                null)
        };

        var query = new OfficeFilterQueryDto();
        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(offices);
    }

    [Test]
    public async Task GetManaged_NoOfficesExist_ReturnsOkWithEmptyList()
    {
        // Arrange
        var query = new OfficeFilterQueryDto();
        var offices = Array.Empty<OfficeResponseDto>();
        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeAssignableTo<IReadOnlyList<OfficeResponseDto>>()
            .Which.Should().BeEmpty();
    }

    [Test]
    public async Task GetManaged_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var query = new OfficeFilterQueryDto();
        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Failure("Failed to retrieve offices.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Failed to retrieve offices.");
    }

    [Test]
    public async Task GetManaged_WithFilterQuery_ForwardsQueryToService()
    {
        // Arrange
        var query = new OfficeFilterQueryDto(Search: "Salatiga", IsActive: true);
        var offices = new List<OfficeResponseDto>();

        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetManaged(query, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        _officeServiceMock.Verify(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetSummary_ServiceSucceeds_ReturnsOkWithOfficeSummaryDto()
    {
        // Arrange
        var summary = new OfficeSummaryDto(4, 3, 2);
        _officeServiceMock
            .Setup(s => s.GetOfficeSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeSummaryDto>.Success(summary, "Office summary retrieved successfully."));

        // Act
        var result = await _controller.GetSummary(CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().Be(summary);
    }

    [Test]
    public async Task GetSummary_ServiceFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _officeServiceMock
            .Setup(s => s.GetOfficeSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeSummaryDto>.Failure("Failed to retrieve office summary.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.GetSummary(CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Failed to retrieve office summary.");
    }

    [Test]
    public async Task GetSummary_CancellationTokenProvided_ForwardsTokenToService()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        _officeServiceMock
            .Setup(s => s.GetOfficeSummaryAsync(cts.Token))
            .ReturnsAsync(ServiceResult<OfficeSummaryDto>.Success(new OfficeSummaryDto()));

        // Act
        await _controller.GetSummary(cts.Token);

        // Assert
        _officeServiceMock.Verify(s => s.GetOfficeSummaryAsync(cts.Token), Times.Once);
    }

    [Test]
    public async Task Create_ServiceSucceeds_ReturnsCreatedWithOfficeResponseDto()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new CreateOfficeRequestDto
        {
            Name = "Formulatrix Yogyakarta Hub",
            Address = "Jl. Kaliurang KM 7, Sleman",
            City = "Yogyakarta",
            Latitude = -7.752411m,
            Longitude = 110.391285m
        };
        var responseDto = new OfficeResponseDto(
            officeId,
            request.Name,
            request.Address,
            request.City,
            request.Latitude,
            request.Longitude,
            true,
            DateTime.UtcNow,
            null);

        _officeServiceMock
            .Setup(s => s.CreateOfficeAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Success(responseDto, "Office created successfully."));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Location.Should().Be($"/api/offices/{officeId}");
        createdResult.Value.Should().Be(responseDto);
    }

    [Test]
    public async Task Create_ServiceFailsWithValidationError_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var request = new CreateOfficeRequestDto();
        _officeServiceMock
            .Setup(s => s.CreateOfficeAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                new[] { "Office name is required." }));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var error = badRequestResult.Value.Should().BeOfType<ErrorResponse>().Subject;
        error.Message.Should().Be("Validation failed.");
        error.Errors.Should().Contain("Office name is required.");
    }

    [Test]
    public async Task Create_ServiceFailsWithConflict_ReturnsConflictWithErrorResponse()
    {
        // Arrange
        var request = new CreateOfficeRequestDto
        {
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m
        };
        _officeServiceMock
            .Setup(s => s.CreateOfficeAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "An office named 'PT. Formulatrix Indonesia Salatiga' already exists.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var conflictResult = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflictResult.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflictResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("An office named 'PT. Formulatrix Indonesia Salatiga' already exists.");
    }

    [Test]
    public async Task Create_ServiceFailsWithForbidden_ReturnsForbiddenWithErrorResponse()
    {
        // Arrange
        var request = new CreateOfficeRequestDto
        {
            Name = "Formulatrix Yogyakarta Hub",
            Address = "Jl. Kaliurang KM 7, Sleman",
            City = "Yogyakarta",
            Latitude = -7.752411m,
            Longitude = 110.391285m
        };
        _officeServiceMock
            .Setup(s => s.CreateOfficeAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "Only Administrator can create offices.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var objectResult = result.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        objectResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Only Administrator can create offices.");
    }

    [Test]
    public async Task Create_CancellationTokenProvided_ForwardsTokenToService()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var request = new CreateOfficeRequestDto
        {
            Name = "Formulatrix Yogyakarta Hub",
            Address = "Jl. Kaliurang KM 7, Sleman",
            City = "Yogyakarta",
            Latitude = -7.752411m,
            Longitude = 110.391285m
        };
        _officeServiceMock
            .Setup(s => s.CreateOfficeAsync(request, cts.Token))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Success(new OfficeResponseDto()));

        // Act
        await _controller.Create(request, cts.Token);

        // Assert
        _officeServiceMock.Verify(s => s.CreateOfficeAsync(request, cts.Token), Times.Once);
    }

    [Test]
    public async Task Update_ServiceSucceeds_ReturnsOkWithOfficeResponseDto()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto(
            "Formulatrix Yogyakarta Hub",
            "Jl. Kaliurang KM 7, Sleman",
            "Yogyakarta",
            -7.752411m,
            110.391285m,
            false);
        var responseDto = new OfficeResponseDto(
            officeId,
            request.Name,
            request.Address,
            request.City,
            request.Latitude,
            request.Longitude,
            false,
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow);

        _officeServiceMock
            .Setup(s => s.UpdateOfficeAsync(officeId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Success(responseDto, "Office updated successfully."));

        // Act
        var result = await _controller.Update(officeId, request, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().Be(responseDto);
    }

    [Test]
    public async Task Update_ServiceFailsWithValidationError_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto();
        _officeServiceMock
            .Setup(s => s.UpdateOfficeAsync(officeId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "Validation failed.",
                ServiceErrorType.Validation,
                new[] { "IsActive status is required." }));

        // Act
        var result = await _controller.Update(officeId, request, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Validation failed.");
    }

    [Test]
    public async Task Update_ServiceFailsWithNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto("Name", "Addr", "City", -7.36m, 110.51m, true);
        _officeServiceMock
            .Setup(s => s.UpdateOfficeAsync(officeId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{officeId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Update(officeId, request, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task Update_ServiceFailsWithConflict_ReturnsConflictWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto("Existing Office", "Addr", "City", -7.36m, 110.51m, true);
        _officeServiceMock
            .Setup(s => s.UpdateOfficeAsync(officeId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "An office named 'Existing Office' already exists.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.Update(officeId, request, CancellationToken.None);

        // Assert
        var conflictResult = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflictResult.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflictResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("An office named 'Existing Office' already exists.");
    }

    [Test]
    public async Task Update_ServiceFailsWithForbidden_ReturnsForbiddenWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto("Name", "Addr", "City", -7.36m, 110.51m, true);
        _officeServiceMock
            .Setup(s => s.UpdateOfficeAsync(officeId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "Only Administrator can update offices.",
                ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.Update(officeId, request, CancellationToken.None);

        // Assert
        var objectResult = result.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        objectResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Only Administrator can update offices.");
    }

    [Test]
    public async Task Update_CancellationTokenProvided_ForwardsTokenToService()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        using var cts = new CancellationTokenSource();
        var request = new UpdateOfficeRequestDto("Name", "Addr", "City", -7.36m, 110.51m, true);
        _officeServiceMock
            .Setup(s => s.UpdateOfficeAsync(officeId, request, cts.Token))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Success(new OfficeResponseDto()));

        // Act
        await _controller.Update(officeId, request, cts.Token);

        // Assert
        _officeServiceMock.Verify(s => s.UpdateOfficeAsync(officeId, request, cts.Token), Times.Once);
    }

    [Test]
    public async Task Delete_ServiceSucceeds_ReturnsNoContent()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeServiceMock
            .Setup(s => s.DeleteOfficeAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true, "Office deleted successfully."));

        // Act
        var result = await _controller.Delete(officeId, CancellationToken.None);

        // Assert
        var noContentResult = result.Should().BeOfType<NoContentResult>().Subject;
        noContentResult.StatusCode.Should().Be(StatusCodes.Status204NoContent);
    }

    [Test]
    public async Task Delete_OfficeNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeServiceMock
            .Setup(s => s.DeleteOfficeAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                $"Office '{officeId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Delete(officeId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task Delete_ValidationFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _officeServiceMock
            .Setup(s => s.DeleteOfficeAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<bool>.Failure(
                "Office ID is required.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.Delete(Guid.Empty, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Office ID is required.");
    }

    [Test]
    public async Task Restore_ServiceSucceeds_ReturnsOkWithOffice()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var officeDto = new OfficeResponseDto(
            officeId,
            "Formulatrix Salatiga",
            "Jl. Soekarno Hatta",
            "Salatiga",
            -7.36m,
            110.51m,
            true,
            DateTime.UtcNow.AddDays(-5),
            DateTime.UtcNow);

        _officeServiceMock
            .Setup(s => s.RestoreOfficeAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Success(officeDto, "Office restored successfully."));

        // Act
        var result = await _controller.Restore(officeId, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(officeDto);
    }

    [Test]
    public async Task Restore_OfficeNotFound_ReturnsNotFoundWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeServiceMock
            .Setup(s => s.RestoreOfficeAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{officeId}' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.Restore(officeId, CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task Restore_Conflict_ReturnsConflictWithErrorResponse()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeServiceMock
            .Setup(s => s.RestoreOfficeAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                $"Office '{officeId}' is not deleted.",
                ServiceErrorType.Conflict));

        // Act
        var result = await _controller.Restore(officeId, CancellationToken.None);

        // Assert
        var conflictResult = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflictResult.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        conflictResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be($"Office '{officeId}' is not deleted.");
    }

    [Test]
    public async Task Restore_ValidationFails_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        _officeServiceMock
            .Setup(s => s.RestoreOfficeAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<OfficeResponseDto>.Failure(
                "Office ID is required.",
                ServiceErrorType.Validation));

        // Act
        var result = await _controller.Restore(Guid.Empty, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Office ID is required.");
    }
}
