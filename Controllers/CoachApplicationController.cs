using AspNetCoreGeneratedDocument;
using Gym_Hub.Serviceses.ImageService;
using Gym_Hub.Serviceses.Mail;
using Gym_Hub.Setting;
using Gym_Hub.ViewModels.CoachApplications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Gym_Hub.Controllers
{
    public class CoachApplicationController : Controller     
    {
        #region DI
        private readonly IValidator<CoachApplicationViewModel> _validator;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<UserProfile> _usermanager;
        private readonly AppDbContext _context;
        private readonly ImageServices _imageServices;
        private readonly IMailServices mailServices;

        public CoachApplicationController(IValidator<CoachApplicationViewModel> validator, IWebHostEnvironment webHostEnvironment, ImageServices imageServices, UserManager<UserProfile> usermanager, IMailServices mailServices, AppDbContext context)
        {
            _validator = validator;
            _webHostEnvironment = webHostEnvironment;
            this._imageServices = imageServices;
            _usermanager = usermanager;
            this.mailServices = mailServices;
            _context = context;
        }
        #endregion
        [HttpGet]
        public IActionResult Application()
        {

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles =nameof(Roles.Trainee))]
        public async Task<IActionResult> Application(CoachApplicationViewModel model)
        {
            var result = await _validator.ValidateAsync(model);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.PropertyName,error.ErrorMessage);
                }
            }
            var user = await _usermanager.FindByIdAsync(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
            if (await _usermanager.IsInRoleAsync(user, nameof(Roles.Coach)))
                ModelState.AddModelError("", "You Are Already Coach ");
            user.Applications = _context.CoachApplications.Where(x => x.UserProfileId == user.Id).AsNoTracking().ToList();
            if (user.Applications.Any(x => x.Status == ApplicationStatus.Pending))
                ModelState.AddModelError("", "You  Already Have An Pending Application");
            if (!ModelState.IsValid)
                return View("Application", model);
            string ImagePath = "";
            if (model.Certificate is not null)
            {
                ImagePath = await _imageServices.SavePhotoAsync(model.Certificate, ConstantClass.CertificationPath);
            }
           
            var CoachApplication = new CoachApplications()
            {
                 Experience = model.Experience,
                  Status= ApplicationStatus.Pending,
                   UserProfileId=user.Id,
                    CreatedAt = DateTime.UtcNow,
                     Qualifications = model.Qualifications,
                     CertificateFilePath=ImagePath,
                     Bio= model.Bio,
            };
           await  _context.CoachApplications.AddAsync(CoachApplication);
            await _context.SaveChangesAsync();

            await mailServices.SendEmailAsync(user.Email,"Coach Application","Your Application is under revision we will send you an email when finish");
            return RedirectToAction("Index","Home");
            
        }

    }
}
