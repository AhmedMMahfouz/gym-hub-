namespace Gym_Hub.Models.Entity
{
    public class TrainingPlane
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public bool IsActive {  get; set; }        
        public DateTime CreatedAt { get; set; }
        public List<Exsercise> Exsercises { get; set; } = new List<Exsercise>();
        public int CoachTraineeAssignmentId {  get; set; }
        public CoachTraineeSubscription CoachTraineeSubscription { get; set; } = null!;

    }
}
