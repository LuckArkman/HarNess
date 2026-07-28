namespace WebApp.DTOs;

public record UserResponse(
    Guid Id,
    Guid TenantId,
    string Name,
    string Email,
    string Role,
    DateTime CreatedAt
);