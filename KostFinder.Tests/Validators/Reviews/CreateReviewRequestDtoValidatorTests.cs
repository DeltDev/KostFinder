using FluentAssertions;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Validators.Reviews;

namespace KostFinder.Tests.Validators.Reviews;

[TestFixture]
public class CreateReviewRequestDtoValidatorTests
{
    private const string ValidHexId = "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718";
    private const string ValidImagePath = "/images/temp/reviews/" + ValidHexId + ".webp";
    private const string ValidThumbnailPath = "/images/temp/reviews/" + ValidHexId + "_thumb.webp";

    private CreateReviewRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateReviewRequestDtoValidator();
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
        var dto = CreateValidDto(images: []);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyKostId_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(kostId: Guid.Empty);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateReviewRequestDto.KostId));
    }

    [Test]
    public void Validate_RatingOutOfRange_HasValidationError()
    {
        // Arrange
        var zeroRating = CreateValidDto(rating: 0);
        var sixRating = CreateValidDto(rating: 6);

        // Act
        var zeroResult = _validator.Validate(zeroRating);
        var sixResult = _validator.Validate(sixRating);

        // Assert
        zeroResult.IsValid.Should().BeFalse();
        zeroResult.Errors.Should().Contain(error => error.PropertyName == nameof(CreateReviewRequestDto.Rating));
        sixResult.IsValid.Should().BeFalse();
        sixResult.Errors.Should().Contain(error => error.PropertyName == nameof(CreateReviewRequestDto.Rating));
    }

    [Test]
    public void Validate_EmptyComment_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(comment: "   ");

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateReviewRequestDto.Comment));
    }

    [Test]
    public void Validate_CommentExceedsMaxLength_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(comment: new string('K', 1001));

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateReviewRequestDto.Comment));
    }

    [Test]
    public void Validate_MoreThanFiveImages_HasValidationError()
    {
        // Arrange
        var images = Enumerable
            .Range(0, 6)
            .Select(_ => new CreateReviewImageDto
            {
                ImagePath = ValidImagePath,
                ThumbnailPath = ValidThumbnailPath,
                Caption = "Kamar tidur"
            })
            .ToList();

        var dto = CreateValidDto(images: images);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateReviewRequestDto.Images));
    }

    [Test]
    public void Validate_DuplicateImagePath_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateReviewImageDto
            {
                ImagePath = ValidImagePath,
                ThumbnailPath = ValidThumbnailPath,
                Caption = "Kamar tidur"
            },
            new CreateReviewImageDto
            {
                ImagePath = ValidImagePath,
                ThumbnailPath = ValidThumbnailPath,
                Caption = "Kamar tidur dari sudut lain"
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(CreateReviewRequestDto.Images)
            && error.ErrorMessage == "The same photo cannot be included twice in one review.");
    }

    [Test]
    public void Validate_MissingCaption_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateReviewImageDto
            {
                ImagePath = ValidImagePath,
                ThumbnailPath = ValidThumbnailPath,
                Caption = "   "
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.EndsWith(nameof(CreateReviewImageDto.Caption)));
    }

    [Test]
    public void Validate_ImagePathOutsideReviewDirectory_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateReviewImageDto
            {
                ImagePath = $"/images/temp/kosts/{ValidHexId}.webp",
                ThumbnailPath = ValidThumbnailPath,
                Caption = "Kamar tidur"
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.EndsWith(nameof(CreateReviewImageDto.ImagePath)));
    }

    [Test]
    public void Validate_ThumbnailPathWithoutThumbSuffix_HasValidationError()
    {
        // Arrange
        var dto = CreateValidDto(images:
        [
            new CreateReviewImageDto
            {
                ImagePath = ValidImagePath,
                ThumbnailPath = ValidImagePath,
                Caption = "Kamar tidur"
            }
        ]);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.EndsWith(nameof(CreateReviewImageDto.ThumbnailPath)));
    }

    private static CreateReviewRequestDto CreateValidDto(
        Guid? kostId = null,
        int rating = 5,
        string comment = "Kamar bersih dan tenang.",
        IReadOnlyList<CreateReviewImageDto>? images = null)
    {
        return new CreateReviewRequestDto
        {
            KostId = kostId ?? Guid.NewGuid(),
            Rating = rating,
            CleanlinessRating = 4,
            SafetyRating = 5,
            Comment = comment,
            Images = images ??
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
}
