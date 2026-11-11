using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class StorageControllerTests
{
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private StorageController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _controller = new StorageController(_fileStorageServiceMock.Object);
    }

    [Test]
    public async Task UploadImageAsync_ValidFile_ReturnsCreatedWithStoredFile()
    {
        // Arrange
        var file = CreateFormFile();
        var storedFile = new StoredFileDto("/images/kosts/photo.webp", "photo.webp", 1024);

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        // Act
        var result = await _controller.UploadImageAsync(file, "kosts", CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Location.Should().Be(storedFile.Url);
        createdResult.Value.Should().Be(storedFile);
    }

    [Test]
    public async Task UploadImageAsync_StorageFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var file = CreateFormFile();
        var failureResult = ServiceResult<StoredFileDto>.Failure("The file content is not a valid image.");

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UploadImageAsync(file, "kosts", CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("The file content is not a valid image.");
    }

    [Test]
    public async Task UploadImageAsync_NoFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Act
        var result = await _controller.UploadImageAsync(null, "kosts", CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("A non-empty image file is required.");

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadImageAsync_EmptyFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Arrange
        var file = CreateFormFile(contentLength: 0);

        // Act
        var result = await _controller.UploadImageAsync(file, "kosts", CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadImageAsync_RoomsCategory_PassesRoomsToStorage()
    {
        // Arrange
        var file = CreateFormFile();
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(new StoredFileDto("/images/rooms/a.webp", "a.webp", 10)));

        // Act
        await _controller.UploadImageAsync(file, "rooms", CancellationToken.None);

        // Assert
        capturedRequest!.Category.Should().Be("rooms");
        capturedRequest.ContentType.Should().Be("image/jpeg");
        capturedRequest.OriginalFileName.Should().Be("photo.jpg");
    }

    [Test]
    public async Task UploadImageAsync_CategoryOmitted_DefaultsToKosts()
    {
        // Arrange
        var file = CreateFormFile();
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(new StoredFileDto("/images/kosts/a.webp", "a.webp", 10)));

        // Act
        await _controller.UploadImageAsync(file, null, CancellationToken.None);

        // Assert
        capturedRequest!.Category.Should().Be("kosts");
    }

    [Test]
    public async Task UploadImageAsync_CancellationTokenProvided_PassesTokenToStorage()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var file = CreateFormFile();

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(new StoredFileDto("/images/kosts/a.webp", "a.webp", 10)));

        // Act
        await _controller.UploadImageAsync(file, "kosts", cancellationTokenSource.Token);

        // Assert
        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), cancellationTokenSource.Token),
            Times.Once);
    }

    [Test]
    public void StorageController_IsDecorated_RequiresAuthentication()
    {
        // Arrange
        var controllerType = typeof(StorageController);

        // Act
        var authorizeAttribute = controllerType.GetCustomAttributes(typeof(AuthorizeAttribute), true);
        var allowAnonymousAttribute = controllerType
            .GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        authorizeAttribute.Should().NotBeEmpty();
        allowAnonymousAttribute.Should().BeEmpty();
    }

    [Test]
    public void StorageController_RouteIsSet_ServesApiStorage()
    {
        // Arrange
        var routeAttribute = typeof(StorageController)
            .GetCustomAttributes(typeof(RouteAttribute), true)
            .Cast<RouteAttribute>()
            .Single();

        // Act
        var route = routeAttribute.Template;

        // Assert
        route.Should().Be("api/storage");
    }

    [Test]
    public void UploadImageAsync_ActionIsMapped_PostsToImages()
    {
        // Arrange
        var action = typeof(StorageController).GetMethod(nameof(StorageController.UploadImageAsync));

        // Act
        var httpPostAttribute = action?
            .GetCustomAttributes(typeof(HttpPostAttribute), true)
            .Cast<HttpPostAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        httpPostAttribute.Should().NotBeNull();
        httpPostAttribute!.Template.Should().Be("images");
    }

    [Test]
    public void UploadImageAsync_ActionIsDecorated_LimitsRequestBodySize()
    {
        // Arrange
        var action = typeof(StorageController).GetMethod(nameof(StorageController.UploadImageAsync));

        // Act
        var requestSizeLimitAttribute = action?
            .GetCustomAttributes(typeof(RequestSizeLimitAttribute), true)
            .Cast<RequestSizeLimitAttribute>()
            .SingleOrDefault();

        // Assert
        action.Should().NotBeNull();
        requestSizeLimitAttribute.Should().NotBeNull();
    }

    private static FormFile CreateFormFile(int contentLength = 4)
    {
        var content = new MemoryStream([0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x00]);

        return new FormFile(content, 0, contentLength, "file", "photo.jpg")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };
    }
}
