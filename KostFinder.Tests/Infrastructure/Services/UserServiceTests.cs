using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.Application.Common.Models;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Common.Transactions;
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
        _updateValidatorMock = new Mock<IValidator<UpdateUserRequestDto>>();
        _updateRoleValidatorMock = new Mock<IValidator<UpdateUserRoleRequestDto>>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _transactionMock = new Mock<ITransaction>();
        _transactionManagerMock = new Mock<ITransactionManager>();
        _transactionManagerMock
            .Setup(manager => manager.BeginAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_transactionMock.Object);

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<UserMappingProfile>());
        _mapper = mapperConfig.CreateMapper();

        _userService = new UserService(
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _validatorMock.Object,
            _updateValidatorMock.Object,
            _updateRoleValidatorMock.Object,
            _currentUserServiceMock.Object,
            _userRepositoryMock.Object,
            _refreshTokenRepositoryMock.Object,
            _transactionManagerMock.Object,
            _mapper
        );
    }

    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private Mock<RoleManager<IdentityRole<Guid>>> _roleManagerMock = null!;
    private Mock<IValidator<CreateUserRequestDto>> _validatorMock = null!;
    private Mock<IValidator<UpdateUserRequestDto>> _updateValidatorMock = null!;
    private Mock<IValidator<UpdateUserRoleRequestDto>> _updateRoleValidatorMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock = null!;
    private Mock<ITransactionManager> _transactionManagerMock = null!;
    private Mock<ITransaction> _transactionMock = null!;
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
    public async Task CreateUserAsync_AddToRoleFails_RollsBackWithoutCommitAndReturnsFailure()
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

        // Act
        var result = await _userService.CreateUserAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Failed to assign role.");

        // The rollback is the transaction's job, so the service must not commit and must not try to undo the
        // user by hand.
        _transactionMock.Verify(
            transaction => transaction.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);
        _userManagerMock.Verify(m => m.DeleteAsync(It.IsAny<ApplicationUser>()), Times.Never);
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
        var token = cts.Token;
        var emptyPaged = new PagedResult<User>
        {
            Items = [],
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 0
        };

        _userRepositoryMock.Setup(r => r.GetAllAsync(query, token))
            .ReturnsAsync(emptyPaged);

        // Act
        await _userService.GetAllUsersAsync(query, token);

        // Assert
        _userRepositoryMock.Verify(r => r.GetAllAsync(query, token), Times.Once);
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
    public async Task GetKostOwnersAsync_OwnersExist_ReturnsSuccessWithMappedOwnerOptions()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var owners = new List<User>
        {
            new()
            {
                Id = ownerId,
                Email = "budi@kostfinder.com",
                FullName = "Budi Owner",
                Role = UserRole.KostOwner,
                CreatedAt = DateTime.UtcNow
            }
        };

        _userRepositoryMock.Setup(r =>
                r.GetAllByRoleAsync(UserRole.KostOwner, "budi", It.IsAny<CancellationToken>()))
            .ReturnsAsync(owners);

        // Act
        var result = await _userService.GetKostOwnersAsync("budi");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().HaveCount(1);
        result.Data![0].Id.Should().Be(ownerId);
        result.Data[0].FullName.Should().Be("Budi Owner");
        result.Data[0].Email.Should().Be("budi@kostfinder.com");
    }

    [Test]
    public async Task GetKostOwnersAsync_NoOwners_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        _userRepositoryMock.Setup(r =>
                r.GetAllByRoleAsync(UserRole.KostOwner, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Act
        var result = await _userService.GetKostOwnersAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEmpty();
    }

    [Test]
    public async Task GetKostOwnersAsync_CancellationTokenProvided_PassesTokenToRepository()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        var token = cts.Token;
        _userRepositoryMock.Setup(r =>
                r.GetAllByRoleAsync(UserRole.KostOwner, null, token))
            .ReturnsAsync([]);

        // Act
        await _userService.GetKostOwnersAsync(null, token);

        // Assert
        _userRepositoryMock.Verify(
            r => r.GetAllByRoleAsync(UserRole.KostOwner, null, token),
            Times.Once);
    }

    [Test]
    public void GetKostOwnersAsync_RepositoryThrows_ExceptionPropagates()
    {
        // Arrange
        _userRepositoryMock.Setup(r =>
                r.GetAllByRoleAsync(UserRole.KostOwner, null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("DB error"));

        // Act
        Func<Task> act = () => _userService.GetKostOwnersAsync();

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
        var token = cts.Token;
        var summary = new UserSummaryDto(0, 0, 0, 0, 0);
        _userRepositoryMock.Setup(r => r.GetSummaryAsync(token))
            .ReturnsAsync(summary);

        // Act
        await _userService.GetUserSummaryAsync(token);

        // Assert
        _userRepositoryMock.Verify(r => r.GetSummaryAsync(token), Times.Once);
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
    public async Task UpdateUserAsync_ValidationFails_ReturnsFailureWithValidationErrors()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "",
            FullName = ""
        };

        var failures = new List<ValidationFailure>
        {
            new("Email", "Email is required."),
            new("FullName", "Full name is required.")
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Email is required.");
        result.Errors.Should().Contain("Full name is required.");
    }

    [Test]
    public async Task UpdateUserAsync_UserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "john@example.com",
            FullName = "John Doe"
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(userId.ToString());
    }

    [Test]
    public async Task UpdateUserAsync_EmailTakenByAnotherUser_ReturnsConflict()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "taken@example.com",
            FullName = "John Doe"
        };

        var existingUser = new ApplicationUser
        {
            Id = userId,
            Email = "current@example.com",
            UserName = "current@example.com",
            FullName = "Old Name"
        };

        var conflictUser = new ApplicationUser
        {
            Id = otherUserId,
            Email = "taken@example.com",
            UserName = "taken@example.com"
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(existingUser);

        _userManagerMock.Setup(m => m.FindByEmailAsync("taken@example.com"))
            .ReturnsAsync(conflictUser);

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("A user with this email already exists.");
    }

    [Test]
    public async Task UpdateUserAsync_EmailUnchangedForSameUser_Succeeds()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "current@example.com",
            FullName = "Updated Name"
        };

        var existingUser = new ApplicationUser
        {
            Id = userId,
            Email = "current@example.com",
            UserName = "current@example.com",
            FullName = "Old Name"
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(existingUser);

        _userManagerMock.Setup(m => m.UpdateAsync(existingUser))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.GetRolesAsync(existingUser))
            .ReturnsAsync(new List<string> { nameof(UserRole.KostOwner) });

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.FullName.Should().Be("Updated Name");
        result.Data.Email.Should().Be("current@example.com");
        result.Data.Role.Should().Be(UserRole.KostOwner);
    }

    [Test]
    public async Task UpdateUserAsync_UpdateUserFails_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "user@kostfinder.com",
            FullName = "John Doe"
        };

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com"
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _userManagerMock.Setup(m => m.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Concurrency error" }));

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Concurrency error");
    }

    [Test]
    public async Task UpdateUserAsync_ValidRequest_UpdatesUserSuccessfullyAndPreservesRole()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "New.Email@kostfinder.com",
            FullName = "Updated John Doe"
        };

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "old.email@kostfinder.com",
            UserName = "old.email@kostfinder.com",
            FullName = "Old John Doe",
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _userManagerMock.Setup(m => m.FindByEmailAsync("new.email@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _userManagerMock.Setup(m => m.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.HumanResources) });

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User updated successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(userId);
        result.Data.Email.Should().Be("new.email@kostfinder.com");
        result.Data.FullName.Should().Be("Updated John Doe");
        result.Data.Role.Should().Be(UserRole.HumanResources);
        result.Data.UpdatedAt.Should().NotBeNull();

        user.Email.Should().Be("new.email@kostfinder.com");
        user.UserName.Should().Be("new.email@kostfinder.com");
        user.FullName.Should().Be("Updated John Doe");
        user.UpdatedAt.Should().NotBeNull();

        _userManagerMock.Verify(m => m.RemoveFromRolesAsync(It.IsAny<ApplicationUser>(), It.IsAny<IEnumerable<string>>()), Times.Never);
        _userManagerMock.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task UpdateUserAsync_EmailBelongsToSoftDeletedUser_ReturnsConflict()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequestDto
        {
            Email = "deleted@kostfinder.com",
            FullName = "Updated Name"
        };

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "active@kostfinder.com",
            UserName = "active@kostfinder.com",
            FullName = "Active User"
        };

        _updateValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _userManagerMock.Setup(m => m.FindByEmailAsync("deleted@kostfinder.com"))
            .ReturnsAsync((ApplicationUser?)null);

        _userRepositoryMock.Setup(r => r.ExistsByEmailAsync("deleted@kostfinder.com", true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateUserAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Conflict);
        result.Message.Should().Be("A user with this email already exists.");
        _userManagerMock.Verify(m => m.UpdateAsync(It.IsAny<ApplicationUser>()), Times.Never);
    }

    [Test]
    public async Task UpdateUserRoleAsync_ValidationFails_ReturnsFailureWithValidationErrors()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto((UserRole)999);

        var failures = new List<ValidationFailure>
        {
            new("Role", "A valid user role must be selected.")
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("A valid user role must be selected.");
    }

    [Test]
    public async Task UpdateUserRoleAsync_UserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.NotFound);
        result.Message.Should().Contain(userId.ToString());
    }

    [Test]
    public async Task UpdateUserRoleAsync_RoleDoesNotExist_ReturnsValidationError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com"
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.KostOwner)))
            .ReturnsAsync(false);

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Message.Should().Contain("Role 'KostOwner' does not exist.");
    }

    [Test]
    public async Task UpdateUserRoleAsync_SelfDemotionAttempt_ReturnsForbidden()
    {
        // Arrange
        var adminId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.User);

        var adminUser = new ApplicationUser
        {
            Id = adminId,
            Email = "admin@kostfinder.com",
            UserName = "admin@kostfinder.com"
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(adminId.ToString()))
            .ReturnsAsync(adminUser);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.User)))
            .ReturnsAsync(true);

        _currentUserServiceMock.Setup(c => c.UserId).Returns(adminId);
        _userManagerMock.Setup(m => m.GetRolesAsync(adminUser))
            .ReturnsAsync(new List<string> { nameof(UserRole.Admin) });

        // Act
        var result = await _userService.UpdateUserRoleAsync(adminId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Forbidden);
        result.Message.Should().Contain("cannot demote their own account");
    }

    [Test]
    public async Task UpdateUserRoleAsync_RemoveRolesFails_ReturnsValidationError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com"
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.KostOwner)))
            .ReturnsAsync(true);

        _currentUserServiceMock.Setup(c => c.UserId).Returns(Guid.NewGuid());
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.User) });

        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Role removal error" }));

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Role removal error");
    }

    [Test]
    public async Task UpdateUserRoleAsync_AddRoleFails_ReturnsValidationError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com"
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.KostOwner)))
            .ReturnsAsync(true);

        _currentUserServiceMock.Setup(c => c.UserId).Returns(Guid.NewGuid());
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.User) });

        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.AddToRoleAsync(user, nameof(UserRole.KostOwner)))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Role addition error" }));

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Role addition error");
    }

    [Test]
    public async Task UpdateUserRoleAsync_UpdateTimestampFails_ReturnsValidationError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com"
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.KostOwner)))
            .ReturnsAsync(true);

        _currentUserServiceMock.Setup(c => c.UserId).Returns(Guid.NewGuid());
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.User) });

        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.AddToRoleAsync(user, nameof(UserRole.KostOwner)))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Concurrency error" }));

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Validation);
        result.Errors.Should().Contain("Concurrency error");
    }

    [Test]
    public async Task UpdateUserRoleAsync_SameRoleAlreadyAssigned_SucceedsWithoutModifyingRoles()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.KostOwner);

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "owner@kostfinder.com",
            UserName = "owner@kostfinder.com",
            FullName = "Kost Owner"
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.KostOwner)))
            .ReturnsAsync(true);

        _currentUserServiceMock.Setup(c => c.UserId).Returns(Guid.NewGuid());
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.KostOwner) });

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Role.Should().Be(UserRole.KostOwner);
        _userManagerMock.Verify(m => m.RemoveFromRolesAsync(It.IsAny<ApplicationUser>(), It.IsAny<IEnumerable<string>>()), Times.Never);
        _userManagerMock.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        _userManagerMock.Verify(m => m.UpdateAsync(It.IsAny<ApplicationUser>()), Times.Never);
    }

    [Test]
    public async Task UpdateUserRoleAsync_ValidRequest_UpdatesRoleAndTimestampSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new UpdateUserRoleRequestDto(UserRole.HumanResources);

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@kostfinder.com",
            UserName = "user@kostfinder.com",
            FullName = "John Doe",
            CreatedAt = DateTime.UtcNow.AddDays(-5)
        };

        _updateRoleValidatorMock.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
            .ReturnsAsync(user);

        _roleManagerMock.Setup(r => r.RoleExistsAsync(nameof(UserRole.HumanResources)))
            .ReturnsAsync(true);

        _currentUserServiceMock.Setup(c => c.UserId).Returns(Guid.NewGuid());
        _userManagerMock.Setup(m => m.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { nameof(UserRole.User) });

        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.AddToRoleAsync(user, nameof(UserRole.HumanResources)))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _userService.UpdateUserRoleAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("User role updated successfully.");
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(userId);
        result.Data.Email.Should().Be("user@kostfinder.com");
        result.Data.FullName.Should().Be("John Doe");
        result.Data.Role.Should().Be(UserRole.HumanResources);
        result.Data.UpdatedAt.Should().NotBeNull();
        user.UpdatedAt.Should().NotBeNull();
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
        const string originalStamp = "original-stamp";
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
        var token = cts.Token;

        // Act
        var result = await _userService.DeleteUserAsync(targetUserId, token);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeTrue();
        targetUser.IsDeleted.Should().BeTrue();
        targetUser.DeletedAt.Should().NotBeNull();
        targetUser.UpdatedAt.Should().NotBeNull();
        targetUser.SecurityStamp.Should().NotBe(originalStamp);

        _userManagerMock.Verify(m => m.UpdateAsync(targetUser), Times.Once);
        _refreshTokenRepositoryMock.Verify(
            r => r.RevokeAllByUserIdAsync(targetUserId, It.IsAny<DateTime>(), token),
            Times.Once
        );
    }
}