namespace Gym_Hub.Validation.Article
{
    public class CoachArticleVM
    {
        public int ID { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string ImageUrl { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public string CoachName { get; set; }
        public string CoachImageUrl {  get; set; }
        public List<FeedBack>? FeedBacks { get; set; } = default!;
    }
}
