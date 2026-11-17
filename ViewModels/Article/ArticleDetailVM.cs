using Gym_Hub.ViewModels.Feedback;

namespace Gym_Hub.Serviceses.ArticleServices
{
    public class ArticleDetailVM
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string  CoachNamne { get; set; } = null!;
        public DateTime CreatedDate {  get; set; }
        public List<FeedbackViewModel> Feedbacks = new List<FeedbackViewModel>();
        public int Articleid {  get; set; }
    }

}

