namespace Gym_Hub.Controllers
{
    public class ArticleController : Controller
    {
        #region DI
        private readonly IValidator<CreateArticleVM> _validator;
        private readonly IArticleServices _articleServices;

        public ArticleController(IValidator<CreateArticleVM> validator, IArticleServices articleServices)
        {
            _validator = validator;
            _articleServices = articleServices;
        }
        #endregion
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles =nameof(Roles.Coach))]
        [HttpGet]
        public async Task<IActionResult> CreateArticle()
        { 
            return View();
        }
        [HttpPost]
        [Authorize(Roles = nameof(Roles.Coach))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateArticle(CreateArticleVM model)
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(Id, out int CoachId))
                return Unauthorized();
            model.CoachId = CoachId;
           var validatioresult= await _validator.ValidateAsync(model);
            if (!validatioresult.IsValid)
            {
                foreach (var error in validatioresult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            if (!ModelState.IsValid)
                return View(model);
            var result = await _articleServices.CreateArticleAsync(model);
            if(!result)
                return View(model);
            return RedirectToAction("Index", "Coach"); 


        }
        [HttpGet]
        [Authorize(Roles = nameof(Roles.Coach))]
        public async Task<IActionResult> GetMyArticles()
        {
            var coachIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(coachIdValue, out int coachId))
                return Unauthorized();
            var Articels = await _articleServices.GetAllArticleForCoachAsync(coachId);
            return View("GetMyArticles", Articels);
        }

        [HttpPost]
        [Authorize(Roles = nameof(Roles.Coach))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteArticle(int id)
        {
           var result=await _articleServices.DeleteArticleAsync(id);  
            return RedirectToAction(nameof(GetMyArticles));
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Details(int ID)
        {
            if (ID <= 0)
                return BadRequest();
            var ArticleWithFeedback=await _articleServices.DetailsAsync(ID);
            if(ArticleWithFeedback is null)
                    return NotFound();
            return View(ArticleWithFeedback);
        }

        //[HttpGet]
        //[Authorize(Roles = nameof(Roles.Admin))]
        //public async Task<IActionResult> GetAllArticles()
        //{
        //    var articles = await _articleServices.GetAllArticlesAsync();
        //    return View(articles);
        //}

    }
}
