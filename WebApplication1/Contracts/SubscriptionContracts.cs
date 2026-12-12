namespace WebApplication1.Contracts
{
    public class SubscribeRequest
    {
        public int PlanId { get; set; }
    }

    public class TariffPlanResponse
    {
        public int Id { get; set; }
        public string Tier { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
    }

    public class SubscriptionStatusResponse
    {
        public string Tier { get; set; }
        public bool IsActive { get; set; }
        public DateTime? StartsAt { get; set; }
        public DateTime? EndsAt { get; set; }
        public int DaysLeft { get; set; }
    }
}
