using Gym_Hub.ViewModels.Admin;
using Gym_Hub.ViewModels.Trainee;

namespace Gym_Hub.Serviceses.AdminServices
{
    public interface IAdminServices
    {
        Task<DashBoardViewModel> LoadDashBoardAsync();
        Task<bool> DeactivateCoachAsync(int CoachId);
        Task<List<ExploreCoachesViewModel>> GetCoachDataAsync();
        Task<bool> ActivateCoach(int CoachId);
       



    }
}
