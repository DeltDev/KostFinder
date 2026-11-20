using FluentAssertions;
using KostFinder.Application.DTOs.Users;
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
        var result = await _repository.GetAllAsync(new UserFilterQueryDto());

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.PageNumber.Should().Be(1);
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
        var result = await _repository.GetAllAsync(new UserFilterQueryDto());

        // Assert
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);

        var retrievedHr = result.Items.Single(u => u.Id == hrUser.Id);
        retrievedHr.Email.Should().Be("hr@kostfinder.com");
        retrievedHr.FullName.Should().Be("HR User");
        retrievedHr.Role.Should().Be(UserRole.HumanResources);

        var retrievedAdmin = result.Items.Single(u => u.Id == adminUser.Id);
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
        var result = await _repository.GetAllAsync(new UserFilterQueryDto());

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].Role.Should().Be(UserRole.User);
        result.Items[0].FullName.Should().Be("No Role User");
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
        var result = await _repository.GetAllAsync(new UserFilterQueryDto());

        // Assert
        result.Items.Should().HaveCount(2);
        result.Items[0].Id.Should().Be(newerUser.Id);
        result.Items[1].Id.Should().Be(olderUser.Id);
    }

    [Test]
    public void GetAllAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        cts.Cancel();

        // Act
        Func<Task> act = () => _repository.GetAllAsync(new UserFilterQueryDto(), token);

        // Assert
        act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Test]
    public async Task GetAllAsync_WithSearchQuery_MatchesFullNameEmailOrPhoneNumber()
    {
        // Arrange
        var user1 = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "john.doe@test.com",
            Email = "john.doe@test.com",
            FullName = "John Doe",
            PhoneNumber = "08123456789",
            CreatedAt = DateTime.UtcNow
        };
        var user2 = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "jane.smith@test.com",
            Email = "jane.smith@test.com",
            FullName = "Jane Smith",
            PhoneNumber = "08987654321",
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.AddRange(user1, user2);
        await _context.SaveChangesAsync();

        // Act
        var searchByName = await _repository.GetAllAsync(new UserFilterQueryDto(Search: "John"));
        var searchByEmail = await _repository.GetAllAsync(new UserFilterQueryDto(Search: "jane.smith"));
        var searchByPhone = await _repository.GetAllAsync(new UserFilterQueryDto(Search: "56789"));
        var searchNoMatch = await _repository.GetAllAsync(new UserFilterQueryDto(Search: "nonexistent"));

        // Assert
        searchByName.Items.Should().ContainSingle(u => u.Id == user1.Id);
        searchByEmail.Items.Should().ContainSingle(u => u.Id == user2.Id);
        searchByPhone.Items.Should().ContainSingle(u => u.Id == user1.Id);
        searchNoMatch.Items.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllAsync_WithRoleFilter_FiltersBySpecificRoleAndUserRoleDefault()
    {
        // Arrange
        var adminRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.Admin), NormalizedName = nameof(UserRole.Admin).ToUpperInvariant() };
        var hrRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.HumanResources), NormalizedName = nameof(UserRole.HumanResources).ToUpperInvariant() };
        _context.Roles.AddRange(adminRole, hrRole);

        var adminUser = new ApplicationUser { Id = Guid.NewGuid(), UserName = "admin@test.com", Email = "admin@test.com", FullName = "Admin", CreatedAt = DateTime.UtcNow };
        var hrUser = new ApplicationUser { Id = Guid.NewGuid(), UserName = "hr@test.com", Email = "hr@test.com", FullName = "HR", CreatedAt = DateTime.UtcNow };
        var orphanUser = new ApplicationUser { Id = Guid.NewGuid(), UserName = "user@test.com", Email = "user@test.com", FullName = "User", CreatedAt = DateTime.UtcNow };

        _context.Users.AddRange(adminUser, hrUser, orphanUser);
        _context.UserRoles.AddRange(
            new IdentityUserRole<Guid> { UserId = adminUser.Id, RoleId = adminRole.Id },
            new IdentityUserRole<Guid> { UserId = hrUser.Id, RoleId = hrRole.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var adminFilter = await _repository.GetAllAsync(new UserFilterQueryDto(Role: UserRole.Admin));
        var hrFilter = await _repository.GetAllAsync(new UserFilterQueryDto(Role: UserRole.HumanResources));
        var userFilter = await _repository.GetAllAsync(new UserFilterQueryDto(Role: UserRole.User));

        // Assert
        adminFilter.Items.Should().ContainSingle(u => u.Id == adminUser.Id);
        hrFilter.Items.Should().ContainSingle(u => u.Id == hrUser.Id);
        userFilter.Items.Should().ContainSingle(u => u.Id == orphanUser.Id);
    }

    [Test]
    public async Task GetAllAsync_WithPagination_ReturnsCorrectPageAndCount()
    {
        // Arrange
        for (var i = 1; i <= 15; i++)
        {
            _context.Users.Add(new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = $"user{i}@test.com",
                Email = $"user{i}@test.com",
                FullName = $"User {i}",
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });
        }
        await _context.SaveChangesAsync();

        // Act
        var page1 = await _repository.GetAllAsync(new UserFilterQueryDto(PageNumber: 1, PageSize: 10));
        var page2 = await _repository.GetAllAsync(new UserFilterQueryDto(PageNumber: 2, PageSize: 10));

        // Assert
        page1.Items.Should().HaveCount(10);
        page1.TotalCount.Should().Be(15);
        page1.PageNumber.Should().Be(1);
        page1.TotalPages.Should().Be(2);
        page1.HasNextPage.Should().BeTrue();
        page1.HasPreviousPage.Should().BeFalse();

        page2.Items.Should().HaveCount(5);
        page2.TotalCount.Should().Be(15);
        page2.PageNumber.Should().Be(2);
        page2.HasNextPage.Should().BeFalse();
        page2.HasPreviousPage.Should().BeTrue();
    }

    [Test]
    public async Task GetSummaryAsync_EmptyDatabase_ReturnsZeroCounts()
    {
        // Act
        var result = await _repository.GetSummaryAsync();

        // Assert
        result.Should().NotBeNull();
        result.TotalUsers.Should().Be(0);
        result.UserCount.Should().Be(0);
        result.KostOwnerCount.Should().Be(0);
        result.HumanResourcesCount.Should().Be(0);
        result.AdminCount.Should().Be(0);
    }

    [Test]
    public async Task GetSummaryAsync_UsersWithMixedRolesAndOrphans_ReturnsAccurateCounts()
    {
        // Arrange
        var adminRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.Admin), NormalizedName = nameof(UserRole.Admin).ToUpperInvariant() };
        var hrRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.HumanResources), NormalizedName = nameof(UserRole.HumanResources).ToUpperInvariant() };
        var ownerRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.KostOwner), NormalizedName = nameof(UserRole.KostOwner).ToUpperInvariant() };
        var userRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.User), NormalizedName = nameof(UserRole.User).ToUpperInvariant() };
        _context.Roles.AddRange(adminRole, hrRole, ownerRole, userRole);

        var admin1 = new ApplicationUser { Id = Guid.NewGuid(), UserName = "admin1@test.com", Email = "admin1@test.com", FullName = "Admin 1", CreatedAt = DateTime.UtcNow };
        var hr1 = new ApplicationUser { Id = Guid.NewGuid(), UserName = "hr1@test.com", Email = "hr1@test.com", FullName = "HR 1", CreatedAt = DateTime.UtcNow };
        var owner1 = new ApplicationUser { Id = Guid.NewGuid(), UserName = "owner1@test.com", Email = "owner1@test.com", FullName = "Owner 1", CreatedAt = DateTime.UtcNow };
        var owner2 = new ApplicationUser { Id = Guid.NewGuid(), UserName = "owner2@test.com", Email = "owner2@test.com", FullName = "Owner 2", CreatedAt = DateTime.UtcNow };
        var explicitUser = new ApplicationUser { Id = Guid.NewGuid(), UserName = "user1@test.com", Email = "user1@test.com", FullName = "User 1", CreatedAt = DateTime.UtcNow };
        var orphanUser = new ApplicationUser { Id = Guid.NewGuid(), UserName = "user2@test.com", Email = "user2@test.com", FullName = "User 2", CreatedAt = DateTime.UtcNow };

        _context.Users.AddRange(admin1, hr1, owner1, owner2, explicitUser, orphanUser);

        _context.UserRoles.AddRange(
            new IdentityUserRole<Guid> { UserId = admin1.Id, RoleId = adminRole.Id },
            new IdentityUserRole<Guid> { UserId = hr1.Id, RoleId = hrRole.Id },
            new IdentityUserRole<Guid> { UserId = owner1.Id, RoleId = ownerRole.Id },
            new IdentityUserRole<Guid> { UserId = owner2.Id, RoleId = ownerRole.Id },
            new IdentityUserRole<Guid> { UserId = explicitUser.Id, RoleId = userRole.Id }
            // orphanUser has no explicit role, defaults to User
        );

        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetSummaryAsync();

        // Assert
        result.Should().NotBeNull();
        result.TotalUsers.Should().Be(6);
        result.AdminCount.Should().Be(1);
        result.HumanResourcesCount.Should().Be(1);
        result.KostOwnerCount.Should().Be(2);
        result.UserCount.Should().Be(2); // explicitUser + orphanUser
    }

    [Test]
    public async Task GetAllAsync_SoftDeletedUserExists_ExcludesSoftDeletedUser()
    {
        // Arrange
        var activeUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "active@test.com",
            NormalizedUserName = "ACTIVE@TEST.COM",
            Email = "active@test.com",
            NormalizedEmail = "ACTIVE@TEST.COM",
            FullName = "Active User",
            CreatedAt = DateTime.UtcNow
        };
        var deletedUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "deleted@test.com",
            NormalizedUserName = "DELETED@TEST.COM",
            Email = "deleted@test.com",
            NormalizedEmail = "DELETED@TEST.COM",
            FullName = "Deleted User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.AddRange(activeUser, deletedUser);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(new UserFilterQueryDto());

        // Assert
        result.TotalCount.Should().Be(1);
        result.Items.Should().ContainSingle(u => u.Id == activeUser.Id);
    }

    [Test]
    public async Task GetAllByRoleAsync_KostOwnersExist_ReturnsActiveOwnersOrderedByFullName()
    {
        // Arrange
        var ownerRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.KostOwner),
            NormalizedName = nameof(UserRole.KostOwner).ToUpperInvariant()
        };
        var adminRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.Admin),
            NormalizedName = nameof(UserRole.Admin).ToUpperInvariant()
        };
        _context.Roles.AddRange(ownerRole, adminRole);

        var zaki = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "zaki@test.com",
            Email = "zaki@test.com",
            FullName = "Zaki Owner",
            CreatedAt = DateTime.UtcNow
        };
        var budi = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "budi@test.com",
            Email = "budi@test.com",
            FullName = "Budi Owner",
            CreatedAt = DateTime.UtcNow
        };
        var admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "admin@test.com",
            Email = "admin@test.com",
            FullName = "Admin User",
            CreatedAt = DateTime.UtcNow
        };
        var deletedOwner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "deleted-owner@test.com",
            Email = "deleted-owner@test.com",
            FullName = "Andi Owner",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.AddRange(zaki, budi, admin, deletedOwner);
        _context.UserRoles.AddRange(
            new IdentityUserRole<Guid> { UserId = zaki.Id, RoleId = ownerRole.Id },
            new IdentityUserRole<Guid> { UserId = budi.Id, RoleId = ownerRole.Id },
            new IdentityUserRole<Guid> { UserId = admin.Id, RoleId = adminRole.Id },
            new IdentityUserRole<Guid> { UserId = deletedOwner.Id, RoleId = ownerRole.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllByRoleAsync(UserRole.KostOwner);

        // Assert
        result.Should().HaveCount(2);
        result[0].FullName.Should().Be("Budi Owner");
        result[1].FullName.Should().Be("Zaki Owner");
        result.Should().OnlyContain(u => u.Role == UserRole.KostOwner);
        result.Should().NotContain(u => u.Id == deletedOwner.Id);
        result.Should().NotContain(u => u.Id == admin.Id);
    }

    [Test]
    public async Task GetAllByRoleAsync_SearchMatchesFullName_ReturnsMatchingOwner()
    {
        // Arrange
        var ownerRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.KostOwner),
            NormalizedName = nameof(UserRole.KostOwner).ToUpperInvariant()
        };
        _context.Roles.Add(ownerRole);

        var budi = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "budi@test.com",
            Email = "budi@test.com",
            FullName = "Budi Owner",
            CreatedAt = DateTime.UtcNow
        };
        var siti = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "siti@test.com",
            Email = "siti@test.com",
            FullName = "Siti Owner",
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.AddRange(budi, siti);
        _context.UserRoles.AddRange(
            new IdentityUserRole<Guid> { UserId = budi.Id, RoleId = ownerRole.Id },
            new IdentityUserRole<Guid> { UserId = siti.Id, RoleId = ownerRole.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllByRoleAsync(UserRole.KostOwner, "SITI");

        // Assert
        result.Should().ContainSingle();
        result[0].Id.Should().Be(siti.Id);
    }

    [Test]
    public async Task GetAllByRoleAsync_SearchMatchesEmail_ReturnsMatchingOwner()
    {
        // Arrange
        var ownerRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.KostOwner),
            NormalizedName = nameof(UserRole.KostOwner).ToUpperInvariant()
        };
        _context.Roles.Add(ownerRole);

        var budi = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "budi@test.com",
            Email = "budi@test.com",
            FullName = "Budi Owner",
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(budi);
        _context.UserRoles.Add(
            new IdentityUserRole<Guid> { UserId = budi.Id, RoleId = ownerRole.Id });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllByRoleAsync(UserRole.KostOwner, "budi@");

        // Assert
        result.Should().ContainSingle();
        result[0].Id.Should().Be(budi.Id);
    }

    [Test]
    public async Task GetAllByRoleAsync_NoUsersInRole_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetAllByRoleAsync(UserRole.KostOwner);

        // Assert
        result.Should().BeEmpty();
    }

    [Test]
    public async Task GetSummaryAsync_SoftDeletedUsersExist_ExcludesSoftDeletedUsersFromTotalAndRoleCounts()
    {
        // Arrange
        var adminRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.Admin), NormalizedName = nameof(UserRole.Admin).ToUpperInvariant() };
        var hrRole = new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = nameof(UserRole.HumanResources), NormalizedName = nameof(UserRole.HumanResources).ToUpperInvariant() };
        _context.Roles.AddRange(adminRole, hrRole);

        var activeAdmin = new ApplicationUser { Id = Guid.NewGuid(), UserName = "admin@test.com", Email = "admin@test.com", FullName = "Active Admin", CreatedAt = DateTime.UtcNow };
        var deletedHr = new ApplicationUser { Id = Guid.NewGuid(), UserName = "hr@test.com", Email = "hr@test.com", FullName = "Deleted HR", IsDeleted = true, DeletedAt = DateTime.UtcNow, CreatedAt = DateTime.UtcNow };
        _context.Users.AddRange(activeAdmin, deletedHr);

        _context.UserRoles.AddRange(
            new IdentityUserRole<Guid> { UserId = activeAdmin.Id, RoleId = adminRole.Id },
            new IdentityUserRole<Guid> { UserId = deletedHr.Id, RoleId = hrRole.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetSummaryAsync();

        // Assert
        result.TotalUsers.Should().Be(1);
        result.AdminCount.Should().Be(1);
        result.HumanResourcesCount.Should().Be(0);
        result.KostOwnerCount.Should().Be(0);
        result.UserCount.Should().Be(0);
    }

    [Test]
    public async Task CountCreatedSinceAsync_UsersCreatedBeforeAndAfterThreshold_ReturnsOnlyActiveUsersInsideWindow()
    {
        // Arrange
        var since = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        _context.Users.AddRange(
            new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "before@test.com",
                Email = "before@test.com",
                FullName = "Before Window",
                CreatedAt = since.AddMinutes(-1)
            },
            new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "boundary@test.com",
                Email = "boundary@test.com",
                FullName = "On Threshold",
                CreatedAt = since
            },
            new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "after@test.com",
                Email = "after@test.com",
                FullName = "After Threshold",
                CreatedAt = since.AddDays(1)
            },
            new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "deleted@test.com",
                Email = "deleted@test.com",
                FullName = "Deleted After Threshold",
                IsDeleted = true,
                DeletedAt = DateTime.UtcNow,
                CreatedAt = since.AddDays(1)
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var count = await _repository.CountCreatedSinceAsync(since);

        // Assert
        count.Should().Be(2);
    }

    [Test]
    public async Task CountCreatedSinceAsync_NoUsersCreatedSinceThreshold_ReturnsZero()
    {
        // Arrange
        var since = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        _context.Users.Add(new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "older@test.com",
            Email = "older@test.com",
            FullName = "Older User",
            CreatedAt = since.AddDays(-1)
        });
        await _context.SaveChangesAsync();

        // Act
        var count = await _repository.CountCreatedSinceAsync(since);

        // Assert
        count.Should().Be(0);
    }

    [Test]
    public async Task ExistsByEmailAsync_SoftDeletedUserExists_ReturnsFalseWhenExcludeDeletedAndTrueWhenIncludeDeleted()
    {
        // Arrange
        var deletedUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "deleted@test.com",
            NormalizedUserName = "DELETED@TEST.COM",
            Email = "deleted@test.com",
            NormalizedEmail = "DELETED@TEST.COM",
            FullName = "Deleted User",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(deletedUser);
        await _context.SaveChangesAsync();

        // Act
        var activeOnly = await _repository.ExistsByEmailAsync("deleted@test.com", includeDeleted: false);
        var includingDeleted = await _repository.ExistsByEmailAsync("deleted@test.com", includeDeleted: true);

        // Assert
        activeOnly.Should().BeFalse();
        includingDeleted.Should().BeTrue();
    }

    [Test]
    public async Task ExistsInRoleAsync_UserHasRole_ReturnsTrue()
    {
        // Arrange
        var ownerRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.KostOwner),
            NormalizedName = nameof(UserRole.KostOwner).ToUpperInvariant()
        };
        var owner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "owner-role@test.com",
            Email = "owner-role@test.com",
            FullName = "Owner Role",
            CreatedAt = DateTime.UtcNow
        };

        _context.Roles.Add(ownerRole);
        _context.Users.Add(owner);
        _context.UserRoles.Add(new IdentityUserRole<Guid> { UserId = owner.Id, RoleId = ownerRole.Id });
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.ExistsInRoleAsync(owner.Id, UserRole.KostOwner);

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task ExistsInRoleAsync_UserHasDifferentRole_ReturnsFalse()
    {
        // Arrange
        var hrRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.HumanResources),
            NormalizedName = nameof(UserRole.HumanResources).ToUpperInvariant()
        };
        var hr = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "hr-role@test.com",
            Email = "hr-role@test.com",
            FullName = "HR Role",
            CreatedAt = DateTime.UtcNow
        };

        _context.Roles.Add(hrRole);
        _context.Users.Add(hr);
        _context.UserRoles.Add(new IdentityUserRole<Guid> { UserId = hr.Id, RoleId = hrRole.Id });
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.ExistsInRoleAsync(hr.Id, UserRole.KostOwner);

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task ExistsInRoleAsync_SoftDeletedUser_ReturnsFalse()
    {
        // Arrange
        var ownerRole = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = nameof(UserRole.KostOwner),
            NormalizedName = nameof(UserRole.KostOwner).ToUpperInvariant()
        };
        var deletedOwner = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "deleted-owner@test.com",
            Email = "deleted-owner@test.com",
            FullName = "Deleted Owner",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _context.Roles.Add(ownerRole);
        _context.Users.Add(deletedOwner);
        _context.UserRoles.Add(
            new IdentityUserRole<Guid> { UserId = deletedOwner.Id, RoleId = ownerRole.Id });
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.ExistsInRoleAsync(deletedOwner.Id, UserRole.KostOwner);

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task ExistsInRoleAsync_UserDoesNotExist_ReturnsFalse()
    {
        // Act
        var exists = await _repository.ExistsInRoleAsync(Guid.NewGuid(), UserRole.KostOwner);

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task GetFullNameByIdAsync_ActiveUser_ReturnsFullName()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "active-owner@test.com",
            Email = "active-owner@test.com",
            FullName = "Active Owner",
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var fullName = await _repository.GetFullNameByIdAsync(user.Id);

        // Assert
        fullName.Should().Be("Active Owner");
    }

    [Test]
    public async Task GetFullNameByIdAsync_SoftDeletedUser_ReturnsNull()
    {
        // Arrange
        var deletedUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "deleted-name@test.com",
            Email = "deleted-name@test.com",
            FullName = "Deleted Owner",
            IsDeleted = true,
            DeletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(deletedUser);
        await _context.SaveChangesAsync();

        // Act
        var fullName = await _repository.GetFullNameByIdAsync(deletedUser.Id);

        // Assert
        fullName.Should().BeNull();
    }

    [Test]
    public async Task GetFullNameByIdAsync_UserDoesNotExist_ReturnsNull()
    {
        // Act
        var fullName = await _repository.GetFullNameByIdAsync(Guid.NewGuid());

        // Assert
        fullName.Should().BeNull();
    }
}

