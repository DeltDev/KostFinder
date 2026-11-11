using FluentAssertions;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Validators.Users;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Users;

[TestFixture]
public class UpdateUserRequestDtoValidatorTests
{
    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateUserRequestDtoValidator();
    }

    private UpdateUserRequestDtoValidator _validator = null!;

    [Test]
    public void Validate_EmptyEmail_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.Email));
    }

    [Test]
    public void Validate_InvalidEmailFormat_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "not-an-email",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.Email));
    }

    [Test]
    public void Validate_EmailExceeds256Characters_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = new string('a', 250) + "@domain.com",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.Email));
    }

    [Test]
    public void Validate_EmptyFullName_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john@example.com",
            FullName = "",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.FullName));
    }

    [Test]
    public void Validate_FullNameExceeds150Characters_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john@example.com",
            FullName = new string('a', 151),
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.FullName));
    }

    [Test]
    public void Validate_InvalidRole_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john@example.com",
            FullName = "John Doe",
            Role = (UserRole)999
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.Role));
    }

    [Test]
    public void Validate_PhoneNumberExceeds30Characters_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john@example.com",
            FullName = "John Doe",
            PhoneNumber = new string('1', 31),
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.PhoneNumber));
    }

    [Test]
    public void Validate_PhoneNumberContainsInvalidCharacters_HasValidationError()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john@example.com",
            FullName = "John Doe",
            PhoneNumber = "0812abc3456",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateUserRequestDto.PhoneNumber));
    }

    [Test]
    public void Validate_ValidRequestWithPhoneNumber_PassesValidation()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john.doe@example.com",
            FullName = "John Doe",
            PhoneNumber = "+62 812-3456-7890",
            Role = UserRole.KostOwner
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_ValidRequestWithoutPhoneNumber_PassesValidation()
    {
        // Arrange
        var dto = new UpdateUserRequestDto
        {
            Email = "john.doe@example.com",
            FullName = "John Doe",
            PhoneNumber = null,
            Role = UserRole.Admin
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}

