using System.Security.Claims;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService,
    IOptions<AuthCookieOptions> authCookieOptions
) : ControllerBase
{
    private readonly AuthCookieOptions _authCookieOptions = authCookieOptions.Value;

    /// <summary>
    ///     Authenticate a user (Admin, HumanResources, KostOwner) and retrieve a JWT access token.
    /// </summary>
    /// <remarks>
    ///     The refresh token is issued as an HttpOnly cookie and is never exposed in the response body.
    /// </remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return Unauthorized(result.ToErrorResponse());

        var data = result.Data!;
        SetRefreshTokenCookie(data.RefreshToken, data.RefreshTokenExpiresAt);

        return Ok(new LoginResponseDto(
            data.AccessToken,
            data.ExpiresIn,
            data.User
        ));
    }

    /// <summary>
    ///     Refresh the access token using the HttpOnly refresh token cookie.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken)
    {
        var result = await authService.RefreshTokenAsync(
            Request.Cookies[_authCookieOptions.Name] ?? string.Empty,
            cancellationToken
        );

        if (!result.IsSuccess)
        {
            DeleteRefreshTokenCookie();
            return BadRequest(result.ToErrorResponse());
        }

        var data = result.Data!;
        SetRefreshTokenCookie(data.RefreshToken, data.RefreshTokenExpiresAt);

        return Ok(new RefreshTokenResponseDto(
            data.AccessToken,
            data.ExpiresIn
        ));
    }

    /// <summary>
    ///     Revoke the refresh token stored in the HttpOnly cookie and clear the cookie.
    /// </summary>
    [HttpPost("revoke")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RevokeToken(CancellationToken cancellationToken)
    {
        var result = await authService.RevokeTokenAsync(
            Request.Cookies[_authCookieOptions.Name] ?? string.Empty,
            cancellationToken
        );

        DeleteRefreshTokenCookie();

        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(new { message = result.Message });
    }

    /// <summary>
    ///     Update the profile details of the currently authenticated user.
    /// </summary>
    [HttpPut("me")]
    [Authorize]
    [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCurrentUser(
        [FromBody] UpdateProfileRequestDto request,
        CancellationToken cancellationToken
    )
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new ErrorResponse("User identifier claim not found in token."));

        var result = await authService.UpdateProfileAsync(userId, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Change the password of the currently authenticated user.
    /// </summary>
    [HttpPut("me/password")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeCurrentUserPassword(
        [FromBody] ChangePasswordRequestDto request,
        CancellationToken cancellationToken
    )
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new ErrorResponse("User identifier claim not found in token."));

        var result = await authService.ChangePasswordAsync(userId, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(new { message = result.Message });
    }

    private void SetRefreshTokenCookie(string refreshToken, DateTime expiresAt)
    {
        Response.Cookies.Append(
            _authCookieOptions.Name,
            refreshToken,
            CreateCookieOptions(expiresAt)
        );
    }

    private void DeleteRefreshTokenCookie()
    {
        Response.Cookies.Delete(
            _authCookieOptions.Name,
            CreateCookieOptions(DateTime.UnixEpoch)
        );
    }

    private CookieOptions CreateCookieOptions(DateTime expiresAt)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = _authCookieOptions.Secure,
            SameSite = Enum.TryParse<SameSiteMode>(_authCookieOptions.SameSite, true, out var sameSite)
                ? sameSite
                : SameSiteMode.Lax,
            Path = _authCookieOptions.Path,
            Expires = expiresAt,
            IsEssential = true
        };
    }

    private bool TryGetUserId(out Guid userId)
    {
        userId = Guid.Empty;
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return !string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out userId);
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
