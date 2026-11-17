namespace Gym_Hub.ViewModels.Article
{
    public class CreateArticleVM
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public IFormFile Image { get; set; }
        public int CoachId { get; set; }

    }
}
