
namespace Gym_Hub.Serviceses.CoachApplicationService
{
    public interface ICoachAppicationServices
    {
        Task<Coach> Approved(int id);
        Task<CoachApplications> Rejected(int id);
        Task<ApplicationsAdminViewModel> GetApplications();

    }
}
