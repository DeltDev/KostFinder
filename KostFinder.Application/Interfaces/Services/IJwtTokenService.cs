namespace KostFinder.Application.Interfaces.Services;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email, string fullName, IEnumerable<string> roles);
    string GenerateRefreshToken();
}

