using FluentAssertions;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Validators.Reviews;

namespace KostFinder.Tests.Validators.Reviews;

[TestFixture]
public class UpdateReviewRequestDtoValidatorTests
{
    private const string ValidHexId = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidImagePath = "/images/temp/reviews/" + ValidHexId + ".webp";
    private const string ValidThumbnailPath = "/images/temp/reviews/" + ValidHexId + "_thumb.webp";

    private UpdateReviewRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateReviewRequestDtoValidator();
    }

    [Test]
    public void Validate_ValidRequest_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_RequestWithoutImages_ValidationSucceeds()
    {
        // Arrange
        var dto = CreateValidDto() with { Images = [] };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_RatingOutOfRange_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto() with { Rating = 6 };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(UpdateReviewRequestDto.Rating));
    }

    [Test]
    public void Validate_EmptyComment_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto() with { Comment = "   " };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(UpdateReviewRequestDto.Comment));
    }

    [Test]
    public void Validate_DuplicateImagePath_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto() with
        {
            Images =
            [
                new CreateReviewImageDto { ImagePath = ValidImagePath, ThumbnailPath = ValidThumbnailPath, Caption = "Kamar tidur" },
                new CreateReviewImageDto { ImagePath = ValidImagePath, ThumbnailPath = ValidThumbnailPath, Caption = "Sudut lain" }
            ]
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(UpdateReviewRequestDto.Images)
            && error.ErrorMessage == "The same photo cannot be included twice in one review.");
    }

    [Test]
    public void Validate_MoreThanFiveImages_HasValidationError()
    {
        // Arrange
        var images = Enumerable
            .Range(0, 6)
            .Select(index => new CreateReviewImageDto
            {
                ImagePath = $"/images/temp/reviews/{index:x32}.webp".Replace(' ', '0'),
                ThumbnailPath = ValidThumbnailPath,
                Caption = "Kamar tidur"
            })
            .ToList();

        var dto = CreateValidDto() with { Images = images };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(UpdateReviewRequestDto.Images));
    }

    private static UpdateReviewRequestDto CreateValidDto()
    {
        return new UpdateReviewRequestDto
        {
            Rating = 5,
            CleanlinessRating = 4,
            SafetyRating = 5,
            Comment = "Kamar bersih dan tenang.",
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = ValidImagePath,
                    ThumbnailPath = ValidThumbnailPath,
                    Caption = "Kamar tidur setelah dirapikan"
                }
            ]
        };
    }

    [Test]
    public void Validate_PermanentStoredImagePath_IsValid()
    {
        // Arrange: a photo a review already stores comes back from GET under the permanent prefix, so an edit
        // that keeps it must be accepted.
        var dto = CreateValidDto() with
        {
            Images =
            [
                new CreateReviewImageDto
                {
                    ImagePath = "/images/reviews/" + ValidHexId + ".webp",
                    ThumbnailPath = "/images/reviews/" + ValidHexId + "_thumb.webp",
                    Caption = "Kamar tidur setelah dirapikan"
                }
            ]
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

}
