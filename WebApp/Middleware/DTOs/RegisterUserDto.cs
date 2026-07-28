namespace Middleware.DTOs;

public record RegisterUserDto(
    Guid TenantId,
    string Name,
    string Email,
    string Password,
    string? Role = "User"
);