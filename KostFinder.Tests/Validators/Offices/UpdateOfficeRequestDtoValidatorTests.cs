using FluentAssertions;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Validators.Offices;

namespace KostFinder.Tests.Validators.Offices;

[TestFixture]
public class UpdateOfficeRequestDtoValidatorTests
{
    private UpdateOfficeRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateOfficeRequestDtoValidator();
    }

    [TestCase(true)]
    [TestCase(false)]
    public void Validate_ValidPayload_PassesValidation(bool isActive)
    {
        // Arrange
        var dto = CreateValidDto(isActive: isActive);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Validate_NullIsActive_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(isActive: null);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.IsActive));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.Name));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.Name));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.Address));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.Address));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.City));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.City));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.Latitude));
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOfficeRequestDto.Longitude));
    }

    private static UpdateOfficeRequestDto CreateValidDto(
        string name = "Formulatrix Yogyakarta Hub",
        string address = "Jl. Kaliurang KM 7, Sleman",
        string city = "Yogyakarta",
        decimal latitude = -7.752411m,
        decimal longitude = 110.391285m,
        bool? isActive = true)
    {
        return new UpdateOfficeRequestDto(name, address, city, latitude, longitude, isActive);
    }
}
