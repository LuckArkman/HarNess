using Middleware.DTOs;

namespace Middleware.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default);
    Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);
}