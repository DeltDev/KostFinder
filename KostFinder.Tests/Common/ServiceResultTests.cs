using FluentAssertions;
using KostFinder.Application.Common.Result;
using NUnit.Framework;

namespace KostFinder.Tests.Common;

[TestFixture]
public class ServiceResultTests
{
    [Test]
    public void Success_WithMessage_LeavesErrorsEmpty()
    {
        // Arrange & Act
        var result = ServiceResult<string>.Success("data", "Operation succeeded.");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Operation succeeded.");
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Failure_WithoutErrors_DefaultsErrorsToMessage()
    {
        // Arrange & Act
        var result = ServiceResult<string>.Failure("Invalid request.", ServiceErrorType.Validation);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Invalid request.");
        result.Errors.Should().ContainSingle().Which.Should().Be("Invalid request.");
    }
}
