using System.ComponentModel.DataAnnotations;

namespace Cinema.Domain.Entities
{
    public enum SuggestionStatus
    {
        Pending,
        Accepted,
        Rejected
    }

    public class MovieSuggestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public SuggestionStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DecidedAt { get; set; }
    }
}
