using Database.Entities;

namespace Middleware.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
