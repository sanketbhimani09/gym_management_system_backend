using FluentValidation;
using GymManagementSystem.Models;

namespace GymManagementSystem.Validation
{
    public class BranchValidation:AbstractValidator<BranchModel>
    {
        public BranchValidation() 
        {
            RuleFor(x => x.BranchName)
               .NotEmpty().WithMessage("BranchName is required.")
               .MaximumLength(100).WithMessage("BranchName must not exceed 100 characters.")
               .Matches(@"^[^\d]*$").WithMessage("BranchName must not contain any numeric values.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(200).WithMessage("Address must not exceed 200 characters.");

            RuleFor(x => x.ContactNo)
                .NotEmpty().WithMessage("ContactNo is required.")
                .Matches(@"^\d{10}$").WithMessage("ContactNo must be a valid 10-digit number.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email address format.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("ManagerFullName is required.")
           .MaximumLength(100).WithMessage("FullName must not exceed 100 characters.");

            RuleFor(x => x.ManagerContactNo)
                .NotEmpty().WithMessage("ManagerContactNo is required.")
                .Matches(@"^\d{10}$").When(x => !string.IsNullOrEmpty(x.ManagerContactNo)).WithMessage("ManagerContactNo must be a valid 10-digit number.");

            RuleFor(x => x.ManagerEmail)
                .NotEmpty().WithMessage("ManagerEmail is required.")
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.ManagerEmail)).WithMessage("Invalid email address format for ManagerEmail.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("UserName is required.")
                .MaximumLength(50).WithMessage("UserName must not exceed 50 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}
