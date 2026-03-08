using FluentValidation;
using GymManagementSystem.Models;

namespace GymManagementSystem.Validation
{
    public class ContactUsValidation:AbstractValidator<ContactUsModel>
    {
        public ContactUsValidation()
        {
            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email address format.");

            RuleFor(x => x.Comment)
                .NotEmpty().WithMessage("Comment is required.")
                .MaximumLength(250).WithMessage("Comment must not exceed 250 characters.");
        }
    }
}
