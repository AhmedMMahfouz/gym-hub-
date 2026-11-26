using Gym_Hub.Validation.Article;
using Gym_Hub.ViewModels.Coach;
using System.Diagnostics;

namespace Gym_Hub.Serviceses.CoachServices
{
    public class CoachServices:ICoachServices
    {
        #region DI
        private readonly UserManager<UserProfile> _userManager;
        private readonly AppDbContext _appDbContext;

        public CoachServices(UserManager<UserProfile> userManager, AppDbContext appDbContext)
        {
            _userManager = userManager;
            _appDbContext = appDbContext;
        }
        #endregion
        public async Task<CachDetailsVM> GetCachPersonalDetailsAsync(int  id)
        {
           
            var CachDetails = _appDbContext.Users.Where(x => x.Id ==id).Select(x => new CachDetailsVM()
            {
                 Bio=x.Coach.Bio,
                 ProfileImageUrl=x.ProfileImageUrl,
                 Fullname=x.FullName,
                 CertificationUrl=x.Coach.CertificateUrl,
                 Email=x.Email,
                 Experiance=x.Coach.Experience,
                 phone=x.Trainee.PhoneNumber,
                 DateofBirth= x.Trainee.DateOfBirth
            }).FirstOrDefault();
            return CachDetails;
        }
        public async Task<List<PendingSubscription>> GetAllPendingSubscriptionAsync(int CoachId)
        {
            var pendingsub= await _appDbContext.CoachTraineeSubscriptions.
                Where(x => x.CoachId == CoachId)
                .Where(x=>x.State==SubscriptionStatue.pending)
                .Select(x => new PendingSubscription()
                    {
                        SubscriptionId=x.Id,
                        CreatedAt = DateOnly.FromDateTime(x.StartDate),
                        SubscriptionType = x.Type,
                        TraineeName = x.Trainee.UserProfile.FullName,
                        TraineeImageUrl = x.Trainee.UserProfile.ProfileImageUrl!
                    }).ToListAsync();
            return pendingsub;
        }
        private async Task<CoachTraineeSubscription >GetApplication(int apllicationid)
        {
            return await _appDbContext.CoachTraineeSubscriptions.FindAsync(apllicationid);
        }
        public async Task<bool> AcceptSubscriptionAsync(int ApplicationId)
        {
            var application=await GetApplication(ApplicationId);
            if (application is null) return false;
            application.State = SubscriptionStatue.active;
            
            application.EndDate = application.Type switch
            {
                SubscriptionType.Annual => application.StartDate.AddMonths(12),
                SubscriptionType.Monthly=>application.StartDate.AddMonths(1),
                SubscriptionType.Quarterly=> application.StartDate.AddMonths(3),
                SubscriptionType.SemiAnnual=> application.StartDate.AddMonths(6)
            };
            await _appDbContext.SaveChangesAsync();
            return true;

        }
        public async Task<bool> RejectSubscriptionAsync(int ApplicationId)
        {
            var application = await GetApplication(ApplicationId);
            if (application is null) return false;
            application.State = SubscriptionStatue.rejected;
            await _appDbContext.SaveChangesAsync();
            return true;

        }
        public async Task<List<CoachActiveTrainee>> GetActiveTraineeASync(int CoachId)
        {
           return await _appDbContext.CoachTraineeSubscriptions.Where(x => x.CoachId == CoachId)
                .Where(x => x.State == SubscriptionStatue.active).Select(x => new CoachActiveTrainee
                {
                    Name = x.Trainee.UserProfile.FullName,
                    ImageUrl = x.Trainee.UserProfile.ProfileImageUrl!,
                    PhoneNumber = x.Trainee.PhoneNumber,
                    StartSubscription = x.StartDate,
                    EndSubscription = x.EndDate,
                      SubscriptionId  =x.Trainee.UserProfileId
                }).ToListAsync();
        }
        public async Task<FinishSubscriptionVM> FinishSubscriptionAsync(int coachId, int subscriptionId)
        {
            var subscription = await _appDbContext.CoachTraineeSubscriptions
                .Include(x => x.Trainee).ThenInclude(x => x.UserProfile).FirstOrDefaultAsync(s =>
                    s.Id == subscriptionId &&
                    s.CoachId == coachId &&
                    s.State == SubscriptionStatue.active);

            if (subscription == null)
                return new FinishSubscriptionVM() { Result = false };
            subscription.State = SubscriptionStatue.finish;

            await _appDbContext.SaveChangesAsync();

            return new FinishSubscriptionVM() { Result = true, Email = subscription.Trainee.UserProfile.Email! };
        }
        public async Task<CoachDashboardVM> DashboardInfoAsync(int CoachId)
        {
           
            var TotalActiveSubscrition=await _appDbContext.CoachTraineeSubscriptions.Where(x => x.CoachId == CoachId)
                .Where(x => x.State == SubscriptionStatue.active).CountAsync();
            var totalarticles=await _appDbContext.Articles.Where(x=>x.CoachId==CoachId).CountAsync();
            var subscriptionreq=await _appDbContext.CoachTraineeSubscriptions.Where(x=>x.CoachId==CoachId)
                .Where(x=>x.State== SubscriptionStatue.pending).CountAsync();
            var Coachdashboard = new CoachDashboardVM()
            {
                SubscriptionRequests = subscriptionreq,
                TotalArticles = totalarticles,
                TotalTrainee = TotalActiveSubscrition
            };
            return Coachdashboard;
        }
        public async Task<int> CheckSubscriptionAsync(int TraineeId, int coachId)
        {

            var subscription = await _appDbContext.CoachTraineeSubscriptions
                .Where(x => x.CoachId == coachId)
                .Where(x => x.TraineeId == TraineeId)
                .Where(x => x.State == SubscriptionStatue.active)
                .FirstOrDefaultAsync();
            return subscription?.Id ?? 0;
        }

    }
}
