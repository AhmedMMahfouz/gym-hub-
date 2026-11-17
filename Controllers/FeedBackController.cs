namespace Gym_Hub.Controllers
{
    [Authorize]
    public class FeedbackController : Controller
    {
        private readonly IFeedbackservices _feedbackservices;

        public FeedbackController(IFeedbackservices feedbackservices)
        {
            _feedbackservices = feedbackservices;
        }

        [HttpGet]
        public IActionResult AddFeedback(int articleid)
        {
            if (articleid <= 0)
                return BadRequest();
            var model = new CreateFeedbackVM()
            {
                ArticleId = articleid
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFeedback(CreateFeedbackVM model)
        {
            if(!ModelState.IsValid)
                return View(model);
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userid, out int UserID))
                return Unauthorized();
            var result=await _feedbackservices.CreateFeedbackAsync(model,Convert.ToInt32(userid));
            if (!result)
                return BadRequest();
            return RedirectToAction("Details", "Article",new { ID = model.ArticleId });
        }

    }
}
