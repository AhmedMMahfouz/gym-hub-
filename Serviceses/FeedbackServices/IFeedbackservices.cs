using Gym_Hub.ViewModels.Feedback;

namespace Gym_Hub.Serviceses.FeedbackServices
{
    public interface IFeedbackservices
    {
        Task<bool> CreateFeedbackAsync(CreateFeedbackVM model, int userid);

    }
}
