using FluentAssertions;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Validators.Rooms;

namespace KostFinder.Tests.Validators.Rooms;

[TestFixture]
public class UpdateRoomAvailabilityRequestDtoValidatorTests
{
    private UpdateRoomAvailabilityRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateRoomAvailabilityRequestDtoValidator();
    }

    [Test]
    public void Validate_ZeroOrPositiveAvailableRooms_ValidationSucceeds()
    {
        // Arrange
        var zeroDto = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 0 };
        var positiveDto = new UpdateRoomAvailabilityRequestDto { AvailableRooms = 5 };

        // Act
        var zeroResult = _validator.Validate(zeroDto);
        var positiveResult = _validator.Validate(positiveDto);

        // Assert
        zeroResult.IsValid.Should().BeTrue();
        positiveResult.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_NegativeAvailableRooms_HasValidationError()
    {
        // Arrange
        var dto = new UpdateRoomAvailabilityRequestDto { AvailableRooms = -1 };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateRoomAvailabilityRequestDto.AvailableRooms));
    }
}

