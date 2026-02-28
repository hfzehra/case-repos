namespace Auth.Application.DTOs;

/// <summary>
/// DTO for user registration request.
/// </summary>
public record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber = null
);

/// <summary>
/// DTO for user login request.
/// </summary>
public record LoginRequest(
    string Email,
    string Password
);

/// <summary>
/// DTO for token refresh request.
/// </summary>
public record RefreshTokenRequest(
    string AccessToken,
    string RefreshToken
);

/// <summary>
/// DTO for authentication response containing tokens.
/// </summary>
public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

/// <summary>
/// DTO for user information.
/// </summary>
public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    IEnumerable<string> Roles
);

/// <summary>
/// DTO for role assignment.
/// </summary>
public record AssignRoleRequest(
    Guid UserId,
    string RoleName
);
