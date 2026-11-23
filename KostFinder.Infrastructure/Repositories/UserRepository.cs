using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<PagedResult<User>> GetAllAsync(
        UserFilterQueryDto query,
        CancellationToken cancellationToken = default
    )
    {
        var queryable = context.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = LikePattern.Contains(query.Search.Trim());
            queryable = queryable.Where(u =>
                EF.Functions.Like(u.FullName, pattern, "\\")
                || (u.Email != null && EF.Functions.Like(u.Email, pattern, "\\"))
                || (u.PhoneNumber != null && EF.Functions.Like(u.PhoneNumber, pattern, "\\"))
            );
        }

        if (query.Role.HasValue)
        {
            var targetRole = query.Role.Value;
            var targetRoleName = targetRole.ToString();

            var roleId = await context
                .Roles.AsNoTracking()
                .Where(r => r.Name == targetRoleName)
                .Select(r => r.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (targetRole == UserRole.User)
            {
                var userRoleUserIds = context
                    .UserRoles.AsNoTracking()
                    .Where(ur => ur.RoleId == roleId)
                    .Select(ur => ur.UserId);

                var nonUserRoleUserIds =
                    from ur in context.UserRoles.AsNoTracking()
                    join r in context.Roles.AsNoTracking() on ur.RoleId equals r.Id
                    where r.Name != nameof(UserRole.User)
                    select ur.UserId;

                queryable = queryable.Where(u =>
                    userRoleUserIds.Contains(u.Id) || !nonUserRoleUserIds.Contains(u.Id)
                );
            }
            else
            {
                var roleUserIds = context
                    .UserRoles.AsNoTracking()
                    .Where(ur => ur.RoleId == roleId)
                    .Select(ur => ur.UserId);

                queryable = queryable.Where(u => roleUserIds.Contains(u.Id));
            }
        }

        var totalCount = await queryable.CountAsync(cancellationToken);

        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize < 1 ? 10 : query.PageSize;

        var pagedUsers = await queryable
            .OrderByDescending(u => u.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var pagedUserIds = pagedUsers.Select(u => u.Id).ToList();

        var userRoles = await (
            from ur in context.UserRoles.AsNoTracking()
            join r in context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            where pagedUserIds.Contains(ur.UserId)
            select new { ur.UserId, r.Name }
        ).ToListAsync(cancellationToken);

        var roleMap = userRoles
            .Where(ur => !string.IsNullOrEmpty(ur.Name))
            .GroupBy(ur => ur.UserId)
            .ToDictionary(g => g.Key, g => g.First().Name!);

        var items = pagedUsers
            .Select(u =>
            {
                var roleName = roleMap.GetValueOrDefault(u.Id);
                var role = Enum.TryParse<UserRole>(roleName, true, out var parsedRole)
                    ? parsedRole
                    : UserRole.User;

                return new User
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    FullName = u.FullName,
                    Role = role,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    IsDeleted = u.IsDeleted,
                    DeletedAt = u.DeletedAt
                };
            })
            .ToList();

        return new PagedResult<User>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<UserSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await context.Users.AsNoTracking().CountAsync(cancellationToken);

        var roleCounts = await (
            from ur in context.UserRoles.AsNoTracking()
            join u in context.Users.AsNoTracking() on ur.UserId equals u.Id
            join r in context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            where !string.IsNullOrEmpty(r.Name)
            group ur by r.Name
            into g
            select new { RoleName = g.Key!, Count = g.Count() }
        ).ToDictionaryAsync(x => x.RoleName, x => x.Count, cancellationToken);

        var adminCount = roleCounts.GetValueOrDefault(nameof(UserRole.Admin), 0);
        var hrCount = roleCounts.GetValueOrDefault(nameof(UserRole.HumanResources), 0);
        var ownerCount = roleCounts.GetValueOrDefault(nameof(UserRole.KostOwner), 0);
        var userCount = Math.Max(0, totalUsers - (adminCount + hrCount + ownerCount));

        return new UserSummaryDto(totalUsers, userCount, ownerCount, hrCount, adminCount);
    }

    public Task<int> CountCreatedSinceAsync(
        DateTime since,
        CancellationToken cancellationToken = default
    )
    {
        return context.Users
            .AsNoTracking()
            .CountAsync(user => user.CreatedAt >= since, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetAllByRoleAsync(
        UserRole role,
        string? search = null,
        CancellationToken cancellationToken = default
    )
    {
        var roleName = role.ToString();

        var query =
            from userRole in context.UserRoles.AsNoTracking()
            join targetRole in context.Roles.AsNoTracking() on userRole.RoleId equals targetRole.Id
            join user in context.Users.AsNoTracking() on userRole.UserId equals user.Id
            where targetRole.Name == roleName
            select user;

        if (string.IsNullOrWhiteSpace(search))
            return await query
                .OrderBy(u => u.FullName)
                .Select(u => new User
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    FullName = u.FullName,
                    Role = role,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    IsDeleted = u.IsDeleted,
                    DeletedAt = u.DeletedAt
                })
                .ToListAsync(cancellationToken);
        {
            var pattern = LikePattern.Contains(search.Trim());
            query = query.Where(u =>
                EF.Functions.Like(u.FullName, pattern, "\\")
                || (u.Email != null && EF.Functions.Like(u.Email, pattern, "\\"))
            );
        }

        return await query
            .OrderBy(u => u.FullName)
            .Select(u => new User
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                FullName = u.FullName,
                Role = role,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                IsDeleted = u.IsDeleted,
                DeletedAt = u.DeletedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == userId, cancellationToken);
    }

    public async Task<bool> ExistsInRoleAsync(
        Guid userId,
        UserRole role,
        CancellationToken cancellationToken = default
    )
    {
        var roleName = role.ToString();

        return await (
            from userRole in context.UserRoles.AsNoTracking()
            join targetRole in context.Roles.AsNoTracking() on userRole.RoleId equals targetRole.Id
            join user in context.Users.AsNoTracking() on userRole.UserId equals user.Id
            where userRole.UserId == userId && targetRole.Name == roleName
            select userRole.UserId
        ).AnyAsync(cancellationToken);
    }

    public async Task<string?> GetFullNameByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedUpper = email.Trim().ToUpperInvariant();
        var query = includeDeleted
            ? context.Users.IgnoreQueryFilters().AsNoTracking()
            : context.Users.AsNoTracking();

        return await query.AnyAsync(
            u => u.NormalizedEmail == normalizedUpper || u.NormalizedUserName == normalizedUpper,
            cancellationToken
        );
    }
}