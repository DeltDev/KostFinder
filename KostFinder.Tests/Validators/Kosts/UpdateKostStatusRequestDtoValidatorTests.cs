using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;
using KostFinder.Domain.Enums;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class UpdateKostStatusRequestDtoValidatorTests
{
    private UpdateKostStatusRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new UpdateKostStatusRequestDtoValidator();
    }

    [TestCase(PublicationStatus.Draft)]
    [TestCase(PublicationStatus.Published)]
    [TestCase(PublicationStatus.Archived)]
    public void Validate_ValidPublicationStatus_ValidationSucceeds(PublicationStatus status)
    {
        // Arrange
        var dto = new UpdateKostStatusRequestDto { Status = status };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_NullStatus_HasValidationError()
    {
        // Arrange
        var dto = new UpdateKostStatusRequestDto { Status = null };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostStatusRequestDto.Status));
    }

    [Test]
    public void Validate_InvalidEnumStatus_HasValidationError()
    {
        // Arrange
        var dto = new UpdateKostStatusRequestDto { Status = (PublicationStatus)999 };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateKostStatusRequestDto.Status));
    }
}

