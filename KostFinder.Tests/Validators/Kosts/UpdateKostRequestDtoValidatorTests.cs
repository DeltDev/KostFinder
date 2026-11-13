using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class UpdateKostRequestDtoValidatorTests
{
    private const string ValidHexIdA = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidHexIdB = "1a2b3c4d5e6f708192a3b4c5d6e7f809";

    private UpdateKostRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateKostRequestDtoValidator();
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostRequestDto.Name));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostRequestDto.Address));
    }

    [Test]
    public void Validate_OutOfRangeCoordinates_HasValidationErrors()
    {
        // Arrange
        var dto = CreateValidDto(latitude: 91m, longitude: -181m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostRequestDto.Latitude));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostRequestDto.Longitude));
    }

    [Test]
    public void Validate_InvalidGmapsUrl_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(gmapsUrl: "ftp://maps.example.com");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostRequestDto.GmapsUrl));
    }

    [Test]
    public void Validate_InvalidContactNumber_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(contactNumber: "abc");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostRequestDto.ContactNumber));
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
        result.Errors.Should().Contain(e => e.PropertyName.StartsWith(nameof(UpdateKostRequestDto.FacilityIds)));
    }

    [Test]
    public void Validate_InvalidImagePath_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = "../secret.webp",
                ThumbnailPath = $"/images/kosts/{ValidHexIdA}_thumb.webp",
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
    public void Validate_MixedTempAndPermanentKostImages_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto(images:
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
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_NonKostCategoryOrNonStrictFileName_HasValidationErrors()
    {
        // Arrange
        var wrongCategoryDto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = $"/images/rooms/{ValidHexIdA}.webp",
                ThumbnailPath = $"/images/kosts/{ValidHexIdA}_thumb.webp",
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        var nonHexDto = CreateValidDto(images:
        [
            new CreateKostImageDto
            {
                ImagePath = "/images/kosts/sample.webp",
                ThumbnailPath = "/images/kosts/sample-thumb.webp",
                Caption = "",
                DisplayOrder = 0
            }
        ]);

        // Act & Assert
        _validator.Validate(wrongCategoryDto).IsValid.Should().BeFalse();
        _validator.Validate(nonHexDto).IsValid.Should().BeFalse();
    }

    private static UpdateKostRequestDto CreateValidDto(
        string name = "Kost Mawar Salatiga",
        string description = "Kost nyaman dekat Formulatrix.",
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
        return new UpdateKostRequestDto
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
                    ImagePath = $"/images/kosts/{ValidHexIdA}.webp",
                    ThumbnailPath = $"/images/kosts/{ValidHexIdA}_thumb.webp",
                    Caption = "Tampak depan",
                    DisplayOrder = 0
                }
            ]
        };
    }
}
