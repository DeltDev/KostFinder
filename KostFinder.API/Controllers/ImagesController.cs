using KostFinder.API.Filters;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

/// <summary>
///     Uploads and serves property images. Uploads are split per kind of property photo:
///     kosts, rooms and kost reviews each have their own route and their own storage folder.
/// </summary>
[ApiController]
[Route("api/images")]
[Authorize]
public class ImagesController(
    IFileStorageService fileStorageService,
    IReviewImageService reviewImageService) : ControllerBase
{
    /// <summary>
    ///     Storage category of kost photos, also the route segment that uploads them.
    /// </summary>
    public const string KostsCategory = "kosts";

    /// <summary>
    ///     Storage category of room photos, also the route segment that uploads them.
    /// </summary>
    public const string RoomsCategory = "rooms";

    /// <summary>
    ///     Storage category of photos for kost reviews, also the route segment that uploads them.
    /// </summary>
    public const string ReviewCategory = "reviews";

    /// <summary>
    ///     Room for multipart headers and boundaries on top of the payload itself.
    /// </summary>
    private const long MultipartOverheadBytes = 64 * 1024;

    /// <summary>
    ///     Largest accepted HTTP request. The service enforces the exact file limit;
    ///     this cap makes the server reject oversized bodies with 413 before buffering them.
    /// </summary>
    private const long MaxUploadRequestBytes = FileStorageOptions.DefaultMaxFileSizeBytes + MultipartOverheadBytes;

    /// <summary>
    ///     Upload a kost photo (JPG, PNG or WebP, max 5 MB).
    /// </summary>
    /// <remarks>
    ///     The image is validated, converted to WebP, downscaled to at most 1920 px on its longest edge and
    ///     stored on disk as `Storage/Images/temp/kosts/{guid}.webp`. A second, smaller WebP thumbnail
    ///     (`{guid}_thumb.webp`, longest edge 320 px) is generated from the same upload and maps to the
    ///     `thumbnailPath` column of the kost image table. The response carries the public, relative URLs;
    ///     the matching image route serves the stored WebP when it is requested.
    ///
    ///     Allowed roles: KostOwner, HumanResources, Admin. Other authenticated roles receive 403.
    ///
    ///     Sample request (multipart/form-data):
    ///
    ///         file:     photo.jpg
    ///
    ///     Sample response:
    ///
    ///         {
    ///           "url": "/images/temp/kosts/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "fileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "sizeBytes": 184320,
    ///           "thumbnailUrl": "/images/temp/kosts/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///           "thumbnailFileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///           "thumbnailSizeBytes": 9216
    ///         }
    /// </remarks>
    /// <param name="file">The image to store. Required, must be non-empty.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The image and its thumbnail were stored; the body holds their public URLs and the Location header points at the image.</response>
    /// <response code="400">The file is missing, empty, not a supported image, or exceeds the size limit.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="413">The request body exceeds the maximum accepted request size.</response>
    [HttpPost(KostsCategory)]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [RequestBodyLimit(MaxUploadRequestBytes)]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    // `file` deliberately carries no binding attribute: Swashbuckle cannot generate a document for
    // `[FromForm] IFormFile` and infers the form source from the declared content type anyway.
    public Task<IActionResult> UploadKostImageAsync(
        IFormFile? file,
        CancellationToken cancellationToken) =>
        StoreImageAsync(KostsCategory, file, cancellationToken);

    /// <summary>
    ///     Upload a room photo (JPG, PNG or WebP, max 5 MB).
    /// </summary>
    /// <remarks>
    ///     Identical to the kost upload, except the files land in `Storage/Images/temp/rooms/` and the
    ///     public URLs start with `/images/temp/rooms/`, to match the `thumbnailPath` column of the room image
    ///     table.
    ///
    ///     Allowed roles: KostOwner, HumanResources, Admin. Other authenticated roles receive 403.
    ///
    ///     Sample response:
    ///
    ///         {
    ///           "url": "/images/temp/rooms/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "fileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "sizeBytes": 184320,
    ///           "thumbnailUrl": "/images/temp/rooms/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///           "thumbnailFileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///           "thumbnailSizeBytes": 9216
    ///         }
    /// </remarks>
    /// <param name="file">The image to store. Required, must be non-empty.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The image and its thumbnail were stored; the body holds their public URLs and the Location header points at the image.</response>
    /// <response code="400">The file is missing, empty, not a supported image, or exceeds the size limit.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="413">The request body exceeds the maximum accepted request size.</response>
    [HttpPost(RoomsCategory)]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [RequestBodyLimit(MaxUploadRequestBytes)]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> UploadRoomImageAsync(
        IFormFile? file,
        CancellationToken cancellationToken) =>
        StoreImageAsync(RoomsCategory, file, cancellationToken);
    
    /// <summary>
    ///     Upload a photo of a kost review (JPG, PNG or WebP, max 5 MB) and, when a review id is supplied,
    ///     attach it to that review.
    /// </summary>
    /// <remarks>
    ///     The image is validated, converted to WebP, downscaled to at most 1920 px on its longest edge and
    ///     stored on disk as `Storage/Images/temp/reviews/{guid}.webp` with a 320 px WebP thumbnail beside it,
    ///     mirroring the kost and room uploads.
    ///
    ///     Without `reviewId` the upload only returns the temporary URLs, so the photo can be attached later by
    ///     the request that creates the review. With `reviewId` the temporary pair is promoted to
    ///     `Storage/Images/reviews/` and a row is written to `ReviewImages` holding `imagePath`,
    ///     `thumbnailPath` and `caption`; the response then also carries that persisted row.
    ///
    ///     Allowed roles: User, HumanResources, Admin — the roles that write reviews. Other authenticated roles
    ///     receive 403. Attaching to a review written by someone else is only allowed for HumanResources and
    ///     Admin; the author may attach photos to their own review.
    ///
    ///     Sample request (multipart/form-data):
    ///
    ///         file:     bathroom.jpg
    ///         reviewId: 3f1a2b3c4d5e46a7b8c9d0e1f2a3b4c5   (optional)
    ///         caption:  Kamar mandi bersih               (optional, max 255 characters)
    ///
    ///     Sample response with an attached review image:
    ///
    ///         {
    ///           "file": {
    ///             "url": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///             "fileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///             "sizeBytes": 184320,
    ///             "thumbnailUrl": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///             "thumbnailFileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///             "thumbnailSizeBytes": 9216
    ///           },
    ///           "reviewImage": {
    ///             "id": "5b6c7d8e9f00112233445566778899aa",
    ///             "reviewId": "3f1a2b3c4d5e46a7b8c9d0e1f2a3b4c5",
    ///             "imagePath": "/images/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///             "thumbnailPath": "/images/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///             "caption": "Kamar mandi bersih"
    ///           }
    ///         }
    /// </remarks>
    /// <param name="file">The image to store. Required, must be non-empty.</param>
    /// <param name="reviewId">Review to attach the photo to; when omitted, `reviewImage` in the response is null.</param>
    /// <param name="caption">Optional caption for the photo, trimmed and capped at 255 characters.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The image and its thumbnail were stored; the body also holds the ReviewImages row when a review id was supplied.</response>
    /// <response code="400">The file is missing, empty, unsupported, oversized, or the caption exceeds 255 characters.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller role may not upload review photos, or may not attach photos to that review.</response>
    /// <response code="404">No review exists for the supplied id.</response>
    /// <response code="413">The request body exceeds the maximum accepted request size.</response>
    [HttpPost(ReviewCategory)]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [RequestBodyLimit(MaxUploadRequestBytes)]
    [ProducesResponseType(typeof(ReviewImageUploadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UploadReviewImageAsync(
        IFormFile? file,
        [FromForm] Guid? reviewId,
        [FromForm] string? caption,
        CancellationToken cancellationToken)
    {
        var saveResult = await SaveImageAsync(ReviewCategory, file, cancellationToken);
        if (!saveResult.IsSuccess)
        {
            return BadRequest(saveResult.ToErrorResponse());
        }

        var storedFile = saveResult.Data!;
        if (reviewId is null)
        {
            return Created(storedFile.Url, new ReviewImageUploadDto(storedFile, null));
        }

        var attachResult = await reviewImageService.AttachAsync(
            reviewId.Value,
            new ImagePathPairDto(storedFile.Url, storedFile.ThumbnailUrl),
            caption,
            cancellationToken);
        if (!attachResult.IsSuccess)
        {
            return MapErrorResult(attachResult);
        }

        return Created(storedFile.Url, new ReviewImageUploadDto(storedFile, attachResult.Data));
    }

    /// <summary>
    ///     Store an uploaded image under <paramref name="category"/> and answer 201 Created.
    /// </summary>
    private async Task<IActionResult> StoreImageAsync(
        string category,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        var result = await SaveImageAsync(category, file, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result.ToErrorResponse());
        }

        return Created(result.Data!.Url, result.Data);
    }

    /// <summary>
    ///     Validate and persist an upload under <paramref name="category"/>.
    /// </summary>
    private async Task<ServiceResult<StoredFileDto>> SaveImageAsync(
        string category,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return ServiceResult<StoredFileDto>.Failure("A non-empty image file is required.");
        }

        await using var stream = file.OpenReadStream();

        return await fileStorageService.SaveFileAsync(
            new FileUploadRequest(stream, file.FileName, file.ContentType, category),
            cancellationToken);
    }

    private IActionResult MapErrorResult<T>(ServiceResult<T> result)
    {
        return result.ErrorType switch
        {
            ServiceErrorType.Unauthorized => Unauthorized(result.ToErrorResponse()),
            ServiceErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result.ToErrorResponse()),
            ServiceErrorType.NotFound => NotFound(result.ToErrorResponse()),
            ServiceErrorType.Conflict => Conflict(result.ToErrorResponse()),
            _ => BadRequest(result.ToErrorResponse())
        };
    }

    /// <summary>
    ///     Serve a stored image.
    /// </summary>
    /// <remarks>
    ///     Uploads are stored on disk as `Storage/Images/temp/{category}/{guid}.webp`, already encoded as
    ///     WebP, so this route maps the public URL to that file and returns `image/webp`.
    ///
    ///     Sample: GET /images/temp/kosts/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp
    /// </remarks>
    /// <param name="category">Storage folder: `kosts` or `rooms`.</param>
    /// <param name="fileName">Image name: `{guid}.webp`, or `{guid}_thumb.webp` for its thumbnail.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">The WebP bytes of the stored image.</response>
    /// <response code="404">The image name is invalid or nothing is stored under it.</response>
    [HttpGet("/images/temp/{category}/{fileName}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "image/webp")]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound, "application/json")]
    public async Task<IActionResult> GetImageAsync(
        string category,
        string fileName,
        CancellationToken cancellationToken)
    {
        var result = await fileStorageService.GetImageAsync(category, fileName, cancellationToken);
        if (!result.IsSuccess)
        {
            return NotFound(result.ToErrorResponse());
        }

        return File(result.Data!.Content, result.Data.ContentType);
    }
}
