using FluentAssertions;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Validators.Auth;

namespace KostFinder.Tests.Validators.Auth;

[TestFixture]
public class UpdateProfileRequestDtoValidatorTests
{
    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateProfileRequestDtoValidator();
    }

    private UpdateProfileRequestDtoValidator _validator = null!;

    [Test]
    public void Validate_EmptyFullName_HasValidationError()
    {
        // Arrange
        var dto = new UpdateProfileRequestDto("");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateProfileRequestDto.FullName));
    }

    [Test]
    public void Validate_WhitespaceOnlyFullName_HasValidationError()
    {
        // Arrange
        var dto = new UpdateProfileRequestDto("   ");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateProfileRequestDto.FullName));
    }

    [Test]
    public void Validate_FullNameExceeds150Characters_HasValidationError()
    {
        // Arrange
        var dto = new UpdateProfileRequestDto(new string('a', 151));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateProfileRequestDto.FullName));
    }

    [Test]
    public void Validate_ValidFullName_IsValid()
    {
        // Arrange
        var dto = new UpdateProfileRequestDto(new string('a', 150));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
