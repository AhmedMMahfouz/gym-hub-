namespace Gym_Hub.Models.Entity
{
    public class FeedBack
    {
        public int Id { get; set; }
        public int Stars {  get; set; }
        public string Comment { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int ArticleId {  get; set; }
        public Article Article { get; set; }=null!; 
        public int TraineeId { get; set;  }
        public Trainee Trainee { get; set; } =null!;



    }
}
