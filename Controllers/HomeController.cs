using Gym_Hub.Models;
using Gym_Hub.Serviceses.ArticleServices;
using Gym_Hub.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Gym_Hub.Controllers
{

    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IArticleServices _articleServices;

        public HomeController(IArticleServices articleServices)
        {
            _articleServices = articleServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            var articles = await _articleServices
                .ArticlePaginationAsync(page, 9);

            var model = new HomeIndexVM
            {
                Articles = articles
            };

            return View(model);
        }
    }

}
