using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Facilities;
using KostFinder.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/facilities")]
public class FacilityController(IFacilityService facilityService) : ControllerBase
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
}