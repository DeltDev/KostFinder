namespace KostFinder.Application.Common.Result;

public enum ServiceErrorType
{
    None = 0,          // 200 OK
    Validation = 1,    // 400 Bad Request
    Unauthorized = 2,  // 401 Unauthorized
    Forbidden = 3,     // 403 Forbidden
    NotFound = 4,      // 404 Not Found
    Conflict = 5       // 409 Conflict
}
