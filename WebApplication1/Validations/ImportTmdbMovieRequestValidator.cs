using FluentValidation;
using WebApplication1.Contracts;

namespace WebApplication1.Validations
{
    public class ImportTmdbMovieRequestValidator : AbstractValidator<ImportTmdbMovieRequest>
    {
        public ImportTmdbMovieRequestValidator()
        {
            RuleFor(x => x.TmdbId)
                .GreaterThan(0).WithMessage("TMDB id must be a positive number.");
        }
    }
}
