using KostFinder.Application.Common.Exceptions;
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

    [HttpPost("kosts")]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public Task<IActionResult> UploadKostImage(IFormFile? file, CancellationToken cancellationToken)
    {
        return UploadAsync(file, "Kosts", cancellationToken);
    }

    [HttpPost("rooms")]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "A non-empty image file is required.");
        }

        await using var stream = file.OpenReadStream();

        try
        {
            var storedFile = await _fileStorageService.SaveFileAsync(
                new FileUploadRequest(stream, file.FileName, file.ContentType, category),
                cancellationToken);

            return Created(storedFile.Url, storedFile);
        }
        catch (FileStorageException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: exception.Message);
        }
    }
}
