using System.Text.Json;
using FluentAssertions;
using KostFinder.API.Middlewares;
using KostFinder.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace KostFinder.Tests.Middlewares;

[TestFixture]
public class GlobalExceptionHandlerTests
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private Mock<ILogger<GlobalExceptionHandler>> _loggerMock = null!;
    private GlobalExceptionHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _loggerMock = new Mock<ILogger<GlobalExceptionHandler>>();
        _handler = new GlobalExceptionHandler(_loggerMock.Object);
    }

    [Test]
    public async Task TryHandleAsync_UnhandledException_ReturnsTrueAndSetsStatusCode500()
    {
        // Arrange
        var context = new DefaultHttpContext
        {
            Response = { Body = new MemoryStream() }
        };
        var exception = new InvalidOperationException("Database connection failed.");

        // Act
        var handled = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBody = await JsonSerializer.DeserializeAsync<ErrorResponse>(
            context.Response.Body,
            SerializerOptions);
        responseBody.Should().NotBeNull();
        responseBody!.Message.Should().Be("An unexpected error occurred while processing your request.");
    }

    [Test]
    public async Task TryHandleAsync_UnhandledException_LogsErrorWithExceptionDetails()
    {
        // Arrange
        var context = new DefaultHttpContext
        {
            Response = { Body = new MemoryStream() }
        };
        var exception = new NullReferenceException("Object reference not set.");

        // Act
        await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
