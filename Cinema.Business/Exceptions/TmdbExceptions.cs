namespace Cinema.Business.Exceptions
{
    public class TmdbUnavailableException(string reason) : Exception("TMDB is unavailable. Try again later.")
    {
        public string Reason { get; } = reason;
    }

    public class TmdbNotFoundException() : Exception("Movie was not found in TMDB.")
    {
    }
}
