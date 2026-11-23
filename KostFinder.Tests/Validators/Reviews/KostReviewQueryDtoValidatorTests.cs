using FluentAssertions;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Validators.Reviews;

namespace KostFinder.Tests.Validators.Reviews;

[TestFixture]
public class KostReviewQueryDtoValidatorTests
{
    private KostReviewQueryDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new KostReviewQueryDtoValidator();
    }

    [Test]
    public void Validate_DefaultQuery_ValidationSucceeds()
    {
        // Arrange
        var query = new KostReviewQueryDto();

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
        query.PageSize.Should().Be(25);
    }

    [Test]
    public void Validate_PageSizeAtMax_ValidationSucceeds()
    {
        // Arrange
        var query = new KostReviewQueryDto { PageSize = 50 };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(51)]
    public void Validate_PageSizeOutOfRange_ValidationFails(int pageSize)
    {
        // Arrange
        var query = new KostReviewQueryDto { PageSize = pageSize };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostReviewQueryDto.PageSize));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Validate_PageNumberLessThanOne_ValidationFails(int pageNumber)
    {
        // Arrange
        var query = new KostReviewQueryDto { PageNumber = pageNumber };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostReviewQueryDto.PageNumber));
    }

    [Test]
    public void Validate_SearchTermTooLong_ValidationFails()
    {
        // Arrange
        var query = new KostReviewQueryDto { SearchTerm = new string('a', 256) };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(KostReviewQueryDto.SearchTerm));
    }
}
