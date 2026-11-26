namespace Gym_Hub.Models.Entity
{
    public class TrainingPlane
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public bool IsActive {  get; set; }        
        public DateTime CreatedAt { get; set; }
        public DateTime FinishAt { get; set; }
        public ICollection<TrainingPlaneDay> TrainingPlaneDays { get; set; } = new List<TrainingPlaneDay>();
        public int CoachTraineeSubscriptionId {  get; set; }
        public CoachTraineeSubscription CoachTraineeSubscription { get; set; } = null!;

    }
}
