using AutoMapper;
using FluentAssertions;
using FluentValidation;
using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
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
    private const string ValidHexIdA = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidHexIdB = "1a2b3c4d5e6f708192a3b4c5d6e7f809";

    private IValidator<CreateKostRequestDto> _validator = null!;
    private IValidator<UpdateKostRequestDto> _updateValidator = null!;
    private IValidator<UpdateKostStatusRequestDto> _updateStatusValidator = null!;
    private IValidator<UpdateKostRecommendationRequestDto> _updateRecommendationValidator = null!;
    private IValidator<AssignKostOwnerRequestDto> _assignOwnerValidator = null!;
    private IValidator<KostFilterQueryDto> _filterValidator = null!;
    private IValidator<ManageKostFilterQueryDto> _manageFilterValidator = null!;
    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private Mock<IFacilityRepository> _facilityRepositoryMock = null!;
    private Mock<IOfficeRepository> _officeRepositoryMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private IMapper _mapper = null!;
    private KostService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateKostRequestDtoValidator();
        _updateValidator = new UpdateKostRequestDtoValidator();
        _updateStatusValidator = new UpdateKostStatusRequestDtoValidator();
        _updateRecommendationValidator = new UpdateKostRecommendationRequestDtoValidator();
        _assignOwnerValidator = new AssignKostOwnerRequestDtoValidator();
        _filterValidator = new KostFilterQueryDtoValidator();
        _manageFilterValidator = new ManageKostFilterQueryDtoValidator();
        _kostRepositoryMock = new Mock<IKostRepository>();
        _facilityRepositoryMock = new Mock<IFacilityRepository>();
        _officeRepositoryMock = new Mock<IOfficeRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _fileStorageServiceMock = new Mock<IFileStorageService>();

        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "kosts",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, IReadOnlyList<ImagePathPairDto> pairs, CancellationToken _) =>
            {
                var promoted = pairs
                    .Select(p => new ImagePathPairDto(
                        PromoteTestPath(p.ImagePath),
                        PromoteTestPath(p.ThumbnailPath)))
                    .ToList();
                return ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(promoted);
            });

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<KostMappingProfile>();
            cfg.AddProfile<RoomMappingProfile>();
        });
        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _service = new KostService(
            _validator,
            _updateValidator,
            _updateStatusValidator,
            _updateRecommendationValidator,
            _assignOwnerValidator,
            _filterValidator,
            _manageFilterValidator,
            _kostRepositoryMock.Object,
            _facilityRepositoryMock.Object,
            _officeRepositoryMock.Object,
            _userRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _fileStorageServiceMock.Object,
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
        result.Data.Status.Should().Be(PublicationStatus.Private);
        result.Data.ContactNumber.Should().Be("6281234567890");
        result.Data.Facilities.Should().HaveCount(3);
        result.Data.OfficeDistances.Should().HaveCount(2);
        result.Data.OfficeDistances.Should().BeInAscendingOrder(d => d.DistanceMeters);
        result.Data.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        result.Data.Images[0].ImagePath.Should().Be($"/images/kosts/{ValidHexIdB}.webp");
        result.Data.Images[0].ThumbnailPath.Should().Be($"/images/kosts/{ValidHexIdB}_thumb.webp");

        persistedKost.Should().NotBeNull();
        persistedKost!.OwnerId.Should().Be(ownerId);
        persistedKost.BasePriceMonthly.Should().Be(0m);
        persistedKost.Status.Should().Be(PublicationStatus.Private);
        persistedKost.KostFacilities.Should().HaveCount(3);
        persistedKost.KostOfficeDistances.Should().HaveCount(2);
        persistedKost.Images.Should().HaveCount(2);

        _fileStorageServiceMock.Verify(
            s => s.PromoteTempImagesAsync(
                "kosts",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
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
        _userRepositoryMock.Verify(
            r => r.ExistsByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsHumanResourcesWithExistingOwnerId_SetsSpecifiedOwnerId()
    {
        // Arrange
        var hrUserId = Guid.NewGuid();
        var targetOwnerId = Guid.NewGuid();
        SetupCurrentUser(hrUserId, nameof(UserRole.HumanResources));
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(targetOwnerId, It.IsAny<CancellationToken>()))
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
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(missingOwnerId, It.IsAny<CancellationToken>()))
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

    [Test]
    public async Task CreateAsync_TempImagePromotionFails_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);
        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "kosts",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Temporary image was not found.",
                ServiceErrorType.Validation));

        var request = CreateValidRequest(facilityIds: [3]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_AddFailsAfterPromotion_RestoresPromotedImagesAndRethrows()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _kostRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.RestoreTempImagesAsync(
                "kosts",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var images = new List<CreateKostImageDto>
        {
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdA}_thumb.webp",
                Caption = "Depan",
                DisplayOrder = 0
            },
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdB}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdB}_thumb.webp",
                Caption = "Parkiran",
                DisplayOrder = 1
            }
        };
        var request = CreateValidRequest(facilityIds: [3], images: images);

        // Act
        var act = () => _service.CreateAsync(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        // The rows never reached the database, so the promoted photos belong back in temp staging and a
        // retry of the same request must find its uploads again.
        restoredPaths.Should().BeEquivalentTo(images.SelectMany(image => new[]
        {
            PromoteTestPath(image.ImagePath),
            PromoteTestPath(image.ThumbnailPath)
        }));
    }

    [Test]
    public async Task CreateAsync_OfficeLookupFailsAfterPromotion_RestoresPromotedImagesAndRethrows()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.RestoreTempImagesAsync(
                "kosts",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var images = new List<CreateKostImageDto>
        {
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdA}_thumb.webp",
                Caption = "Depan",
                DisplayOrder = 0
            },
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdB}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdB}_thumb.webp",
                Caption = "Parkiran",
                DisplayOrder = 1
            }
        };
        var request = CreateValidRequest(facilityIds: [3], images: images);

        // Act
        var act = () => _service.CreateAsync(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        // The failure happens after promotion but before the insert, so the promoted photos belong back in
        // temp staging even though the repository was never reached.
        restoredPaths.Should().BeEquivalentTo(images.SelectMany(image => new[]
        {
            PromoteTestPath(image.ImagePath),
            PromoteTestPath(image.ThumbnailPath)
        }));
        _kostRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<KostProperty>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ConcurrencyConflictAfterPromotion_RestoresPromotedImages()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConcurrencyConflictException());

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.RestoreTempImagesAsync(
                "kosts",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var images = new List<CreateKostImageDto>
        {
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdA}_thumb.webp",
                Caption = "Depan",
                DisplayOrder = 0
            },
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdB}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdB}_thumb.webp",
                Caption = "Parkiran",
                DisplayOrder = 1
            }
        };
        var request = CreateValidUpdateRequest(ownerId: ownerId, facilityIds: [3], images: images);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        restoredPaths.Should().BeEquivalentTo(images.SelectMany(image => new[]
        {
            PromoteTestPath(image.ImagePath),
            PromoteTestPath(image.ThumbnailPath)
        }));
    }

    [Test]
    public async Task UpdateAsync_DistanceRecalculationFailsAfterPromotion_RestoresPromotedImagesAndRethrows()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.RestoreTempImagesAsync(
                "kosts",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var images = new List<CreateKostImageDto>
        {
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdA}_thumb.webp",
                Caption = "Depan",
                DisplayOrder = 0
            },
            new()
            {
                ImagePath = $"/images/temp/kosts/{ValidHexIdB}.webp",
                ThumbnailPath = $"/images/temp/kosts/{ValidHexIdB}_thumb.webp",
                Caption = "Parkiran",
                DisplayOrder = 1
            }
        };

        // Changed coordinates force the distance recalculation that reads the offices.
        var request = CreateValidUpdateRequest(
            ownerId: ownerId,
            latitude: -7.3600000m,
            longitude: 110.5200000m,
            facilityIds: [3],
            images: images);

        // Act
        var act = () => _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        // The failure happens after promotion but before the update, so the promoted photos belong back in
        // temp staging even though the repository was never reached.
        restoredPaths.Should().BeEquivalentTo(images.SelectMany(image => new[]
        {
            PromoteTestPath(image.ImagePath),
            PromoteTestPath(image.ThumbnailPath)
        }));
        _kostRepositoryMock.Verify(
            r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetByIdAsync_PublishedKostAsGuest_ReturnsDetailWithSortedRoomsImagesFacilitiesAndActiveDistances()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupGuestUser();

        var kost = CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Public);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(kost);

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(kostId);
        result.Data.Name.Should().Be("Kost Melati");
        result.Data.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        result.Data.Facilities.Select(f => f.Category)
            .Should().ContainInOrder(FacilityCategory.Shared, FacilityCategory.Policy);
        result.Data.OfficeDistances.Should().ContainSingle()
            .Which.OfficeName.Should().Be("PT. Formulatrix Indonesia Salatiga");
        result.Data.Rooms.Should().HaveCount(2);
        result.Data.Rooms.Select(r => r.Name).Should().ContainInOrder("Standard", "Deluxe AC");
        result.Data.Rooms[0].Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        result.Data.Rooms[0].Facilities.Should().ContainSingle()
            .Which.Name.Should().Be("AC");
    }

    [Test]
    public async Task GetByIdAsync_DraftKostAsOwningKostOwner_ReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(PublicationStatus.Private);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostAsAdmin_ReturnsDetail()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(kostId);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostAsHumanResources_ReturnsDetail()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: null, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(kostId);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostAsGuest_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupGuestUser();
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostAsDifferentKostOwner_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostAsUserRoleMatchingOwnerId_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(userId, nameof(UserRole.User));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: userId, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostAsOwningKostOwner_ReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(PublicationStatus.Private);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostAsAdmin_ReturnsDetail()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(PublicationStatus.Private);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostAsHumanResources_ReturnsDetail()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: null, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(PublicationStatus.Private);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostAsGuest_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupGuestUser();
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostAsDifferentKostOwner_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_EmptyGuid_ReturnsValidationFailureWithoutQueryingRepository()
    {
        // Act
        var result = await _service.GetByIdAsync(Guid.Empty, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.GetByIdWithDetailsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetByIdAsync_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        // Act
        var result = await _service.GetByIdAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetAllAsync_ValidQuery_NormalizesFilterAndReturnsPagedResult()
    {
        // Arrange
        var query = new KostFilterQueryDto
        {
            SearchTerm = "  Mawar  ",
            FacilityIds = " 1,2 ",
            SortBy = "  PRICE ",
            SortDirection = "  DESC ",
            PageNumber = 1,
            PageSize = 10
        };
        var expected = new PagedResult<KostSummaryDto>
        {
            Items = [new KostSummaryDto { Id = Guid.NewGuid(), Name = "Kost Mawar" }],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1
        };

        KostFilterQueryDto? capturedFilter = null;
        _kostRepositoryMock
            .Setup(r => r.GetPagedAsync(It.IsAny<KostFilterQueryDto>(), It.IsAny<CancellationToken>()))
            .Callback<KostFilterQueryDto, CancellationToken>((f, _) => capturedFilter = f)
            .ReturnsAsync(expected);

        // Act
        var result = await _service.GetAllAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(expected);
        capturedFilter.Should().NotBeNull();
        capturedFilter!.SearchTerm.Should().Be("Mawar");
        capturedFilter.FacilityIds.Should().Be("1,2");
        capturedFilter.SortBy.Should().Be("price");
        capturedFilter.SortDirection.Should().Be("desc");
    }

    [Test]
    public async Task GetAllAsync_WhitespaceSearchAndSort_DefaultsSortByToDistanceAsc()
    {
        // Arrange
        var query = new KostFilterQueryDto
        {
            SearchTerm = "   ",
            FacilityIds = "   ",
            SortBy = null,
            SortDirection = null
        };

        KostFilterQueryDto? capturedFilter = null;
        _kostRepositoryMock
            .Setup(r => r.GetPagedAsync(It.IsAny<KostFilterQueryDto>(), It.IsAny<CancellationToken>()))
            .Callback<KostFilterQueryDto, CancellationToken>((f, _) => capturedFilter = f)
            .ReturnsAsync(new PagedResult<KostSummaryDto>());

        // Act
        var result = await _service.GetAllAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        capturedFilter!.SearchTerm.Should().BeNull();
        capturedFilter.FacilityIds.Should().BeNull();
        capturedFilter.SortBy.Should().Be("distance");
        capturedFilter.SortDirection.Should().Be("asc");
    }

    [Test]
    public async Task GetAllAsync_NewestSortWithoutDirection_DefaultsSortDirectionToDesc()
    {
        // Arrange
        var query = new KostFilterQueryDto
        {
            SortBy = "newest",
            SortDirection = null
        };

        KostFilterQueryDto? capturedFilter = null;
        _kostRepositoryMock
            .Setup(r => r.GetPagedAsync(It.IsAny<KostFilterQueryDto>(), It.IsAny<CancellationToken>()))
            .Callback<KostFilterQueryDto, CancellationToken>((f, _) => capturedFilter = f)
            .ReturnsAsync(new PagedResult<KostSummaryDto>());

        // Act
        var result = await _service.GetAllAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        capturedFilter!.SortBy.Should().Be("newest");
        capturedFilter.SortDirection.Should().Be("desc");
    }

    [Test]
    public async Task GetAllAsync_CreatedAtSortWithoutDirection_DefaultsSortDirectionToAsc()
    {
        // Arrange
        var query = new KostFilterQueryDto
        {
            SortBy = "createdAt",
            SortDirection = null
        };

        KostFilterQueryDto? capturedFilter = null;
        _kostRepositoryMock
            .Setup(r => r.GetPagedAsync(It.IsAny<KostFilterQueryDto>(), It.IsAny<CancellationToken>()))
            .Callback<KostFilterQueryDto, CancellationToken>((f, _) => capturedFilter = f)
            .ReturnsAsync(new PagedResult<KostSummaryDto>());

        // Act
        var result = await _service.GetAllAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        capturedFilter!.SortBy.Should().Be("createdat");
        capturedFilter.SortDirection.Should().Be("asc");
    }

    [Test]
    public async Task GetAllAsync_InvalidQuery_ReturnsValidationFailureWithoutQueryingRepository()
    {
        // Arrange
        var query = new KostFilterQueryDto
        {
            MinPrice = 2000000m,
            MaxPrice = 1000000m,
            PageNumber = 0
        };

        // Act
        var result = await _service.GetAllAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
        _kostRepositoryMock.Verify(
            r => r.GetPagedAsync(It.IsAny<KostFilterQueryDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetAllAsync_NullQuery_ThrowsArgumentNullException()
    {
        // Act
        var act = async () => await _service.GetAllAsync(null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task UpdateAsync_ValidRequestWithChangedCoordinates_UpdatesKostRecalculatesDistancesAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        var hydratedKost = CreateDetailedKost(kostId, ownerId, PublicationStatus.Public);
        hydratedKost.Name = "Kost Melati Updated";

        var facilities = new List<Facility>
        {
            new() { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" },
            new() { Id = 17, Name = "Jam Malam", Category = FacilityCategory.Policy, IconName = "moon" }
        };
        var offices = new List<Office>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "PT. Formulatrix Indonesia Salatiga",
                City = "Salatiga",
                Latitude = -7.366327m,
                Longitude = 110.514347m,
                IsActive = true
            }
        };

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(facilities);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(offices);

        KostProperty? persistedKost = null;
        IReadOnlyCollection<KostOfficeDistance>? persistedDistances = null;
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<KostProperty, IReadOnlyCollection<KostOfficeDistance>?, CancellationToken>((kost, distances, _) =>
            {
                persistedKost = kost;
                persistedDistances = distances;
            })
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = CreateValidUpdateRequest(
            name: "  Kost Melati Updated  ",
            latitude: -7.360000m,
            longitude: 110.520000m,
            facilityIds: [3, 3, 17]);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("Kost Melati Updated");

        persistedKost.Should().NotBeNull();
        persistedKost!.Id.Should().Be(kostId);
        persistedKost.OwnerId.Should().Be(ownerId);
        persistedKost.Name.Should().Be("Kost Melati Updated");
        persistedKost.ContactNumber.Should().Be("6281234567890");
        persistedKost.UpdatedByUserId.Should().Be(ownerId);
        persistedKost.UpdatedAt.Should().NotBeNull();
        persistedKost.KostFacilities.Select(kf => kf.FacilityId).Should().BeEquivalentTo([3, 17]);
        persistedKost.Images.Should().HaveCount(2);

        persistedDistances.Should().ContainSingle()
            .Which.OfficeId.Should().Be(offices[0].Id);
        _officeRepositoryMock.Verify(r => r.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_ValidRequestWithUnchangedCoordinates_DoesNotRecalculateDistances()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        var hydratedKost = CreateDetailedKost(kostId, ownerId, PublicationStatus.Private);

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);

        IReadOnlyCollection<KostOfficeDistance>? persistedDistances = [];
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .Callback<KostProperty, IReadOnlyCollection<KostOfficeDistance>?, CancellationToken>((_, distances, _) =>
                persistedDistances = distances)
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = CreateValidUpdateRequest(
            latitude: existingKost.Latitude,
            longitude: existingKost.Longitude,
            facilityIds: [3],
            images: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedDistances.Should().BeNull();
        _officeRepositoryMock.Verify(r => r.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ArchivedKostAsAdminWithNewOwner_UpdatesOwnerAndSucceeds()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var oldOwnerId = Guid.NewGuid();
        var newOwnerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(adminId, nameof(UserRole.Admin));

        var existingKost = CreateExistingKostForUpdate(kostId, oldOwnerId, PublicationStatus.Private);
        var hydratedKost = CreateDetailedKost(kostId, newOwnerId, PublicationStatus.Private);

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(newOwnerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = CreateValidUpdateRequest(
            ownerId: newOwnerId,
            latitude: existingKost.Latitude,
            longitude: existingKost.Longitude,
            facilityIds: [],
            images: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.OwnerId.Should().Be(newOwnerId);
    }

    [Test]
    public async Task UpdateAsync_EmptyKostId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidUpdateRequest();

        // Act
        var result = await _service.UpdateAsync(Guid.Empty, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_InvalidDto_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidUpdateRequest(name: "", address: "");

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Test]
    public async Task UpdateAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        SetupGuestUser();
        var request = CreateValidUpdateRequest();

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
    }

    [Test]
    public async Task UpdateAsync_DisallowedRole_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));
        var request = CreateValidUpdateRequest();

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Test]
    public async Task UpdateAsync_NonExistentKost_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        var request = CreateValidUpdateRequest();

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Public));

        var request = CreateValidUpdateRequest();

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ArchivedKostAsKostOwner_UpdatesKostAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        var hydratedKost = CreateDetailedKost(kostId, ownerId, PublicationStatus.Private);
        hydratedKost.Name = "Kost Melati Updated";

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = CreateValidUpdateRequest(
            latitude: existingKost.Latitude,
            longitude: existingKost.Longitude,
            facilityIds: [],
            images: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Status.Should().Be(PublicationStatus.Private);
        result.Data.Name.Should().Be("Kost Melati Updated");
        _kostRepositoryMock.Verify(
            r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                null,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateAsync_KostOwnerSpecifiesDifferentOwnerId_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));

        var request = CreateValidUpdateRequest(ownerId: Guid.NewGuid());

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Test]
    public async Task UpdateAsync_AdminSpecifiesNonExistentOwnerId_ReturnsNotFoundWithoutPersisting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var missingOwnerId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Private));
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(missingOwnerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidUpdateRequest(ownerId: missingOwnerId);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateAsync_RoomCategoryFacilitySelected_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 1, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }]);

        var request = CreateValidUpdateRequest(facilityIds: [1]);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("AC");
    }

    [Test]
    public async Task UpdateAsync_MixedTempAndPermanentImages_PromotesTempAndKeepsPermanent()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        KostProperty? persistedKost = null;
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<KostProperty>(), It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(), It.IsAny<CancellationToken>()))
            .Callback<KostProperty, IReadOnlyCollection<KostOfficeDistance>?, CancellationToken>((kost, _, _) => persistedKost = kost)
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedKost(kostId, ownerId, PublicationStatus.Public));

        var request = CreateValidUpdateRequest(
            facilityIds: [],
            images:
            [
                new CreateKostImageDto
                {
                    ImagePath = $"/images/temp/kosts/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/temp/kosts/{ValidHexIdA}_thumb.webp",
                    Caption = "New upload",
                    DisplayOrder = 0
                },
                new CreateKostImageDto
                {
                    ImagePath = $"/images/kosts/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/kosts/{ValidHexIdB}_thumb.webp",
                    Caption = "Existing permanent",
                    DisplayOrder = 1
                }
            ]);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedKost.Should().NotBeNull();
        persistedKost!.Images.Select(i => i.ImagePath).Should().ContainInOrder(
            $"/images/kosts/{ValidHexIdA}.webp",
            $"/images/kosts/{ValidHexIdB}.webp");
        persistedKost.Images.Select(i => i.ThumbnailPath).Should().ContainInOrder(
            $"/images/kosts/{ValidHexIdA}_thumb.webp",
            $"/images/kosts/{ValidHexIdB}_thumb.webp");
        _fileStorageServiceMock.Verify(
            s => s.PromoteTempImagesAsync(
                "kosts",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateAsync_TempImagePromotionFails_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "kosts",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Temporary image was not found.",
                ServiceErrorType.Validation));

        var request = CreateValidUpdateRequest(facilityIds: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<KostProperty>(), It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ConcurrentUpdateConflictOccurs_ReturnsConflictFailure()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Simulate repository detecting concurrent edit conflict (concurrency exception or failure)
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Concurrency conflict: entity has been modified or deleted by another transaction."));

        var request = CreateValidUpdateRequest(facilityIds: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Contain("modified by another user");
    }

    [Test]
    public async Task UpdateAsync_RepositoryThrowsConcurrencyConflictException_ReturnsConflictFailure()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConcurrencyConflictException("The kost property was modified by another user."));

        var request = CreateValidUpdateRequest(facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("The kost property was modified by another user.");
    }

    [Test]
    public async Task UpdateAsync_RepositoryReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidUpdateRequest(facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Kost property '{kostId}' was not found.");
    }

    [Test]
    public async Task UpdateAsync_HydratedKostMissingAfterUpdate_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<KostProperty>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        var request = CreateValidUpdateRequest(facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Kost property '{kostId}' was not found.");
    }

    [Test]
    public async Task UpdateAsync_ConcurrencyStampMismatch_ReturnsConflictFailure()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        existingKost.ConcurrencyStamp = "server-stamp-12345";
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);

        var request = CreateValidUpdateRequest(facilityIds: []) with
        {
            ConcurrencyStamp = "stale-client-stamp-00000"
        };

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Contain("modified by another user");
        _kostRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<KostProperty>(), It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_KostOwnerOwnershipReassignedBeforePersist_ReturnsForbiddenFailure()
    {
        // Arrange
        var originalOwnerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(originalOwnerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, originalOwnerId, PublicationStatus.Public);
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Simulate repository update detecting that the entity owner is no longer the caller
        _kostRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.Is<KostProperty>(k => k.Id == kostId),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Ownership changed during transaction."));

        var request = CreateValidUpdateRequest(facilityIds: []);

        // Act
        var result = await _service.UpdateAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [TestCase(PublicationStatus.Private, PublicationStatus.Public)]
    [TestCase(PublicationStatus.Public, PublicationStatus.Private)]
    [TestCase(PublicationStatus.Private, PublicationStatus.Private)]
    public async Task UpdateStatusAsync_ValidRequestAsOwningKostOwner_UpdatesStatusAndReturnsDetail(
        PublicationStatus initialStatus,
        PublicationStatus targetStatus)
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, initialStatus);
        var hydratedKost = CreateDetailedKost(kostId, ownerId, targetStatus);

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                targetStatus,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = new UpdateKostStatusRequestDto { Status = targetStatus };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Status.Should().Be(targetStatus);
        _kostRepositoryMock.Verify(
            r => r.UpdateStatusAsync(kostId, targetStatus, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestCase(UserRole.Admin)]
    [TestCase(UserRole.HumanResources)]
    public async Task UpdateStatusAsync_PrivilegedCallerForUnownedOrOtherOwnerKost_UpdatesStatusAndReturnsDetail(
        UserRole role)
    {
        // Arrange
        var callerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(callerId, role.ToString());

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Private);
        var hydratedKost = CreateDetailedKost(kostId, ownerId: null, PublicationStatus.Private);

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                PublicationStatus.Private,
                callerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Private };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be(PublicationStatus.Private);
        _kostRepositoryMock.Verify(
            r => r.HasRoomsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_KostWithoutRoomsSetToNonPublishedStatus_SucceedsWithoutRequiringRooms()
    {
        // Arrange
        const PublicationStatus targetStatus = PublicationStatus.Private;
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        var hydratedKost = CreateDetailedKost(kostId, ownerId, targetStatus);

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                targetStatus,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedKost);

        var request = new UpdateKostStatusRequestDto { Status = targetStatus };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _kostRepositoryMock.Verify(
            r => r.HasRoomsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_PublishKostWithoutRooms_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("room");
        _kostRepositoryMock.Verify(
            r => r.UpdateStatusAsync(
                It.IsAny<Guid>(),
                It.IsAny<PublicationStatus>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act
        var act = async () => await _service.UpdateStatusAsync(Guid.NewGuid(), null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task UpdateStatusAsync_EmptyKostId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(Guid.Empty, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.UpdateStatusAsync(
                It.IsAny<Guid>(),
                It.IsAny<PublicationStatus>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_NullStatusInDto_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = new UpdateKostStatusRequestDto { Status = null };

        // Act
        var result = await _service.UpdateStatusAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        SetupGuestUser();
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
    }

    [Test]
    public async Task UpdateStatusAsync_DisallowedRole_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));
        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_NonExistentKost_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateStatusAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.UpdateStatusAsync(
                It.IsAny<Guid>(),
                It.IsAny<PublicationStatus>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateStatusAsync_RepositoryUpdateReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                PublicationStatus.Public,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateStatusAsync_RepositoryThrowsConcurrencyConflict_ReturnsConflict()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                It.IsAny<PublicationStatus>(),
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConcurrencyConflictException("The kost property has been modified by another user."));

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
    }

    [Test]
    public async Task UpdateStatusAsync_RepositoryThrowsConcurrencyInvalidOperation_ReturnsConflict()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                It.IsAny<PublicationStatus>(),
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("A concurrency conflict occurred."));

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Contain("modified by another user");
    }

    [Test]
    public async Task UpdateStatusAsync_RepositoryThrowsUnauthorizedAccess_ReturnsForbidden()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                It.IsAny<PublicationStatus>(),
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("You are not allowed to change this status."));

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        result.Message.Should().Be("You are not allowed to change this status.");
    }

    [Test]
    public async Task UpdateStatusAsync_HydratedKostMissingAfterUpdate_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.HasRoomsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.UpdateStatusAsync(
                kostId,
                It.IsAny<PublicationStatus>(),
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        var request = new UpdateKostStatusRequestDto { Status = PublicationStatus.Public };

        // Act
        var result = await _service.UpdateStatusAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetFeaturedAsync_GroupsFromRepository_ReturnsSuccessWithSameGroups()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        IReadOnlyList<FeaturedOfficeGroupDto> groups =
        [
            new()
            {
                OfficeId = officeId,
                OfficeName = "PT. Formulatrix Indonesia Salatiga",
                City = "Salatiga",
                Kosts = []
            }
        ];
        _kostRepositoryMock
            .Setup(r => r.GetFeaturedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(groups);

        // Act
        var result = await _service.GetFeaturedAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Offices.Should().BeEquivalentTo(groups);
    }

    [Test]
    public async Task GetFeaturedAsync_NoGroups_ReturnsEmptyResponse()
    {
        // Arrange
        _kostRepositoryMock
            .Setup(r => r.GetFeaturedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Act
        var result = await _service.GetFeaturedAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Offices.Should().BeEmpty();
    }

    [Test]
    public async Task AssignOwnerAsync_AdminAssignsExistingKostOwner_ReturnsAssignmentSummary()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var updatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        SetupCurrentUser(adminId, nameof(UserRole.Admin));

        var existingKost = CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public);
        var assignedKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public);
        assignedKost.UpdatedAt = updatedAt;

        _kostRepositoryMock
            .SetupSequence(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost)
            .ReturnsAsync(assignedKost);
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.ExistsInRoleAsync(ownerId, UserRole.KostOwner, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.GetFullNameByIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("Budi Owner");
        _kostRepositoryMock
            .Setup(r => r.AssignOwnerAsync(
                kostId,
                ownerId,
                adminId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new AssignKostOwnerRequestDto(ownerId);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeOfType<KostOwnerAssignmentResponseDto>();
        result.Data!.Id.Should().Be(kostId);
        result.Data.OwnerId.Should().Be(ownerId);
        result.Data.OwnerName.Should().Be("Budi Owner");
        result.Data.UpdatedAt.Should().Be(updatedAt);
        _kostRepositoryMock.Verify(
            r => r.AssignOwnerAsync(
                kostId,
                ownerId,
                adminId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _kostRepositoryMock.Verify(
            r => r.GetByIdWithDetailsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_HumanResourcesUnassignsOwner_ClearsOwner()
    {
        // Arrange
        var hrId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var currentOwnerId = Guid.NewGuid();
        SetupCurrentUser(hrId, nameof(UserRole.HumanResources));

        var existingKost = CreateExistingKostForUpdate(kostId, currentOwnerId, PublicationStatus.Public);
        var unassignedKost = CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public);

        _kostRepositoryMock
            .SetupSequence(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingKost)
            .ReturnsAsync(unassignedKost);
        _kostRepositoryMock
            .Setup(r => r.AssignOwnerAsync(
                kostId,
                It.Is<Guid?>(ownerId => ownerId == null),
                hrId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new AssignKostOwnerRequestDto(null);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.OwnerId.Should().BeNull();
        result.Data.OwnerName.Should().BeNull();
        _userRepositoryMock.Verify(
            r => r.ExistsByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _userRepositoryMock.Verify(
            r => r.ExistsInRoleAsync(
                It.IsAny<Guid>(),
                It.IsAny<UserRole>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        _userRepositoryMock.Verify(
            r => r.GetFullNameByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_KostOwnerCaller_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = new AssignKostOwnerRequestDto(Guid.NewGuid());

        // Act
        var result = await _service.AssignOwnerAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.AssignOwnerAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_UserRoleCaller_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));
        var request = new AssignKostOwnerRequestDto(Guid.NewGuid());

        // Act
        var result = await _service.AssignOwnerAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Test]
    public async Task AssignOwnerAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        SetupGuestUser();
        var request = new AssignKostOwnerRequestDto(Guid.NewGuid());

        // Act
        var result = await _service.AssignOwnerAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        _kostRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_EmptyKostId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        var request = new AssignKostOwnerRequestDto(Guid.NewGuid());

        // Act
        var result = await _service.AssignOwnerAsync(Guid.Empty, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.AssignOwnerAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_EmptyOwnerGuid_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        var request = new AssignKostOwnerRequestDto(Guid.Empty);

        // Act
        var result = await _service.AssignOwnerAsync(Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Owner ID must not be an empty GUID.");
        _kostRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_NonExistentKost_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        var request = new AssignKostOwnerRequestDto(Guid.NewGuid());

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        _userRepositoryMock.Verify(
            r => r.ExistsByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_NonExistentOwnerUser_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public));
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new AssignKostOwnerRequestDto(ownerId);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        _kostRepositoryMock.Verify(
            r => r.AssignOwnerAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_TargetUserIsNotKostOwner_ReturnsValidationFailure()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public));
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(targetUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.ExistsInRoleAsync(
                targetUserId,
                UserRole.KostOwner,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new AssignKostOwnerRequestDto(targetUserId);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.AssignOwnerAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task AssignOwnerAsync_RepositoryReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public));
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.ExistsInRoleAsync(ownerId, UserRole.KostOwner, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.AssignOwnerAsync(
                kostId,
                ownerId,
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new AssignKostOwnerRequestDto(ownerId);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task AssignOwnerAsync_AssignedKostMissingAfterUpdate_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .SetupSequence(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public))
            .ReturnsAsync((KostProperty?)null);
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.ExistsInRoleAsync(ownerId, UserRole.KostOwner, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.AssignOwnerAsync(
                kostId,
                ownerId,
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new AssignKostOwnerRequestDto(ownerId);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Kost property '{kostId}' was not found.");
    }

    [Test]
    public async Task AssignOwnerAsync_RepositoryThrowsConcurrencyConflict_ReturnsConflict()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: null, PublicationStatus.Public));
        _userRepositoryMock
            .Setup(r => r.ExistsByIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.ExistsInRoleAsync(ownerId, UserRole.KostOwner, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.AssignOwnerAsync(
                kostId,
                ownerId,
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConcurrencyConflictException("The kost property was modified."));

        var request = new AssignKostOwnerRequestDto(ownerId);

        // Act
        var result = await _service.AssignOwnerAsync(kostId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("The kost property was modified.");
    }

    [Test]
    public async Task AssignOwnerAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act
        var act = async () => await _service.AssignOwnerAsync(Guid.NewGuid(), null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task DeleteAsync_ValidRequestAsOwningKostOwner_SoftDeletesKostAndReturnsSuccess()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _kostRepositoryMock
            .Setup(r => r.DeleteAsync(kostId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        _kostRepositoryMock.Verify(
            r => r.DeleteAsync(kostId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestCase(UserRole.Admin)]
    [TestCase(UserRole.HumanResources)]
    public async Task DeleteAsync_PrivilegedCallerForOtherOrUnownedKost_SoftDeletesKostAndReturnsSuccess(
        UserRole role)
    {
        // Arrange
        var callerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(callerId, role.ToString());
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.DeleteAsync(kostId, callerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        _kostRepositoryMock.Verify(
            r => r.DeleteAsync(kostId, callerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteAsync_ArchivedKostAsOwningKostOwner_SoftDeletesKostAndReturnsSuccess()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private));
        _kostRepositoryMock
            .Setup(r => r.DeleteAsync(kostId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _kostRepositoryMock.Verify(
            r => r.DeleteAsync(kostId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteAsync_EmptyKostId_ReturnsValidationFailureWithoutDeleting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));

        // Act
        var result = await _service.DeleteAsync(Guid.Empty, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutDeleting()
    {
        // Arrange
        SetupGuestUser();

        // Act
        var result = await _service.DeleteAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
    }

    [Test]
    public async Task DeleteAsync_DisallowedRole_ReturnsForbiddenWithoutDeleting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _kostRepositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteAsync_NonExistentKost_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task DeleteAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutDeleting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId: Guid.NewGuid(), PublicationStatus.Public));

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteAsync_RepositoryDeleteReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Public));
        _kostRepositoryMock
            .Setup(r => r.DeleteAsync(kostId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task RestoreAsync_ValidRequestAsOwningKostOwner_RestoresKostAndReturnsSuccess()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var deletedKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        deletedKost.DeletedAt = DateTime.UtcNow.AddDays(-1);

        var detailedKost = CreateDetailedKost(kostId, ownerId, PublicationStatus.Private);

        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedKost);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _kostRepositoryMock
            .Setup(r => r.RestoreAsync(
                kostId,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detailedKost);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(kostId);
        result.Message.Should().Be("Kost property restored successfully.");

        _kostRepositoryMock.Verify(
            r => r.RestoreAsync(
                kostId,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestCase(UserRole.Admin)]
    [TestCase(UserRole.HumanResources)]
    public async Task RestoreAsync_PrivilegedCallerForOtherOrUnownedKost_RestoresKostAndReturnsSuccess(
        UserRole role)
    {
        // Arrange
        var callerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var otherOwnerId = Guid.NewGuid();
        SetupCurrentUser(callerId, role.ToString());

        var deletedKost = CreateExistingKostForUpdate(kostId, otherOwnerId, PublicationStatus.Private);
        deletedKost.DeletedAt = DateTime.UtcNow.AddDays(-1);

        var detailedKost = CreateDetailedKost(kostId, otherOwnerId, PublicationStatus.Private);

        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedKost);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _kostRepositoryMock
            .Setup(r => r.RestoreAsync(
                kostId,
                callerId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detailedKost);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(kostId);

        _kostRepositoryMock.Verify(
            r => r.RestoreAsync(
                kostId,
                callerId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RestoreAsync_EmptyKostId_ReturnsValidationFailureWithoutRestoring()
    {
        // Act
        var result = await _service.RestoreAsync(Guid.Empty, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("Kost ID is required.");
        _kostRepositoryMock.Verify(
            r => r.RestoreAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RestoreAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutRestoring()
    {
        // Arrange
        SetupGuestUser();

        // Act
        var result = await _service.RestoreAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        result.Message.Should().Be("Authentication is required to restore a kost property.");
    }

    [Test]
    public async Task RestoreAsync_DisallowedRole_ReturnsForbiddenWithoutRestoring()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(userId, nameof(UserRole.User));

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        result.Message.Should().Be("You do not have permission to restore a kost property.");
        _kostRepositoryMock.Verify(
            r => r.RestoreAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RestoreAsync_NonExistentKost_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Kost property '{kostId}' was not found.");
    }

    [Test]
    public async Task RestoreAsync_KostNotDeleted_ReturnsConflict()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        var activeKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        activeKost.DeletedAt = null;

        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activeKost);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be($"Kost property '{kostId}' is not deleted.");
    }

    [Test]
    public async Task RestoreAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutRestoring()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var differentOwnerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var deletedKost = CreateExistingKostForUpdate(kostId, differentOwnerId, PublicationStatus.Private);
        deletedKost.DeletedAt = DateTime.UtcNow.AddDays(-1);

        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedKost);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        result.Message.Should().Be("You do not have permission to restore this kost property.");
        _kostRepositoryMock.Verify(
            r => r.RestoreAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task RestoreAsync_RepositoryRestoreReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var deletedKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        deletedKost.DeletedAt = DateTime.UtcNow.AddDays(-1);

        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedKost);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _kostRepositoryMock
            .Setup(r => r.RestoreAsync(
                kostId,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task RestoreAsync_HydratedKostMissingAfterRestore_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));

        var deletedKost = CreateExistingKostForUpdate(kostId, ownerId, PublicationStatus.Private);
        deletedKost.DeletedAt = DateTime.UtcNow.AddDays(-1);

        _kostRepositoryMock
            .Setup(r => r.GetByIdIncludingDeletedAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deletedKost);
        _officeRepositoryMock
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _kostRepositoryMock
            .Setup(r => r.RestoreAsync(
                kostId,
                ownerId,
                It.IsAny<DateTime>(),
                It.IsAny<IReadOnlyCollection<KostOfficeDistance>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _kostRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        // Act
        var result = await _service.RestoreAsync(kostId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Kost property '{kostId}' was not found.");
    }

    private void SetupGuestUser()
    {
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns((Guid?)null);
        _currentUserServiceMock.SetupGet(s => s.Roles).Returns([]);
    }

    private static KostProperty CreateDetailedKost(Guid kostId, Guid? ownerId, PublicationStatus status)
    {
        var activeOfficeId = Guid.NewGuid();
        var inactiveOfficeId = Guid.NewGuid();
        var standardRoomId = Guid.NewGuid();
        var deluxeRoomId = Guid.NewGuid();

        var wifi = new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" };
        var curfew = new Facility { Id = 17, Name = "Jam Malam", Category = FacilityCategory.Policy, IconName = "moon" };
        var ac = new Facility { Id = 1, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };

        return new KostProperty
        {
            Id = kostId,
            OwnerId = ownerId,
            Name = "Kost Melati",
            Description = "Bersih dan tenang",
            Type = KostType.Mixed,
            Address = "Jl. Soekarno Hatta No. 50, Salatiga",
            Latitude = -7.3545766m,
            Longitude = 110.5097915m,
            GmapsUrl = "https://maps.google.com/?q=-7.3545766,110.5097915",
            BasePriceMonthly = 900000m,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567890",
            Status = status,
            CreatedAt = DateTime.UtcNow,
            Images =
            [
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = "/images/Kosts/second.webp",
                    ThumbnailPath = "/images/Kosts/second-thumb.webp",
                    Caption = "Second",
                    DisplayOrder = 1
                },
                new KostImage
                {
                    Id = Guid.NewGuid(),
                    KostId = kostId,
                    ImagePath = "/images/Kosts/first.webp",
                    ThumbnailPath = "/images/Kosts/first-thumb.webp",
                    Caption = "First",
                    DisplayOrder = 0
                }
            ],
            KostFacilities =
            [
                new KostFacility { KostId = kostId, FacilityId = curfew.Id, Facility = curfew },
                new KostFacility { KostId = kostId, FacilityId = wifi.Id, Facility = wifi }
            ],
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = inactiveOfficeId,
                    DistanceMeters = 300,
                    Office = new Office
                    {
                        Id = inactiveOfficeId,
                        Name = "Inactive Office",
                        City = "Salatiga",
                        IsActive = false
                    }
                },
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = activeOfficeId,
                    DistanceMeters = 850,
                    Office = new Office
                    {
                        Id = activeOfficeId,
                        Name = "PT. Formulatrix Indonesia Salatiga",
                        City = "Salatiga",
                        IsActive = true
                    }
                }
            ],
            Rooms =
            [
                new Room
                {
                    Id = deluxeRoomId,
                    KostId = kostId,
                    Name = "Deluxe AC",
                    AvailableRooms = 2,
                    PriceMonthly = 1500000m,
                    Length = 3.5m,
                    Width = 4.0m,
                    Description = "Dengan AC"
                },
                new Room
                {
                    Id = standardRoomId,
                    KostId = kostId,
                    Name = "Standard",
                    AvailableRooms = 3,
                    PriceMonthly = 900000m,
                    Length = 3.0m,
                    Width = 3.0m,
                    Description = "Kipas angin",
                    Images =
                    [
                        new RoomImage
                        {
                            Id = Guid.NewGuid(),
                            RoomId = standardRoomId,
                            ImagePath = "/images/Rooms/second.webp",
                            ThumbnailPath = "/images/Rooms/second-thumb.webp",
                            Caption = "Second",
                            DisplayOrder = 1
                        },
                        new RoomImage
                        {
                            Id = Guid.NewGuid(),
                            RoomId = standardRoomId,
                            ImagePath = "/images/Rooms/first.webp",
                            ThumbnailPath = "/images/Rooms/first-thumb.webp",
                            Caption = "First",
                            DisplayOrder = 0
                        }
                    ],
                    RoomFacilities =
                    [
                        new RoomFacility { RoomId = standardRoomId, FacilityId = ac.Id, Facility = ac }
                    ]
                }
            ]
        };
    }

    private void SetupCurrentUser(Guid userId, string role)
    {
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(true);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns(userId);
        _currentUserServiceMock.SetupGet(s => s.Roles).Returns([role]);
        _currentUserServiceMock.Setup(s => s.IsInRole(role)).Returns(true);
    }

    private static KostProperty CreateExistingKostForUpdate(Guid kostId, Guid? ownerId, PublicationStatus status) =>
        new()
        {
            Id = kostId,
            OwnerId = ownerId,
            Name = "Kost Melati",
            Description = "Bersih dan tenang",
            Type = KostType.Mixed,
            Address = "Jl. Soekarno Hatta No. 50, Salatiga",
            Latitude = -7.3545766m,
            Longitude = 110.5097915m,
            GmapsUrl = "https://maps.google.com/?q=-7.3545766,110.5097915",
            BasePriceMonthly = 900000m,
            ContactName = "Bu Melati",
            ContactNumber = "6281234567890",
            Status = status,
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

    private static UpdateKostRequestDto CreateValidUpdateRequest(
        Guid? ownerId = null,
        string name = "Kost Melati Updated",
        string address = "Jl. Soekarno Hatta No. 51, Salatiga",
        decimal latitude = -7.3545766m,
        decimal longitude = 110.5097915m,
        IReadOnlyList<int>? facilityIds = null,
        IReadOnlyList<CreateKostImageDto>? images = null)
    {
        return new UpdateKostRequestDto
        {
            OwnerId = ownerId,
            Name = name,
            Description = "Bersih, tenang, dan strategis",
            Type = KostType.Female,
            Address = address,
            Latitude = latitude,
            Longitude = longitude,
            GmapsUrl = "https://maps.google.com/?q=-7.3545766,110.5097915",
            ContactName = "Ibu Melati",
            ContactNumber = "0812-3456-7890",
            FacilityIds = facilityIds ?? [3, 17],
            Images = images ??
            [
                new CreateKostImageDto
                {
                    ImagePath = $"/images/kosts/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/kosts/{ValidHexIdA}_thumb.webp",
                    Caption = "Depan",
                    DisplayOrder = 0
                },
                new CreateKostImageDto
                {
                    ImagePath = $"/images/temp/kosts/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/temp/kosts/{ValidHexIdB}_thumb.webp",
                    Caption = "Parkiran",
                    DisplayOrder = 1
                }
            ]
        };
    }

    private static string PromoteTestPath(string path) =>
        path.StartsWith("/images/temp/kosts/", StringComparison.Ordinal)
            ? "/images/kosts/" + path["/images/temp/kosts/".Length..]
            : path;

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
                    ImagePath = $"/images/temp/kosts/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/temp/kosts/{ValidHexIdA}_thumb.webp",
                    Caption = "Kamar",
                    DisplayOrder = 1
                },
                new CreateKostImageDto
                {
                    ImagePath = $"/images/temp/kosts/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/temp/kosts/{ValidHexIdB}_thumb.webp",
                    Caption = "Depan",
                    DisplayOrder = 0
                }
            ]
        };
    }

    [Test]
    public async Task GetManagedAsync_UnauthenticatedCaller_ReturnsUnauthorizedFailure()
    {
        // Arrange
        _currentUserServiceMock.Setup(s => s.IsAuthenticated).Returns(false);
        _currentUserServiceMock.Setup(s => s.UserId).Returns((Guid?)null);

        // Act
        var result = await _service.GetManagedAsync(new ManageKostFilterQueryDto());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        _kostRepositoryMock.Verify(
            r =>
                r.GetManagedPagedAsync(
                    It.IsAny<ManageKostFilterQueryDto>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [TestCase(nameof(UserRole.User))]
    public async Task GetManagedAsync_NonPrivilegedRole_ReturnsForbiddenFailure(string role)
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), role);

        // Act
        var result = await _service.GetManagedAsync(new ManageKostFilterQueryDto());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r =>
                r.GetManagedPagedAsync(
                    It.IsAny<ManageKostFilterQueryDto>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [Test]
    public async Task GetManagedAsync_InvalidQuery_ReturnsValidationFailure()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        var query = new ManageKostFilterQueryDto(PageNumber: 0);

        // Act
        var result = await _service.GetManagedAsync(query);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r =>
                r.GetManagedPagedAsync(
                    It.IsAny<ManageKostFilterQueryDto>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }

    [TestCase(nameof(UserRole.Admin))]
    [TestCase(nameof(UserRole.HumanResources))]
    public async Task GetManagedAsync_PrivilegedRoleWithValidQuery_NormalizesAndReturnsPagedResult(string role)
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), role);
        var query = new ManageKostFilterQueryDto(SearchTerm: "  Mawar  ", SortBy: "  NAME_ASC  ");
        var expected = new PagedResult<ManagedKostItemDto>
        {
            Items =
            [
                new ManagedKostItemDto(
                    Guid.NewGuid(),
                    "Kost Mawar",
                    KostType.Female,
                    "Jl. Mawar",
                    -7.485552m,
                    110.218137m,
                    1000000m,
                    "/images/kosts/thumb.webp",
                    3,
                    1,
                    PublicationStatus.Private,
                    null,
                    null,
                    null,
                    string.Empty,
                    null,
                    DateTime.UtcNow,
                    null,
                    false
                )
            ],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 1
        };

        ManageKostFilterQueryDto? capturedFilter = null;
        Guid? capturedOwnerId = null;
        _kostRepositoryMock
            .Setup(r =>
                r.GetManagedPagedAsync(
                    It.IsAny<ManageKostFilterQueryDto>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Callback<ManageKostFilterQueryDto, Guid?, CancellationToken>(
                (f, o, _) =>
                {
                    capturedFilter = f;
                    capturedOwnerId = o;
                }
            )
            .ReturnsAsync(expected);

        // Act
        var result = await _service.GetManagedAsync(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(expected);
        capturedFilter.Should().NotBeNull();
        capturedFilter!.SearchTerm.Should().Be("Mawar");
        capturedFilter.SortBy.Should().Be("name_asc");
        capturedOwnerId.Should().BeNull();
    }

    [Test]
    public async Task GetManagedAsync_KostOwnerCaller_ScopesRepositoryQueryToOwnUserId()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        var expected = new PagedResult<ManagedKostItemDto>
        {
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 0
        };

        Guid? capturedOwnerId = null;
        _kostRepositoryMock
            .Setup(r =>
                r.GetManagedPagedAsync(
                    It.IsAny<ManageKostFilterQueryDto>(),
                    It.IsAny<Guid?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Callback<ManageKostFilterQueryDto, Guid?, CancellationToken>(
                (_, o, _) => capturedOwnerId = o
            )
            .ReturnsAsync(expected);

        // Act
        var result = await _service.GetManagedAsync(new ManageKostFilterQueryDto());

        // Assert
        result.IsSuccess.Should().BeTrue();
        capturedOwnerId.Should().Be(ownerId);
    }

    [Test]
    public async Task GetManageSummaryAsync_UnauthenticatedUser_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns((Guid?)null);

        // Act
        var result = await _service.GetManageSummaryAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        _kostRepositoryMock.Verify(
            r => r.GetManageSummaryAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Test]
    public async Task GetManageSummaryAsync_UnauthorizedRole_ReturnsForbidden()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));

        // Act
        var result = await _service.GetManageSummaryAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.GetManageSummaryAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [TestCase(nameof(UserRole.Admin))]
    [TestCase(nameof(UserRole.HumanResources))]
    public async Task GetManageSummaryAsync_PrivilegedCaller_CallsRepositoryWithNullOwnerId(string role)
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetupCurrentUser(userId, role);
        var expectedSummary = new ManageKostSummaryDto(TotalKosts: 10, PublicCount: 6);

        _kostRepositoryMock
            .Setup(r => r.GetManageSummaryAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedSummary);

        // Act
        var result = await _service.GetManageSummaryAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be(expectedSummary);
        _kostRepositoryMock.Verify(
            r => r.GetManageSummaryAsync(null, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task GetManageSummaryAsync_KostOwnerCaller_CallsRepositoryWithOwnerId()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        var expectedSummary = new ManageKostSummaryDto(TotalKosts: 3, PublicCount: 2);

        _kostRepositoryMock
            .Setup(r => r.GetManageSummaryAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedSummary);

        // Act
        var result = await _service.GetManageSummaryAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be(expectedSummary);
        _kostRepositoryMock.Verify(
            r => r.GetManageSummaryAsync(ownerId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));

        // Act
        var act = () =>
            _service.UpdateHrRecommendationAsync(
                Guid.NewGuid(),
                null!,
                CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
        _kostRepositoryMock.Verify(
            r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_UnauthenticatedCaller_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            Guid.NewGuid(),
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        _kostRepositoryMock.Verify(
            r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_KostOwnerCaller_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            Guid.NewGuid(),
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_EmptyId_ReturnsValidationWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            Guid.Empty,
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _kostRepositoryMock.Verify(
            r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_IsRecommendedMissing_ReturnsValidationWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = null };

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            Guid.NewGuid(),
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("IsRecommended is required.");
        _kostRepositoryMock.Verify(
            r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestCase(nameof(UserRole.Admin), true)]
    [TestCase(nameof(UserRole.HumanResources), true)]
    [TestCase(nameof(UserRole.Admin), false)]
    [TestCase(nameof(UserRole.HumanResources), false)]
    public async Task UpdateHrRecommendationAsync_PrivilegedCaller_PersistsFlagAndReturnsUpdatedRecommendation(
        string role,
        bool isRecommended)
    {
        // Arrange
        var kostId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetupCurrentUser(userId, role);
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = isRecommended };

        _kostRepositoryMock
            .Setup(r => r.UpdateHrRecommendationAsync(
                kostId,
                isRecommended,
                userId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            kostId,
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(kostId);
        result.Data.IsRecommended.Should().Be(isRecommended);
        result.Data.UpdatedByUserId.Should().Be(userId);
        result.Data.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        _kostRepositoryMock.Verify(
            r => r.UpdateHrRecommendationAsync(
                kostId,
                isRecommended,
                userId,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_KostDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };

        _kostRepositoryMock
            .Setup(r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            kostId,
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateHrRecommendationAsync_RepositoryThrowsConcurrencyConflict_ReturnsConflict()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        var request = new UpdateKostRecommendationRequestDto { IsRecommended = true };

        _kostRepositoryMock
            .Setup(r => r.UpdateHrRecommendationAsync(
                It.IsAny<Guid>(),
                It.IsAny<bool>(),
                It.IsAny<Guid>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConcurrencyConflictException("The kost property has been modified by another user."));

        // Act
        var result = await _service.UpdateHrRecommendationAsync(
            kostId,
            request,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
    }
}
