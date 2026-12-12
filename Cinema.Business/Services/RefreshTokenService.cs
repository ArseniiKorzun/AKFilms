using System.Security.Cryptography;
using System.Text;
using Cinema.DataAccess.Repositories;
using Cinema.Domain.Entities;

namespace Cinema.Business.Services
{
    public record IssuedRefreshToken(string Token, DateTime ExpiresAt, Guid SessionId);

    public record RotatedRefreshToken(User User, IssuedRefreshToken Refresh);

    public class RefreshTokenService(IRefreshTokenRepository _refreshTokenRepository, IUserRepository _userRepository)
    {
        private static readonly TimeSpan Lifetime = TimeSpan.FromDays(14);

        // Новий вхід створює нову сесію (пристрій), яка не залежить від інших сесій користувача.
        public Task<IssuedRefreshToken> IssueAsync(User user) => AddAsync(user.Id, Guid.NewGuid(), DateTime.UtcNow);

        // Ротація: старий токен відкликається, видається новий у тій самій сесії.
        // Якщо відкликаний токен подано повторно, вважаємо його викраденим і закриваємо всю сесію.
        public async Task<RotatedRefreshToken> RotateAsync(string token)
        {
            var now = DateTime.UtcNow;
            var stored = await _refreshTokenRepository.FindByHashAsync(Hash(token));
            if (stored == null)
                return null;

            if (stored.RevokedAt != null)
            {
                await _refreshTokenRepository.RevokeSessionAsync(stored.SessionId, now);
                return null;
            }

            if (stored.ExpiresAt <= now)
                return null;

            var user = await _userRepository.FindByIdAsync(stored.UserId);
            if (user == null)
                return null;

            var next = NewToken();
            if (!await _refreshTokenRepository.TryRevokeAsync(stored.Id, now, next.Hash))
            {
                await _refreshTokenRepository.RevokeSessionAsync(stored.SessionId, now);
                return null;
            }

            var refresh = await AddAsync(stored.UserId, stored.SessionId, now, next);
            return new RotatedRefreshToken(user, refresh);
        }

        public async Task<bool> RevokeSessionAsync(string token)
        {
            var stored = await _refreshTokenRepository.FindByHashAsync(Hash(token));
            if (stored == null)
                return false;

            await _refreshTokenRepository.RevokeSessionAsync(stored.SessionId, DateTime.UtcNow);
            return true;
        }

        private async Task<IssuedRefreshToken> AddAsync(int userId, Guid sessionId, DateTime now, (string Token, string Hash)? preset = null)
        {
            var (raw, hash) = preset ?? NewToken();
            var expiresAt = now.Add(Lifetime);
            _refreshTokenRepository.Add(new RefreshToken
            {
                UserId = userId,
                SessionId = sessionId,
                TokenHash = hash,
                CreatedAt = now,
                ExpiresAt = expiresAt,
            });
            await _refreshTokenRepository.SaveChangesAsync();
            return new IssuedRefreshToken(raw, expiresAt, sessionId);
        }

        private static (string Token, string Hash) NewToken()
        {
            var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            return (raw, Hash(raw));
        }

        private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
