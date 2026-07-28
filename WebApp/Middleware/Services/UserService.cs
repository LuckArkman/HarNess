using BCrypt.Net;
using Microsoft.Extensions.Options;
using Middleware.Configuration;
using Middleware.DTOs;
using Middleware.Interfaces;
using Repositories.Interfaces;

namespace Middleware.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;

    public UserService(
        IUnitOfWork unitOfWork, 
        ITokenService tokenService, 
        IOptions<JwtSettings> jwtSettings)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponseDto?> AuthenticateAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        // 1. Busca usuário pelo e-mail
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email, cancellationToken);
        if (user == null) return null;

        // 2. Carrega perfil e tenant para compor as claims
        var fullUser = await _unitOfWork.Users.GetWithProfileAndTenantAsync(user.Id, cancellationToken);
        if (fullUser == null) return null;

        // 3. Valida a senha enviada contra o Hash gravado no PostgreSQL usando BCrypt
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, fullUser.PasswordHash);
        if (!isPasswordValid) return null;

        // 4. Gera o Token JWT
        string token = _tokenService.GenerateToken(fullUser);

        var userDto = new UserResponseDto(
            fullUser.Id,
            fullUser.TenantId,
            fullUser.Name,
            fullUser.Email,
            fullUser.Profile?.Role ?? "User",
            fullUser.CreatedAt
        );

        return new LoginResponseDto(
            Token: token,
            TokenType: "Bearer",
            ExpiresInSeconds: _jwtSettings.ExpirationInMinutes * 60,
            User: userDto
        );
    }

    public Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new UserResponseDto(Guid.NewGuid(), Guid.NewGuid(), "Mock", "mock@mock.com", "User", DateTime.UtcNow));
    }

    public Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<UserResponseDto?>(null);
    }
}