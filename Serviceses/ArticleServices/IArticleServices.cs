using Gym_Hub.Validation.Article;
using Gym_Hub.ViewModels.Article;
using Gym_Hub.ViewModels.Pagination;

namespace Gym_Hub.Serviceses.ArticleServices
{
    public interface IArticleServices
    {
        Task<bool> CreateArticleAsync(CreateArticleVM model);
        Task<List<CoachArticleVM>> GetAllArticleForCoachAsync(int CoachID);
        Task<bool> DeleteArticleAsync(int ArticleId);
        Task<PagedResult<CoachArticleVM>> ArticlePaginationAsync(int page = 1, int pageSize = 9);
        Task<ArticleDetailVM> DetailsAsync(int articleid);
        Task<List<Article>> GetAllArticlesAsync();



    }
}
