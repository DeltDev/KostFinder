using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Rooms;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/Kosts/{kostId:guid}/[controller]")]
public class RoomsController(
    IRoomService roomService
) : ControllerBase
{
    /// <summary>
    ///     Create a new room tier under a kost property with room facilities, images, and automatic base price sync.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(RoomDetailResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        Guid kostId,
        [FromBody] CreateRoomRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await roomService.CreateAsync(kostId, request, cancellationToken);
        if (!result.IsSuccess)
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

        return Created($"/api/Kosts/{kostId}/Rooms/{result.Data!.Id}", result.Data);
    }
}
