using Gym_Hub.ViewModels.Trainee;

namespace Gym_Hub.Serviceses.TraineePersonalDetails
{
    public class TraineeServices: ITraineeServices
    {
        private readonly AppDbContext _context;

        public TraineeServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TraineeProfileViewModel> GetDEtailsAsync(int id)
        {
            var TraineeProfile = await _context.Trainee.AsNoTracking().Where(x => x.UserProfileId == id)
                .Select(x => new TraineeProfileViewModel
                {
                    Email = x.UserProfile.Email!,
                    DateofBirth = x.DateOfBirth,
                    Name = x.UserProfile.FullName,
                    ImageUrl = x.UserProfile.ProfileImageUrl!,
                    Phone = x.PhoneNumber
                }).FirstAsync();
            return TraineeProfile;
        }
        public async Task<List<ExploreCoachesViewModel>> GetCoachDataAsync()
        {
            var roleid = await _context.Roles.Where(r => r.Name == nameof(Roles.Coach)).Select(x => x.Id).FirstOrDefaultAsync();
           return  await  _context.Users.
                Join(_context.UserRoles, user => user.Id, role => role.UserId, (user, role) =>
            new { user ,role}).Where(user => user.role.RoleId == roleid).Where(x=>x.user.Coach.IsActive==true)
                .Select(x => new ExploreCoachesViewModel
                {
                    Bio = x.user.Coach.Bio,
                    CertificationUrl = x.user.Coach.CertificateUrl,
                    ImageUrl = x.user.ProfileImageUrl!,
                    Name = x.user.FullName,
                    Experance = x.user.Coach.Experience,
                    id = x.user.Id,
                    IsActive=x.user.Coach.IsActive
                }).ToListAsync();
        }
        public async Task<bool> CheckForSubscription(int id)
        {
            var applicationforuser = await _context.CoachTraineeSubscriptions.Where(x => x.TraineeId == id)
                 .Where(x => x.State == SubscriptionStatue.pending)
                 .FirstOrDefaultAsync();
            return applicationforuser is null;
        }
        public async Task<bool> CheckForActiveSubscription(int id)
        {
            var applicationforuser = await _context.CoachTraineeSubscriptions.Where(x => x.TraineeId == id)
                 .Where(x => x.State == SubscriptionStatue.active)
                 .FirstOrDefaultAsync();
            return applicationforuser is not null;
        }

        //public async Task<List<MySubscriptionsViewModel>> GetMyActiveSubscriptionsAsync(int id)
        //{
        //    var subscriptions = await _context.CoachTraineeSubscriptions
        //        .Where(x => x.TraineeId == id && x.State == SubscriptionStatue.active)
        //        .Select(x => new MySubscriptionsViewModel
        //        {
        //            CoachId = x.CoachId,
        //            CoachName = x.Coach.UserProfile.FullName,
        //            CoachImageUrl = x.Coach.UserProfile.ProfileImageUrl,
        //            SubscriptionDate = x.SubscriptionDate
        //        })
        //        .ToListAsync();
        //    return subscriptions;
        //}



    }
}
