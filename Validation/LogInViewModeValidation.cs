namespace Gym_Hub.Validation
{
    public class LogInViewModeValidation:AbstractValidator<LogInViewModel>
    {
        public LogInViewModeValidation()
        {
            RuleFor(x => x.Email).EmailAddress().NotEmpty();
            RuleFor(x => x.Password).NotEmpty();
           
        }
    }
}
