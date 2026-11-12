using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class UsersController(
    IUserService userService
) : ControllerBase
{
    /// <summary>
    ///     Get a paginated and filtered list of registered users (Administrator only).
    /// </summary>
    /// <param name="query">Filter parameters including search term, role, page number, and page size.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Paginated list of users retrieved successfully.</response>
    /// <response code="400">Failed to retrieve users.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can view users.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(
        [FromQuery] UserFilterQueryDto query,
        CancellationToken cancellationToken
    )
    {
        var result = await userService.GetAllUsersAsync(query, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get summary counts of registered users grouped by role (Administrator only).
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">User summary retrieved successfully.</response>
    /// <response code="400">Failed to retrieve user summary.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can view user summary.</response>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(UserSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await userService.GetUserSummaryAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Create a new user with an assigned role (Administrator only).
    /// </summary>
    /// <param name="request">User creation details including email, password, full name, and role.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="201">User created successfully.</response>
    /// <response code="400">Validation error or invalid request payload.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can create users.</response>
    /// <response code="409">Conflict - A user with the provided email already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateUserAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Created(
            $"/api/users/{result.Data!.Id}",
            result.Data
        );
    }

    /// <summary>
    ///     Update an existing user's profile details (FullName and Email) (Administrator only).
    /// </summary>
    /// <param name="id">The unique identifier of the user to update.</param>
    /// <param name="request">Updated user information including full name and email.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">User updated successfully.</response>
    /// <response code="400">Validation error or invalid request payload.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can update users.</response>
    /// <response code="404">User not found.</response>
    /// <response code="409">Conflict - A user with the provided email already exists.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.UpdateUserAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Update an existing user's role (Administrator only).
    /// </summary>
    /// <param name="id">The unique identifier of the user whose role will be updated.</param>
    /// <param name="request">Target role assignment.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">User role updated successfully.</response>
    /// <response code="400">Validation error or invalid role.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can update user roles or self-demotion was attempted.</response>
    /// <response code="404">User not found.</response>
    [HttpPatch("{id:guid}/role")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRole(
        Guid id,
        [FromBody] UpdateUserRoleRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.UpdateUserRoleAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Soft-delete a user by ID (Administrator only).
    /// </summary>
    /// <param name="id">The unique identifier of the user to delete.</param>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="204">User deleted successfully.</response>
    /// <response code="400">Invalid user ID or administrator attempted to delete their own account.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can delete users.</response>
    /// <response code="404">Not Found - Active user with the specified ID was not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await userService.DeleteUserAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return NoContent();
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
            _ => BadRequest(result.ToErrorResponse())
        };
    }
}