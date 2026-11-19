using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Mappings;
using KostFinder.Application.Services;
using KostFinder.Application.Validators.Facilities;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Facilities;

[TestFixture]
public class FacilityServiceTests
{
    private Mock<IFacilityRepository> _facilityRepositoryMock = null!;
    private Mock<IValidator<FacilityQueryDto>> _queryValidatorMock = null!;
    private IValidator<CreateFacilityDto> _createValidator = null!;
    private IValidator<UpdateFacilityDto> _updateValidator = null!;
    private IMapper _mapper = null!;
    private FacilityService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _facilityRepositoryMock = new Mock<IFacilityRepository>();
        _queryValidatorMock = new Mock<IValidator<FacilityQueryDto>>();
        _queryValidatorMock
            .Setup(validator => validator.ValidateAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _createValidator = new CreateFacilityDtoValidator();
        _updateValidator = new UpdateFacilityDtoValidator();

        var mapperConfiguration = new MapperConfiguration(configuration =>
            configuration.AddProfile<FacilityMappingProfile>());
        _mapper = mapperConfiguration.CreateMapper();

        _service = new FacilityService(
            _facilityRepositoryMock.Object,
            _mapper,
            _queryValidatorMock.Object,
            _createValidator,
            _updateValidator);
    }

    [Test]
    public async Task GetFacilitiesAsync_InvalidQuery_ReturnsValidationFailure()
    {
        // Arrange
        var validationResult = new ValidationResult(
            [new ValidationFailure(nameof(FacilityQueryDto.PageSize), "Page size must be between 1 and 1000.")]);
        _queryValidatorMock
            .Setup(validator => validator.ValidateAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(validationResult);

        // Act
        var result = await _service.GetFacilitiesAsync(new FacilityQueryDto { PageSize = 1001 });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _facilityRepositoryMock.Verify(
            repository => repository.GetPagedAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetFacilitiesAsync_FacilitiesExist_ReturnsMappedPage()
    {
        // Arrange
        SetupFacilities(
            [
                CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
                CreateFacility(3, "Wi-Fi", FacilityCategory.Shared, "wifi")
            ],
            totalCount: 12,
            pageNumber: 2,
            pageSize: 5);

        // Act
        var result = await _service.GetFacilitiesAsync(new FacilityQueryDto { PageNumber = 2 });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Items.Should().HaveCount(2);
        result.Data.PageNumber.Should().Be(2);
        result.Data.PageSize.Should().Be(5);
        result.Data.TotalCount.Should().Be(12);
        result.Data.TotalPages.Should().Be(3);
        result.Data.HasPreviousPage.Should().BeTrue();
        result.Data.HasNextPage.Should().BeTrue();
    }

    [Test]
    public async Task GetFacilitiesAsync_FacilityExists_MapsFacilityFieldsIncludingCategory()
    {
        // Arrange
        SetupFacilities(CreateFacility(6, "Meja Kerja", FacilityCategory.Room, "desk"));

        // Act
        var result = await _service.GetFacilitiesAsync(new FacilityQueryDto());

        // Assert
        var facility = result.Data!.Items.Single();
        facility.Id.Should().Be(6);
        facility.Name.Should().Be("Meja Kerja");
        facility.IconName.Should().Be("desk");
        facility.FacilityCategory.Should().Be("Room");
    }

    [Test]
    public async Task GetFacilitiesAsync_NoFacilitiesMatch_ReturnsEmptyPageWithZeroTotal()
    {
        // Arrange
        SetupFacilities([], totalCount: 0);

        // Act
        var result = await _service.GetFacilitiesAsync(new FacilityQueryDto { SearchTerm = "kolam" });

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Items.Should().BeEmpty();
        result.Data.TotalCount.Should().Be(0);
        result.Data.TotalPages.Should().Be(0);
    }

    [Test]
    public async Task GetFacilitiesAsync_QueryProvided_PassesQueryToRepository()
    {
        // Arrange
        var query = new FacilityQueryDto
        {
            SearchTerm = "ac",
            Category = FacilityCategory.Room,
            PageNumber = 3
        };

        SetupFacilities(CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"));

        // Act
        await _service.GetFacilitiesAsync(query);

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.GetPagedAsync(query, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetFacilitiesAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        SetupFacilities(CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"));

        // Act
        await _service.GetFacilitiesAsync(new FacilityQueryDto(), cancellationTokenSource.Token);

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.GetPagedAsync(It.IsAny<FacilityQueryDto>(), cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void GetFacilitiesAsync_NullQuery_ThrowsArgumentNullException()
    {
        // Act
        Func<Task> act = () => _service.GetFacilitiesAsync(null!);

        // Assert
        act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public void GetFacilitiesAsync_RepositoryThrows_ExceptionPropagates()
    {
        // Arrange
        _facilityRepositoryMock
            .Setup(repository => repository.GetPagedAsync(It.IsAny<FacilityQueryDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database unavailable"));

        // Act
        Func<Task> act = () => _service.GetFacilitiesAsync(new FacilityQueryDto());

        // Assert
        act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("database unavailable");
    }

    [Test]
    public async Task CreateFacilityAsync_NewName_PersistsFacilityAndReturnsMappedDto()
    {
        // Arrange
        Facility? addedFacility = null;
        SetupNameExists(false);

        _facilityRepositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Callback<Facility, CancellationToken>((facility, _) =>
            {
                facility.Id = 21;
                addedFacility = facility;
            })
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateFacilityAsync(CreateFacilityRequest("Mesin Cuci", "washing-machine", FacilityCategory.Shared));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(21);
        result.Data.Name.Should().Be("Mesin Cuci");
        result.Data.IconName.Should().Be("washing-machine");

        addedFacility.Should().NotBeNull();
        addedFacility!.Category.Should().Be(FacilityCategory.Shared);
    }

    [Test]
    public async Task CreateFacilityAsync_NewName_TrimsNameAndIcon()
    {
        // Arrange
        string? checkedName = null;
        Facility? addedFacility = null;

        _facilityRepositoryMock
            .Setup(repository => repository.FacilityNameExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, CancellationToken>((name, _) => checkedName = name)
            .ReturnsAsync(false);

        _facilityRepositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Callback<Facility, CancellationToken>((facility, _) => addedFacility = facility)
            .Returns(Task.CompletedTask);

        // Act
        await _service.CreateFacilityAsync(CreateFacilityRequest("  Mesin Cuci  ", "  washing-machine  ", FacilityCategory.Shared));

        // Assert
        checkedName.Should().Be("Mesin Cuci");
        addedFacility!.Name.Should().Be("Mesin Cuci");
        addedFacility.IconName.Should().Be("washing-machine");
    }

    [Test]
    public async Task CreateFacilityAsync_NameAlreadyExists_ReturnsConflictFailure()
    {
        // Arrange
        SetupNameExists(true);

        // Act
        var result = await _service.CreateFacilityAsync(CreateFacilityRequest("AC", "air-vent", FacilityCategory.Room));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Data.Should().BeNull();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Errors.Should().ContainSingle()
            .Which.Should().Contain("AC").And.Contain("already exists");
    }

    [Test]
    public async Task CreateFacilityAsync_NameAlreadyExists_DoesNotPersistFacility()
    {
        // Arrange
        SetupNameExists(true);

        // Act
        await _service.CreateFacilityAsync(CreateFacilityRequest("AC", "air-vent", FacilityCategory.Room));

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateFacilityAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        SetupNameExists(false);

        // Act
        await _service.CreateFacilityAsync(
            CreateFacilityRequest("Mesin Cuci", "washing-machine", FacilityCategory.Shared),
            cancellationTokenSource.Token);

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.FacilityNameExistsAsync("Mesin Cuci", cancellationTokenSource.Token),
            Times.Once);
        _facilityRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Facility>(), cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public async Task UpdateFacilityAsync_ExistingFacility_UpdatesAndReturnsMappedDto()
    {
        // Arrange
        var facility = CreateFacility(21, "AC", FacilityCategory.Room, "air-vent");
        Facility? persistedFacility = null;

        _facilityRepositoryMock
            .Setup(repository => repository.GetByIdAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(facility);

        _facilityRepositoryMock
            .Setup(repository => repository.UpdateAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Callback<Facility, CancellationToken>((updated, _) => persistedFacility = updated)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateFacilityAsync(
            21,
            CreateUpdateRequest("  Mesin Cuci  ", "  washing-machine  ", FacilityCategory.Shared));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(21);
        result.Data.Name.Should().Be("Mesin Cuci");
        result.Data.IconName.Should().Be("washing-machine");
        result.Data.FacilityCategory.Should().Be("Shared");

        persistedFacility.Should().NotBeNull();
        persistedFacility!.Name.Should().Be("Mesin Cuci");
        persistedFacility.IconName.Should().Be("washing-machine");
        persistedFacility.Category.Should().Be(FacilityCategory.Shared);
    }

    [Test]
    public async Task UpdateFacilityAsync_UnknownId_ReturnsNotFoundFailureWithoutPersisting()
    {
        // Arrange
        _facilityRepositoryMock
            .Setup(repository => repository.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Facility?)null);

        // Act
        var result = await _service.UpdateFacilityAsync(
            99,
            CreateUpdateRequest("AC", "air-vent", FacilityCategory.Room));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Data.Should().BeNull();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Errors.Should().ContainSingle()
            .Which.Should().Contain("99");

        _facilityRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateFacilityAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        _facilityRepositoryMock
            .Setup(repository => repository.GetByIdAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateFacility(21, "AC", FacilityCategory.Room, "air-vent"));

        _facilityRepositoryMock
            .Setup(repository => repository.UpdateAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.UpdateFacilityAsync(
            21,
            CreateUpdateRequest("Mesin Cuci", "washing-machine", FacilityCategory.Shared),
            cancellationTokenSource.Token);

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.GetByIdAsync(21, cancellationTokenSource.Token),
            Times.Once);
        _facilityRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Facility>(), cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public async Task DeleteFacilityAsync_ExistingFacility_DeletesFacilityAndReturnsSuccess()
    {
        // Arrange
        var facility = CreateFacility(21, "Mesin Cuci", FacilityCategory.Shared, "washing-machine");

        _facilityRepositoryMock
            .Setup(repository => repository.GetByIdAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(facility);

        _facilityRepositoryMock
            .Setup(repository => repository.DeleteAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteFacilityAsync(21);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.ErrorType.Should().Be(ServiceErrorType.None);

        _facilityRepositoryMock.Verify(
            repository => repository.DeleteAsync(facility, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteFacilityAsync_UnknownId_ReturnsNotFoundFailureWithoutDeleting()
    {
        // Arrange
        _facilityRepositoryMock
            .Setup(repository => repository.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Facility?)null);

        // Act
        var result = await _service.DeleteFacilityAsync(99);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Data.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Errors.Should().ContainSingle()
            .Which.Should().Contain("99");

        _facilityRepositoryMock.Verify(
            repository => repository.DeleteAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteFacilityAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        _facilityRepositoryMock
            .Setup(repository => repository.GetByIdAsync(21, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateFacility(21, "AC", FacilityCategory.Room, "air-vent"));

        _facilityRepositoryMock
            .Setup(repository => repository.DeleteAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeleteFacilityAsync(21, cancellationTokenSource.Token);

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.GetByIdAsync(21, cancellationTokenSource.Token),
            Times.Once);
        _facilityRepositoryMock.Verify(
            repository => repository.DeleteAsync(It.IsAny<Facility>(), cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public async Task CreateFacilityAsync_InvalidDto_ReturnsValidationFailureWithoutPersisting()
    {
        // Act
        var result = await _service.CreateFacilityAsync(
            CreateFacilityRequest("", "washing-machine", FacilityCategory.Shared));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _facilityRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateFacilityAsync_InvalidDto_ReturnsValidationFailureWithoutUpdating()
    {
        // Act
        var result = await _service.UpdateFacilityAsync(
            21,
            CreateUpdateRequest("", "washing-machine", FacilityCategory.Shared));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _facilityRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static UpdateFacilityDto CreateUpdateRequest(
        string name,
        string iconName,
        FacilityCategory category)
    {
        return new UpdateFacilityDto
        {
            Name = name,
            IconName = iconName,
            FacilityCategory = category
        };
    }

    private void SetupNameExists(bool exists)
    {
        _facilityRepositoryMock
            .Setup(repository => repository.FacilityNameExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);

        _facilityRepositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Facility>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    private static CreateFacilityDto CreateFacilityRequest(
        string name,
        string iconName,
        FacilityCategory category)
    {
        return new CreateFacilityDto
        {
            Name = name,
            IconName = iconName,
            FacilityCategory = category
        };
    }

    [Test]
    public async Task GetAllFacilitiesAsync_WhenFacilitiesExist_ReturnsSuccessWithMappedDtos()
    {
        // Arrange
        var facilities = new List<Facility>
        {
            CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
            CreateFacility(2, "Wi-Fi", FacilityCategory.Shared, "wifi")
        };

        _facilityRepositoryMock
            .Setup(repo => repo.GetAllAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(facilities);

        // Act
        var result = await _service.GetAllFacilitiesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().HaveCount(2);
        result.Data![0].Name.Should().Be("AC");
        result.Data[0].FacilityCategory.Should().Be("Room");
        result.Data[1].Name.Should().Be("Wi-Fi");
        result.Data[1].FacilityCategory.Should().Be("Shared");
    }

    [Test]
    public async Task GetAllFacilitiesAsync_WithCategoriesFilter_PassesCategoriesToRepository()
    {
        // Arrange
        var categories = new[] { FacilityCategory.Shared, FacilityCategory.Policy };
        var facilities = new List<Facility>
        {
            CreateFacility(2, "Wi-Fi", FacilityCategory.Shared, "wifi")
        };

        _facilityRepositoryMock
            .Setup(repo => repo.GetAllAsync(categories, It.IsAny<CancellationToken>()))
            .ReturnsAsync(facilities);

        // Act
        var result = await _service.GetAllFacilitiesAsync(categories);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().HaveCount(1);
        _facilityRepositoryMock.Verify(
            repo => repo.GetAllAsync(categories, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private void SetupFacilities(
        Facility[] facilities,
        int? totalCount = null,
        int pageNumber = 1,
        int pageSize = 100)
    {
        _facilityRepositoryMock
            .Setup(repository => repository.GetPagedAsync(
                It.IsAny<FacilityQueryDto>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Facility>
            {
                Items = facilities,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount ?? facilities.Length
            });
    }

    private void SetupFacilities(params Facility[] facilities) => SetupFacilities(facilities, null);

    private static Facility CreateFacility(int id, string name, FacilityCategory category, string iconName)
    {
        return new Facility
        {
            Id = id,
            Name = name,
            Category = category,
            IconName = iconName
        };
    }
}
