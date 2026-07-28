using BCrypt.Net;
using Database.Entities;
using Middleware.DTOs;
using Middleware.Interfaces;
using Repositories.Interfaces;

namespace Middleware.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
    {
        // 1. Validação de e-mail duplicado
        bool emailExists = await _unitOfWork.Users.EmailExistsAsync(dto.Email, cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException($"O e-mail '{dto.Email}' já está cadastrado no sistema.");
        }

        // 2. Hashing seguro da senha usando BCrypt
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        // 3. Mapeamento para entidade de domínio com UserProfile associado
        var user = new User
        {
            TenantId = dto.TenantId,
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow,
            Profile = new UserProfile
            {
                Role = dto.Role ?? "User",
                UpdatedAt = DateTime.UtcNow
            }
        };

        // 4. Salvar no banco usando UnitOfWork
        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5. Retornar DTO sanitizado (sem hash de senha)
        return new UserResponseDto(
            user.Id,
            user.TenantId,
            user.Name,
            user.Email,
            user.Profile.Role,
            user.CreatedAt
        );
    }

    public async Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetWithProfileAndTenantAsync(userId, cancellationToken);
        if (user == null) return null;

        return new UserResponseDto(
            user.Id,
            user.TenantId,
            user.Name,
            user.Email,
            user.Profile?.Role ?? "User",
            user.CreatedAt
        );
    }
}