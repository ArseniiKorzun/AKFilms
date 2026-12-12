using System.ComponentModel.DataAnnotations;

namespace Cinema.Domain.Entities
{
    // Ідентифікатори оброблених подій Stripe. Первинний ключ не дає обробити одну подію двічі.
    public class ProcessedStripeEvent
    {
        [Key]
        [MaxLength(255)]
        public string Id { get; set; }

        public DateTime ProcessedAt { get; set; }
    }
}
