using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

/// <summary>
///     Uploads and serves property images.
/// </summary>
[ApiController]
[Route("api/storage")]
[Authorize]
public class StorageController(IFileStorageService fileStorageService) : ControllerBase
{
    /// <summary>
    ///     Default storage category, used when the request does not send one.
    /// </summary>
    private const string DefaultCategory = "kosts";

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
    ///     Upload a property image (JPG, PNG or WebP, max 5 MB).
    /// </summary>
    /// <remarks>
    ///     The image is validated, converted to WebP, downscaled to at most 1920 px on its longest edge
    ///     and stored on disk under `Storage/Images/{category}/{guid}.webp`. The response carries the
    ///     public, relative URL the browser can use directly.
    ///
    ///     Sample request (multipart/form-data):
    ///
    ///         file:     photo.jpg
    ///         category: kosts      (optional; `kosts` or `rooms`, defaults to `kosts`)
    ///
    ///     Sample response:
    ///
    ///         {
    ///           "url": "/images/kosts/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "fileName": "9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///           "sizeBytes": 184320
    ///         }
    /// </remarks>
    /// <param name="file">The image to store. Required, must be non-empty.</param>
    /// <param name="category">Storage folder: `kosts` or `rooms`. Defaults to `kosts` when omitted.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The image was stored; the body holds its public URL and the Location header points at it.</response>
    /// <response code="400">The file is missing, empty, not a supported image, or exceeds the size limit.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="413">The request body exceeds the maximum accepted request size.</response>
    [HttpPost("images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadRequestBytes)]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UploadImageAsync(
        [FromForm] IFormFile? file,
        [FromForm] string? category,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ErrorResponse("A non-empty image file is required."));
        }

        await using var stream = file.OpenReadStream();

        var result = await fileStorageService.SaveFileAsync(
            new FileUploadRequest(
                stream,
                file.FileName,
                file.ContentType,
                string.IsNullOrWhiteSpace(category) ? DefaultCategory : category),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.ToErrorResponse());
        }

        return Created(result.Data!.Url, result.Data);
    }
}
