using AutoMapper;
using FluentAssertions;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Mappings;
using KostFinder.Application.Services;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Offices;

[TestFixture]
public class OfficeServiceTests
{
    private Mock<IOfficeRepository> _officeRepositoryMock = null!;
    private IMapper _mapper = null!;
    private OfficeService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _officeRepositoryMock = new Mock<IOfficeRepository>();

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<OfficeMappingProfile>());
        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _service = new OfficeService(_officeRepositoryMock.Object, _mapper);
    }

    [Test]
    public async Task GetAllOfficesAsync_OfficesExist_ReturnsSuccessWithMappedOffices()
    {
        // Arrange
        var createdAt = new DateTime(2026, 11, 10, 8, 0, 0, DateTimeKind.Utc);
        var updatedAt = new DateTime(2026, 11, 11, 9, 30, 0, DateTimeKind.Utc);
        var office1Id = Guid.NewGuid();
        var office2Id = Guid.NewGuid();

        var offices = new List<Office>
        {
            new()
            {
                Id = office1Id,
                Name = "PT. Formulatrix Indonesia Salatiga",
                Address = "Jl. Soekarno Hatta No.121",
                City = "Salatiga",
                Latitude = -7.366327m,
                Longitude = 110.514347m,
                IsActive = true,
                CreatedAt = createdAt,
                UpdatedAt = null
            },
            new()
            {
                Id = office2Id,
                Name = "Bandung Innovation Lab",
                Address = "Jl. Dr. Djunjunan No.2",
                City = "Bandung",
                Latitude = -6.891822m,
                Longitude = 107.580877m,
                IsActive = false,
                CreatedAt = createdAt,
                UpdatedAt = updatedAt
            }
        };

        _officeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<OfficeFilterQueryDto?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(offices);

        // Act
        var result = await _service.GetAllOfficesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Offices retrieved successfully.");
        result.Data.Should().HaveCount(2);

        result.Data![0].Should().BeEquivalentTo(new
        {
            Id = office1Id,
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true,
            CreatedAt = createdAt,
            UpdatedAt = (DateTime?)null
        });

        result.Data[1].Should().BeEquivalentTo(new
        {
            Id = office2Id,
            Name = "Bandung Innovation Lab",
            Address = "Jl. Dr. Djunjunan No.2",
            City = "Bandung",
            Latitude = -6.891822m,
            Longitude = 107.580877m,
            IsActive = false,
            CreatedAt = createdAt,
            UpdatedAt = (DateTime?)updatedAt
        });
    }

    [Test]
    public async Task GetAllOfficesAsync_NoOfficesExist_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        _officeRepositoryMock
            .Setup(r => r.GetAllAsync(It.IsAny<OfficeFilterQueryDto?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Office>());

        // Act
        var result = await _service.GetAllOfficesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllOfficesAsync_WithFilterQuery_ForwardsQueryToRepositoryAndReturnsMappedOffices()
    {
        // Arrange
        var query = new OfficeFilterQueryDto(Search: "Salatiga", IsActive: true);
        var offices = new List<Office>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "PT. Formulatrix Indonesia Salatiga",
                Address = "Jl. Soekarno Hatta No.121",
                City = "Salatiga",
                Latitude = -7.366327m,
                Longitude = 110.514347m,
                IsActive = true
            }
        };

        _officeRepositoryMock
            .Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(offices);

        // Act
        var result = await _service.GetAllOfficesAsync(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().ContainSingle().Which.City.Should().Be("Salatiga");
        _officeRepositoryMock.Verify(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetOfficeSummaryAsync_SummaryRetrieved_ReturnsSuccessWithOfficeSummaryDto()
    {
        // Arrange
        var summary = new OfficeSummaryDto(4, 3, 2);
        _officeRepositoryMock
            .Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);

        // Act
        var result = await _service.GetOfficeSummaryAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Office summary retrieved successfully.");
        result.Data.Should().Be(summary);
    }
}
