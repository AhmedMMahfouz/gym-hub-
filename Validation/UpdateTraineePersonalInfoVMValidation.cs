using Gym_Hub.Setting;
using Gym_Hub.ViewModels.Trainee;

namespace Gym_Hub.Validation
{
    public class UpdateTraineePersonalInfoVMValidation:AbstractValidator<UpdateTraineeDetailsViewModel>
    {
        private readonly AppDbContext _context;
        public UpdateTraineePersonalInfoVMValidation(AppDbContext context)
        {
            _context = context;
            RuleFor(x => x.FullName).NotEmpty();
            RuleFor(x => x.Phone).Cascade(CascadeMode.Stop).NotEmpty().MinimumLength(11).MaximumLength(11)
                .Must(x => x.All(Char.IsDigit))
                .WithMessage("phone number must be all digit").MustAsync(async (model, phone, cancellationToken) =>
                {
                    return (!await _context.Trainee
                    .AnyAsync(t => t.PhoneNumber == phone && t.UserProfileId != model.id, cancellationToken));
                }).WithMessage("Already Exsists");
            RuleFor(x => x.ProfileImage).Cascade(CascadeMode.Stop)
                .Must(file =>
                {
                    if (file is null || file.Length == 0)
                        return true;
                    var allowedExtensions = ConstantClass.AllowedExtention
                    .Split(',')
                    .Select(ext => ext.Trim().ToLowerInvariant());

                    var extension = Path.GetExtension(file.FileName)
                        .ToLowerInvariant();
                    var allowedextention = ConstantClass.AllowedExtention.Split(',').Select(x=>x.Trim().ToLowerInvariant());
                    var fileextention = Path.GetExtension(file.FileName).ToLowerInvariant();
                    return allowedextention.Contains(fileextention);

                }).WithMessage("Not Allowed Type")
                .Must(file =>
                {
                    if (file is null || file.Length == 0)
                        return true;
                    return file.Length <= ConstantClass.MaxFileSizeInBite;
                }).WithMessage($"Max File Size {ConstantClass.MaxFileSizeInByte}MB");
        }
    }
}
