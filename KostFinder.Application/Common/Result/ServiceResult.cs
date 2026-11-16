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
        Errors = errors?.ToList() ?? (message is not null ? [message] : []);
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
        string message,
        ServiceErrorType errorType,
        IEnumerable<string>? errors = null
    )
    {
        return new ServiceResult<T>(
            false,
            default,
            message,
            errors ?? (message is not null ? [message] : []),
            errorType
        );
    }
}
