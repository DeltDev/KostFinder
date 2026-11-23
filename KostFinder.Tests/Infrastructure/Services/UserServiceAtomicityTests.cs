using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Mappings;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using KostFinder.Infrastructure.Services;
using KostFinder.Tests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace KostFinder.Tests.Infrastructure.Services;

/// <summary>
///     Proves that user operations which write through more than one <c>SaveChanges</c> are atomic: when a
///     later write fails, the earlier writes are rolled back instead of staying committed.
/// </summary>
[TestFixture]
public class UserServiceAtomicityTests
{
    private SqliteTestDatabase _database = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        _database = new SqliteTestDatabase();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _userRepositoryMock
            .Setup(repository => repository.ExistsByEmailAsync(
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var mapperConfiguration = new MapperConfiguration(configuration =>
            configuration.AddProfile<UserMappingProfile>());
        _mapper = mapperConfiguration.CreateMapper();
    }

    [TearDown]
    public void TearDown() => _database.Dispose();

    [Test]
    public async Task CreateUserAsync_RoleAssignmentSaveFails_DoesNotPersistUserWithoutRole()
    {
        // Arrange
        await SeedRoleAsync("User");

        await using var context = _database.CreateContext(
            new FailOnSaveInterceptor(typeof(IdentityUserRole<Guid>)));
        var service = CreateService(context);

        var request = new CreateUserRequestDto
        {
            Email = "atomic.user@kostfinder.test",
            Password = "Password123",
            FullName = "Atomic User",
            Role = UserRole.User
        };

        // Act
        var act = () => service.CreateUserAsync(request);

        // Assert
        await act.Should().ThrowAsync<SimulatedDatabaseFailureException>();

        var normalizedEmail = request.Email.ToLowerInvariant();
        await using var assertionContext = _database.CreateContext();
        var storedUser = await assertionContext.Users
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(user => user.Email == normalizedEmail);

        storedUser.Should().BeNull(
            "creating a user and assigning its role must be one atomic operation");
    }

    [Test]
    public async Task UpdateUserRoleAsync_AddRoleSaveFails_KeepsOriginalRole()
    {
        // Arrange
        await SeedRoleAsync("User");
        await SeedRoleAsync("KostOwner");
        var userId = await SeedUserAsync("role.user@kostfinder.test", "Password123", ["User"]);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns(Guid.NewGuid());

        await using var context = _database.CreateContext(
            new FailOnSaveInterceptor(typeof(IdentityUserRole<Guid>), occurrence: 2));
        var service = CreateService(context);

        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        // Act
        var act = () => service.UpdateUserRoleAsync(userId, request);

        // Assert
        await act.Should().ThrowAsync<SimulatedDatabaseFailureException>();

        await using var assertionContext = _database.CreateContext();
        var assertionUserManager = IdentityTestFactory.CreateUserManager(assertionContext);
        var storedUser = await assertionUserManager.FindByIdAsync(userId.ToString());
        var storedRoles = await assertionUserManager.GetRolesAsync(storedUser!);

        storedRoles.Should().Contain(
            "User",
            "removing the old role and adding the new one must be one atomic operation");
    }

    [Test]
    public async Task DeleteUserAsync_TokenRevocationSaveFails_DoesNotSoftDeleteUser()
    {
        // Arrange
        var targetUserId = await SeedUserAsync("delete.user@kostfinder.test", "Password123", []);
        await SeedActiveRefreshTokenAsync(targetUserId);

        _currentUserServiceMock.SetupGet(service => service.IsAuthenticated).Returns(true);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns(Guid.NewGuid());

        await using var context = _database.CreateContext(
            new FailOnSaveInterceptor(typeof(RefreshToken)));
        var service = CreateService(context);

        // Act
        var act = () => service.DeleteUserAsync(targetUserId);

        // Assert
        await act.Should().ThrowAsync<SimulatedDatabaseFailureException>();

        await using var assertionContext = _database.CreateContext();
        var storedUser = await assertionContext.Users
            .IgnoreQueryFilters()
            .SingleAsync(user => user.Id == targetUserId);

        storedUser.IsDeleted.Should().BeFalse(
            "soft-deleting the user and revoking its refresh tokens must be one atomic operation");
    }

    [Test]
    public async Task CreateUserAsync_ValidRequest_PersistsUserAndRole()
    {
        // Arrange
        await SeedRoleAsync("User");

        await using var context = _database.CreateContext();
        var service = CreateService(context);

        var request = new CreateUserRequestDto
        {
            Email = "committed.user@kostfinder.test",
            Password = "Password123",
            FullName = "Committed User",
            Role = UserRole.User
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        var normalizedEmail = request.Email.ToLowerInvariant();
        await using var assertionContext = _database.CreateContext();
        var storedUser = await assertionContext.Users
            .SingleOrDefaultAsync(user => user.Email == normalizedEmail);

        storedUser.Should().NotBeNull(
            "a successful create must be committed, not rolled back when the transaction is disposed");

        var assertionUserManager = IdentityTestFactory.CreateUserManager(assertionContext);
        var storedRoles = await assertionUserManager.GetRolesAsync(storedUser!);

        storedRoles.Should().ContainSingle().Which.Should().Be(
            "User",
            "the role assignment is part of the same committed transaction");
    }

    [Test]
    public async Task UpdateUserRoleAsync_ValidRequest_ReplacesRoleAndBumpsUpdatedAt()
    {
        // Arrange
        await SeedRoleAsync("User");
        await SeedRoleAsync("KostOwner");
        var userId = await SeedUserAsync("committed.role@kostfinder.test", "Password123", ["User"]);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns(Guid.NewGuid());

        await using var context = _database.CreateContext();
        var service = CreateService(context);

        // Act
        var result = await service.UpdateUserRoleAsync(
            userId,
            new UpdateUserRoleRequestDto(UserRole.KostOwner));

        // Assert
        result.IsSuccess.Should().BeTrue();

        await using var assertionContext = _database.CreateContext();
        var assertionUserManager = IdentityTestFactory.CreateUserManager(assertionContext);
        var storedUser = await assertionUserManager.FindByIdAsync(userId.ToString());
        var storedRoles = await assertionUserManager.GetRolesAsync(storedUser!);

        storedRoles.Should().ContainSingle().Which.Should().Be(
            "KostOwner",
            "a successful role change must be committed, not rolled back when the transaction is disposed");
        storedUser!.UpdatedAt.Should().NotBeNull(
            "the role change and its timestamp are committed together");
    }

    [Test]
    public async Task DeleteUserAsync_ValidRequest_SoftDeletesUserAndRevokesTokens()
    {
        // Arrange
        var targetUserId = await SeedUserAsync("committed.delete@kostfinder.test", "Password123", []);
        await SeedActiveRefreshTokenAsync(targetUserId);

        _currentUserServiceMock.SetupGet(service => service.IsAuthenticated).Returns(true);
        _currentUserServiceMock.SetupGet(service => service.UserId).Returns(Guid.NewGuid());

        await using var context = _database.CreateContext();
        var service = CreateService(context);

        // Act
        var result = await service.DeleteUserAsync(targetUserId);

        // Assert
        result.IsSuccess.Should().BeTrue();

        await using var assertionContext = _database.CreateContext();
        var storedUser = await assertionContext.Users
            .IgnoreQueryFilters()
            .SingleAsync(user => user.Id == targetUserId);

        storedUser.IsDeleted.Should().BeTrue(
            "a successful soft delete must be committed, not rolled back when the transaction is disposed");
        storedUser.DeletedAt.Should().NotBeNull();

        var storedToken = await assertionContext.RefreshTokens
            .SingleAsync(token => token.UserId == targetUserId);

        storedToken.RevokedAt.Should().NotBeNull(
            "the soft delete and the token revocation are committed together");
    }

    private UserService CreateService(AppDbContext context)
    {
        var userManager = IdentityTestFactory.CreateUserManager(context);
        var roleManager = IdentityTestFactory.CreateRoleManager(context);
        var refreshTokenRepository = new RefreshTokenRepository(context);

        return new UserService(
            userManager,
            roleManager,
            CreateValidValidator<CreateUserRequestDto>(),
            CreateValidValidator<UpdateUserRequestDto>(),
            CreateValidValidator<UpdateUserRoleRequestDto>(),
            _currentUserServiceMock.Object,
            _userRepositoryMock.Object,
            refreshTokenRepository,
            new TransactionManager(context),
            _mapper);
    }

    private static IValidator<T> CreateValidValidator<T>()
    {
        var validator = new Mock<IValidator<T>>();
        validator
            .Setup(instance => instance.ValidateAsync(It.IsAny<T>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        return validator.Object;
    }

    private async Task SeedRoleAsync(string roleName)
    {
        await using var context = _database.CreateContext();
        var roleManager = IdentityTestFactory.CreateRoleManager(context);

        var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName)
        {
            Id = Guid.NewGuid()
        });

        result.Succeeded.Should().BeTrue();
    }

    private async Task<Guid> SeedUserAsync(
        string email,
        string password,
        IReadOnlyCollection<string> roles)
    {
        await using var context = _database.CreateContext();
        var userManager = IdentityTestFactory.CreateUserManager(context);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = "Atomic Test User",
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, password);
        createResult.Succeeded.Should().BeTrue();

        foreach (var role in roles)
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            roleResult.Succeeded.Should().BeTrue();
        }

        return user.Id;
    }

    private async Task SeedActiveRefreshTokenAsync(Guid userId)
    {
        await using var context = _database.CreateContext();
        context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();
    }
}
