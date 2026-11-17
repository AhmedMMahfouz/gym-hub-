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
            RuleFor(x => x.Certificate) .Cascade(CascadeMode.Stop).NotEmpty().Must(ser =>
            {
                var allowedextention = ConstantClass.AllowedExtention.Split(",");
                var extention = Path.GetExtension(ser.FileName).ToLower();
                return (!allowedextention.Contains(extention));
            }).WithMessage("Not Allowed Type").Must(file => file == null || file.Length <= ConstantClass.MaxFileSizeInBite)
            .WithMessage($"File size cannot exceed{ConstantClass.MaxFileSizeInByte}MB"); ;
            RuleFor(x => x.CertificationGrade).NotEmpty().MaximumLength(2).MinimumLength(2);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Bio).NotEmpty().MaximumLength(2000);


        }
    }
}
