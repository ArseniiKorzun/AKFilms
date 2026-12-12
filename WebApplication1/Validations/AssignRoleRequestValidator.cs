using Cinema.Domain;
using FluentValidation;
using WebApplication1.Contracts;

namespace WebApplication1.Validations
{
    public class AssignRoleRequestValidator : AbstractValidator<AssignRoleRequest>
    {
        public AssignRoleRequestValidator()
        {
            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required.")
                .Must(role => Roles.All.Contains(role))
                .WithMessage("Role must be one of: Admin, Manager, User.");
        }
    }
}
