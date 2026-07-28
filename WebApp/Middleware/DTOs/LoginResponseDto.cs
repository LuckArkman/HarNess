namespace Middleware.DTOs;

public record LoginResponseDto(string Token, string TokenType, int ExpiresInSeconds, UserResponseDto User);
