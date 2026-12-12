using Cinema.DataAccess.Repositories;
using Cinema.Domain.Entities;

namespace Cinema.Business.Services
{
    public class MovieSuggestionService(IMovieSuggestionRepository _suggestionRepository)
    {
        public Task<List<MovieSuggestion>> GetAllAsync() => _suggestionRepository.GetAllAsync();

        public Task<List<MovieSuggestion>> GetByUserAsync(int userId) => _suggestionRepository.GetByUserAsync(userId);

        public Task<MovieSuggestion> GetByIdAsync(int id) => _suggestionRepository.GetByIdAsync(id);

        public async Task AddAsync(MovieSuggestion suggestion)
        {
            _suggestionRepository.Add(suggestion);
            await _suggestionRepository.SaveChangesAsync();
        }

        public async Task DecideAsync(MovieSuggestion suggestion, SuggestionStatus status)
        {
            suggestion.Status = status;
            suggestion.DecidedAt = DateTime.UtcNow;
            await _suggestionRepository.SaveChangesAsync();
        }
    }
}
