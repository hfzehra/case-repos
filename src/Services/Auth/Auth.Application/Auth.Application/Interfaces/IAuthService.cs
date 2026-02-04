using Auth.Application.DTOs;
using Common.Models;

namespace Auth.Application.Interfaces;

/// <summary>
/// Interface for authentication service.
/// Follows Single Responsibility Principle (SRP) - handles only authentication operations.
/// </summary>
public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> RevokeTokenAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> AssignRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken = default);
}
