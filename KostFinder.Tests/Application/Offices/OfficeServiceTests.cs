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
    private IValidator<UpdateOfficeRequestDto> _updateValidator = null!;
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
        _updateValidator = new UpdateOfficeRequestDtoValidator();

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<OfficeMappingProfile>());
        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _service = new OfficeService(
            _officeRepositoryMock.Object,
            _kostRepositoryMock.Object,
            _createValidator,
            _updateValidator,
            _mapper);
    }

    [Test]
    public async Task GetActiveOfficesAsync_ActiveOfficesExist_ReturnsSuccessWithMappedActiveOffices()
    {
        // Arrange
        var createdAt = new DateTime(2026, 11, 10, 8, 0, 0, DateTimeKind.Utc);
        var officeId = Guid.NewGuid();

        var activeOffices = new List<Office>
        {
            new()
            {
                Id = officeId,
                Name = "PT. Formulatrix Indonesia Salatiga",
                Address = "Jl. Soekarno Hatta No.121",
                City = "Salatiga",
                Latitude = -7.366327m,
                Longitude = 110.514347m,
                IsActive = true,
                CreatedAt = createdAt,
                UpdatedAt = null
            }
        };

        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(activeOffices);

        // Act
        var result = await _service.GetActiveOfficesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Active offices retrieved successfully.");
        result.Data.Should().HaveCount(1);
        result.Data![0].Should().BeEquivalentTo(new
        {
            Id = officeId,
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true,
            CreatedAt = createdAt,
            UpdatedAt = (DateTime?)null
        });
    }

    [Test]
    public async Task GetActiveOfficesAsync_NoActiveOfficesExist_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Office>());

        // Act
        var result = await _service.GetActiveOfficesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEmpty();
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

    [Test]
    public async Task UpdateOfficeAsync_EmptyOfficeId_ReturnsValidationFailure()
    {
        // Arrange
        var request = new UpdateOfficeRequestDto(
            "Office",
            "Address",
            "City",
            -7.36m,
            110.51m,
            true);

        // Act
        var result = await _service.UpdateOfficeAsync(Guid.Empty, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Office ID is required.");
        _officeRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateOfficeAsync_InvalidRequest_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto("", "", "", 95m, 185m);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Validation failed.");
        result.Errors.Should().NotBeEmpty();
        _officeRepositoryMock.Verify(
            r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateOfficeAsync_OfficeNotFound_ReturnsNotFoundFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var request = new UpdateOfficeRequestDto(
            "Office",
            "Address",
            "City",
            -7.36m,
            110.51m,
            true);

        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Office?)null);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task UpdateOfficeAsync_RepositoryUpdateFails_ReturnsNotFoundFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var existingOffice = new Office
        {
            Id = officeId,
            Name = "Office",
            Address = "Address",
            City = "City",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true
        };
        var request = new UpdateOfficeRequestDto(
            "Office",
            "Address",
            "City",
            -7.36m,
            110.51m,
            true);

        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOffice);
        _officeRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task UpdateOfficeAsync_DuplicateNameOnAnotherOffice_ReturnsConflictFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var existingOffice = new Office
        {
            Id = officeId,
            Name = "Old Office",
            Address = "Old Addr",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true
        };
        var request = new UpdateOfficeRequestDto(
            "  PT. Formulatrix Indonesia Salatiga  ",
            "New Addr",
            "Salatiga",
            -7.36m,
            110.51m,
            true);

        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOffice);
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("PT. Formulatrix Indonesia Salatiga", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("An office named 'PT. Formulatrix Indonesia Salatiga' already exists.");
        _officeRepositoryMock.Verify(
            r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateOfficeAsync_OnlyMetadataOrDeactivationChanged_UpdatesWithoutRecalculatingDistances()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 11, 10, 8, 0, 0, DateTimeKind.Utc);
        var existingOffice = new Office
        {
            Id = officeId,
            Name = "Formulatrix Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.366327m,
            Longitude = 110.514347m,
            IsActive = true,
            CreatedAt = createdAt
        };
        var request = new UpdateOfficeRequestDto(
            "  Formulatrix Salatiga Updated  ",
            "  Jl. Soekarno Hatta No.122  ",
            "  Kota Salatiga  ",
            -7.366327m,
            110.514347m,
            false);

        Office? persistedOffice = null;
        IReadOnlyCollection<KostOfficeDistance>? passedDistances = [];

        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOffice);
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("Formulatrix Salatiga Updated", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _officeRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Office, IReadOnlyCollection<KostOfficeDistance>?, CancellationToken>((office, distances, _) =>
            {
                persistedOffice = office;
                passedDistances = distances;
            })
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Office updated successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("Formulatrix Salatiga Updated");
        result.Data.Address.Should().Be("Jl. Soekarno Hatta No.122");
        result.Data.City.Should().Be("Kota Salatiga");
        result.Data.IsActive.Should().BeFalse();
        result.Data.CreatedAt.Should().Be(createdAt);
        result.Data.UpdatedAt.Should().NotBeNull();

        persistedOffice.Should().NotBeNull();
        passedDistances.Should().BeNull();
        _kostRepositoryMock.Verify(
            r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateOfficeAsync_CoordinatesChanged_RecalculatesDistancesAndPersistsAtomically()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var existingOffice = new Office
        {
            Id = officeId,
            Name = "Formulatrix Hub",
            Address = "Old Addr",
            City = "Yogyakarta",
            Latitude = -7.750000m,
            Longitude = 110.390000m,
            IsActive = true
        };
        var request = new UpdateOfficeRequestDto(
            "Formulatrix Hub",
            "New Addr",
            "Yogyakarta",
            -7.760000m,
            110.400000m,
            true);

        IReadOnlyCollection<KostOfficeDistance>? passedDistances = null;
        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOffice);
        _kostRepositoryMock
            .Setup(r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new KostCoordinateDto(kostId, -7.755000m, 110.392000m)]);
        _officeRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Office, IReadOnlyCollection<KostOfficeDistance>?, CancellationToken>((_, distances, _) =>
                passedDistances = distances)
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var expectedDistance = GeoDistanceCalculator.CalculateDistanceMeters(
            -7.755000m, 110.392000m, request.Latitude, request.Longitude);
        passedDistances.Should().ContainSingle();
        var singleDistance = passedDistances!.Single();
        singleDistance.KostId.Should().Be(kostId);
        singleDistance.OfficeId.Should().Be(officeId);
        singleDistance.DistanceMeters.Should().Be(expectedDistance);
    }

    [Test]
    public async Task UpdateOfficeAsync_StatusReactivatedFromFalseToTrue_RecalculatesDistances()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var existingOffice = new Office
        {
            Id = officeId,
            Name = "Formulatrix Hub",
            Address = "Addr",
            City = "Yogyakarta",
            Latitude = -7.752411m,
            Longitude = 110.391285m,
            IsActive = false
        };
        var request = new UpdateOfficeRequestDto(
            "Formulatrix Hub",
            "Addr",
            "Yogyakarta",
            -7.752411m,
            110.391285m,
            true);

        IReadOnlyCollection<KostOfficeDistance>? passedDistances = null;
        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOffice);
        _kostRepositoryMock
            .Setup(r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new KostCoordinateDto(kostId, -7.755000m, 110.392000m)]);
        _officeRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Office, IReadOnlyCollection<KostOfficeDistance>?, CancellationToken>((_, distances, _) =>
                passedDistances = distances)
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.IsActive.Should().BeTrue();
        passedDistances.Should().ContainSingle();
        _kostRepositoryMock.Verify(
            r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
        _officeRepositoryMock.Verify(
            r => r.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateOfficeAsync_NameUnchangedDifferentCase_SucceedsWithoutCheckingDuplicate()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var existingOffice = new Office
        {
            Id = officeId,
            Name = "Formulatrix Salatiga",
            Address = "Jl. Soekarno Hatta",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true
        };
        var request = new UpdateOfficeRequestDto(
            "  formulatrix salatiga  ",
            "Jl. Soekarno Hatta",
            "Salatiga",
            -7.36m,
            110.51m,
            true);

        _officeRepositoryMock
            .Setup(r => r.GetByIdAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOffice);
        _officeRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Office>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateOfficeAsync(officeId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("formulatrix salatiga");
        _officeRepositoryMock.Verify(
            r => r.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteOfficeAsync_EmptyId_ReturnsValidationFailure()
    {
        // Act
        var result = await _service.DeleteOfficeAsync(Guid.Empty);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Office ID is required.");
        _officeRepositoryMock.Verify(
            r => r.SoftDeleteAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteOfficeAsync_OfficeNotFound_ReturnsNotFoundFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeRepositoryMock
            .Setup(r => r.SoftDeleteAsync(officeId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task DeleteOfficeAsync_ValidId_ReturnsSuccess()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeRepositoryMock
            .Setup(r => r.SoftDeleteAsync(officeId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.Message.Should().Be("Office deleted successfully.");
        _officeRepositoryMock.Verify(
            r => r.SoftDeleteAsync(officeId, It.Is<DateTime>(d => d.Kind == DateTimeKind.Utc), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RestoreOfficeAsync_EmptyId_ReturnsValidationFailure()
    {
        // Act
        var result = await _service.RestoreOfficeAsync(Guid.Empty);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Office ID is required.");
        _officeRepositoryMock.Verify(
            r => r.GetByIdIncludingDeletedAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RestoreOfficeAsync_OfficeNotFound_ReturnsNotFoundFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Office?)null);

        // Act
        var result = await _service.RestoreOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task RestoreOfficeAsync_OfficeNotDeleted_ReturnsConflictFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Office
            {
                Id = officeId,
                Name = "Active Office",
                DeletedAt = null
            });

        // Act
        var result = await _service.RestoreOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be($"Office '{officeId}' is not deleted.");
    }

    [Test]
    public async Task RestoreOfficeAsync_DuplicateActiveNameExists_ReturnsConflictFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Office
            {
                Id = officeId,
                Name = "Formulatrix Salatiga",
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            });
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("Formulatrix Salatiga", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.RestoreOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("An office named 'Formulatrix Salatiga' already exists.");
        _officeRepositoryMock.Verify(
            r => r.RestoreAsync(
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RestoreOfficeAsync_RepositoryRestoreFails_ReturnsNotFoundFailure()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _officeRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Office
            {
                Id = officeId,
                Name = "Formulatrix Salatiga",
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            });
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("Formulatrix Salatiga", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _officeRepositoryMock
            .Setup(r => r.RestoreAsync(
                officeId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.RestoreOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Office '{officeId}' was not found.");
    }

    [Test]
    public async Task RestoreOfficeAsync_ValidDeletedOffice_RestoresAndRecalculatesDistances()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var deletedOffice = new Office
        {
            Id = officeId,
            Name = "Formulatrix Salatiga",
            Address = "Jl. Soekarno Hatta",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            DeletedAt = DateTime.UtcNow.AddDays(-1)
        };

        _officeRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(officeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedOffice);
        _officeRepositoryMock
            .Setup(r => r.ExistsByNameAsync("Formulatrix Salatiga", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _kostRepositoryMock
            .Setup(r => r.GetAllCoordinatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new KostCoordinateDto(kostId, -7.35m, 110.50m)]);
        _officeRepositoryMock
            .Setup(r => r.RestoreAsync(
                officeId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.RestoreOfficeAsync(officeId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Office restored successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(officeId);
        result.Data.Name.Should().Be("Formulatrix Salatiga");
        result.Data.UpdatedAt.Should().NotBeNull();

        _officeRepositoryMock.Verify(
            r => r.RestoreAsync(
                officeId,
                It.Is<DateTime>(d => d.Kind == DateTimeKind.Utc),
                It.Is<IReadOnlyCollection<KostOfficeDistance>>(d => d.Count == 1 && d.First().KostId == kostId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
