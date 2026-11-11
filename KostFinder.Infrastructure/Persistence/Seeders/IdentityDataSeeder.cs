using KostFinder.Domain.Enums;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KostFinder.Infrastructure.Persistence.Seeders;

public class IdentityDataSeeder
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ILogger<IdentityDataSeeder> _logger;

    public IdentityDataSeeder(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ILogger<IdentityDataSeeder> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();
            if (!canConnect)
            {
                _logger.LogWarning("Database connection unavailable. Skipping identity data seeding. Please verify database availability.");
                return;
            }

            // Ensure database schema is migrated
            if (_context.Database.IsRelational())
            {
                await _context.Database.MigrateAsync();
            }
            else
            {
                await _context.Database.EnsureCreatedAsync();
            }

            // 1. Seed Roles: Admin, HumanResources, KostOwner
            foreach (var roleName in Enum.GetNames<UserRole>())
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var result = await _roleManager.CreateAsync(new IdentityRole<Guid>
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpperInvariant()
                    });

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Role '{Role}' successfully created.", roleName);
                    }
                    else
                    {
                        _logger.LogError("Failed to create role '{Role}': {Errors}", roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // 2. Seed Default Admin User
            await SeedUserAsync("admin@kostfinder.com", "Admin@123456", "System Administrator", nameof(UserRole.Admin));

            // 3. Seed Sample HumanResources User
            await SeedUserAsync("hr@kostfinder.com", "Hr@123456", "HR Manager", nameof(UserRole.HumanResources));

            // 4. Seed Sample KostOwner User
            await SeedUserAsync("kostowner@kostfinder.com", "KostOwner@123456", "Kost Owner Demo", nameof(UserRole.KostOwner));

            // 5. Seed Sample Regular User
            await SeedUserAsync("user@kostfinder.com", "User@123456", "Normal User Demo", nameof(UserRole.User));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding identity data.");
        }
    }

    private async Task SeedUserAsync(string email, string password, string fullName, string role)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser == null)
        {
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (createResult.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, role);
                if (roleResult.Succeeded)
                {
                    _logger.LogInformation("Seeded user '{Email}' with role '{Role}'.", email, role);
                }
                else
                {
                    _logger.LogError("Failed to assign role '{Role}' to user '{Email}': {Errors}", role, email, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                _logger.LogError("Failed to create user '{Email}': {Errors}", email, string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            if (!await _userManager.IsInRoleAsync(existingUser, role))
            {
                await _userManager.AddToRoleAsync(existingUser, role);
                _logger.LogInformation("Added existing user '{Email}' to role '{Role}'.", email, role);
            }
        }
    }
}

