using FluentAssertions;
using KostFinder.Domain.Enums;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class UserRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private UserRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _repository = new UserRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllAsync_UsersWithRolesExist_ReturnsUsersWithAssignedRoles()
    {
        // Arrange
        var adminRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.Admin),
            NormalizedName = nameof(UserRole.Admin).ToUpperInvariant()
        };
        var hrRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.HumanResources),
            NormalizedName = nameof(UserRole.HumanResources).ToUpperInvariant()
        };
        _context.Roles.AddRange(adminRole, hrRole);

        var adminUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "admin@kostfinder.com",
            Email = "admin@kostfinder.com",
            FullName = "Admin User",
            CreatedAt = DateTime.UtcNow.AddMinutes(-10)
        };
        var hrUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "hr@kostfinder.com",
            Email = "hr@kostfinder.com",
            FullName = "HR User",
            CreatedAt = DateTime.UtcNow.AddMinutes(-5)
        };
        _context.Users.AddRange(adminUser, hrUser);

        _context.UserRoles.AddRange(
            new IdentityUserRole<Guid> { UserId = adminUser.Id, RoleId = adminRole.Id },
            new IdentityUserRole<Guid> { UserId = hrUser.Id, RoleId = hrRole.Id }
        );

        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);

        var retrievedHr = result.Single(u => u.Id == hrUser.Id);
        retrievedHr.Email.Should().Be("hr@kostfinder.com");
        retrievedHr.FullName.Should().Be("HR User");
        retrievedHr.Role.Should().Be(UserRole.HumanResources);

        var retrievedAdmin = result.Single(u => u.Id == adminUser.Id);
        retrievedAdmin.Email.Should().Be("admin@kostfinder.com");
        retrievedAdmin.FullName.Should().Be("Admin User");
        retrievedAdmin.Role.Should().Be(UserRole.Admin);
    }

    [Test]
    public async Task GetAllAsync_UserWithoutRole_DefaultsToUserRole()
    {
        // Arrange
        var orphanUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "norole@kostfinder.com",
            Email = "norole@kostfinder.com",
            FullName = "No Role User",
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(orphanUser);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(1);
        result[0].Role.Should().Be(UserRole.User);
        result[0].FullName.Should().Be("No Role User");
    }

    [Test]
    public async Task GetAllAsync_MultipleUsers_OrdersByCreatedAtDescending()
    {
        // Arrange
        var olderUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "older@kostfinder.com",
            Email = "older@kostfinder.com",
            FullName = "Older User",
            CreatedAt = DateTime.UtcNow.AddHours(-2)
        };
        var newerUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "newer@kostfinder.com",
            Email = "newer@kostfinder.com",
            FullName = "Newer User",
            CreatedAt = DateTime.UtcNow.AddHours(-1)
        };
        _context.Users.AddRange(olderUser, newerUser);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result[0].Id.Should().Be(newerUser.Id);
        result[1].Id.Should().Be(olderUser.Id);
    }

    [Test]
    public void GetAllAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        Func<Task> act = () => _repository.GetAllAsync(cts.Token);

        // Assert
        act.Should().ThrowAsync<OperationCanceledException>();
    }
}

