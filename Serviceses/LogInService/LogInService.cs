using Gym_Hub.Serviceses.LogInService;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;
namespace Gym_Hub.Serviceses.SignInService
{
    public class LogInService:ILogInService
       
    {
        private readonly UserManager<UserProfile> _usermanager;
        private readonly SignInManager<UserProfile> _signinmanager;

        public LogInService(UserManager<UserProfile> usermanager, SignInManager<UserProfile> signinmanager)
        {
            _usermanager = usermanager;
            _signinmanager = signinmanager;
        }

        
        public async Task<SignInResult> LogIn(LogInViewModel model)
        {
            var user = await _usermanager.FindByEmailAsync(model.Email);

            if (user is null)
                return SignInResult.Failed;
          

            var result = await _signinmanager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);
            return result;
        } 
    }
}
