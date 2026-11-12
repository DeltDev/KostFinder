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
    public void OfficesController_DecoratedWithAuthorizeAttribute_RestrictedToAdminRole()
    {
        // Act
        var authAttribute = typeof(OfficesController).GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        authAttribute.Should().NotBeNull();
        authAttribute!.Roles.Should().Be(nameof(UserRole.Admin));
    }

    [Test]
    public async Task GetAll_ServiceSucceeds_ReturnsOkWithOffices()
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
        var result = await _controller.GetAll(query, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeSameAs(offices);
    }

    [Test]
    public async Task GetAll_NoOfficesExist_ReturnsOkWithEmptyList()
    {
        // Arrange
        var query = new OfficeFilterQueryDto();
        var offices = Array.Empty<OfficeResponseDto>();
        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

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
        var query = new OfficeFilterQueryDto();
        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Failure("Failed to retrieve offices."));

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("Failed to retrieve offices.");
    }

    [Test]
    public async Task GetAll_WithFilterQuery_ForwardsQueryToService()
    {
        // Arrange
        var query = new OfficeFilterQueryDto(Search: "Salatiga", IsActive: true);
        var offices = new List<OfficeResponseDto>();

        _officeServiceMock
            .Setup(s => s.GetAllOfficesAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<OfficeResponseDto>>.Success(offices));

        // Act
        var result = await _controller.GetAll(query, CancellationToken.None);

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
            .ReturnsAsync(ServiceResult<OfficeSummaryDto>.Failure("Failed to retrieve office summary."));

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
}
