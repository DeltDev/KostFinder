using FluentAssertions;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Validators.Facilities;

namespace KostFinder.Tests.Validators.Facilities;

[TestFixture]
public class FacilityQueryDtoValidatorTests
{
    private FacilityQueryDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new FacilityQueryDtoValidator();
    }

    [Test]
    public void Validate_DefaultQuery_ValidationSucceeds()
    {
        // Arrange
        var query = new FacilityQueryDto();

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_MaxPageSize_ValidationSucceeds()
    {
        // Arrange
        var query = new FacilityQueryDto { PageSize = 1000 };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Validate_PageNumberLessThanOne_ValidationFails(int pageNumber)
    {
        // Arrange
        var query = new FacilityQueryDto { PageNumber = pageNumber };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(FacilityQueryDto.PageNumber));
    }

    [TestCase(0)]
    [TestCase(-5)]
    [TestCase(1001)]
    public void Validate_PageSizeOutOfRange_ValidationFails(int pageSize)
    {
        // Arrange
        var query = new FacilityQueryDto { PageSize = pageSize };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(FacilityQueryDto.PageSize));
    }

    [Test]
    public void Validate_SearchTermAtMaxLength_ValidationSucceeds()
    {
        // Arrange
        var query = new FacilityQueryDto { SearchTerm = new string('a', 255) };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_SearchTermTooLong_ValidationFails()
    {
        // Arrange
        var query = new FacilityQueryDto { SearchTerm = new string('a', 256) };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(FacilityQueryDto.SearchTerm));
    }
}
