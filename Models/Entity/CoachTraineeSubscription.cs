using Gym_Hub.Enums;

namespace Gym_Hub.Models.Entity
{
    public class CoachTraineeSubscription
    {
        public int Id { get; set; }
        public DateTime StartDate {  get; set; }
        public DateTime EndDate {  get; set; }
        public SubscriptionType Type {  get; set; }
        public int CoachId {  get; set; }
        public Coach Coach { get; set; } = default!;
        public int TraineeId { get; set; }
        public Trainee Trainee { get; set; } = default!;
        public ICollection<TrainingPlane> TrainingPlanes { get; set; } = null!;
        public SubscriptionStatue State { get; set;}




    }
}
