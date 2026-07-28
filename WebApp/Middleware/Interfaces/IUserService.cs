using Middleware.DTOs;

namespace Middleware.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default);
    Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<LoginResponseDto?> AuthenticateAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);
}