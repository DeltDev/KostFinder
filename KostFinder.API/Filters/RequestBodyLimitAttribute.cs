using KostFinder.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace KostFinder.API.Filters;

/// <summary>
///     Rejects a request whose declared body is larger than <paramref name="maxBytes" /> with 413 before
///     model binding runs. Used together with <see cref="RequestSizeLimitAttribute" />, which caps the
///     actual body read: without this check, a body that exceeds the limit while MVC is reading it
///     surfaces as a model-binding failure (400) instead of 413.
/// </summary>
/// <param name="maxBytes">Largest accepted Content-Length value.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequestBodyLimitAttribute(long maxBytes) : Attribute, IAsyncResourceFilter
{
    /// <summary>
    ///     Largest accepted Content-Length value, in bytes.
    /// </summary>
    private long MaxBytes { get; } = maxBytes;

    /// <inheritdoc />
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var declaredLength = context.HttpContext.Request.ContentLength;

        if (declaredLength > MaxBytes)
        {
            context.Result = new ObjectResult(
                new ErrorResponse($"The request body exceeds the maximum allowed size of {MaxBytes} bytes."))
            {
                StatusCode = StatusCodes.Status413PayloadTooLarge
            };

            return;
        }

        await next();
    }
}