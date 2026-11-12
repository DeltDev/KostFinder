using AutoMapper;
using FluentAssertions;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Mappings;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Services;
using Moq;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class FacilityServiceTests
{
    private Mock<IFacilityRepository> _facilityRepositoryMock = null!;
    private IMapper _mapper = null!;
    private FacilityService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _facilityRepositoryMock = new Mock<IFacilityRepository>();

        var mapperConfiguration = new MapperConfiguration(configuration =>
            configuration.AddProfile<FacilityMappingProfile>());
        _mapper = mapperConfiguration.CreateMapper();

        _service = new FacilityService(_facilityRepositoryMock.Object, _mapper);
    }

    [Test]
    public async Task GetFacilitiesAsync_FacilitiesExist_ReturnsSuccessWithGroupPerCategory()
    {
        // Arrange
        SetupFacilities(
            CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
            CreateFacility(2, "Kasur", FacilityCategory.Room, "bed-double"),
            CreateFacility(3, "Wi-Fi", FacilityCategory.Shared, "wifi"));

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Should().HaveCount(2);
        result.Data?.Select(g => g.Category).Should().BeEquivalentTo("Room", "Shared");
    }

    [Test]
    public async Task GetFacilitiesAsync_FacilitiesExist_GroupsOnlyContainOwnFacilities()
    {
        // Arrange
        SetupFacilities(
            CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
            CreateFacility(3, "Wi-Fi", FacilityCategory.Shared, "wifi"));

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        var roomGroup = result.Data!.Single(g => g.Category == "Room");
        var sharedGroup = result.Data!.Single(g => g.Category == "Shared");

        roomGroup.Facilities.Select(f => f.Name).Should().BeEquivalentTo("AC");
        sharedGroup.Facilities.Select(f => f.Name).Should().BeEquivalentTo("Wi-Fi");
    }

    [Test]
    public async Task GetFacilitiesAsync_FacilitiesExist_OrdersGroupsByCategoryValue()
    {
        // Arrange
        SetupFacilities(
            CreateFacility(17, "Jam Malam", FacilityCategory.Policy, "moon"),
            CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
            CreateFacility(14, "CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility(3, "Wi-Fi", FacilityCategory.Shared, "wifi"));

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        result.Data!.Select(g => g.Category).Should().ContainInOrder("Room", "Shared", "Environment", "Policy");
    }

    [Test]
    public async Task GetFacilitiesAsync_AllCategoriesRepresented_ReturnsFourGroups()
    {
        // Arrange
        SetupFacilities(
            CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
            CreateFacility(3, "Wi-Fi", FacilityCategory.Shared, "wifi"),
            CreateFacility(14, "CCTV", FacilityCategory.Environment, "cctv"),
            CreateFacility(17, "Jam Malam", FacilityCategory.Policy, "moon"));

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        result.Data!.Should().HaveCount(4);
    }

    [Test]
    public async Task GetFacilitiesAsync_CategoryWithoutFacilities_OmitsEmptyCategory()
    {
        // Arrange
        SetupFacilities(
            CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"),
            CreateFacility(17, "Jam Malam", FacilityCategory.Policy, "moon"));

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        result.Data!.Should().HaveCount(2);
        if (result.Data != null)
        {
            result.Data.Select(g => g.Category).Should().NotContain(["Shared", "Environment"]);
            result.Data.Should().OnlyContain(g => g.Facilities.Count > 0);
        }
    }

    [Test]
    public async Task GetFacilitiesAsync_NoFacilitiesExist_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        SetupFacilities();

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().BeNull();
        result.Data.Should().NotBeNull();
        result.Data!.Should().BeEmpty();
    }

    [Test]
    public async Task GetFacilitiesAsync_FacilityExists_MapsFacilityFields()
    {
        // Arrange
        SetupFacilities(CreateFacility(6, "Meja Kerja", FacilityCategory.Room, "desk"));

        // Act
        var result = await _service.GetFacilitiesAsync();

        // Assert
        var facility = result.Data!.Single().Facilities.Single();
        facility.Id.Should().Be(6);
        facility.Name.Should().Be("Meja Kerja");
        facility.IconName.Should().Be("desk");
    }

    [Test]
    public async Task GetFacilitiesAsync_RepositoryReturnsFacilities_QueriesRepositoryOnce()
    {
        // Arrange
        SetupFacilities(CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"));

        // Act
        await _service.GetFacilitiesAsync();

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetFacilitiesAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        SetupFacilities(CreateFacility(1, "AC", FacilityCategory.Room, "air-vent"));

        // Act
        await _service.GetFacilitiesAsync(cancellationTokenSource.Token);

        // Assert
        _facilityRepositoryMock.Verify(
            repository => repository.GetAllAsync(cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void GetFacilitiesAsync_RepositoryThrows_ExceptionPropagates()
    {
        // Arrange
        _facilityRepositoryMock
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database unavailable"));

        // Act
        Func<Task> act = () => _service.GetFacilitiesAsync();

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

    private void SetupFacilities(params Facility[] facilities)
    {
        _facilityRepositoryMock
            .Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(facilities);
    }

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
