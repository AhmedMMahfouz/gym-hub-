namespace Gym_Hub.Models.Entity
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? ImageUrl {  get; set; }
        public DateTime CreatedAt {  get; set; }
        public int CoachId {  get; set; }
        public Coach Coach { get; set; } = null!;
        public ICollection<FeedBack>? FeedBacks { get; set; }
    }
}
