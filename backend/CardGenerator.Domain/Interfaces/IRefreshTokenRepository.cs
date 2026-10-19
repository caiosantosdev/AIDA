using CardGenerator.Domain.Entities;

namespace CardGenerator.Domain.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
}
