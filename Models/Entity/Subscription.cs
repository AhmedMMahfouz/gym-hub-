using Gym_Hub.Enums;

namespace Gym_Hub.Models.Entity
{
    public class Subscription
    {
        public int Id { get; set; } 
        public DateOnly StartDate {  get; set; }
        public DateOnly EndDate {  get; set; }
        public SubscriptionType Type { get; set; }
        public decimal Price { get; set; }
        public bool IsActiveSubscription {  get; set; }
        public int TraineeId {  get; set; }
        public Trainee Trainee { get; set; } = null!;
        public ICollection<Payment> Payments { get; set; } = null!;



    }
}
