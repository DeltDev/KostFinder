using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class ManageKostFilterQueryDtoValidatorTests
{
    private ManageKostFilterQueryDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ManageKostFilterQueryDtoValidator();
    }

    [Test]
    public void Validate_DefaultQuery_IsValid()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto();

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_PageNumberLessThanOne_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(PageNumber: 0);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.PageNumber));
    }

    [Test]
    public void Validate_PageSizeOutOfRange_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(PageSize: 1001);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.PageSize));
    }

    [Test]
    public void Validate_SearchTermTooLong_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(SearchTerm: new string('a', 256));

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.SearchTerm));
    }

    [Test]
    public void Validate_InvalidStatusEnum_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(Status: (PublicationStatus)999);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.Status));
    }

    [Test]
    public void Validate_InvalidTypeEnum_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(Type: (KostType)999);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.Type));
    }

    [Test]
    public void Validate_EmptyOfficeId_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(OfficeId: Guid.Empty);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.OfficeId));
    }

    [Test]
    public void Validate_UnsupportedSortBy_HasValidationError()
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(SortBy: "random_sort");

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ManageKostFilterQueryDto.SortBy));
    }

    [TestCase("newest")]
    [TestCase("oldest")]
    [TestCase("name_asc")]
    [TestCase("name_desc")]
    [TestCase("price_asc")]
    [TestCase("price_desc")]
    [TestCase("available_rooms_desc")]
    public void Validate_SupportedSortBy_IsValid(string sortBy)
    {
        // Arrange
        var query = new ManageKostFilterQueryDto(SortBy: sortBy);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
