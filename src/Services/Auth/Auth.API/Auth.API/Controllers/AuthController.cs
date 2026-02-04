using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Auth.Domain.Enums;
using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth.API.Controllers;

/// <summary>
/// Authentication controller handling user registration, login, and token management.
/// Implements JWT-based authentication with refresh token support.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="request">Registration request containing user details</param>
    /// <returns>Authentication response with JWT tokens</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Registration attempt for email: {Email}", request.Email);
        
        var result = await _authService.RegisterAsync(request, cancellationToken);
        
        if (!result.Success)
        {
            _logger.LogWarning("Registration failed for email: {Email}. Reason: {Message}", request.Email, result.Message);
            return BadRequest(result);
        }

        _logger.LogInformation("User registered successfully: {Email}", request.Email);
        return Ok(result);
    }

    /// <summary>
    /// Authenticates a user and returns JWT tokens.
    /// </summary>
    /// <param name="request">Login request containing credentials</param>
    /// <returns>Authentication response with JWT tokens</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Login attempt for email: {Email}", request.Email);
        
        var result = await _authService.LoginAsync(request, cancellationToken);
        
        if (!result.Success)
        {
            _logger.LogWarning("Login failed for email: {Email}. Reason: {Message}", request.Email, result.Message);
            return Unauthorized(result);
        }

        _logger.LogInformation("User logged in successfully: {Email}", request.Email);
        return Ok(result);
    }

    /// <summary>
    /// Refreshes the access token using a refresh token.
    /// </summary>
    /// <param name="request">Refresh token request</param>
    /// <returns>New authentication response with JWT tokens</returns>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Token refresh attempt");
        
        var result = await _authService.RefreshTokenAsync(request, cancellationToken);
        
        if (!result.Success)
        {
            _logger.LogWarning("Token refresh failed. Reason: {Message}", result.Message);
            return Unauthorized(result);
        }

        _logger.LogInformation("Token refreshed successfully");
        return Ok(result);
    }

    /// <summary>
    /// Revokes the refresh token (logout).
    /// </summary>
    /// <returns>Success response</returns>
    [HttpPost("revoke-token")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevokeToken(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<bool>.FailureResponse("User not found"));
        }

        _logger.LogInformation("Token revocation attempt for user: {UserId}", userId);
        
        var result = await _authService.RevokeTokenAsync(Guid.Parse(userId), cancellationToken);
        
        if (!result.Success)
        {
            _logger.LogWarning("Token revocation failed for user: {UserId}. Reason: {Message}", userId, result.Message);
            return BadRequest(result);
        }

        _logger.LogInformation("Token revoked successfully for user: {UserId}", userId);
        return Ok(result);
    }

    /// <summary>
    /// Gets the current user's profile.
    /// </summary>
    /// <returns>User profile information</returns>
    [HttpGet("profile")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<UserDto>.FailureResponse("User not found"));
        }

        var result = await _authService.GetUserByIdAsync(Guid.Parse(userId), cancellationToken);
        
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Assigns a role to a user. Requires Admin role.
    /// </summary>
    /// <param name="request">Role assignment request</param>
    /// <returns>Success response</returns>
    [HttpPost("assign-role")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Role assignment attempt: {RoleName} to user {UserId}", request.RoleName, request.UserId);
        
        var result = await _authService.AssignRoleAsync(request, cancellationToken);
        
        if (!result.Success)
        {
            _logger.LogWarning("Role assignment failed. Reason: {Message}", result.Message);
            return BadRequest(result);
        }

        _logger.LogInformation("Role {RoleName} assigned successfully to user {UserId}", request.RoleName, request.UserId);
        return Ok(result);
    }
}
