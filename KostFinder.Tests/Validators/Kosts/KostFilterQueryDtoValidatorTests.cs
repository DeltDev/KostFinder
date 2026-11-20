using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class KostFilterQueryDtoValidatorTests
{
    private KostFilterQueryDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new KostFilterQueryDtoValidator();
    }

    [Test]
    public void Validate_DefaultQuery_ValidationSucceeds()
    {
        // Arrange
        var query = new KostFilterQueryDto();

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_ValidFullFilterQuery_ValidationSucceeds()
    {
        // Arrange
        var query = new KostFilterQueryDto
        {
            SearchTerm = "Mawar",
            Type = KostType.Female,
            MinPrice = 500000m,
            MaxPrice = 1500000m,
            MaxDistanceKm = 3,
            OfficeId = Guid.NewGuid(),
            FacilityIds = "1,2,3",
            AvailableOnly = true,
            SortBy = "PRICE",
            SortDirection = "ASC",
            PageNumber = 2,
            PageSize = 20
        };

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
        var query = new KostFilterQueryDto { PageNumber = pageNumber };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.PageNumber));
    }

    [TestCase(0)]
    [TestCase(-5)]
    [TestCase(1001)]
    public void Validate_PageSizeOutOfRange_ValidationFails(int pageSize)
    {
        // Arrange
        var query = new KostFilterQueryDto { PageSize = pageSize };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.PageSize));
    }

    [Test]
    public void Validate_NegativeMinPrice_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { MinPrice = -1000m };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.MinPrice));
    }

    [Test]
    public void Validate_NegativeMaxPrice_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { MaxPrice = -1000m };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.MaxPrice));
    }

    [Test]
    public void Validate_MinPriceGreaterThanMaxPrice_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { MinPrice = 2000000m, MaxPrice = 1000000m };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.MinPrice));
    }

    [TestCase(0)]
    [TestCase(-2)]
    public void Validate_NonPositiveMaxDistanceKm_ValidationFails(int maxDistanceKm)
    {
        // Arrange
        var query = new KostFilterQueryDto { MaxDistanceKm = maxDistanceKm };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.MaxDistanceKm));
    }

    [Test]
    public void Validate_EmptyOfficeId_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { OfficeId = Guid.Empty };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.OfficeId));
    }

    [TestCase("1,abc")]
    [TestCase("1,,2")]
    [TestCase("0,2")]
    [TestCase("-1")]
    public void Validate_InvalidFacilityIdsFormat_ValidationFails(string facilityIds)
    {
        // Arrange
        var query = new KostFilterQueryDto { FacilityIds = facilityIds };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.FacilityIds));
    }

    [Test]
    public void Validate_InvalidSortBy_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { SortBy = "rating_desc" };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.SortBy));
    }

    [Test]
    public void Validate_InvalidSortDirection_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { SortDirection = "sideways" };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.SortDirection));
    }

    [Test]
    public void Validate_SearchTermExceedsMaxLength_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { SearchTerm = new string('a', 256) };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.SearchTerm));
    }

    [Test]
    public void Validate_InvalidKostTypeEnum_ValidationFails()
    {
        // Arrange
        var query = new KostFilterQueryDto { Type = (KostType)999 };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostFilterQueryDto.Type));
    }
}
