using FluentValidation;
using KostFinder.API.Extensions;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/facilities")]
public class FacilityController(
    IFacilityService facilityService, 
    IValidator<CreateFacilityDto> createFacilityValidator,
    IValidator<UpdateFacilityDto> updateFacilityValidator
    ) : ControllerBase
{
    /// <summary>
    ///     Get the public facility master data, grouped by category.
    /// </summary>
    /// <remarks>
    ///     Sample response:
    ///
    ///         [
    ///           {
    ///             "category": "Room",
    ///             "facilities": [ { "id": 1, "name": "AC", "iconName": "air-vent" } ]
    ///           },
    ///           {
    ///             "category": "Shared",
    ///             "facilities": [ { "id": 3, "name": "Wi-Fi", "iconName": "wifi" } ]
    ///           }
    ///         ]
    ///
    ///     Groups are ordered Room, Shared, Environment, Policy; a category with no facility is omitted.
    ///     The endpoint is anonymous because catalog filters are shown before the user signs in.
    /// </remarks>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">The facility master data, grouped by category.</response>
    /// <response code="400">The facility list could not be produced.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<FacilityCategoryGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllFacilitiesAsync(CancellationToken cancellationToken)
    {
        var result = await facilityService.GetFacilitiesAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Create a new facility in the master data.
    /// </summary>
    /// <remarks>
    ///     The facility name is unique: a name that already exists (compared case-insensitively, after
    ///     trimming) is rejected with 409 Conflict. Only KostOwner, HumanResources and Admin may create
    ///     facilities; the catalog itself stays readable anonymously through GET /api/facilities.
    ///
    ///     Sample request:
    ///
    ///         {
    ///           "name": "Mesin Cuci",
    ///           "iconName": "washing-machine",
    ///           "facilityCategory": "Shared"
    ///         }
    ///
    ///     Sample response (201 Created, Location: /api/facilities/21):
    ///
    ///         {
    ///           "id": 21,
    ///           "name": "Mesin Cuci",
    ///           "facilityCategory": "Shared",
    ///           "iconName": "washing-machine"
    ///         }
    /// </remarks>
    /// <param name="request">The facility to create.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The facility was created; the Location header points at its resource path.</response>
    /// <response code="400">The payload failed validation, e.g. a missing name or an unknown category.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not create facilities.</response>
    /// <response code="409">A facility with the same name already exists.</response>
    /// <response code="500">The facility could not be created.</response>
    [HttpPost]
    [Authorize(Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(CreateFacilityDtoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateFacilityAsync(
        [FromBody] CreateFacilityDto request,
        CancellationToken cancellationToken)
    {
        var validation = await createFacilityValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var problemDetails = new ValidationProblemDetails(validation.ToModelState())
            {
                Status = StatusCodes.Status400BadRequest
            };

            return BadRequest(problemDetails);
        }

        var result = await facilityService.CreateFacilityAsync(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.Conflict => Conflict(result.ToErrorResponse()),
                _ => BadRequest(result.ToErrorResponse())
            };
        }

        return Created($"/api/facilities/{result.Data!.Id}", result.Data);
    }

    /// <summary>
    ///     Update an existing facility in the master data.
    /// </summary>
    /// <remarks>
    ///     The facility is selected by the id in the route; its name, icon and category are replaced with the
    ///     submitted values (trimmed). Only HumanResources and Admin may update facilities; the catalog itself
    ///     stays readable anonymously through GET /api/facilities.
    ///
    ///     Sample request (PUT /api/facilities/21):
    ///
    ///         {
    ///           "name": "Mesin Cuci",
    ///           "iconName": "washing-machine",
    ///           "facilityCategory": "Shared"
    ///         }
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "id": 21,
    ///           "name": "Mesin Cuci",
    ///           "facilityCategory": "Shared",
    ///           "iconName": "washing-machine"
    ///         }
    /// </remarks>
    /// <param name="id">Identifier of the facility to update.</param>
    /// <param name="request">The new facility values.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">The facility was updated; the response contains its new values.</response>
    /// <response code="400">The payload failed validation, e.g. a missing name or an unknown category.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not update facilities.</response>
    /// <response code="404">No facility exists with the supplied id.</response>
    /// <response code="500">The facility could not be updated.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(UpdateFacilityDtoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateFacilityAsync(
        int id,
        [FromBody] UpdateFacilityDto request,
        CancellationToken cancellationToken)
    {
        var validation = await updateFacilityValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var problemDetails = new ValidationProblemDetails(validation.ToModelState())
            {
                Status = StatusCodes.Status400BadRequest
            };

            return BadRequest(problemDetails);
        }

        var result = await facilityService.UpdateFacilityAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.NotFound => NotFound(result.ToErrorResponse()),
                ServiceErrorType.Conflict => Conflict(result.ToErrorResponse()),
                _ => BadRequest(result.ToErrorResponse())
            };
        }

        return Ok(result.Data);
    }

    /// <summary>
    ///     Delete a facility from the master data.
    /// </summary>
    /// <remarks>
    ///     The facility is selected by the id in the route and removed permanently. Facilities are master data, so
    ///     deleting one also removes it from every kost and room that references it (the join rows cascade), and
    ///     those listings simply stop showing it. The freed name can be used by a new facility afterwards.
    ///
    ///     Only HumanResources and Admin may delete facilities; the catalog itself stays readable anonymously
    ///     through GET /api/facilities.
    ///
    ///     Sample request:
    ///
    ///         DELETE /api/facilities/21
    ///
    ///     Sample response (204 No Content):
    ///
    ///         (empty body)
    /// </remarks>
    /// <param name="id">Identifier of the facility to delete.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="204">The facility was deleted; the response has no body.</response>
    /// <response code="400">The facility could not be deleted.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not delete facilities.</response>
    /// <response code="404">No facility exists with the supplied id.</response>
    /// <response code="409">The facility is still referenced and could not be deleted.</response>
    /// <response code="500">The facility could not be deleted.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteFacilityAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await facilityService.DeleteFacilityAsync(id, cancellationToken);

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
