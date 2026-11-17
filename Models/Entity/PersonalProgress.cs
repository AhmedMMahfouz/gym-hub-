namespace Gym_Hub.Models.Entity
{
    public class PersonalProgress
    {
        public int Id { get; set; }
        public int Weight {  get; set; }
        public DateTime Date { get; set; }
        public int TraineeId {  get; set; }
        public Trainee Trainee { get; set; } = null!;
    }
}
