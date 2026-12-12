using FluentValidation;
using WebApplication1.Contracts;

namespace WebApplication1.Validations
{
    public class CreateMovieSuggestionRequestValidator : AbstractValidator<CreateMovieSuggestionRequest>
    {
        public CreateMovieSuggestionRequestValidator()
        {
            RuleFor(x => x.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Title is required.")
                .Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("Title cannot contain only spaces.")
                .Must(t => t.Trim().Length >= 2 && t.Trim().Length <= 100)
                .WithMessage("Title must be from 2 to 100 characters.");
        }
    }

    public class UpdateSuggestionStatusRequestValidator : AbstractValidator<UpdateSuggestionStatusRequest>
    {
        public UpdateSuggestionStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .Must(s => s == "Accepted" || s == "Rejected")
                .WithMessage("Status must be Accepted or Rejected.");
        }
    }
}
