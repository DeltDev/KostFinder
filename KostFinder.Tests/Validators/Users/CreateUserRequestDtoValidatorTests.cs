using FluentAssertions;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Validators.Users;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Users;

[TestFixture]
public class CreateUserRequestDtoValidatorTests
{
    [SetUp]
    public void SetUp()
    {
        _validator = new CreateUserRequestDtoValidator();
    }

    private CreateUserRequestDtoValidator _validator = null!;

    [Test]
    public void Validate_EmptyEmail_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "",
            Password = "Password123",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.Email));
    }

    [Test]
    public void Validate_InvalidEmailFormat_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "not-an-email",
            Password = "Password123",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.Email));
    }

    [Test]
    public void Validate_EmptyPassword_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "john@example.com",
            Password = "",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.Password));
    }

    [Test]
    public void Validate_PasswordShorterThanSixCharacters_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "john@example.com",
            Password = "12345",
            FullName = "John Doe",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.Password));
    }

    [Test]
    public void Validate_EmptyFullName_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "john@example.com",
            Password = "Password123",
            FullName = "",
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.FullName));
    }

    [Test]
    public void Validate_FullNameExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "john@example.com",
            Password = "Password123",
            FullName = new string('A', 151),
            Role = UserRole.User
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.FullName));
    }

    [Test]
    public void Validate_InvalidRole_HasValidationError()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "john@example.com",
            Password = "Password123",
            FullName = "John Doe",
            Role = (UserRole)99
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateUserRequestDto.Role));
    }

    [Test]
    public void Validate_ValidPayload_PassesValidation()
    {
        // Arrange
        var dto = new CreateUserRequestDto
        {
            Email = "john.doe@example.com",
            Password = "Password123",
            FullName = "John Doe",
            Role = UserRole.KostOwner
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }
}