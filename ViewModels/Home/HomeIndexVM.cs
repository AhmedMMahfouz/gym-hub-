using Gym_Hub.Validation.Article;
using Gym_Hub.ViewModels.Pagination;

namespace Gym_Hub.ViewModels.Home
{

    public class HomeIndexVM
    {
        public PagedResult<CoachArticleVM> Articles { get; set; } = new();
    }

}
