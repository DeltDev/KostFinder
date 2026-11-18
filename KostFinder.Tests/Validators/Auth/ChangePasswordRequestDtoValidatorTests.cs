using FluentAssertions;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Validators.Auth;

namespace KostFinder.Tests.Validators.Auth;

[TestFixture]
public class ChangePasswordRequestDtoValidatorTests
{
    [SetUp]
    public void SetUp()
    {
        _validator = new ChangePasswordRequestDtoValidator();
    }

    private ChangePasswordRequestDtoValidator _validator = null!;

    [Test]
    public void Validate_EmptyCurrentPassword_HasValidationError()
    {
        // Arrange
        var dto = new ChangePasswordRequestDto("", "new-password");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ChangePasswordRequestDto.CurrentPassword));
    }

    [Test]
    public void Validate_EmptyNewPassword_HasValidationError()
    {
        // Arrange
        var dto = new ChangePasswordRequestDto("current-password", "");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ChangePasswordRequestDto.NewPassword));
    }

    [Test]
    public void Validate_NewPasswordShorterThan6Characters_HasValidationError()
    {
        // Arrange
        var dto = new ChangePasswordRequestDto("current-password", "12345");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            e => e.PropertyName == nameof(ChangePasswordRequestDto.NewPassword)
                && e.ErrorMessage == "New password must be at least 6 characters."
        );
    }

    [Test]
    public void Validate_NewPasswordSameAsCurrent_HasValidationError()
    {
        // Arrange
        var dto = new ChangePasswordRequestDto("same-password", "same-password");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            e => e.PropertyName == nameof(ChangePasswordRequestDto.NewPassword)
                && e.ErrorMessage == "New password must differ from the current password."
        );
    }

    [Test]
    public void Validate_ValidRequest_IsValid()
    {
        // Arrange
        var dto = new ChangePasswordRequestDto("current-password", "new-password");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
