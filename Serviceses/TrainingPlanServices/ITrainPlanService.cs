using Gym_Hub.ViewModels.Coach;

namespace Gym_Hub.Serviceses.TrainingPlanServices
{
    public interface ITrainPlanService
    {
        Task<bool> CreateTrainingPlanAsync(CreateTrainingPlaneVIewModel model);
        Task<TrainingPlane?> GetActiveTrainingPlanByTraineeIdAsync(int TraineeId);

    }
}
