using KostFinder.Domain.Enums;

namespace KostFinder.Application.DTOs.Users;

public record UserFilterQueryDto(
    string? Search = null,
    UserRole? Role = null,
    int PageNumber = 1,
    int PageSize = 10
);
