using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KostFinder.Application.Common.Result;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Auth;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace KostFinder.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IOptions<JwtOptions> jwtOptions
) : IAuthService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager = roleManager;

    public async Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null) return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.");

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid) return ServiceResult<LoginResponseDto>.Failure("Invalid email or password.");

        var roles = await userManager.GetRolesAsync(user);
        var token = GenerateJwtToken(user, roles);

        var response = new LoginResponseDto
        {
            AccessToken = token,
            ExpiresIn = (int)TimeSpan.FromMinutes(_jwtOptions.ExpiryInMinutes).TotalSeconds,
            User = new AuthUserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Roles = roles
            }
        };

        return ServiceResult<LoginResponseDto>.Success(response, "Login successful.");
    }

    public async Task<ServiceResult<AuthUserDto>> GetCurrentUserAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null) return ServiceResult<AuthUserDto>.Failure("User not found.");

        var roles = await userManager.GetRolesAsync(user);

        var authUser = new AuthUserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles
        };

        return ServiceResult<AuthUserDto>.Success(authUser);
    }

    private string GenerateJwtToken(ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName)
        };

        foreach (var role in roles) claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryInMinutes);

        var token = new JwtSecurityToken(
            _jwtOptions.Issuer,
            _jwtOptions.Audience,
            claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}