using FluentAssertions;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Validators.Auth;
using NUnit.Framework;

namespace KostFinder.Tests.Validators;

[TestFixture]
public class RevokeTokenRequestDtoValidatorTests
{
    private RevokeTokenRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new RevokeTokenRequestDtoValidator();
    }

    [Test]
    public void Validate_EmptyRefreshToken_HasValidationError()
    {
        // Arrange
        var dto = new RevokeTokenRequestDto
        {
            RefreshToken = ""
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RevokeTokenRequestDto.RefreshToken));
    }

    [Test]
    public void Validate_ValidRefreshToken_ValidationSucceeds()
    {
        // Arrange
        var dto = new RevokeTokenRequestDto
        {
            RefreshToken = "sample-valid-refresh-token"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}

