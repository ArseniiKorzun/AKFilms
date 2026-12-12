using FluentValidation;
using WebApplication1.Contracts;

namespace WebApplication1.Validations
{
    public class TokenRequestValidator : AbstractValidator<TokenRequest>
    {
        public TokenRequestValidator()
        {
            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("Login or email is required.")
                .MaximumLength(100).WithMessage("Login or email cannot exceed 100 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MaximumLength(100).WithMessage("Password cannot exceed 100 characters.");
        }
    }
}
