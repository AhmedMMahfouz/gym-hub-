using Gym_Hub.Setting;

namespace Gym_Hub.Validation.AccountValidation
{
    public class RegistrationViewModelValidation:AbstractValidator<RegisterationViewModel>
    {
        private readonly UserManager<UserProfile> _usermanager;
        public RegistrationViewModelValidation(UserManager<UserProfile> usermanager,AppDbContext context)
        {
            _usermanager = usermanager;
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(x => x.Email).Cascade(CascadeMode.Stop).NotEmpty().EmailAddress().
                MustAsync(async (email, Cancellation) =>
                {
                    var user=await _usermanager.FindByEmailAsync(email);
                    return user is null ;
                }).WithMessage("Email Already Exists ");
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
            RuleFor(x => x.ConfirmePassword).Equal(x => x.Password).WithMessage("Password And Confirm Password Must Match .");
            RuleFor(x => x.DateOfBirth).Must(x => x <= DateOnly.FromDateTime(DateTime.Today).AddYears(-16)).WithMessage("Age Must Be More Than 16");
            RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(11).MaximumLength(11).Must(x => x.All(Char.IsDigit)).WithMessage("Phone Must Contain Degit Only");
            RuleFor(x => x.ProfileImage)
            .Cascade(CascadeMode.Stop)
            .Must(file =>
            {
                if (file == null || file.Length == 0)
                    return true;

                var allowedExtensions = ConstantClass.AllowedExtention
                    .Split(',')
                    .Select(ext => ext.Trim().ToLowerInvariant());

                var extension = Path.GetExtension(file.FileName)
                    .ToLowerInvariant();

                return allowedExtensions.Contains(extension);
            })
            .WithMessage("Not Allowed Type")
            .Must(file =>
                file == null ||
                file.Length <= ConstantClass.MaxFileSizeInBite)
            .WithMessage($"The Max File Size Is {ConstantClass.MaxFileSizeInByte}Bytes");

           

        }
    }
}
