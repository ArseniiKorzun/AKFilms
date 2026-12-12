using Cinema.DataAccess.Context;
using Cinema.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DataAccess.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(RefreshToken token) => _context.RefreshTokens.Add(token);

        public Task<RefreshToken> FindByHashAsync(string tokenHash) =>
            _context.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        // Умовне відкликання: лише якщо токен ще активний. Повертає false, якщо його вже використали,
        // тому два паралельні refresh із одним токеном не можуть обидва отримати нову пару.
        public async Task<bool> TryRevokeAsync(int id, DateTime revokedAt, string replacedByTokenHash) =>
            await _context.RefreshTokens
                .Where(t => t.Id == id && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.RevokedAt, revokedAt)
                    .SetProperty(t => t.ReplacedByTokenHash, replacedByTokenHash)) > 0;

        public Task RevokeSessionAsync(Guid sessionId, DateTime revokedAt) =>
            _context.RefreshTokens
                .Where(t => t.SessionId == sessionId && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, revokedAt));

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
