using CardGenerator.Domain.Entities;

namespace CardGenerator.Domain.Interfaces;

public static class TokenUse
{
    public const string Access = "access";
    public const string Refresh = "refresh";
}

public record GeneratedTokens(
    string AccessToken,
    string RefreshToken,
    Guid RefreshTokenJti,
    string RefreshTokenHash,
    DateTime CreatedAt,
    DateTime RefreshTokenExpiresAt
);

public record ValidatedToken(
    Guid UserId,
    string Email,
    Guid Jti,
    string TokenUse
);

public interface ITokenService
{
    GeneratedTokens GenerateTokens(User user);
    ValidatedToken? ValidateToken(string token, string expectedTokenUse, bool validateLifetime = true);
    string HashToken(string token);
}
