using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace KostFinder.Tests.Support;

/// <summary>
///     Builds real ASP.NET Core Identity managers over the test database, so every write performed by
///     <see cref="UserManager{TUser}"/> is committed and can be asserted from another context. The existing
///     service tests mock these managers, which cannot prove whether a write already reached the database.
/// </summary>
public static class IdentityTestFactory
{
    public static UserManager<ApplicationUser> CreateUserManager(AppDbContext context)
    {
        var store = new UserStore<ApplicationUser, IdentityRole<Guid>, AppDbContext, Guid>(context);

        return new UserManager<ApplicationUser>(
            store,
            Options.Create(CreateOptions()),
            new PasswordHasher<ApplicationUser>(),
            [new UserValidator<ApplicationUser>()],
            [new PasswordValidator<ApplicationUser>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<ApplicationUser>>.Instance);
    }

    public static RoleManager<IdentityRole<Guid>> CreateRoleManager(AppDbContext context)
    {
        var store = new RoleStore<IdentityRole<Guid>, AppDbContext, Guid>(context);

        return new RoleManager<IdentityRole<Guid>>(
            store,
            [new RoleValidator<IdentityRole<Guid>>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole<Guid>>>.Instance);
    }

    private static IdentityOptions CreateOptions() =>
        new()
        {
            Password = new PasswordOptions
            {
                RequireDigit = false,
                RequireLowercase = false,
                RequireNonAlphanumeric = false,
                RequireUppercase = false,
                RequiredLength = 6
            },
            User = new UserOptions { RequireUniqueEmail = true }
        };
}
