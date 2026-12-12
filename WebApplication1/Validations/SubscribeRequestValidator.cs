using FluentValidation;
using WebApplication1.Contracts;

namespace WebApplication1.Validations
{
    public class SubscribeRequestValidator : AbstractValidator<SubscribeRequest>
    {
        public SubscribeRequestValidator()
        {
            RuleFor(x => x.PlanId)
                .GreaterThan(0).WithMessage("Plan id must be a positive number.");
        }
    }
}
