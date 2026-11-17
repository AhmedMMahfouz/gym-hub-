using Gym_Hub.Serviceses.AdminServices;
using Gym_Hub.Serviceses.CoachApplicationService;
using Gym_Hub.Serviceses.Mail;
using Gym_Hub.Serviceses.TraineePersonalDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Hub.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
    public class AdminController : Controller
    {
        #region Di
        private readonly AppDbContext _context;
        private readonly UserManager<UserProfile> _usermanager;
        private readonly ICoachAppicationServices _coachAppicationServices;
        private readonly IMailServices _mailServices;
        private readonly ITraineeServices _traineeservices;
        private readonly IAdminServices _adminServices;


        public AdminController(AppDbContext context, UserManager<UserProfile> usermanager, ICoachAppicationServices coachAppicationServices, IMailServices mailServices, ITraineeServices traineeservices, IAdminServices adminServices)
        {
            _context = context;
            _usermanager = usermanager;
            _coachAppicationServices = coachAppicationServices;
            _mailServices = mailServices;
            _traineeservices = traineeservices;
            _adminServices = adminServices;
        }
        #endregion
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model =await _adminServices.LoadDashBoardAsync();
            
            return View("Dashboard",model);
        }
        [HttpGet]
        public async Task<IActionResult> CheckApplications()
        {  
            return View(await _coachAppicationServices.GetApplications());
        }
        [HttpPost]
        public async Task<IActionResult> Approved(int? id)
        {
            if (id is null)
                return BadRequest();
            var Coach = await _coachAppicationServices.Approved(id.Value);
            if (Coach is not null&&Coach.UserProfile is not null)
            {

                await _mailServices.SendEmailAsync(Coach.UserProfile.Email!, "Your Application Has Been Submitted", "Welcome in Gym Hub Coach ...\n" +
                    " We Looking Forward to Work TOgether Now You Can Sign In As A  Coach ");

            }
            return RedirectToAction(nameof(CheckApplications));
        }
        [HttpPost]
        public async Task<IActionResult> Rejected(int? id)
        {
            if (id is null)
                return BadRequest();
            var Coach = await _coachAppicationServices.Rejected(id.Value);
            if (Coach is not null && Coach.UserProfile is not null)
            {
                await _mailServices.SendEmailAsync
                    (Coach.UserProfile.Email!, "CoachApplication","Sorry Your Application Has Been Rejected .." +
                    "\n You Can Make Another Application Soon  ");
            }
            return RedirectToAction(nameof(CheckApplications));
        }

        public async Task<IActionResult> GetAllCoaches()
        {
            var Coaches =
                await _adminServices.GetCoachDataAsync();

            return View(Coaches);
        }
        [HttpPost]
        public async Task<IActionResult> DeactivateCoach(int id)
        {
            if (id <= 0)
                return NotFound();
             var result =await  _adminServices.DeactivateCoachAsync(id);
          
             return RedirectToAction(nameof(Index));
           
        }
        [HttpPost]
        public async Task<IActionResult> ActivateCoach(int id) 
        {
            if (id <= 0)
                return NotFound();
            var result = await _adminServices.ActivateCoach(id);

            return RedirectToAction(nameof(Index));

        }
    }    
    
}
