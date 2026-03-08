using FluentValidation;
using GymManagementSystem.Models;

namespace GymManagementSystem.Validation
{
    public class MemberValidation:AbstractValidator<MembersModel>
    {
        public MemberValidation() 
        {
            RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("FullName is required.")
            .Matches(@"^[^\d]*$").WithMessage("ClassName must not contain any numeric values.")
            .MaximumLength(100).WithMessage("FullName must not exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email address format.");

            RuleFor(x => x.ContactNo)
                .NotEmpty().WithMessage("ContactNo is required.")
                .Matches(@"^\d{10}$").WithMessage("ContactNo must be a valid 10-digit number.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("DateOfBirth is required.")
                .LessThan(DateTime.Now).WithMessage("DateOfBirth must be a past date.");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required.")
                .Matches("Male|Female|Other").WithMessage("Gender must be Male, Female, or Other.");

            RuleFor(x => x.EmergencyContactNo)
                .NotEmpty().WithMessage("EmergencyContactNo is required.")
                .Matches(@"^\d{10}$").WithMessage("EmergencyContactNo must be a valid 10-digit number.");

            RuleFor(x => x.EmergencyContactName)
                .NotEmpty().WithMessage("EmergencyContactName is required.")
                .Matches(@"^[^\d]*$").WithMessage("ClassName must not contain any numeric values.")
                .MaximumLength(100).WithMessage("EmergencyContactName must not exceed 100 characters.");

            RuleFor(x => x.Weight)
                .GreaterThan(0).WithMessage("Weight must be greater than 0.");

            RuleFor(x => x.Height)
                .GreaterThan(0).WithMessage("Height must be greater than 0.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(200).WithMessage("Address must not exceed 200 characters.");

            RuleFor(x => x.BranchID)
                .GreaterThan(0).WithMessage("BranchID must be greater than 0.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("UserName is required.")
                .MaximumLength(50).WithMessage("UserName must not exceed 50 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}
