using Gym_Hub.Validation.Article;
using Gym_Hub.ViewModels.Coach;

namespace Gym_Hub.Serviceses.CoachServices
{
    public interface ICoachServices
    {
        Task<CachDetailsVM> GetCachPersonalDetailsAsync(int id);
        Task<List<PendingSubscription>> GetAllPendingSubscriptionAsync(int CoachId);
        Task<bool> RejectSubscriptionAsync(int ApplicationId);
        Task<bool> AcceptSubscriptionAsync(int ApplicationId);
        Task<List<CoachActiveTrainee>> GetActiveTraineeASync(int CoachId);
        Task<FinishSubscriptionVM> FinishSubscriptionAsync(int coachId, int subscriptionId);
        Task<CoachDashboardVM> DashboardInfoAsync(int CoachId);
        Task<int> CheckSubscriptionAsync(int TraineeId, int coachId);



    }
}
