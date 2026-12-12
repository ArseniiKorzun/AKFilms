using Cinema.Domain.Entities;

namespace Cinema.Business.Exceptions
{
    public class PlanNotFoundException(int planId) : Exception($"Tariff plan {planId} was not found.")
    {
        public int PlanId { get; } = planId;
    }

    public class PlanNotPurchasableException(string planName) : Exception($"Tariff plan '{planName}' cannot be purchased.")
    {
    }

    public class SubscriptionRequiredException(SubscriptionTier required) : Exception($"A {required} subscription is required to watch this movie.")
    {
        public SubscriptionTier Required { get; } = required;
    }

    public class SubscriptionConflictException() : Exception("The subscription was changed at the same time. Try again.")
    {
    }
}
