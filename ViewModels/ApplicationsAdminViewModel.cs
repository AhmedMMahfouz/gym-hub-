using Gym_Hub.ViewModels.Admin;

namespace Gym_Hub.ViewModels
{
    public class ApplicationsAdminViewModel
    {
       public IEnumerable<CoachApplicationAdminViewModeladmin>? PendingApplications { get; set; }
       public IEnumerable<CoachApplicationAdminViewModeladmin>? RecentApplications { get; set; }
    }
}
