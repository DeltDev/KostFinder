using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class UpdateKostRequestDtoValidatorTests
{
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
                ThumbnailPath = "/images/Kosts/thumb.webp",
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
                    ImagePath = "/images/Kosts/sample.webp",
                    ThumbnailPath = "/images/Kosts/sample-thumb.webp",
                    Caption = "Tampak depan",
                    DisplayOrder = 0
                }
            ]
        };
    }
}
