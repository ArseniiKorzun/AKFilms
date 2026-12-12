using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Cinema.Business.Dtos;
using Cinema.Business.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Cinema.Business.Services
{
    public class TmdbClient(HttpClient _http, IConfiguration _configuration, ILogger<TmdbClient> _logger)
    {
        private const string PosterBaseUrl = "https://image.tmdb.org/t/p/w500";

        public async Task<List<TmdbSearchResultDto>> SearchAsync(string query)
        {
            var response = await GetAsync<TmdbSearchResponse>($"search/movie?query={Uri.EscapeDataString(query)}&include_adult=false");
            return response.Results
                .Select(r => new TmdbSearchResultDto(r.Id, r.Title, ParseYear(r.ReleaseDate), r.Overview, PosterUrl(r.PosterPath)))
                .ToList();
        }

        public async Task<TmdbMovieDto> GetDetailsAsync(int tmdbId)
        {
            var d = await GetAsync<TmdbMovieItem>($"movie/{tmdbId}?append_to_response=credits");
            return new TmdbMovieDto(
                d.Id,
                d.Title,
                d.Overview,
                ParseYear(d.ReleaseDate),
                d.Runtime ?? 0,
                PosterUrl(d.PosterPath),
                d.Genres.FirstOrDefault()?.Name,
                d.ProductionCountries.FirstOrDefault()?.Name,
                d.Credits?.Crew.FirstOrDefault(c => c.Job == "Director")?.Name);
        }

        private async Task<T> GetAsync<T>(string path)
        {
            var token = _configuration["Tmdb:ReadAccessToken"];
            if (string.IsNullOrWhiteSpace(token))
                throw Unavailable("Tmdb:ReadAccessToken is not configured.");

            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            try
            {
                using var response = await _http.SendAsync(request);
                if (response.StatusCode == HttpStatusCode.NotFound)
                    throw new TmdbNotFoundException();
                if (!response.IsSuccessStatusCode)
                    throw Unavailable($"TMDB responded with {(int)response.StatusCode} {response.StatusCode}.");

                return await response.Content.ReadFromJsonAsync<T>() ?? throw Unavailable("TMDB returned an empty body.");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw Unavailable($"TMDB request failed: {ex.Message}");
            }
        }

        private TmdbUnavailableException Unavailable(string reason)
        {
            _logger.LogError("TMDB request failed: {Reason}", reason);
            return new TmdbUnavailableException(reason);
        }

        private static int ParseYear(string releaseDate) =>
            !string.IsNullOrEmpty(releaseDate) && releaseDate.Length >= 4 && int.TryParse(releaseDate[..4], out var year) ? year : 0;

        private static string PosterUrl(string posterPath) =>
            string.IsNullOrEmpty(posterPath) ? null : PosterBaseUrl + posterPath;

        private sealed class TmdbSearchResponse
        {
            [JsonPropertyName("results")]
            public List<TmdbMovieItem> Results { get; set; } = [];
        }

        private sealed class TmdbMovieItem
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("title")]
            public string Title { get; set; }

            [JsonPropertyName("overview")]
            public string Overview { get; set; }

            [JsonPropertyName("release_date")]
            public string ReleaseDate { get; set; }

            [JsonPropertyName("poster_path")]
            public string PosterPath { get; set; }

            [JsonPropertyName("runtime")]
            public int? Runtime { get; set; }

            [JsonPropertyName("genres")]
            public List<TmdbNamedItem> Genres { get; set; } = [];

            [JsonPropertyName("production_countries")]
            public List<TmdbNamedItem> ProductionCountries { get; set; } = [];

            [JsonPropertyName("credits")]
            public TmdbCredits Credits { get; set; }
        }

        private sealed class TmdbNamedItem
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }
        }

        private sealed class TmdbCredits
        {
            [JsonPropertyName("crew")]
            public List<TmdbCrewMember> Crew { get; set; } = [];
        }

        private sealed class TmdbCrewMember
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonPropertyName("job")]
            public string Job { get; set; }
        }
    }
}
