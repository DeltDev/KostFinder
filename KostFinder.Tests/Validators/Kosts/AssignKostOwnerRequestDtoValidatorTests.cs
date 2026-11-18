using FluentAssertions;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Validators.Kosts;

namespace KostFinder.Tests.Validators.Kosts;

[TestFixture]
public class AssignKostOwnerRequestDtoValidatorTests
{
    private AssignKostOwnerRequestDtoValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new AssignKostOwnerRequestDtoValidator();
    }

    [Test]
    public void Validate_ValidOwnerId_ValidationSucceeds()
    {
        // Arrange
        var dto = new AssignKostOwnerRequestDto(Guid.NewGuid());

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_NullOwnerId_ValidationSucceeds()
    {
        // Arrange
        var dto = new AssignKostOwnerRequestDto(null);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_EmptyGuidOwnerId_ValidationFails()
    {
        // Arrange
        var dto = new AssignKostOwnerRequestDto(Guid.Empty);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(AssignKostOwnerRequestDto.OwnerId)
            && e.ErrorMessage == "Owner ID must not be an empty GUID."
        );
    }
}
