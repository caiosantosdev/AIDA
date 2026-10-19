using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace CardGenerator.Infrastructure.Services;

public class JwtTokenService : ITokenService
{
    private readonly string _jwtSecret;
    private readonly TimeProvider _timeProvider;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly SigningCredentials _signingCredentials;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public JwtTokenService(string jwtSecret, TimeProvider? timeProvider = null)
    {
        if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.Length < 32)
        {
            throw new InvalidOperationException("Auth__JwtSecret configuration is missing or fewer than 32 characters.");
        }

        _jwtSecret = jwtSecret;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        _signingCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);
        _tokenHandler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };
    }

    public GeneratedTokens GenerateTokens(User user)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var accessExpiresAt = now.AddMinutes(15);
        var refreshExpiresAt = now.AddDays(7);

        var accessJti = Guid.NewGuid();
        var refreshJti = Guid.NewGuid();

        var accessClaims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, accessJti.ToString()),
            new Claim("token_use", TokenUse.Access)
        };
        var accessToken = CreateJwtToken(accessClaims, now, accessExpiresAt);

        var refreshClaims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, refreshJti.ToString()),
            new Claim("token_use", TokenUse.Refresh)
        };
        var refreshToken = CreateJwtToken(refreshClaims, now, refreshExpiresAt);

        var refreshTokenHash = HashToken(refreshToken);

        return new GeneratedTokens(
            AccessToken: accessToken,
            RefreshToken: refreshToken,
            RefreshTokenJti: refreshJti,
            RefreshTokenHash: refreshTokenHash,
            CreatedAt: now,
            RefreshTokenExpiresAt: refreshExpiresAt
        );
    }

    public ValidatedToken? ValidateToken(string token, string expectedTokenUse, bool validateLifetime = true)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signingKey,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = validateLifetime,
            ClockSkew = TimeSpan.Zero,
            LifetimeValidator = validateLifetime
                ? (notBefore, expires, _, _) =>
                {
                    var now = _timeProvider.GetUtcNow().UtcDateTime;
                    if (notBefore.HasValue && notBefore.Value > now) return false;
                    if (expires.HasValue && expires.Value <= now) return false;
                    return true;
                }
                : null
        };

        try
        {
            var principal = _tokenHandler.ValidateToken(token, validationParameters, out _);

            var tokenUse = principal.FindFirst("token_use")?.Value;
            if (tokenUse != expectedTokenUse)
                return null;

            var subClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value 
                        ?? principal.FindFirst("sub")?.Value 
                        ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(subClaim, out var userId))
                return null;

            var email = principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value 
                     ?? principal.FindFirst("email")?.Value 
                     ?? principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var jtiClaim = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value 
                        ?? principal.FindFirst("jti")?.Value;
            if (!Guid.TryParse(jtiClaim, out var jti))
                return null;

            return new ValidatedToken(userId, email, jti, tokenUse);
        }
        catch
        {
            return null;
        }
    }

    public string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private string CreateJwtToken(IEnumerable<Claim> claims, DateTime notBefore, DateTime expiresAt)
    {
        var jwt = new JwtSecurityToken(
            claims: claims,
            notBefore: notBefore,
            expires: expiresAt,
            signingCredentials: _signingCredentials
        );
        return _tokenHandler.WriteToken(jwt);
    }
}
