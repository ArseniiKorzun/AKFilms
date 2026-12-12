using Cinema.Domain.Entities;

namespace Cinema.Business.Dtos
{
    public record SubscriptionStatusDto(SubscriptionTier Tier, bool IsActive, DateTime? StartsAt, DateTime? EndsAt, int DaysLeft);

    public static class SubscriptionStatusFactory
    {
        public static SubscriptionStatusDto From(UserSubscription subscription, DateTime now)
        {
            if (subscription == null)
                return new SubscriptionStatusDto(SubscriptionTier.Free, false, null, null, 0);

            if (subscription.EndsAt <= now)
                return new SubscriptionStatusDto(SubscriptionTier.Free, false, subscription.StartsAt, subscription.EndsAt, 0);

            var daysLeft = (int)Math.Ceiling((subscription.EndsAt - now).TotalDays);
            return new SubscriptionStatusDto(subscription.Plan.Tier, true, subscription.StartsAt, subscription.EndsAt, daysLeft);
        }
    }
}
