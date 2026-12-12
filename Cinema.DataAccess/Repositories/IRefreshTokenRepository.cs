using Cinema.Domain.Entities;

namespace Cinema.DataAccess.Repositories
{
    public interface IRefreshTokenRepository
    {
        void Add(RefreshToken token);
        Task<RefreshToken> FindByHashAsync(string tokenHash);
        Task<bool> TryRevokeAsync(int id, DateTime revokedAt, string replacedByTokenHash);
        Task RevokeSessionAsync(Guid sessionId, DateTime revokedAt);
        Task SaveChangesAsync();
    }
}
