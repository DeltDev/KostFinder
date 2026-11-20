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
public class ImagesController(IFileStorageService fileStorageService) : ControllerBase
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
    private const long MaxUploadRequestBytes = FileStorageOptions.Defaults.MaxFileSizeBytes + MultipartOverheadBytes;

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
    ///     Upload a photo of a kost review (JPG, PNG or WebP, max 5 MB).
    /// </summary>
    /// <remarks>
    ///     The image is validated, converted to WebP, downscaled to at most 1920 px on its longest edge and
    ///     stored on disk as `Storage/Images/temp/reviews/{guid}.webp` with a 320 px WebP thumbnail beside it,
    ///     mirroring the kost and room uploads.
    ///
    ///     This route only uploads the file and writes nothing to the database. The response carries the
    ///     public, relative URLs; the review request that creates or updates the review persists them later
    ///     (promote to `Storage/Images/reviews/` and insert the `ReviewImages` row).
    ///
    ///     Allowed roles: User, HumanResources, Admin — the roles that write reviews. Other authenticated roles
    ///     receive 403.
    ///
    ///     Sample request (multipart/form-data):
    ///
    ///         file: bathroom.jpg
    ///
    ///     Sample response:
    ///
    ///         {
    ///           "url": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "fileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "sizeBytes": 184320,
    ///           "thumbnailUrl": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///           "thumbnailFileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///           "thumbnailSizeBytes": 9216
    ///         }
    /// </remarks>
    /// <param name="file">The image to store. Required, must be non-empty.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The image and its thumbnail were stored under the temporary reviews folder.</response>
    /// <response code="400">The file is missing, empty, unsupported, or oversized.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller role may not upload review photos.</response>
    /// <response code="413">The request body exceeds the maximum accepted request size.</response>
    [HttpPost(ReviewCategory)]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [RequestBodyLimit(MaxUploadRequestBytes)]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> UploadReviewImageAsync(
        IFormFile? file,
        CancellationToken cancellationToken) =>
        StoreImageAsync(ReviewCategory, file, cancellationToken);

    /// <summary>
    ///     Replace a review photo that is already stored, keeping its file name and its thumbnail name.
    /// </summary>
    /// <remarks>
    ///     The upload goes through the same validation and WebP conversion as a new review photo, then the stored
    ///     `{guid}.webp` and `{guid}_thumb.webp` are overwritten with the new bytes. Because the names do not
    ///     change, every `ReviewImage` row that already points at that photo keeps working — send the photo's
    ///     existing `fileName` here, then save the review with `PUT /api/reviews/{id}`.
    ///
    ///     `fileName` must be a stored image name (`{32 hex chars}.webp`); a thumbnail name is not accepted,
    ///     because the thumbnail is replaced together with its image. Overwriting the thumbnail of an image that
    ///     is not stored answers 400, and replacing an image that is not stored answers 404.
    ///
    ///     Allowed roles: User, HumanResources, Admin.
    ///
    ///     Sample request (multipart/form-data):
    ///
    ///         PUT /api/images/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp
    ///
    ///         file:     new-bedroom.jpg
    ///
    ///     Sample response (200 OK): the replaced photo under its existing URLs.
    /// </remarks>
    /// <param name="fileName">Name of the stored review photo to replace, e.g. `{guid}.webp`.</param>
    /// <param name="file">The replacement image. Required, must be non-empty.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">The photo and its thumbnail were overwritten; the body holds their unchanged URLs.</response>
    /// <response code="400">The file is missing, empty, unsupported or oversized, or the name is not a stored image name.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller role may not upload review photos.</response>
    /// <response code="404">No review photo is stored under that name.</response>
    /// <response code="413">The request body exceeds the maximum accepted request size.</response>
    [HttpPut(ReviewCategory + "/{fileName}")]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [RequestBodyLimit(MaxUploadRequestBytes)]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public Task<IActionResult> ReplaceReviewImageAsync(
        string fileName,
        IFormFile? file,
        CancellationToken cancellationToken) =>
        ReplaceImageAsync(ReviewCategory, fileName, file, cancellationToken);

    /// <summary>
    ///     Overwrite a stored image under <paramref name="category"/> with the uploaded bytes and answer 200 OK.
    /// </summary>
    private async Task<IActionResult> ReplaceImageAsync(
        string category,
        string fileName,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ErrorResponse("A non-empty image file is required."));
        }

        await using var stream = file.OpenReadStream();

        var result = await fileStorageService.ReplaceFileAsync(
            new FileUploadRequest(stream, file.FileName, file.ContentType, category),
            fileName,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return result.ErrorType == ServiceErrorType.NotFound
                ? NotFound(result.ToErrorResponse())
                : BadRequest(result.ToErrorResponse());
        }

        return Ok(result.Data);
    }

    /// <summary>
    ///     Store an uploaded image under <paramref name="category"/> and answer 201 Created.
    /// </summary>
    private async Task<IActionResult> StoreImageAsync(
        string category,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ErrorResponse("A non-empty image file is required."));
        }

        await using var stream = file.OpenReadStream();

        var result = await fileStorageService.SaveFileAsync(
            new FileUploadRequest(stream, file.FileName, file.ContentType, category),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.ToErrorResponse());
        }

        return Created(result.Data!.Url, result.Data);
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
    /// <param name="category">Storage folder: `kosts`, `rooms` or `reviews`.</param>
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
