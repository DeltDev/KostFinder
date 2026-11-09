using System.Security.Claims;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService
) : ControllerBase
{
    /// <summary>
    ///     Authenticate a user (Admin, HumanResources, KostOwner) and retrieve a JWT token.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await authService.LoginAsync(request);
        if (!result.IsSuccess)
            return Unauthorized(
                new
                {
                    errors = result.Errors,
                    message = result.Message
                }
            );

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get details of the currently authenticated user.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(
                new { message = "User identifier claim not found in token." }
            );

        var result = await authService.GetCurrentUserAsync(userId);
        if (!result.IsSuccess)
            return NotFound(
                new
                {
                    errors = result.Errors,
                    message = result.Message
                }
            );

        return Ok(result.Data);
    }
}