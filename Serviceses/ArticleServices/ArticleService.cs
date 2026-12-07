using Gym_Hub.Serviceses.ImageService;
using Gym_Hub.Validation.Article;
using Gym_Hub.ViewModels.Article;
using Gym_Hub.ViewModels.Feedback;
using Gym_Hub.ViewModels.Pagination;

namespace Gym_Hub.Serviceses.ArticleServices
{
    public class ArticleService: IArticleServices
    {
        #region DI
        private readonly AppDbContext _context;
        private readonly IValidator<CreateArticleVM> _validator;
        private readonly ImageServices _imageserves;

        public ArticleService(AppDbContext context, IValidator<CreateArticleVM> validator, ImageServices imageserves)
        {
            _context = context;
            _validator = validator;
            _imageserves = imageserves;
        }
        #endregion
        public async Task<bool> CreateArticleAsync(CreateArticleVM model)
        {
            if (model is null) return false;
            var imageName = await _imageserves.SavePhotoAsync(model.Image, "Article");
            var article = new Article()
            {
                CoachId = model.CoachId,
                ImageUrl = imageName,
                Content = model.Content,
                CreatedAt = DateTime.UtcNow,
                Title = model.Title,

            };
            await _context.Articles.AddAsync(article);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<CoachArticleVM>> GetAllArticleForCoachAsync(int CoachID)
        {
            var articels = await _context.Articles
                .Where(x => x.CoachId == CoachID)
                .Include(x => x.FeedBacks)
                .Select(x => new CoachArticleVM
                {
                    Content = x.Content,
                    ImageUrl = x.ImageUrl!,
                    Title = x.Title,
                    FeedBacks = x.FeedBacks.Select(x => x).ToList(),
                    ID = x.Id,
                    CreatedAt=x.CreatedAt,
                     CoachName=x.Coach.UserProfile.FullName,
                     CoachImageUrl=x.Coach.UserProfile.ProfileImageUrl!,

                }).ToListAsync();
            return articels;
        }

        //public async Task<List<Article>> GetArticleByCoachID(int CoachID)
        //{

        //}
        public async Task<bool> DeleteArticleAsync(int ArticleId)
        {
            var Article= await _context.Articles.SingleOrDefaultAsync(x => x.Id == ArticleId);
            if (Article == null) return false;
            bool result = true;
            if(Article.ImageUrl is not null)
            {
                result = await _imageserves.DeletePhotoAsync(Article.ImageUrl, "Article");
             
            }
            if(result)
            {
                 _context.Articles.Remove(Article);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;

        }


        public async Task<PagedResult<CoachArticleVM>> ArticlePaginationAsync(  int page = 1, int pageSize = 9)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 30);

            int totalArticles = await _context.Articles.CountAsync();

            var articles = await _context.Articles
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CoachArticleVM
                {
                    ID = x.Id,
                    Title = x.Title,
                    Content = x.Content,
                    ImageUrl = x.ImageUrl!,
                    CreatedAt= x.CreatedAt,
                    CoachName = x.Coach.UserProfile.FullName,
                    CoachImageUrl = x.Coach.UserProfile.ProfileImageUrl!,
                })
                .ToListAsync();

            return new PagedResult<CoachArticleVM>
            {
                Items = articles,
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalArticles
            };
        }

        public async Task<ArticleDetailVM> DetailsAsync(int articleid)
        {
            if (!await _context.Articles.AnyAsync(x => x.Id == articleid))
                return null;
            var result = await _context.Articles.Where(x => x.Id == articleid).Select(x => new ArticleDetailVM
            {
                ImageUrl = x.ImageUrl!,
                Content = x.Content,
                CoachNamne = x.Coach.UserProfile.FullName,
                CreatedDate = x.CreatedAt,
                Title = x.Title,
                Articleid = articleid,
                Feedbacks = _context.FeedBacks.Where(x => x.ArticleId == articleid).Select(f => new FeedbackViewModel()
                {
                    Comment = f.Comment,
                    Name = f.Trainee.UserProfile.FullName,
                    CreatedAt = f.CreatedAt,
                    Stars = f.Stars,
                    ArticleId = articleid,
                    Id = f.Id
                }).ToList()
            }).FirstOrDefaultAsync();
            return result;
        }
        public async Task<List<Article>> GetAllArticlesAsync()
        {
            return await _context.Articles.ToListAsync();
        }

    }
}
