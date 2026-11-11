namespace KostFinder.Application.Common.Result;

public enum ServiceErrorType
{
    None = 0,
    Validation = 1,
    Unauthorized = 2,
    Forbidden = 3,
    NotFound = 4,
    Conflict = 5
}
