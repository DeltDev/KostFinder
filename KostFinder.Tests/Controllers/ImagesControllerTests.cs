using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KostFinder.Tests.Controllers;

[TestFixture]
public class ImagesControllerTests
{
    private Mock<IFileStorageService> _fileStorageServiceMock = null!;
    private ImagesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _controller = new ImagesController(_fileStorageServiceMock.Object);
    }

    [Test]
    public async Task UploadKostImage_ValidFile_ReturnsCreatedWithStoredFile()
    {
        // Arrange
        var file = CreateFormFile();
        var storedFile = new StoredFileDto("/images/Kosts/photo.webp", "photo.webp", 1024);

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        // Act
        var result = await _controller.UploadKostImage(file, CancellationToken.None);

        // Assert
        result.Should().BeOfType<CreatedResult>();
        var createdResult = result as CreatedResult;
        createdResult!.Location.Should().Be(storedFile.Url);
        createdResult.Value.Should().Be(storedFile);
    }

    [Test]
    public async Task UploadKostImage_StorageFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var file = CreateFormFile();
        var failureResult = ServiceResult<StoredFileDto>.Failure("The file content is not a valid image.");

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UploadKostImage(file, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().BeOfType<ErrorResponse>();
        var error = badRequestResult.Value as ErrorResponse;
        error!.Message.Should().Be("The file content is not a valid image.");
    }

    [Test]
    public async Task UploadKostImage_NoFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Act
        var result = await _controller.UploadKostImage(null, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var error = (result as BadRequestObjectResult)!.Value as ErrorResponse;
        error!.Message.Should().Be("A non-empty image file is required.");

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadRoomImage_ValidFile_SavesUnderRoomsCategory()
    {
        // Arrange
        var file = CreateFormFile();
        var storedFile = new StoredFileDto("/images/Rooms/photo.webp", "photo.webp", 1024);
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        // Act
        var result = await _controller.UploadRoomImage(file, CancellationToken.None);

        // Assert
        result.Should().BeOfType<CreatedResult>();
        capturedRequest!.Category.Should().Be("Rooms");
        capturedRequest.ContentType.Should().Be("image/jpeg");
    }

    private static FormFile CreateFormFile()
    {
        var content = new MemoryStream([0xFF, 0xD8, 0xFF, 0xE0]);

        return new FormFile(content, 0, content.Length, "file", "photo.jpg")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };
    }
}
