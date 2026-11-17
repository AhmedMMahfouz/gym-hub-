namespace Gym_Hub.Models.Entity
{
    public class Trainee
    {
        public int UserProfileId {  get; set; }
        public int Hight {  get; set; }
        public bool IsActive {  get; set; }
        public string PhoneNumber { get; set; } = null!;
        public DateOnly DateOfBirth {  get; set; }
        public ICollection<CoachTraineeSubscription>? CoachSubscription { get; set; } 
        public ICollection<PersonalProgress>? Progress {  get; set; }
        public ICollection<Attendance>? Attendance { get; set; }
        public ICollection<Subscription>? Subscription { get; set; }
        public ICollection<FeedBack>? FeedBack { get; set; }
        public UserProfile UserProfile { get; set; } = null!;
    }
}
