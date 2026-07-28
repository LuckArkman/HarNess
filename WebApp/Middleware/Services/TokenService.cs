using Database.Entities;
using Middleware.Interfaces;

namespace Middleware.Services;

public class TokenService : ITokenService
{
    public string GenerateToken(User user)
    {
        return "mock_token";
    }
}
