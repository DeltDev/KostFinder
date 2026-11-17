using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OfficesController(IOfficeService officeService) : ControllerBase
{
    /// <summary>
    ///     Get all active Formulatrix offices for public catalog and distance reference.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">List of active offices retrieved successfully.</response>
    /// <response code="400">Failed to retrieve active offices.</response>
    /// <response code="500">An unexpected error occurred while retrieving active offices.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<OfficeResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await officeService.GetActiveOfficesAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get all registered Formulatrix offices with optional search and active-status filtering (Administrator only).
    /// </summary>
    /// <param name="query">Optional filter parameters including search term and active status.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">List of offices retrieved successfully.</response>
    /// <response code="400">Failed to retrieve offices.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can view offices.</response>
    /// <response code="500">An unexpected error occurred while retrieving offices.</response>
    [HttpGet("manage")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(IReadOnlyList<OfficeResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManaged(
        [FromQuery] OfficeFilterQueryDto query,
        CancellationToken cancellationToken
    )
    {
        var result = await officeService.GetAllOfficesAsync(query, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get summary counts of registered Formulatrix offices (Administrator only).
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Office summary retrieved successfully.</response>
    /// <response code="400">Failed to retrieve office summary.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can view office summary.</response>
    /// <response code="500">An unexpected error occurred while retrieving office summary.</response>
    [HttpGet("manage/summary")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(OfficeSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await officeService.GetOfficeSummaryAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Create a new Formulatrix office (Administrator only).
    /// </summary>
    /// <param name="request">Office creation details including name, address, city, latitude, and longitude.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="201">Office created successfully.</response>
    /// <response code="400">Validation error or invalid request payload.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can create offices.</response>
    /// <response code="409">Conflict - An office with the provided name already exists.</response>
    /// <response code="500">An unexpected error occurred while creating the office.</response>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(OfficeResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody] CreateOfficeRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await officeService.CreateOfficeAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Created($"/api/offices/{result.Data!.Id}", result.Data);
    }

    /// <summary>
    ///     Update an existing Formulatrix office, including its active status (Administrator only).
    /// </summary>
    /// <param name="id">The unique identifier of the office to update.</param>
    /// <param name="request">Updated office details including name, address, city, latitude, longitude, and active status.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Office updated successfully.</response>
    /// <response code="400">Validation error or invalid request payload.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can update offices.</response>
    /// <response code="404">Not Found - Office with the specified ID was not found.</response>
    /// <response code="409">Conflict - An office with the provided name already exists.</response>
    /// <response code="500">An unexpected error occurred while updating the office.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(OfficeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateOfficeRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await officeService.UpdateOfficeAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Soft-delete an existing Formulatrix office by ID (Administrator only).
    /// </summary>
    /// <param name="id">The unique identifier of the office to delete.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="204">Office deleted successfully.</response>
    /// <response code="400">Invalid office ID.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can delete offices.</response>
    /// <response code="404">Not Found - Active office with the specified ID was not found.</response>
    /// <response code="500">An unexpected error occurred while deleting the office.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await officeService.DeleteOfficeAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return NoContent();
    }

    /// <summary>
    ///     Restore a soft-deleted Formulatrix office by ID (Administrator only).
    /// </summary>
    /// <param name="id">The unique identifier of the soft-deleted office to restore.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Office restored successfully.</response>
    /// <response code="400">Invalid office ID.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can restore offices.</response>
    /// <response code="404">Not Found - Office with the specified ID was not found.</response>
    /// <response code="409">Conflict - Office is not deleted or an active office with the same name already exists.</response>
    /// <response code="500">An unexpected error occurred while restoring the office.</response>
    [HttpPost("{id:guid}/restore")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(OfficeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        var result = await officeService.RestoreOfficeAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    private IActionResult MapErrorResult<T>(ServiceResult<T> result)
    {
        return result.ErrorType switch
        {
            ServiceErrorType.Unauthorized => Unauthorized(result.ToErrorResponse()),
            ServiceErrorType.Forbidden => StatusCode(
                StatusCodes.Status403Forbidden,
                result.ToErrorResponse()
            ),
            ServiceErrorType.NotFound => NotFound(result.ToErrorResponse()),
            ServiceErrorType.Conflict => Conflict(result.ToErrorResponse()),
            _ => BadRequest(result.ToErrorResponse()),
        };
    }
}
