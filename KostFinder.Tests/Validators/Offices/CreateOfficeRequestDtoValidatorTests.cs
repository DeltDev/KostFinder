using FluentAssertions;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Validators.Offices;

namespace KostFinder.Tests.Validators.Offices;

[TestFixture]
public class CreateOfficeRequestDtoValidatorTests
{
    private CreateOfficeRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateOfficeRequestDtoValidator();
    }

    [Test]
    public void Validate_ValidPayload_PassesValidation()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Validate_EmptyOrWhitespaceName_HasValidationError(string name)
    {
        // Arrange
        var dto = CreateValidDto(name: name);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.Name));
    }

    [Test]
    public void Validate_NameExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: new string('A', 151));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.Name));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Validate_EmptyOrWhitespaceAddress_HasValidationError(string address)
    {
        // Arrange
        var dto = CreateValidDto(address: address);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.Address));
    }

    [Test]
    public void Validate_AddressExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(address: new string('A', 501));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.Address));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Validate_EmptyOrWhitespaceCity_HasValidationError(string city)
    {
        // Arrange
        var dto = CreateValidDto(city: city);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.City));
    }

    [Test]
    public void Validate_CityExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(city: new string('A', 101));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.City));
    }

    [TestCase(-90.000001)]
    [TestCase(90.000001)]
    public void Validate_LatitudeOutOfRange_HasValidationError(decimal latitude)
    {
        // Arrange
        var dto = CreateValidDto(latitude: latitude);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.Latitude));
    }

    [TestCase(-90)]
    [TestCase(90)]
    public void Validate_LatitudeAtBounds_PassesValidation(decimal latitude)
    {
        // Arrange
        var dto = CreateValidDto(latitude: latitude);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [TestCase(-180.000001)]
    [TestCase(180.000001)]
    public void Validate_LongitudeOutOfRange_HasValidationError(decimal longitude)
    {
        // Arrange
        var dto = CreateValidDto(longitude: longitude);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOfficeRequestDto.Longitude));
    }

    [TestCase(-180)]
    [TestCase(180)]
    public void Validate_LongitudeAtBounds_PassesValidation(decimal longitude)
    {
        // Arrange
        var dto = CreateValidDto(longitude: longitude);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    private static CreateOfficeRequestDto CreateValidDto(
        string name = "Formulatrix Yogyakarta Hub",
        string address = "Jl. Kaliurang KM 7, Sleman",
        string city = "Yogyakarta",
        decimal latitude = -7.752411m,
        decimal longitude = 110.391285m)
    {
        return new CreateOfficeRequestDto
        {
            Name = name,
            Address = address,
            City = city,
            Latitude = latitude,
            Longitude = longitude
        };
    }
}
