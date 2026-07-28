namespace Middleware.DTOs;

public record UserResponseDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string Email,
    string Role,
    DateTime CreatedAt
);