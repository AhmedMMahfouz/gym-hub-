using Gym_Hub.Serviceses.CoachServices;
using Gym_Hub.Serviceses.TraineePersonalDetails;
using Gym_Hub.ViewModels.Trainee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Gym_Hub.Controllers
{
    [Authorize(Roles =nameof(Roles.Trainee))]
    public class TraineeController : Controller
    {
        #region DI
        private readonly ITraineeServices _traineeServices;
        private readonly ICoachServices _coachservices;
        private readonly UserManager<UserProfile> _usermanager;
        private readonly AppDbContext _context;


        public TraineeController(UserManager<UserProfile> usermanager, ITraineeServices traineeDetails, ICoachServices coachservices, AppDbContext context)
        {
            _usermanager = usermanager;
            _traineeServices = traineeDetails;
            _coachservices = coachservices;
            _context = context;
        }
        #endregion
        public IActionResult Index()
        {
            return RedirectToAction(nameof(PersonalDetails));
        }
        [HttpGet]
        public async  Task<IActionResult> PersonalDetails()
        {
            var id = int.Parse(User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)!.Value);
            var TraineeProfile=await _traineeServices.GetDEtailsAsync(id);
            return View(TraineeProfile);
        }
        [HttpGet]
        public async Task<IActionResult> ExploreAllCoaches() 
        {
            var Coaches = await _traineeServices.GetCoachDataAsync();
            return View(Coaches);

        }
        [HttpGet]
        public async Task<IActionResult> SubscripeToCoach(int CoachId) 
        {
            var Coach = await _coachservices.GetCachPersonalDetailsAsync(CoachId);
            if (Coach is null)
                return NotFound();
            var CachToSubscripe = new SubscripeToCoach()
            {
                Bio = Coach.Bio,
                CoachImageUrl = Coach.ProfileImageUrl,
                CoachName = Coach.Fullname,
                CoachId= CoachId
            };
            return View(CachToSubscripe);
        }
        [HttpPost]
        public async Task<IActionResult> SubscripeToCoach(SubscripeToCoach model)
        {
            var traineeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int id = Convert.ToInt32(traineeId);
            if (!await _traineeServices.CheckForSubscription(id))
                ModelState.AddModelError("SubscriptionType", "You Can Not Subscripe Twice While Having Pending ");
            if(await _traineeServices.CheckForActiveSubscription(id))
                ModelState.AddModelError("SubscriptionType", "You Can Not Subscripe Twice While Having Active Subscription");
            if (!ModelState.IsValid)
                return View(model);
            var application = new CoachTraineeSubscription()
            {
                CoachId = model.CoachId,
                StartDate = DateTime.Now,
                State = SubscriptionStatue.pending,
                TraineeId = id,
                Type = model.SubscriptionType
            };
            _context.CoachTraineeSubscriptions.Add(application);
            _context.SaveChanges();
            return RedirectToAction(nameof(ExploreAllCoaches));

        }


    }
}



