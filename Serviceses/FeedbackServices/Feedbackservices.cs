using Gym_Hub.ViewModels.Feedback;

namespace Gym_Hub.Serviceses.FeedbackServices
{
    public class Feedbackservices:IFeedbackservices
    {
        private readonly AppDbContext _context;

        public Feedbackservices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateFeedbackAsync(CreateFeedbackVM model, int userid) 
        {
            if (model is null)
                return false;
            var Feedback = new FeedBack()
            {
                ArticleId = model.ArticleId,
                Comment = model.Comment,
                Stars = model.Stars,
                CreatedAt = DateTime.Now,
                TraineeId = userid
            };
            await _context.FeedBacks.AddAsync(Feedback);
            await _context.SaveChangesAsync();
            return true;    
        }
    }
}
