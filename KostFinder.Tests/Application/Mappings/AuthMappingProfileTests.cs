using AutoMapper;
using FluentAssertions;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Mappings;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Tests.Application.Mappings;

[TestFixture]
public class AuthMappingProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<AuthMappingProfile>());
        _mapper = configuration.CreateMapper();
    }

    [Test]
    public void AuthMappingProfile_UserWithRole_MapsRoleNameIntoRoles()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "user@kostfinder.com",
            FullName = "Budi Santoso",
            Role = UserRole.KostOwner
        };

        // Act
        var result = _mapper.Map<AuthUserDto>(user);

        // Assert
        result.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
        result.FullName.Should().Be(user.FullName);
        result.Roles.Should().Equal(nameof(UserRole.KostOwner));
    }
}
