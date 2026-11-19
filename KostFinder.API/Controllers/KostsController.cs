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
public class KostsController(IKostService kostService) : ControllerBase
{
    /// <summary>
    ///     Get a paginated, filtered, and sorted public catalog of published kost properties.
    /// </summary>
    /// <remarks>
    ///     Supports comma-separated `facilityIds` (e.g. `1,2`) across both property and room facilities,
    ///     optional `officeId` (defaults to nearest active office), `sortBy` (`distance`, `price`, `createdAt`, `newest`), and
    ///     `sortDirection` (`ASC`, `DESC`).
    /// </remarks>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<KostSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(
        [FromQuery] KostFilterQueryDto query,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.GetAllAsync(query, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get the three nearest available kosts per active office for the landing page.
    /// </summary>
    [HttpGet("featured")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FeaturedKostsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetFeatured(CancellationToken cancellationToken)
    {
        var result = await kostService.GetFeaturedAsync(cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get a paginated, filtered, and sorted list of kost properties for management.
    ///     Admin and HumanResources see every listing; a KostOwner only sees their own kosts.
    /// </summary>
    [HttpGet("manage")]
    [Authorize(
        Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
    )]
    [ProducesResponseType(typeof(PagedResult<ManagedKostItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManaged(
        [FromQuery] ManageKostFilterQueryDto query,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.GetManagedAsync(query, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get summary metrics for manage kosts dashboard (total, published, draft, archived, unassigned, and rooms).
    ///     Accessible by Admin, HumanResources, and KostOwner.
    /// </summary>
    [HttpGet("manage/summary")]
    [Authorize(
        Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)},{nameof(UserRole.KostOwner)}"
    )]
    [ProducesResponseType(typeof(ManageKostSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManageSummary(CancellationToken cancellationToken)
    {
        var result = await kostService.GetManageSummaryAsync(cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get detailed information for a kost property by ID, including images, facilities,
    ///     computed office distances, and room tiers.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(KostDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await kostService.GetByIdAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Create a new kost property in Private status (with BasePriceMonthly initialized to 0 until a room is added),
    ///     along with facilities, images, and computed distances to active Formulatrix offices.
    /// </summary>
    [HttpPost]
    [Authorize(
        Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
    )]
    [ProducesResponseType(typeof(KostDetailResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreateKostRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Created($"/api/kosts/{result.Data!.Id}", result.Data);
    }

    /// <summary>
    ///     Update an existing kost property's details, facilities, and image gallery,
    ///     recalculating distances to active Formulatrix offices when coordinates change.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(
        Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
    )]
    [ProducesResponseType(typeof(KostDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateKostRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.UpdateAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Quickly update the publication status of a kost property (Private or Public).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(
        Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
    )]
    [ProducesResponseType(typeof(KostDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateKostStatusRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.UpdateStatusAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Assign or unassign a KostOwner account to a kost property (Admin and HumanResources only).
    ///     Send ownerId = null to detach the current owner.
    /// </summary>
    [HttpPatch("{id:guid}/owner")]
    [Authorize(Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(KostOwnerAssignmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AssignOwner(
        Guid id,
        [FromBody] AssignKostOwnerRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.AssignOwnerAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Soft-delete a kost property by ID (KostOwner owner, HumanResources, or Admin).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(
        Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
    )]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await kostService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return NoContent();
    }

    /// <summary>
    ///     Restore a soft-deleted kost property by ID (KostOwner owner, HumanResources, or Admin).
    /// </summary>
    [HttpPost("{id:guid}/restore")]
    [Authorize(
        Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}"
    )]
    [ProducesResponseType(typeof(KostDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        var result = await kostService.RestoreAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Set or clear the HR recommended flag of a kost property.
    /// </summary>
    /// <remarks>
    ///     Allowed roles: HumanResources and Admin. A KostOwner may not change the recommendation of a
    ///     property, even one they own.
    ///
    ///     Only the recommendation flag changes; the kost's owner, publication status, rooms and images
    ///     are untouched.
    ///
    ///     Sample request:
    ///
    ///         PATCH /api/kosts/f565e8b4-bc50-4343-aecb-ff9d604c8be4/recommendation
    ///         Authorization: Bearer {token}
    ///
    ///         {
    ///           "isRecommended": true
    ///         }
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "id": "f565e8b4-bc50-4343-aecb-ff9d604c8be4",
    ///           "isRecommended": true,
    ///           "updatedByUserId": "87b7e8a8-34e4-4aaa-8a1c-7afa586ee34e",
    ///           "updatedAt": "2026-11-18T06:12:45Z"
    ///         }
    ///
    ///     Error responses:
    ///
    ///         400 Bad Request - isRecommended is missing:
    ///         {
    ///           "message": "Validation failed.",
    ///           "errors": ["IsRecommended is required."]
    ///         }
    ///
    ///         401 Unauthorized - no bearer token was supplied.
    ///
    ///         403 Forbidden - the caller is not HumanResources or Admin, for example a KostOwner:
    ///         {
    ///           "message": "You do not have permission to update a kost recommendation.",
    ///           "errors": []
    ///         }
    ///
    ///         404 Not Found - the kost does not exist or was soft-deleted:
    ///         {
    ///           "message": "Kost property 'f565e8b4-bc50-4343-aecb-ff9d604c8be4' was not found.",
    ///           "errors": []
    ///         }
    ///
    ///         409 Conflict - the kost was modified concurrently; reload and retry:
    ///         {
    ///           "message": "The kost property has been modified by another user. Please reload and try again.",
    ///           "errors": []
    ///         }
    /// </remarks>
    /// <param name="id">Identifier of the kost property to update.</param>
    /// <param name="request">The new recommendation flag. Required.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    [HttpPatch("{id:guid}/recommendation")]
    [Authorize(Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("application/json")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(KostRecommendationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateHrRecommendation(
        Guid id,
        [FromBody] UpdateKostRecommendationRequestDto request,
        CancellationToken cancellationToken
    )
    {
        var result = await kostService.UpdateHrRecommendationAsync(id, request, cancellationToken);
        if (!result.IsSuccess) return MapErrorResult(result);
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
            ServiceErrorType.Conflict => StatusCode(
                StatusCodes.Status409Conflict,
                result.ToErrorResponse()
            ),
            _ => BadRequest(result.ToErrorResponse()),
        };
    }
}
