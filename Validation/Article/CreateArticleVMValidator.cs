using Gym_Hub.Setting;
using Gym_Hub.ViewModels.Article;

namespace Gym_Hub.Validation.Article
{
    public class CreateArticleVMValidator:AbstractValidator<CreateArticleVM>
    {
        public CreateArticleVMValidator(AppDbContext _context)
        {
            RuleFor(x => x.Title).NotEmpty().MustAsync(async (model,title, CancellationToken) =>
            {
                return !await _context.Articles.AnyAsync(x => x.Title == title&&x.CoachId==model.CoachId, CancellationToken);
            }).WithMessage("Already There Is An Article You Create With Same Title");
            RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Image)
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
        }
    }
}
