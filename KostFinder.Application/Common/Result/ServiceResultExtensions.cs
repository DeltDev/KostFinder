using KostFinder.Application.Common.Models;

namespace KostFinder.Application.Common.Result;

public static class ServiceResultExtensions
{
    public static ErrorResponse ToErrorResponse<T>(this ServiceResult<T> result)
    {
        return new ErrorResponse(result.Message ?? string.Empty, result.Errors);
    }
}
