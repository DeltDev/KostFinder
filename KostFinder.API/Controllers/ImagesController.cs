using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/images")]
public class ImagesController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;

    public ImagesController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    /// <summary>
    ///     Upload a kost photo. The image is converted to WebP before it is stored.
    /// </summary>
    [HttpPost("kosts")]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> UploadKostImage(IFormFile? file, CancellationToken cancellationToken)
    {
        return UploadAsync(file, "Kosts", cancellationToken);
    }

    /// <summary>
    ///     Upload a room photo. The image is converted to WebP before it is stored.
    /// </summary>
    [HttpPost("rooms")]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> UploadRoomImage(IFormFile? file, CancellationToken cancellationToken)
    {
        return UploadAsync(file, "Rooms", cancellationToken);
    }

    private async Task<IActionResult> UploadAsync(
        IFormFile? file,
        string category,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ErrorResponse("A non-empty image file is required."));
        }

        await using var stream = file.OpenReadStream();

        var result = await _fileStorageService.SaveFileAsync(
            new FileUploadRequest(stream, file.FileName, file.ContentType, category),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.ToErrorResponse());
        }

        return Created(result.Data!.Url, result.Data);
    }
}
