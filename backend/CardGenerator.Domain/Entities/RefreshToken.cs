using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class RefreshToken : Entity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public Guid? ReplacedById { get; private set; }

    public User? User { get; private set; }

    public RefreshToken(Guid jti, Guid userId, string tokenHash, DateTime createdAt, DateTime expiresAt) : base(jti)
    {
        if (jti == Guid.Empty)
            throw new ValidationException("O identificador do token (JTI) é obrigatório.");

        if (userId == Guid.Empty)
            throw new ValidationException("O identificador do usuário é obrigatório.");

        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ValidationException("O hash do token é obrigatório.");

        if (expiresAt <= createdAt)
            throw new ValidationException("A data de expiração deve ser posterior à data de criação.");

        UserId = userId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
    }

    protected RefreshToken() : base()
    {
    }

    public bool IsActive(DateTime now)
    {
        return RevokedAt == null && now < ExpiresAt;
    }

    public void Revoke(DateTime now, Guid? replacedById = null)
    {
        RevokedAt = now;
        ReplacedById = replacedById;
    }
}

