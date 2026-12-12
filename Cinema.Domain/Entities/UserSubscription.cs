using System.ComponentModel.DataAnnotations;

namespace Cinema.Domain.Entities
{
    // Одна запис на користувача: тут зберігається поточна підписка, тож активна лише одна.
    public class UserSubscription
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public int PlanId { get; set; }

        public TariffPlan Plan { get; set; }

        public DateTime StartsAt { get; set; }

        public DateTime EndsAt { get; set; }
    }
}
