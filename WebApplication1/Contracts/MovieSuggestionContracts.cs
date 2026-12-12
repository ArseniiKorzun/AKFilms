namespace WebApplication1.Contracts
{
    public class CreateMovieSuggestionRequest
    {
        public string Title { get; set; }
    }

    public class UpdateSuggestionStatusRequest
    {
        public string Status { get; set; }
    }

    public class MovieSuggestionResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DecidedAt { get; set; }
    }
}
