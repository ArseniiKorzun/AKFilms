using Cinema.DataAccess.Context;
using Cinema.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DataAccess.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext _context;

        public SubscriptionRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<UserSubscription> GetByUserIdAsync(int userId) =>
            _context.UserSubscriptions.Include(s => s.Plan).FirstOrDefaultAsync(s => s.UserId == userId);

        public void Add(UserSubscription subscription) => _context.UserSubscriptions.Add(subscription);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
