using FluentAssertions;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Validators.Users;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Users;

[TestFixture]
public class UpdateUserRoleRequestDtoValidatorTests
{
    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateUserRoleRequestDtoValidator();
    }

    private UpdateUserRoleRequestDtoValidator _validator = null!;

    [Test]
    public void Validate_DefaultRole_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRoleRequestDto();

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRoleRequestDto.Role));
    }

    [Test]
    public void Validate_InvalidRoleValue_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRoleRequestDto((UserRole)999);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRoleRequestDto.Role));
    }

    [TestCase(UserRole.Admin)]
    [TestCase(UserRole.HumanResources)]
    [TestCase(UserRole.KostOwner)]
    [TestCase(UserRole.User)]
    public void Validate_ValidRoles_PassesValidation(UserRole role)
    {
        // Arrange
        var dto = new UpdateUserRoleRequestDto(role);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}

