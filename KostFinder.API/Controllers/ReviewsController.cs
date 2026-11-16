using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController(
    IReviewService reviewService,
    ICurrentUserService currentUserService
) : ControllerBase
{
    /// <summary>
    ///     Get a page of reviews for the moderation screen, filtered by search text, rating and kost.
    /// </summary>
    /// <remarks>
    ///     Search and filtering run on the server, so the client only renders the page it receives.
    ///
    ///     - `searchTerm` matches the reviewer's name and email, the kost name and the comment,
    ///       case-insensitively and trimmed; an empty or omitted value returns every review.
    ///     - `kostId` narrows the list to one property; omit it to return every property.
    ///     - `rating` returns the reviews with exactly that star rating, while `maxRating` returns the reviews
    ///       rated at most that many stars, which is how the "low rating" filter is expressed.
    ///     - `pageNumber` is one-based and defaults to 1. Every page holds 5 reviews, newest first.
    ///
    ///     Callers holding only the KostOwner role are scoped to the kosts they own; Admin and HumanResources
    ///     see every review. The response carries the page, its number and size, the total number of matches and
    ///     the derived `totalPages`, `hasPreviousPage` and `hasNextPage` flags so the client can render pagination
    ///     without recounting.
    ///
    ///     Sample request:
    ///
    ///         GET /api/reviews?searchTerm=melati&amp;maxRating=2&amp;pageNumber=1
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "items": [
    ///             {
    ///               "id": "f565e8b4-bc50-4343-aecb-ff9d604c8be4",
    ///               "kostId": "c5d1235e-3f7a-426e-a6ec-1be4d8b75db1",
    ///               "kostName": "Kost Melati Salatiga",
    ///               "kostOwnerId": null,
    ///               "userId": "87b7e8a8-34e4-4aaa-8a1c-7afa586ee34e",
    ///               "userName": "Normal User Demo",
    ///               "userEmail": "user@kostfinder.com",
    ///               "rating": 5,
    ///               "cleanlinessRating": 5,
    ///               "safetyRating": 4,
    ///               "comment": "Kamar bersih, air panas lancar, dan pemiliknya ramah.",
    ///               "images": [
    ///                 {
    ///                   "id": "0e1b7b1e-2b8f-4d43-9a37-1f9c2c9d7d10",
    ///                   "imagePath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///                   "thumbnailPath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///                   "caption": "Kamar tidur setelah dirapikan"
    ///                 }
    ///               ],
    ///               "createdAt": "2026-11-13T02:59:31Z"
    ///             }
    ///           ],
    ///           "pageNumber": 1,
    ///           "pageSize": 5,
    ///           "totalCount": 1,
    ///           "totalPages": 1,
    ///           "hasPreviousPage": false,
    ///           "hasNextPage": false
    ///         }
    /// </remarks>
    /// <param name="query">Search text, rating and kost filters and the page number.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">One page of reviews with its pagination metadata.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not read reviews.</response>
    /// <response code="500">The reviews could not be read.</response>
    [HttpGet]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(PagedResult<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllReviewsAsync(
        [FromQuery] ReviewQueryDto query,
        CancellationToken cancellationToken)
    {
        // Staff read every review; a kost owner only reads the reviews of the properties they own.
        var isStaff = currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));
        var ownerId = isStaff ? (Guid?)null : currentUserService.UserId;

        var result = await reviewService.GetReviewsAsync(query, ownerId, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get a page of the reviews of one kost, shaped for the public kost page.
    /// </summary>
    /// <remarks>
    ///     The endpoint is anonymous because the kost page is readable before sign-in, so it returns
    ///     `PublicReviewDto`: the reviewer's display name, the ratings, the comment and the photos, but never the
    ///     reviewer's account id or email.
    ///
    ///     `searchTerm` narrows the reviews of that kost by the reviewer name, the kost name or the comment.
    ///     `pageNumber` is one-based and defaults to 1. Every page holds 5 reviews, newest first, and the response
    ///     carries the same pagination metadata as the moderation listing.
    ///
    ///     Sample request:
    ///
    ///         GET /api/reviews/kost/c5d1235e-3f7a-426e-a6ec-1be4d8b75db1?pageNumber=1
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "items": [
    ///             {
    ///               "id": "f565e8b4-bc50-4343-aecb-ff9d604c8be4",
    ///               "userName": "Normal User Demo",
    ///               "rating": 5,
    ///               "cleanlinessRating": 5,
    ///               "safetyRating": 4,
    ///               "comment": "Kamar bersih, air panas lancar, dan pemiliknya ramah.",
    ///               "images": [],
    ///               "createdAt": "2026-11-13T02:59:31Z"
    ///             }
    ///           ],
    ///           "pageNumber": 1,
    ///           "pageSize": 5,
    ///           "totalCount": 1,
    ///           "totalPages": 1,
    ///           "hasPreviousPage": false,
    ///           "hasNextPage": false
    ///         }
    /// </remarks>
    /// <param name="kostId">Identifier of the kost whose reviews are requested.</param>
    /// <param name="query">Search text and page number.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">One page of the kost's reviews with its pagination metadata.</response>
    /// <response code="404">No kost exists with the supplied id.</response>
    /// <response code="500">The reviews could not be read.</response>
    [HttpGet("kost/{kostId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<PublicReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetReviewsByKostIdAsync(
        Guid kostId,
        [FromQuery] KostReviewQueryDto query,
        CancellationToken cancellationToken)
    {
        var result = await reviewService.GetKostReviewsAsync(kostId, query, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Delete a review permanently.
    /// </summary>
    /// <remarks>
    ///     Deletion removes the review row and, through the database `ON DELETE CASCADE` on `ReviewImages.ReviewId`,
    ///     every photo record that belongs to it. Nothing else in the database refers to those rows, so a deleted
    ///     review leaves neither a review nor an image row behind.
    ///
    ///     The stored image files are intentionally kept. Review photos live in `Storage/Images/temp/reviews` and are
    ///     served by `GET /images/temp/{category}/{fileName}`, so deleting review rows never touches the filesystem:
    ///     removing a review leaves its `ImagePath` and `ThumbnailPath` files in place. Storage cleanup is a separate
    ///     concern and is not performed here.
    ///
    ///     Only Admin and HumanResources may delete reviews; kost owners can read their properties' reviews but
    ///     cannot remove them. A review that no longer exists answers 404, so deleting the same review twice is
    ///     not silently accepted.
    ///
    ///     Sample request:
    ///
    ///         DELETE /api/reviews/f565e8b4-bc50-4343-aecb-ff9d604c8be4
    ///
    ///     Sample response (204 No Content):
    ///
    ///         (empty body)
    /// </remarks>
    /// <param name="id">Identifier of the review to delete.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="204">The review was deleted; the response has no body.</response>
    /// <response code="400">The review could not be deleted.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not delete reviews.</response>
    /// <response code="404">No review exists with the supplied id.</response>
    /// <response code="500">The review could not be deleted.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteReviewAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await reviewService.DeleteReviewAsync(id, cancellationToken);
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
