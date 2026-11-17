namespace Gym_Hub.ViewModels.Coach
{
    public class PendingSubscription
    {
        public int SubscriptionId {  get; set; }
        public string TraineeName {  get; set; }
        public string TraineeImageUrl {  get; set; }
        public SubscriptionType SubscriptionType { get; set; }
        public DateOnly CreatedAt{ get; set; }
    }
}
