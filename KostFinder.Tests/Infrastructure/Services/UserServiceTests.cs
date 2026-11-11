using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using KostFinder.Application.Common.Result;
using KostFinder.Application.DTOs.Users;
using KostFinder.Domain.Enums;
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

        _userService = new UserService(
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _validatorMock.Object
        );
    }

    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private Mock<RoleManager<IdentityRole<Guid>>> _roleManagerMock = null!;
    private Mock<IValidator<CreateUserRequestDto>> _validatorMock = null!;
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
}