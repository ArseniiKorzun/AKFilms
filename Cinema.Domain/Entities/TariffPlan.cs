using System.ComponentModel.DataAnnotations;

namespace Cinema.Domain.Entities
{
    public class TariffPlan
    {
        [Key]
        public int Id { get; set; }

        public SubscriptionTier Tier { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public decimal Price { get; set; }

        // 0 для безкоштовного тарифу, який не оформлюється як підписка.
        public int DurationDays { get; set; }
    }
}
