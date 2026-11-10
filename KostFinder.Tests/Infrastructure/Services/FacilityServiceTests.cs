using AutoMapper;
using FluentAssertions;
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
