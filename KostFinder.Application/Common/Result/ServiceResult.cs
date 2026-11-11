namespace KostFinder.Application.Common.Result;

public class ServiceResult<T>
{
    private ServiceResult(
        bool isSuccess,
        T? data,
        string? message = null,
        IEnumerable<string>? errors = null,
        ServiceErrorType errorType = ServiceErrorType.None
    )
    {
        IsSuccess = isSuccess;
        Data = data;
        Message = message;
        Errors = errors?.ToList() ?? [];
        ErrorType = errorType;
    }

    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? Message { get; }
    public IReadOnlyList<string> Errors { get; }
    public ServiceErrorType ErrorType { get; }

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
        return Failure(errorMessage, ServiceErrorType.Validation);
    }

    public static ServiceResult<T> Failure(
        string errorMessage,
        ServiceErrorType errorType
    )
    {
        return new ServiceResult<T>(
            false,
            default,
            errorMessage,
            [errorMessage],
            errorType
        );
    }

    public static ServiceResult<T> Failure(
        IEnumerable<string> errors,
        string? message = null
    )
    {
        return Failure(errors, message, ServiceErrorType.Validation);
    }

    public static ServiceResult<T> Failure(
        IEnumerable<string> errors,
        string? message,
        ServiceErrorType errorType
    )
    {
        return new ServiceResult<T>(
            false,
            default,
            message,
            errors,
            errorType
        );
    }
}