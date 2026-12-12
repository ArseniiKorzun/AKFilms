using System.ComponentModel.DataAnnotations;

namespace Cinema.Domain.Entities
{
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        // Усі токени одного входу (пристрою) мають однаковий SessionId.
        public Guid SessionId { get; set; }

        // Зберігається лише SHA-256 хеш, сам токен є тільки у клієнта.
        [Required]
        [MaxLength(64)]
        public string TokenHash { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        [MaxLength(64)]
        public string ReplacedByTokenHash { get; set; }
    }
}
