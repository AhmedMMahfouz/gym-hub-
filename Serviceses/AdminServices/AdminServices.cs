using Gym_Hub.ViewModels.Admin;
using Gym_Hub.ViewModels.Trainee;

namespace Gym_Hub.Serviceses.AdminServices
{
    public class AdminServices:IAdminServices
    {
        private readonly AppDbContext _context;

        public AdminServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashBoardViewModel> LoadDashBoardAsync()
        {
            var AdminDashBoard = new DashBoardViewModel()
            {
                TotalActiveSubscriptions =
             await _context.CoachTraineeSubscriptions.CountAsync(x => x.State == SubscriptionStatue.active),
                PendingApplications = await _context.CoachApplications.CountAsync(x => x.Status == ApplicationStatus.Pending),
                TotalApplications = await _context.CoachApplications.CountAsync(),
                TotalArticles = await _context.Articles.CountAsync(),
                ToTalCoaches = await _context.Coachs.CountAsync(),
               // TotalTrainees = await _context.Trainee.CountAsync(),
                 TotalActiveTrainee = await _context.Trainee.CountAsync(x=>x.UserProfile.EmailConfirmed==true),
                 ActiveCoach=await _context.Coachs.CountAsync(x => x.IsActive == true),
                 TotalConfirmedUser=await _context.Users.CountAsync(x=>x.EmailConfirmed == true),
                 TotalUser=await _context.Users.CountAsync(),
            };

            return AdminDashBoard;
        }
        public async Task<bool> DeactivateCoachAsync(int CoachId)
        {
            var coach = await _context.Coachs.FindAsync(CoachId);
            if(coach is null )
                return false;
            coach.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ActivateCoach(int CoachId)
        {
            var coach = await _context.Coachs.FindAsync(CoachId);
            if(coach is null )
                return false;
            coach.IsActive = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ExploreCoachesViewModel>> GetCoachDataAsync()
        {
            var roleid = await _context.Roles.Where(r => r.Name == nameof(Roles.Coach)).Select(x => x.Id).FirstOrDefaultAsync();
            return await _context.Users.
                 Join(_context.UserRoles, user => user.Id, role => role.UserId, (user, role) =>
             new { user, role }).Where(user => user.role.RoleId == roleid)
                 .Select(x => new ExploreCoachesViewModel
                 {
                     Bio = x.user.Coach.Bio,
                     CertificationUrl = x.user.Coach.CertificateUrl,
                     ImageUrl = x.user.ProfileImageUrl!,
                     Name = x.user.FullName,
                     Experance = x.user.Coach.Experience,
                     id = x.user.Id,
                     IsActive = x.user.Coach.IsActive
                 }).ToListAsync();
        }


    }
}
