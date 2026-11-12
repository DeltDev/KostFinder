using KostFinder.Domain.Enums;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class IdentityDataSeeder(
    AppDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    ILogger<IdentityDataSeeder> logger
)
{
    public async Task SeedAsync()
    {
        try
        {
            var canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
            {
                logger.LogWarning(
                    "Database connection unavailable. Skipping identity data seeding. Please verify database availability.");
                return;
            }

            // Ensure database schema is migrated
            if (context.Database.IsRelational())
                await context.Database.MigrateAsync();
            else
                await context.Database.EnsureCreatedAsync();

            // 1. Seed Roles: Admin, HumanResources, KostOwner
            foreach (var roleName in Enum.GetNames<UserRole>())
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole<Guid>
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpperInvariant()
                    });

                    if (result.Succeeded)
                        logger.LogInformation("Role '{Role}' successfully created.", roleName);
                    else
                        logger.LogError("Failed to create role '{Role}': {Errors}", roleName,
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                }

            // 2. Seed Default Admin User
            await SeedUserAsync("admin@kostfinder.com", "Admin@123456", "System Administrator", nameof(UserRole.Admin));

            // 3. Seed Sample HumanResources User
            await SeedUserAsync("hr@kostfinder.com", "Hr@123456", "HR Manager", nameof(UserRole.HumanResources));

            // 4. Seed Sample KostOwner User
            await SeedUserAsync("kostowner@kostfinder.com", "KostOwner@123456", "Kost Owner Demo",
                nameof(UserRole.KostOwner));

            // 5. Seed Sample Regular User
            await SeedUserAsync("user@kostfinder.com", "User@123456", "Normal User Demo", nameof(UserRole.User));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding identity data.");
        }
    }

    private async Task SeedUserAsync(string email, string password, string fullName, string role)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser == null)
        {
            var normalizedUpper = email.Trim().ToUpperInvariant();
            var existsIncludingDeleted = await context.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.NormalizedEmail == normalizedUpper || u.NormalizedUserName == normalizedUpper);

            if (existsIncludingDeleted)
            {
                logger.LogInformation("Seed user '{Email}' is soft-deleted; skipping recreation.", email);
                return;
            }

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (createResult.Succeeded)
            {
                var roleResult = await userManager.AddToRoleAsync(user, role);
                if (roleResult.Succeeded)
                    logger.LogInformation("Seeded user '{Email}' with role '{Role}'.", email, role);
                else
                    logger.LogError("Failed to assign role '{Role}' to user '{Email}': {Errors}", role, email,
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
            else
            {
                logger.LogError("Failed to create user '{Email}': {Errors}", email,
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            if (!await userManager.IsInRoleAsync(existingUser, role))
            {
                await userManager.AddToRoleAsync(existingUser, role);
                logger.LogInformation("Added existing user '{Email}' to role '{Role}'.", email, role);
            }
        }
    }
}