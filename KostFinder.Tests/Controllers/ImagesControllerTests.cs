using FluentAssertions;
using KostFinder.API.Controllers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.DTOs.Reviews;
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
    private Mock<IReviewImageService> _reviewImageServiceMock = null!;
    private ImagesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _reviewImageServiceMock = new Mock<IReviewImageService>();
        _controller = new ImagesController(_fileStorageServiceMock.Object, _reviewImageServiceMock.Object);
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
        var failureResult = ServiceResult<StoredFileDto>.Failure("The file content is not a valid image.");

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
        var file = CreateFormFile();

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("kosts", "photo")));

        // Act
        await _controller.UploadKostImageAsync(file, cancellationTokenSource.Token);

        // Assert
        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), cancellationTokenSource.Token),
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
            .ReturnsAsync(ServiceResult<StoredImageDto>.Failure("The image 'abc.webp' was not found."));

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
    public async Task UploadReviewImageAsync_ValidFileWithoutReviewId_StoresReviewsCategoryAndSkipsAttach()
    {
        // Arrange
        var file = CreateFormFile();
        FileUploadRequest? capturedRequest = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<FileUploadRequest, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("reviews", "review")));

        // Act
        var result = await _controller.UploadReviewImageAsync(file, null, null, CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        var payload = createdResult.Value.Should().BeOfType<ReviewImageUploadDto>().Subject;
        payload.ReviewImage.Should().BeNull();
        payload.File.Url.Should().Be("/images/temp/reviews/review.webp");
        capturedRequest!.Category.Should().Be(ImagesController.ReviewCategory);

        _reviewImageServiceMock.Verify(
            s => s.AttachAsync(
                It.IsAny<Guid>(),
                It.IsAny<ImagePathPairDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadReviewImageAsync_WithReviewId_AttachesUploadedPathsAndReturnsPersistedImage()
    {
        // Arrange
        var reviewId = Guid.NewGuid();
        var storedFile = StoredFile("reviews", "review");
        var persisted = new ReviewImageDto(
            Guid.NewGuid(),
            reviewId,
            "/images/reviews/review.webp",
            "/images/reviews/review_thumb.webp",
            "Kamar mandi bersih");

        Guid capturedReviewId = Guid.Empty;
        ImagePathPairDto? capturedPaths = null;
        string? capturedCaption = null;

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(storedFile));

        _reviewImageServiceMock
            .Setup(s => s.AttachAsync(
                It.IsAny<Guid>(),
                It.IsAny<ImagePathPairDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .Callback<Guid, ImagePathPairDto, string?, CancellationToken>((id, paths, caption, _) =>
            {
                capturedReviewId = id;
                capturedPaths = paths;
                capturedCaption = caption;
            })
            .ReturnsAsync(ServiceResult<ReviewImageDto>.Success(persisted));

        // Act
        var result = await _controller.UploadReviewImageAsync(
            CreateFormFile(),
            reviewId,
            "Kamar mandi bersih",
            CancellationToken.None);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
        createdResult.Location.Should().Be(storedFile.Url);
        var payload = createdResult.Value.Should().BeOfType<ReviewImageUploadDto>().Subject;
        payload.File.Should().Be(storedFile);
        payload.ReviewImage.Should().Be(persisted);

        capturedReviewId.Should().Be(reviewId);
        capturedPaths!.ImagePath.Should().Be(storedFile.Url);
        capturedPaths.ThumbnailPath.Should().Be(storedFile.ThumbnailUrl);
        capturedCaption.Should().Be("Kamar mandi bersih");
    }

    [Test]
    public async Task UploadReviewImageAsync_AttachForbidden_ReturnsForbiddenWithErrorResponse()
    {
        // Arrange
        const string message = "You do not have permission to attach an image to this review.";

        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("reviews", "review")));

        _reviewImageServiceMock
            .Setup(s => s.AttachAsync(
                It.IsAny<Guid>(),
                It.IsAny<ImagePathPairDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ReviewImageDto>.Failure(message, ServiceErrorType.Forbidden));

        // Act
        var result = await _controller.UploadReviewImageAsync(
            CreateFormFile(),
            Guid.NewGuid(),
            null,
            CancellationToken.None);

        // Assert
        var objectResult = result.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        objectResult.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be(message);
    }

    [Test]
    public async Task UploadReviewImageAsync_UnknownReview_ReturnsNotFound()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Success(StoredFile("reviews", "review")));

        _reviewImageServiceMock
            .Setup(s => s.AttachAsync(
                It.IsAny<Guid>(),
                It.IsAny<ImagePathPairDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<ReviewImageDto>.Failure(
                "Review '3f1a2b3c' was not found.",
                ServiceErrorType.NotFound));

        // Act
        var result = await _controller.UploadReviewImageAsync(
            CreateFormFile(),
            Guid.NewGuid(),
            null,
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Test]
    public async Task UploadReviewImageAsync_NoFile_ReturnsBadRequestWithoutCallingStorageOrAttach()
    {
        // Act
        var result = await _controller.UploadReviewImageAsync(null, Guid.NewGuid(), null, CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>()
            .Which.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("A non-empty image file is required.");

        _fileStorageServiceMock.Verify(
            s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _reviewImageServiceMock.Verify(
            s => s.AttachAsync(
                It.IsAny<Guid>(),
                It.IsAny<ImagePathPairDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task UploadReviewImageAsync_StorageFailure_ReturnsBadRequestWithoutAttaching()
    {
        // Arrange
        _fileStorageServiceMock
            .Setup(s => s.SaveFileAsync(It.IsAny<FileUploadRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ServiceResult<StoredFileDto>.Failure("The file content is not a valid image."));

        // Act
        var result = await _controller.UploadReviewImageAsync(
            CreateFormFile(),
            Guid.NewGuid(),
            null,
            CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>()
            .Which.Value.Should().BeOfType<ErrorResponse>()
            .Which.Message.Should().Be("The file content is not a valid image.");

        _reviewImageServiceMock.Verify(
            s => s.AttachAsync(
                It.IsAny<Guid>(),
                It.IsAny<ImagePathPairDto>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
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
