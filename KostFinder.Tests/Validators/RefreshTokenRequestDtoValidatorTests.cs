using FluentAssertions;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Validators.Auth;
using NUnit.Framework;

namespace KostFinder.Tests.Validators;

[TestFixture]
public class RefreshTokenRequestDtoValidatorTests
{
    private RefreshTokenRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new RefreshTokenRequestDtoValidator();
    }

    [Test]
    public void Validate_EmptyRefreshToken_HasValidationError()
    {
        // Arrange
        var dto = new RefreshTokenRequestDto
        {
            RefreshToken = ""
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RefreshTokenRequestDto.RefreshToken));
    }

    [Test]
    public void Validate_ValidRefreshToken_ValidationSucceeds()
    {
        // Arrange
        var dto = new RefreshTokenRequestDto
        {
            RefreshToken = "sample-valid-refresh-token"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}

