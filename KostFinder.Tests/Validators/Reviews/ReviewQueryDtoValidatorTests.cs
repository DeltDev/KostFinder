using FluentAssertions;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Validators.Reviews;

namespace KostFinder.Tests.Validators.Reviews;

[TestFixture]
public class ReviewQueryDtoValidatorTests
{
    private ReviewQueryDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ReviewQueryDtoValidator();
    }

    [Test]
    public void Validate_DefaultQuery_ValidationSucceeds()
    {
        // Arrange
        var query = new ReviewQueryDto();

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_ValidRatingFilters_ValidationSucceeds()
    {
        // Arrange
        var query = new ReviewQueryDto
        {
            SearchTerm = "melati",
            KostId = Guid.NewGuid(),
            Rating = 2,
            MaxRating = 5,
            PageNumber = 2,
            PageSize = 1000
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
        var query = new ReviewQueryDto { PageNumber = pageNumber };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ReviewQueryDto.PageNumber));
    }

    [TestCase(0)]
    [TestCase(-5)]
    [TestCase(1001)]
    public void Validate_PageSizeOutOfRange_ValidationFails(int pageSize)
    {
        // Arrange
        var query = new ReviewQueryDto { PageSize = pageSize };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ReviewQueryDto.PageSize));
    }

    [Test]
    public void Validate_SearchTermTooLong_ValidationFails()
    {
        // Arrange
        var query = new ReviewQueryDto { SearchTerm = new string('a', 256) };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ReviewQueryDto.SearchTerm));
    }

    [TestCase(0)]
    [TestCase(6)]
    public void Validate_RatingOutOfRange_ValidationFails(int rating)
    {
        // Arrange
        var query = new ReviewQueryDto { Rating = rating };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ReviewQueryDto.Rating));
    }

    [TestCase(0)]
    [TestCase(6)]
    public void Validate_MaxRatingOutOfRange_ValidationFails(int maxRating)
    {
        // Arrange
        var query = new ReviewQueryDto { MaxRating = maxRating };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ReviewQueryDto.MaxRating));
    }

    [Test]
    public void Validate_MaxRatingLessThanRating_ValidationFails()
    {
        // Arrange
        var query = new ReviewQueryDto { Rating = 4, MaxRating = 2 };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ReviewQueryDto.MaxRating));
    }
}
