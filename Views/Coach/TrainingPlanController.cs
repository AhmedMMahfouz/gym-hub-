using Gym_Hub.Serviceses.TrainingPlanServices;
using Gym_Hub.ViewModels.Coach;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Hub.Views.Coach
{
    [Authorize]
    public class TrainingPlanController : Controller
    {
        private readonly ICoachServices _coachservices;
        private readonly ITrainPlanService _trainPlanService;
        public TrainingPlanController(ICoachServices coachservices , ITrainPlanService trainPlanService)
        {
            _coachservices = coachservices;
            _trainPlanService = trainPlanService;
        }

        [HttpGet]
        [Authorize(Roles = nameof(Roles.Coach))]
        public async Task<IActionResult> CreateTrainingPlane(int TraineeId)
        {
            var CoachId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(CoachId, out int coachIdint))
                return Unauthorized();
            var subscriptionId = await _coachservices.CheckSubscriptionAsync(TraineeId, coachIdint);
            if (subscriptionId == 0)
                return BadRequest("You don't have an active subscription with this trainee.");
            var model = new CreateTrainingPlaneVIewModel
            {
                SubscriptionId = subscriptionId
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = nameof(Roles.Coach))]
        public async Task<IActionResult> CreateTrainingPlane(CreateTrainingPlaneVIewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result= await _trainPlanService.CreateTrainingPlanAsync(model);
            if (!result)
                return BadRequest("Failed to create training plan.");

            return RedirectToAction("GetActiveTrainee", "Coach");
        }
        [HttpGet]
        [Authorize(Roles=nameof(Roles.Trainee))]
        public async Task<IActionResult> GetTrainingPlan()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(id, out int traineeId))
                return Unauthorized();
             var trainingPlan = await _trainPlanService.GetActiveTrainingPlanByTraineeIdAsync(traineeId);
            return View ("GetTrainingPlan",trainingPlan);
        }
    }
}
