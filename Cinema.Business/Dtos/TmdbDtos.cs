namespace Cinema.Business.Dtos
{
    public record TmdbSearchResultDto(int TmdbId, string Title, int Year, string Description, string PosterUrl);

    public record TmdbMovieDto(int TmdbId, string Title, string Description, int Year, int Runtime, string PosterUrl, string Genre, string Country, string Director);
}
