using FluentAssertions;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Validators.Facilities;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Facilities;

[TestFixture]
public class UpdateFacilityDtoValidatorTests
{
    private UpdateFacilityDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateFacilityDtoValidator();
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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateFacilityDto.Name));
    }

    [Test]
    public void Validate_NameAtMaxLength_PassesValidation()
    {
        // Arrange
        var dto = CreateValidDto(name: new string('A', 100));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_NameExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(name: new string('A', 101));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateFacilityDto.Name));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Validate_EmptyOrWhitespaceIconName_HasValidationError(string iconName)
    {
        // Arrange
        var dto = CreateValidDto(iconName: iconName);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateFacilityDto.IconName));
    }

    [Test]
    public void Validate_IconNameAtMaxLength_PassesValidation()
    {
        // Arrange
        var dto = CreateValidDto(iconName: new string('a', 50));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_IconNameExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(iconName: new string('a', 51));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateFacilityDto.IconName));
    }

    [TestCase(FacilityCategory.Room)]
    [TestCase(FacilityCategory.Shared)]
    [TestCase(FacilityCategory.Environment)]
    [TestCase(FacilityCategory.Policy)]
    public void Validate_DefinedFacilityCategory_PassesValidation(FacilityCategory category)
    {
        // Arrange
        var dto = CreateValidDto(facilityCategory: category);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_UndefinedFacilityCategory_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(facilityCategory: (FacilityCategory)999);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateFacilityDto.FacilityCategory));
    }

    private static UpdateFacilityDto CreateValidDto(
        string name = "Air Conditioner",
        string iconName = "air-vent",
        FacilityCategory facilityCategory = FacilityCategory.Room)
    {
        return new UpdateFacilityDto
        {
            Name = name,
            IconName = iconName,
            FacilityCategory = facilityCategory
        };
    }
}
