using FluentAssertions;
using KostFinder.Application.Common.Result;
using NUnit.Framework;

namespace KostFinder.Tests.Common;

[TestFixture]
public class ServiceResultExtensionsTests
{
    [Test]
    public void ToErrorResponse_FailureResult_ReturnsErrorResponseWithMatchingMessageAndErrors()
    {
        // Arrange
        var result = ServiceResult<string>.Failure("Invalid credentials.", ServiceErrorType.Validation);

        // Act
        var errorResponse = result.ToErrorResponse();

        // Assert
        errorResponse.Should().NotBeNull();
        errorResponse.Message.Should().Be("Invalid credentials.");
        errorResponse.Errors.Should().ContainSingle().Which.Should().Be("Invalid credentials.");
    }

    [Test]
    public void ToErrorResponse_MultipleErrors_ReturnsErrorResponseWithMatchingErrors()
    {
        // Arrange
        var errors = new[] { "Field A is required.", "Field B is invalid." };
        var result = ServiceResult<string>.Failure("Validation failed.", ServiceErrorType.Validation, errors);

        // Act
        var errorResponse = result.ToErrorResponse();

        // Assert
        errorResponse.Should().NotBeNull();
        errorResponse.Message.Should().Be("Validation failed.");
        errorResponse.Errors.Should().BeEquivalentTo(errors);
    }
}

