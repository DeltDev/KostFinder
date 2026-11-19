using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(
    IAdminDashboardService adminDashboardService
) : ControllerBase
{
    /// <summary>
    ///     Get every metric shown on the Administrator dashboard in a single response (Administrator only).
    /// </summary>
    /// <remarks>
    ///     The payload groups the metrics by domain so each dashboard widget can read its own section:
    ///
    ///     - `users`: total accounts, accounts created in the current UTC month and the count per role.
    ///     - `kosts`: total properties, public, private and unassigned counts.
    ///     - `offices`: total, active and inactive offices, plus the number of distinct cities.
    ///     - `facilities`: total facility master data entries.
    ///     - `reviews`: reviews rated at most 2 stars in the last 30 days.
    ///     - `recentUsers`: the four most recently registered accounts with their role.
    ///
    ///     Sample request:
    ///
    ///         GET /api/Dashboard/admin
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "users": { "totalUsers": 128, "newUsersThisMonth": 7, "userCount": 96,
    ///                      "kostOwnerCount": 22, "humanResourcesCount": 6, "adminCount": 4 },
    ///           "kosts": { "totalKosts": 48, "publicCount": 39, "privateCount": 9, "unassignedCount": 5 },
    ///           "offices": { "totalOffices": 3, "activeOffices": 2, "inactiveOffices": 1, "totalCities": 3 },
    ///           "facilities": { "totalFacilities": 24 },
    ///           "reviews": { "lowRatingLast30Days": 6 },
    ///           "recentUsers": [
    ///             { "id": "0c4d2f6e-...", "fullName": "Nadia Kusuma",
    ///               "email": "nadia@example.com", "role": "User",
    ///               "createdAt": "2026-11-18T09:30:00Z" }
    ///           ]
    ///         }
    /// </remarks>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Administrator dashboard metrics retrieved successfully.</response>
    /// <response code="400">Failed to retrieve the Administrator dashboard metrics.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Administrator can view the Administrator dashboard.</response>
    [HttpGet("admin")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(AdminDashboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAdminDashboard(CancellationToken cancellationToken)
    {
        var result = await adminDashboardService.GetAdminDashboardAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }
}
