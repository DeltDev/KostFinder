using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Application.Mappings;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using KostFinder.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace KostFinder.Tests.Infrastructure.Services;

[TestFixture]
public class UserServiceTests
{
    [SetUp]
    public void SetUp()
    {
        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!
        );

        var roleStoreMock = new Mock<IRoleStore<IdentityRole<Guid>>>();
        _roleManagerMock = new Mock<RoleManager<IdentityRole<Guid>>>(
            roleStoreMock.Object, null!, null!, null!, null!
        );

        _validatorMock = new Mock<IValidator<CreateUserRequestDto>>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<UserMappingProfile>());
        _mapper = mapperConfig.CreateMapper();

        _userService = new UserService(
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _validatorMock.Object,
            _userRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _refreshTokenRepositoryMock.Object,
            _mapper
        );
    }

    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private Mock<RoleManager<IdentityRole<Guid>>> _roleManagerMock = null!;
    private Mock<IValidator<CreateUserRequestDto>> _validatorMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock = null!;
    private IMapper _mapper = null!;
    private UserService _userService = null!;

    [Test]
    public async Task CreateUserAsync_ValidationFails_ReturnsFailureWithValidationErrors()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "",
            Password = "123",
            FullName = "",
            Role = UserRole.User
        };

        var failures = new List<ValidationFailure>
        {
            new("Email", "Email is required."),
            new("Password", "Password must be at least 6 characters long.")
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Email is required.");
        result.Errors.Should().Contain("Password must be at least 6 characters long.");
    }

    [Test]
    public async Task CreateUserAsync_EmailAlreadyExists_ReturnsConflict()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "existing@kostfinder.com",
            Password = "Password123",
            FullName = "Existing User",
            Role = UserRole.User
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByEmailAsync("existing@kostfinder.com"))
            .ReturnsAsync(new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = "existing@kostfinder.com",
                FullName = "Existing User"
            });

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("A user with this email already exists.");
    }

    [Test]
    public async Task CreateUserAsync_RoleDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "newuser@kostfinder.com",
            Password = "Password123",
            FullName = "New User",
            Role = UserRole.KostOwner
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByEmailAsync("newuser@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.KostOwner)))
            .ReturnsAsync(false);

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("Role 'KostOwner' does not exist.");
    }

    [Test]
    public async Task CreateUserAsync_IdentityCreateFails_ReturnsFailureWithIdentityErrors()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "newuser@kostfinder.com",
            Password = "Password123",
            FullName = "New User",
            Role = UserRole.User
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByEmailAsync("newuser@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.User)))
            .ReturnsAsync(true);

        var identityErrors = new[]
        {
            new IdentityError
                { Code = "PasswordRequiresDigit", Description = "Passwords must have at least one digit." }
        };

        _userManagerMock.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Failed(identityErrors));

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Passwords must have at least one digit.");
    }

    [Test]
    public async Task CreateUserAsync_AddToRoleFails_RollsBackUserAndReturnsFailure()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "newuser@kostfinder.com",
            Password = "Password123",
            FullName = "New User",
            Role = UserRole.HumanResources
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByEmailAsync("newuser@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.HumanResources)))
            .ReturnsAsync(true);

        _userManagerMock.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        var roleError = new IdentityError { Code = "RoleError", Description = "Failed to assign role." };
        _userManagerMock.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), nameof(UserRole.HumanResources)))
            .ReturnsAsync(IdentityResult.Failed(roleError));

        _userManagerMock.Setup(m => m.DeleteAsync(It.IsAny<ApplicationUser>()))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Failed to assign role.");
        _userManagerMock.Verify(m => m.DeleteAsync(It.IsAny<ApplicationUser>()), Times.Once);
    }

    [Test]
    public async Task CreateUserAsync_ValidRequest_CreatesUserAndReturnsSuccess()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "newadmin@kostfinder.com",
            Password = "AdminPassword123",
            FullName = "New Admin",
            Role = UserRole.Admin
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByEmailAsync("newadmin@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.Admin)))
            .ReturnsAsync(true);

        _userManagerMock.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), nameof(UserRole.Admin)))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be("newadmin@kostfinder.com");
        result.Data.FullName.Should().Be("New Admin");
        result.Data.Role.Should().Be(UserRole.Admin);
        result.Data.Id.Should().NotBeEmpty();
    }

    [Test]
    public async Task GetAllUsersAsync_UsersExist_ReturnsSuccessWithMappedUserList()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var query = new UserFilterQueryDto(PageNumber: 1, PageSize: 10);

        var users = new List<User>
        {
            new()
            {
                Id = userId1,
                Email = "admin@kostfinder.com",
                FullName = "Admin User",
                Role = UserRole.Admin,
                CreatedAt = now
            },
            new()
            {
                Id = userId2,
                Email = "user@kostfinder.com",
                FullName = "Regular User",
                Role = UserRole.User,
                CreatedAt = now.AddMinutes(-5)
            }
        };

        var pagedUsers = new PagedResult<User>
        {
            Items = users,
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 2
        };

        _userRepositoryMock.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagedUsers);

        // Act
        var result = await _userService.GetAllUsersAsync(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Items.Should().HaveCount(2);
        result.Data.TotalCount.Should().Be(2);
        result.Data.PageNumber.Should().Be(1);
        result.Data.Items[0].Id.Should().Be(userId1);
        result.Data.Items[0].Email.Should().Be("admin@kostfinder.com");
        result.Data.Items[0].FullName.Should().Be("Admin User");
        result.Data.Items[0].Role.Should().Be(UserRole.Admin);
        result.Data.Items[1].Id.Should().Be(userId2);
        result.Data.Items[1].Email.Should().Be("user@kostfinder.com");
        result.Data.Items[1].FullName.Should().Be("Regular User");
        result.Data.Items[1].Role.Should().Be(UserRole.User);
    }

    [Test]
    public async Task GetAllUsersAsync_NoUsers_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        var query = new UserFilterQueryDto();
        var emptyPaged = new PagedResult<User>
        {
            Items = [],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 0
        };

        _userRepositoryMock.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyPaged);

        // Act
        var result = await _userService.GetAllUsersAsync(query);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Items.Should().BeEmpty();
        result.Data.TotalCount.Should().Be(0);
    }

    [Test]
    public async Task GetAllUsersAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        var query = new UserFilterQueryDto();
        using var cts = new CancellationTokenSource();
        var emptyPaged = new PagedResult<User>
        {
            Items = [],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 0
        };

        _userRepositoryMock.Setup(r => r.GetAllAsync(query, cts.Token))
            .ReturnsAsync(emptyPaged);

        // Act
        await _userService.GetAllUsersAsync(query, cts.Token);

        // Assert
        _userRepositoryMock.Verify(r => r.GetAllAsync(query, cts.Token), Times.Once);
    }

    [Test]
    public void GetAllUsersAsync_RepositoryThrows_ExceptionPropagates()
    {
        // Arrange
        var query = new UserFilterQueryDto();
        _userRepositoryMock.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("DB error"));

        // Act
        Func<Task> act = () => _userService.GetAllUsersAsync(query);

        // Assert
        act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("DB error");
    }

    [Test]
    public async Task GetUserSummaryAsync_SummaryExists_ReturnsSuccessWithSummary()
    {
        // Arrange
        var summary = new UserSummaryDto(12, 6, 4, 1, 1);

        _userRepositoryMock.Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);

        // Act
        var result = await _userService.GetUserSummaryAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEquivalentTo(summary);
    }

    [Test]
    public async Task GetUserSummaryAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var summary = new UserSummaryDto(0, 0, 0, 0, 0);
        _userRepositoryMock.Setup(r => r.GetSummaryAsync(cts.Token))
            .ReturnsAsync(summary);

        // Act
        await _userService.GetUserSummaryAsync(cts.Token);

        // Assert
        _userRepositoryMock.Verify(r => r.GetSummaryAsync(cts.Token), Times.Once);
    }

    [Test]
    public void GetUserSummaryAsync_RepositoryThrows_ExceptionPropagates()
    {
        // Arrange
        _userRepositoryMock.Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("DB error"));

        // Act
        Func<Task> act = () => _userService.GetUserSummaryAsync();

        // Assert
        act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("DB error");
    }

    [Test]
    public async Task CreateUserAsync_EmailBelongsToSoftDeletedUser_ReturnsConflict()
    {
        // Arrange
        var request = new CreateUserRequestDto
        {
            Email = "deleted@kostfinder.com",
            Password = "Password123",
            FullName = "Deleted User",
            Role = UserRole.User
        };

        _validatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByEmailAsync("deleted@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _userRepositoryMock.Setup(r => r.ExistsByEmailAsync("deleted@kostfinder.com", true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("A user with this email already exists.");
        _userManagerMock.Verify(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task DeleteUserAsync_EmptyId_ReturnsValidationFailure()
    {
        // Act
        var result = await _userService.DeleteUserAsync(Guid.Empty);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("User ID is required.");
    }

    [Test]
    public async Task DeleteUserAsync_UnauthenticatedUser_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserServiceMock.Setup(c => c.IsAuthenticated).Returns(false);
        _currentUserServiceMock.Setup(c => c.UserId).Returns((Guid?)null);

        // Act
        var result = await _userService.DeleteUserAsync(Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
    }

    [Test]
    public async Task DeleteUserAsync_SelfDeletion_ReturnsValidationFailure()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        _currentUserServiceMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);

        // Act
        var result = await _userService.DeleteUserAsync(adminId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Be("You cannot delete your own account.");
        _userManagerMock.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task DeleteUserAsync_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();
        _currentUserServiceMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);
        _userManagerMock.Setup(m => m.FindByIdAsync(targetUserId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _userService.DeleteUserAsync(targetUserId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
    }

    [Test]
    public async Task DeleteUserAsync_UserAlreadySoftDeleted_ReturnsNotFound()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();
        _currentUserServiceMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);
        _userManagerMock.Setup(m => m.FindByIdAsync(targetUserId.ToString()))
            .ReturnsAsync(new ApplicationUser
            {
                Id = targetUserId,
                Email = "deleted@kostfinder.com",
                FullName = "Deleted User",
                IsDeleted = true,
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            });

        // Act
        var result = await _userService.DeleteUserAsync(targetUserId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        _userManagerMock.Verify(m => m.UpdateAsync(It.IsAny<ApplicationUser>()), Times.Never);
    }

    [Test]
    public async Task DeleteUserAsync_IdentityUpdateFails_ReturnsValidationFailure()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();
        var targetUser = new ApplicationUser
        {
            Id = targetUserId,
            Email = "user@kostfinder.com",
            FullName = "Target User"
        };

        _currentUserServiceMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);
        _userManagerMock.Setup(m => m.FindByIdAsync(targetUserId.ToString()))
            .ReturnsAsync(targetUser);
        _userManagerMock.Setup(m => m.UpdateAsync(targetUser))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Concurrency failure." }));

        // Act
        var result = await _userService.DeleteUserAsync(targetUserId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Concurrency failure.");
        _refreshTokenRepositoryMock.Verify(
            r => r.RevokeAllByUserIdAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Test]
    public async Task DeleteUserAsync_ValidUser_SoftDeletesUserAndRevokesRefreshTokens()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();
        var originalStamp = "original-stamp";
        var targetUser = new ApplicationUser
        {
            Id = targetUserId,
            Email = "user@kostfinder.com",
            FullName = "Target User",
            SecurityStamp = originalStamp
        };

        _currentUserServiceMock.Setup(c => c.IsAuthenticated).Returns(true);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);
        _userManagerMock.Setup(m => m.FindByIdAsync(targetUserId.ToString()))
            .ReturnsAsync(targetUser);
        _userManagerMock.Setup(m => m.UpdateAsync(targetUser))
            .ReturnsAsync(IdentityResult.Success);

        using var cts = new CancellationTokenSource();

        // Act
        var result = await _userService.DeleteUserAsync(targetUserId, cts.Token);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        targetUser.IsDeleted.Should().BeTrue();
        targetUser.DeletedAt.Should().NotBeNull();
        targetUser.UpdatedAt.Should().NotBeNull();
        targetUser.SecurityStamp.Should().NotBe(originalStamp);

        _userManagerMock.Verify(m => m.UpdateAsync(targetUser), Times.Once);
        _refreshTokenRepositoryMock.Verify(
            r => r.RevokeAllByUserIdAsync(targetUserId, It.IsAny<DateTime>(), cts.Token),
            Times.Once
        );
    }
}