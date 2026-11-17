using Gym_Hub.Results;

namespace Gym_Hub.Serviceses.Interfaces
{
    public interface IRegestraionService
    {
         Task<RegistrationResult> Register(RegisterationViewModel model);
       
    }
}
