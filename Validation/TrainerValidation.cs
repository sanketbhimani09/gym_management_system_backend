using FluentValidation;
using GymManagementSystem.Models;

namespace GymManagementSystem.Validation
{
    public class TrainerValidation:AbstractValidator<TrainerModel>
    {
        public TrainerValidation() 
        {
            RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("FullName is required.")
            .Matches(@"^[^\d]*$").WithMessage("FullName must not contain any numeric values.")
            .MaximumLength(100).WithMessage("FullName must not exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email address format.");

            RuleFor(x => x.ContactNo)
                .NotEmpty().WithMessage("ContactNo is required.")
                .Matches(@"^\d{10}$").WithMessage("ContactNo must be a valid 10-digit number.");

            RuleFor(x => x.Experience)
                .GreaterThanOrEqualTo(0).WithMessage("Experience must be greater than or equal to 0.");

            RuleFor(x => x.BranchID)
                .GreaterThan(0).WithMessage("BranchID must be greater than 0.");

            RuleFor(x => x.ImagePath)
                .NotEmpty().WithMessage("ImagePath is required.");
        }
    }
}
