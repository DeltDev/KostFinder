using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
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
    public async Task UploadKostImageAsync_ValidFile_ReturnsCreatedWithStoredFile()
    {
        // Arrange
        var file = CreateFormFile();
        var storedFile = StoredFile("kosts", "photo");

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        // Act
        var result = await _controller.UploadKostImageAsync(file, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Location.Should().Be(storedFile.Url);
        createdResult.Value.Should().Be(storedFile);
    }

    [Test]
    public async Task UploadKostImageAsync_ValidFile_PassesKostsCategoryToStorage()
    {
        // Arrange
        var file = CreateFormFile();
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("kosts", "photo")));

        // Act
        await _controller.UploadKostImageAsync(file, CancellationToken.None);

        // Assert
        capturedRequest!.Category.Should().Be(ImagesController.KostsCategory);
        capturedRequest.ContentType.Should().Be("image/jpeg");
        capturedRequest.OriginalFileName.Should().Be("photo.jpg");
    }

    [Test]
    public async Task UploadRoomImageAsync_ValidFile_PassesRoomsCategoryToStorage()
    {
        // Arrange
        var file = CreateFormFile();
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("rooms", "room")));

        // Act
        var result = await _controller.UploadRoomImageAsync(file, CancellationToken.None);

        // Assert
        result.Should().BeOfType<CreatedResult>();
        capturedRequest!.Category.Should().Be(ImagesController.RoomsCategory);
    }

    [Test]
    public async Task UploadKostImageAsync_StorageFailure_ReturnsBadRequestWithErrorResponse()
    {
        // Arrange
        var file = CreateFormFile();
        var failureResult = ServiceResult<StoredFileDto>.Failure("The file content is not a valid image.", ServiceErrorType.Validation);

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UploadKostImageAsync(file, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("The file content is not a valid image.");
    }

    [Test]
    public async Task UploadKostImageAsync_NoFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Act
        var result = await _controller.UploadKostImageAsync(null, CancellationToken.None);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("A non-empty image file is required.");

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadRoomImageAsync_EmptyFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Arrange
        var file = CreateFormFile(contentLength: 0);

        // Act
        var result = await _controller.UploadRoomImageAsync(file, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadKostImageAsync_CancellationTokenProvided_PassesTokenToStorage()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;
        var file = CreateFormFile();

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("kosts", "photo")));

        // Act
        await _controller.UploadKostImageAsync(file, token);

        // Assert
        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), token),
            Times.Once);
    }

    [Test]
    public void ImagesController_IsDecorated_RequiresAuthentication()
    {
        // Arrange
        var controllerType = typeof(ImagesController);

        // Act
        var authorizeAttribute = controllerType.GetCustomAttributes(typeof(AuthorizeAttribute), true);
        var allowAnonymousAttribute = controllerType
            .GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        authorizeAttribute.Should().NotBeEmpty();
        allowAnonymousAttribute.Should().BeEmpty();
    }

    [Test]
    public void ImagesController_RouteIsSet_ServesApiImages()
    {
        // Arrange
        var routeAttribute = typeof(ImagesController)
            .GetCustomAttributes(typeof(RouteAttribute), true)
            .Cast<RouteAttribute>()
            .Single();

        // Act
        var route = routeAttribute.Template;

        // Assert
        route.Should().Be("api/images");
    }

    [Test]
    public void UploadKostImageAsync_ActionIsMapped_PostsToKostsRoute()
    {
        // Act
        var template = HttpPostTemplateOf(nameof(ImagesController.UploadKostImageAsync));

        // Assert
        template.Should().Be("kosts");
    }

    [Test]
    public void UploadRoomImageAsync_ActionIsMapped_PostsToRoomsRoute()
    {
        // Act
        var template = HttpPostTemplateOf(nameof(ImagesController.UploadRoomImageAsync));

        // Assert
        template.Should().Be("rooms");
    }

    [Test]
    public void UploadActions_AreDecorated_LimitRequestBodySize()
    {
        // Act
        var kostLimit = RequestSizeLimitOf(nameof(ImagesController.UploadKostImageAsync));
        var roomLimit = RequestSizeLimitOf(nameof(ImagesController.UploadRoomImageAsync));
        var reviewLimit = RequestSizeLimitOf(nameof(ImagesController.UploadReviewImageAsync));

        // Assert
        kostLimit.Should().NotBeNull();
        roomLimit.Should().NotBeNull();
        reviewLimit.Should().NotBeNull();
    }

    [Test]
    public async Task GetImageAsync_StoredImage_ReturnsWebpFileContent()
    {
        // Arrange
        var webpBytes = "RIFF....WEBP"u8.ToArray();
        var storedImage = new StoredImageDto(webpBytes, "image/webp");

        _fileStorageServiceMock
            .Setup(service => service.GetImageAsync("kosts", "abc.webp", It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredImageDto>.Success(storedImage));

        // Act
        var result = await _controller.GetImageAsync("kosts", "abc.webp", CancellationToken.None);

        // Assert
        var fileResult = result.Should().BeOfType<FileContentResult>().Subject;
        fileResult.ContentType.Should().Be("image/webp");
        fileResult.FileContents.Should().BeEquivalentTo(webpBytes);
    }

    [Test]
    public async Task GetImageAsync_ImageNotAvailable_ReturnsNotFound()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(service => service.GetImageAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredImageDto>.Failure("The image 'abc.webp' was not found.", ServiceErrorType.NotFound));

        // Act
        var result = await _controller.GetImageAsync("kosts", "abc.webp", CancellationToken.None);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        notFoundResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("The image 'abc.webp' was not found.");
    }

    [Test]
    public void GetImageAsync_ActionIsMapped_AllowsAnonymousImageRequests()
    {
        // Arrange
        var action = typeof(ImagesController).GetMethod(nameof(ImagesController.GetImageAsync));

        // Act
        var httpGetAttribute = action?
            .GetCustomAttributes(typeof(HttpGetAttribute), true)
            .Cast<HttpGetAttribute>()
            .SingleOrDefault();

        var allowAnonymousAttribute = action?
            .GetCustomAttributes(typeof(AllowAnonymousAttribute), true);

        // Assert
        action.Should().NotBeNull();
        httpGetAttribute.Should().NotBeNull();
        httpGetAttribute!.Template.Should().Be("/images/temp/{category}/{fileName}");
        allowAnonymousAttribute.Should().NotBeEmpty();
    }

    [Test]
    public async Task UploadReviewImageAsync_ValidFile_ReturnsCreatedWithStoredWebpFile()
    {
        // Arrange
        var storedFile = StoredFile("reviews", "review");

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        // Act
        var result = await _controller.UploadReviewImageAsync(CreateFormFile(), CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.Location.Should().Be(storedFile.Url);
        createdResult.Value.Should().BeOfType<StoredFileDto>().Which.Should().Be(storedFile);
    }

    [Test]
    public async Task UploadReviewImageAsync_ValidFile_StoresUnderReviewsCategory()
    {
        // Arrange
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("reviews", "review")));

        // Act
        await _controller.UploadReviewImageAsync(CreateFormFile(), CancellationToken.None);

        // Assert
        capturedRequest!.Category.Should().Be(ImagesController.ReviewCategory);
    }

    [Test]
    public async Task UploadReviewImageAsync_NoFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Act
        var result = await _controller.UploadReviewImageAsync(null, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>()
            .Which.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("A non-empty image file is required.");

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadReviewImageAsync_StorageFailure_ReturnsBadRequest()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Failure("The file content is not a valid image.", ServiceErrorType.Validation));

        // Act
        var result = await _controller.UploadReviewImageAsync(CreateFormFile(), CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>()
            .Which.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("The file content is not a valid image.");
    }

    [Test]
    public void UploadReviewImageAsync_ActionIsMapped_PostsToReviewsRoute()
    {
        // Act
        var template = HttpPostTemplateOf(nameof(ImagesController.UploadReviewImageAsync));

        // Assert
        template.Should().Be("reviews");
    }

    [Test]
    public void UploadReviewImageAsync_IsDecorated_RestrictsRolesToReviewAuthors()
    {
        // Act
        var roles = RolesOf(nameof(ImagesController.UploadReviewImageAsync));

        // Assert
        roles.Should().BeEquivalentTo("User", "HumanResources", "Admin");
    }

    [Test]
    public void UploadKostImageAsync_IsDecorated_RestrictsRolesToKostManagers()
    {
        // Act
        var roles = RolesOf(nameof(ImagesController.UploadKostImageAsync));

        // Assert
        roles.Should().BeEquivalentTo("KostOwner", "HumanResources", "Admin");
    }

    [Test]
    public void UploadRoomImageAsync_IsDecorated_RestrictsRolesToKostManagers()
    {
        // Act
        var roles = RolesOf(nameof(ImagesController.UploadRoomImageAsync));

        // Assert
        roles.Should().BeEquivalentTo("KostOwner", "HumanResources", "Admin");
    }


    [Test]
    public async Task ReplaceReviewImageAsync_ValidFile_ReturnsOkWithStoredFile()
    {
        // Arrange
        var storedFile = StoredFile("reviews", "review");
        _fileStorageServiceMock
            .Setup(s => s.ReplaceFileAsync(
                It.IsAny<FileUploadRequest>(),
                "review.webp",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        // Act
        var result = await _controller.ReplaceReviewImageAsync(
            "review.webp",
            CreateFormFile(),
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().BeOfType<StoredFileDto>().Which.Should().Be(storedFile);
    }

    [Test]
    public async Task ReplaceReviewImageAsync_ImageNotStored_ReturnsNotFound()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s => s.ReplaceFileAsync(
                It.IsAny<FileUploadRequest>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Failure(
                "The image 'review.webp' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.ReplaceReviewImageAsync(
            "review.webp",
            CreateFormFile(),
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>()
            .Which.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("The image 'review.webp' was not found.");
    }

    [Test]
    public async Task ReplaceReviewImageAsync_NoFile_ReturnsBadRequestWithoutCallingStorage()
    {
        // Act
        var result = await _controller.ReplaceReviewImageAsync("review.webp", null, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>()
            .Which.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("A non-empty image file is required.");

        _fileStorageServiceMock.Verify(
            s => s.ReplaceFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public void ReplaceReviewImageAsync_ActionIsMapped_PutsToReviewsFileNameRoute()
    {
        // Act
        var template = HttpPutTemplateOf(nameof(ImagesController.ReplaceReviewImageAsync));

        // Assert
        template.Should().Be("reviews/{fileName}");
    }

    [Test]
    public void ReplaceReviewImageAsync_IsDecorated_RestrictsRolesToReviewAuthors()
    {
        // Act
        var roles = RolesOf(nameof(ImagesController.ReplaceReviewImageAsync));

        // Assert
        roles.Should().BeEquivalentTo("User", "HumanResources", "Admin");
    }

    private static string? HttpPutTemplateOf(string actionName)
    {
        var action = typeof(ImagesController).GetMethod(actionName);

        action.Should().NotBeNull();
        return action!
            .GetCustomAttributes(typeof(HttpPutAttribute), true)
            .Cast<HttpPutAttribute>()
            .Single()
            .Template;
    }

    private static string? HttpPostTemplateOf(string actionName)
    {
        var action = typeof(ImagesController).GetMethod(actionName);

        action.Should().NotBeNull();
        return action!
            .GetCustomAttributes(typeof(HttpPostAttribute), true)
            .Cast<HttpPostAttribute>()
            .Single()
            .Template;
    }

    private static RequestSizeLimitAttribute? RequestSizeLimitOf(string actionName) =>
        typeof(ImagesController)
            .GetMethod(actionName)!
            .GetCustomAttributes(typeof(RequestSizeLimitAttribute), true)
            .Cast<RequestSizeLimitAttribute>()
            .SingleOrDefault();

    private static string[] RolesOf(string actionName)
    {
        var action = typeof(ImagesController).GetMethod(actionName);

        action.Should().NotBeNull();
        return action!
            .GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>()
            .Single()
            .Roles!
            .Split(',', StringSplitOptions.RemoveEmptyEntries);
    }

    private static StoredFileDto StoredFile(string category, string baseName) =>
        new(
            $"/images/temp/{category}/{baseName}.webp",
            $"{baseName}.webp",
            1024,
            $"/images/temp/{category}/{baseName}_thumb.webp",
            $"{baseName}_thumb.webp",
            10);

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
