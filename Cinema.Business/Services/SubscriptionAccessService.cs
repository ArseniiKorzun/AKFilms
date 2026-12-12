using Cinema.DataAccess.Repositories;
using Cinema.Domain.Entities;

namespace Cinema.Business.Services
{
    public class SubscriptionAccessService(ISubscriptionRepository _subscriptionRepository)
    {
        // Незалогінений користувач і користувач без чинної підписки мають рівень Free.
        public async Task<SubscriptionTier> GetEffectiveTierAsync(int? userId)
        {
            if (userId == null)
                return SubscriptionTier.Free;

            var subscription = await _subscriptionRepository.GetByUserIdAsync(userId.Value);
            return subscription != null && subscription.EndsAt > DateTime.UtcNow ? subscription.Plan.Tier : SubscriptionTier.Free;
        }

        public static bool CanView(SubscriptionTier requiredTier, SubscriptionTier userTier) => userTier >= requiredTier;
    }
}
