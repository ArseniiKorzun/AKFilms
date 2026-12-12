using Cinema.Business.Dtos;
using Cinema.DataAccess.Repositories;
using Cinema.Domain.Entities;

namespace Cinema.Business.Services
{
    public class MovieImportService(TmdbClient _tmdbClient, IMovieRepository _movieRepository)
    {
        public Task<List<TmdbSearchResultDto>> SearchAsync(string query) => _tmdbClient.SearchAsync(query);

        public async Task<(Movie Movie, bool Created)> ImportAsync(int tmdbId)
        {
            var existing = await _movieRepository.GetByTmdbIdAsync(tmdbId);
            if (existing != null)
                return (existing, false);

            var d = await _tmdbClient.GetDetailsAsync(tmdbId);
            var movie = new Movie
            {
                TmdbId = tmdbId,
                Title = Cut(d.Title ?? "Untitled", 100),
                Description = Cut(d.Description, 1000),
                Director = Cut(d.Director ?? "Unknown", 100),
                Runtime = d.Runtime,
                ReleaseYear = d.Year,
                PosterUrl = d.PosterUrl,
                Genre = Cut(d.Genre, 50),
                Country = Cut(d.Country, 50),
                IsPublished = false,
            };
            _movieRepository.Add(movie);
            await _movieRepository.SaveChangesAsync();
            return (movie, true);
        }

        private static string Cut(string value, int max) =>
            value == null || value.Length <= max ? value : value[..max];
    }
}
