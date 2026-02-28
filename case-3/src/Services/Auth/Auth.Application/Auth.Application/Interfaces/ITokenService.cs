using Auth.Application.DTOs;
using Auth.Domain.Entities;

namespace Auth.Application.Interfaces;

/// <summary>
/// Interface for JWT token service.
/// Follows Interface Segregation Principle (ISP) - only token-related methods.
/// </summary>
public interface ITokenService
{
    string GenerateAccessToken(ApplicationUser user, IEnumerable<string> roles);
    string GenerateRefreshToken();
    (string userId, string email)? ValidateToken(string token);
    DateTime GetAccessTokenExpiration();
}
