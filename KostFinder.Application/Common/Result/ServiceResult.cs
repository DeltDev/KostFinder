namespace KostFinder.Application.Common.Result;

public class ServiceResult<T>
{
    private ServiceResult(
        bool isSuccess,
        T? data,
        string? message = null,
        IEnumerable<string>? errors = null
    )
    {
        IsSuccess = isSuccess;
        Data = data;
        Message = message;
        Errors = errors?.ToList() ?? [];
    }

    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? Message { get; }
    public IReadOnlyList<string> Errors { get; }

    public static ServiceResult<T> Success(
        T data,
        string? message = null
    )
    {
        return new ServiceResult<T>(
            true,
            data,
            message
        );
    }

    public static ServiceResult<T> Failure(
        string errorMessage
    )
    {
        return new ServiceResult<T>(
            false,
            default,
            errorMessage,
            [errorMessage]
        );
    }

    public static ServiceResult<T> Failure(
        IEnumerable<string> errors,
        string? message = null
    )
    {
        return new ServiceResult<T>(
            false,
            default,
            message,
            errors
        );
    }
}