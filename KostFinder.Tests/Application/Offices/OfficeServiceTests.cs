using AutoMapper;
using FluentAssertions;
using FluentValidation;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Mappings;
using KostFinder.Application.Services;
using KostFinder.Application.Validators.Offices;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Offices;

[TestFixture]
public class OfficeServiceTests
{
    private Mock<IOfficeRepository> _officeRepositoryMock = null!;
    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private IValidator<CreateOfficeRequestDto> _createValidator = null!;
    private IMapper _mapper = null!;
    private OfficeService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _officeRepositoryMock = new Mock<IOfficeRepository>();
        _kostRepositoryMock = new Mock<IKostRepository>();
        _kostRepositoryMock
            .Setup(r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _createValidator = new CreateOfficeRequestDtoValidator();

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<OfficeMappingProfile>());
        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _service = new OfficeService(
            _officeRepositoryMock.Object,
            _kostRepositoryMock.Object,
            _createValidator,
            _mapper);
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

    [Test]
    public async Task CreateOfficeAsync_InvalidRequest_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var request = new CreateOfficeRequestDto
        {
            Name = "",
            Address = "",
            City = "",
            Latitude = 95m,
            Longitude = 185m
        };

        // Act
        var result = await _service.CreateOfficeAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Validation failed.");
        result.Errors.Should().NotBeEmpty();
        _officeRepositoryMock.Verify(
            r => r.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _officeRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Office>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateOfficeAsync_DuplicateOfficeName_ReturnsConflictFailure()
    {
        // Arrange
        var request = new CreateOfficeRequestDto
        {
            Name = "  PT. Formulatrix Indonesia Salatiga  ",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m
        };

        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("PT. Formulatrix Indonesia Salatiga", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.CreateOfficeAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("An office named 'PT. Formulatrix Indonesia Salatiga' already exists.");
        _officeRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Office>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateOfficeAsync_ValidRequest_TrimsFieldsSetsIsActiveTrueAndPersistsOffice()
    {
        // Arrange
        var request = new CreateOfficeRequestDto
        {
            Name = "  Formulatrix Yogyakarta Hub  ",
            Address = "  Jl. Kaliurang KM 7, Sleman  ",
            City = "  Yogyakarta  ",
            Latitude = -7.752411m,
            Longitude = 110.391285m
        };

        Office? persistedOffice = null;
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("Formulatrix Yogyakarta Hub", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _officeRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Office>(), It.IsAny<CancellationToken>()))
            .Callback<Office, CancellationToken>((office, _) => persistedOffice = office)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateOfficeAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Office created successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().NotBe(Guid.Empty);
        result.Data.Name.Should().Be("Formulatrix Yogyakarta Hub");
        result.Data.Address.Should().Be("Jl. Kaliurang KM 7, Sleman");
        result.Data.City.Should().Be("Yogyakarta");
        result.Data.Latitude.Should().Be(-7.752411m);
        result.Data.Longitude.Should().Be(110.391285m);
        result.Data.IsActive.Should().BeTrue();
        result.Data.UpdatedAt.Should().BeNull();

        persistedOffice.Should().NotBeNull();
        persistedOffice!.Id.Should().Be(result.Data.Id);
        persistedOffice.IsActive.Should().BeTrue();
        persistedOffice.KostOfficeDistances.Should().BeEmpty();
        _officeRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Office>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateOfficeAsync_ExistingKostsPresent_ComputesAndAttachesKostOfficeDistances()
    {
        // Arrange
        var kost1Id = Guid.NewGuid();
        var kost2Id = Guid.NewGuid();
        var request = new CreateOfficeRequestDto(
            Name: "Formulatrix Yogyakarta Hub",
            Address: "Jl. Kaliurang KM 7, Sleman",
            City: "Yogyakarta",
            Latitude: -7.752411m,
            Longitude: 110.391285m);

        var kostCoordinates = new List<KostCoordinateDto>
        {
            new(kost1Id, -7.755000m, 110.392000m),
            new(kost2Id, -7.780000m, 110.367000m)
        };

        Office? persistedOffice = null;
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("Formulatrix Yogyakarta Hub", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _kostRepositoryMock
            .Setup(r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(kostCoordinates);
        _officeRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Office>(), It.IsAny<CancellationToken>()))
            .Callback<Office, CancellationToken>((office, _) => persistedOffice = office)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateOfficeAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedOffice.Should().NotBeNull();
        persistedOffice!.KostOfficeDistances.Should().HaveCount(2);

        var expectedDist1 = GeoDistanceCalculator.CalculateDistanceMeters(
            -7.755000m, 110.392000m, request.Latitude, request.Longitude);
        var expectedDist2 = GeoDistanceCalculator.CalculateDistanceMeters(
            -7.780000m, 110.367000m, request.Latitude, request.Longitude);

        persistedOffice.KostOfficeDistances.Should().ContainEquivalentOf(new
        {
            KostId = kost1Id,
            OfficeId = persistedOffice.Id,
            DistanceMeters = expectedDist1
        });
        persistedOffice.KostOfficeDistances.Should().ContainEquivalentOf(new
        {
            KostId = kost2Id,
            OfficeId = persistedOffice.Id,
            DistanceMeters = expectedDist2
        });
    }
}
