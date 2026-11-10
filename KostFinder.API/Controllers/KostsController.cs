using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KostsController(
    IKostService kostService
) : ControllerBase
{
    /// <summary>
    ///     Create a new kost property in Draft status (with BasePriceMonthly initialized to 0 until a room is added),
    ///     along with facilities, images, and computed distances to active Formulatrix offices.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(KostDetailResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreateKostRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await kostService.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.Unauthorized => Unauthorized(result.ToErrorResponse()),
                ServiceErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result.ToErrorResponse()),
                ServiceErrorType.NotFound => NotFound(result.ToErrorResponse()),
                _ => BadRequest(result.ToErrorResponse())
            };
        }

        return Created($"/api/kosts/{result.Data!.Id}", result.Data);
    }
}
