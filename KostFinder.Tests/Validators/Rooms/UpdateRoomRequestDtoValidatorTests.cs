using FluentAssertions;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Validators.Rooms;

namespace KostFinder.Tests.Validators.Rooms;

[TestFixture]
public class UpdateRoomRequestDtoValidatorTests
{
    private UpdateRoomRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateRoomRequestDtoValidator();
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
    public void Validate_EmptyName_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: "   ");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomRequestDto.Name));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomRequestDto.AvailableRooms));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomRequestDto.PriceMonthly));
    }

    [Test]
    public void Validate_OutOfRangeDimensions_HasValidationErrors()
    {
        // Arrange
        var dto = CreateValidDto(length: 100m, width: 0m);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomRequestDto.Length));
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomRequestDto.Width));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomRequestDto.Description));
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
        result.Errors.Should().Contain(e => e.PropertyName.StartsWith(nameof(UpdateRoomRequestDto.FacilityIds)));
    }

    [Test]
    public void Validate_InvalidImagePath_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateRoomImageDto
            {
                ImagePath = "/images/Kosts/wrong.webp",
                ThumbnailPath = "/images/Rooms/thumb.webp",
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

    private static UpdateRoomRequestDto CreateValidDto(
        string name = "Deluxe AC Updated",
        int availableRooms = 3,
        decimal priceMonthly = 1650000m,
        decimal? length = 3.50m,
        decimal? width = 4.00m,
        string description = "Kamar menghadap taman.",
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
                    ImagePath = "/images/Rooms/sample.webp",
                    ThumbnailPath = "/images/Rooms/sample-thumb.webp",
                    Caption = "Interior kamar",
                    DisplayOrder = 0
                }
            ]
        };
    }
}

