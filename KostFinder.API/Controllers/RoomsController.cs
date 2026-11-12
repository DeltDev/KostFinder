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
    ///     Get detailed information for a room tier by ID, including images and room facilities.
    /// </summary>
    [HttpGet("/api/Rooms/{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RoomDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await roomService.GetByIdAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return MapErrorResult(result);
        }

        return Ok(result.Data);
    }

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
            return MapErrorResult(result);
        }

        return Created($"/api/Kosts/{kostId}/Rooms/{result.Data!.Id}", result.Data);
    }

    /// <summary>
    ///     Quickly update the available rooms count for a room tier.
    /// </summary>
    [HttpPatch("/api/Rooms/{id:guid}/availability")]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(RoomDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAvailability(
        Guid id,
        [FromBody] UpdateRoomAvailabilityRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await roomService.UpdateAvailabilityAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return MapErrorResult(result);
        }

        return Ok(result.Data);
    }

    /// <summary>
    ///     Update an existing room tier's details, facilities, and image gallery,
    ///     automatically syncing the parent kost property's base monthly price.
    /// </summary>
    [HttpPut("/api/Rooms/{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(RoomDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateRoomRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await roomService.UpdateAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return MapErrorResult(result);
        }

        return Ok(result.Data);
    }

    /// <summary>
    ///     Soft-delete a room tier and automatically sync or reset the parent kost property's base monthly price
    ///     (reverting a Published kost to Draft when its last active room is deleted).
    /// </summary>
    [HttpDelete("/api/Rooms/{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await roomService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return MapErrorResult(result);
        }

        return NoContent();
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
}
