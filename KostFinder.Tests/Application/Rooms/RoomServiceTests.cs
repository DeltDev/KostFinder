using AutoMapper;
using FluentAssertions;
using FluentValidation;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Mappings;
using KostFinder.Application.Services;
using KostFinder.Application.Validators.Rooms;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using Moq;

namespace KostFinder.Tests.Application.Rooms;

[TestFixture]
public class RoomServiceTests
{
    private const string ValidHexIdA = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidHexIdB = "1a2b3c4d5e6f708192a3b4c5d6e7f809";

    private IValidator<CreateRoomRequestDto> _validator = null!;
    private IValidator<UpdateRoomRequestDto> _updateValidator = null!;
    private IValidator<UpdateRoomAvailabilityRequestDto> _updateAvailabilityValidator = null!;
    private Mock<IKostRepository> _kostRepositoryMock = null!;
    private Mock<IRoomRepository> _roomRepositoryMock = null!;
    private Mock<IFacilityRepository> _facilityRepositoryMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private IMapper _mapper = null!;
    private RoomService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateRoomRequestDtoValidator();
        _updateValidator = new UpdateRoomRequestDtoValidator();
        _updateAvailabilityValidator = new UpdateRoomAvailabilityRequestDtoValidator();
        _kostRepositoryMock = new Mock<IKostRepository>();
        _roomRepositoryMock = new Mock<IRoomRepository>();
        _facilityRepositoryMock = new Mock<IFacilityRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _fileStorageServiceMock = new Mock<IFileStorageService>();

        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "rooms",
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

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<RoomMappingProfile>());
        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _service = new RoomService(
            _validator,
            _updateValidator,
            _updateAvailabilityValidator,
            _kostRepositoryMock.Object,
            _roomRepositoryMock.Object,
            _facilityRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _fileStorageServiceMock.Object,
            _mapper);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsKostOwner_PersistsRoomAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        var facilities = new List<Facility>
        {
            new() { Id = 1, Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" },
            new() { Id = 2, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }
        };

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Deluxe AC", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(facilities);

        Room? persistedRoom = null;
        _roomRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .Callback<Room, Guid, CancellationToken>((room, _, _) => persistedRoom = room)
            .Returns(Task.CompletedTask);

        var request = CreateValidRequest(kostId: kostId, name: "  Deluxe AC  ");

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.KostId.Should().Be(kostId);
        result.Data.Name.Should().Be("Deluxe AC");
        result.Data.AvailableRooms.Should().Be(3);
        result.Data.PriceMonthly.Should().Be(1500000m);
        result.Data.Length.Should().Be(3.50m);
        result.Data.Width.Should().Be(4.00m);
        result.Data.Facilities.Should().HaveCount(2);
        result.Data.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        result.Data.Images[0].ImagePath.Should().Be($"/images/rooms/{ValidHexIdB}.webp");
        result.Data.Images[0].ThumbnailPath.Should().Be($"/images/rooms/{ValidHexIdB}_thumb.webp");

        persistedRoom.Should().NotBeNull();
        persistedRoom!.KostId.Should().Be(kostId);
        persistedRoom.RoomFacilities.Should().HaveCount(2);
        persistedRoom.Images.Should().HaveCount(2);

        _fileStorageServiceMock.Verify(
            s => s.PromoteTempImagesAsync(
                "rooms",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateAsync_TempImagePromotionFails_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 1, Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" },
                new Facility { Id = 2, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }
            ]);
        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "rooms",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Temporary image was not found.",
                ServiceErrorType.Validation));

        var request = CreateValidRequest(kostId: kostId);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_AddFailsAfterImagePromotion_RestoresPromotedImagesAndRethrows()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 1, Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" },
                new Facility { Id = 2, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }
            ]);
        _roomRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.RestoreTempImagesAsync(
                "rooms",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var images = new List<CreateRoomImageDto>
        {
            new()
            {
                ImagePath = $"/images/temp/rooms/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/temp/rooms/{ValidHexIdA}_thumb.webp",
                Caption = "Kamar mandi",
                DisplayOrder = 1
            },
            new()
            {
                ImagePath = $"/images/temp/rooms/{ValidHexIdB}.webp",
                ThumbnailPath = $"/images/temp/rooms/{ValidHexIdB}_thumb.webp",
                Caption = "Area tidur",
                DisplayOrder = 0
            }
        };
        var request = CreateValidRequest(kostId: kostId, images: images);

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
    public async Task UpdateAsync_UpdateFailsAfterImagePromotion_RestoresPromotedImagesAndRethrows()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(
                kostId,
                "Deluxe AC Updated",
                roomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 1, Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" },
                new Facility { Id = 2, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }
            ]);
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The database is unavailable."));

        IReadOnlyCollection<string>? restoredPaths = null;
        _fileStorageServiceMock
            .Setup(s => s.RestoreTempImagesAsync(
                "rooms",
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, IEnumerable<string>, CancellationToken>(
                (_, paths, _) => restoredPaths = paths.ToList())
            .ReturnsAsync(ServiceResult<int>.Success(4));

        var images = new List<CreateRoomImageDto>
        {
            new()
            {
                ImagePath = $"/images/temp/rooms/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/temp/rooms/{ValidHexIdA}_thumb.webp",
                Caption = "Kamar mandi",
                DisplayOrder = 1
            },
            new()
            {
                ImagePath = $"/images/temp/rooms/{ValidHexIdB}.webp",
                ThumbnailPath = $"/images/temp/rooms/{ValidHexIdB}_thumb.webp",
                Caption = "Area tidur",
                DisplayOrder = 0
            }
        };
        var request = CreateValidUpdateRequest(images: images);

        // Act
        var act = () => _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        restoredPaths.Should().BeEquivalentTo(images.SelectMany(image => new[]
        {
            PromoteTestPath(image.ImagePath),
            PromoteTestPath(image.ThumbnailPath)
        }));
    }

    [Test]
    public async Task CreateAsync_NullAndWhitespaceDescription_DefaultsToEmptyString()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Room? persistedRoom = null;
        _roomRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .Callback<Room, Guid, CancellationToken>((room, _, _) => persistedRoom = room)
            .Returns(Task.CompletedTask);

        var request = CreateValidRequest(kostId: kostId, description: null!, facilityIds: [], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Description.Should().Be(string.Empty);
        persistedRoom!.Description.Should().Be(string.Empty);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsAdminForOtherOwnersKost_PersistsRoom()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var otherOwnerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(adminId, nameof(UserRole.Admin));
        SetupKost(kostId, otherOwnerId, PublicationStatus.Private);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidRequest(kostId: kostId, facilityIds: [], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), adminId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateAsync_ValidRequestAsHumanResourcesForPrivateKost_PersistsRoom()
    {
        // Arrange
        var hrId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(hrId, nameof(UserRole.HumanResources));
        SetupKost(kostId, null, PublicationStatus.Private);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidRequest(kostId: kostId, facilityIds: [], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), hrId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateAsync_EmptyKostId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidRequest(kostId: Guid.Empty);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Kost ID is required.");
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_InvalidDto_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidRequest(name: "", priceMonthly: 0m);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_NonPrivilegedUserRole_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));
        var request = CreateValidRequest();

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _kostRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_NonExistentKostId_ReturnsNotFoundWithoutPersisting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((KostProperty?)null);

        var request = CreateValidRequest(kostId: kostId);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_KostOwnerDoesNotOwnKost_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        SetupKost(kostId, Guid.NewGuid(), PublicationStatus.Public);

        var request = CreateValidRequest(kostId: kostId);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_KostOwnerTargetsUnownedKost_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        SetupKost(kostId, null, PublicationStatus.Public);

        var request = CreateValidRequest(kostId: kostId);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_DuplicateRoomNameInSameKost_ReturnsConflictWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Deluxe AC", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = CreateValidRequest(kostId: kostId, name: "Deluxe AC");

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_NonExistentFacilityId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 1, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }]);

        var request = CreateValidRequest(kostId: kostId, facilityIds: [1, 999]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("999");
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_NonRoomCategoryFacilitySelected_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 1, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" },
                new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }
            ]);

        var request = CreateValidRequest(kostId: kostId, facilityIds: [1, 3]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("Wi-Fi");
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_DuplicateFacilityIds_DeduplicatesBeforePersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 1, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }]);

        Room? persistedRoom = null;
        _roomRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .Callback<Room, Guid, CancellationToken>((room, _, _) => persistedRoom = room)
            .Returns(Task.CompletedTask);

        var request = CreateValidRequest(kostId: kostId, facilityIds: [1, 1, 1], images: []);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedRoom!.RoomFacilities.Should().ContainSingle(rf => rf.FacilityId == 1);
    }

    [Test]
    public async Task CreateAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act
        var act = async () => await _service.CreateAsync(null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task CreateAsync_NullImageCaptionAndEmptyFacilities_CoercesCaptionAndSkipsFacilityLookup()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Private);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidRequest(
            kostId: kostId,
            facilityIds: [],
            images:
            [
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/temp/rooms/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/temp/rooms/{ValidHexIdB}_thumb.webp",
                    Caption = null!,
                    DisplayOrder = 0
                }
            ]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.UpdatedAt.Should().BeNull();
        result.Data.Images.Should().ContainSingle().Which.Caption.Should().Be(string.Empty);
        _facilityRepositoryMock.Verify(
            r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task CreateAsync_PolicyOrEnvironmentFacilitySelected_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        SetupKost(kostId, ownerId, PublicationStatus.Public);

        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 14, Name = "CCTV", Category = FacilityCategory.Environment, IconName = "cctv" },
                new Facility { Id = 17, Name = "Jam Malam", Category = FacilityCategory.Policy, IconName = "moon" }
            ]);

        var request = CreateValidRequest(kostId: kostId, facilityIds: [14, 17]);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("CCTV").And.Contain("Jam Malam");
        _roomRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetByIdAsync_PublishedKostRoomAsGuest_ReturnsDetailWithOrderedImagesAndFacilities()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupGuestUser();

        var room = CreateDetailedRoom(roomId, kostId, ownerId: Guid.NewGuid(), PublicationStatus.Public);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(room);

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(roomId);
        result.Data.KostId.Should().Be(kostId);
        result.Data.Name.Should().Be("Deluxe AC");
        result.Data.AvailableRooms.Should().Be(3);
        result.Data.PriceMonthly.Should().Be(1500000m);
        result.Data.Length.Should().Be(3.50m);
        result.Data.Width.Should().Be(4.00m);
        result.Data.Images.Select(i => i.DisplayOrder).Should().ContainInOrder(0, 1);
        result.Data.Images[0].ImagePath.Should().Be("/images/temp/rooms/first.webp");
        result.Data.Facilities.Select(f => f.Name).Should().ContainInOrder("AC", "Kamar Mandi Dalam");
    }

    [Test]
    public async Task GetByIdAsync_DraftKostRoomAsOwningKostOwner_ReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(roomId);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostRoomAsAdmin_ReturnsDetail()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(roomId);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostRoomAsHumanResources_ReturnsDetail()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: null, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(roomId);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostRoomAsGuest_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupGuestUser();
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostRoomAsDifferentKostOwner_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_DraftKostRoomAsUserRoleMatchingOwnerId_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(userId, nameof(UserRole.User));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: userId, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostRoomAsOwningKostOwner_ReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(roomId);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostRoomAsAdmin_ReturnsDetail()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(roomId);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostRoomAsHumanResources_ReturnsDetail()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.HumanResources));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: null, PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(roomId);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostRoomAsGuest_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupGuestUser();
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_ArchivedKostRoomAsDifferentKostOwner_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task GetByIdAsync_MissingParentKost_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        var room = CreateDetailedRoom(roomId, Guid.NewGuid(), ownerId: null, PublicationStatus.Public);
        room.Kost = null;

        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(room);

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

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
        _roomRepositoryMock.Verify(
            r => r.GetByIdWithDetailsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetByIdAsync_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Room?)null);

        // Act
        var result = await _service.GetByIdAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_ValidRequestAsOwningKostOwner_UpdatesAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.UpdateAvailabilityAsync(roomId, 0, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var updatedDetail = CreateDetailedRoom(roomId, kostId, ownerId, PublicationStatus.Public);
        updatedDetail.AvailableRooms = 0;
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedDetail);

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 0 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.AvailableRooms.Should().Be(0);
        _roomRepositoryMock.Verify(
            r => r.UpdateAvailabilityAsync(roomId, 0, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_ArchivedKostAsOwningKostOwner_UpdatesAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Private));
        _roomRepositoryMock
            .Setup(r => r.UpdateAvailabilityAsync(roomId, 5, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var updatedDetail = CreateDetailedRoom(roomId, kostId, ownerId, PublicationStatus.Private);
        updatedDetail.AvailableRooms = 5;
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedDetail);

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 5 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.AvailableRooms.Should().Be(5);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_ValidRequestAsAdminForOtherOwnersKost_UpdatesAndReturnsDetail()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, Guid.NewGuid(), PublicationStatus.Private));
        _roomRepositoryMock
            .Setup(r => r.UpdateAvailabilityAsync(roomId, 4, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, kostId, Guid.NewGuid(), PublicationStatus.Private));

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 4 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Test]
    public async Task UpdateAvailabilityAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act
        var act = async () => await _service.UpdateAvailabilityAsync(Guid.NewGuid(), null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task UpdateAvailabilityAsync_EmptyRoomId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            Guid.Empty,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _roomRepositoryMock.Verify(
            r => r.UpdateAvailabilityAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_NegativeAvailableRooms_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            Guid.NewGuid(),
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = -1 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _roomRepositoryMock.Verify(
            r => r.UpdateAvailabilityAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_UnauthenticatedUser_ReturnsUnauthorizedWithoutPersisting()
    {
        // Arrange
        SetupGuestUser();

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            Guid.NewGuid(),
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_DisallowedRole_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            Guid.NewGuid(),
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_NonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Room?)null);

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateAvailabilityAsync_RepositoryUpdateReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.UpdateAvailabilityAsync(roomId, 2, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Room '{roomId}' was not found.");
    }

    [Test]
    public async Task UpdateAvailabilityAsync_HydratedRoomMissingAfterUpdate_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.UpdateAvailabilityAsync(roomId, 2, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Room?)null);

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Room '{roomId}' was not found.");
    }

    [Test]
    public async Task UpdateAvailabilityAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, Guid.NewGuid(), Guid.NewGuid(), PublicationStatus.Public));

        // Act
        var result = await _service.UpdateAvailabilityAsync(
            roomId,
            new UpdateRoomAvailabilityRequestDto { AvailableRooms = 2 },
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _roomRepositoryMock.Verify(
            r => r.UpdateAvailabilityAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_ValidRequestAsOwningKostOwner_UpdatesRoomAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Deluxe AC Updated", roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([
                new Facility { Id = 1, Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" },
                new Facility { Id = 2, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" }
            ]);

        Room? persistedRoom = null;
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .Callback<Room, Guid, CancellationToken>((room, _, _) => persistedRoom = room)
            .ReturnsAsync(true);

        var hydratedRoom = CreateDetailedRoom(roomId, kostId, ownerId, PublicationStatus.Public);
        hydratedRoom.Name = "Deluxe AC Updated";
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(hydratedRoom);

        var request = CreateValidUpdateRequest(name: "  Deluxe AC Updated  ", facilityIds: [1, 1, 2]);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Name.Should().Be("Deluxe AC Updated");

        persistedRoom.Should().NotBeNull();
        persistedRoom!.Id.Should().Be(roomId);
        persistedRoom.KostId.Should().Be(kostId);
        persistedRoom.Name.Should().Be("Deluxe AC Updated");
        persistedRoom.UpdatedAt.Should().NotBeNull();
        persistedRoom.RoomFacilities.Should().HaveCount(2);
        persistedRoom.Images.Should().HaveCount(2);
    }

    [Test]
    public async Task UpdateAsync_ArchivedKostAsOwningKostOwner_UpdatesRoomAndReturnsDetail()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Private));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Deluxe AC", roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, kostId, ownerId, PublicationStatus.Private));

        var request = CreateValidUpdateRequest(name: "Deluxe AC", facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _roomRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateAsync_ValidRequestAsAdminForOtherOwnersKost_UpdatesRoom()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(adminId, nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, Guid.NewGuid(), PublicationStatus.Private));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, kostId, null, PublicationStatus.Private));

        var request = CreateValidUpdateRequest(facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _roomRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Room>(), adminId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task UpdateAsync_NullAndWhitespaceDescription_DefaultsToEmptyString()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Room? persistedRoom = null;
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .Callback<Room, Guid, CancellationToken>((room, _, _) => persistedRoom = room)
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, kostId, ownerId, PublicationStatus.Public));

        var request = CreateValidUpdateRequest(description: null!, facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedRoom!.Description.Should().Be(string.Empty);
    }

    [Test]
    public async Task UpdateAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act
        var act = async () => await _service.UpdateAsync(Guid.NewGuid(), null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task UpdateAsync_EmptyRoomId_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));

        // Act
        var result = await _service.UpdateAsync(Guid.Empty, CreateValidUpdateRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _roomRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_InvalidDto_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        var request = CreateValidUpdateRequest(name: "", priceMonthly: 0m);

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

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), CreateValidUpdateRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
    }

    [Test]
    public async Task UpdateAsync_DisallowedRole_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), CreateValidUpdateRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Test]
    public async Task UpdateAsync_NonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Room?)null);

        // Act
        var result = await _service.UpdateAsync(roomId, CreateValidUpdateRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task UpdateAsync_RepositoryUpdateReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Deluxe AC Updated", roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = CreateValidUpdateRequest(facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Room '{roomId}' was not found.");
    }

    [Test]
    public async Task UpdateAsync_HydratedRoomMissingAfterUpdate_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Deluxe AC Updated", roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Room?)null);

        var request = CreateValidUpdateRequest(facilityIds: [], images: []);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Room '{roomId}' was not found.");
    }

    [Test]
    public async Task UpdateAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutPersisting()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, Guid.NewGuid(), Guid.NewGuid(), PublicationStatus.Public));

        // Act
        var result = await _service.UpdateAsync(roomId, CreateValidUpdateRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _roomRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_DuplicateRoomNameInSameKost_ReturnsConflictWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, "Standard", roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateAsync(roomId, CreateValidUpdateRequest(name: "Standard"), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        _roomRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UpdateAsync_NonRoomCategoryFacilitySelected_ReturnsValidationFailureWithoutPersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _facilityRepositoryMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Facility { Id = 3, Name = "Wi-Fi", Category = FacilityCategory.Shared, IconName = "wifi" }]);

        // Act
        var result = await _service.UpdateAsync(roomId, CreateValidUpdateRequest(facilityIds: [3]), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("Wi-Fi");
    }

    [Test]
    public async Task UpdateAsync_MixedTempAndPermanentImages_PromotesTempImagesBeforePersisting()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Room? persistedRoom = null;
        _roomRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Room>(), ownerId, It.IsAny<CancellationToken>()))
            .Callback<Room, Guid, CancellationToken>((room, _, _) => persistedRoom = room)
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateDetailedRoom(roomId, kostId, ownerId, PublicationStatus.Public));

        var request = CreateValidUpdateRequest(
            facilityIds: [],
            images:
            [
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/temp/rooms/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/temp/rooms/{ValidHexIdA}_thumb.webp",
                    Caption = "New upload",
                    DisplayOrder = 0
                },
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/rooms/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/rooms/{ValidHexIdB}_thumb.webp",
                    Caption = "Existing permanent",
                    DisplayOrder = 1
                }
            ]);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        persistedRoom.Should().NotBeNull();
        persistedRoom!.Images.Select(i => i.ImagePath).Should().ContainInOrder(
            $"/images/rooms/{ValidHexIdA}.webp",
            $"/images/rooms/{ValidHexIdB}.webp");
        persistedRoom.Images.Select(i => i.ThumbnailPath).Should().ContainInOrder(
            $"/images/rooms/{ValidHexIdA}_thumb.webp",
            $"/images/rooms/{ValidHexIdB}_thumb.webp");
        _fileStorageServiceMock.Verify(
            s => s.PromoteTempImagesAsync(
                "rooms",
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
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.ExistsByNameAsync(kostId, It.IsAny<string>(), roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _fileStorageServiceMock
            .Setup(s => s.PromoteTempImagesAsync(
                "rooms",
                It.IsAny<IReadOnlyList<ImagePathPairDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                "Temporary image was not found.",
                ServiceErrorType.Validation));

        var request = CreateValidUpdateRequest(facilityIds: []);

        // Act
        var result = await _service.UpdateAsync(roomId, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _roomRepositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Room>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteAsync_ValidRequestAsOwningKostOwner_DeletesRoomAndReturnsSuccess()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, Guid.NewGuid(), ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.DeleteAsync(roomId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        _roomRepositoryMock.Verify(
            r => r.DeleteAsync(roomId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteAsync_ArchivedKostAsOwningKostOwner_DeletesRoomAndReturnsSuccess()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, Guid.NewGuid(), ownerId, PublicationStatus.Private));
        _roomRepositoryMock
            .Setup(r => r.DeleteAsync(roomId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Test]
    public async Task DeleteAsync_ValidRequestAsHumanResourcesForUnownedKost_DeletesRoomAndReturnsSuccess()
    {
        // Arrange
        var hrId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(hrId, nameof(UserRole.HumanResources));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, Guid.NewGuid(), null, PublicationStatus.Private));
        _roomRepositoryMock
            .Setup(r => r.DeleteAsync(roomId, hrId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _roomRepositoryMock.Verify(
            r => r.DeleteAsync(roomId, hrId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task DeleteAsync_EmptyRoomId_ReturnsValidationFailureWithoutDeleting()
    {
        // Arrange
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));

        // Act
        var result = await _service.DeleteAsync(Guid.Empty, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        _roomRepositoryMock.Verify(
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
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.User));

        // Act
        var result = await _service.DeleteAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
    }

    [Test]
    public async Task DeleteAsync_NonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.Admin));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Room?)null);

        // Act
        var result = await _service.DeleteAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task DeleteAsync_RepositoryDeleteReturnsFalse_ReturnsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        SetupCurrentUser(ownerId, nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, kostId, ownerId, PublicationStatus.Public));
        _roomRepositoryMock
            .Setup(r => r.DeleteAsync(roomId, ownerId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Be($"Room '{roomId}' was not found.");
    }

    [Test]
    public async Task DeleteAsync_KostOwnerNotOwningKost_ReturnsForbiddenWithoutDeleting()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        SetupCurrentUser(Guid.NewGuid(), nameof(UserRole.KostOwner));
        _roomRepositoryMock
            .Setup(r => r.GetByIdWithKostAsync(roomId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateRoomWithKost(roomId, Guid.NewGuid(), Guid.NewGuid(), PublicationStatus.Public));

        // Act
        var result = await _service.DeleteAsync(roomId, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        _roomRepositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static Room CreateRoomWithKost(Guid roomId, Guid kostId, Guid? ownerId, PublicationStatus kostStatus) =>
        new()
        {
            Id = roomId,
            KostId = kostId,
            Name = "Deluxe AC",
            AvailableRooms = 3,
            PriceMonthly = 1500000m,
            Kost = new KostProperty
            {
                Id = kostId,
                OwnerId = ownerId,
                Status = kostStatus,
                Name = "Kost Melati",
                BasePriceMonthly = 1500000m
            }
        };

    private static UpdateRoomRequestDto CreateValidUpdateRequest(
        string name = "Deluxe AC Updated",
        int availableRooms = 3,
        decimal priceMonthly = 1650000m,
        decimal? length = 3.50m,
        decimal? width = 4.00m,
        string description = "Kamar bersih dan nyaman.",
        IReadOnlyList<int>? facilityIds = null,
        IReadOnlyList<CreateRoomImageDto>? images = null)
    {
        return new UpdateRoomRequestDto
        {
            Name = name,
            AvailableRooms = availableRooms,
            PriceMonthly = priceMonthly,
            Length = length,
            Width = width,
            Description = description,
            FacilityIds = facilityIds ?? [1, 2],
            Images = images ??
            [
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/rooms/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/rooms/{ValidHexIdA}_thumb.webp",
                    Caption = "Kamar mandi",
                    DisplayOrder = 1
                },
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/rooms/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/rooms/{ValidHexIdB}_thumb.webp",
                    Caption = "Area tidur",
                    DisplayOrder = 0
                }
            ]
        };
    }

    private void SetupGuestUser()
    {
        _currentUserServiceMock.SetupGet(s => s.IsAuthenticated).Returns(false);
        _currentUserServiceMock.SetupGet(s => s.UserId).Returns((Guid?)null);
        _currentUserServiceMock.SetupGet(s => s.Roles).Returns([]);
    }

    private static Room CreateDetailedRoom(Guid roomId, Guid kostId, Guid? ownerId, PublicationStatus kostStatus)
    {
        var bath = new Facility { Id = 1, Name = "Kamar Mandi Dalam", Category = FacilityCategory.Room, IconName = "bath" };
        var ac = new Facility { Id = 2, Name = "AC", Category = FacilityCategory.Room, IconName = "air-vent" };

        return new Room
        {
            Id = roomId,
            KostId = kostId,
            Name = "Deluxe AC",
            AvailableRooms = 3,
            PriceMonthly = 1500000m,
            Length = 3.50m,
            Width = 4.00m,
            Description = "Kamar bersih dan nyaman.",
            CreatedAt = DateTime.UtcNow,
            Kost = new KostProperty
            {
                Id = kostId,
                OwnerId = ownerId,
                Status = kostStatus,
                Name = "Kost Melati"
            },
            Images =
            [
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/temp/rooms/second.webp",
                    ThumbnailPath = "/images/temp/rooms/second-thumb.webp",
                    Caption = "Second",
                    DisplayOrder = 1
                },
                new RoomImage
                {
                    Id = Guid.NewGuid(),
                    RoomId = roomId,
                    ImagePath = "/images/temp/rooms/first.webp",
                    ThumbnailPath = "/images/temp/rooms/first-thumb.webp",
                    Caption = "First",
                    DisplayOrder = 0
                }
            ],
            RoomFacilities =
            [
                new RoomFacility { RoomId = roomId, FacilityId = bath.Id, Facility = bath },
                new RoomFacility { RoomId = roomId, FacilityId = ac.Id, Facility = ac }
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

    private void SetupKost(Guid kostId, Guid? ownerId, PublicationStatus status)
    {
        _kostRepositoryMock
            .Setup(r => r.GetByIdAsync(kostId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KostProperty
            {
                Id = kostId,
                OwnerId = ownerId,
                Status = status,
                Name = "Kost Melati",
                BasePriceMonthly = 1000000m
            });
    }

    private static CreateRoomRequestDto CreateValidRequest(
        Guid? kostId = null,
        string name = "Deluxe AC",
        int availableRooms = 3,
        decimal priceMonthly = 1500000m,
        decimal? length = 3.50m,
        decimal? width = 4.00m,
        string description = "Kamar bersih dan nyaman.",
        IReadOnlyList<int>? facilityIds = null,
        IReadOnlyList<CreateRoomImageDto>? images = null)
    {
        return new CreateRoomRequestDto
        {
            KostId = kostId ?? Guid.NewGuid(),
            Name = name,
            AvailableRooms = availableRooms,
            PriceMonthly = priceMonthly,
            Length = length,
            Width = width,
            Description = description,
            FacilityIds = facilityIds ?? [1, 2],
            Images = images ??
            [
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/temp/rooms/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/temp/rooms/{ValidHexIdA}_thumb.webp",
                    Caption = "Kamar mandi",
                    DisplayOrder = 1
                },
                new CreateRoomImageDto
                {
                    ImagePath = $"/images/temp/rooms/{ValidHexIdB}.webp",
                    ThumbnailPath = $"/images/temp/rooms/{ValidHexIdB}_thumb.webp",
                    Caption = "Area tidur",
                    DisplayOrder = 0
                }
            ]
        };
    }

    private static string PromoteTestPath(string path)
    {
        const string tempPrefix = "/images/temp/rooms/";
        const string permanentPrefix = "/images/rooms/";
        if (path.StartsWith(tempPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return permanentPrefix + path[tempPrefix.Length..];
        }

        if (path.StartsWith(permanentPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return permanentPrefix + path[permanentPrefix.Length..];
        }

        return path;
    }
}
