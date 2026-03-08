using FluentValidation;
using GymManagementSystem.Models;

namespace GymManagementSystem.Validation
{
    public class MembershipPlanValidation : AbstractValidator<MembershipPlanModel>
    {
        public MembershipPlanValidation()
        {
            RuleFor(m => m.DurationOfMonths)
                .GreaterThan(0).WithMessage("Duration of month must be greater than 0");

            RuleFor(m => m.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.")
                .LessThanOrEqualTo(10000).WithMessage("Price must not exceed 10,000.");

            RuleFor(m => m.IncludePersonalTrainer)
               .Must((model, includePersonalTrainer) => !includePersonalTrainer || model.IncludeUlimitedEquipment)
               .WithMessage("If Personal Trainer is included, Unlimited Equipment must also be included.");
        }
    }
}
