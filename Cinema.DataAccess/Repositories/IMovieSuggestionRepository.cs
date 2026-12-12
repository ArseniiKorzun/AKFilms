using Cinema.Domain.Entities;

namespace Cinema.DataAccess.Repositories
{
    public interface IMovieSuggestionRepository
    {
        Task<List<MovieSuggestion>> GetAllAsync();
        Task<List<MovieSuggestion>> GetByUserAsync(int userId);
        Task<MovieSuggestion> GetByIdAsync(int id);
        void Add(MovieSuggestion suggestion);
        Task SaveChangesAsync();
    }
}
