namespace Gym_Hub.Models.Entity
{
    public class Attendance
    {
        public int Id { get; set;  }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut {  get; set; }
        public int TraineeId { get; set; }
        public Trainee Trainee { get; set; } = null!;
    }
}
