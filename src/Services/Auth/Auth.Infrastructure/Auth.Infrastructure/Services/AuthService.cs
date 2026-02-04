using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Common.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Auth.Infrastructure.Services;

/// <summary>
/// Authentication service implementation.
/// Handles user registration, login, and token management.
/// Implements IAuthService following Dependency Inversion Principle (DIP).
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;
    private readonly int _refreshTokenExpirationDays;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ITokenService tokenService,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _configuration = configuration;
        _logger = logger;
        _refreshTokenExpirationDays = int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
    }

    /// <summary>
    /// Registers a new user with the provided information.
    /// </summary>
    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return ApiResponse<AuthResponse>.FailureResponse("User with this email already exists");
            }

            // Create new user
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                EmailConfirmed = true // For demo purposes
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return ApiResponse<AuthResponse>.FailureResponse("Failed to create user", errors);
            }

            // Assign default role
            if (!await _roleManager.RoleExistsAsync(Roles.User))
            {
                await _roleManager.CreateAsync(new ApplicationRole { Name = Roles.User, Description = "Default user role" });
            }
            await _userManager.AddToRoleAsync(user, Roles.User);

            // Generate tokens
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Save refresh token
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("User {Email} registered successfully", user.Email);

            var authResponse = new AuthResponse(
                accessToken,
                refreshToken,
                _tokenService.GetAccessTokenExpiration(),
                new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, roles)
            );

            return ApiResponse<AuthResponse>.SuccessResponse(authResponse, "Registration successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during user registration for {Email}", request.Email);
            return ApiResponse<AuthResponse>.FailureResponse("An error occurred during registration");
        }
    }

    /// <summary>
    /// Authenticates a user and returns JWT tokens.
    /// </summary>
    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return ApiResponse<AuthResponse>.FailureResponse("Invalid email or password");
            }

            if (!user.IsActive)
            {
                return ApiResponse<AuthResponse>.FailureResponse("Account is deactivated");
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                return ApiResponse<AuthResponse>.FailureResponse("Invalid email or password");
            }

            // Generate tokens
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Update refresh token
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("User {Email} logged in successfully", user.Email);

            var authResponse = new AuthResponse(
                accessToken,
                refreshToken,
                _tokenService.GetAccessTokenExpiration(),
                new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, roles)
            );

            return ApiResponse<AuthResponse>.SuccessResponse(authResponse, "Login successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for {Email}", request.Email);
            return ApiResponse<AuthResponse>.FailureResponse("An error occurred during login");
        }
    }

    /// <summary>
    /// Refreshes the access token using a valid refresh token.
    /// </summary>
    public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var tokenInfo = _tokenService.ValidateToken(request.AccessToken);
            if (tokenInfo == null)
            {
                return ApiResponse<AuthResponse>.FailureResponse("Invalid access token");
            }

            var user = await _userManager.FindByIdAsync(tokenInfo.Value.userId);
            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return ApiResponse<AuthResponse>.FailureResponse("Invalid or expired refresh token");
            }

            // Generate new tokens
            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = _tokenService.GenerateAccessToken(user, roles);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            // Update refresh token
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Token refreshed for user {Email}", user.Email);

            var authResponse = new AuthResponse(
                newAccessToken,
                newRefreshToken,
                _tokenService.GetAccessTokenExpiration(),
                new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, roles)
            );

            return ApiResponse<AuthResponse>.SuccessResponse(authResponse, "Token refreshed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return ApiResponse<AuthResponse>.FailureResponse("An error occurred during token refresh");
        }
    }

    /// <summary>
    /// Revokes the refresh token for a user (logout).
    /// </summary>
    public async Task<ApiResponse<bool>> RevokeTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<bool>.FailureResponse("User not found");
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Token revoked for user {Email}", user.Email);

            return ApiResponse<bool>.SuccessResponse(true, "Token revoked successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token revocation for user {UserId}", userId);
            return ApiResponse<bool>.FailureResponse("An error occurred during token revocation");
        }
    }

    /// <summary>
    /// Gets user information by ID.
    /// </summary>
    public async Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return ApiResponse<UserDto>.FailureResponse("User not found");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userDto = new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, roles);

            return ApiResponse<UserDto>.SuccessResponse(userDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", userId);
            return ApiResponse<UserDto>.FailureResponse("An error occurred while getting user");
        }
    }

    /// <summary>
    /// Assigns a role to a user (Admin only).
    /// </summary>
    public async Task<ApiResponse<bool>> AssignRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user == null)
            {
                return ApiResponse<bool>.FailureResponse("User not found");
            }

            if (!await _roleManager.RoleExistsAsync(request.RoleName))
            {
                return ApiResponse<bool>.FailureResponse("Role does not exist");
            }

            if (await _userManager.IsInRoleAsync(user, request.RoleName))
            {
                return ApiResponse<bool>.FailureResponse("User already has this role");
            }

            var result = await _userManager.AddToRoleAsync(user, request.RoleName);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return ApiResponse<bool>.FailureResponse("Failed to assign role", errors);
            }

            _logger.LogInformation("Role {RoleName} assigned to user {Email}", request.RoleName, user.Email);

            return ApiResponse<bool>.SuccessResponse(true, "Role assigned successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning role {RoleName} to user {UserId}", request.RoleName, request.UserId);
            return ApiResponse<bool>.FailureResponse("An error occurred while assigning role");
        }
    }
}
