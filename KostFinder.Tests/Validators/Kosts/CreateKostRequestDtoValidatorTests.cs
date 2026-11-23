using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class CreateKostRequestDtoValidatorTests
{
    private const string ValidHexId = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidTempImagePath = $"/images/temp/kosts/{ValidHexId}.webp";
    private const string ValidTempThumbPath = $"/images/temp/kosts/{ValidHexId}_thumb.webp";

    private CreateKostRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateKostRequestDtoValidator();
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
    public void Validate_EmptyContactName_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(contactName: string.Empty);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_UnknownKostType_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(type: KostType.Unknown);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_ZeroCoordinates_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(latitude: 0m, longitude: 0m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyOptionalFieldsAndCollections_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(
            description: string.Empty,
            gmapsUrl: string.Empty,
            contactName: string.Empty,
            facilityIds: [],
            images: []);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyName_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: "");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.Name));
    }

    [Test]
    public void Validate_NameExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: new string('A', 256));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.Name));
    }

    [Test]
    public void Validate_EmptyAddress_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(address: "   ");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.Address));
    }

    [Test]
    public void Validate_OutOfRangeLatitude_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(latitude: -90.000001m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.Latitude));
    }

    [Test]
    public void Validate_OutOfRangeLongitude_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(longitude: 180.000001m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.Longitude));
    }

    [Test]
    public void Validate_InvalidGmapsUrl_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(gmapsUrl: "not-a-valid-url");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.GmapsUrl));
    }

    [Test]
    public void Validate_HttpGmapsUrl_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(gmapsUrl: "http://maps.google.com/?q=-7.3550,110.5100");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_InvalidContactNumber_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(contactNumber: "123-abc");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.ContactNumber));
    }

    [Test]
    public void Validate_EmptyContactNumber_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(contactNumber: string.Empty);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.ContactNumber));
    }

    [Test]
    public void Validate_ContactNumberExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(contactNumber: new string('6', 31));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateKostRequestDto.ContactNumber));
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
        result.Errors.Should().Contain(e => e.PropertyName.StartsWith(nameof(CreateKostRequestDto.FacilityIds)));
    }

    [Test]
    public void Validate_EmptyImagePath_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = "",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "Front",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateKostImageDto.ImagePath)));
    }

    [Test]
    public void Validate_EmptyThumbnailPath_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = ValidTempImagePath,
                ThumbnailPath = "",
                Caption = "Front",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateKostImageDto.ThumbnailPath)));
    }

    [Test]
    public void Validate_ImagePathOutsideTempKostsDirectory_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = $"/images/rooms/{ValidHexId}.webp",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateKostImageDto.ImagePath)));
    }

    [Test]
    public void Validate_PermanentKostImagePathOnCreate_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = $"/images/kosts/{ValidHexId}.webp",
                ThumbnailPath = $"/images/kosts/{ValidHexId}_thumb.webp",
                Caption = "Front",
                DisplayOrder = 0
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateKostImageDto.ImagePath)));
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateKostImageDto.ThumbnailPath)));
    }

    [Test]
    public void Validate_NonStrictKostImageFileNames_HasValidationErrors()
    {
        // Arrange
        var nonHexDto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = "/images/temp/kosts/sample.webp",
                ThumbnailPath = "/images/temp/kosts/sample-thumb.webp",
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        var swappedThumbDto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = ValidTempThumbPath,
                ThumbnailPath = ValidTempImagePath,
                Caption = string.Empty,
                DisplayOrder = 0
            }
        ]);

        var nestedSubdirDto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = $"/images/temp/kosts/sub/{ValidHexId}.webp",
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
            new CreateKostImageDto
            {
                ImagePath = $"/images/temp/kosts/../rooms/{ValidHexId}.webp",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        var emptyFileNameDto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = "/images/temp/kosts/",
                ThumbnailPath = ValidTempThumbPath,
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        // Act & Assert
        _validator.Validate(traversalDto).IsValid.Should().BeFalse();
        _validator.Validate(emptyFileNameDto).IsValid.Should().BeFalse();
    }

    [Test]
    public void Validate_NegativeDisplayOrder_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateKostImageDto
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
        result.Errors.Should().Contain(e => e.PropertyName.EndsWith(nameof(CreateKostImageDto.DisplayOrder)));
    }

    private static CreateKostRequestDto CreateValidDto(
        string name = "Kost Mawar Salatiga",
        string description = "Kost nyaman dekat kampus dan Formulatrix.",
        KostType type = KostType.Female,
        string address = "Jl. Soekarno Hatta No. 10, Salatiga",
        decimal latitude = -7.3550m,
        decimal longitude = 110.5100m,
        string gmapsUrl = "https://maps.google.com/?q=-7.3550,110.5100",
        string contactName = "Ibu Sari",
        string contactNumber = "0812-3456-7890",
        IReadOnlyList<int>? facilityIds = null,
        IReadOnlyList<CreateKostImageDto>? images = null)
    {
        return new CreateKostRequestDto
        {
            Name = name,
            Description = description,
            Type = type,
            Address = address,
            Latitude = latitude,
            Longitude = longitude,
            GmapsUrl = gmapsUrl,
            ContactName = contactName,
            ContactNumber = contactNumber,
            FacilityIds = facilityIds ?? [1, 2],
            Images = images ??
            [
                new CreateKostImageDto
                {
                    ImagePath = ValidTempImagePath,
                    ThumbnailPath = ValidTempThumbPath,
                    Caption = "Tampak depan",
                    DisplayOrder = 0
                }
            ]
        };
    }
}
