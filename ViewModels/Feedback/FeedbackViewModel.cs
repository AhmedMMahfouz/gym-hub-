namespace Gym_Hub.ViewModels.Feedback
{
    public class FeedbackViewModel
    {
        public int Id { get; set; }
        public int Stars { get; set; }
        public string Comment { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int ArticleId { get; set; }
        public string Name {  get; set; } = null!;
    }
}
