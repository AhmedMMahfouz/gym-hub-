using Gym_Hub.ViewModels.Coach;

namespace Gym_Hub.Controllers
{
    [Authorize(Roles = nameof(Roles.Coach))]
    public class CoachController : Controller
    {
        #region DI
        private readonly ICoachServices _coachservices;
        private readonly IMailServices _mailservices;
        public CoachController(ICoachServices coachservices, IMailServices mailservices)
        {
            _coachservices = coachservices;
            _mailservices = mailservices;
        }
        #endregion
        public async Task<IActionResult> Index()
        {
            var coachid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(coachid, out int CoachID))
                return Unauthorized();
            var dashboard = await _coachservices.DashboardInfoAsync(CoachID);
            return View(dashboard);
        }
        [HttpGet]
        public async Task<IActionResult> PersonalDetails()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Id == null)
                return BadRequest();
            var CoachDetails = await _coachservices.GetCachPersonalDetailsAsync(Convert.ToInt32(Id));
            if (CoachDetails is null)
                return BadRequest();
            return View(CoachDetails);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPendingSubscription()
        {
            var CoachId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(CoachId, out int coachIdint))
                return Unauthorized();
            var Subscriptionapplication = await _coachservices.GetAllPendingSubscriptionAsync(coachIdint);
            return View(Subscriptionapplication);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptSubscription(int subscriptionId)
        {
            var result = await _coachservices.AcceptSubscriptionAsync(subscriptionId);
            if (!result)
                return NotFound();
            return RedirectToAction(nameof(GetAllPendingSubscription));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectSubscription(int subscriptionId)
        {
            var result = await _coachservices.RejectSubscriptionAsync(subscriptionId);
            if (!result)
                return NotFound();
            return RedirectToAction(nameof(GetAllPendingSubscription));
        }
        [HttpGet]
        public async Task<IActionResult> GetActiveTrainee()
        {
            var CoachId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(CoachId, out int coachIdint))
                return Unauthorized();
            var trainees = await _coachservices.GetActiveTraineeASync(coachIdint);
            return View(trainees);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinishSubscription(int subscriptionId)
        {
            var coachIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(coachIdValue, out int coachId))
                return Unauthorized();

            var result = await _coachservices
                .FinishSubscriptionAsync(coachId, subscriptionId);

            if (!result.Result)
            {
                TempData["Error"] = "Unable to finish this subscription.";
                return RedirectToAction(nameof(GetActiveTrainee));
            }

            TempData["Success"] = "Subscription finished successfully.";
            //can send email here to user but 
            await _mailservices.SendEmailAsync(result.Email, "Your Subscription ", "Your Subscription is Noe Finish You Can ReSubscribe");

            return RedirectToAction(nameof(GetActiveTrainee));
        }

        

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> CreatePlain(int subscriptionId, string plan)

    } 
}
