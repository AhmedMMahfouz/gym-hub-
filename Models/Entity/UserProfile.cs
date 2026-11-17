
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace Gym_Hub.Models.Entity
{
    public class UserProfile:IdentityUser<int>
    {
        public string FullName { get; set; } = null!;
        public Coach? Coach { get; set; }
        public Trainee? Trainee { get; set; }
        public string? ProfileImageUrl {  get; set; }
        public ICollection<CoachApplications>?Applications { get; set; }

    }
}
