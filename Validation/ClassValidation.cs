using FluentValidation;

namespace GymManagementSystem.Validation
{
    public class ClassValidation : AbstractValidator<ClassesModel>
    {
        public ClassValidation()
        {
            RuleFor(x => x.ClassName)
                .NotEmpty().WithMessage("ClassName is required.")
                .MaximumLength(100).WithMessage("ClassName must not exceed 100 characters.")
                .Matches(@"^[^\d]*$").WithMessage("ClassName must not contain any numeric values.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(x => x.ImagePath)
                .NotEmpty().WithMessage("ImagePath is required.");
        }
    }
}
