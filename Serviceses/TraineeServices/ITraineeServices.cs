using Gym_Hub.ViewModels.Trainee;

namespace Gym_Hub.Serviceses.TraineePersonalDetails
{
    public interface ITraineeServices
    {
        public Task<TraineeProfileViewModel> GetDEtailsAsync(int id);
        Task<List<ExploreCoachesViewModel>> GetCoachDataAsync();
        Task<bool> CheckForSubscription(int id);
        Task<bool> CheckForActiveSubscription(int id);


    }
}
