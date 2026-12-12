using FluentValidation;
using WebApplication1.Contracts;

namespace WebApplication1.Validations
{
    public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
    {
        public UpdateProfileRequestValidator()
        {
            RuleFor(x => x.DisplayName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Display name is required.")
                .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Display name cannot contain only spaces.")
                .Must(name => name.Trim().Length >= 3 && name.Trim().Length <= 30)
                .WithMessage("Display name must be from 3 to 30 characters.");

            RuleFor(x => x.FirstName)
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

            RuleFor(x => x.LastName)
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\+?[0-9]{7,15}$")
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
                .WithMessage("Phone number must contain 7 to 15 digits and may start with +.");

            RuleFor(x => x.City)
                .MaximumLength(60).WithMessage("City cannot exceed 60 characters.");

            RuleFor(x => x.FavoriteGenre)
                .MaximumLength(50).WithMessage("Favorite genre cannot exceed 50 characters.");
        }
    }
}
