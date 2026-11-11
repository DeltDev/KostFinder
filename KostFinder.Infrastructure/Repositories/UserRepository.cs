using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

        var userRoles = await (
            from ur in context.UserRoles.AsNoTracking()
            join r in context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            select new { ur.UserId, r.Name }
        ).ToListAsync(cancellationToken);

        var roleMap = userRoles
            .Where(ur => !string.IsNullOrEmpty(ur.Name))
            .GroupBy(ur => ur.UserId)
            .ToDictionary(g => g.Key, g => g.First().Name!);

        return users.Select(u =>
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
                UpdatedAt = u.UpdatedAt
            };
        }).ToList();
    }

    public async Task<UserSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await context.Users
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var roleCounts = await (
            from ur in context.UserRoles.AsNoTracking()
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

        return new UserSummaryDto(
            totalUsers,
            userCount,
            ownerCount,
            hrCount,
            adminCount
        );
    }
}