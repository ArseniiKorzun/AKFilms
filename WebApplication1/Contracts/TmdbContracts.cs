namespace WebApplication1.Contracts
{
    public class ImportTmdbMovieRequest
    {
        public int TmdbId { get; set; }
    }

    public record TmdbSearchResultResponse(int TmdbId, string Title, int Year, string Description, string PosterUrl);
}
