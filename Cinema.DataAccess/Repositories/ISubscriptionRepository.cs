using Cinema.Domain.Entities;

namespace Cinema.DataAccess.Repositories
{
    public interface ISubscriptionRepository
    {
        Task<UserSubscription> GetByUserIdAsync(int userId);
        void Add(UserSubscription subscription);
        Task SaveChangesAsync();
    }
}
