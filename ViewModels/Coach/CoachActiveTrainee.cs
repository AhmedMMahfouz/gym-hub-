namespace Gym_Hub.ViewModels.Coach
{
    public class CoachActiveTrainee
    {
        public string Name { get; set; } = default!;
        public DateTime StartSubscription {  get; set; } = default!;
        public DateTime EndSubscription {  get; set; } = default!;
        public string ImageUrl {  get; set; } = default!;
        public string PhoneNumber {  get; set; } = default!;
        public int SubscriptionId {  get; set; }

    }
}
