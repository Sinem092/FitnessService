using FluentValidation;
using FitnessService.Models.Requests;

namespace FitnessService.Host.Validators
{
    public class AddSubscriptionValidator : AbstractValidator<AddSubscriptionRequest>
    {
        public AddSubscriptionValidator()
        {
            RuleFor(x => x.ClientId)
                .GreaterThan(0).WithMessage("ClientId must be greater than zero");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("StartDate is required");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("EndDate is required")
                .GreaterThan(x => x.StartDate).WithMessage("EndDate must be after StartDate");

            RuleFor(x => x.PlanType)
                .NotEmpty().WithMessage("PlanType is required")
                .MaximumLength(50).WithMessage("PlanType must not exceed 50 characters");
        }
    }
}
