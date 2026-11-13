using FluentAssertions;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Validators.Rooms;

namespace KostFinder.Tests.Validators.Rooms;

[TestFixture]
public class CreateRoomRequestDtoValidatorTests
{
    private const string ValidHexId = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidTempImagePath = $"/images/temp/rooms/{ValidHexId}.webp";
    private const string ValidTempThumbPath = $"/images/temp/rooms/{ValidHexId}_thumb.webp";

    private CreateRoomRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateRoomRequestDtoValidator();
    }

    [Test]
    public void Validate_ValidRequest_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyAndNullOptionalFieldsAndCollections_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(
            availableRooms: 0,
            length: null,
            width: null,
            description: null!,
            facilityIds: [],
            images: []);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyAndWhitespaceDescription_ValidationSucceeds()
    {
        // Arrange
        var emptyDto = CreateValidDto(description: string.Empty);
        var whitespaceDto = CreateValidDto(description: "   ");

        // Act
        var emptyResult = _validator.Validate(emptyDto);
        var whitespaceResult = _validator.Validate(whitespaceDto);

        // Assert
        emptyResult.IsValid.Should().BeTrue();
        whitespaceResult.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyKostId_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(kostId: Guid.Empty);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.KostId));
    }

    [Test]
    public void Validate_EmptyName_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: "   ");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Name));
    }

    [Test]
    public void Validate_NameExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: new string('A', 101));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Name));
    }

    [Test]
    public void Validate_NegativeAvailableRooms_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(availableRooms: -1);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.AvailableRooms));
    }

    [Test]
    public void Validate_NonPositivePriceMonthly_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(priceMonthly: 0m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.PriceMonthly));
    }

    [Test]
    public void Validate_PriceMonthlyExceedsScale_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(priceMonthly: 1500000.123m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.PriceMonthly));
    }

    [Test]
    public void Validate_NonPositiveLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(length: 0m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Length));
    }

    [Test]
    public void Validate_LengthExceedsMax_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(length: 100m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Length));
    }

    [Test]
    public void Validate_LengthExceedsScale_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(length: 3.125m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Length));
    }

    [Test]
    public void Validate_NonPositiveWidth_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(width: -2m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Width));
    }

    [Test]
    public void Validate_WidthExceedsMax_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(width: 100m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Width));
    }

    [Test]
    public void Validate_WidthExceedsScale_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(width: 3.125m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Width));
    }

    [Test]
    public void Validate_PriceMonthlyExceedsPrecision_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(priceMonthly: 10000000000000000m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.PriceMonthly));
    }

    [Test]
    public void Validate_NullFacilityIds_HasValidationError()
    {
        // Arrange
        var valid = CreateValidDto();
        var dto = new CreateRoomRequestDto
        {
            Name = valid.Name,
            AvailableRooms = valid.AvailableRooms,
            PriceMonthly = valid.PriceMonthly,
            Length = valid.Length,
            Width = valid.Width,
            Description = valid.Description,
            FacilityIds = null!,
            Images = valid.Images
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.FacilityIds));
    }

    [Test]
    public void Validate_NullImages_HasValidationError()
    {
        // Arrange
        var valid = CreateValidDto();
        var dto = new CreateRoomRequestDto
        {
            Name = valid.Name,
            AvailableRooms = valid.AvailableRooms,
            PriceMonthly = valid.PriceMonthly,
            Length = valid.Length,
            Width = valid.Width,
            Description = valid.Description,
            FacilityIds = valid.FacilityIds,
            Images = null!
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Images));
    }

    [Test]
    public void Validate_EmptyImageAndThumbnailPaths_HasValidationErrors()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = string.Empty,
                ThumbnailPath = string.Empty,
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ThumbnailPath)));
    }

    [Test]
    public void Validate_ImageAndThumbnailPathsExceedMaxLength_HasValidationErrors()
    {
        // Arrange
        var longSuffix = new string('a', 490) + ".webp";
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = $"/images/temp/rooms/{longSuffix}",
                ThumbnailPath = $"/images/temp/rooms/{longSuffix}",
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ThumbnailPath)));
    }

    [Test]
    public void Validate_ImagePathWithBackslash_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = $"/images/temp/rooms\\{ValidHexId}.webp",
                ThumbnailPath = ValidTempThumbPath,
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
    }

    [Test]
    public void Validate_NullCaption_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = ValidTempImagePath,
                ThumbnailPath = ValidTempThumbPath,
                Caption = null!,
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_DescriptionExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(description: new string('D', 1001));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateRoomRequestDto.Description));
    }

    [Test]
    public void Validate_NonPositiveFacilityId_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(facilityIds: [0]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.StartsWith(nameof(CreateRoomRequestDto.FacilityIds)));
    }

    [Test]
    public void Validate_ImagePathOutsideRoomsDirectory_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = $"/images/Kosts/{ValidHexId}.webp",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "Kamar",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
    }

    [Test]
    public void Validate_PermanentRoomImagePathOnCreate_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = $"/images/rooms/{ValidHexId}.webp",
                ThumbnailPath = $"/images/rooms/{ValidHexId}_thumb.webp",
                Caption = "Kamar",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ThumbnailPath)));
    }

    [Test]
    public void Validate_NonStrictRoomImageFileNames_HasValidationErrors()
    {
        // Arrange
        var nonHexDto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = "/images/temp/rooms/sample.webp",
                ThumbnailPath = "/images/temp/rooms/sample-thumb.webp",
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        var swappedThumbDto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = ValidTempThumbPath,
                ThumbnailPath = ValidTempImagePath,
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        var nestedSubdirDto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = $"/images/temp/rooms/sub/{ValidHexId}.webp",
                ThumbnailPath = ValidTempThumbPath,
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        // Act & Assert
        _validator.Validate(nonHexDto).IsValid.Should().BeFalse();
        _validator.Validate(swappedThumbDto).IsValid.Should().BeFalse();
        _validator.Validate(nestedSubdirDto).IsValid.Should().BeFalse();
    }

    [Test]
    public void Validate_ImagePathWithTraversalOrEmptyFileName_HasValidationError()
    {
        // Arrange
        var traversalDto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = $"/images/temp/rooms/../Kosts/{ValidHexId}.webp",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        var prefixOnlyDto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = "/images/temp/rooms/",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        // Act
        var traversalResult = _validator.Validate(traversalDto);
        var prefixOnlyResult = _validator.Validate(prefixOnlyDto);

        // Assert
        traversalResult.IsValid.Should().BeFalse();
        traversalResult.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
        prefixOnlyResult.IsValid.Should().BeFalse();
        prefixOnlyResult.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ImagePath)));
    }

    [Test]
    public void Validate_ThumbnailPathOutsideRoomsDirectory_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = ValidTempImagePath,
                ThumbnailPath = "/etc/passwd",
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.ThumbnailPath)));
    }

    [Test]
    public void Validate_NegativeDisplayOrder_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = ValidTempImagePath,
                ThumbnailPath = ValidTempThumbPath,
                Caption = "",
                DisplayOrder = -1
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.DisplayOrder)));
    }

    [Test]
    public void Validate_CaptionExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = ValidTempImagePath,
                ThumbnailPath = ValidTempThumbPath,
                Caption = new string('C', 256),
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateRoomImageDto.Caption)));
    }

    private static CreateRoomRequestDto CreateValidDto(
        Guid? kostId = null,
        string name = "Deluxe AC",
        int availableRooms = 3,
        decimal priceMonthly = 1500000m,
        decimal? length = 3.50m,
        decimal? width = 4.00m,
        string description = "Kamar menghadap taman.",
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
                    ImagePath = ValidTempImagePath,
                    ThumbnailPath = ValidTempThumbPath,
                    Caption = "Interior kamar",
                    DisplayOrder = 0
                }
            ]
        };
    }
}
