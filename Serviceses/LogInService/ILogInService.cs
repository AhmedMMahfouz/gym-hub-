using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace Gym_Hub.Serviceses.LogInService
{
    public interface ILogInService
    {
        Task<SignInResult> LogIn(LogInViewModel model);
    }
}
