using Microsoft.EntityFrameworkCore;
using Cinema.DataAccess.Context;
using Cinema.Domain.Entities;

namespace Cinema.DataAccess.Repositories
{
    public class MovieSuggestionRepository : IMovieSuggestionRepository
    {
        private readonly AppDbContext _context;

        public MovieSuggestionRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<MovieSuggestion>> GetAllAsync() =>
            _context.MovieSuggestions.Include(s => s.User).OrderByDescending(s => s.CreatedAt).ToListAsync();

        public Task<List<MovieSuggestion>> GetByUserAsync(int userId) =>
            _context.MovieSuggestions.Include(s => s.User).Where(s => s.UserId == userId).OrderByDescending(s => s.CreatedAt).ToListAsync();

        public Task<MovieSuggestion> GetByIdAsync(int id) =>
            _context.MovieSuggestions.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);

        public void Add(MovieSuggestion suggestion) => _context.MovieSuggestions.Add(suggestion);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
