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
    IAdminDashboardService adminDashboardService,
    IHrDashboardService hrDashboardService,
    IOwnerDashboardService ownerDashboardService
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

    /// <summary>
    ///     Get every metric shown on the Human Resources dashboard in a single response (Human Resources only).
    /// </summary>
    /// <remarks>
    ///     The payload groups the metrics by widget so each dashboard section can read its own part:
    ///
    ///     - `summary`: kost and room totals, kosts still without an owner, kosts flagged as HR recommended
    ///       and reviews rated at most 2 stars in the last 30 days.
    ///     - `recommendations`: up to three HR recommended kosts, preferring public and available properties
    ///       nearest to an active office, with their area, distance, price and average review rating.
    ///     - `lowRatingReviews`: up to three newest reviews rated at most 2 stars in the last 30 days.
    ///
    ///     Sample request:
    ///
    ///         GET /api/Dashboard/hr
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "summary": {
    ///             "totalKosts": 48, "publicCount": 39, "privateCount": 9, "unassignedCount": 5,
    ///             "totalRooms": 214, "availableRooms": 126,
    ///             "lowRatingLast30Days": 6, "recommendedCount": 2
    ///           },
    ///           "recommendations": [
    ///             { "id": "0c4d2f6e-...", "name": "Kost Griya Salatiga", "area": "Salatiga",
    ///               "distanceKm": 1.2, "availableRooms": 6, "monthlyPrice": 1450000, "rating": 4.8 }
    ///           ],
    ///           "lowRatingReviews": [
    ///             { "id": "5a1b7c2d-...", "reviewerName": "Sari Wulandari", "kostName": "Kost Banyu Biru",
    ///               "rating": 2, "comment": "Wi-Fi sering terputus di lantai dua.",
    ///               "createdAt": "2026-11-18T09:30:00Z" }
    ///           ]
    ///         }
    /// </remarks>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Human Resources dashboard metrics retrieved successfully.</response>
    /// <response code="400">Failed to retrieve the Human Resources dashboard metrics.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Human Resources can view the HR dashboard.</response>
    [HttpGet("hr")]
    [Authorize(Roles = nameof(UserRole.HumanResources))]
    [ProducesResponseType(typeof(HrDashboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetHrDashboard(CancellationToken cancellationToken)
    {
        var result = await hrDashboardService.GetHrDashboardAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get every metric shown on the Kost Owner dashboard in a single response (Kost Owner only).
    /// </summary>
    /// <remarks>
    ///     The payload only contains data scoped to the authenticated owner:
    ///
    ///     - `summary`: owned kost and room totals, plus the average rating and review count across
    ///       every owned property.
    ///     - `kosts`: up to four newest owned properties with their publication status, room
    ///       availability and monthly price.
    ///     - `recentReviews`: up to four newest reviews on the owned properties with the reviewer
    ///       name and kost name.
    ///
    ///     Sample request:
    ///
    ///         GET /api/Dashboard/owner
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "summary": {
    ///             "totalKosts": 4, "publicCount": 3, "privateCount": 1,
    ///             "totalRooms": 28, "availableRooms": 14, "occupiedRooms": 14,
    ///             "averageRating": 4.6, "reviewCount": 18
    ///           },
    ///           "kosts": [
    ///             { "id": "0c4d2f6e-...", "name": "Kost Griya Salatiga",
    ///               "address": "Jl. Diponegoro No. 42, Salatiga", "status": "Public",
    ///               "availableRooms": 6, "totalRooms": 10, "monthlyPrice": 1450000 }
    ///           ],
    ///           "recentReviews": [
    ///             { "id": "5a1b7c2d-...", "reviewerName": "Ratna Puspita",
    ///               "kostName": "Kost Griya Salatiga", "rating": 5,
    ///               "comment": "Kamar bersih dan pemilik responsif.",
    ///               "createdAt": "2026-11-18T09:30:00Z" }
    ///           ]
    ///         }
    /// </remarks>
    /// <param name="cancellationToken">Propagates notification that the request should be cancelled.</param>
    /// <response code="200">Kost Owner dashboard metrics retrieved successfully.</response>
    /// <response code="400">Failed to retrieve the Kost Owner dashboard metrics.</response>
    /// <response code="401">Unauthorized - Authentication token missing or invalid.</response>
    /// <response code="403">Forbidden - Only Kost Owner can view the owner dashboard.</response>
    [HttpGet("owner")]
    [Authorize(Roles = nameof(UserRole.KostOwner))]
    [ProducesResponseType(typeof(OwnerDashboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetOwnerDashboard(CancellationToken cancellationToken)
    {
        var result = await ownerDashboardService.GetOwnerDashboardAsync(cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.ToErrorResponse());

        return Ok(result.Data);
    }
}
