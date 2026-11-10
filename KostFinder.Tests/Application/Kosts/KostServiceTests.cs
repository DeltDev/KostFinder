using AutoMapper;
using FluentAssertions;
using FluentValidation;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Mappings;
using KostFinder.Application.Services;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Kosts;

[TestFixture]
public class KostServiceTests
{
    private IValidator<CreateKostRequestDto> _validator = null!;
    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private Mock<IFacilityRepository> _facilityRepositoryMock = null!;
    private Mock<IOfficeRepository> _officeRepositoryMock = null!;
    private Mock<IUserLookupRepository> _userLookupRepositoryMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private IMapper _mapper = null!;
    private KostService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateKostRequestDtoValidator();
        _kostRepositoryMock = new Mock<IKostRepository>();
        _facilityRepositoryMock = new Mock<IFacilityRepository>();
        _officeRepositoryMock = new Mock<IOfficeRepository>();
        _userLookupRepositoryMock = new Mock<IUserLookupRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<KostMappingProfile>());
        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _service = new KostService(
            _validator,
            _kostRepositoryMock.Object,
            _facilityRepositoryMock.Object,
            _officeRepositoryMock.Object,
            _userLookupRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _mapper);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsKostOwner_PersistsKostCalculatesDistancesAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var facilities = new List<Facility>
        {
            new() { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" },
            new() { Id = 14, Name = "CCTV", Category = FacilityCategory.Environment, IconName = "cctv" },
            new() { Id = 17, Name = "Jam Malam", Category = FacilityCategory.Policy, IconName = "moon" }
        };
        var offices = new List<Office>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "PT. Formulatrix Indonesia Salatiga",
                City = "Salatiga",
                Latitude = -7.366326645028756m,
                Longitude = 110.51434726468285m,
                IsActive = true
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "PT. Promanufacture Indonesia Semarang",
                City = "Semarang",
                Latitude = -6.9652793950880145m,
                Longitude = 110.33266184410834m,
                IsActive = true
            }
        };

        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(facilities);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(offices);

        KostProperty? persistedKost = null;
        _kostRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()))
            .Callback<KostProperty, CancellationToken>((kost, _) => persistedKost = kost)
            .Returns(Task.CompletedTask);

        var request = CreateValidRequest();

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.OwnerId.Should().Be(ownerId);
        result.Data.CreatedByUserId.Should().Be(ownerId);
        result.Data.BasePriceMonthly.Should().Be(0m);
        result.Data.Status.Should().Be(PublicationStatus.Draft);
        result.Data.ContactNumber.Should().Be("6281234567890");
        result.Data.Facilities.Should().HaveCount(3);
        result.Data.OfficeDistances.Should().HaveCount(2);
        result.Data.OfficeDistances.Should().BeInAscendingOrder(d => d.DistanceMeters);
        result.Data.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        result.Data.Images[0].ImagePath.Should().Be("/images/Kosts/front.webp");
        result.Data.Images[0].ThumbnailPath.Should().Be("/images/Kosts/front-thumb.webp");

        persistedKost.Should().NotBeNull();
        persistedKost!.OwnerId.Should().Be(ownerId);
        persistedKost.BasePriceMonthly.Should().Be(0m);
        persistedKost.Status.Should().Be(PublicationStatus.Draft);
        persistedKost.KostFacilities.Should().HaveCount(3);
        persistedKost.KostOfficeDistances.Should().HaveCount(2);
        persistedKost.Images.Should().HaveCount(2);

        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsAdminWithNullOwnerId_PersistsKostWithNullOwnerId()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        SetupCurrentUser(adminId, nameof(UserRole.Admin));
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var request = CreateValidRequest(ownerId: null, facilityIds: [], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.OwnerId.Should().BeNull();
        result.Data.CreatedByUserId.Should().Be(adminId);
        _userLookupRepositoryMock.Verify(
            r => r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsHumanResourcesWithExistingOwnerId_SetsSpecifiedOwnerId()
    {
        // Arrange
        var hrUserId = Guid.NewGuid();
        var targetOwnerId = Guid.NewGuid();
        SetupCurrentUser(hrUserId, nameof(UserRole.HumanResources));
        _userLookupRepositoryMock
            .Setup(r => r.ExistsAsync(targetOwnerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var request = CreateValidRequest(ownerId: targetOwnerId, facilityIds: [], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.OwnerId.Should().Be(targetOwnerId);
        result.Data.CreatedByUserId.Should().Be(hrUserId);
    }

    [Test]
    public async Task CreateAsync_KostOwnerSpecifiesDifferentOwnerId_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidRequest(ownerId: Guid.NewGuid());

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_AdminSpecifiesNonExistentOwnerId_ReturnsNotFoundWithoutPersisting()
    {
        // Arrange
        var missingOwnerId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _userLookupRepositoryMock
            .Setup(r => r.ExistsAsync(missingOwnerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidRequest(ownerId: missingOwnerId);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns((Guid?)null);
        var request = CreateValidRequest();

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_InvalidDto_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidRequest(name: "", address: "");

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_NonExistentFacilityId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);

        var request = CreateValidRequest(facilityIds: [3, 999]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("999");
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_RoomCategoryFacilitySelected_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 1, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" },
                new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }
            ]);

        var request = CreateValidRequest(facilityIds: [1, 3]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("AC");
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_DuplicateFacilityIds_DeduplicatesBeforePersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        KostProperty? persistedKost = null;
        _kostRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()))
            .Callback<KostProperty, CancellationToken>((kost, _) => persistedKost = kost)
            .Returns(Task.CompletedTask);

        var request = CreateValidRequest(facilityIds: [3, 3, 3], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedKost!.KostFacilities.Should().ContainSingle(kf => kf.FacilityId == 3);
    }

    private void SetupCurrentUser(Guid userId, string role)
    {
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(true);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns(userId);
        _currentUserServiceMock.SetupGet(s => s.Roles).Returns([role]);
        _currentUserServiceMock.Setup(s => s.IsInRole(role)).Returns(true);
    }

    private static CreateKostRequestDto CreateValidRequest(
        Guid? ownerId = null,
        string name = "Kost Melati",
        string address = "Jl. Soekarno Hatta No. 50, Salatiga",
        IReadOnlyList<int>? facilityIds = null,
        IReadOnlyList<CreateKostImageDto>? images = null)
    {
        return new CreateKostRequestDto
        {
            OwnerId = ownerId,
            Name = name,
            Description = "Bersih dan tenang",
            Type = KostType.Mixed,
            Address = address,
            Latitude = -7.3545766m,
            Longitude = 110.5097915m,
            GmapsUrl = "https://maps.google.com/?q=-7.3545766,110.5097915",
            ContactName = "",
            ContactNumber = "0812-3456-7890",
            FacilityIds = facilityIds ?? [3, 14, 17],
            Images = images ??
            [
                new CreateKostImageDto
                {
                    ImagePath = "/images/Kosts/room.webp",
                    ThumbnailPath = "/images/Kosts/room-thumb.webp",
                    Caption = "Kamar",
                    DisplayOrder = 1
                },
                new CreateKostImageDto
                {
                    ImagePath = "/images/Kosts/front.webp",
                    ThumbnailPath = "/images/Kosts/front-thumb.webp",
                    Caption = "Depan",
                    DisplayOrder = 0
                }
            ]
        };
    }
}
