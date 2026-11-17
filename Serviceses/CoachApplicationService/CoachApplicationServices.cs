using Gym_Hub.Serviceses.ImageService;
using Gym_Hub.ViewModels.Admin;

namespace Gym_Hub.Serviceses.CoachApplicationService
{
    public class CoachApplicationServices:ICoachAppicationServices
    {
        #region DI
        private readonly UserManager<UserProfile> _usermanager;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ImageServices _imageservices;

        public CoachApplicationServices(UserManager<UserProfile> usermanager, AppDbContext context, IWebHostEnvironment webHostEnvironment, ImageServices imageservices)
        {

            _usermanager = usermanager;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _imageservices = imageservices;
        }
        #endregion
        public async Task<Coach>Approved(int id)
        {
            var application = await _context.CoachApplications.
                SingleOrDefaultAsync(x=>x.Id==id);
            if (application is null)
                return null! ;
            application.Status = ApplicationStatus.Approved;
            var userProfile = await _usermanager.FindByIdAsync(application.UserProfileId.ToString());
            if (userProfile is null)
                return null!;
            var Coach = new Coach()
            {
                UserProfileId = application.UserProfileId,
                Experience = application.Experience,
                Qualifications = application.Qualifications,
                IsActive = true,
                UserProfile = userProfile,
                CertificateUrl = application.CertificateFilePath!,
                Bio=application.Bio                
            };
            var transaction = _context.Database.BeginTransaction();
            try
            {
                await _context.Coachs.AddAsync(Coach);
                await _usermanager.AddToRoleAsync(userProfile, nameof(Roles.Coach));
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Coach;
            }
            catch 
            {
                transaction.Rollback();
                return null!;
            }
            
           
        }
        public async Task<CoachApplications> Rejected(int id)
        {
            var application = await _context.CoachApplications.Include(x=>x.UserProfile).SingleOrDefaultAsync(x => x.Id == id);
            if (application is null) return null ;
            if (application.Status != ApplicationStatus.Pending)
                return null;
            application.Status=ApplicationStatus.Rejected;
            //remove photo from server 
            if(application.CertificateFilePath is not null)
                await _imageservices.DeletePhotoAsync(application.CertificateFilePath, "Certificates");   
            application.CertificateFilePath = null;
            await _context.SaveChangesAsync();
            return application;
        }
        public async Task<ApplicationsAdminViewModel> GetApplications()
        {
            var PendingApplications = await _context.CoachApplications.
                Where(x => x.Status == ApplicationStatus.Pending)
                .AsNoTracking()
                .Select(x => new CoachApplicationAdminViewModeladmin
                {
                    ApplicantName = x.UserProfile.FullName,
                    Email = x.UserProfile.Email!,
                    CreatedAt = x.CreatedAt,
                    Experience = x.Experience,
                    CertificateFilePath = x.CertificateFilePath,
                    Qualifications = x.Qualifications,
                    Id = x.Id

                }).ToListAsync();
            var RecentApplications = await _context.CoachApplications
                .AsNoTracking()
                .OrderBy(x=>x.CreatedAt)
                .Select(x => new CoachApplicationAdminViewModeladmin
                {
                    ApplicantName = x.UserProfile.FullName,
                    Email = x.UserProfile.Email!,
                    CreatedAt = x.CreatedAt,
                    Experience = x.Experience,
                    CertificateFilePath = x.CertificateFilePath,
                    Qualifications = x.Qualifications,
                    Id = x.Id

                }).Take(3).ToListAsync();
            return new ApplicationsAdminViewModel() { PendingApplications = PendingApplications, RecentApplications= RecentApplications };
        }
    }
}
