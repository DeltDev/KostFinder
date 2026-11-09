using FluentAssertions;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Validators.Auth;
using NUnit.Framework;

namespace KostFinder.Tests.Validators;

[TestFixture]
public class LoginRequestDtoValidatorTests
{
    private LoginRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new LoginRequestDtoValidator();
    }

    [Test]
    public void Validate_EmptyEmail_HasValidationError()
    {
        // Arrange
        var dto = new LoginRequestDto
        {
            Email = "",
            Password = "Password123!"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(LoginRequestDto.Email));
    }

    [Test]
    public void Validate_InvalidEmailFormat_HasValidationError()
    {
        // Arrange
        var dto = new LoginRequestDto
        {
            Email = "invalid-email-format",
            Password = "Password123!"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(LoginRequestDto.Email));
    }

    [Test]
    public void Validate_EmptyPassword_HasValidationError()
    {
        // Arrange
        var dto = new LoginRequestDto
        {
            Email = "admin@kostfinder.com",
            Password = ""
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(LoginRequestDto.Password));
    }

    [Test]
    public void Validate_ValidCredentials_ValidationSucceeds()
    {
        // Arrange
        var dto = new LoginRequestDto
        {
            Email = "admin@kostfinder.com",
            Password = "Admin@123456"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}

