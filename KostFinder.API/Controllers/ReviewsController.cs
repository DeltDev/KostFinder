using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Reviews;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    ///     - `pageNumber` is one-based and defaults to 1, and must be at least 1.
    ///     - `pageSize` defaults to 100 and cannot exceed 1000. Reviews are ordered newest first.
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
    ///           "pageSize": 100,
    ///           "totalCount": 1,
    ///           "totalPages": 1,
    ///           "hasPreviousPage": false,
    ///           "hasNextPage": false
    ///         }
    /// </remarks>
    /// <param name="query">Search text, rating and kost filters and the page number.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">One page of reviews with its pagination metadata.</response>
    /// <response code="400">The query parameters are invalid.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not read reviews.</response>
    /// <response code="500">The reviews could not be read.</response>
    [HttpGet]
    [Authorize(Roles = $"{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(PagedResult<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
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
    ///     `pageNumber` is one-based and defaults to 1. `pageSize` defaults to 25 and cannot exceed 50. Reviews are
    ///     ordered newest first, and the response carries the same pagination metadata as the moderation listing.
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
    ///           "pageSize": 25,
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
    ///     Get one review by its identifier, with its reviewer, its kost and its captioned photos.
    /// </summary>
    /// <remarks>
    ///     The body has the same shape as one item of the moderation listing, so the moderation screen can open a
    ///     single review without refetching the page it came from.
    ///
    ///     Admin and HumanResources read every review. A caller holding only the User role reads the reviews they
    ///     wrote, and one holding only the KostOwner role reads the reviews of the kosts they own; any other review
    ///     answers 404, exactly like a review that does not exist, so the endpoint never discloses which reviews
    ///     exist elsewhere.
    ///
    ///     Sample request:
    ///
    ///         GET /api/reviews/f565e8b4-bc50-4343-aecb-ff9d604c8be4
    ///
    ///     Sample response (200 OK):
    ///
    ///         {
    ///           "id": "f565e8b4-bc50-4343-aecb-ff9d604c8be4",
    ///           "kostId": "c5d1235e-3f7a-426e-a6ec-1be4d8b75db1",
    ///           "kostName": "Kost Melati Salatiga",
    ///           "kostOwnerId": null,
    ///           "userId": "87b7e8a8-34e4-4aaa-8a1c-7afa586ee34e",
    ///           "userName": "Normal User Demo",
    ///           "userEmail": "user@kostfinder.com",
    ///           "rating": 5,
    ///           "cleanlinessRating": 5,
    ///           "safetyRating": 4,
    ///           "comment": "Kamar bersih, air panas lancar, dan pemiliknya ramah.",
    ///           "images": [],
    ///           "createdAt": "2026-11-13T02:59:31Z"
    ///         }
    /// </remarks>
    /// <param name="id">Identifier of the review to read.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">The stored review.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not read reviews.</response>
    /// <response code="404">No review visible to the caller exists with the supplied id.</response>
    /// <response code="500">The review could not be read.</response>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetReviewByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        // Staff read every review; anyone else reads only the review they wrote or one on a kost they own.
        var isStaff = currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));
        var callerId = isStaff ? (Guid?)null : currentUserService.UserId;

        var result = await reviewService.GetReviewAsync(id, callerId, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Ok(result.Data);
    }

    /// <summary>
    ///     Get a page of the reviews the signed-in user wrote.
    /// </summary>
    /// <remarks>
    ///     The reviewer is always the caller: the account id is read from the token, never from the request, so this
    ///     endpoint cannot be asked for somebody else's reviews. Admin and HumanResources see their own reviews here
    ///     too; every review is available to them through `GET /api/reviews` instead.
    ///
    ///     - `searchTerm` matches the reviewer's name and email, the kost name and the comment,
    ///       case-insensitively and trimmed; an empty or omitted value returns every review.
    ///     - `kostId`, `rating` and `maxRating` narrow the list by kost, exact stars and a star ceiling, and always
    ///       run on top of the caller's own reviews.
    ///     - `pageNumber` is one-based and defaults to 1, and `pageSize` defaults to 100 and cannot exceed 1000.
    ///       Reviews are ordered newest first.
    ///
    ///     The body carries the same `ReviewDto` items and paging envelope as the moderation listing, so the client
    ///     reuses the same renderer.
    ///
    ///     Sample request:
    ///
    ///         GET /api/reviews/me?pageNumber=2&amp;pageSize=10
    /// </remarks>
    /// <param name="query">Search text, rating and kost filters and the page number.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">One page of the caller's reviews with its pagination metadata.</response>
    /// <response code="400">The query parameters are invalid.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not read reviews.</response>
    /// <response code="500">The reviews could not be read.</response>
    [HttpGet("me")]
    [Authorize(Roles =
        $"{nameof(UserRole.User)},{nameof(UserRole.KostOwner)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(PagedResult<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMyReviewsAsync(
        [FromQuery] ReviewQueryDto query,
        CancellationToken cancellationToken)
    {
        // The listing is scoped to the caller, so the reviewer id comes from the token and is never taken from the
        // request.
        var userId = currentUserService.UserId;
        if (userId is null)
            return Unauthorized(new ErrorResponse("User identifier claim not found in token."));

        var result = await reviewService.GetReviewsOwnedBySelfAsync(userId.Value, query, cancellationToken);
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
    ///     Allowed roles: User, HumanResources and Admin. A caller holding only the User role deletes the reviews they
    ///     wrote and receives 403 for anyone else's review; Admin and HumanResources delete any review. Kost owners can
    ///     read their properties' reviews but cannot remove them. A review that no longer exists answers 404, so
    ///     deleting the same review twice is not silently accepted.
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
    /// <response code="403">The caller's role may not delete reviews, or the caller did not write this one.</response>
    /// <response code="404">No review exists with the supplied id.</response>
    /// <response code="500">The review could not be deleted.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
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
        // Staff delete any review; a reviewer is scoped to the review they wrote. A non-staff token without a
        // user identifier cannot be scoped, so it is rejected instead of falling through to the unrestricted path.
        var isStaff = currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));

        Guid? callerId = null;
        if (!isStaff)
        {
            if (currentUserService.UserId is not { } userId)
            {
                return Unauthorized(new ErrorResponse("Authentication is required to delete a review."));
            }

            callerId = userId;
        }

        var result = await reviewService.DeleteReviewAsync(id, callerId, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return NoContent();
    }

    /// <summary>
    ///     Create a review for a kost as the signed-in user.
    /// </summary>
    /// <remarks>
    ///     Review photos are uploaded first through `POST /api/images/reviews`, which only validates and stores the
    ///     files and answers their URLs; it writes nothing to the review tables. The caption of every photo is sent
    ///     here instead, paired with the `imagePath` and `thumbnailPath` the upload returned, so this request creates
    ///     the review row, its photo rows and their captions together. The photos are moved out of
    ///     `/images/temp/reviews/` into `/images/reviews/` as the review is stored, out of the folder the temporary
    ///     cleanup prunes.
    ///
    ///     Allowed roles: User, HumanResources and Admin. A KostOwner receives 403 and an anonymous caller 401;
    ///     reviews are written by the people who stay in the kost, not by the party that owns it.
    ///
    ///     A caller may write more than one review for the same kost. To make a retry or a double submit safe,
    ///     send an `Idempotency-Key` header: the first request with a key creates the review, and every repeat with
    ///     the same key from the same caller answers with the stored review instead of inserting a second row.
    ///     Without the header each request creates a new review.
    ///
    ///     Request rules: `rating` is 1-5, `cleanlinessRating` and `safetyRating` are optional 1-5, `comment` is
    ///     required up to 1000 characters, and a review may carry at most 5 photos. Every photo path must be a
    ///     `.webp` file under `/images/temp/reviews/` with its `_thumb.webp` thumbnail, and every caption is
    ///     required up to 255 characters.
    ///
    ///     A photo path is not trusted on its shape alone: both files must already exist in storage, so a path
    ///     that was never uploaded answers 400 instead of leaving a review with a broken photo. The kost must also
    ///     be visible to the caller — a `Private` property is reviewable only by Admin, HumanResources and its own
    ///     owner, and answers 404 to everyone else, exactly like a kost that does not exist.
    ///
    ///     Sample request:
    ///
    ///         POST /api/reviews
    ///
    ///         {
    ///           "kostId": "c5d1235e-3f7a-426e-a6ec-1be4d8b75db1",
    ///           "rating": 5,
    ///           "cleanlinessRating": 5,
    ///           "safetyRating": 4,
    ///           "comment": "Kamar bersih, air panas lancar, dan pemiliknya ramah.",
    ///           "images": [
    ///             {
    ///               "imagePath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///               "thumbnailPath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///               "caption": "Kamar tidur setelah dirapikan"
    ///             }
    ///           ]
    ///         }
    ///
    ///     Sample response (201 Created), with the same shape as the moderation listing:
    ///
    ///         {
    ///           "id": "f565e8b4-bc50-4343-aecb-ff9d604c8be4",
    ///           "kostId": "c5d1235e-3f7a-426e-a6ec-1be4d8b75db1",
    ///           "kostName": "Kost Melati Salatiga",
    ///           "kostOwnerId": null,
    ///           "userId": "87b7e8a8-34e4-4aaa-8a1c-7afa586ee34e",
    ///           "userName": "Normal User Demo",
    ///           "userEmail": "user@kostfinder.com",
    ///           "rating": 5,
    ///           "cleanlinessRating": 5,
    ///           "safetyRating": 4,
    ///           "comment": "Kamar bersih, air panas lancar, dan pemiliknya ramah.",
    ///           "images": [
    ///             {
    ///               "id": "0e1b7b1e-2b8f-4d43-9a37-1f9c2c9d7d10",
    ///               "imagePath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///               "thumbnailPath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///               "caption": "Kamar tidur setelah dirapikan"
    ///             }
    ///           ],
    ///           "createdAt": "2026-11-17T03:12:44Z"
    ///         }
    /// </remarks>
    /// <param name="request">The kost, the ratings, the comment and the captioned photos of the review.</param>
    /// <param name="idempotencyKey">Optional client-generated key, up to 64 characters, that makes retries idempotent.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="201">The review and its photos were stored; the Location header points at the kost's reviews.</response>
    /// <response code="400">The request failed validation, for example a missing caption, an out-of-range rating or a photo that is not in storage.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not write reviews.</response>
    /// <response code="404">The kost does not exist or is not visible to the caller.</response>
    /// <response code="500">The review could not be created.</response>
    [HttpPost]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateReviewAsync(
        [FromBody] CreateReviewRequestDto request,
        CancellationToken cancellationToken,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null)
    {
        var result = await reviewService.CreateReviewAsync(request, idempotencyKey, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

        return Created($"/api/reviews/kost/{request.KostId}", result.Data);
    }

    /// <summary>
    ///     Edit a review the caller wrote: its ratings, its comment and its captioned photos.
    /// </summary>
    /// <remarks>
    ///     Only the author of the review may edit it; staff can read and delete reviews but not rewrite
    ///     someone else's words. A review that does not exist, or whose kost was deleted, answers 404.
    ///
    ///     `images` is the complete list of photos the review should end up with, not a patch:
    ///
    ///     - a photo that is already on the review and still listed keeps its row and its id, with the caption
    ///       and thumbnail path from the request. Its stored files are trusted as they are: a photo whose file was
    ///       pruned or moved is still kept, so an edit never requires the photo to be uploaded again;
    ///     - a listed photo the review does not have yet is added, which is how a photo is attached;
    ///     - a stored photo that is left out of the list is removed from the review, and only that photo's row
    ///       and files are removed;
    ///
    ///     Stored files follow their rows: removing a photo deletes its `.webp` and `_thumb.webp` once the review is
    ///     saved, unless another review still points at them. To add a photo, upload it first through
    ///     `POST /api/images/reviews` and list the returned paths here. To replace a photo, upload the new picture
    ///     the same way and list it in place of the old one: the old row and its files are removed and the new photo
    ///     is stored under its own generated name.
    ///
    ///     A newly attached photo must be a fresh upload under `/images/temp/reviews/`; a permanent path is only
    ///     accepted for a photo the review already stores, so an edit cannot attach a file that belongs to another
    ///     review. A newly attached photo is moved from `/images/temp/reviews/` to `/images/reviews/` as the edit is saved,
    ///     so the temporary-storage cleanup can never delete a file a review points at. A photo that is already on
    ///     the review is not moved again; its stored paths are kept as they are.
    ///
    ///     Request rules match the create endpoint: `rating` is 1-5, `cleanlinessRating` and `safetyRating` are
    ///     optional 1-5, `comment` is required up to 1000 characters, at most 5 photos, no photo listed twice,
    ///     and every newly attached photo must already be in storage. The kost cannot be changed by an edit.
    ///
    ///     Sample request:
    ///
    ///         PUT /api/reviews/f565e8b4-bc50-4343-aecb-ff9d604c8be4
    ///
    ///         {
    ///           "rating": 4,
    ///           "cleanlinessRating": 4,
    ///           "safetyRating": 4,
    ///           "comment": "Kamar bersih, hanya air panasnya agak lama.",
    ///           "images": [
    ///             {
    ///               "imagePath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718.webp",
    ///               "thumbnailPath": "/images/temp/reviews/9f2c4a1b7d8e4f3aa1b2c3d4e5f60718_thumb.webp",
    ///               "caption": "Kamar tidur setelah dirapikan ulang"
    ///             }
    ///           ]
    ///         }
    ///
    ///     Sample response (200 OK): the updated review, in the same shape as the moderation listing.
    /// </remarks>
    /// <param name="id">Identifier of the review to edit.</param>
    /// <param name="request">The new ratings, comment and complete photo list of the review.</param>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <response code="200">The review was updated; the body holds the stored review.</response>
    /// <response code="400">The request failed validation, for example an out-of-range rating, a duplicate photo or a photo that is not in storage.</response>
    /// <response code="401">The caller is not authenticated.</response>
    /// <response code="403">The caller's role may not write reviews, or the caller did not write this one.</response>
    /// <response code="404">No review exists with the supplied id.</response>
    /// <response code="500">The review could not be updated.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.User)},{nameof(UserRole.HumanResources)},{nameof(UserRole.Admin)}")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateReviewAsync(
        Guid id,
        [FromBody] UpdateReviewRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await reviewService.UpdateReviewAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
            return MapErrorResult(result);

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
            ServiceErrorType.Conflict => Conflict(result.ToErrorResponse()),
            _ => BadRequest(result.ToErrorResponse())
        };
    }
}
