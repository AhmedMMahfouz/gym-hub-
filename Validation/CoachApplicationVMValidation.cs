using Gym_Hub.Setting;
using Gym_Hub.ViewModels.CoachApplications;

namespace Gym_Hub.Validation
{
    public class CoachApplicationVMValidation:AbstractValidator<CoachApplicationViewModel>
    {
        public CoachApplicationVMValidation()
        {
            RuleFor(x => x.Experience).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Qualifications).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Certificate)
               .Cascade(CascadeMode.Stop)
               .NotNull()
               .Must(x =>
               {
                   if (x.Length == 0) return true;

                   var extension = Path.GetExtension(x.FileName);

                   var allowedExtensions = ConstantClass.AllowedExtention
                       .Split(',', StringSplitOptions.TrimEntries);

                   return allowedExtensions.Contains(
                       extension,
                       StringComparer.OrdinalIgnoreCase);
               })
               .WithMessage("Not Available Type")
               .Must(x => x.Length <= ConstantClass.MaxFileSizeInBite)
               .WithMessage($"Max Image Size Is {ConstantClass.MaxFileSizeInByte}MB");
            RuleFor(x => x.CertificationGrade).NotEmpty().MaximumLength(2).MinimumLength(2);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Bio).NotEmpty().MaximumLength(2000);


        }
    }
}
