using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class UpdateKostRecommendationRequestDtoValidatorTests
{
    private UpdateKostRecommendationRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateKostRecommendationRequestDtoValidator();
    }

    [TestCase(true)]
    [TestCase(false)]
    public void Validate_ValidIsRecommended_ValidationSucceeds(bool isRecommended)
    {
        // Arrange
        var dto = new UpdateKostRecommendationRequestDto { IsRecommended = isRecommended };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_NullIsRecommended_HasValidationError()
    {
        // Arrange
        var dto = new UpdateKostRecommendationRequestDto { IsRecommended = null };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(UpdateKostRecommendationRequestDto.IsRecommended)
            && e.ErrorMessage == "IsRecommended is required.");
    }
}
